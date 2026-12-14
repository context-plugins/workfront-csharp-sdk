using System;
using Workfront.Core.Models;

namespace Workfront.Servers;

public class DefaultOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment switch
        {
            ServerEnvironment.Production => new UrlTemplate(
                Production.BaseUrl,
                path,
                [new ServerVariable("customer-domain", Production.CustomerDomain)]),
            _ => throw new ArgumentOutOfRangeException(
                nameof(environment),
                environment,
                $"{nameof(ServerEnvironment)} holds no known value.")
        };

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://{customer-domain}/maestro/api";
        public string CustomerDomain { get; set; } = "customer-domainDefaultValue";
    }
}
