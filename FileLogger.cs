using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Loggy
{
    internal class FileLogger: ILoggy
    {
        public delegate void MessageAddedEventHandler(string message);
        
        public event MessageAddedEventHandler MessageAdded;
        
        private readonly object _loggerLock        = new object();
        private readonly StringBuilder _sbMessages = new StringBuilder(4096);
        private int _lastSaveIndex;
        
        protected void OnMessageAdded(string message)
        {
            MessageAdded?.Invoke(message);
        }
        
        public void WriteLine(string message = default(string))
        {
            lock (_loggerLock)
            {
                if (!string.IsNullOrEmpty(message))
                    message = $@"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} - {message}";

                _sbMessages.AppendLine(message);
                if (message == null) return;
                Debug.WriteLine(message);
                OnMessageAdded(message);
            }
        }
        
        public void WriteLine(string format, params object[] args)
        {
            WriteLine(string.Format(format, args));
        }
        
        public void WriteException(string exception, string message = "Exception")
        {
            WriteLine(@"{0}:{1}{2}", message, Environment.NewLine, exception);
        }
        
        public void WriteException(Exception exception, string message = "Exception")
        {
            while (exception != null)
            {
                WriteException(exception.ToString(), message);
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
                    System.Diagnostics.Debug.WriteLine(e);
                }
            }
        }

        public async void SaveLog()
        {
            await Task.Run(() =>
            {
                try
                {
                    SaveLog(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "_io"), "Debug.txt"));
                }
                catch (Exception e)
                {
                    System.Diagnostics.Debug.WriteLine(e);
                }
            });
        }
        
        public void Clear()
        {
            lock (_loggerLock)
            {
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

        ~FileLogger()
        {
            SaveLog();
        }







        public void Flush()
        {
            throw new NotImplementedException();
        }

        public void SetIdentity(string id, string fullName = null, string email = null)
        {
            throw new NotImplementedException();
        }

        public void SetKey(string instrumentationKey, string userAgent = null)
        {
            throw new NotImplementedException();
        }

        public void Track(Exception exception, LogLevel level)
        {
            throw new NotImplementedException();
        }

        public void Track(string exception, string path, LogLevel level)
        {
            throw new NotImplementedException();
        }

        public void Track(Exception exception, string path, LogLevel level)
        {
            throw new NotImplementedException();
        }
        
    }
}