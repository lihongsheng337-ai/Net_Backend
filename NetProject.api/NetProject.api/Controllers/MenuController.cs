using NetProject.api.Models.Request;
using NetProject.api.Service;
using System.Web.Http;
using System;
using Microsoft.Ajax.Utilities;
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
        [Route("save")]
        public IHttpActionResult SaveMenu([FromBody] CreateMenuRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest("请求参数不能为空");
                }

                switch (request.Sign)   
                {
                    case 1:
                        _menuService.AddMenu(request);
                        break;
                    case 0:
                        _menuService.Edit(request);
                        break;
                }
                return Ok(new{message = "成功"});
            }
            catch (Exception e)
            {
                System.Diagnostics.Trace.TraceError(e.ToString());
                return Content(System.Net.HttpStatusCode.InternalServerError,
                    new { Message = "保存失败" });
            }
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


        [HttpPost]
        [Route("pageList")]
        public IHttpActionResult List([FromBody] MenuListRequest request)
        {
            MenuPageResponse menuPageResponse = _menuService.List(request);
            return Ok(menuPageResponse);
        }

        [HttpDelete]
        [Route("delete")]
        public IHttpActionResult Delete(Guid id)
        {
            
            return Ok();
        }
    }
}