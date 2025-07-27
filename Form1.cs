using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
namespace 简易串口助手
{
    public partial class Form1 : Form
    {
        #region
        bool flag_p = false;
        SerialPort serialPorts = new SerialPort();
        public string comData = "";//接收的串口数据
        #endregion
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.port.SelectedIndex = 3;
            this.baud_rate.SelectedIndex = 7;
            this.data_bits.SelectedIndex = 1;
            this.parity_bit.SelectedIndex = 0;
            this.stop_bits.SelectedIndex = 0;
        }

        private void btn_port_Click(object sender, EventArgs e)
        {
            openPort_Click();
        }

        private void openPort_Click()
        {
            if (flag_p)
            {
                this.btn_port.Text = "关闭串口";
                serialPorts.PortName = this.port.Text;
                serialPorts.BaudRate = int.Parse(this.baud_rate.Text);
                serialPorts.DataBits = int.Parse(this.data_bits.Text);
                //serialPorts.Parity = (Parity)int.Parse(this.parity_bit.Text);
                serialPorts.StopBits = (StopBits)int.Parse(this.stop_bits.Text);

                serialPorts.Open();
                serialPorts.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);

                flag_p = false;
            }
            else
            {
                this.btn_port.Text = "打开串口";
                serialPorts.Close();
                flag_p = true;
            }
        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            int bytesToRead = serialPorts.BytesToRead;
            byte[] buffer = new byte[bytesToRead];

            serialPorts.Read(buffer, 0, bytesToRead);

            if (this.radioBtn_str.Checked)
            {
                string receivedData = Encoding.Default.GetString(buffer);
                Control.CheckForIllegalCrossThreadCalls = false;

                if (line_wrap.Checked)
                {
                    this.tBox_tx.Text += receivedData + "\r\n";
                }
                else
                {
                    this.tBox_tx.Text += receivedData;
                }
            }
            else if (this.radioBtn_16hex.Checked)
            {
                if (line_wrap.Checked)
                {
                    this.Invoke(new MethodInvoker(() =>
                    {
                        tBox_tx.Text += byteTohexstr(buffer) + "\r\n";
                        comData = byteTohexstr(buffer);
                    }));

                }
                else
                {
                    this.Invoke(new MethodInvoker(() =>
                    {
                        tBox_tx.Text += byteTohexstr(buffer);
                        comData = byteTohexstr(buffer);
                    }));
                }

                ExtractData(); //提取串口数据
            }
        }

        private string byteTohexstr(byte[] buffer)
        {
            string str = "";
            if (buffer.Length > 0)
            {
                for (int i = 0; i < buffer.Length; i++)
                {
                    str += buffer[i].ToString("X2") + " ";
                }
            }
            return str;
        }

        private byte[] strTohexByte(string str) //将字符串转换为16进制
        {
            str = str.Replace(" ", ""); //去掉空格
            if (str.Length % 2 != 0)
            {
                str += " "; //如果字符串长度是奇数，则在末尾补一个空格
            }
            byte[] bytes = new byte[str.Length / 2];

            for (int i = 0; i < str.Length; i += 2)
            {
                string hexChar = str.Substring(i, 2);
                bytes[i / 2] = Convert.ToByte(hexChar, 16); //将每两个字符转换为一个字节
            }

            return bytes;
        }

        private void btn_clr_rx_Click(object sender, EventArgs e)
        {
            this.btn_clr_rx.Text = "";
        }

        private void tBox_tx_TextChanged(object sender, EventArgs e)
        {

        }

        public void ExtractData()
        {
            int[] intArray = { };
            string[] strArray = comData.Split(' '); //将字符串分割成数组
            strArray = strArray.Take(strArray.Length - 1).ToArray(); //去掉最后一个空格
            for (int i = 0; i < strArray.Length; i++)
            {
                try
                {
                    intArray[i] = Convert.ToInt32(strArray[i], 16); //将十六进制字符串转换为整数
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error converting '{strArray[i]}': {ex.Message}");
                }
            }

        }

        private void btn_tx_Click(object sender, EventArgs e)
        {
            try
            {
                if (radioBtn_16hex.Checked)
                {
                    byte[] dataToSend = strTohexByte(this.tBox_rx.Text);
                    serialPorts.Write(dataToSend, 0, dataToSend.Length);
                }
                else if (radioBtn_str.Checked)
                {
                    byte[] SendBuf = new byte[1024 * 1024];
                    SendBuf = Encoding.Default.GetBytes(this.tBox_rx.Text);
                    serialPorts.Write(SendBuf, 0, SendBuf.Length);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发送数据时发生错误: {ex.Message}");
            }
        }
    }
}
