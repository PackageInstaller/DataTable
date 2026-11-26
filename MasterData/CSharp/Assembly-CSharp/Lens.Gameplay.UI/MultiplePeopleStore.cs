using System;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class MultiplePeopleStore : BaseStore
{
	private Action<uint> m_reqMaxAreaLineCallback;

	private uint m_maxArealine = 10u;

	public void ReqCSWorldGetMaxArealine(uint areaId, Action<uint> callback = null)
	{
		m_reqMaxAreaLineCallback = callback;
		CSWorldGetMaxArealineReq cSWorldGetMaxArealineReq = ProtoFactory.Get<CSWorldGetMaxArealineReq>();
		cSWorldGetMaxArealineReq.areaId = areaId;
		NetManager.SendMessage(CSProtoIDType.CSProtoGetMaxArealine, cSWorldGetMaxArealineReq, null, isMask: false);
	}

	public void SyncWorldMaxArealine(int errorCode, object netInfo)
	{
		if (errorCode <= 0)
		{
			CSWorldMaxArealineSync cSWorldMaxArealineSync = netInfo as CSWorldMaxArealineSync;
			m_maxArealine = cSWorldMaxArealineSync.maxArealine;
			m_reqMaxAreaLineCallback?.Invoke(m_maxArealine);
			m_reqMaxAreaLineCallback = null;
		}
	}

	public uint GetMaxArealine()
	{
		return m_maxArealine;
	}

	public override void Initialize()
	{
		AzurWorld.MultiPlayerCityMgr.ListenNetMsg(CSProtoIDType.CSProtoMaxArealineSync, SyncWorldMaxArealine);
	}

	public override void Clear()
	{
		m_reqMaxAreaLineCallback = null;
		AzurWorld.MultiPlayerCityMgr.CancelNetMsg(CSProtoIDType.CSProtoMaxArealineSync, SyncWorldMaxArealine);
	}
}
