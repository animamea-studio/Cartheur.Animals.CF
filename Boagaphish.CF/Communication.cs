using System;
using System.Threading;

namespace Boagaphish.CF
{
    public class Communication
    {
        public static SerialPort Serial;
        public static Boolean ResponseReceived = false;

        public static void Run()
        {
            byte[] wakeUp = new byte[1] { 0x62 }; Serial = new SerialPort(SerialPorts.COM1, 9600, Parity.None, 8, StopBits.One); Serial.Open(); Serial.DataReceived += new SerialDataReceivedEventHandler(SerialDataReceived); while (!ResponseReceived) { Serial.Write(wakeUp, 0, wakeUp.Length); Thread.Sleep(1000); } Thread.Sleep(Timeout.Infinite);
        }        
        
        static void SerialDataReceived(object sender, SerialDataReceivedEventArgs e) { byte[] bytes = new byte[1]; ResponseReceived = true; while (Serial.BytesToRead > 0) { Serial.Read(bytes, 0, bytes.Length); } }
    }

    internal class SerialPorts
    {
        public static string COM1;
    }
}
