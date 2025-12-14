using System;
using Todo.Mappers;
using Todo.ViewModels;

namespace Todo.Services;

public class AuthService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AuthMapper mapper;

        public AuthService(IHttpContextAccessor httpContextAccessor, AuthMapper mapper)
        {
            _httpContextAccessor = httpContextAccessor;
            this.mapper = mapper ?? new AuthMapper();
        }

        private HttpContext HttpContext => _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HttpContext n'est pas disponible");

        public void login(LoginVM vm)
        {
            //mapper.toModel(vm);
            if(vm.Login == "admin" && vm.Password == "admin")
            {
                HttpContext.Session.SetString("isAuth", "");
            }
            
        }

}
