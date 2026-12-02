using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.WebResponse
{
    public class ReqLoginModel
    {
        public string? usercode { get; set; }
        public string? password { get; set; }
    }
}
