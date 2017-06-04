using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Loggy
{
    internal class FsLogger: ILoggy
    {
        public delegate void MessageAddedEventHandler(string message);
        
        public event MessageAddedEventHandler MessageAdded;
        
        private readonly object _loggerLock        = new object();
        private readonly StringBuilder _sbMessages = new StringBuilder(4096);
        private int _lastSaveIndex;
        
        protected void OnMessageAdded(string message) => MessageAdded?.Invoke(message);

        public void SetIdentity(string id, string fullName = null, string email = null)
        {}

        public void SetKey(string instrumentationKey, string userAgent = null)
        {}

        public void Track(Exception exception, string path, LogLevel level) => Track(exception, level);

        public void Track(Exception exception, LogLevel level) => Track(exception, level, default((string key, string value)[]));

        public void Track(string exception, string path, LogLevel level, params (string key, string value)[] properties)
        {
            lock (_loggerLock)
            {
                if (!string.IsNullOrEmpty(exception))
                    exception = $@"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} - {exception}";

                _sbMessages.AppendLine(exception);
                if (exception == null) return;
                Debug.WriteLine(exception);
                OnMessageAdded(exception);

                SaveLog();
            }
        }

        public void Track(Exception exception, LogLevel level, params (string key, string value)[] properties)
        {
            while (exception != null)
            {
                System.Diagnostics.Debug.WriteLine(exception);
                Track(exception.ToString(), string.Empty, level, default((string key, string value)[]));
                exception = exception.InnerException;
            }
        }

        public void SaveLog(string filepath)
        {
            lock (_loggerLock)
            {
                try
                {
                    if (_sbMessages == null || _sbMessages.Length <= 0 || string.IsNullOrEmpty(filepath)) return;
                    var messages = _sbMessages.ToString(_lastSaveIndex, _sbMessages.Length - _lastSaveIndex);

                    if (string.IsNullOrEmpty(messages)) return;

                    CreateDirectoryIfNotExist(filepath);
                    File.AppendAllText(filepath, messages, Encoding.UTF8);
                    _lastSaveIndex = _sbMessages.Length;
                }
                catch (Exception e)
                {
                    Debug.WriteLine(e);
                }
            }
        }

        public async void SaveLog()
        {
            await Task.Run(() =>
            {
                try
                {
                    SaveLog(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), ".io"), "Debug.txt"));
                }
                catch (Exception e)
                {
                    Debug.WriteLine(e);
                }
            }).ConfigureAwait(false);
        }
        
        public void Flush()
        {
            lock (_loggerLock)
            {
                SaveLog();

                _sbMessages.Length = 0;
                _lastSaveIndex = 0;
            }
        }
        
        public override string ToString()
        {
            lock (_loggerLock)
            {
                if (_sbMessages != null && _sbMessages.Length > 0) return _sbMessages.ToString();

                return string.Empty;
            }
        }

        public static void CreateDirectoryIfNotExist(string path, bool isFilePath = true)
        {
            if (string.IsNullOrEmpty(path)) return;
            if (isFilePath)
                path = Path.GetDirectoryName(path);

            if (string.IsNullOrEmpty(path) || Directory.Exists(path)) return;
            try
            {
                Directory.CreateDirectory(path);
            }
            catch (Exception e)
            {
                e.Log();
            }
        }

        ~FsLogger()
        {
            SaveLog();
        }
    }
}