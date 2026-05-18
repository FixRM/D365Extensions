using D365Extensions.Tests.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D365Extensions.Tests
{
    [TestClass()]
    public class AttributeCollectionExtensionsTests
    {
        [TestMethod()]
        public void ShouldContainNoDataTest()
        {
            //Setup
            var entity = new Account
            {
                Id = Guid.NewGuid(),
            };

            //Act
            var hasData = entity.Attributes.ContainsData();

            //Assert
            Assert.IsFalse(hasData);
        }

        [TestMethod()]
        public void ShouldContainDataTest()
        {
            //Setup
            var entity = new Account
            {
                Id = Guid.NewGuid(),
                Name = null,
            };

            //Act
            var hasData = entity.Attributes.ContainsData();

            //Assert
            Assert.IsTrue(hasData);
        }
    }
}