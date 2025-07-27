namespace 简易串口助手
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            btn_port = new Button();
            line_wrap = new CheckBox();
            radioBtn_16hex = new RadioButton();
            radioBtn_str = new RadioButton();
            baud_rate = new ComboBox();
            label5 = new Label();
            data_bits = new ComboBox();
            label4 = new Label();
            parity_bit = new ComboBox();
            label3 = new Label();
            stop_bits = new ComboBox();
            label2 = new Label();
            port = new ComboBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            tBox_tx = new TextBox();
            tBox_rx = new TextBox();
            groupBox3 = new GroupBox();
            btn_clr_rx = new Button();
            btn_tx = new Button();
            bindingSource1 = new BindingSource(components);
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_port);
            groupBox1.Controls.Add(line_wrap);
            groupBox1.Controls.Add(radioBtn_16hex);
            groupBox1.Controls.Add(radioBtn_str);
            groupBox1.Controls.Add(baud_rate);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(data_bits);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(parity_bit);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(stop_bits);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(port);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(581, 681);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "串口设置";
            // 
            // btn_port
            // 
            btn_port.Location = new Point(95, 493);
            btn_port.Name = "btn_port";
            btn_port.Size = new Size(311, 58);
            btn_port.TabIndex = 13;
            btn_port.Text = "打开串口";
            btn_port.UseVisualStyleBackColor = true;
            btn_port.Click += btn_port_Click;
            // 
            // line_wrap
            // 
            line_wrap.AutoSize = true;
            line_wrap.Location = new Point(79, 404);
            line_wrap.Name = "line_wrap";
            line_wrap.Size = new Size(91, 24);
            line_wrap.TabIndex = 12;
            line_wrap.Text = "换行显示";
            line_wrap.UseVisualStyleBackColor = true;
            // 
            // radioBtn_16hex
            // 
            radioBtn_16hex.AutoSize = true;
            radioBtn_16hex.Location = new Point(255, 343);
            radioBtn_16hex.Name = "radioBtn_16hex";
            radioBtn_16hex.Size = new Size(78, 24);
            radioBtn_16hex.TabIndex = 11;
            radioBtn_16hex.TabStop = true;
            radioBtn_16hex.Text = "16进制";
            radioBtn_16hex.UseVisualStyleBackColor = true;
            radioBtn_16hex.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioBtn_str
            // 
            radioBtn_str.AutoSize = true;
            radioBtn_str.Location = new Point(79, 343);
            radioBtn_str.Name = "radioBtn_str";
            radioBtn_str.Size = new Size(75, 24);
            radioBtn_str.TabIndex = 10;
            radioBtn_str.TabStop = true;
            radioBtn_str.Text = "字符串";
            radioBtn_str.UseVisualStyleBackColor = true;
            // 
            // baud_rate
            // 
            baud_rate.FormattingEnabled = true;
            baud_rate.Items.AddRange(new object[] { "1200", "2400", "4800", "9600", "19200", "38400", "57600", "115200" });
            baud_rate.Location = new Point(255, 89);
            baud_rate.Name = "baud_rate";
            baud_rate.Size = new Size(151, 28);
            baud_rate.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(79, 92);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 8;
            label5.Text = "波特率";
            // 
            // data_bits
            // 
            data_bits.FormattingEnabled = true;
            data_bits.Items.AddRange(new object[] { "7", "8" });
            data_bits.Location = new Point(255, 139);
            data_bits.Name = "data_bits";
            data_bits.Size = new Size(151, 28);
            data_bits.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(79, 142);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 6;
            label4.Text = "数据位";
            // 
            // parity_bit
            // 
            parity_bit.FormattingEnabled = true;
            parity_bit.Items.AddRange(new object[] { "None", "Odd", "Even" });
            parity_bit.Location = new Point(255, 190);
            parity_bit.Name = "parity_bit";
            parity_bit.Size = new Size(151, 28);
            parity_bit.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(79, 193);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 4;
            label3.Text = "校验位";
            // 
            // stop_bits
            // 
            stop_bits.FormattingEnabled = true;
            stop_bits.Items.AddRange(new object[] { "1", "1.5", "2" });
            stop_bits.Location = new Point(255, 243);
            stop_bits.Name = "stop_bits";
            stop_bits.Size = new Size(151, 28);
            stop_bits.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(79, 246);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 2;
            label2.Text = "停止位";
            // 
            // port
            // 
            port.FormattingEnabled = true;
            port.Items.AddRange(new object[] { "None", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9", "COM10", "COM11", "COM12", "COM13", "COM14", "COM15", "COM16", "COM17", "COM18", "COM19" });
            port.Location = new Point(255, 44);
            port.Name = "port";
            port.Size = new Size(151, 28);
            port.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(79, 47);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 0;
            label1.Text = "端口号";
            label1.Click += label1_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tBox_tx);
            groupBox2.Location = new Point(608, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(620, 287);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "数据接收";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // tBox_tx
            // 
            tBox_tx.Location = new Point(6, 26);
            tBox_tx.Multiline = true;
            tBox_tx.Name = "tBox_tx";
            tBox_tx.Size = new Size(608, 246);
            tBox_tx.TabIndex = 0;
            tBox_tx.TextChanged += tBox_tx_TextChanged;
            // 
            // tBox_rx
            // 
            tBox_rx.Location = new Point(6, 26);
            tBox_rx.Multiline = true;
            tBox_rx.Name = "tBox_rx";
            tBox_rx.Size = new Size(608, 246);
            tBox_rx.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btn_clr_rx);
            groupBox3.Controls.Add(btn_tx);
            groupBox3.Controls.Add(tBox_rx);
            groupBox3.Location = new Point(608, 316);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(620, 377);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "数据发送";
            // 
            // btn_clr_rx
            // 
            btn_clr_rx.Location = new Point(359, 298);
            btn_clr_rx.Name = "btn_clr_rx";
            btn_clr_rx.Size = new Size(213, 58);
            btn_clr_rx.TabIndex = 15;
            btn_clr_rx.Text = "清空接收";
            btn_clr_rx.UseVisualStyleBackColor = true;
            btn_clr_rx.Click += btn_clr_rx_Click;
            // 
            // btn_tx
            // 
            btn_tx.Location = new Point(49, 298);
            btn_tx.Name = "btn_tx";
            btn_tx.Size = new Size(213, 58);
            btn_tx.TabIndex = 14;
            btn_tx.Text = "发送数据";
            btn_tx.UseVisualStyleBackColor = true;
            btn_tx.Click += btn_tx_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 718);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private ComboBox port;
        private ComboBox baud_rate;
        private Label label5;
        private ComboBox data_bits;
        private Label label4;
        private ComboBox parity_bit;
        private Label label3;
        private ComboBox stop_bits;
        private Label label2;
        private Button btn_port;
        private CheckBox line_wrap;
        private RadioButton radioBtn_16hex;
        private RadioButton radioBtn_str;
        private GroupBox groupBox2;
        private TextBox tBox_tx;
        private TextBox tBox_rx;
        private GroupBox groupBox3;
        private Button btn_clr_rx;
        private Button btn_tx;
        private BindingSource bindingSource1;
    }
}
