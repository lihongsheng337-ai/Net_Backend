using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NetProject.api.Models.Entity
{
    public class MenuEntity
    {
        public Guid MenuId { get; set; }
        public Guid MenuFatherId { get; set; }
        public string MenuTitle { get; set; }

        public string MenuDescribe { get; set; }

        public string MenuType { get; set; }

        public string MenuUrl { get; set; }

        public string MenuDisabled { get; set; }

        public DateTime MenuAddTime { get; set; }
        public DateTime MenuModifyTime { get; set; }

    }
}