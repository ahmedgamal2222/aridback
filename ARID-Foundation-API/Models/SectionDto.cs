namespace ARID.Models
{
    public class SectionDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Indx { get; set; }
        public bool IsMenu { get; set; }
        public bool IsHomePage { get; set; }
        public bool IsFooter { get; set; }
        public ViewType ViewType { get; set; }
        public int? LanguageId { get; set; } // ✅ المطلوب فقط
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<SectionContentDto>? Contents { get; set; }
    }
}
