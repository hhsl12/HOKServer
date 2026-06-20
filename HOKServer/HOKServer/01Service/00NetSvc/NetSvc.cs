using HOKProtocol;
using PENet;
using PEUtils;
using System.Collections.Generic;

namespace HOKServer
{

    public class MsgPack
    {
        public ServerSession session;
        public HOKMsg msg;
        public MsgPack(ServerSession session, HOKMsg msg)
        {
            this.session = session;
            this.msg = msg;
        }
    }

    /// <summary>
    /// 网络服务
    /// </summary>
    public class NetSvc : Singleton<NetSvc>
    {
        public static readonly string pkgque_lock = "kgque_lock";

        private KCPNet<ServerSession, HOKMsg> server = new KCPNet<ServerSession, HOKMsg>();

        private Queue<MsgPack> msgPacks = new Queue<MsgPack>();

        public override void Init()
        {
            base.Init();
            msgPacks.Clear();



            KCPTool.LogFunc = this.Log;
            KCPTool.WarnFunc = this.Warn;
            KCPTool.ErrorFunc = this.Error;
            KCPTool.ColorLogFunc = (Color, msg) =>
            {
                this.ColorLog((LogColor)Color, msg);
            };

            server.StartAsServer(ServerConfig.LocalDevItnerIP,ServerConfig.UdpPort);

            this.Log("NetSvc Init Done.");

        }
        public void AddMsgQue(ServerSession session,HOKMsg msg)
        {
            lock (pkgque_lock)
            {
                msgPacks.Enqueue(new MsgPack(session, msg));
            }
        }
        public override void Update()
        {
            base.Update();
            if (msgPacks.Count > 0)
            {
                lock (pkgque_lock)
                {
                    MsgPack msg = msgPacks.Dequeue();
                    HandoutMsg(msg);
                }
            }

        }

        //消息数据
        public void HandoutMsg(MsgPack pack)
        {
            switch (pack.msg.cmd)
            {
                case CMD.None:
                    break;
                case CMD.ReqLogin:
                    LoginSys.Instance.ReqLogin(pack);
                    break;
                case CMD.ReqMstch:
                    MatchSys.Instance.ReqMatch(pack);
                    break;
                case CMD.SndConfirm:
                    RoomSys.Instance.SendConfirm(pack);
                    break;
                case CMD.SndSelect:
                    RoomSys.Instance.SndSelect(pack);
                    break;
                case CMD.SndLoadPrg:
                    RoomSys.Instance.SndLoadPrg(pack);
                    break;
                case CMD.ReqBattleStart:
                    RoomSys.Instance.ReqBattleStart(pack);
                    break;

            }
        }
    }
}
