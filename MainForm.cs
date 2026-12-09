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
    }
}
