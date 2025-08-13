using System.ComponentModel.DataAnnotations;

namespace EF.CompareOrderList
{
    public class CompareOrderListData
    {
        // 表示主键特性
        [Key]
        public string? TaskCode { get; set; }
        public int TaskTypeID { get; set; }
        public int GroupID { get; set; }
        public int ProductTypeID { get; set; }
        public string? OrderByNumber { get; set; }
    }
}