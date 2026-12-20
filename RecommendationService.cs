using System.Collections.Generic;
using System.Linq;

namespace BookRecommendations
{
    public class RecommendationService
    {
        private readonly BookRepository _books = new BookRepository();
        private readonly EventRepository _events = new EventRepository();

        public List<Book> GetRecommendations(int userId, int topN)
        {
            var allBooks = _books.GetAll();
            var seenIds = _events.GetBookIdsByUser(userId);

            if (seenIds.Count == 0)
                return GetPopularBooks(topN);

            var seenGenres = allBooks
                .Where(b => seenIds.Contains(b.BookId))
                .Select(b => b.Genre)
                .Where(g => !string.IsNullOrEmpty(g))
                .Distinct()
                .ToList();

            var candidates = allBooks
                .Where(b => !seenIds.Contains(b.BookId) && seenGenres.Contains(b.Genre))
                .Take(topN)
                .ToList();

            return candidates.Count > 0 ? candidates : GetPopularBooks(topN);
        }

        public List<Book> GetPopularBooks(int topN)
        {
            return _books.GetAll().Take(topN).ToList();
        }

        public List<Book> FilterSeen(int userId, List<Book> candidates)
        {
            var seen = _events.GetBookIdsByUser(userId);
            return candidates.Where(b => !seen.Contains(b.BookId)).ToList();
        }
    }
}