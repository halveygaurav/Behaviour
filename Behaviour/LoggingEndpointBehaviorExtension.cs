using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Configuration;
using System.Web;

namespace Behaviour
{
    public class LoggingEndpointBehaviorExtension
        : BehaviorExtensionElement
    {
        public override Type BehaviorType
            => typeof(LoggingEndpointBehavior);

        protected override object CreateBehavior()
        {
            return new LoggingEndpointBehavior();
        }
    }
}