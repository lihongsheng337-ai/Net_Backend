using System;
using System.Collections.Generic;

namespace NetProject.api.Models.Request
{
    public class MenuBindRequest
    {
        public Guid RelationRoleId { get; set; }
        public List<RelationMenuId> RelationMenuIds { get; set; } = new List<RelationMenuId>();

    }

    public class RelationMenuId
    {
        public Guid MenuId { get; set; }
    }
}