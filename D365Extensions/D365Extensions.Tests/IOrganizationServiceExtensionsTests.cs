using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FakeXrmEasy;
using D365Extensions.Tests.Entities;
using System.Reflection;

namespace D365Extensions.Tests;

[TestClass()]
public class IOrganizationServiceExtensionsTests
{
    [TestMethod()]
    public void UpsertTest()
    {
        //Setup
        var context = new XrmFakedContext();
        context.EnableProxyTypes(Assembly.GetExecutingAssembly());

        var service = context.GetOrganizationService();

        var entity = new Entity(Account.EntityLogicalName);

        //Act
        var reference = service.Upsert(entity);

        //Assert
        var actualEntity = context.CreateQuery(Account.EntityLogicalName).Single();

        Assert.AreEqual(reference, actualEntity.ToEntityReference());
    }

    [TestMethod()]
    public void UpsertWithOutTest()
    {
        //Setup
        var context = new XrmFakedContext();
        context.EnableProxyTypes(Assembly.GetExecutingAssembly());

        var service = context.GetOrganizationService();

        var entity = new Entity(Account.EntityLogicalName);

        //Act
        var reference = service.Upsert(entity, out var isCreated);

        //Assert
        var actualEntity = context.CreateQuery(Account.EntityLogicalName).Single();

        Assert.AreEqual(reference, actualEntity.ToEntityReference());
        Assert.IsTrue(isCreated);
    }
}