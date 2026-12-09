namespace TodolistApp.Controls
{
    partial class TaskCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            chkCompleted = new CheckBox();
            lblTitle = new Label();
            lblDescription = new Label();
            lblDueDate = new Label();
            btnEdit = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // chkCompleted
            // 
            chkCompleted.AutoSize = true;
            chkCompleted.Location = new Point(21, 24);
            chkCompleted.Name = "chkCompleted";
            chkCompleted.Size = new Size(18, 17);
            chkCompleted.TabIndex = 0;
            chkCompleted.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.Location = new Point(78, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(63, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "label1";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.ForeColor = Color.Gray;
            lblDescription.Location = new Point(91, 46);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(50, 20);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "label2";
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblDueDate.ForeColor = Color.DarkBlue;
            lblDueDate.Location = new Point(109, 66);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(43, 17);
            lblDueDate.TabIndex = 3;
            lblDueDate.Text = "label3";
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(317, 30);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "изменить";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(436, 30);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "удалить";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // TaskCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(lblDueDate);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Controls.Add(chkCompleted);
            Name = "TaskCard";
            Size = new Size(560, 95);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkCompleted;
        private Label lblTitle;
        private Label lblDescription;
        private Label lblDueDate;
        private Button btnEdit;
        private Button btnDelete;
    }
}
