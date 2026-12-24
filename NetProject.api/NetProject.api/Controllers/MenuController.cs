using NetProject.api.Models.Request;
using NetProject.api.Service;
using System.Web.Http;
using System;
using NetProject.api.Models.Response;


namespace NetProject.api.Controllers
{
    [RoutePrefix("api/menus")]
    public class MenuController : ApiController
    {

        private readonly MenuService _menuService;
        // 构造函数：创建 Controller 时，先创建 MenuService
        public MenuController()
        {
            _menuService = new MenuService();
        }

        //新增菜单节点
        [HttpPost]
        [Route("add")]
        public IHttpActionResult SaveMenu([FromBody] CreateMenuRequest request)
        {
            
            if (request == null)
            {
                return BadRequest("请求参数不能为空");
            }

            if (request.Sign == 1)
            {
               bool flag =  _menuService.AddMenu(request);
                if (flag)
                {
                    return Ok(new {message = "成功", menuTitle = request.MenuTitle });
                }
                
            }
            else if (request.Sign == 0)
            {
                _menuService.Edit(request);
                return Ok();
            }
            return Ok();
        }
        
        //查看菜单详情
        [HttpGet]
        [Route("detail")]
        public IHttpActionResult Detail(Guid menuId)
        {
            if (menuId == Guid.Empty)
            {
                return BadRequest("菜单id错误");
            }

            MenuDetailResponse detail = _menuService.Detail(menuId);
            
            return Ok(detail);
        }

        [HttpGet]
        [Route("tree")]
        public IHttpActionResult MenuTree()
        {
            return Ok(_menuService.MenuTree());
        }
    }
}