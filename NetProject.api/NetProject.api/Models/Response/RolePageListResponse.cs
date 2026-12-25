using System;
using System.Collections.Generic;

namespace NetProject.api.Models.Response
{
    public class RolePageListResponse
    {
       public int Total { get; set; }
       public List<RoleItem> RoleItems { get; set; } = new List<RoleItem>();
    }

    public class RoleItem
    {
        public Guid RoleId { get; set; }
        public string RoleTitle { get; set; }
        public string RoleDescribe { get; set; }
        public string RoleDisabled { get; set; }
    }
}