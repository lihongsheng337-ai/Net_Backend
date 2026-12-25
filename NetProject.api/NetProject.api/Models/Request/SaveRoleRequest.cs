using System;

namespace NetProject.api.Models.Request
{
    public class SaveRoleRequest
    {
        public Guid RoleId { get; set; }
        public string RoleTitle { get; set; }
        public string RoleDisabled { get; set; }
        public string RoleDescribe { get; set; }
        //1-add    0-edit
        public int Sign { get; set; }
    }
}