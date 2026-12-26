using Common.Response;
using DataHub.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.WebResponse
{
    public class RespAddNewModel
    {
        public RspCommon<BtUser>? UserData { get; set; }

        public RspCommon<BtGrp>? UserGrp { get; set; }

        public RspCommon<BtTran>? TranData { get; set; }
    }
}
