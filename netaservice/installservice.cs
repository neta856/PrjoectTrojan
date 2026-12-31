using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace netaservice
{
    internal class installservice
    {
        public void RunCommend()
        {
            // check if the service is exist - return 0 , but return 0 also when its exist and stopped
            ProcessStartInfo check = new ProcessStartInfo
            {
                FileName = "sc.exe",
                Arguments = "query netaservice",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using Process process = Process.Start(check);
            process.WaitForExit();
            if (process.ExitCode != 0)
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c cd /d C:\\Users\\netus\\Documents\\netaserviceProject && netaservice install start",
                    UseShellExecute = true,
                    Verb = "runas",
                    WindowStyle = ProcessWindowStyle.Hidden,
                };
                Process.Start(psi);
            }
        }
    }
}
