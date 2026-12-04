using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;

namespace Model;

public class ModelPopupGift : ModelBase
{
	private bool _popupGiftShowDirty;

	private Dictionary<int, PopUpPackage> _popUpPackage = new Dictionary<int, PopUpPackage>();

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_NotifyAllPopUpPackage), On_SC_NotifyAllPopUpPackage);
		BindServerMessage(typeof(SC_NotifyPopUpPackage), On_NotifyPopUpPackage);
		BindServerMessage(typeof(SC_BuyPopUpPackage), On_SC_BuyPopUpPackage);
	}

	protected override void OnReset()
	{
		_popupGiftShowDirty = false;
	}

	public void On_SC_NotifyAllPopUpPackage(IMessage iMsg)
	{
		SC_NotifyAllPopUpPackage sC_NotifyAllPopUpPackage = (SC_NotifyAllPopUpPackage)iMsg;
		_popUpPackage.Clear();
		foreach (KeyValuePair<int, PopUpPackage> item in sC_NotifyAllPopUpPackage.PopUpPackageMap)
		{
			if (item.Value.Count < PbConfigManager.GetTables().TbPopUpPackage.Get(item.Key).Purchasetimes)
			{
				if (!_popUpPackage.ContainsKey(item.Key))
				{
					_popUpPackage.Add(item.Key, item.Value);
				}
				else
				{
					_popUpPackage.set_Item(item.Key, item.Value);
				}
				if (item.Value.IsNew)
				{
					AddShowCommand(item.Value.Id);
				}
			}
		}
	}

	public void On_NotifyPopUpPackage(IMessage iMsg)
	{
		foreach (KeyValuePair<int, PopUpPackage> item in ((SC_NotifyPopUpPackage)iMsg).PopUpPackageMap)
		{
			if (item.Value.Count < PbConfigManager.GetTables().TbPopUpPackage.Get(item.Key).Purchasetimes)
			{
				if (!_popUpPackage.ContainsKey(item.Key))
				{
					_popUpPackage.Add(item.Key, item.Value);
				}
				else
				{
					_popUpPackage.set_Item(item.Key, item.Value);
				}
				if (item.Value.IsNew)
				{
					_popupGiftShowDirty = true;
				}
			}
		}
	}

	public void On_SC_BuyPopUpPackage(IMessage iMsg)
	{
		SC_BuyPopUpPackage sC_BuyPopUpPackage = (SC_BuyPopUpPackage)iMsg;
		if (sC_BuyPopUpPackage.ErrorCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_BuyPopUpPackage.ErrorCode);
		}
		else if (_popUpPackage.ContainsKey(sC_BuyPopUpPackage.Id))
		{
			PopUpPackage popUpPackage = _popUpPackage.get_Item(sC_BuyPopUpPackage.Id);
			popUpPackage.Count += sC_BuyPopUpPackage.Count;
			if (popUpPackage.Count >= PbConfigManager.GetTables().TbPopUpPackage.Get(sC_BuyPopUpPackage.Id).Purchasetimes)
			{
				_popUpPackage.Remove(sC_BuyPopUpPackage.Id);
			}
			Signals.Get<BuyPopUpGiftResultSignal>().Dispatch();
		}
	}

	public bool IsShow()
	{
		return _popUpPackage.Count > 0;
	}

	public Dictionary<int, PopUpPackage> GetGiftList()
	{
		return _popUpPackage;
	}

	public void GetGiftListById(ref List<int> list)
	{
		foreach (KeyValuePair<int, PopUpPackage> item in _popUpPackage)
		{
			list.Add(item.Key);
		}
		list.Sort(GiftListSort);
	}

	private int GiftListSort(int a, int b)
	{
		if (_popUpPackage.get_Item(a).UnlockTime != _popUpPackage.get_Item(b).UnlockTime)
		{
			if (_popUpPackage.get_Item(b).UnlockTime <= _popUpPackage.get_Item(a).UnlockTime)
			{
				return -1;
			}
			return 1;
		}
		return b - a;
	}

	public List<RewardData> GetRewardList(int giftid)
	{
		List<RewardData> list = new List<RewardData>();
		foreach (KeyValuePair<int, int> giftReward in PbConfigManager.GetTables().TbPopUpPackage.Get(giftid).GiftRewards)
		{
			list.Add(new RewardData((uint)giftReward.Key, giftReward.Value));
		}
		return list;
	}

	public void Req_BuyGift(int popid, int num = 1)
	{
		CS_BuyPopUpPackage cS_BuyPopUpPackage = GenericPool<CS_BuyPopUpPackage>.Get();
		cS_BuyPopUpPackage.Id = popid;
		cS_BuyPopUpPackage.Count = num;
		NetManager.Instance.Send(cS_BuyPopUpPackage);
		GenericPool<CS_BuyPopUpPackage>.Release(cS_BuyPopUpPackage, collectionCheck: false);
	}

	public void Req_LookPopupRedPoint(int popid)
	{
		CS_ReadPopUpPackage cS_ReadPopUpPackage = GenericPool<CS_ReadPopUpPackage>.Get();
		cS_ReadPopUpPackage.Ids.Clear();
		cS_ReadPopUpPackage.Ids.Add(popid);
		NetManager.Instance.Send(cS_ReadPopUpPackage);
		GenericPool<CS_ReadPopUpPackage>.Release(cS_ReadPopUpPackage, collectionCheck: false);
		if (_popUpPackage.ContainsKey(popid))
		{
			_popUpPackage.get_Item(popid).IsNew = false;
		}
	}

	public bool GetPopupIsNew(int popid)
	{
		if (!_popUpPackage.ContainsKey(popid))
		{
			return false;
		}
		return _popUpPackage.get_Item(popid).IsNew;
	}

	public bool IsTimeout(int popupid)
	{
		if (_popUpPackage.ContainsKey(popupid))
		{
			if (_popUpPackage.get_Item(popupid).UnlockTime + PbConfigManager.GetTables().TbPopUpPackage.Get(popupid).Duration * 3600 * 1000 - Util.GetServerTimeStampMs() > 0)
			{
				return false;
			}
			_popUpPackage.Remove(popupid);
			return true;
		}
		return true;
	}

	public string GetLeftTime(int popupid)
	{
		if (_popUpPackage.ContainsKey(popupid))
		{
			long num = _popUpPackage.get_Item(popupid).UnlockTime + PbConfigManager.GetTables().TbPopUpPackage.Get(popupid).Duration * 3600 * 1000 - Util.GetServerTimeStampMs();
			if (num > 0)
			{
				return UIUtils.TimeSpan2String(TimeSpan.FromMilliseconds(num));
			}
			_popUpPackage.Remove(popupid);
			return UIUtils.GetLanguageText(558);
		}
		return UIUtils.GetLanguageText(558);
	}

	public string GetLeftTimeShort(int popupid)
	{
		if (_popUpPackage.ContainsKey(popupid))
		{
			long num = _popUpPackage.get_Item(popupid).UnlockTime + PbConfigManager.GetTables().TbPopUpPackage.Get(popupid).Duration * 3600 * 1000 - Util.GetServerTimeStampMs();
			if (num > 0)
			{
				return UIUtils.TimeSpan2StringShort(TimeSpan.FromMilliseconds(num));
			}
			_popUpPackage.Remove(popupid);
			return UIUtils.GetLanguageText(558);
		}
		return UIUtils.GetLanguageText(558);
	}

	public void PopupGiftShowCheck()
	{
		if (_popupGiftShowDirty)
		{
			_popupGiftShowDirty = false;
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ActivityPopGiftPanelController");
		}
	}

	private void AddShowCommand(int id)
	{
		ModelCommand model = ModelFacade4All.GetModel<ModelCommand>();
		if (model != null && model.TryAddSingleCommand(CommandConst.CommandPriority.PopupGift, id))
		{
			ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandOpenScreenUntilClose>().Init("ActivityPopGiftPanelController", null, null), CommandConst.CommandPriority.PopupGift);
		}
	}
}
