using Core.Result.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Result.Concrete
{
    public class Result : IResult
    {
        public string Message { get; }

        public bool IsSuccess { get; }
        public Result(bool isSucces)
        {
            IsSuccess = isSucces;
        }

        public Result(string message, bool isSucces) : this(isSucces)
        {
            Message = message;
        }
    }
}
