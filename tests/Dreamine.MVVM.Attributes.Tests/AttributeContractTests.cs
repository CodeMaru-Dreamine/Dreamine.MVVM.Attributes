using System.Reflection;
using Dreamine.MVVM.Attributes;
using Xunit;

namespace Dreamine.MVVM.Attributes.Tests;

public sealed class AttributeContractTests
{
    [Fact]
    public void PropertyAttribute_PreservesOptionalName()
    {
        Assert.Null(new DreaminePropertyAttribute().PropertyName);
        Assert.Equal("Title", new DreaminePropertyAttribute("Title").PropertyName);
    }

    [Fact]
    public void CommandAttribute_DefaultAndConfiguredValuesRoundTrip()
    {
        var attribute = new DreamineCommandAttribute
        {
            BindTo = "Result",
            CommandName = "LoadCommand",
            CanExecute = "CanLoad"
        };

        Assert.Null(attribute.TargetMethod);
        Assert.Equal("Result", attribute.BindTo);
        Assert.Equal("LoadCommand", attribute.CommandName);
        Assert.Equal("CanLoad", attribute.CanExecute);
    }

    [Fact]
    public void CommandAttribute_TargetConstructorValidatesAndStoresName()
    {
        Assert.Equal("Service.Load", new DreamineCommandAttribute("Service.Load").TargetMethod);
        Assert.Throws<ArgumentNullException>(() => new DreamineCommandAttribute(null!));
    }

    [Fact]
    public void ModelPropertyAttribute_ValidatesAndStoresName()
    {
        Assert.Null(new DreamineModelPropertyAttribute().ModelPropertyName);
        Assert.Equal("Name", new DreamineModelPropertyAttribute("Name").ModelPropertyName);
        Assert.Throws<ArgumentNullException>(() => new DreamineModelPropertyAttribute(null!));
    }

    [Fact]
    public void EventAndModelAttributes_PreserveOptionalNames()
    {
        Assert.Null(new DreamineEventAttribute().PropertyName);
        Assert.Equal("Events", new DreamineEventAttribute("Events").PropertyName);
        Assert.Null(new DreamineModelAttribute().PropertyName);
        Assert.Equal("Model", new DreamineModelAttribute("Model").PropertyName);
    }

    [Fact]
    public void EntryAttribute_CanBeCreated()
    {
        Assert.IsType<DreamineEntryAttribute>(new DreamineEntryAttribute());
    }

    [Theory]
    [InlineData(typeof(DreamineCommandAttribute), AttributeTargets.Method)]
    [InlineData(typeof(DreamineEntryAttribute), AttributeTargets.Class)]
    [InlineData(typeof(DreamineEventAttribute), AttributeTargets.Class | AttributeTargets.Field)]
    [InlineData(typeof(DreamineModelAttribute), AttributeTargets.Class | AttributeTargets.Field)]
    [InlineData(typeof(DreamineModelPropertyAttribute), AttributeTargets.Field)]
    [InlineData(typeof(DreaminePropertyAttribute), AttributeTargets.Field)]
    public void AttributeUsage_IsStable(Type attributeType, AttributeTargets expectedTargets)
    {
        var usage = attributeType.GetCustomAttribute<AttributeUsageAttribute>();

        Assert.NotNull(usage);
        Assert.Equal(expectedTargets, usage.ValidOn);
        Assert.False(usage.AllowMultiple);
        Assert.False(usage.Inherited);
    }
}
