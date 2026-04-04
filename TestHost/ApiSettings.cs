using System;
using System.Collections.Generic;
using System.Text;

namespace TestHost
{
    internal class DbSettings
    {
        public string Host { get; set; } = "";
        public int Port { get; set; }
        public string Database { get; set; } = "";
        public string User { get; set; } = "";
        public string Password { get; set; } = "";

        public string ConnectionString =>
            $"Server={Host};Port={Port};Database={Database};Uid={User};Pwd={Password};";
    }
}
