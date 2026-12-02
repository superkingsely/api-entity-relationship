


public static class ToUser
{
    public static User MapToUser(this CreateUserDto createUserDto)
    {
        return new User
        {
            Name = createUserDto.Name,
            Email = createUserDto.Email,
            Password = createUserDto.Password
        };
    }
}   