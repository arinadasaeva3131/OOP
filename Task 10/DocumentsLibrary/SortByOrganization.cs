using System;
using System.Collections;

namespace DocumentsLibrary
{
    public class SortByOrganization : IComparer
    {
        public int Compare(object x, object y)
        {
            if (ReferenceEquals(x, y))
                return 0;

            if (x == null)
                return -1;

            if (y == null)
                return 1;

            var first = x as Document;
            var second = y as Document;
            if (first == null || second == null)
                throw new ArgumentException("Сравниваемые объекты должны быть документами.");

            return string.Compare(first.Organization, second.Organization, StringComparison.OrdinalIgnoreCase);
        }
    }
}