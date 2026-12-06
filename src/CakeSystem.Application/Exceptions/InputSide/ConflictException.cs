using System;
using System.Collections.Generic;
using System.Text;

namespace CakeSystem.Application.Exceptions.InputSide
{
    public class ConflictException
        : AppException
    {
        public ConflictException(string message) : base(message)
        {
        }
    }
}
