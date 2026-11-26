using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Managers;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class RedDotStore : BaseStore
{
	private Dictionary<int, Dictionary<int, bool>> _dotIds;

	public void ReqCSRedPointSetReq(int id, int subId, bool flag)
	{
		CSRedPointSetReq cSRedPointSetReq = ProtoFactory.Get<CSRedPointSetReq>();
		cSRedPointSetReq.id = (uint)id;
		cSRedPointSetReq.subId = (uint)subId;
		cSRedPointSetReq.flag = flag;
		NetManager.SendMessage(CSProtoIDType.CSProtoRedPointSet, cSRedPointSetReq);
	}

	public override void Initialize()
	{
		if (_dotIds == null)
		{
			_dotIds = new Dictionary<int, Dictionary<int, bool>>();
		}
	}

	public override void Clear()
	{
		_dotIds?.Clear();
	}

	public static RedDotStore GetStore()
	{
		return StoreManager.GetStore<RedDotStore>();
	}

	public void RspSyncData(int errorCode, SCRedPointSync data)
	{
		RedPointInfos infos = data.infos;
		if (infos == null)
		{
			return;
		}
		if (infos.redpoints != null)
		{
			foreach (PlayerRedPointBase redpoint in infos.redpoints)
			{
				int id = (int)redpoint.id;
				if (!_dotIds.ContainsKey(id))
				{
					_dotIds.set_Item(id, new Dictionary<int, bool>());
				}
				if (redpoint.subIds != null)
				{
					uint[] subIds = redpoint.subIds;
					foreach (uint key in subIds)
					{
						_dotIds.get_Item(id).set_Item((int)key, true);
					}
				}
			}
		}
		if (infos.dredpoints != null)
		{
			foreach (PlayerRedPointBase dredpoint in infos.dredpoints)
			{
				int id2 = (int)dredpoint.id;
				if (_dotIds.ContainsKey(id2) && dredpoint.subIds != null)
				{
					uint[] subIds = dredpoint.subIds;
					foreach (uint key2 in subIds)
					{
						_dotIds.get_Item(id2).Remove((int)key2);
					}
				}
			}
		}
		EventAdapter<ERedDotStoreEvent>.instance?.Dispatch(ERedDotStoreEvent.ReddotUpdate);
		LuaShitManager.GetTable("L_ReddotStore").DoAction("onRedDotChange");
	}

	public int HasDot(int id, int subId = 1)
	{
		if (_dotIds.ContainsKey(id))
		{
			if (!_dotIds.get_Item(id).ContainsKey(subId))
			{
				return 0;
			}
			return 1;
		}
		return 0;
	}

	public void OnSoulessenceChange()
	{
		EventAdapter<ERedDotStoreEvent>.instance?.Dispatch(ERedDotStoreEvent.SoulessenceUpdate);
	}

	public void OnSoulessenceStoryChange()
	{
		EventAdapter<ERedDotStoreEvent>.instance?.Dispatch(ERedDotStoreEvent.SoulessenceStoryUpdate);
	}

	public void OnAccessoryChange()
	{
		EventAdapter<ERedDotStoreEvent>.instance?.Dispatch(ERedDotStoreEvent.RefreshAccessoryList);
	}

	public void OnBagChange()
	{
		EventAdapter<ERedDotStoreEvent>.instance?.Dispatch(ERedDotStoreEvent.RefreshBag);
	}
}
