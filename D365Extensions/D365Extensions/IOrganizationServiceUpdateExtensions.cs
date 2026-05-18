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
        /// Update method override. Accept ConcurrencyBehavior parameter
        /// </summary>
        /// <param name="reference">Entity to update</param>
        public static void Update(this IOrganizationService service, Entity entity, ConcurrencyBehavior concurrencyBehavior)
        {
            CheckParam.CheckForNull(entity, nameof(entity));

            service.Execute(new UpdateRequest()
            {
                Target = entity,
                ConcurrencyBehavior = concurrencyBehavior
            });
        }

        /// <summary>
        /// Update method override. Accept ConcurrencyBehavior and SuppressDuplicateDetection parameters
        /// </summary>
        /// <param name="reference">Entity to update</param>
        public static void Update(this IOrganizationService service, Entity entity, ConcurrencyBehavior concurrencyBehavior, bool suppressDuplicateDetection)
        {
            CheckParam.CheckForNull(entity, nameof(entity));

            var request = new UpdateRequest()
            {
                Target = entity,
                ConcurrencyBehavior = concurrencyBehavior,
                ["SuppressDuplicateDetection"] = suppressDuplicateDetection
            };

            service.Execute(request);
        }

        /// <summary>
        /// Update method override. Accept UpdateRequest
        /// </summary>
        /// <param name="request">Request to execute</param>
        public static void Update(this IOrganizationService service, UpdateRequest request)
        {
            CheckParam.CheckForNull(request, nameof(request));

            service.Execute(request);
        }
    }
}
