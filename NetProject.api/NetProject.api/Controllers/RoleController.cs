using System;
using System.Web.Http;
using NetProject.api.Models.Request;
using NetProject.api.Models.Response;
using NetProject.api.Service;

namespace NetProject.api.Controllers
{
    [RoutePrefix("api/role")]
    public class RoleController : ApiController
    {
        private readonly RoleService _roleService;

        //空参构造器
        public RoleController()
        {
            _roleService = new RoleService();
        }
        
        [HttpPost]
        [Route("save")]
        public IHttpActionResult Save([FromBody]SaveRoleRequest request)
        {
            switch (request.Sign)
            {
                case 1:
                    _roleService.Add(request);
                    break;
                case 0:
                    _roleService.Edit(request);
                    break;
            }
            return Ok(new { message = "成功" });
        }

        [HttpGet]
        [Route("detail")]
        public IHttpActionResult Detail(Guid id)
        {
            return Ok(_roleService.Detail(id));
        }
        
        [HttpPost]
        [Route("list")]
        public IHttpActionResult List([FromBody]RolePageListRequest request )
        {
            return Ok( _roleService.List(request));
        }

        [HttpPost]
        [Route("bindMenu")]
        public IHttpActionResult BindMune(MenuBindRequest request)
        {
            _roleService.BindMenu(request);
            return Ok(new{message ="成功"});
        }

        [HttpDelete]
        [Route("delete")]
        public IHttpActionResult Delete(Guid id)
        {
            
            return Ok();
        }
    }
}