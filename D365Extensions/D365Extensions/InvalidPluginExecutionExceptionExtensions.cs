using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Xrm.Sdk
{
    public static class InvalidPluginExecutionExceptionExtensions
    {
        /// <summary>
        /// Gets InvalidPluginExecutionException with inner exception that can be safely serialized in sandbox environment.
        /// 
        /// Otherwise you will get confusing "Request for the permission of type 'System.Security.Permissions.SecurityPermission" 
        /// instead of real error message.
        /// </summary>
        /// <param name="message">Error message that will be returned to the user</param>
        public static InvalidPluginExecutionException ToInvalidPluginExecutionException(this Exception exception, string message)
        {
            if (exception is Win32Exception win32Exception)
            {
                exception = new Exception(win32Exception.Message);
                exception.Source = win32Exception.Source;
                exception.Data.Add("ErrorCode", win32Exception.ErrorCode);
                exception.Data.Add("NativeErrorCode", win32Exception.NativeErrorCode);
            }
            else if (exception is ExternalException nativeException)
            {
                exception = new Exception(nativeException.Message);
                exception.Source = nativeException.Source;
                exception.Data.Add("ErrorCode", nativeException.ErrorCode);
            }

            return new InvalidPluginExecutionException(message, exception);
        }
    }
}
