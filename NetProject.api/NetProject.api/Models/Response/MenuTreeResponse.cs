using System;

namespace NetProject.api.Models.Response
{
    public class MenuTreeResponse
    {
        public string MenuTitle { get; set; }
        public Guid? MenuFatherId { get; set; }
        public Guid MenuId { get; set; }
        
    }
}