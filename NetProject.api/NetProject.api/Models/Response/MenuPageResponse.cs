using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

namespace NetProject.api.Models.Response
{
    public class MenuPageResponse
    {
        public int Total { get; set; } 
        public List<MenuItemResponse> Rows { get; set; } = new List<MenuItemResponse>();
    }
    
    public class MenuItemResponse
    {
        
        public Guid MenuId { get; set; }
        public Guid MenuFatherId { get; set; }
        public string MenuTitle { get; set; }
        public string MenuType { get; set; }
        public string MenuUrl { get; set; }
        public string MenuDisabled { get; set; }
        public string MenuDescribe { get; set; }
        [JsonProperty("children")] 
        public List<MenuItemResponse> Children { get; set; } = new List<MenuItemResponse>();
    }
    
    
}