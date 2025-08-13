using System.ComponentModel.DataAnnotations;

namespace EF.ToggleGroupList
{
    public class ToggleGroupData
    {
        [Key]
        public int Id { get; set; }
        public int UUGroupID { get; set; }
        public string? GroupByName { get; set; }
        public bool GroupState { get; set; }
        public string? GroupDescription { get; set; }
    }
}