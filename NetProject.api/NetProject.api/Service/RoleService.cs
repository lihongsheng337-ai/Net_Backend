using System;
using NetProject.api.Models.Request;
using NetProject.api.Models.Response;
using NetProject.api.Repository;

namespace NetProject.api.Service
{
    public class RoleService
    {
        private readonly RoleRepository _roleRepository;

        public RoleService()
        {
            _roleRepository = new RoleRepository();
        }
        public bool Add(SaveRoleRequest request)
        {
            return _roleRepository.Add(request);
        }
        public bool Edit (SaveRoleRequest request)
        {
            return _roleRepository.Edit(request);
        }

        public RolePageListResponse List(RolePageListRequest request)
        {
            return _roleRepository.List(request);
        }

        public bool BindMenu(MenuBindRequest request)
        {
            return _roleRepository.BindMenu(request);
        }

        public SaveRoleResponse Detail(Guid id)
        {
            return _roleRepository.Detail(id);
        }
    }
}