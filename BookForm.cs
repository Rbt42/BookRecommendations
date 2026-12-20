using System;
using System.Windows.Forms;

namespace BookRecommendations
{
    public partial class BookForm : Form
    {
        private readonly RatingRepository _ratings = new RatingRepository();
        private readonly int _userId;
        private readonly int _bookId;

        public BookForm(int userId, int bookId, string title, string author)
        {
            InitializeComponent();
            _userId = userId;
            _bookId = bookId;
            lblTitle.Text = title;
            lblAuthor.Text = author;
        }

        private void btnRate_Click(object sender, EventArgs e)
        {
            try
            {
                _ratings.AddRating(_userId, _bookId, (int)numRating.Value);
                MessageBox.Show("Оценка сохранена.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BookForm_Load(object sender, EventArgs e)
        {

        }
    }
}
