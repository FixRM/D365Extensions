using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Xrm.Sdk.Messages
{
    public static class OrganizationRequestExtensions
    {
        /// <summary>
        /// Enables duplicate detection feature
        /// </summary>
        public static void SuppressDuplicateDetection(this CreateRequest request)
        {
            SuppressDuplicateDetection((OrganizationRequest) request);
        }

        /// <summary>
        /// Enables duplicate detection feature
        /// </summary>
        public static void SuppressDuplicateDetection(this UpdateRequest request)
        {
            SuppressDuplicateDetection((OrganizationRequest) request);
        }

        private static void SuppressDuplicateDetection(this OrganizationRequest request)
        {
            request.Parameters.Add("SuppressDuplicateDetection", false);
        }
    }
}
