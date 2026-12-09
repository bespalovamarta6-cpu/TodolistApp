namespace TodolistApp
{
    partial class MainForm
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
            panel1 = new Panel();
            btnAdd = new Button();
            flowTasksPanel = new FlowLayoutPanel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnAdd);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 60);
            panel1.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(293, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(158, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+ Новая задача";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // flowTasksPanel
            // 
            flowTasksPanel.AutoScroll = true;
            flowTasksPanel.Dock = DockStyle.Fill;
            flowTasksPanel.FlowDirection = FlowDirection.TopDown;
            flowTasksPanel.Location = new Point(0, 60);
            flowTasksPanel.Name = "flowTasksPanel";
            flowTasksPanel.Size = new Size(800, 390);
            flowTasksPanel.TabIndex = 1;
            flowTasksPanel.WrapContents = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flowTasksPanel);
            Controls.Add(panel1);
            Name = "MainForm";
            Text = "Form1";
            Load += MainForm_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnAdd;
        private FlowLayoutPanel flowTasksPanel;
    }
}
