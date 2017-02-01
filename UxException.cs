using System;
using System.Net;

namespace Loggy
{
    /// <summary>
    /// UxException
    /// </summary>
    public class UxException : Exception
    {
        public HttpStatusCode StatusCode { get; set; }
        public string ReasonPhrase { get; set; }
        public override string Message { get; }


        public UxException()
        {
            StatusCode = HttpStatusCode.Conflict;
        }

        public UxException(string message) : base(message)
        {
            StatusCode = HttpStatusCode.Conflict;
            Message = message;
        }

        public UxException(string message, Exception inner) : base(message, inner)
        {
            StatusCode = HttpStatusCode.Conflict;
            Message = message;
        }

        public UxException(HttpStatusCode statusCode, string message = default(string), string reasonPhrase = default(string)) : base(reasonPhrase)
        {
            if (!string.IsNullOrEmpty(message))
                Message = message;

            StatusCode = statusCode;
            ReasonPhrase = reasonPhrase;
        }

        public static UxException NotFound(Type obj) => new UxException(obj.Name + " Not Found") {StatusCode = HttpStatusCode.NotFound};
    }

    

 
}
