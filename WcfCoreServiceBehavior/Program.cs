using Behaviour;
using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;

var builder = WebApplication.CreateBuilder(args);

// Register CoreWCF
builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

builder.Services.AddSingleton<IServiceBehavior, LoggingServiceBehavior>();
builder.Services.AddSingleton<IEndpointBehavior, LoggingEndpointBehavior>();

var app = builder.Build();

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<Service1>(serviceOptions =>
    {
        serviceOptions.BaseAddresses.Add(
            new Uri("http://localhost:58271"));
    });

    serviceBuilder.AddServiceEndpoint<Service1, IService1>(
        new BasicHttpBinding(),
        "/Service1.svc",
        endpointOptions =>
        {
            // Attach EndpointBehavior
            endpointOptions.EndpointBehaviors.Add(
                app.Services.GetRequiredService<IEndpointBehavior>());
        });
    serviceBuilder.ConfigureServiceHostBase<Service1>(host =>
    {
        var smb = host.Description.Behaviors.Find<ServiceMetadataBehavior>();
        smb.HttpGetEnabled = true;
    });
});

app.Run();
