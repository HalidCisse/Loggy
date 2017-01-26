using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;

namespace Loggy
{
        public class Operation<TResult>
        {
            private Operation()
            {}
            
            public bool Success { get; private set; }
            public TResult Result { get; private set; }
            public string Message { get; private set; }
            public Exception Exception { get; private set; }
           
            public static Operation<TResult> Succes(TResult result) => new Operation<TResult> { Success = true, Result = result };
            public static Operation<TResult> Succes(TResult result, string message) => new Operation<TResult> { Success = true, Result = result, Message = message};

            public static Operation<TResult> Failed() => new Operation<TResult> { Success = false};
            public static Operation<TResult> Failed(string nonSuccessMessage) => new Operation<TResult> { Success = false, Message = nonSuccessMessage };
            public static Operation<TResult> Failed(TResult result, string message) => new Operation<TResult> { Success = false, Result =  result, Message = message};
            public static Operation<TResult> Failed(Exception ex)
            {
                return new Operation<TResult>
                {
                    Success = false,
                    Message = ex.AsMessage(),
                    Exception = ex
                };
            }
        }

    public class Operation : IEqualityComparer<Operation>
    {
        private Operation()
        {}

        public bool Success { get;  set; }
        public string Message { get;  set; }
        public Exception Exception { get;  set; }

        public static Operation Succes() => new Operation { Success = true };
        public static Operation Succes(string message) => new Operation { Success = true, Message = message };

        public static Operation Failed() => new Operation { Success = false};
        public static Operation Failed(string nonSuccessMessage) => new Operation { Success = false, Message = nonSuccessMessage };
        public static Operation Failed(Exception exception)
        {
            exception.Log();
            return new Operation
            {
                Success = false,
                Message = string.Format(@"{0}{1}{1}{2}", exception.Message, Environment.NewLine, exception.StackTrace),
                Exception = exception
            };
        }

        public static Operation Canceled(string message) => new Operation { Success = false, Message = message, Exception = new OperationCanceledException(message)};
        public static Operation Canceled() => new Operation { Success = false, Message = "Operation_Operation_Canceled", Exception = new OperationCanceledException("Operation_Canceled") };
            
        public static void AccesDenied(string message = default (string))
        {
            throw new UxException(HttpStatusCode.Forbidden, "This_action_requires_additional_privileges", "Operation_Forbidden");
        }

        public static Operation Denied(string message = default(string))
        {
            return new Operation
            {
                Success = false,
                Message = message,
                Exception = new UxException(HttpStatusCode.Forbidden, "This_action_requires_additional_privileges", "Operation_Forbidden")
            };
        }


        public bool Equals(Operation x, Operation y) => x.Success ==y.Success;

        public int GetHashCode(Operation obj) => obj.Success.GetHashCode();

        public static bool operator == (Operation x, Operation y)
        {
            return x?.Success == y?.Success;
        }

        public static bool operator !=(Operation x, Operation y)
        {
            return x?.Success != y?.Success;
        }

        protected bool Equals(Operation other)
        {
            return Success == other.Success;
        }

        /// <summary>Determines whether the specified object is equal to the current object.</summary>
        /// <param name="obj">The object to compare with the current object. </param>
        /// <returns>true if the specified object  is equal to the current object; otherwise, false.</returns>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            return obj.GetType() == GetType() && Equals((Operation)obj);
        }

        /// <summary>Serves as the default hash function. </summary>
        /// <returns>A hash code for the current object.</returns>
        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = Success.GetHashCode();
                hashCode = (hashCode * 397) ^ (Message?.GetHashCode() ?? 0);
                hashCode = (hashCode * 397) ^ (Exception?.GetHashCode() ?? 0);
                return hashCode;
            }
        }
    }


    public static class Extension
    {
        public static Operation AsOperation(this bool result) => result ? Operation.Succes() : Operation.Failed();

        public static void EnsureSucces(this Operation operation, string nonSuccesMessage)
        {
            if (!operation.Success)
                throw new UxException(nonSuccesMessage);
        }       

        public static string AsMessage(this Exception exception)
        {
            exception = exception.MostInner();

            if (exception is HttpResponseException)
            {
                switch (((HttpResponseException)exception).Response.StatusCode)
                {
                    case HttpStatusCode.GatewayTimeout:
                        return "The_connection_timed_out";
                    case HttpStatusCode.InternalServerError:
                        return "Oops__Sorry__Something_went_wrong";
                    case HttpStatusCode.RequestTimeout:
                        return "The_connection_timed_out";
                    case HttpStatusCode.Unauthorized:
                        return "You_must_log_in_to_access_the_requested_resource_";
                    case HttpStatusCode.Forbidden:
                        return "This_action_requires_additional_privileges";
                    case HttpStatusCode.NotFound:
                        return "The_requested_resource_is_not_found__please_update_the_program";
                }
                return ((HttpResponseException) exception).Response.ReasonPhrase;
            }
            if (exception is UxException)
            {
                switch (((UxException)exception).StatusCode)
                {
                    case HttpStatusCode.BadRequest:
                        return ((UxException)exception).Message;
                    case HttpStatusCode.GatewayTimeout:
                        return "The_connection_timed_out";
                    case HttpStatusCode.InternalServerError:
                        return "Oops__Sorry__Something_went_wrong";
                    case HttpStatusCode.RequestTimeout:
                        return "The_connection_timed_out";
                    case HttpStatusCode.Unauthorized:
                        return "You_must_log_in_to_access_the_requested_resource";
                    case HttpStatusCode.Forbidden:
                        return "You_are_not_authorized_to_access_this_page_";
                    case HttpStatusCode.NotFound:
                        return "The_requested_resource_is_not_found__please_update_the_program";
                }
                return ((UxException)exception).Message;
            }

            return exception.MostInner().Message;
        }

        public static Exception MostInner(this Exception exception)
        {
            if (exception == null)
                return null;

            while (exception.InnerException != null) exception = exception.InnerException;
            return exception;
        }

        public static void Done(this Operation operation, Action action = null, Action alternativeAction = null)
        {   
            if (operation.Success)
                action?.Invoke();
            else 
                alternativeAction?.Invoke();
        }
    }
}
