using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.IO.Ports;
using System.Management;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;


namespace SearchSerialPort
{
    public class SerialDevice
    {

        public static SerialPort serial_dev;
        

        
        /// <summary>
        /// VID+PID gets the serial port 
        /// </summary>
        /// <returns></returns>
        public static string searchSerialDevicesRegistry(string match)
        {
            string[] available_spectrometers = SerialPort.GetPortNames();
            ManagementObjectCollection.ManagementObjectEnumerator enumerator = null;
            string commData = "";
            ManagementObjectSearcher mObjs = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM WIN32_PnPEntity");
            try
            {
                enumerator = mObjs.Get().GetEnumerator();
                while (enumerator.MoveNext())
                {
                    ManagementObject current = (ManagementObject)enumerator.Current;

                    if (Strings.InStr(Conversions.ToString(current["Caption"]), "(COM", CompareMethod.Binary) <= 0)
                    {
                        continue;
                    }
                    foreach (var property in current.Properties)
                    {
                        Console.WriteLine(property.Name + ":" + property.Value);
                    }
                    string B = current["Description"].ToString();
                    //if (current["DeviceID"].ToString().Equals(@"FTDIBUS\VID_0413+PID_6111+FTZ6XM7RA\0000"))
                    if (current["Description"].ToString().Contains(match))
                    {
                        int i = current["Name"].ToString().IndexOf("COM");
                        int j = current["Name"].ToString().Length;
                        commData = current["Name"].ToString().Substring(i, j - i - 1);
                        commData = commData.Replace("(", "");
                        commData = commData.Replace(")", "");
                        commData = commData.Trim();
                        break;
                    }

                }
            }
            finally
            {
                if (enumerator != null)
                {
                    enumerator.Dispose();
                }
            }
            return commData;
        }
        public static bool Serial_Open(string dev,int baudrate)
        {
            SerialPort port = new SerialPort();
            port.BaudRate = baudrate;
            port.PortName = dev;
            port.Parity = Parity.None;
            port.DataBits = 8;
            port.StopBits = StopBits.One;
            try
            {
                port.Open();
                serial_dev = port;
                string dd = "";
                //serial_dev.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(DataReceived);
                serial_dev.DataReceived += sDataReceived;
                return true;
            }
            catch
            {
               return false ;
            }
            
        }
        public static void Serial_Send(SerialPort port,   byte[] buffer)
        {
            port.Write(buffer, 0, buffer.Length);
            //port.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.Serial_Send);
        }
        private static void sDataReceived(object sender,System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;
            int len=sp.ReadBufferSize;

            byte[] buf=new byte[len];
            
            //sp.Read(buf, 0, len);

        }

    }
}
