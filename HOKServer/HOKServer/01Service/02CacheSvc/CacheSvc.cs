using HOKProtocol;
using System;
using System.Collections.Generic;
using System.Text;

namespace HOKServer
{
    /// <summary>
    /// 缓存服务
    /// </summary>
    public class CacheSvc:Singleton<CacheSvc>
    {
        //acct-session
        private Dictionary<string, ServerSession> onLineAcctDic;
        //session-userdata
        private Dictionary<ServerSession, UserData> onLineSessionDic;
        public override void Init()
        {
            base.Init();

            onLineAcctDic=new Dictionary<string, ServerSession>();
            onLineSessionDic=new Dictionary<ServerSession, UserData>();

            this.Log("CacheSvc Init Done.");

        }
        public override void Update()
        {
            base.Update();
        }

        public bool IsAcctOnline(string acct)
        {
            return onLineAcctDic.ContainsKey(acct);
        }


        public void AcctOnLine(string acct, ServerSession session, UserData playerData)
        {
            onLineAcctDic.Add(acct, session);
            onLineSessionDic.Add(session, playerData);
        }


        public UserData GetUserDataBySession(ServerSession session)
        {
            if (onLineSessionDic.TryGetValue(session, out UserData playerData))
            {
                return playerData;
            }
            else
            {
                return null;
            }

        }

    }
}
