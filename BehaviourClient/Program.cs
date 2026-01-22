using BehaviourClient.WcfRef;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BehaviourClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var client = new Service1Client();
            string result = client.GetData(42);
            Console.WriteLine(result);
            Console.ReadLine();
        }
    }
}
