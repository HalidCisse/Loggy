using System;
using System.Threading;
using System.Threading.Tasks;

namespace Loggy
{
    public static partial class Loggy
    {
        private const int defaultTimeout = 30;

        public static void Do<Rt>(Func<Rt> task, Action<Rt> OnSucess = null, Action<string> OnFailure = null, int timeout = defaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource())
                {
                    cancelation.CancelAfter(timeout * 1000);
                    OnSucess?.Invoke(task());
                }
            }
            catch (Exception exception)
            {
                exception.Log();
                OnFailure?.Invoke(exception.AsMessage());
            }
        }

        public static void Do(Action task, Action OnSucess = null, Action<Operation> OnFailure = null, Action<Operation> OnTimeout = null, int timeout = defaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource())
                {
                    cancelation.CancelAfter(timeout * 1000);
                    task();
                    OnSucess?.Invoke();
                }
            }
            catch (TimeoutException timeoutException)
            {
                timeoutException.Log();
                OnTimeout?.Invoke(Operation.Failed(timeoutException));
            }
            catch (Exception exception)
            {
                exception.Log();
                OnFailure?.Invoke(Operation.Failed(exception));
            }
        }

        public static T Do<T>(Func<T> task, int timeout = defaultTimeout) 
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
            
        public static async void Do<T>(Task<T> task, Action<T> OnSucess, Action<Operation> OnFailure, int timeout = defaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource())
                {
                    cancelation.CancelAfter(timeout * 1000);
                    var result = await task;
                    OnSucess?.Invoke(result);
                }
            }
            catch (Exception exception)
            {
                exception.Log();
                OnFailure?.Invoke(Operation.Failed(exception));
            }
        }

        public static void LongRunning(Action task, Action<Operation> OnSucess = null, Action<Operation> OnFailure = null)
        {
            new Task(() =>
            {
                try
                {   
                    task();
                    OnSucess?.Invoke(Operation.Succes());
                }
                catch (Exception exception)
                {
                    exception.Log();
                    OnFailure?.Invoke(Operation.Failed(exception));
                }
            }, TaskCreationOptions.LongRunning).Start();            
        }

        public static T Do<T>(this T type, Func<T> task, int timeout = defaultTimeout) => Do(task, timeout);

        public static void Do<T, Rt>(this T type, Func<Rt> task, Action<Rt> OnSucess = null, Action<string> OnFailure = null, int timeout = defaultTimeout) => Do(task, OnSucess, OnFailure, timeout);

        public static void Do<T>(this T type, Func<Operation> task, Action<Operation> OnSucess = null, Action<string> OnFailure = null, int timeout = defaultTimeout) => Do(task, OnSucess, OnFailure, timeout);
    }
}
