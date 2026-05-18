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

namespace Microsoft.Xrm.Sdk.Tests
{
    [TestClass()]
    public class IOrganizationServiceUpdateExtensionsTests
    {
        [TestMethod()]
        public void UpdateTest()
        {
            //Setup
            var account = new Account()
            {
                Id = Guid.NewGuid(),
                Name = "FixRM"
            };

            var context = new XrmFakedContext();
            context.Initialize(account);

            var service = context.GetOrganizationService();

            //Act
            service.Update(account, ConcurrencyBehavior.IfRowVersionMatches, suppressDuplicateDetection: false);

            //Assert
            A.CallTo(() => service.Execute(A<UpdateRequest>
                .That.Matches(r => r.Target == account)))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => service.Execute(A<UpdateRequest>
                .That.Matches(r => r.ConcurrencyBehavior == ConcurrencyBehavior.IfRowVersionMatches)))
                .MustHaveHappenedOnceExactly();

            A.CallTo(() => service.Execute(A<UpdateRequest>
                .That.Matches(r => false.Equals(r["SuppressDuplicateDetection"]))))
                .MustHaveHappenedOnceExactly();
        }
    }
}