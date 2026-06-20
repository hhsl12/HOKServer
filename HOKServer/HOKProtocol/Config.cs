using System;
using System.Collections.Generic;
using System.Text;

namespace HOKProtocol
{
    public class ServerConfig
    {
        //确认匹配倒计时:15秒
        public const int ConfirmCountDown = 15;
        //选址英雄倒计时 15秒
        public const int SelectCountDown = 15;
        public const string LocalDevItnerIP = "192.168.156.26";
        public const int UdpPort = 17666;
    }
}
