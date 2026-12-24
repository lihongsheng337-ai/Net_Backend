using NetProject.api.Models.Request;
using NetProject.api.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NetProject.api.Models.Response;

namespace NetProject.api.Service
{
    public class MenuService
    {
        private readonly MenuRepository _menuRepository;
        public MenuService()
        {
            _menuRepository = new MenuRepository();
        }
        public bool AddMenu(CreateMenuRequest request)
        {
            _menuRepository.AddMenu(request);


            return true;
         }
        public bool Edit(CreateMenuRequest request)
        {
            _menuRepository.Edit(request);
            return true;
        }
        
        
        public MenuDetailResponse Detail(Guid menuId)
        {
            return _menuRepository.MenuDetail(menuId);
        }

        public List<MenuTreeResponse> MenuTree()
        {
            return _menuRepository.MenuTree();
        }
        
        
    }
    
    
    
}