# Windows PowerShell 5.1, Visual Studio with .NET desktop development.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$msbuild = (Get-Command MSBuild.exe -ErrorAction SilentlyContinue).Source
if (!$msbuild -and (Test-Path $vswhere)) {
    $msbuild = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
}
if (!$msbuild) { throw 'MSBuild not found. Install Visual Studio with .NET desktop development.' }
foreach ($mode in 'Debug','Release') {
    & $msbuild AzureShop.sln /t:Rebuild "/p:Configuration=$mode" '/p:Platform=Any CPU' /verbosity:minimal
    if ($LASTEXITCODE -ne 0) { throw "Build failed ($mode)" }
}
$bin = Join-Path $PSScriptRoot 'bin\Debug'
$compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (!(Test-Path $compiler)) { $compiler = "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe" }
$probe = Join-Path $bin 'AzureShopProbe.exe'
$source = @'
using System;
using System.Linq;
using System.Data.Entity;
using AzureShop.Entities;
class Probe {
    static void Main() {
        Database.SetInitializer<YPEntities1>(null);
        using (var db = new YPEntities1()) {
            Console.WriteLine(db.View_1.Take(1).ToString());
            Console.WriteLine("EF model loaded");
            db.View_1.AsNoTracking().Take(1).ToList();
            db.Users.AsNoTracking().Include("Roles").Take(1).ToList();
            db.Orders.AsNoTracking().Include("Users").Include("OrderItems.ProductStock.Products.Manufacturers").Take(1).ToList();
            db.Products.AsNoTracking().Include("Subcategory.Category").Take(1).ToList();
            Console.WriteLine("Database queries passed");
        }
    }
}
'@
try {
    Set-Content "$probe.cs" $source -Encoding UTF8
    & $compiler /nologo "/out:$probe" "/reference:$bin\AzureShop.exe" "/reference:$bin\EntityFramework.dll" /reference:System.Data.dll "$probe.cs"
    if ($LASTEXITCODE -ne 0) { throw 'Probe compilation failed.' }
    Copy-Item "$bin\AzureShop.exe.config" "$probe.config" -Force
    & $probe
    if ($LASTEXITCODE -ne 0) { throw 'EF model or database check failed.' }
} finally {
    Remove-Item "$probe.cs","$probe.config",$probe -ErrorAction SilentlyContinue
}
