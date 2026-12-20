using System;
using System.Windows.Forms;

namespace BookRecommendations
{
    public partial class AdminForm : Form
    {
        private readonly BookRepository _books = new BookRepository();

        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            dgvBooks.DataSource = _books.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Упрощённо: добавление без проверок
            MessageBox.Show("Функция добавления книги будет реализована.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция удаления книги будет реализована.");
        }
    }
}
