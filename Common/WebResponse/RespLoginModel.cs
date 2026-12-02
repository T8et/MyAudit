using System;
using System.Collections.Generic;
using System.Text;

namespace Common.WebResponse
{
    public class RespLoginModel
    {
        public string? reqAcc { get; set; }
        public string? token { get; set; }
        public DateTime? expireTime { get; set; }
    }
}
