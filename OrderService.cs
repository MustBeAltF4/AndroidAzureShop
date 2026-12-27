using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using AzureShop.Entities;

namespace AzureShop
{
    internal static class OrderService
    {
        // original — снимок заказа при открытии. null означает новый заказ.
        // lines == null означает удаление существующего заказа.
        internal static void Save(Orders original, DateTime date, ICollection<OrderItems> lines)
        {
            var user = App.CurrentUser;
            if (user == null || (original != null && user.Roles?.RoleName != "Администратор"))
                throw new InvalidOperationException("Недостаточно прав.");
            if (lines == null && original == null)
                throw new InvalidOperationException("Не выбран заказ.");
            if (lines != null && (lines.Count == 0 || lines.Any(i => i.Count <= 0 || !i.StockID.HasValue)))
                throw new InvalidOperationException("Добавьте товары и проверьте количество.");

            using (var db = new YPEntities1())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                Orders order;
                if (original == null)
                    order = db.Orders.Add(new Orders { UserID = user.UserID });
                else
                {
                    order = db.Orders.Include(o => o.OrderItems)
                        .SingleOrDefault(o => o.OrderID == original.OrderID);
                    if (order == null || order.DataOrder != original.DataOrder ||
                        order.OrderItems.Count != original.OrderItems.Count ||
                        order.OrderItems.Any(i => !original.OrderItems.Any(j =>
                            j.OrderItemID == i.OrderItemID && j.StockID == i.StockID && j.Count == i.Count)))
                        throw new InvalidOperationException("Заказ изменён. Обновите список заказов.");
                }

                var old = order.OrderItems.ToList();
                var next = lines ?? new List<OrderItems>();
                var ids = old.Concat(next).Where(i => i.StockID.HasValue)
                    .Select(i => i.StockID.Value).Distinct().OrderBy(id => id);
                foreach (int id in ids)
                {
                    var stock = db.ProductStock.Find(id);
                    long before = old.Where(i => i.StockID == id).Sum(i => (long)i.Count);
                    long after = next.Where(i => i.StockID == id).Sum(i => (long)i.Count);
                    if (stock == null || (after > 0 && !stock.Price.HasValue))
                        throw new InvalidOperationException("Проверьте наличие товара и цену.");
                    long remaining = stock.Quantity + before - after;
                    if (remaining < 0 || remaining > int.MaxValue)
                        throw new InvalidOperationException($"Недостаточно товара на складе. Доступно {stock.Quantity + before} шт. для позиции №{id}.");
                    stock.Quantity = (int)remaining;
                }

                foreach (var item in old)
                {
                    var changed = next.SingleOrDefault(i => i.OrderItemID == item.OrderItemID);
                    if (changed == null) db.OrderItems.Remove(item);
                    else item.Count = changed.Count;
                }
                if (lines == null) db.Orders.Remove(order);
                else
                {
                    order.DataOrder = date.Date;
                    foreach (var line in lines.Where(i => i.OrderItemID == 0))
                        order.OrderItems.Add(new OrderItems {
                            StockID = line.StockID, Size = db.ProductStock.Find(line.StockID.Value).Size,
                            Count = line.Count
                        });
                }
                db.SaveChanges();
                tx.Commit();
            }
        }
    }
}
