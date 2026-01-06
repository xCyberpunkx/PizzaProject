namespace PizzaProject
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.gbSize = new System.Windows.Forms.GroupBox();
            this.rbLarge = new System.Windows.Forms.RadioButton();
            this.rbMedium = new System.Windows.Forms.RadioButton();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.gbCrust = new System.Windows.Forms.GroupBox();
            this.rbThick = new System.Windows.Forms.RadioButton();
            this.rbThin = new System.Windows.Forms.RadioButton();
            this.gbWhere = new System.Windows.Forms.GroupBox();
            this.rbOut = new System.Windows.Forms.RadioButton();
            this.rbIn = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.gbSummary = new System.Windows.Forms.GroupBox();
            this.lbWhereToEatResult = new System.Windows.Forms.Label();
            this.lbToppingsResult = new System.Windows.Forms.Label();
            this.lbCrustResult = new System.Windows.Forms.Label();
            this.lbSizeResult = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbPrice = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbToppings = new System.Windows.Forms.GroupBox();
            this.cbHarissa = new System.Windows.Forms.CheckBox();
            this.cbTuna = new System.Windows.Forms.CheckBox();
            this.cbMayo = new System.Windows.Forms.CheckBox();
            this.cbExtraCheese = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.gbSize.SuspendLayout();
            this.gbCrust.SuspendLayout();
            this.gbWhere.SuspendLayout();
            this.gbSummary.SuspendLayout();
            this.gbToppings.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Orange;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(274, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(696, 85);
            this.label1.TabIndex = 0;
            this.label1.Text = "INSFP AIG Pizza Party";
            // 
            // gbSize
            // 
            this.gbSize.BackColor = System.Drawing.Color.Transparent;
            this.gbSize.Controls.Add(this.rbLarge);
            this.gbSize.Controls.Add(this.rbMedium);
            this.gbSize.Controls.Add(this.rbSmall);
            this.gbSize.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.gbSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSize.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbSize.Location = new System.Drawing.Point(423, 139);
            this.gbSize.Name = "gbSize";
            this.gbSize.Size = new System.Drawing.Size(142, 158);
            this.gbSize.TabIndex = 1;
            this.gbSize.TabStop = false;
            this.gbSize.Text = "Size";
            this.gbSize.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // rbLarge
            // 
            this.rbLarge.AutoSize = true;
            this.rbLarge.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbLarge.Location = new System.Drawing.Point(29, 106);
            this.rbLarge.Name = "rbLarge";
            this.rbLarge.Size = new System.Drawing.Size(76, 28);
            this.rbLarge.TabIndex = 2;
            this.rbLarge.TabStop = true;
            this.rbLarge.Tag = "10";
            this.rbLarge.Text = "Large";
            this.rbLarge.UseVisualStyleBackColor = true;
            this.rbLarge.CheckedChanged += new System.EventHandler(this.rbLarge_CheckedChanged);
            // 
            // rbMedium
            // 
            this.rbMedium.AutoSize = true;
            this.rbMedium.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbMedium.Location = new System.Drawing.Point(27, 71);
            this.rbMedium.Name = "rbMedium";
            this.rbMedium.Size = new System.Drawing.Size(97, 28);
            this.rbMedium.TabIndex = 1;
            this.rbMedium.TabStop = true;
            this.rbMedium.Tag = "7";
            this.rbMedium.Text = "Medium";
            this.rbMedium.UseVisualStyleBackColor = true;
            this.rbMedium.CheckedChanged += new System.EventHandler(this.rbMedium_CheckedChanged);
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbSmall.Location = new System.Drawing.Point(29, 38);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(74, 28);
            this.rbSmall.TabIndex = 0;
            this.rbSmall.TabStop = true;
            this.rbSmall.Tag = "5";
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // gbCrust
            // 
            this.gbCrust.BackColor = System.Drawing.Color.Transparent;
            this.gbCrust.Controls.Add(this.rbThick);
            this.gbCrust.Controls.Add(this.rbThin);
            this.gbCrust.Cursor = System.Windows.Forms.Cursors.Default;
            this.gbCrust.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbCrust.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCrust.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbCrust.Location = new System.Drawing.Point(661, 139);
            this.gbCrust.Name = "gbCrust";
            this.gbCrust.Size = new System.Drawing.Size(142, 158);
            this.gbCrust.TabIndex = 3;
            this.gbCrust.TabStop = false;
            this.gbCrust.Text = "Crust Type";
            // 
            // rbThick
            // 
            this.rbThick.AutoSize = true;
            this.rbThick.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbThick.Location = new System.Drawing.Point(29, 72);
            this.rbThick.Name = "rbThick";
            this.rbThick.Size = new System.Drawing.Size(74, 28);
            this.rbThick.TabIndex = 2;
            this.rbThick.TabStop = true;
            this.rbThick.Tag = "15";
            this.rbThick.Text = "Thick";
            this.rbThick.UseVisualStyleBackColor = true;
            this.rbThick.CheckedChanged += new System.EventHandler(this.rbThick_CheckedChanged);
            // 
            // rbThin
            // 
            this.rbThin.AutoSize = true;
            this.rbThin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbThin.Location = new System.Drawing.Point(29, 38);
            this.rbThin.Name = "rbThin";
            this.rbThin.Size = new System.Drawing.Size(66, 28);
            this.rbThin.TabIndex = 0;
            this.rbThin.TabStop = true;
            this.rbThin.Tag = "0";
            this.rbThin.Text = "Thin";
            this.rbThin.UseVisualStyleBackColor = true;
            this.rbThin.CheckedChanged += new System.EventHandler(this.rbThin_CheckedChanged);
            // 
            // gbWhere
            // 
            this.gbWhere.BackColor = System.Drawing.Color.Transparent;
            this.gbWhere.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.gbWhere.Controls.Add(this.rbOut);
            this.gbWhere.Controls.Add(this.rbIn);
            this.gbWhere.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.gbWhere.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbWhere.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbWhere.Location = new System.Drawing.Point(433, 463);
            this.gbWhere.Name = "gbWhere";
            this.gbWhere.Size = new System.Drawing.Size(378, 99);
            this.gbWhere.TabIndex = 5;
            this.gbWhere.TabStop = false;
            this.gbWhere.Text = "Where To eat";
            // 
            // rbOut
            // 
            this.rbOut.AutoSize = true;
            this.rbOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbOut.Location = new System.Drawing.Point(252, 34);
            this.rbOut.Name = "rbOut";
            this.rbOut.Size = new System.Drawing.Size(64, 29);
            this.rbOut.TabIndex = 2;
            this.rbOut.TabStop = true;
            this.rbOut.Tag = "2";
            this.rbOut.Text = "Out";
            this.rbOut.UseVisualStyleBackColor = true;
            this.rbOut.CheckedChanged += new System.EventHandler(this.rbOut_CheckedChanged);
            // 
            // rbIn
            // 
            this.rbIn.AutoSize = true;
            this.rbIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbIn.Location = new System.Drawing.Point(55, 34);
            this.rbIn.Name = "rbIn";
            this.rbIn.Size = new System.Drawing.Size(47, 29);
            this.rbIn.TabIndex = 1;
            this.rbIn.TabStop = true;
            this.rbIn.Tag = "0";
            this.rbIn.Text = "In";
            this.rbIn.UseVisualStyleBackColor = true;
            this.rbIn.CheckedChanged += new System.EventHandler(this.rbIn_CheckedChanged);
            // 
            // button1
            // 
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Location = new System.Drawing.Point(520, 573);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(137, 51);
            this.button1.TabIndex = 6;
            this.button1.Text = "Order Pizza";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.Location = new System.Drawing.Point(674, 573);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(137, 51);
            this.button2.TabIndex = 7;
            this.button2.Text = "Reset Form";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // gbSummary
            // 
            this.gbSummary.BackColor = System.Drawing.Color.Transparent;
            this.gbSummary.Controls.Add(this.lbWhereToEatResult);
            this.gbSummary.Controls.Add(this.lbToppingsResult);
            this.gbSummary.Controls.Add(this.lbCrustResult);
            this.gbSummary.Controls.Add(this.lbSizeResult);
            this.gbSummary.Controls.Add(this.label7);
            this.gbSummary.Controls.Add(this.lbPrice);
            this.gbSummary.Controls.Add(this.label6);
            this.gbSummary.Controls.Add(this.label5);
            this.gbSummary.Controls.Add(this.label3);
            this.gbSummary.Controls.Add(this.label4);
            this.gbSummary.Controls.Add(this.label2);
            this.gbSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSummary.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbSummary.Location = new System.Drawing.Point(823, 139);
            this.gbSummary.Name = "gbSummary";
            this.gbSummary.Size = new System.Drawing.Size(363, 459);
            this.gbSummary.TabIndex = 8;
            this.gbSummary.TabStop = false;
            this.gbSummary.Text = "Order Summary";
            // 
            // lbWhereToEatResult
            // 
            this.lbWhereToEatResult.AutoSize = true;
            this.lbWhereToEatResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbWhereToEatResult.Location = new System.Drawing.Point(44, 310);
            this.lbWhereToEatResult.Name = "lbWhereToEatResult";
            this.lbWhereToEatResult.Size = new System.Drawing.Size(44, 18);
            this.lbWhereToEatResult.TabIndex = 15;
            this.lbWhereToEatResult.Text = "result";
            this.lbWhereToEatResult.Click += new System.EventHandler(this.lbWhereToEatResult_Click);
            // 
            // lbToppingsResult
            // 
            this.lbToppingsResult.AutoSize = true;
            this.lbToppingsResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbToppingsResult.Location = new System.Drawing.Point(19, 169);
            this.lbToppingsResult.Name = "lbToppingsResult";
            this.lbToppingsResult.Size = new System.Drawing.Size(48, 20);
            this.lbToppingsResult.TabIndex = 14;
            this.lbToppingsResult.Text = "result";
            // 
            // lbCrustResult
            // 
            this.lbCrustResult.AutoSize = true;
            this.lbCrustResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCrustResult.Location = new System.Drawing.Point(44, 235);
            this.lbCrustResult.Name = "lbCrustResult";
            this.lbCrustResult.Size = new System.Drawing.Size(55, 24);
            this.lbCrustResult.TabIndex = 13;
            this.lbCrustResult.Text = "result";
            // 
            // lbSizeResult
            // 
            this.lbSizeResult.AutoSize = true;
            this.lbSizeResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSizeResult.Location = new System.Drawing.Point(39, 75);
            this.lbSizeResult.Name = "lbSizeResult";
            this.lbSizeResult.Size = new System.Drawing.Size(65, 25);
            this.lbSizeResult.TabIndex = 12;
            this.lbSizeResult.Text = "result";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(84, 37);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 25);
            this.label7.TabIndex = 11;
            // 
            // lbPrice
            // 
            this.lbPrice.AutoSize = true;
            this.lbPrice.BackColor = System.Drawing.Color.LimeGreen;
            this.lbPrice.Font = new System.Drawing.Font("Microsoft YaHei", 26.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPrice.Location = new System.Drawing.Point(40, 398);
            this.lbPrice.Name = "lbPrice";
            this.lbPrice.Size = new System.Drawing.Size(64, 46);
            this.lbPrice.TabIndex = 10;
            this.lbPrice.Tag = "0";
            this.lbPrice.Text = "0$";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 358);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(133, 25);
            this.label6.TabIndex = 5;
            this.label6.Text = "Total Price:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 276);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(163, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Where To Eat:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 198);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(141, 25);
            this.label3.TabIndex = 3;
            this.label3.Text = "Crust Type: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 126);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 25);
            this.label4.TabIndex = 2;
            this.label4.Text = "Toppings: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Size: ";
            // 
            // gbToppings
            // 
            this.gbToppings.BackColor = System.Drawing.Color.Transparent;
            this.gbToppings.Controls.Add(this.cbHarissa);
            this.gbToppings.Controls.Add(this.cbTuna);
            this.gbToppings.Controls.Add(this.cbMayo);
            this.gbToppings.Controls.Add(this.cbExtraCheese);
            this.gbToppings.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbToppings.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbToppings.Location = new System.Drawing.Point(423, 308);
            this.gbToppings.Name = "gbToppings";
            this.gbToppings.Size = new System.Drawing.Size(387, 141);
            this.gbToppings.TabIndex = 9;
            this.gbToppings.TabStop = false;
            this.gbToppings.Text = "Toppings";
            // 
            // cbHarissa
            // 
            this.cbHarissa.AutoSize = true;
            this.cbHarissa.Location = new System.Drawing.Point(204, 83);
            this.cbHarissa.Name = "cbHarissa";
            this.cbHarissa.Size = new System.Drawing.Size(100, 29);
            this.cbHarissa.TabIndex = 3;
            this.cbHarissa.Tag = "0";
            this.cbHarissa.Text = "Harrisa";
            this.cbHarissa.UseVisualStyleBackColor = true;
            this.cbHarissa.CheckedChanged += new System.EventHandler(this.cbHarissa_CheckedChanged);
            // 
            // cbTuna
            // 
            this.cbTuna.AutoSize = true;
            this.cbTuna.Location = new System.Drawing.Point(204, 34);
            this.cbTuna.Name = "cbTuna";
            this.cbTuna.Size = new System.Drawing.Size(80, 29);
            this.cbTuna.TabIndex = 2;
            this.cbTuna.Tag = "5";
            this.cbTuna.Text = "Tuna";
            this.cbTuna.UseVisualStyleBackColor = true;
            this.cbTuna.CheckedChanged += new System.EventHandler(this.cbTuna_CheckedChanged);
            // 
            // cbMayo
            // 
            this.cbMayo.AutoSize = true;
            this.cbMayo.Location = new System.Drawing.Point(21, 83);
            this.cbMayo.Name = "cbMayo";
            this.cbMayo.Size = new System.Drawing.Size(148, 29);
            this.cbMayo.TabIndex = 1;
            this.cbMayo.Tag = "0";
            this.cbMayo.Text = "Mayonnaise";
            this.cbMayo.UseVisualStyleBackColor = true;
            this.cbMayo.CheckedChanged += new System.EventHandler(this.cbMayo_CheckedChanged);
            // 
            // cbExtraCheese
            // 
            this.cbExtraCheese.AutoSize = true;
            this.cbExtraCheese.Location = new System.Drawing.Point(21, 34);
            this.cbExtraCheese.Name = "cbExtraCheese";
            this.cbExtraCheese.Size = new System.Drawing.Size(161, 29);
            this.cbExtraCheese.TabIndex = 0;
            this.cbExtraCheese.Tag = "5";
            this.cbExtraCheese.Text = "Extra Cheese";
            this.cbExtraCheese.UseVisualStyleBackColor = true;
            this.cbExtraCheese.CheckedChanged += new System.EventHandler(this.cbExtraCheese_CheckedChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(0, 0);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(80, 17);
            this.checkBox1.TabIndex = 10;
            this.checkBox1.Text = "checkBox1";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1216, 636);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.gbToppings);
            this.Controls.Add(this.gbSummary);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.gbWhere);
            this.Controls.Add(this.gbCrust);
            this.Controls.Add(this.gbSize);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Pizza Party Software";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbSize.ResumeLayout(false);
            this.gbSize.PerformLayout();
            this.gbCrust.ResumeLayout(false);
            this.gbCrust.PerformLayout();
            this.gbWhere.ResumeLayout(false);
            this.gbWhere.PerformLayout();
            this.gbSummary.ResumeLayout(false);
            this.gbSummary.PerformLayout();
            this.gbToppings.ResumeLayout(false);
            this.gbToppings.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbSize;
        private System.Windows.Forms.RadioButton rbLarge;
        private System.Windows.Forms.RadioButton rbMedium;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.GroupBox gbCrust;
        private System.Windows.Forms.RadioButton rbThick;
        private System.Windows.Forms.RadioButton rbThin;
        private System.Windows.Forms.GroupBox gbWhere;
        private System.Windows.Forms.RadioButton rbOut;
        private System.Windows.Forms.RadioButton rbIn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox gbSummary;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbPrice;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbSizeResult;
        private System.Windows.Forms.Label lbCrustResult;
        private System.Windows.Forms.Label lbToppingsResult;
        private System.Windows.Forms.Label lbWhereToEatResult;
        private System.Windows.Forms.GroupBox gbToppings;
        private System.Windows.Forms.CheckBox cbHarissa;
        private System.Windows.Forms.CheckBox cbTuna;
        private System.Windows.Forms.CheckBox cbMayo;
        private System.Windows.Forms.CheckBox cbExtraCheese;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}

