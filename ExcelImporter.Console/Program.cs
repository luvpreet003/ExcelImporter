using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

var builder =
    Host.CreateApplicationBuilder(args);

builder.Configuration
       .AddJsonFile(
           "appsettings.json",
           optional: false,
           reloadOnChange: true);

Console.WriteLine(
    "Excel Import Engine Started");

await Task.CompletedTask;