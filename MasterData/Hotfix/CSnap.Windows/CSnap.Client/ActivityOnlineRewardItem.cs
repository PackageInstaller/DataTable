using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Google.Protobuf.Collections;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class ActivityOnlineRewardItem : AUIItemView
{
	private MonoActivityOnlineRewardItem _monoData;

	private ModelActOnlineReward _modelActOnlineReward;

	private ModelActivity _modelActivity;

	private ComItem _comItem;

	private UIButton _button;

	private int _actId;

	private int _index;

	private List<OnlineReward> _actORTBInfo;

	private OnlineRewardInfo _actORInfo;

	private ActivityTable _actUIInfo;

	private long _accumulateTime;

	private bool isInit;

	public void InitItem(int actId, int index)
	{
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_modelActOnlineReward == null)
		{
			_modelActOnlineReward = ModelFacade4Lobby.GetModel<ModelActOnlineReward>();
		}
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoActivityOnlineRewardItem>();
		}
		_actId = actId;
		_index = index;
		_actUIInfo = _modelActivity.GetActTableInfo(_actId);
		if (_actUIInfo == null)
		{
			return;
		}
		_modelActOnlineReward.TryGetonlineRewardInfo(_actId, out _actORInfo);
		if (_actORInfo != null)
		{
			_modelActOnlineReward.TryGetonlineRewardTBInfo(_actId, out _actORTBInfo);
			if (_actORTBInfo != null && _actORTBInfo.Count > _index)
			{
				isInit = true;
				_comItem = _monoData.goComItem.GetComponent<ComItem>();
			}
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoActivityOnlineRewardItem>();
		}
		if (_button == null)
		{
			_button = GetComponent<UIButton>();
		}
		_button.onClick.AddListener(onClickButton);
		Signals.Get<UpdateActGainOnlineRewardSignal>().AddListener(OnUpdateActGainOnlineRewardSignal);
		ResetClick();
	}

	protected override void OnClose()
	{
		base.OnClose();
		isInit = false;
		if (_button != null)
		{
			_button.onClick.RemoveListener(onClickButton);
		}
		Signals.Get<UpdateActGainOnlineRewardSignal>().RemoveListener(OnUpdateActGainOnlineRewardSignal);
		_accumulateTime = 0L;
	}

	public void RefreshUI()
	{
		RefreshReward();
	}

	public void RefreshReward()
	{
		if (!isInit)
		{
			return;
		}
		using Dictionary<int, int>.Enumerator enumerator = _actORTBInfo.get_Item(_index).RewardId.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<int, int> current = enumerator.Current;
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(current.Key);
			UIUtils.SetActive(_monoData.goSkinBox.gameObject, flag: false);
			UIUtils.SetActive(_monoData.imgSkinBoxBg.gameObject, flag: false);
			UIUtils.SetActive(_monoData.goSkinBoxFunc.gameObject, flag: false);
			_comItem.ShowItemView(current.Key, current.Value);
		}
	}

	public void RefreshState(long accumulateTime)
	{
		_accumulateTime = accumulateTime;
		RefreshState();
	}

	public void RefreshState()
	{
		if (_accumulateTime <= 0)
		{
			return;
		}
		UIUtils.SetActive(_monoData.goReceived, flag: false);
		UIUtils.SetActive(_monoData.goCanReceive, flag: false);
		UIUtils.SetActive(_monoData.goOnlineTime, flag: false);
		if (IsReceived())
		{
			_comItem.SetState(ComItem.ItemState.Normal);
			UIUtils.SetActive(_monoData.goReceived, flag: true);
			UIUtils.SetActive(_monoData.goSkinBoxFunc, flag: false);
			_monoData.txtReceived.text = UIUtils.GetLanguageText(20);
			return;
		}
		if (IsCanReceive())
		{
			_comItem.SetState(ComItem.ItemState.CanReceive);
			UIUtils.SetActive(_monoData.goCanReceive, flag: true);
			return;
		}
		_comItem.SetState(ComItem.ItemState.Normal);
		UIUtils.SetActive(_monoData.goOnlineTime, flag: true);
		bool flag = true;
		if (_index - 1 >= 0)
		{
			int num = _actORTBInfo.get_Item(_index - 1).Time * 60 * 1000;
			flag = _accumulateTime > num;
		}
		OnlineReward onlineReward = _actORTBInfo.get_Item(_index);
		if (flag)
		{
			string text = UIUtils.TimeSpan2StringWithUnit(TimeSpan.FromSeconds(onlineReward.Time * 60 - _accumulateTime / 1000));
			UIUtils.SetActive(_monoData.imgCountdown.gameObject, flag: true);
			_monoData.txtTime.SetText(18049uL, text);
		}
		else
		{
			UIUtils.SetActive(_monoData.imgCountdown.gameObject, flag: false);
			_monoData.txtTime.SetText(8046uL, IntToStringCache.ToStringCached(onlineReward.Time));
		}
	}

	private void OnUpdateActGainOnlineRewardSignal(int actId, RepeatedField<int> tbId)
	{
		if (actId != _actId)
		{
			return;
		}
		OnlineReward onlineReward = _actORTBInfo.get_Item(_index);
		for (int i = 0; i < tbId.Count; i++)
		{
			if (tbId.get_Item(i) == onlineReward.Id)
			{
				RefreshState();
				break;
			}
		}
	}

	private void onClickButton()
	{
		if (IsReceived())
		{
			ShowItemDetails();
			return;
		}
		if (!IsCanReceive())
		{
			ShowItemDetails();
			return;
		}
		bool flag = false;
		foreach (OnlineReward item in _actORTBInfo)
		{
			if (IsCanReceive(item) && !IsReceived(item))
			{
				_modelActOnlineReward.Req_GainOnlineReward(_actId, item.Id);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ShowItemDetails();
		}
	}

	private void ShowItemDetails()
	{
		KeyValuePair<int, int> keyValuePair = _actORTBInfo.get_Item(_index).RewardId.FirstOrDefault();
		if (PbConfigManager.GetTables().TbItemsBase.Get(keyValuePair.Key).Type == 906)
		{
			ItemBoxSkinPackOptional param = new ItemBoxSkinPackOptional(new ItemInfo((uint)keyValuePair.Key), ItemBoxSkinCheckEnum.Preview);
			MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleSkinGetOptionalPanelController", param);
		}
		else
		{
			_button.interactable = false;
			ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(keyValuePair.Key, keyValuePair.Value, transform, ResetClick);
		}
	}

	private bool IsReceived()
	{
		OnlineReward onlineReward = _actORTBInfo.get_Item(_index);
		return IsReceived(onlineReward);
	}

	private bool IsReceived(OnlineReward onlineReward)
	{
		return _actORInfo.HasGainId.Contains(onlineReward.Id);
	}

	private bool IsCanReceive()
	{
		int num = _actORTBInfo.get_Item(_index).Time * 60;
		return _accumulateTime / 1000 >= num;
	}

	private bool IsCanReceive(OnlineReward onlineReward)
	{
		int num = onlineReward.Time * 60;
		return _accumulateTime / 1000 >= num;
	}

	public void ResetClick()
	{
		if (_button != null)
		{
			_button.interactable = true;
		}
	}
}
