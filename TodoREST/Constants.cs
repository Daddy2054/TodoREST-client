namespace TodoREST
{
    public static class Constants
    {
        // URL of REST service
        //public static string RestUrl = "https://dotnetmauitodorest.azurewebsites.net/api/todoitems/{0}";

        // URL of REST service (Android does not use localhost)
        // Use http cleartext for local deployment. Change to https for production
        public static string LocalhostUrl = DeviceInfo.Platform == DevicePlatform.Android ? "10.0.2.2" : "localhost";
        public static string Scheme = "http"; // or http
        public static string Port = "5229";
        // public static string RestUrl = $"{Scheme}://{LocalhostUrl}:{Port}/todoitems/{{0}}";

        public static string SubsKey = "<subscription-key-here>";

        public static string RestUrl = "https://weatherdata-345345345.azure-api.net/api3/TodoItems/{0}";

    }
}
