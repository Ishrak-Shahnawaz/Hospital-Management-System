using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagement.Models
{
    [Table("BranchWorkingHours")]
    public class BranchWorkingHours
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int working_hour_id { get; set; }

        // Index now just on branch_id (since day_of_week is removed)
        [Index("IX_Branch_WorkingHours", IsUnique = false)]
        public int branch_id { get; set; }

        public TimeSpan? day_start_time { get; set; }
        public TimeSpan? day_end_time { get; set; }
        public TimeSpan? break1_start_time { get; set; }
        public TimeSpan? break1_end_time { get; set; }
        public TimeSpan? break2_start_time { get; set; }
        public TimeSpan? break2_end_time { get; set; }

        // New column: slot duration in minutes (e.g., 25)
        [Range(1, 240)]
        public int slot_duration { get; set; } = 25;

        public bool is_open { get; set; }

        [ForeignKey("branch_id")]
        public virtual Branch Branch { get; set; }
    }
}