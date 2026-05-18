using D365Extensions.Tests.Entities;
using FakeItEasy;
using FakeXrmEasy;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D365Extensions.Tests
{
    [TestClass()]
    public class IOrganizationServiceCreateExtensionsTests
    {
        [TestMethod()]
        public void CreateTest()
        {
            //Setup
            var entity = new Entity(Account.EntityLogicalName);

            var context = new XrmFakedContext();

            var service = context.GetOrganizationService();

            //Act
            service.Create(entity, suppressDuplicateDetection: false);

            //Assert
            A.CallTo(() => service.Execute(A<CreateRequest>
                .That.Matches(r => r.Target == entity)))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => service.Execute(A<CreateRequest>
                .That.Matches(r => false.Equals(r["SuppressDuplicateDetection"]))))
                .MustHaveHappenedOnceExactly();
        }
    }
}