using Dewi.Models.Common;

namespace Dewi.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Person> people { get; set; } = null!;
    }
}
