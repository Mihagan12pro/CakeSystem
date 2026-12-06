namespace CakeSystem.Application.Exceptions.InputSide
{
    public class ForbidException
        : AppException
    {
        public ForbidException(string message) : base(message)
        {
        }
    }
}
