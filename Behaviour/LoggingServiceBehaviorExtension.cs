using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Configuration;
using System.Web;

namespace Behaviour
{
    public class LoggingServiceBehaviorExtension : BehaviorExtensionElement
    {
        // Tells WCF which behavior this extension represents
        public override Type BehaviorType
            => typeof(LoggingServiceBehavior);

        // Creates an instance of the behavior
        protected override object CreateBehavior()
        {
            return new LoggingServiceBehavior();
        }
    }
}