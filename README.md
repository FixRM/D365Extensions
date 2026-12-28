[![NuGet version (D365Extensions)](https://img.shields.io/nuget/v/D365Extensions.svg?style=flat-square)](https://www.nuget.org/packages/D365Extensions/) [![Build Status](https://dev.azure.com/fixrm/FixRM/_apis/build/status/D365Extensions%20YAML?branchName=master)](https://dev.azure.com/fixrm/FixRM/_build/latest?definitionId=20&branchName=master) [![Conventional Commits](https://img.shields.io/badge/Conventional%20Commits-1.0.0-yellow.svg)](https://conventionalcommits.org)

# D365Extensions

A collection of extension methods and classes for Microsoft Dynamics CRM/D365 CE/Dataverse SDK types.

## Setup

All extension methods are declared in the same namespace as related SDK types. No additional `using` statements required.

## What's new

[Semantic Versioning](https://semver.org) is used since v1.1.0. For version history please refer to [CHANGELOG.md](CHANGELOG.md)

## Extensions

### [Query Extensions](../../wiki/Query-Extensions)

Set of extension methods and classes to support expression-style/LINQ syntax while using `QueryExpression`/`QueryByAttribute` under the hood:

```C#
// All `extention` types can be casted to OOB conterpart
QueryExpression query = new QueryExpression<Account>
{
    Criteria =
    {
        Conditions =
        {
            // Use expression syntax to awoid typos
            new ConditionExpression<Account>(a=> a.TickerSymbol, ConditionOperator.Equal, "FixRM")
        }
    },
    // Use anonimous types to pass multiple parameters
    ColumnSet = new ColumnSet<Account>(a => new { a.AccountNumber, a.Name })
};
```

### [IOrganizationService Extensions](../../wiki/IOrganizationService-Extensions)

Simplifies paging, batching, using alternative keys and more:

```C#
// Will be executed only after enumeration
IEnumerable<Account> results = service.RetrieveMultiple<Account>(query, (EntityCollection page) => { /*optional page retrieved callback*/ });

var requests = results.Select(a => new DeleteRequest() { Target = a.ToEntityReference() });

// Will be executed in batch and only after enumeration
var responses = service.Execute(requests, batchSize: 100, new ExecuteMultipleSettings(), (OrganizationRequestCollection req, ExecuteMultipleResponse resp) => { /*optional batch executed callback*/ });
```

### [Entity Extensions](../../wiki/Entity-Extensions)

Simplifies dealing with `Attributes` collection, `Aliased` and `Formated` values and more:

```C#
//Remove unganged attributes
target.RemoveUnchanged(source);

//Add attributes from source if they don't exisit in target
target.MergeAttributes(source);

//Update target with source attributes (and remove unchanged)
target.ApplyChanges(source);

//Get value of linked entity attribute
var value = target.GetAliasedValue<string>("name", "a1");

//Get all attributes of linked entity
var joined = target.GetAliasedEntity<Account>("a1");
```

### [IPluginExecutionContext Extensions](../../wiki/IPluginExecutionContext-Extensions)

Simplifies working with parameters and images:

```C#

// Get "Target" enriched with attributes from pre-image
var account = context.GetPreTarget<Account>();

// Gets input paramer as the specified type
var id = context.GetInputParameter<T>("Id");

// Gets pre image as the specified type
var image = context.GetPreImage<T>("preImage");

// Simplifies handling of Associate and Disassociate messages
var pairs = context.GetRelatedEntitiesAsTuples("team", "systemuser");
```

### [ITracingService Extensions](../../wiki/ITracingService-Extensions)

Simplifies logging `IPluginExecutionContext`, `ParameterCollection`, `ImageCollection` content and more:

```C#
// Selectively log everything you want:
tracingService.TracePluginContext(context);
tracingService.TraceInputParameters(context);

// ...or use a exception-aware wrapper:
using (var traceContext = serviceProvider.GetPluginExecutionTraceContext()
{
    //this will come after plugin context
    traceContext.Trace("test message");

    //by default we will trace only if error occurs
    throw new InvalidPluginExecutionException();
}
```

you will get somehing like the following if your plugin throws:

```
MessageName: "Create"
Stage: 0
PrimaryEntityId: "{GUID}"
PrimaryEntityName: "{entityName}"
UserId: "{GUID}"
InitiatingUserId: "{GUID}"
Depth: 1
Mode: 0
test message
```

### [Other Extensions](../../wiki/Other-extensions)
Extension methods for `EntityReference`, `EntityCollection`, `EntityImageCollection`, `CodeActivityContext`, and much more.

## Shipping with plugins

This library is assumed to be used for plugin development. If using ["plug-in packages"](https://learn.microsoft.com/en-us/power-apps/developer/data-platform/build-and-package#dependent-assemblies) is not an option for you, we recommend this tool: [ILRepack.Lib.MSBuild.Task](https://github.com/ravibpatel/ILRepack.Lib.MSBuild.Task)

ILRepack use the same technique as ILMerge but it is build on newer versions of Mono instruments so it is more fast and efficient.

>**Please notice that Microsoft doesn't support ILMerge/ILRepack**

To configure this task your should add `ILRepack.targets` file to you project. File contents should be looking like the following:
```XML
<?xml version="1.0" encoding="utf-8" ?>
<!-- ILRepack -->
<Project xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
  <Target Name="AfterBuild" Condition="'$(BuildingForLiveUnitTesting)' != 'true'">
    <ItemGroup>
      <InputAssemblies Include="$(OutputPath)\$(AssemblyName).dll" />
      <InputAssemblies Include="$(OutputPath)\D365Extensions.dll" />
    </ItemGroup>
    <ILRepack Parallel="true"
              DebugInfo="true"
              InputAssemblies="@(InputAssemblies)"
              LibraryPath="$(OutputPath)"
              KeyFile="$(AssemblyOriginatorKeyFile)"
              OutputFile="$(OutputPath)\$(AssemblyName).Merged.dll" />
  </Target>
</Project>
```

By default assembly level attributes like `[assembly: Microsoft.Xrm.Sdk.Client.ProxyTypesAssemblyAttribute()]` are not merged by `ILRepack`. Consider using `CopyAttributes="true"` argument **if your are using Early Bound types**. Otherwise, all retrieved enities will be deserialized as `Entity` instead of apropriate EB type.

You should use `KeyFile` parameter as your plugin assembly should be signed. We also recommend use `LibraryPath` parameter as shown to avoid merge problems with dependent SDK assemblies.

>**!!! Never merge SDK assemblies in your code. It will cause runtime errors !!!**

Please refer to task documentation for full list of options.

# Contributing

Please fill free to create issue if you find a bug or have an idea. PR's are welcomed as well! :) Help wanted in the following areas:
+ Unit tests. Most of extensions are just wrappers/overrides of SDK classes but as list of extension grows method call chain grows as well. It seems like it's a time to unit test all methods
+ Code documentation. As it turns out, XML code documentation and wiki documentation are very different. Help with updating code doc is appreciated 
