namespace Condens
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
            this.listd = new System.Windows.Forms.ListBox();
            this.listu = new System.Windows.Forms.ListBox();
            this.listl = new System.Windows.Forms.ListBox();
            this.textBoxd = new System.Windows.Forms.TextBox();
            this.textBoxu = new System.Windows.Forms.TextBox();
            this.textBoxl = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.textBoxti = new System.Windows.Forms.TextBox();
            this.textBoxfi = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.textBoxfe = new System.Windows.Forms.TextBox();
            this.textBoxte = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.plotView1 = new OxyPlot.WindowsForms.PlotView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.listBoxP = new System.Windows.Forms.ListBox();
            this.listBoxPs = new System.Windows.Forms.ListBox();
            this.listBoxR = new System.Windows.Forms.ListBox();
            this.listBoxt = new System.Windows.Forms.ListBox();
            this.button6 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // listd
            // 
            this.listd.FormatString = "N4";
            this.listd.FormattingEnabled = true;
            this.listd.ItemHeight = 20;
            this.listd.Location = new System.Drawing.Point(20, 230);
            this.listd.Name = "listd";
            this.listd.Size = new System.Drawing.Size(64, 104);
            this.listd.TabIndex = 0;
            this.listd.SelectedIndexChanged += new System.EventHandler(this.d_SelectedIndexChanged);
            // 
            // listu
            // 
            this.listu.FormatString = "N4";
            this.listu.FormattingEnabled = true;
            this.listu.ItemHeight = 20;
            this.listu.Location = new System.Drawing.Point(108, 230);
            this.listu.Name = "listu";
            this.listu.Size = new System.Drawing.Size(64, 104);
            this.listu.TabIndex = 1;
            this.listu.SelectedIndexChanged += new System.EventHandler(this.listu_SelectedIndexChanged);
            // 
            // listl
            // 
            this.listl.FormatString = "N4";
            this.listl.FormattingEnabled = true;
            this.listl.ItemHeight = 20;
            this.listl.Location = new System.Drawing.Point(188, 230);
            this.listl.Name = "listl";
            this.listl.Size = new System.Drawing.Size(67, 104);
            this.listl.TabIndex = 2;
            this.listl.SelectedIndexChanged += new System.EventHandler(this.listl_SelectedIndexChanged);
            // 
            // textBoxd
            // 
            this.textBoxd.Location = new System.Drawing.Point(20, 197);
            this.textBoxd.Name = "textBoxd";
            this.textBoxd.Size = new System.Drawing.Size(64, 27);
            this.textBoxd.TabIndex = 2;
            // 
            // textBoxu
            // 
            this.textBoxu.Location = new System.Drawing.Point(107, 198);
            this.textBoxu.Name = "textBoxu";
            this.textBoxu.Size = new System.Drawing.Size(64, 27);
            this.textBoxu.TabIndex = 3;
            // 
            // textBoxl
            // 
            this.textBoxl.Location = new System.Drawing.Point(188, 196);
            this.textBoxl.Name = "textBoxl";
            this.textBoxl.Size = new System.Drawing.Size(67, 27);
            this.textBoxl.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(261, 195);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(94, 29);
            this.button1.TabIndex = 5;
            this.button1.Text = "Adauga";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(261, 230);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(94, 29);
            this.button2.TabIndex = 8;
            this.button2.Text = "Elimina";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBoxti
            // 
            this.textBoxti.Location = new System.Drawing.Point(118, 341);
            this.textBoxti.Name = "textBoxti";
            this.textBoxti.Size = new System.Drawing.Size(64, 27);
            this.textBoxti.TabIndex = 6;
            this.textBoxti.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBoxfi
            // 
            this.textBoxfi.Location = new System.Drawing.Point(118, 407);
            this.textBoxfi.Name = "textBoxfi";
            this.textBoxfi.Size = new System.Drawing.Size(64, 27);
            this.textBoxfi.TabIndex = 8;
            this.textBoxfi.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Red;
            this.button3.BackgroundImage = global::Condens.Properties.Resources.pngtree_construction_metal_background_frame_technology_worker_vector_png_image_44672458;
            this.button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.button3.ForeColor = System.Drawing.Color.Yellow;
            this.button3.Location = new System.Drawing.Point(261, 344);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(94, 123);
            this.button3.TabIndex = 10;
            this.button3.Text = "EXECUTĂ";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // textBoxfe
            // 
            this.textBoxfe.Location = new System.Drawing.Point(118, 440);
            this.textBoxfe.Name = "textBoxfe";
            this.textBoxfe.Size = new System.Drawing.Size(64, 27);
            this.textBoxfe.TabIndex = 9;
            this.textBoxfe.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBoxte
            // 
            this.textBoxte.Location = new System.Drawing.Point(118, 374);
            this.textBoxte.Name = "textBoxte";
            this.textBoxte.Size = new System.Drawing.Size(64, 27);
            this.textBoxte.TabIndex = 7;
            this.textBoxte.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            // 
            // plotView1
            // 
            this.plotView1.BackColor = System.Drawing.Color.White;
            this.plotView1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.plotView1.ForeColor = System.Drawing.Color.White;
            this.plotView1.Location = new System.Drawing.Point(656, 65);
            this.plotView1.Name = "plotView1";
            this.plotView1.PanCursor = System.Windows.Forms.Cursors.Hand;
            this.plotView1.Size = new System.Drawing.Size(507, 402);
            this.plotView1.TabIndex = 14;
            this.plotView1.Text = "plotView";
            this.plotView1.Visible = false;
            this.plotView1.ZoomHorizontalCursor = System.Windows.Forms.Cursors.SizeWE;
            this.plotView1.ZoomRectangleCursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.plotView1.ZoomVerticalCursor = System.Windows.Forms.Cursors.SizeNS;
            this.plotView1.Click += new System.EventHandler(this.plotView1_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Manual",
            "Beton armat",
            "BCA",
            "Mortar de ciment",
            "Mortar de ciment si var",
            "Mortar de var",
            "Vata minerala",
            "Pamant vegetal in stare umeda",
            "Lemn de pin si brad",
            "Lemn de stejar si fag",
            "Zidarie din caramizi pline",
            "Zidarie din caramizi GVP",
            "Zidarie din caramizi cu goluri mari",
            "Zidarie din BCA",
            "Otel de constructii",
            "Polistiren celular"});
            this.comboBox1.Location = new System.Drawing.Point(90, 87);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(165, 28);
            this.comboBox1.TabIndex = 1;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.White;
            this.button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button4.ForeColor = System.Drawing.Color.Red;
            this.button4.Location = new System.Drawing.Point(1131, 0);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(43, 29);
            this.button4.TabIndex = 16;
            this.button4.Text = "x";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.White;
            this.button5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button5.ForeColor = System.Drawing.Color.Red;
            this.button5.Location = new System.Drawing.Point(1049, 0);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(76, 29);
            this.button5.TabIndex = 17;
            this.button5.Text = "Reset";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 20);
            this.label1.TabIndex = 18;
            this.label1.Text = "Material";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(25, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 17);
            this.label2.TabIndex = 19;
            this.label2.Text = "Grosime";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(26, 176);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 20);
            this.label3.TabIndex = 20;
            this.label3.Text = "d (cm)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(185, 173);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 20);
            this.label4.TabIndex = 22;
            this.label4.Text = "λ(W/mK)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(175, 147);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 17);
            this.label5.TabIndex = 21;
            this.label5.Text = "Conductivitate";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(108, 145);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 17);
            this.label6.TabIndex = 21;
            this.label6.Text = "Rezistenta";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(78, 343);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(27, 25);
            this.label7.TabIndex = 22;
            this.label7.Text = "θi";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(111, 160);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(59, 17);
            this.label8.TabIndex = 23;
            this.label8.Text = "la vapori";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(78, 376);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(34, 25);
            this.label9.TabIndex = 22;
            this.label9.Text = "θe";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(78, 409);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(30, 25);
            this.label10.TabIndex = 22;
            this.label10.Text = "φi";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(78, 442);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(37, 25);
            this.label11.TabIndex = 22;
            this.label11.Text = "φe";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(194, 442);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(30, 25);
            this.label12.TabIndex = 24;
            this.label12.Text = "%";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(193, 409);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(30, 25);
            this.label13.TabIndex = 25;
            this.label13.Text = "%";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(188, 377);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(35, 25);
            this.label14.TabIndex = 26;
            this.label14.Text = "°C";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label15.ForeColor = System.Drawing.Color.White;
            this.label15.Location = new System.Drawing.Point(188, 344);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(35, 25);
            this.label15.TabIndex = 27;
            this.label15.Text = "°C";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(131, 174);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(18, 20);
            this.label16.TabIndex = 22;
            this.label16.Text = "μ";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // listBoxP
            // 
            this.listBoxP.BackColor = System.Drawing.Color.White;
            this.listBoxP.FormattingEnabled = true;
            this.listBoxP.ItemHeight = 20;
            this.listBoxP.Location = new System.Drawing.Point(414, 65);
            this.listBoxP.Name = "listBoxP";
            this.listBoxP.Size = new System.Drawing.Size(236, 84);
            this.listBoxP.TabIndex = 28;
            this.listBoxP.Visible = false;
            // 
            // listBoxPs
            // 
            this.listBoxPs.BackColor = System.Drawing.Color.White;
            this.listBoxPs.FormattingEnabled = true;
            this.listBoxPs.ItemHeight = 20;
            this.listBoxPs.Location = new System.Drawing.Point(414, 170);
            this.listBoxPs.Name = "listBoxPs";
            this.listBoxPs.Size = new System.Drawing.Size(237, 84);
            this.listBoxPs.TabIndex = 29;
            this.listBoxPs.Visible = false;
            // 
            // listBoxR
            // 
            this.listBoxR.BackColor = System.Drawing.Color.White;
            this.listBoxR.FormattingEnabled = true;
            this.listBoxR.ItemHeight = 20;
            this.listBoxR.Location = new System.Drawing.Point(414, 276);
            this.listBoxR.Name = "listBoxR";
            this.listBoxR.Size = new System.Drawing.Size(237, 84);
            this.listBoxR.TabIndex = 30;
            this.listBoxR.Visible = false;
            // 
            // listBoxt
            // 
            this.listBoxt.BackColor = System.Drawing.Color.White;
            this.listBoxt.FormattingEnabled = true;
            this.listBoxt.ItemHeight = 20;
            this.listBoxt.Location = new System.Drawing.Point(414, 383);
            this.listBoxt.Name = "listBoxt";
            this.listBoxt.Size = new System.Drawing.Size(236, 84);
            this.listBoxt.TabIndex = 31;
            this.listBoxt.Visible = false;
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(1122, 0);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(13, 29);
            this.button6.TabIndex = 32;
            this.button6.Text = "button6";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Image = global::Condens.Properties.Resources.Fără_titlu;
            this.pictureBox1.Location = new System.Drawing.Point(978, 65);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(185, 84);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 33;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.White;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label17.Location = new System.Drawing.Point(656, 118);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(65, 31);
            this.label17.TabIndex = 34;
            this.label17.Text = "P(Pa)";
            this.label17.Visible = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.BackColor = System.Drawing.Color.White;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label18.Location = new System.Drawing.Point(1090, 434);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(73, 31);
            this.label18.TabIndex = 35;
            this.label18.Text = "d(cm)";
            this.label18.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.BackgroundImage = global::Condens.Properties.Resources.pngtree_construction_metal_background_frame_technology_worker_vector_png_image_44672458;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1175, 533);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.listBoxt);
            this.Controls.Add(this.listBoxR);
            this.Controls.Add(this.listBoxPs);
            this.Controls.Add(this.listBoxP);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.plotView1);
            this.Controls.Add(this.textBoxfe);
            this.Controls.Add(this.textBoxte);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.textBoxfi);
            this.Controls.Add(this.textBoxti);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBoxl);
            this.Controls.Add(this.textBoxu);
            this.Controls.Add(this.textBoxd);
            this.Controls.Add(this.listl);
            this.Controls.Add(this.listu);
            this.Controls.Add(this.listd);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listd;
        private System.Windows.Forms.ListBox listu;
        private System.Windows.Forms.ListBox listl;
        private System.Windows.Forms.TextBox textBoxd;
        private System.Windows.Forms.TextBox textBoxu;
        private System.Windows.Forms.TextBox textBoxl;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox textBoxti;
        private System.Windows.Forms.TextBox textBoxfi;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox textBoxfe;
        private System.Windows.Forms.TextBox textBoxte;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private OxyPlot.WindowsForms.PlotView plotView1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ListBox listBoxP;
        private System.Windows.Forms.ListBox listBoxPs;
        private System.Windows.Forms.ListBox listBoxR;
        private System.Windows.Forms.ListBox listBoxt;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
    }
}
