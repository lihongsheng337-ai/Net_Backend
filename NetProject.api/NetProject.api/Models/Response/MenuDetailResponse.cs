using System;


namespace NetProject.api.Models.Response
{
    public class MenuDetailResponse
    {
        public Guid MenuId { get; set; }
        public Guid? MenuFatherId { get; set; }
        public string MenuFatherTitle { get; set; }
        public string MenuTitle { get; set; }
        public string MenuType { get; set; }
        public string MenuUrl { get; set; }
        public string MenuDisabled { get; set; }
        public string MenuDescribe { get; set; }
        
        public DateTime MenuAddTime{ get; set; }
        
        public DateTime MenuModifyTime{ get; set; }
    }
}