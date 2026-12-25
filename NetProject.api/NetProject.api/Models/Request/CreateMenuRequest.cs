using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NetProject.api.Models.Request
{
    public class CreateMenuRequest
    {
        public Guid MenuId { get; set; }
        public Guid? MenuFatherId { get; set; }
        public string MenuTitle { get; set; }
        public string MenuDescribe { get; set; }
        //1-菜单   0-按钮
        public string MenuType { get; set; }
        public string MenuUrl { get; set; }
        public string MenuDisabled { get; set; }
        //1-add    0-edit
        public int Sign { get; set; }
        
       

    }
}