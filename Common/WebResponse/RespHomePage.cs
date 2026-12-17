using DataHub.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.WebResponse
{
    public class RespHomePage
    {
        public BtUser? UserData { get; set; }

        public List<BtTran>? TranData { get; set; }

        public RespTranList? lstdata { get; set; }

        public bool fullpage { get; set; } = false;
    }
}
