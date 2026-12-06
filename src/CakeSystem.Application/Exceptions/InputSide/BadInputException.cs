namespace CakeSystem.Application.Exceptions.InputSide
{
    public class BadInputException
          : AppException
    {
        public BadInputException(string message) : base(message)
        {
        }
    }
}
