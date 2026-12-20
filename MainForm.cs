using System;
using System.Windows.Forms;

namespace BookRecommendations
{
    public partial class MainForm : Form
    {
        private readonly RecommendationService _service = new RecommendationService();
        private int _userId;

        private Label label1;
        private TextBox txtUserId;
        private Button btnRecommend;
        private DataGridView dgvRecommendations;

        public MainForm(int userId = 1)
        {
            InitializeComponent();
            _userId = userId;
            txtUserId.Text = _userId.ToString();
        }

        private void btnRecommend_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtUserId.Text, out int userId))
                {
                    MessageBox.Show("Введите корректный ID пользователя.");
                    return;
                }

                var recs = _service.GetRecommendations(userId, 5);
                dgvRecommendations.DataSource = recs;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.btnRecommend = new System.Windows.Forms.Button();
            this.dgvRecommendations = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecommendations)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID пользователя:";
            // 
            // txtUserId
            // 
            this.txtUserId.Location = new System.Drawing.Point(111, 13);
            this.txtUserId.Name = "txtUserId";
            this.txtUserId.Size = new System.Drawing.Size(561, 20);
            this.txtUserId.TabIndex = 1;
            // 
            // btnRecommend
            // 
            this.btnRecommend.Location = new System.Drawing.Point(15, 39);
            this.btnRecommend.Name = "btnRecommend";
            this.btnRecommend.Size = new System.Drawing.Size(657, 23);
            this.btnRecommend.TabIndex = 2;
            this.btnRecommend.Text = "Получить рекомендации";
            this.btnRecommend.UseVisualStyleBackColor = true;
            this.btnRecommend.Click += new System.EventHandler(this.btnRecommend_Click);
            // 
            // dgvRecommendations
            // 
            this.dgvRecommendations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecommendations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecommendations.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvRecommendations.Location = new System.Drawing.Point(0, 68);
            this.dgvRecommendations.Name = "dgvRecommendations";
            this.dgvRecommendations.Size = new System.Drawing.Size(684, 393);
            this.dgvRecommendations.TabIndex = 3;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(684, 461);
            this.Controls.Add(this.dgvRecommendations);
            this.Controls.Add(this.btnRecommend);
            this.Controls.Add(this.txtUserId);
            this.Controls.Add(this.label1);
            this.Name = "MainForm";
            this.Text = "Главная";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecommendations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}