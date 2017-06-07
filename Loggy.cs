using System;
using System.Linq;


namespace Loggy
{
    public static class Loggy
    {

        private static ILoggy Logger => LazyLogger.Value;
        private static readonly Lazy<ILoggy> LazyLogger = new Lazy<ILoggy>(() =>
        {
            //return new FsLogger();
            #if DEBUG
                        return new FsLogger();
#else
            return new InsightLogger();
#endif
        });

        public static void SetIdentity(string id, string fullName = default(string), string email = default(string)) => Logger.SetIdentity(id, fullName, email);
        public static void SetKey(string instrumentationKey, string userAgent) => Logger.SetKey(instrumentationKey, userAgent);
        public static void Push() => Logger.Flush();


        private static void Log(string path, Exception exception, LogLevel level, bool save = false)
        {
            System.Diagnostics.Debug.WriteLine(exception);
            Logger.Track(exception, path, level);
            if (save)
                Logger.Flush();
        }

        private static void Log(string path, string message, LogLevel level, bool save = false)
        {
            System.Diagnostics.Debug.WriteLine(message);
            Logger.Track(message, path, level, default((string key, string value)[]));
            if (save)
                Logger.Flush();
        }

        private static void Log(Exception exception, LogLevel level, bool save, params (string key, string value)[] properties)
        {
            System.Diagnostics.Debug.WriteLine(exception);
            Logger.Track(exception, level, properties);
            if (save)
                Logger.Flush();
        }

        private static void Log(string message, LogLevel level, bool save, params (string key, string value)[] properties)
        {
            System.Diagnostics.Debug.WriteLine(message);
            Logger.Track(message, LogLevel.Info.ToString(), level, properties);
            if (save)
                Logger.Flush();
        }

        public static void Log(this Exception exception, params (string key, string value)[] properties) => Log(exception, LogLevel.None, false, properties);

        internal static void Log<T>(this T type, string message) => Log(typeof(T).FullName, message, LogLevel.Info);

        internal static void Log<T>(this T type, Func<string> message) => Log(typeof(T).FullName, message());

        internal static void Log<T>(this T type, Exception exception) => Log(typeof(T).FullName, exception, LogLevel.None);


        internal static void Debug<T>(this T type, string message) => Log(typeof(T).FullName, message, LogLevel.Debug);

        internal static void Debug<T>(this T type, Func<string> message) => Log(typeof(T).FullName, message(), LogLevel.Debug);


        public static void Info<T>(this T type, string message, params (string key, string value)[] properties)
        {
            var props = properties.ToList();
            props.Add((@"source", typeof(T).FullName));
            Log(message, LogLevel.Info, false, props.ToArray());
        }

        public static void Info<T>(this T type, params string[] properties)
        {
            var props = properties.Select(p=> (nameof(properties) + properties.ToList().IndexOf(p), p)).ToList();
            props.Add((@"source", typeof(T).FullName));
            Log(typeof(T).FullName, LogLevel.Info, false, props.ToArray());
        }

        internal static void Info<T>(this T type, Func<string> message) => Log(typeof(T).FullName, message(), LogLevel.Info);


        internal static void Warn<T>(this T type, string message, params object[] formatting) => Log(typeof(T).FullName, message, LogLevel.Warning);

        internal static void Warn<T>(this T type, Func<string> message) => Log(typeof(T).FullName, message(), LogLevel.Warning);


        internal static void Error<T>(this T type, string message) => Log(typeof(T).FullName, message, LogLevel.Error);

        internal static void Error<T>(this T type, Func<string> message) => Log(typeof(T).FullName, message(), LogLevel.Error);

        internal static void Error<T>(this T type, Func<string> message, Exception exception) => Log(typeof(T).FullName, message(), LogLevel.Error);

        internal static void Error<T>(this T type, Exception exception) => Log(typeof(T).FullName, exception, LogLevel.Error);


        public static void Fatal(this Exception exception, params (string key, string value)[] properties) => Log(exception, LogLevel.Fatal, true, properties);

        internal static void Fatal<T>(this T type, string message) => Log(typeof(T).FullName, message, LogLevel.Fatal, true);

        internal static void Fatal<T>(this T type, Exception exception) => Log(typeof(T).FullName, exception, LogLevel.Fatal, true);

        internal static void Fatal<T>(this T type, Func<string> message) => Log(typeof(T).FullName, message(), LogLevel.Fatal, true);
       
    }

}
