namespace Lab2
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
            this.labelModelTitle = new System.Windows.Forms.Label();
            this.pictureBoxModel = new System.Windows.Forms.PictureBox();
            this.btnLoadModel = new System.Windows.Forms.Button();
            this.labelModelInfo = new System.Windows.Forms.Label();
            this.btnLoadScene = new System.Windows.Forms.Button();
            this.btnCamera = new System.Windows.Forms.Button();
            this.checkBoxKeypoints = new System.Windows.Forms.CheckBox();
            this.labelInfo = new System.Windows.Forms.Label();
            this.imageBox1 = new Emgu.CV.UI.ImageBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxModel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).BeginInit();
            this.SuspendLayout();
            //
            // labelModelTitle
            //
            this.labelModelTitle.AutoSize = true;
            this.labelModelTitle.Location = new System.Drawing.Point(12, 12);
            this.labelModelTitle.Name = "labelModelTitle";
            this.labelModelTitle.Text = "Образец объекта:";
            //
            // pictureBoxModel — превью образца
            //
            this.pictureBoxModel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxModel.Location = new System.Drawing.Point(12, 32);
            this.pictureBoxModel.Name = "pictureBoxModel";
            this.pictureBoxModel.Size = new System.Drawing.Size(220, 165);
            this.pictureBoxModel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxModel.TabStop = false;
            //
            // btnLoadModel
            //
            this.btnLoadModel.Location = new System.Drawing.Point(12, 205);
            this.btnLoadModel.Name = "btnLoadModel";
            this.btnLoadModel.Size = new System.Drawing.Size(220, 30);
            this.btnLoadModel.TabIndex = 0;
            this.btnLoadModel.Text = "Загрузить образец";
            this.btnLoadModel.UseVisualStyleBackColor = true;
            this.btnLoadModel.Click += new System.EventHandler(this.btnLoadModel_Click);
            //
            // labelModelInfo
            //
            this.labelModelInfo.Location = new System.Drawing.Point(12, 240);
            this.labelModelInfo.Name = "labelModelInfo";
            this.labelModelInfo.Size = new System.Drawing.Size(220, 20);
            this.labelModelInfo.Text = "Образец не загружен";
            //
            // btnLoadScene
            //
            this.btnLoadScene.Location = new System.Drawing.Point(12, 275);
            this.btnLoadScene.Name = "btnLoadScene";
            this.btnLoadScene.Size = new System.Drawing.Size(220, 30);
            this.btnLoadScene.TabIndex = 1;
            this.btnLoadScene.Text = "Найти на изображении";
            this.btnLoadScene.UseVisualStyleBackColor = true;
            this.btnLoadScene.Click += new System.EventHandler(this.btnLoadScene_Click);
            //
            // btnCamera
            //
            this.btnCamera.Location = new System.Drawing.Point(12, 313);
            this.btnCamera.Name = "btnCamera";
            this.btnCamera.Size = new System.Drawing.Size(220, 30);
            this.btnCamera.TabIndex = 2;
            this.btnCamera.Text = "Включить камеру";
            this.btnCamera.UseVisualStyleBackColor = true;
            this.btnCamera.Click += new System.EventHandler(this.btnCamera_Click);
            //
            // checkBoxKeypoints
            //
            this.checkBoxKeypoints.AutoSize = true;
            this.checkBoxKeypoints.Checked = true;
            this.checkBoxKeypoints.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxKeypoints.Location = new System.Drawing.Point(12, 355);
            this.checkBoxKeypoints.Name = "checkBoxKeypoints";
            this.checkBoxKeypoints.TabIndex = 3;
            this.checkBoxKeypoints.Text = "Показывать все ключевые точки";
            this.checkBoxKeypoints.UseVisualStyleBackColor = true;
            //
            // labelInfo — время обработки и число совпадений
            //
            this.labelInfo.Location = new System.Drawing.Point(12, 390);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(220, 90);
            this.labelInfo.Text = "";
            //
            // imageBox1 — результат
            //
            this.imageBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.imageBox1.Location = new System.Drawing.Point(244, 12);
            this.imageBox1.Name = "imageBox1";
            this.imageBox1.Size = new System.Drawing.Size(840, 520);
            this.imageBox1.TabStop = false;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1096, 544);
            this.Controls.Add(this.labelModelTitle);
            this.Controls.Add(this.pictureBoxModel);
            this.Controls.Add(this.btnLoadModel);
            this.Controls.Add(this.labelModelInfo);
            this.Controls.Add(this.btnLoadScene);
            this.Controls.Add(this.btnCamera);
            this.Controls.Add(this.checkBoxKeypoints);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.imageBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Поиск объекта по устойчивым признакам (SURF)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxModel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelModelTitle;
        private System.Windows.Forms.PictureBox pictureBoxModel;
        private System.Windows.Forms.Button btnLoadModel;
        private System.Windows.Forms.Label labelModelInfo;
        private System.Windows.Forms.Button btnLoadScene;
        private System.Windows.Forms.Button btnCamera;
        private System.Windows.Forms.CheckBox checkBoxKeypoints;
        private System.Windows.Forms.Label labelInfo;
        private Emgu.CV.UI.ImageBox imageBox1;
    }
}
