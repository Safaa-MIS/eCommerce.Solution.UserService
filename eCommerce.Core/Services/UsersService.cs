using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;

namespace eCommerce.Core.Services;

internal class UsersService : IUsersService
{
    private readonly IUsersRepository _usersRepository;
    private readonly IMapper _mapper;
    public UsersService(IUsersRepository usersRepository,IMapper mapper)
    {
        _usersRepository = usersRepository;
        _mapper = mapper;
    }
    public async Task<AuthenticationResponse> Login(LoginRequest loginRequest)
    {
        ApplicationUser? applicationUser = await _usersRepository.GetUserByEmailAndPassword(loginRequest.Email, loginRequest.password);
        if (applicationUser == null)
        {
            return null;
        }
        return _mapper.Map<AuthenticationResponse>(applicationUser) with
        {
            Success = true,
            Token = "token"
        };
        //return new AuthenticationResponse
        //(
        //    applicationUser.UserID,
        //    applicationUser.Email,
        //    applicationUser.PersonName,
        //    applicationUser.Gender,
        //    "Test Token",
        //    true
        //);
    }
    public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
    {
        //Create a new ApplicationUser object from RegisterRequest
        ApplicationUser user = _mapper.Map<ApplicationUser>(registerRequest);
        ApplicationUser? registeredUser = await _usersRepository.AddUser(user);
        if (registeredUser == null)
        {
            return null;
        }

        //Return success response
        //return new AuthenticationResponse(registeredUser.UserID, registeredUser.Email, registeredUser.PersonName, registeredUser.Gender, "token", Success: true);
        return _mapper.Map<AuthenticationResponse>(registeredUser) with { Success = true, Token = "token" };
    }
}
