// See https://aka.ms/new-console-template for more information
using Cartomatic;
using Microsoft.Extensions.Configuration;

//appsettings.dev.json is optional and overrides the base settings
var cfg = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile("appsettings.dev.json", optional: true)
    .Build();

var synchronizer = new FtpBackupSynchronizer(cfg);

if(args.Any(x => x.ToLower() == "test"))
    await synchronizer.TestAsync();
else
    await synchronizer.DoWorkAsync();