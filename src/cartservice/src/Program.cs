// Copyright 2020 Google LLC
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//      http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System;
using System.IO;
using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Hosting;
using cartservice;

/// <summary>
/// The main entry point for the application.
/// </summary>
CreateHostBuilder(args).Build().Run();

/// <summary>
/// Creates the host builder.
/// </summary>
/// <param name="args">The command line arguments.</param>
/// <returns>The host builder.</returns>
static IHostBuilder CreateHostBuilder(string[] args) =>
    Host.CreateDefaultBuilder(args)
        .ConfigureWebHostDefaults(webBuilder =>
        {
            var port = Environment.GetEnvironmentVariable("PORT") ?? "7070";
            var portInt = Convert.ToInt32(port);

            if (Environment.GetEnvironmentVariable("DISABLE_TRANSPORT_SECURITY") == "1")
            {
                webBuilder.ConfigureKestrel(options =>
                {
                    options.Listen(IPAddress.Any, portInt, listenOptions =>
                    {
                        listenOptions.Protocols = HttpProtocols.Http2;
                    });
                });
            }

            webBuilder.UseStartup<Startup>();
        });