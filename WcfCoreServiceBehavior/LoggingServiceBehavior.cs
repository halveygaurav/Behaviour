using CoreWCF;
using CoreWCF.Channels;
using CoreWCF.Description;
using System.Collections.ObjectModel;

namespace Behaviour
{
    public class LoggingServiceBehavior : IServiceBehavior
    {
        // Runs when service host is created
        public void ApplyDispatchBehavior(
            ServiceDescription serviceDescription,
            ServiceHostBase serviceHostBase)
        {
            System.Diagnostics.Trace.WriteLine("Service Behaviour ✅ WCF 4.8 Service has started");
        }

        // Not used now, but REQUIRED to implement
        public void AddBindingParameters(
            ServiceDescription serviceDescription,
            ServiceHostBase serviceHostBase,
            Collection<ServiceEndpoint> endpoints,
            BindingParameterCollection bindingParameters)
        {
        }

        // Not used now, but REQUIRED to implement
        public void Validate(
            ServiceDescription serviceDescription,
            ServiceHostBase serviceHostBase)
        {
        }
    }
}