using System;
using System.Collections.Generic;
using System.Text;

namespace HOKServer
{
    /// <summary>
    /// 业务系统基类 给业务套了一层业务系统基类 业务依赖服务类
    /// </summary>
    public abstract class SystemRoot<T>:Singleton<T> where T:new ()
    {
        protected NetSvc netSvc=null;
        protected CacheSvc cacheSvc = null;
        protected TimerSvc timerSvc = null;

        public override void Init()
        {
            base.Init();

            netSvc = NetSvc.Instance;
            cacheSvc=CacheSvc.Instance;
            timerSvc = TimerSvc.Instance;
        }

        public override void Update()
        {
            base.Update();
        }
    }
}
