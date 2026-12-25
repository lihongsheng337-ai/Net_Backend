using System;

namespace NetProject.api.Models.Entity
{
    public class RoleEntity
    {
        public Guid RoleId { get; set; }
        public string RoleTitle { get; set; }
        public string RoleDescribe { get; set; }
        public string RoleDisabled { get; set; }
        public DateTime RoleAddTime { get; set; }
        public DateTime RoleModifyTime { get; set; }
    }
}