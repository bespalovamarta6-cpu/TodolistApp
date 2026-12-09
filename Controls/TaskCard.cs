using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TodolistApp.Models;

namespace TodolistApp.Controls
{
    public partial class TaskCard : UserControl
    {
        public TodoTask TaskData { get; private set; } = null!;
        
        public event EventHandler<TodoTask>? OnEditRequested;
        public event EventHandler<TodoTask>? OnDeleteRequested;
        public event EventHandler<TodoTask>? OnStatusChanged;

        public TaskCard()
        {
            InitializeComponent();

            chkCompleted.CheckedChanged += (s, e) =>
            {
                if (TaskData == null) return;
                TaskData.IsCompleted = chkCompleted.Checked;
                UpdateVisualState();
                OnStatusChanged?.Invoke(this, TaskData);
            };

            btnEdit.Click += (s, e) => OnEditRequested?.Invoke(this, TaskData);

            btnDelete.Click += (s, e) => OnDeleteRequested?.Invoke(this, TaskData);
        }

        public void BindData(TodoTask task)
        {
            TaskData = task;
            lblTitle.Text = task.Title;
            lblDescription.Text = string.IsNullOrWhiteSpace(task.Description) ? "Без описания" : task.Description;
            lblDueDate.Text = task.DueDate.HasValue ? $"Срок: {task.DueDate.Value:dd.MM.yyyy}" : "Без срока";

            chkCompleted.Checked = task.IsCompleted;
            UpdateVisualState();
        }

        private void UpdateVisualState()
        {
            var style = TaskData.IsCompleted ? FontStyle.Strikeout : FontStyle.Regular;
            lblTitle.Font = new Font(lblTitle.Font, FontStyle.Bold | style);
            lblTitle.ForeColor = TaskData.IsCompleted ? Color.Gray : Color.Black;
            BackColor = TaskData.IsCompleted ? Color.WhiteSmoke : Color.White;
        }
    }
}
