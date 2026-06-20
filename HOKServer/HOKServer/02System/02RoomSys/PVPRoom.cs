using HOKProtocol;
using PENet;
using System;
using System.Collections.Generic;
using System.Text;

namespace HOKServer
{
    /// <summary>
    /// 对战房间
    /// </summary>
    public class PVPRoom
    {
        public uint roomID;
        public PVPEnum pvpEnum = PVPEnum.None;
        //session和selectarr是一一对应的关系
        public ServerSession[] sessionArr;

        private SelectData[] selectArr = null;
        public SelectData[] SelectArr
        {
            set
            {
                selectArr=value;
            }
            get
            {
                return selectArr; 
            }
        }

        private Dictionary<RoomStateEnum, RoomStateBase> fsm = new Dictionary<RoomStateEnum, RoomStateBase>();
        private RoomStateEnum currentRoomState = RoomStateEnum.None;
        public PVPRoom(uint roomID, PVPEnum pvpEnum, ServerSession[] sessionArr)
        {
            this.roomID = roomID;
            this.pvpEnum = pvpEnum;
            this.sessionArr = sessionArr;

            fsm.Add(RoomStateEnum.Confirm, new RoomStateConfigrm(this));
            fsm.Add(RoomStateEnum.Select, new RoomStateSelect(this));
            fsm.Add(RoomStateEnum.Load, new RoomStateLoad(this));
            fsm.Add(RoomStateEnum.Fight, new RoomStateFight(this));
            fsm.Add(RoomStateEnum.End, new RoomStateEnd(this));


            ChangeRoomState(RoomStateEnum.Confirm);
        }


        public void ChangeRoomState(RoomStateEnum targetState)
        {
            if (currentRoomState == targetState) return;
            if (fsm.ContainsKey(targetState))
            {
                if (currentRoomState != RoomStateEnum.None)
                {
                    fsm[currentRoomState].Exit();
                }
                fsm[targetState].Enter();
                currentRoomState = targetState;
            }

        }

        public void BroadcastMsg(HOKMsg msg)
        {
            byte[] bytes = KCPTool.Serialize(msg);
            if (bytes != null)
            {
                for (int i = 0; i < sessionArr.Length; i++)
                {
                    sessionArr[i].SendMsg(bytes);
                }
            }
        }

        public int GetPosIndex(ServerSession session)
        {
            int posIndex = 0;
            for (int i = 0; i < sessionArr.Length; i++)
            {
                if (sessionArr[i].Equals(session))
                {
                    posIndex = i;
                }
            }
            return posIndex;
        }
        public void SndConfirm(ServerSession session)
        {
            if (currentRoomState == RoomStateEnum.Confirm)
            {
                if (fsm[currentRoomState] is RoomStateConfigrm state)
                {
                    state.UpdateConfirmState(GetPosIndex(session));
                }
            }
        }


        public void SndSelect(ServerSession session, int herID)
        {
            if (currentRoomState == RoomStateEnum.Select)
            {
                if (fsm[currentRoomState] is RoomStateSelect state)
                {
                    state.UpdateHerSelect(GetPosIndex(session),herID);
                }
            }
        }
        public void SndLoadPrg(ServerSession session, int percen)
        {
            if (currentRoomState == RoomStateEnum.Load)
            {
                if (fsm[currentRoomState] is RoomStateLoad state)
                {
                    state.UpdateLoadState(GetPosIndex(session), percen);
                }
            }
        }
        public void ReqBattleSdtart(ServerSession session)
        {
            if (currentRoomState == RoomStateEnum.Load)
            {
                if (fsm[currentRoomState] is RoomStateLoad state)
                {
                    state.UpdateLoadDone(GetPosIndex(session));
                }
            }
        }

    }


}
