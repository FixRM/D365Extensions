using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Xrm.Sdk
{
    public static class AttributeCollectionExtensions
    {
        /// <summary>
        /// Returns true if AttributeCollection contains attributes other than primary key
        /// </summary>
        /// <param name="attributes"></param>
        /// <returns></returns>
        public static bool ContainsData(this AttributeCollection attributes)
        {
            return attributes.Where(a => a.Value?.GetType() != typeof(Guid)).Any();
        }
    }
}
