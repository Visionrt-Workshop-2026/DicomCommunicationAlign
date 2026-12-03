using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DICOM_Communication_101
{
    class Program
    {
        static void Main(string[] args)
        {
            string host = "furaon.top"; //My public domain where the DICOM daemon is running (port 4242)
            string address = Dns.GetHostAddresses(host)[0].ToString(); //Convert the domain name to an IP address

            string patID = "ALIGNRT_1"; 
            CEchoTutorial.Run(address);
            CFindTutorial.Run(patID, address);
            CMoveTutorial.Run(patID, address);
        }
    }
}
