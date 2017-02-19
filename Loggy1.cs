using System;
using System.Threading;
using System.Threading.Tasks;

namespace Loggy
{
    public static partial class Loggy
    {
        private const int DefaultTimeout = 30;

        public static void Do<TRt>(Func<TRt> task, Action<TRt> onSucess = null, Action<string> onFailure = null, int timeout = DefaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource())
                {
                    cancelation.CancelAfter(timeout * 1000);
                    onSucess?.Invoke(task());
                }
            }
            catch (Exception exception)
            {
                exception.Log();
                onFailure?.Invoke(exception.AsMessage());
            }
        }

        public static void Do(Action task, Action onSucess = null, Action<Operation> onFailure = null, Action<Operation> onTimeout = null, int timeout = DefaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource())
                {
                    cancelation.CancelAfter(timeout * 1000);
                    task();
                    onSucess?.Invoke();
                }
            }
            catch (TimeoutException timeoutException)
            {
                timeoutException.Log();
                onTimeout?.Invoke(Operation.Failed(timeoutException));
            }
            catch (Exception exception)
            {
                exception.Log();
                onFailure?.Invoke(Operation.Failed(exception));
            }
        }

        public static T Do<T>(Func<T> task, int timeout = DefaultTimeout) 
        {
            try
            {
                using (var cancelation = new CancellationTokenSource())
                {
                    cancelation.CancelAfter(timeout * 1000);
                    var result = task();
                    return result;
                }               
            }
            catch (Exception exception)
            {
                exception.Log();
                throw;
            }
        }

        public static async Task<T> Do<T>(Task<T> task)
        {
            try
            {
                var result = await task;
                return result;
            }
            catch (Exception exception)
            {
                exception.Log();
                throw;
            }
        }


        public static T Do<T>(Func<T> task)
        {
            try
            {
                var result = task();
                return result;
            }
            catch (Exception exception)
            {
                exception.Log();
                throw;
            }
        }

        public static async Task<T> Do<T>(Task<T> task, int timeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource())
                {
                    cancelation.CancelAfter(timeout * 1000);
                    var result = await task;
                    return result;
                }
            }
            catch (Exception exception)
            {
                exception.Log();
                throw;
            }
        }
            
        public static async void Do<T>(Task<T> task, Action<T> onSucess, Action<Operation> onFailure, int timeout = DefaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource())
                {
                    cancelation.CancelAfter(timeout * 1000);
                    var result = await task;
                    onSucess?.Invoke(result);
                }
            }
            catch (Exception exception)
            {
                exception.Log();
                onFailure?.Invoke(Operation.Failed(exception));
            }
        }

        public static void LongRunning(Action task, Action<Operation> onSucess = null, Action<Operation> onFailure = null)
        {
            new Task(() =>
            {
                try
                {   
                    task();
                    onSucess?.Invoke(Operation.Succes());
                }
                catch (Exception exception)
                {
                    exception.Log();
                    onFailure?.Invoke(Operation.Failed(exception));
                }
            }, TaskCreationOptions.LongRunning).Start();            
        }

        public static T Do<T>(this T type, Func<T> task, int timeout = DefaultTimeout) => Do(task, timeout);

        public static void Do<T, TRt>(this T type, Func<TRt> task, Action<TRt> onSucess = null, Action<string> onFailure = null, int timeout = DefaultTimeout) => Do(task, onSucess, onFailure, timeout);

        public static void Do<T>(this T type, Func<Operation> task, Action<Operation> onSucess = null, Action<string> onFailure = null, int timeout = DefaultTimeout) => Do(task, onSucess, onFailure, timeout);
    }
}
