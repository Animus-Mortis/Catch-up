using System;

namespace CatchUp.Shared.Dto
{
    public class PingResponse
    {
        public string Message { get; set; } = "";
        public DateTime ServerTime { get; set; }
    }
}