using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Common.Abstractions;

public interface IResult
{
    bool IsSuccess { get; }
    
    List<Error> Errors { get; }
}


public interface IResult<out TValue> : IResult
{
    TValue Value { get; }

}