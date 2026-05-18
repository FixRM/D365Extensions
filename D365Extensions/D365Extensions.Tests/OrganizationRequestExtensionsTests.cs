using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xrm.Sdk.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Xrm.Sdk.Messages.Tests
{
    [TestClass()]
    public class OrganizationRequestExtensionsTests
    {
        [TestMethod()]
        public void SuppressDuplicateDetectionOnCreateTest()
        {
            //Setup
            var request = new CreateRequest();

            //Act
            request.SuppressDuplicateDetection();

            //Assert
            Assert.IsFalse(request.Parameters.GetValue<bool>("SuppressDuplicateDetection"));
        }

        [TestMethod()]
        public void SuppressDuplicateDetectionOnUpdateTest()
        {
            //Setup
            var request = new UpdateRequest();

            //Act
            request.SuppressDuplicateDetection();

            //Assert
            Assert.IsFalse(request.Parameters.GetValue<bool>("SuppressDuplicateDetection"));
        }
    }
}