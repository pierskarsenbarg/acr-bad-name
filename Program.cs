using Pulumi.AzureNative.Resources;
using Pulumi.AzureNative.ContainerRegistry;
using SkuArgs = Pulumi.AzureNative.ContainerRegistry.Inputs.SkuArgs;

return await Pulumi.Deployment.RunAsync(() =>
{
    var resourceGroup = new ResourceGroup("resourceGroup");

    var registry = new Registry("snqawpscpmsharedacr", new()
    {
        RegistryName = "snqawpscpmsharedacr",
        ResourceGroupName = resourceGroup.Name,
        Sku = new SkuArgs
        {
            Name = "Basic"
        }
    });
});