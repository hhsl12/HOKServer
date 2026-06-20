using HOKProtocol;
using PENet;
using System;
using System.Collections.Generic;
using System.Text;

namespace HOKServer
{
    /// <summary>
    /// .net core 服务端session链接
    /// </summary>
    public class ServerSession : KCPSession<HOKMsg>
    {
        protected override void OnConnected()
        {
            this.ColorLog(PEUtils.LogColor.Green, "Client Online sid:{0}", m_sid);

        }

        protected override void OnDisConnected()
        {
            this.Warn("Client offline sid {0}", m_sid);
        }

        protected override void OnReciveMsg(HOKMsg msg)
        {
            this.Log("RcvPack CMD:{0}", msg.cmd.ToString());
            NetSvc.Instance.AddMsgQue(this, msg);   
        }

        protected override void OnUpdate(DateTime now)
        {
        }
    }
}
