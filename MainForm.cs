using TodolistApp.Controls;
using TodolistApp.Data;
using Microsoft.EntityFrameworkCore;

namespace TodolistApp
{
    public partial class MainForm : Form
    {
        private readonly AppDbContext _dbContext;

        public MainForm()
        {
            InitializeComponent();
            _dbContext = new AppDbContext();
            _dbContext.Database.EnsureCreated();

            Load += async (s, e) => await LoadTasksAsync();
            flowTasksPanel.SizeChanged += (s, e) => ResizeCards();

            btnAdd.Click += async (s, e) =>
            {
                using var form = new Forms.TaskEditForm();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _dbContext.Tasks.Add(form.TaskItem);
                    await _dbContext.SaveChangesAsync();
                    await LoadTasksAsync();
                }
            };
        }

        private async Task LoadTasksAsync()
        {
            flowTasksPanel.Controls.Clear();

            var tasks = await _dbContext.Tasks
                .OrderBy(t => t.IsCompleted)
                .ThenByDescending(t => t.CreatedAt)
                .ToListAsync();

            foreach (var task in tasks)
            {
                var card = new TaskCard();
                card.BindData(task);
                card.Width = flowTasksPanel.ClientSize.Width - 25;

                card.OnStatusChanged += async (s, updatedTask) =>
                {
                    await _dbContext.SaveChangesAsync();
                };

                card.OnEditRequested += async (s, taskToEdit) =>
                {
                    using var form = new Forms.TaskEditForm(taskToEdit);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        await _dbContext.SaveChangesAsync();
                        await LoadTasksAsync();
                    }
                };

                card.OnDeleteRequested += async (s, taskToDelete) =>
                {
                    var confirm = MessageBox.Show($"Удалить задачу «{taskToDelete.Title}»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.Yes)
                    {
                        _dbContext.Tasks.Remove(taskToDelete);
                        await _dbContext.SaveChangesAsync();
                        await LoadTasksAsync();
                    }
                };

                flowTasksPanel.Controls.Add(card);
            }
        }

        private void ResizeCards()
        {
            foreach (Control control in flowTasksPanel.Controls)
            {
                control.Width = flowTasksPanel.ClientSize.Width - 25;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _dbContext.Dispose();
            base.OnFormClosed(e);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
