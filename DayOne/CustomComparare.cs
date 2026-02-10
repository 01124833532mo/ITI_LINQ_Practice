namespace DayOne
{
    public class CustomComparare : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {

            return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
        }
    }
}
