using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelSubscribe : ModelBase
{
	private Dictionary<int, MEDIA_SUBSCRIBE_STATE> _mediaSubscribeInfo = new Dictionary<int, MEDIA_SUBSCRIBE_STATE>();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_NotifyAllMediaSubscribe), On_SC_NotifyAllMediaSubscribe);
		BindServerMessage(typeof(SC_CompleteMediaSubscribe), On_SC_CompleteMediaSubscribe);
		BindServerMessage(typeof(SC_GetMediaSubscribeReward), On_GetMediaSubscribeReward);
	}

	protected override void Dtor()
	{
	}

	protected override void OnReset()
	{
		_mediaSubscribeInfo.Clear();
	}

	public int GetRedDot(int actId)
	{
		foreach (int item in GetListByActivity(actId))
		{
			if (GetState(item) == MEDIA_SUBSCRIBE_STATE.MssComplete)
			{
				return 1;
			}
		}
		return 0;
	}

	public MEDIA_SUBSCRIBE_STATE GetState(int id)
	{
		MEDIA_SUBSCRIBE_STATE result = MEDIA_SUBSCRIBE_STATE.MssNone;
		if (_mediaSubscribeInfo.ContainsKey(id))
		{
			result = _mediaSubscribeInfo.get_Item(id);
		}
		return result;
	}

	public List<int> GetListByActivity(int actId)
	{
		List<int> list = new List<int>();
		List<MediaSubscribe> dataList = PbConfigManager.GetTables().TbMediaSubscribe.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).ActivityID == actId)
			{
				list.Add(dataList.get_Item(i).Id);
			}
		}
		list.Sort(ListSort);
		return list;
	}

	public int ListSort(int a, int b)
	{
		int num = -1;
		int num2 = -1;
		MediaSubscribe mediaSubscribe = PbConfigManager.GetTables().TbMediaSubscribe.Get(a);
		if (mediaSubscribe != null)
		{
			num = mediaSubscribe.Order;
		}
		mediaSubscribe = PbConfigManager.GetTables().TbMediaSubscribe.Get(b);
		if (mediaSubscribe != null)
		{
			num2 = mediaSubscribe.Order;
		}
		if (num != num2)
		{
			return num2 - num;
		}
		return b - a;
	}

	public bool CheckActivityPlayState(int actId)
	{
		List<MediaSubscribe> dataList = PbConfigManager.GetTables().TbMediaSubscribe.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).ActivityID == actId && GetState(dataList.get_Item(i).Id) != MEDIA_SUBSCRIBE_STATE.MssReceive)
			{
				return true;
			}
		}
		return false;
	}

	public void Req_CompleteMediaSubscribe(int id)
	{
		CS_CompleteMediaSubscribe cS_CompleteMediaSubscribe = GenericPool<CS_CompleteMediaSubscribe>.Get();
		cS_CompleteMediaSubscribe.Id = id;
		NetManager.Instance.Send(cS_CompleteMediaSubscribe);
		GenericPool<CS_CompleteMediaSubscribe>.Release(cS_CompleteMediaSubscribe, collectionCheck: false);
	}

	public void Req_GetMediaSubscribeReward(int id)
	{
		CS_GetMediaSubscribeReward cS_GetMediaSubscribeReward = GenericPool<CS_GetMediaSubscribeReward>.Get();
		cS_GetMediaSubscribeReward.Id = id;
		NetManager.Instance.Send(cS_GetMediaSubscribeReward);
		GenericPool<CS_GetMediaSubscribeReward>.Release(cS_GetMediaSubscribeReward, collectionCheck: false);
	}

	private void On_SC_NotifyAllMediaSubscribe(IMessage message)
	{
		SC_NotifyAllMediaSubscribe sC_NotifyAllMediaSubscribe = (SC_NotifyAllMediaSubscribe)message;
		_mediaSubscribeInfo.Clear();
		foreach (KeyValuePair<int, int> item in sC_NotifyAllMediaSubscribe.MediaIdMap)
		{
			_mediaSubscribeInfo.Add(item.Key, (MEDIA_SUBSCRIBE_STATE)item.Value);
			Signals.Get<UpdateMediaSubscribeInfoSignal>().Dispatch(item.Key);
		}
		Signals.Get<UpdateMediaSubscribeInfoEndSignal>().Dispatch();
	}

	private void On_SC_CompleteMediaSubscribe(IMessage message)
	{
		SC_CompleteMediaSubscribe sC_CompleteMediaSubscribe = (SC_CompleteMediaSubscribe)message;
		if (sC_CompleteMediaSubscribe.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_CompleteMediaSubscribe.ErrorCode);
			return;
		}
		_mediaSubscribeInfo.set_Item(sC_CompleteMediaSubscribe.Id, MEDIA_SUBSCRIBE_STATE.MssComplete);
		Signals.Get<UpdateMediaSubscribeInfoSignal>().Dispatch(sC_CompleteMediaSubscribe.Id);
		Signals.Get<UpdateMediaSubscribeInfoEndSignal>().Dispatch();
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
	}

	private void On_GetMediaSubscribeReward(IMessage message)
	{
		SC_GetMediaSubscribeReward sC_GetMediaSubscribeReward = (SC_GetMediaSubscribeReward)message;
		if (sC_GetMediaSubscribeReward.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GetMediaSubscribeReward.ErrorCode);
			return;
		}
		_mediaSubscribeInfo.set_Item(sC_GetMediaSubscribeReward.Id, MEDIA_SUBSCRIBE_STATE.MssReceive);
		Signals.Get<UpdateMediaSubscribeInfoSignal>().Dispatch(sC_GetMediaSubscribeReward.Id);
		Signals.Get<UpdateMediaSubscribeInfoEndSignal>().Dispatch();
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
	}
}
