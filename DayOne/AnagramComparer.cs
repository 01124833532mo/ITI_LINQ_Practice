using System.Diagnostics.CodeAnalysis;

namespace DayOne
{
    public class AnagramComparer : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y)
        {
            if (x == null || y == null)
                return false;
            return Normalize(x) == Normalize(y);
        }

        public int GetHashCode([DisallowNull] string obj)
        {
            return Normalize(obj).GetHashCode();
        }

        private string Normalize(string input)
        {
            return new string(input.ToLower().OrderBy(c => c).ToArray());
        }
    }
}
