namespace NeuralLetters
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
            drawPicture = new PictureBox();
            CleanButton = new Button();
            PredictButton = new Button();
            inputPicture = new PictureBox();
            hiddenLayersComboBox = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            learningRateComboBox = new ComboBox();
            label3 = new Label();
            activationFunctionComboBox = new ComboBox();
            TrainButton = new Button();
            ((System.ComponentModel.ISupportInitialize)drawPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)inputPicture).BeginInit();
            SuspendLayout();
            // 
            // drawPicture
            // 
            drawPicture.BorderStyle = BorderStyle.FixedSingle;
            drawPicture.Cursor = Cursors.Cross;
            drawPicture.Location = new Point(9, 9);
            drawPicture.Name = "drawPicture";
            drawPicture.Size = new Size(220, 227);
            drawPicture.TabIndex = 0;
            drawPicture.TabStop = false;
            drawPicture.MouseDown += drawPicture_MouseDown;
            drawPicture.MouseMove += drawPicture_MouseMove;
            // 
            // CleanButton
            // 
            CleanButton.Location = new Point(235, 12);
            CleanButton.Name = "CleanButton";
            CleanButton.Size = new Size(221, 48);
            CleanButton.TabIndex = 1;
            CleanButton.Text = "Очистить изображение";
            CleanButton.UseVisualStyleBackColor = true;
            CleanButton.Click += CleanButton_Click;
            // 
            // PredictButton
            // 
            PredictButton.Location = new Point(235, 66);
            PredictButton.Name = "PredictButton";
            PredictButton.Size = new Size(221, 48);
            PredictButton.TabIndex = 2;
            PredictButton.Text = "Распознать цифру";
            PredictButton.UseVisualStyleBackColor = true;
            PredictButton.Click += PredictButton_Click;
            // 
            // inputPicture
            // 
            inputPicture.Location = new Point(12, 338);
            inputPicture.Name = "inputPicture";
            inputPicture.Size = new Size(56, 52);
            inputPicture.TabIndex = 4;
            inputPicture.TabStop = false;
            inputPicture.Visible = false;
            // 
            // hiddenLayersComboBox
            // 
            hiddenLayersComboBox.FormattingEnabled = true;
            hiddenLayersComboBox.Items.AddRange(new object[] { "0", "1", "2" });
            hiddenLayersComboBox.Location = new Point(483, 35);
            hiddenLayersComboBox.Name = "hiddenLayersComboBox";
            hiddenLayersComboBox.Size = new Size(221, 28);
            hiddenLayersComboBox.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(483, 12);
            label1.Name = "label1";
            label1.Size = new Size(196, 20);
            label1.TabIndex = 6;
            label1.Text = "Количество скрытых слоёв";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(483, 69);
            label2.Name = "label2";
            label2.Size = new Size(128, 20);
            label2.TabIndex = 8;
            label2.Text = "Норма обучения";
            // 
            // learningRateComboBox
            // 
            learningRateComboBox.FormattingEnabled = true;
            learningRateComboBox.Items.AddRange(new object[] { "0,01", "0,05", "0,1" });
            learningRateComboBox.Location = new Point(483, 92);
            learningRateComboBox.Name = "learningRateComboBox";
            learningRateComboBox.Size = new Size(221, 28);
            learningRateComboBox.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(483, 123);
            label3.Name = "label3";
            label3.Size = new Size(146, 20);
            label3.TabIndex = 10;
            label3.Text = "Функция активации";
            // 
            // activationFunctionComboBox
            // 
            activationFunctionComboBox.FormattingEnabled = true;
            activationFunctionComboBox.Items.AddRange(new object[] { "сигмоидальная", "гиперболический тангенс", "арктангенс" });
            activationFunctionComboBox.Location = new Point(483, 146);
            activationFunctionComboBox.Name = "activationFunctionComboBox";
            activationFunctionComboBox.Size = new Size(221, 28);
            activationFunctionComboBox.TabIndex = 9;
            // 
            // TrainButton
            // 
            TrainButton.Location = new Point(483, 191);
            TrainButton.Name = "TrainButton";
            TrainButton.Size = new Size(221, 48);
            TrainButton.TabIndex = 11;
            TrainButton.Text = "Обучение";
            TrainButton.UseVisualStyleBackColor = true;
            TrainButton.Click += TrainButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 414);
            Controls.Add(TrainButton);
            Controls.Add(label3);
            Controls.Add(activationFunctionComboBox);
            Controls.Add(label2);
            Controls.Add(learningRateComboBox);
            Controls.Add(label1);
            Controls.Add(hiddenLayersComboBox);
            Controls.Add(inputPicture);
            Controls.Add(PredictButton);
            Controls.Add(CleanButton);
            Controls.Add(drawPicture);
            Name = "Form1";
            Text = "Нейронная сеть";
            ((System.ComponentModel.ISupportInitialize)drawPicture).EndInit();
            ((System.ComponentModel.ISupportInitialize)inputPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox drawPicture;
        private Button CleanButton;
        private Button PredictButton;
        private PictureBox inputPicture;
        private ComboBox hiddenLayersComboBox;
        private Label label1;
        private Label label2;
        private ComboBox learningRateComboBox;
        private Label label3;
        private ComboBox activationFunctionComboBox;
        private Button TrainButton;
    }
}
