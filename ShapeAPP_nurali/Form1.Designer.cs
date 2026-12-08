using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ShapeAPP_nurali
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            button1 = new Button();
            buttonColor = new Button();
            numericUpDown1 = new NumericUpDown();
            comboBox1 = new ComboBox();
            panelCanvas = new Panel();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            colorDialog1 = new ColorDialog();

            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[]
            {
                fileToolStripMenuItem,
                editToolStripMenuItem,
                toolsToolStripMenuItem,
                helpToolStripMenuItem
            });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(900, 24);
            menuStrip1.TabIndex = 0;

            // File
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Text = "File";

            // Edit
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Text = "Edit";

            // Tools
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Text = "Tools";

            // Help
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Text = "Help";

            // buttonColor
            buttonColor.Location = new Point(20, 38);
            buttonColor.Name = "buttonColor";
            buttonColor.Size = new Size(110, 30);
            buttonColor.Text = "Өнгө сонгох";
            buttonColor.UseVisualStyleBackColor = true;

            // comboBox1
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Location = new Point(150, 42);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(150, 23);

            // numericUpDown1
            numericUpDown1.Location = new Point(320, 42);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(80, 23);

            // button1
            button1.Location = new Point(420, 38);
            button1.Name = "button1";
            button1.Size = new Size(100, 30);
            button1.Text = "Цэвэрлэх";
            button1.UseVisualStyleBackColor = true;

            // panelCanvas
            panelCanvas.Anchor = AnchorStyles.Top |
                                 AnchorStyles.Bottom |
                                 AnchorStyles.Left |
                                 AnchorStyles.Right;
            panelCanvas.BackColor = Color.White;
            panelCanvas.BorderStyle = BorderStyle.FixedSingle;
            panelCanvas.Location = new Point(20, 85);
            panelCanvas.Name = "panelCanvas";
            panelCanvas.Size = new Size(860, 540);
            panelCanvas.TabIndex = 5;

            // colorDialog1
            colorDialog1.Color = Color.Black;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 650);

            Controls.Add(panelCanvas);
            Controls.Add(button1);
            Controls.Add(numericUpDown1);
            Controls.Add(comboBox1);
            Controls.Add(buttonColor);
            Controls.Add(menuStrip1);

            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ShapeApp - Дүрс зурах програм";

            Load += Form1_Load;

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button buttonColor;
        private NumericUpDown numericUpDown1;
        private ComboBox comboBox1;
        private Panel panelCanvas;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ColorDialog colorDialog1;
    }
}
