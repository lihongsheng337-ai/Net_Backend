using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NetProject.api.Models.Entity
{
    public class MenuEntity
    {
        public Guid menuId { get; set; }
        public Guid menuFatherId { get; set; }
        public string menuTitle { get; set; }

        public string menuDescribe { get; set; }

        public string menuType { get; set; }

        public string menuUrl { get; set; }

        public string menuDisabled { get; set; }

        public DateTime menuAddTime { get; set; }
        public DateTime menuModifyTime { get; set; }

    }
}