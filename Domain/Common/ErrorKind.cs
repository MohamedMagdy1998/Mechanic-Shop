using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Common;

public enum ErrorKind
{
    Failure,                 // status code : 500
    Unexpected,             // status code : 500
    Validation,            // status code : 400
    Conflict,             // status code : 409
    NotFound,            // status code : 404
    Unauthorized,       // status code : 401
    Forbidden,         // status code : 403
}
