using HOKProtocol;
using System;
using System.Collections.Generic;
using System.Text;

namespace HOKServer
{
    /// <summary>
    /// 登录业务系统
    /// </summary>
    public class LoginSys:SystemRoot<LoginSys>
    {
        public override void Init()
        {
            base.Init();
            this.Log("LoginSys Init Done.");

        }
        public override void Update()
        {
            base.Update();
        }

        public void ReqLogin(MsgPack pack)
        {
            ReqLogin data = pack.msg.reqLogin;

           HOKMsg msg = new HOKMsg()
           {
               cmd=CMD.RspLogin
           };

            if (cacheSvc.IsAcctOnline(data.acct))
            {
                //已上线返回错误信息
                msg.error = ErrorCode.AcctIsOnLine;
            }
            else
            {
                //未上线没有缓存 创建账号数据

                uint sid = pack.session.GetSessionID();
                UserData ud = new UserData()
                {
                    id=sid,
                    name="HHsl_"+sid,
                    lv=30,
                    exp=10086,
                    coin=999,
                    diamond=777,
                    ticket=0,
                    heroSelectDatas=new List<HeroSelectData>()
                    {
                        new HeroSelectData
                        {
                            heroID=101,

                        },
                        new HeroSelectData()
                        {
                            heroID=102,
                        }
                    }
                };

                msg.rspLogin = new RspLogin()
                {
                    userData=ud,
                };

                cacheSvc.AcctOnLine(data.acct, pack.session,ud);
            }

            pack.session.SendMsg(msg);
        }
    }
}
