using D365Extensions;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.Xrm.Sdk
{
    public static class EntityExtensions
    {
        /// <summary>
        /// Simplifies getting values from Entity.FormattedValues collection
        /// <param name="attributeLogicalName">Attribute name</param>
        /// <returns>Attribute formatted value</returns>
        [Obsolete("Use GetFormattedValue")]
        public static string GetFormatedValue(this Entity entity, string attributeLogicalName)
        {
            return GetFormattedValue(entity, attributeLogicalName);
        }

        /// <summary>
        /// Simplifies getting values from Entity.FormattedValues collection
        /// <param name="attributeLogicalName">Attribute name</param>
        /// <returns>Attribute formatted value</returns>
        public static string GetFormattedValue(this Entity entity, string attributeLogicalName)
        {
            CheckParam.CheckForNull(attributeLogicalName, nameof(attributeLogicalName));

            entity.FormattedValues.TryGetValue(attributeLogicalName, out string outValue);
            return outValue;
        }

        /// <summary>
        /// Simplifies getting values from Entity.FormattedValues collection
        /// <param name="attributeLogicalName">Attribute name</param>
        /// <param name="attributeLogicalName">Entity alias</param>
        /// <returns>Attribute formatted value</returns>
        [Obsolete("Use GetFormattedValue")]
        public static string GetFormatedValue(this Entity entity, string attributeLogicalName, string alias)
        {
            return GetFormattedValue(entity, attributeLogicalName, alias);
        }

        /// <summary>
        /// Simplifies getting values from Entity.FormattedValues collection
        /// <param name="attributeLogicalName">Attribute name</param>
        /// <param name="attributeLogicalName">Entity alias</param>
        /// <returns>Attribute formatted value</returns>
        public static string GetFormattedValue(this Entity entity, string attributeLogicalName, string alias)
        {
            CheckParam.CheckForNull(attributeLogicalName, nameof(attributeLogicalName));
            CheckParam.CheckForNull(attributeLogicalName, nameof(alias));

            entity.FormattedValues.TryGetValue($"{alias}.{attributeLogicalName}", out string outValue);
            return outValue;
        }

        /// <summary>
        /// Simplifies getting values from linked entities attributes wrapped in AliasedValue class
        /// This kind of attributes can be queried by FetchExpression or QueryExpression using Linked Entities 
        /// </summary>
        /// <typeparam name="T">Attribute value type</typeparam>
        /// <param name="attributeLogicalName">Optional. Attribute logical name</param>
        /// <param name="alias">>Entity alias used in LinkedEntity definition</param>
        /// <returns>Attribute value</returns>
        public static T GetAliasedValue<T>(this Entity entity, String attributeLogicalName, String alias)
        {
            CheckParam.CheckForNull(alias, nameof(alias));

            String aliasedAttributeName = attributeLogicalName != null ? alias + "." + attributeLogicalName : alias;
            AliasedValue aliasedValue = entity.GetAttributeValue<AliasedValue>(aliasedAttributeName);

            if (aliasedValue != null)
            {
                return (T)aliasedValue.Value;
            }
            else
            {
                return default;
            }
        }

        /// <summary>
        /// Simplifies getting multiple linked entity attributes by allocating them to separate Entity
        /// </summary>
        /// <param name="entityLogicalName">Logical name of linked Entity</param>
        /// <param name="alias">Entity alias used in LinkedEntity definition</param>
        /// <returns>Entity with specified logical name that contains all attribute values with specified alias</returns>
        public static Entity GetAliasedEntity(this Entity entity, string entityLogicalName, string alias = null)
        {
            CheckParam.CheckForNull(entityLogicalName, nameof(entityLogicalName));

            /// Use LogicalName as alias if it is not specified
            string aliasPrefix = (alias ?? entityLogicalName) + ".";

            Entity aliasedEntity = new Entity(entityLogicalName);

            foreach (var a in entity.Attributes)
            {
                if (a.Value is AliasedValue av && a.Key.StartsWith(aliasPrefix))
                {
                    aliasedEntity.Attributes.Add(av.AttributeLogicalName, av.Value);

                    if (av.IsPrimaryKey()) aliasedEntity.Id = av.GetValue<Guid>();
                }
            }

            foreach (var f in entity.FormattedValues)
            {
                if (f.Key.StartsWith(aliasPrefix))
                {
                    aliasedEntity.FormattedValues.Add(GetAttributePart(f.Key), f.Value);
                }
            }


            return aliasedEntity;
        }

        private static string GetAttributePart(string name)
        {
            return name.Substring(name.IndexOf(".") + 1);
        }

        /// <summary>
        /// Generic version of GetAliasedEntity
        /// </summary>
        /// <param name="entityLogicalName">Logical name of linked Entity</param>
        /// <param name="alias">Entity alias used in LinkedEntity definition</param>
        /// <returns></returns>
        [Obsolete("Use public T GetAliasedEntity<T>(String alias = null) where T : Entity; method instead")]
        public static T GetAliasedEntity<T>(this Entity entity, String entityLogicalName, String alias = null) where T : Entity
        {
            return GetAliasedEntity(entity, entityLogicalName, alias).ToEntitySmart<T>();
        }

        /// <summary>
        /// Generic version of GetAliasedEntity
        /// </summary>
        /// <param name="alias">Entity alias used in LinkedEntity definition</param>
        /// <returns></returns>
        public static T GetAliasedEntity<T>(this Entity entity, String alias = null) where T : Entity
        {
            return GetAliasedEntity(entity, LogicalName.GetName<T>(), alias).ToEntitySmart<T>();
        }

        /// <summary>
        /// Add attributes form source Entity if they don't exist in target Entity
        /// </summary>
        /// <param name="source">Entity to take attributes form </param>
        /// <param name="newRefs">Create new EntityReference values instead of taking from source entity. In rare cases, messages like MergeRequest can fail if entityReference.Name is specified</param>
        public static void MergeAttributes(this Entity target, Entity source, bool newRefs = false)
        {
            if (source != null)
            {
                foreach (var attribute in source.Attributes)
                {
                    if (target.Attributes.ContainsKey(attribute.Key)) continue;

                    if (newRefs && attribute.Value is EntityReference reference)
                    {
                        var newReference = new EntityReference()
                        {
                            Id = reference.Id,
                            LogicalName = reference.LogicalName,
                            KeyAttributes = reference.KeyAttributes,
                            RowVersion = reference.RowVersion,
                        };

                        target.Attributes.Add(attribute.Key, newReference);
                    }
                    else
                    {
                        target.Attributes.Add(attribute);
                    }
                }

                foreach (var formattedValue in source.FormattedValues)
                {
                    if (target.FormattedValues.ContainsKey(formattedValue.Key)) continue;

                    target.FormattedValues.Add(formattedValue);
                }
            }
        }

        /// <summary>
        /// Safely sets attribute value
        /// </summary>
        /// <param name="value"></param>
        /// <returns>true if new attribute added</returns>
        [Obsolete("blame on me, use entity[] to set values")]
        public static bool SetAttributeValue(this Entity entity, String name, Object value)
        {
            if (entity.Contains(name))
            {
                entity[name] = value;
                return false;
            }
            else
            {
                entity.Attributes.Add(name, value);
                return true;
            }
        }

        /// <summary>
        /// As it turns out, OOB ToEntityReference is not copying KeyAttributes collection
        /// New parameter has to be added to be valid override of ToEntityReference
        /// </summary>
        /// <param name="withKeys">Copy KeyAttributes collection</param>
        /// <returns></returns>
        public static EntityReference ToEntityReference(this Entity entity, bool withKeys)
        {
            var reference = entity.ToEntityReference();

            if (withKeys == true)
            {
                reference.KeyAttributes = entity.KeyAttributes;
            }

            return reference;
        }

        /// <summary>
        /// Gets an entity reference for this entity instance.
        /// </summary>
        /// <typeparam name="T">Entity type</typeparam>
        /// <returns></returns>
        public static EntityReference<T> ToEntityReference<T>(this Entity entity) where T : Entity
        {
            CheckParam.CheckEntityType<T>(entity.LogicalName);

            var reference = new EntityReference<T>()
            {
                Id = entity.Id,
                KeyAttributes = entity.KeyAttributes,
                RowVersion = entity.RowVersion,
            };

            return reference;
        }

        /// <summary>
        /// Returns Entity string representation
        /// </summary>
        /// <returns></returns>
        public static string ToTraceString(this Entity entity)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendEntity(entity);

            return sb.ToString();
        }

        /// <summary>
        /// Remove attributes form target Entity if they have the same value in source Entity
        /// 
        /// Note that EntityCollection attributes are compared only by Entity Id's
        /// </summary>
        /// <param name="source">Entity to compare attributes with</param>
        public static void RemoveUnchanged(this Entity target, Entity source)
        {
            CheckParam.CheckForNull(source, nameof(source));

            foreach (var key in target.Attributes.Keys.ToArray())
            {
                object tValue = target[key];

                if (!target.Id.Equals(tValue) && AreEqual(tValue, source.GetAttributeValue<object>(key)))
                {
                    target.Attributes.Remove(key);
                }
            }
        }

        /// <summary>
        /// Creates a copy of given Entity
        /// 
        /// Note that RowVersion, EntityState, ExtensionData and RelatedEntities are not copied
        /// </summary>
        /// <returns>Entity copy</returns>
        public static T Clone<T>(this T entity) where T : Entity, new()
        {
            var clone = new T();
            clone.FormattedValues.AddRange(entity.FormattedValues);
            clone.Attributes.AddRange(entity.Attributes);
            clone.KeyAttributes.AddRange(entity.KeyAttributes);
            clone.LogicalName = entity.LogicalName;
            //it is called last to avoid adding duplicate key to Attributes collection
            clone.Id = entity.Id;

            return clone;
        }

        /// <summary>
        /// Create ColumnSet based on entity attributes keys
        /// </summary>
        /// <returns>ColumnSet to retrieve entity</returns>
        public static ColumnSet ToColumnSet(this Entity entity)
        {
            var columnSet = new ColumnSet();
            columnSet.Columns.AddRange(entity.Attributes.Keys);

            return columnSet;
        }

        /// <summary>
        /// Update target entity attributes with values from source entity and REMOVE values that didn't change
        /// </summary>
        /// <param name="source">Changed entity instance</param>
        /// <param name="removeUnchanged">Default: true. Set this parameter to false if you want to keep attribute values that had not changed</param>
        /// <param name="newRefs">Create new EntityReference values instead of taking from source entity. In rare cases, messages like MergeRequest can fail if entityReference.Name is specified</param>
        public static void ApplyChanges(this Entity target, Entity source, bool removeUnchanged = true, bool newRefs = false)
        {
            CheckParam.CheckForNull(source, nameof(source));

            foreach (var key in source.Attributes.Keys)
            {
                object tValue = target.GetAttributeValue<object>(key);
                object sValue = source[key];

                //we should skip primary attribute
                if (target.Id.Equals(tValue)) continue;
 
                if (removeUnchanged && AreEqual(sValue, tValue))
                {
                    target.Attributes.Remove(key);
                }
                else if (newRefs && sValue is EntityReference reference)
                {
                    var newReference = new EntityReference()
                    {
                        Id = reference.Id,
                        LogicalName = reference.LogicalName,
                        KeyAttributes = reference.KeyAttributes,
                        RowVersion = reference.RowVersion,
                    };

                    target[key] = newReference;
                }
                else
                {
                    target[key] = sValue;
                }
            }
        }

        /// <summary>
        /// Gets ActivityParty assosiated with entity
        /// </summary>
        public static T ToActivityParty<T>(this Entity entity) where T : Entity, new()
        {
            CheckParam.IsActivityParty<T>();

            return new T
            {
                ["partyid"] = entity.ToEntityReference(),
            };
        }

        /// <summary>
        /// Gets ActivityParty enumeration assosiated with entity
        /// </summary>
        public static IEnumerable<T> ToActivityParties<T>(this Entity entity) where T : Entity, new()
        {
            yield return entity.ToActivityParty<T>();
        }

        /// <summary>
        /// Gets ActivityParty assosiated with entity
        /// </summary>
        public static Entity ToActivityParty(this Entity entity)
        {
            return new Entity()
            {
                LogicalName = "activityparty",
                ["partyid"] = entity.ToEntityReference()
            };
        }

        /// <summary>
        /// Gets ActivityParty collection assosiated with entity
        /// </summary>
        public static EntityCollection ToActivityParties(this Entity entity)
        {
            return new EntityCollection
            {
                EntityName = "activityparty",
                Entities = { entity.ToActivityParty() }
            };
        }

        /// <summary>
        /// Returns true if AttributeCollection contains attributes other than primary key
        /// </summary>
        public static bool ContainsData(this Entity entity)
        {
            return entity.Attributes.Any(a=> !entity.Id.Equals(a.Value));
        }

        internal static bool AreEqual(object sValue, object tValue)
        {
            if (tValue == null && sValue == null)
                return true;

            var obj = sValue ?? tValue;

            switch (obj)
            {
                // Guid (not EntityReference) attributes are used for primary keys or different internal staff
                // such as address1(2,3)_addressid, entityimageid, businessprocessflowinstanceid, processid, stageid,
                // azureactivedirectoryobjectid, conversationtrackingid, privilegeusergroupid, etc
                // You got it. Most likely, this attributes will be ignored during Update, otherwise they should be
                // used with care and be set manually
                //case Guid _:
                //    return false;

                // BigInt (long) attributes are internal only according to documentation
                // We don't want to break EntityImage_Timestamp or other internal stuff. 
                //case long _:
                //    return false;

                // EntityImage attributes are byte arrays (byte[]) while Annotation bodies are strings
                // Technically we should use EntityImage_Timestamp (BigInt/long) attribute to check if there are changes
                // Note that v9.1+ file & image attributes can't be compared this way
                case byte[] _:
                    return ByteArraysAreEqual((byte[])tValue, (byte[])sValue);

                // EntityCollection attributes are almost always PartyList's (with rare exceptions such as CalendarRules)
                // ActivityParty entities are mostly immutable, its attributes can't be changed with UI, the only thing
                // that can be changed is a list of parties itself
                case EntityCollection _:
                    return CollectionsAreEqual((EntityCollection)tValue, (EntityCollection)sValue);

                default:
                    //return tValue?.Equals(sValue) == true;
                    return Equals(tValue, sValue);
            }
        }

        private static bool ByteArraysAreEqual(byte[] b1, byte[] b2)
        {
            if (b1 == null && b2 == null)
                return true;

            if (b1 == null ^ b2 == null)
                return false;

            if (b1.Length != b2.Length)
                return false;

            return b1.SequenceEqual(b2);
        }

        private static bool CollectionsAreEqual(EntityCollection tValue, EntityCollection sValue)
        {
            if (tValue == null && sValue == null)
                return true;

            if (tValue == null ^ sValue == null)
                return false;

            if (tValue.Entities.Count != sValue.Entities.Count)
                return false;

            // we expect short lists, so sorting shouldn't be too expensive
            var tIds = tValue.Entities.Select(e => e.Id).OrderBy(id => id);
            var sIds = sValue.Entities.Select(e => e.Id).OrderBy(id => id);

            return tIds.SequenceEqual(sIds);
        }

        /// <summary>
        /// If ProxyTypesAssemblyAttribute is present, entities will be deserialized as corresponding early
        /// bound types. That means that entites can be simply casted to T instead of calling .ToEntity<T>.
        /// It may not be a case if one use OrganizationServiceProxy without caling .EnableProxyTypes() method,
        /// but it is a kind of outdated API (which is still used internally by modern ones).
        /// 
        /// In its turn, ToEntity<T> ALWAYS return a new object even if type of T matches with initial type 
        /// of the entity. More than that, if you call ToEntity<Entity> it will not cast object to parent type, 
        /// it will create new instance of Entity (but in slightly more efficient way comparing to child types).
        /// 
        /// I believe there was a reason for that decision, but "casted" objects still share same references to
        /// ALL internal properties as the original entity. In the same time, they are not reference equal.
        /// There might be some edge cases there it may make sense, but not in the case of this library.
        /// 
        /// It may be fixed in newer SDK versions but it was a case for Microsoft.PowerPlatform.Dataverse.Client 
        /// v1.0.1 and previous versions.
        /// </summary>
        internal static T ToEntitySmart<T>(this Entity entity) where T : Entity
        {
            CheckParam.CheckForNull(entity, nameof(entity));

            //If entity and T represent the same type, or entity is derived from T directly or indirectly
            if (typeof(T).IsAssignableFrom(entity.GetType()))
                return entity as T;

            // this will create new object
            return entity.ToEntity<T>();
        }
    }
}