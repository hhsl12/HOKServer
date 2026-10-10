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
        public const string LocalDevItnerIP = "192.168.1.3";
        public const int UdpPort = 17666;
    }

    public class Configs
    {
        public const float ClientLogicFrameDeltaSec = 0.066f;//s
    }
}
