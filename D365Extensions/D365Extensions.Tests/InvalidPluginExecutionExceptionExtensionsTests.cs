using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace D365Extensions.Tests
{
    [TestClass()]
    public class InvalidPluginExecutionExceptionExtensionsTests
    {
        [TestMethod()]
        public void ShouldNotCreateNewException()
        {
            //Setup
            var expectedErrorText = "All fine!";
            var error = new ArgumentException("Oh my God");

            //Act
            var ipxe = error.ToInvalidPluginExecutionException(expectedErrorText);

            //Assert
            Assert.AreEqual(expectedErrorText, ipxe.Message);
            Assert.AreEqual(error, ipxe.InnerException);
        }

        [TestMethod()]
        public void ShouldCreateNewException()
        {
            //Setup
            var expectedErrorText = "All fine!";
            var error = new Win32Exception(42, "Oh my God");

            //Act
            var ipxe = error.ToInvalidPluginExecutionException(expectedErrorText);

            //Assert
            Assert.AreEqual(expectedErrorText, ipxe.Message);
            Assert.AreNotEqual(error, ipxe.InnerException);
            Assert.AreEqual(error.Message, ipxe.InnerException.Message);
            Assert.AreEqual(error.Source, ipxe.InnerException.Source);
            Assert.AreEqual(error.NativeErrorCode, ipxe.InnerException.Data["NativeErrorCode"]);
        }

        [TestMethod()]
        public void ShouldCreateNewException2()
        {
            //Setup
            var expectedErrorText = "All fine!";
            var error = new ExternalException("Oh my God", 42);

            //Act
            var ipxe = error.ToInvalidPluginExecutionException(expectedErrorText);

            //Assert
            Assert.AreEqual(expectedErrorText, ipxe.Message);
            Assert.AreNotEqual(error, ipxe.InnerException);
            Assert.AreEqual(error.Message, ipxe.InnerException.Message);
            Assert.AreEqual(error.Source, ipxe.InnerException.Source);
            Assert.AreEqual(error.ErrorCode, ipxe.InnerException.Data["ErrorCode"]);
        }
    }
}