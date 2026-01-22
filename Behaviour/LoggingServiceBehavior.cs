using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.Web;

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