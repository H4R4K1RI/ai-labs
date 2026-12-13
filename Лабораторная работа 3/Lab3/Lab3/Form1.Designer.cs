namespace Lab3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelAlphabet = new System.Windows.Forms.Label();
            this.textBoxAlphabet = new System.Windows.Forms.TextBox();
            this.btnFont = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.labelTemplates = new System.Windows.Forms.Label();
            this.btnImage = new System.Windows.Forms.Button();
            this.btnCamera = new System.Windows.Forms.Button();
            this.checkBoxContours = new System.Windows.Forms.CheckBox();
            this.labelResult = new System.Windows.Forms.Label();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.labelInfo = new System.Windows.Forms.Label();
            this.imageBox1 = new Emgu.CV.UI.ImageBox();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).BeginInit();
            this.SuspendLayout();
            //
            // labelAlphabet
            //
            this.labelAlphabet.AutoSize = true;
            this.labelAlphabet.Location = new System.Drawing.Point(12, 12);
            this.labelAlphabet.Name = "labelAlphabet";
            this.labelAlphabet.Text = "Алфавит шаблонов:";
            //
            // textBoxAlphabet
            //
            this.textBoxAlphabet.Location = new System.Drawing.Point(12, 30);
            this.textBoxAlphabet.Multiline = true;
            this.textBoxAlphabet.Name = "textBoxAlphabet";
            this.textBoxAlphabet.Size = new System.Drawing.Size(260, 50);
            this.textBoxAlphabet.TabIndex = 0;
            //
            // btnFont
            //
            this.btnFont.Location = new System.Drawing.Point(12, 88);
            this.btnFont.Name = "btnFont";
            this.btnFont.Size = new System.Drawing.Size(260, 30);
            this.btnFont.TabIndex = 1;
            this.btnFont.UseVisualStyleBackColor = true;
            this.btnFont.Click += new System.EventHandler(this.btnFont_Click);
            //
            // btnGenerate
            //
            this.btnGenerate.Location = new System.Drawing.Point(12, 124);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(260, 30);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "Пересоздать шаблоны";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            //
            // labelTemplates
            //
            this.labelTemplates.AutoSize = true;
            this.labelTemplates.Location = new System.Drawing.Point(12, 160);
            this.labelTemplates.Name = "labelTemplates";
            this.labelTemplates.Text = "Шаблонов: 0";
            //
            // btnImage
            //
            this.btnImage.Location = new System.Drawing.Point(12, 190);
            this.btnImage.Name = "btnImage";
            this.btnImage.Size = new System.Drawing.Size(260, 30);
            this.btnImage.TabIndex = 3;
            this.btnImage.Text = "Распознать изображение";
            this.btnImage.UseVisualStyleBackColor = true;
            this.btnImage.Click += new System.EventHandler(this.btnImage_Click);
            //
            // btnCamera
            //
            this.btnCamera.Location = new System.Drawing.Point(12, 226);
            this.btnCamera.Name = "btnCamera";
            this.btnCamera.Size = new System.Drawing.Size(260, 30);
            this.btnCamera.TabIndex = 4;
            this.btnCamera.Text = "Включить камеру";
            this.btnCamera.UseVisualStyleBackColor = true;
            this.btnCamera.Click += new System.EventHandler(this.btnCamera_Click);
            //
            // checkBoxContours
            //
            this.checkBoxContours.AutoSize = true;
            this.checkBoxContours.Location = new System.Drawing.Point(12, 266);
            this.checkBoxContours.Name = "checkBoxContours";
            this.checkBoxContours.TabIndex = 5;
            this.checkBoxContours.Text = "Показывать все контуры";
            this.checkBoxContours.UseVisualStyleBackColor = true;
            //
            // labelResult
            //
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(12, 298);
            this.labelResult.Name = "labelResult";
            this.labelResult.Text = "Распознанный текст:";
            //
            // textBoxResult
            //
            this.textBoxResult.Font = new System.Drawing.Font("Consolas", 12F);
            this.textBoxResult.Location = new System.Drawing.Point(12, 316);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult.Size = new System.Drawing.Size(260, 150);
            this.textBoxResult.TabIndex = 6;
            //
            // labelInfo
            //
            this.labelInfo.Location = new System.Drawing.Point(12, 476);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(260, 60);
            this.labelInfo.Text = "";
            //
            // imageBox1
            //
            this.imageBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.imageBox1.Location = new System.Drawing.Point(284, 12);
            this.imageBox1.Name = "imageBox1";
            this.imageBox1.Size = new System.Drawing.Size(800, 560);
            this.imageBox1.TabStop = false;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1096, 584);
            this.Controls.Add(this.labelAlphabet);
            this.Controls.Add(this.textBoxAlphabet);
            this.Controls.Add(this.btnFont);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.labelTemplates);
            this.Controls.Add(this.btnImage);
            this.Controls.Add(this.btnCamera);
            this.Controls.Add(this.checkBoxContours);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.textBoxResult);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.imageBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Распознавание текста методом контурного анализа";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelAlphabet;
        private System.Windows.Forms.TextBox textBoxAlphabet;
        private System.Windows.Forms.Button btnFont;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Label labelTemplates;
        private System.Windows.Forms.Button btnImage;
        private System.Windows.Forms.Button btnCamera;
        private System.Windows.Forms.CheckBox checkBoxContours;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Label labelInfo;
        private Emgu.CV.UI.ImageBox imageBox1;
    }
}