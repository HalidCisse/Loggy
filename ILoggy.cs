using System;

namespace Loggy
{
    internal interface ILoggy
    {
        void Flush();
        void SetIdentity(string id, string fullName = null, string email = null);
        void SetKey(string instrumentationKey, string userAgent = null);
        void Track(Exception exception, LogLevel level, params (string key, string value)[] properties);
        void Track(string exception, string path, LogLevel level, params (string key, string value)[] properties);
        void Track(Exception exception, string path, LogLevel level);
    }
}