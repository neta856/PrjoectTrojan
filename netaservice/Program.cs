using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Topshelf;

namespace netaservice
{
    class Program
    {
        static void Main(string[] args)
        {
            installservice installer = new installservice();
            installer.RunCommend();
            var exitCode = HostFactory.Run(x =>
            {
                x.Service<serviceCode>(s =>
                {
                    s.ConstructUsing(serviceCode => new serviceCode());
                    s.WhenStarted(serviceCode => serviceCode.Start());
                    s.WhenStopped(serviceCode => serviceCode.Stop());
                });

                x.RunAsLocalSystem();

                x.SetServiceName("netaService");
                x.SetDisplayName("netaService");
                x.SetDescription("bla bla bla bla ");

            });
            int exitCodeValue = (int)Convert.ChangeType(exitCode, exitCode.GetTypeCode());
            Environment.ExitCode = exitCodeValue;
        }
    }
}

