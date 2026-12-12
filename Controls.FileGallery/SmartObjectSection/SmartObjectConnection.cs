using System;
using SourceCode.SmartObjects.Client;
using SourceCode.Hosting.Client.BaseAPI;

namespace Services.MHPCommon.Helpers
{
    public class SmartObjectConnection : SmartObjectClientServer, IDisposable
    {
        public SmartObjectConnection()
        {
            this.CreateConnection();
            this.Connection.Open(connectionString.ToString());
        }

        public void Dispose()
        {
            if (this.Connection.IsConnected)
                this.Connection.Close();
            Connection.Dispose();
        }

        private static SCConnectionStringBuilder connectionString = new SCConnectionStringBuilder()
        {
            Authenticate = true,
            Integrated = true,
            IsPrimaryLogin = true,
            Port = 5555,
            Host = "localhost"
        };
    }
}
