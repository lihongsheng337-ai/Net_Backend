using NetProject.api.Models.Request;
using NetProject.api.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

        public MenuPageResponse List(MenuListRequest request)
        {
            MenuPageResponse rowList = _menuRepository.PageList(request);
            int total = rowList.Total;
            List<MenuItemResponse> rows = rowList.Rows;
            //处理rows,把子节点挂在父节点上面
            Dictionary<Guid, MenuItemResponse> dictionary = rows.ToDictionary(menu => menu.MenuId);
            //新建一个空集合用来存放最终的数据
            List<MenuItemResponse> list = new List<MenuItemResponse>();
            
            foreach (MenuItemResponse row in rows)
            {
                
                //找出根节点
                Guid? fatherId = row.MenuFatherId;
                if (fatherId.Value == Guid.Empty)
                {
                    list.Add(row);
                    continue;
                }
                MenuItemResponse parent = dictionary[row.MenuFatherId];
                
                //找出子节点
                parent.Children.Add((row));
            }

            rowList.Rows = list;
            rowList.Total = total;
            
            return rowList;
        }
        
    }
    
    
    
}