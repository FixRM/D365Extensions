using D365Extensions;
using Microsoft.Xrm.Sdk.Messages;
using System;

namespace Microsoft.Xrm.Sdk
{
    /// <summary>
    /// Extensions for IOrganizationService.Update
    /// </summary>
    public static partial class IOrganizationServiceExtensions
    {
        /// <summary>
        /// Create method override. Accept CreateRequest
        /// </summary>
        /// <param name="request">Request to execute</param>
        public static void Create(this IOrganizationService service, CreateRequest request)
        {
            CheckParam.CheckForNull(request, nameof(request));

            service.Execute(request);
        }

        /// <summary>
        /// Create method override. Accept CreateRequest
        /// </summary>
        /// <param name="request">Request to execute</param>
        public static void Create(this IOrganizationService service, Entity target, bool suppressDuplicateDetection)
        {
            CheckParam.CheckForNull(target, nameof(target));

            var request = new CreateRequest
            {
                Target = target,
                ["SuppressDuplicateDetection"] = suppressDuplicateDetection,
            };

            service.Execute(request);
        }
    }
}
