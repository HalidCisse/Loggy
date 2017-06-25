using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Loggy
{
    [DebuggerStepThrough]
    public static class Try
    {
        private const int DefaultTimeout = 180;

        public static async void Do<TRt>(Func<TRt> task, Action<TRt> onSucess, Action<string> onFailure = null, int timeout = DefaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource(TimeSpan.FromSeconds(timeout)))
                {
                    var result = default(TRt);
                    await Task.Run( () => result = task(), cancelation.Token)
                         .WithCancellation(cancelation.Token)
                         .ConfigureAwait(false);
                    onSucess?.Invoke(result);
                }
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                onFailure?.Invoke(exception.AsMessage());
            }
        }

        public static async void Do(Action task, Action onSucess = null, Action<Operation> onFailure = null, Action<Operation> onTimeout = null, int timeout = DefaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource(TimeSpan.FromSeconds(timeout)))
                {
                     await Task.Run(() => task, cancelation.Token)
                        .WithCancellation(cancelation.Token)
                        .ConfigureAwait(false);
                    onSucess?.Invoke();
                }
            }
            catch (TimeoutException timeoutException)
            {
                timeoutException.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                onTimeout?.Invoke(Operation.Failed(timeoutException));
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                onFailure?.Invoke(Operation.Failed(exception));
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
                exception.Log((task.GetType().DeclaringMethod?.Name, task.GetType().DeclaringMethod?.Name), (typeof(T).DeclaringMethod?.Name, typeof(T).DeclaringMethod?.Name));
                throw;
            }
        }

        public static async void Do<T>(Task<T> task, Action<T> onSucess, Action<Operation> onFailure, int timeout = DefaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource(TimeSpan.FromSeconds(timeout)))
                {
                    var result = default(T);
                    await Task.Run(async () => result = await task, cancelation.Token)
                        .WithCancellation(cancelation.Token)
                        .ConfigureAwait(false);
                    onSucess?.Invoke(result);
                }
            }
            catch (Exception exception)
            {
                exception.Log((task.GetType().DeclaringMethod?.Name, task.GetType().DeclaringMethod?.Name), (typeof(T).DeclaringMethod?.Name, typeof(T).DeclaringMethod?.Name));
                onFailure?.Invoke(Operation.Failed(exception));
            }
        }

        public static void LongRunning(Action task, Action<Operation> onSucess = null, Action<Operation> onFailure = null)
        {
            try
            {
                var thread = new Thread(() => task()) { IsBackground = true, Priority = ThreadPriority.BelowNormal };
                thread.Start();
                onSucess?.Invoke(Operation.Succes());
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                onFailure?.Invoke(Operation.Failed(exception));
            }
        }

        public static T Do<T>(this T type, Func<T> task, int timeout = DefaultTimeout) => Do(task, timeout);

        public static void Do<T, TRt>(this T type, Func<TRt> task, Action<TRt> onSucess = null, Action<string> onFailure = null, int timeout = DefaultTimeout) => Do(task, onSucess, onFailure, timeout);

        //public static void Do<T>(this T type, Func<Operation> task, Action<Operation> onSucess = null, Action<string> onFailure = null, int timeout = DefaultTimeout) => Do(task, onSucess, onFailure, timeout);

        public static void Catch(Action task)
        {
            try
            {
                 task();
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
            }
        }

        public static T Catch<T>(Func<T> task)
        {
            try
            {
                var result = task();
                return result;
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                return default(T);
            }
        }

        public static async Task<T> Catch<T>(Task<T> task)
        {
            try
            {
                //new Thread(async () => await task) { IsBackground = true, Priority = ThreadPriority.BelowNormal }.Start();
                var result = await task;
                return result;
            }
            catch (Exception exception)
            {
                exception.Log((task.GetType().DeclaringMethod?.Name, task.GetType().DeclaringMethod?.Name), (typeof(T).DeclaringMethod?.Name, typeof(T).DeclaringMethod?.Name));
                return default(T);
            }
        }

        public static async Task<T> CatchAsync<T>(Func<T> task)
        {
            try
            {
                var result = await Task.FromResult(task()).ConfigureAwait(false);
                return result;
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                Debug.WriteLine(exception);
                return default(T);
            }
        }

        public static async Task<T> CatchAsync<T>(Func<Task<T>> task)
        {
            try
            {
                var result = await task().ConfigureAwait(false);
                return result;
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                Debug.WriteLine(exception);
                return default(T);
            }
        }

        public static void Catch(Action task, Action<Exception> onError)
        {   
            try
            {
                Task.Run(task);
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                onError(exception);
            }
        }
            
        public static async void Catch(Func<Operation> task, Action<Operation> onSuccess, Action<Exception> onError, int timeout = DefaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource(TimeSpan.FromSeconds(timeout)))
                {
                    var result = Operation.Failed(new TimeoutException("Operation Timeout"));
                    await Task.Run(() => result = task(), cancelation.Token)
                        .WithCancellation(cancelation.Token)
                        .ConfigureAwait(false);
                    onSuccess(result);
                }
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                onError(exception);
            }
        }

        public static Operation Catch(Func<Operation> task, int timeout = DefaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource(TimeSpan.FromSeconds(timeout)))
                {
                    var result = Operation.Failed(new TimeoutException("Operation Timeout"));
                    Task.Run(() => result = task(), cancelation.Token)
                        .Wait(cancelation.Token);
                    return result;
                }
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                return Operation.Failed(exception);
            }
        }

        public static async Task<Operation> CatchAsync(Func<Operation> task, int timeout = DefaultTimeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource(TimeSpan.FromSeconds(timeout)))
                {
                    var result = Operation.Failed(new TimeoutException("Operation Timeout"));
                    await Task.Run(() => result = task(), cancelation.Token)
                        .WithCancellation(cancelation.Token)
                        .ConfigureAwait(false);
                    return result;
                }
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                return Operation.Failed(exception);
            }
        }

        public static async Task<Operation<T>> CatchAsync<T>(Func<T> task, int timeout)
        {   
            try
            {       
                using (var cancelation = new CancellationTokenSource(TimeSpan.FromSeconds(timeout)))
                {
                    var result = default(T);
                    await Task.Run(() => result = task(), cancelation.Token)
                        .WithCancellation(cancelation.Token)
                        .ConfigureAwait(false);
                    return Operation<T>.Succes(result);
                }
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                return Operation<T>.Failed(exception);
            }
        }

        public static async Task<T> CatchAsync<T>(Func<T> task, Action<T> onSuccess, Action<Exception> onError, int timeout = DefaultTimeout)
        {
            try
            {   
                using (var cancelation = new CancellationTokenSource(TimeSpan.FromSeconds(timeout)))
                {
                    var result = default(T);
                    await Task.Run(() => result = task(), cancelation.Token)
                        .WithCancellation(cancelation.Token)
                        .ConfigureAwait(false);
                    return result;
                }
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                onError(exception);
                return default(T);
            }
        }

        public static T Do<T>(Func<T> task, int timeout)
        {
            try
            {
                using (var cancelation = new CancellationTokenSource(TimeSpan.FromSeconds(timeout)))
                {
                    var result = default(T);
                    Task.Run(() => result = task(), cancelation.Token)
                        .Wait(cancelation.Token);
                    return result;
                }
            }
            catch (Exception exception)
            {
                exception.Log((nameof(task.Method), task.Method.Name), (nameof(task.Target), task.Target.ToString()));
                return default(T);
            }
        }

        public static void Safe(Action task)
        {
            try
            {
                task();
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
            }
        }
            
        public static async Task<T> Safe<T>(Task<T> task)
        {
            try
            {
                var result = await task.ConfigureAwait(false);
                return result;
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
                return default(T);
            }
        }

        public static async Task<TResult> TimeoutAfter<TResult>(this Task<TResult> task, TimeSpan timeout)
        {
            var timeoutCancellationTokenSource = new CancellationTokenSource();
        
            var completedTask = await Task.WhenAny(task, Task.Delay(timeout, timeoutCancellationTokenSource.Token));
            if (completedTask != task) throw new TimeoutException("The operation has timed out.");
            timeoutCancellationTokenSource.Cancel();
            return await task;  // Very important in order to propagate exceptions
        }

        public static async Task<T> WithCancellation<T>(this Task<T> task, CancellationToken cancellationToken)
        {
            var cancellationCompletionSource = new TaskCompletionSource<bool>();

            using (cancellationToken.Register(() => cancellationCompletionSource.TrySetResult(true)))
            {
                if (task != await Task.WhenAny(task, cancellationCompletionSource.Task))
                    throw new OperationCanceledException(cancellationToken);
            }

            return await task;
        }
    }
}