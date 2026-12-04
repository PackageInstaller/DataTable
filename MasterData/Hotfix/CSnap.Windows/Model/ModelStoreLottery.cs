#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelStoreLottery : ModelBase
{
	private Dictionary<int, ProtoObject.GachaBox> _info = new Dictionary<int, ProtoObject.GachaBox>();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_GachaPoolNotify), On_SC_GachaPoolNotify);
		BindServerMessage(typeof(SC_GachaBoxDraw), On_SC_GachaBoxDraw);
		BindServerMessage(typeof(SC_GachaBoxDrawItem), On_SC_GachaBoxDrawItem);
	}

	protected override void Dtor()
	{
	}

	protected override void OnReset()
	{
		_info.Clear();
	}

	public List<int> GetLotteryList()
	{
		List<int> list = new List<int>();
		List<cfg.common.GachaBox> dataList = PbConfigManager.GetTables().TbGachaBox.DataList;
		long num = 0L;
		foreach (cfg.common.GachaBox item in dataList)
		{
			if (num == 0L)
			{
				num = Util.GetServerTimeStampMs();
			}
			long num2 = Util.TBConvertToUnixTimestampMs(item.StartTime, item.IsLocalTime);
			if (num >= num2)
			{
				long num3 = Util.TBConvertToUnixTimestampMs(item.EndTime, item.IsLocalTime);
				if (num <= num3)
				{
					list.Add(item.ID);
				}
			}
		}
		list.Sort(LotteryListSort);
		return list;
	}

	public long GetLotteryEndTime(int id)
	{
		cfg.common.GachaBox gachaBox = PbConfigManager.GetTables().TbGachaBox.Get(id);
		if (gachaBox == null)
		{
			return 0L;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num = Util.TBConvertToUnixTimestampMs(gachaBox.EndTime, isLocalTime: false);
		if (serverTimeStampMs > num)
		{
			return 0L;
		}
		return num - serverTimeStampMs;
	}

	public string GetLotteryEndTimeStr(int id)
	{
		long lotteryEndTime = GetLotteryEndTime(id);
		if (lotteryEndTime < 1000)
		{
			return LocalizationManager.Instance.GetLanguage(12019uL);
		}
		return UIUtils.TimeSpan2StringAbbreviations(TimeSpan.FromMilliseconds(lotteryEndTime));
	}

	private int LotteryListSort(int a, int b)
	{
		return b - a;
	}

	public bool TryGetLotterySCInfo(int id, out ProtoObject.GachaBox info)
	{
		info = null;
		if (_info.ContainsKey(id))
		{
			info = _info.get_Item(id);
			return true;
		}
		return false;
	}

	public void Req_CS_GachaBoxDraw(int id, bool isSingle)
	{
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: true);
		CS_GachaBoxDraw cS_GachaBoxDraw = GenericPool<CS_GachaBoxDraw>.Get();
		cS_GachaBoxDraw.Id = id;
		cS_GachaBoxDraw.IsSingle = isSingle;
		NetManager.Instance.Send(cS_GachaBoxDraw);
		GenericPool<CS_GachaBoxDraw>.Release(cS_GachaBoxDraw, collectionCheck: false);
	}

	public void Req_CS_GachaBoxDrawItem(int itemId, int itemCount)
	{
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: true);
		CS_GachaBoxDrawItem cS_GachaBoxDrawItem = GenericPool<CS_GachaBoxDrawItem>.Get();
		cS_GachaBoxDrawItem.ItemId = itemId;
		cS_GachaBoxDrawItem.Count = itemCount;
		NetManager.Instance.Send(cS_GachaBoxDrawItem);
		GenericPool<CS_GachaBoxDrawItem>.Release(cS_GachaBoxDrawItem, collectionCheck: false);
	}

	private void On_SC_GachaPoolNotify(IMessage message)
	{
		SC_GachaPoolNotify sC_GachaPoolNotify = (SC_GachaPoolNotify)message;
		_info.Clear();
		for (int i = 0; i < sC_GachaPoolNotify.UserGachaBox.Count; i++)
		{
			ProtoObject.GachaBox gachaBox = sC_GachaPoolNotify.UserGachaBox.get_Item(i);
			_info.Add(gachaBox.Id, gachaBox);
		}
		Signals.Get<UpdateStoreLotterySignal>().Dispatch();
	}

	private void On_SC_GachaBoxDraw(IMessage message)
	{
		SC_GachaBoxDraw sC_GachaBoxDraw = (SC_GachaBoxDraw)message;
		if (_info.ContainsKey(sC_GachaBoxDraw.Id))
		{
			_info.get_Item(sC_GachaBoxDraw.Id).DrawCount = sC_GachaBoxDraw.DrawCount;
		}
		else
		{
			_info.Add(sC_GachaBoxDraw.Id, new ProtoObject.GachaBox());
			_info.get_Item(sC_GachaBoxDraw.Id).Id = sC_GachaBoxDraw.Id;
			_info.get_Item(sC_GachaBoxDraw.Id).DrawCount = sC_GachaBoxDraw.DrawCount;
		}
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		for (int i = 0; i < sC_GachaBoxDraw.DrawResults.Count; i++)
		{
			int[] array = PbConfigManager.GetTables().TbGachaBox.Get(sC_GachaBoxDraw.Id).RewardPool[sC_GachaBoxDraw.DrawResults.get_Item(i)];
			model.AddStoreLotteryPopShow(array[0], array[1]);
		}
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false);
		Signals.Get<UpdateStoreLotterySignal>().Dispatch();
	}

	private void On_SC_GachaBoxDrawItem(IMessage message)
	{
		SC_GachaBoxDrawItem sC_GachaBoxDrawItem = (SC_GachaBoxDrawItem)message;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(sC_GachaBoxDrawItem.ItemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error("tbItemsBase配置不存在" + sC_GachaBoxDrawItem.ItemId);
			return;
		}
		if (_info.ContainsKey(itemsBase.Param1))
		{
			_info.get_Item(itemsBase.Param1).DrawCount = sC_GachaBoxDrawItem.DrawCount;
		}
		else
		{
			_info.Add(itemsBase.Param1, new ProtoObject.GachaBox());
			_info.get_Item(itemsBase.Param1).DrawCount = sC_GachaBoxDrawItem.DrawCount;
		}
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		for (int i = 0; i < sC_GachaBoxDrawItem.DrawResults.Count; i++)
		{
			int[] array = PbConfigManager.GetTables().TbGachaBox.Get(itemsBase.Param1).RewardPool[sC_GachaBoxDrawItem.DrawResults.get_Item(i)];
			model.AddStoreLotteryPopShow(array[0], array[1]);
		}
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false);
		Signals.Get<UpdateStoreLotterySignal>().Dispatch();
	}
}
