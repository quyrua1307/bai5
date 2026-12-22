using System.ComponentModel;

namespace bai5
{
    public class Student
    {
        [DisplayName("Mã SV")]
        public int Id { get; set; }

        [DisplayName("Họ và tên")]
        public required string FullName { get; set; }

        [DisplayName("Điểm")]
        public double Grade { get; set; }

        [Browsable(false)]
        public int ClassId { get; set; } // FK

        [DisplayName("Lớp")]
        public Class? Class { get; set; } // Navigation

        public override string ToString()
        {
            return $"{Id} - {FullName} - {Grade}";
        }
    }
}
