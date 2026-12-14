namespace Workfront.Servers;

public enum ServerEnvironment
{
    /// <summary>
    /// Workfront Planning Service Url
    /// </summary>
    Production,
}

public static class ServerEnvironmentExtensions
{
    extension(ServerEnvironment)
    {
        public static ServerEnvironment Default() => ServerEnvironment.Production;
    }
}
