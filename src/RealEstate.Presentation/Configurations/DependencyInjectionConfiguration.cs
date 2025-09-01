//using CloudinaryDotNet;
//using RealEstate.Application.Interfaces;
//using RealEstate.Application.Services.Helpers;
//using RealEstate.Application.Services.ServiceImplementations;
//using RealEstate.Application.Services.ServiceInterfaces;
//using RealEstate.Infrastructure.Persistence.Repositories;

//namespace RealEstate.Server.Configurations
//{
//    public static class DependencyInjectionConfiguration
//    {
//        public static void ConfigureDependencies(this IServiceCollection services)
//        {
//            services.AddScoped<IUserRepository, UserRepository>();
//            services.AddScoped<IBookRepository, BookRepository>();
//            services.AddScoped<ILanguageRepository, LanguageRepository>();
//            services.AddScoped<IReviewRepository, ReviewRepository>();
//            services.AddScoped<IBookService, BookService>();
//            services.AddScoped<ILanguageService, LanguageService>();
//            services.AddScoped<IReviewService, ReviewService>();
//            services.AddScoped<IGenreRepository, GenreRepository>();
//            services.AddScoped<IGenreService, GenreService>();
//            services.AddScoped<IUserService, UserService>();
//            services.AddScoped<IRoleRepository, RoleRepository>();
//            services.AddScoped<IRoleService, RoleService>();
//            services.AddScoped<IAuthService, AuthService>();
//            services.AddScoped<ITokenService, TokenService>();
//            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
//            services.AddSingleton<Cloudinary>();


//            //services.AddScoped<IValidator<UserCreateDto>, UserCreateDtoValidator>();
//            //services.AddScoped<IValidator<LoginDto>, UserLoginDtoValidator>();
//            //services.AddScoped<IValidator<ContactCreateDto>, ContactCreateDtoValidator>();
//            //services.AddScoped<IValidator<ContactDto>, ContactDtoValidator>();
//        }
//    }
//}
