#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ComItem : AUIItemView
{
	public enum ItemState
	{
		Normal,
		Lock,
		CanReceive,
		Received,
		Dark
	}

	public enum ItemTag
	{
		None,
		GoldBonus
	}

	private enum ItemStyle
	{
		RewardShow,
		ItemInfo
	}

	[SerializeField]
	private ItemQualityItemView _qualityItem;

	private MonoComItem _monoData;

	private UIButton _btn;

	private ItemInfo _itemInfo;

	private bool _useCustomCallback;

	private Action _onClickItem;

	private int _itemId;

	private long _count;

	private ItemStyle _style;

	public void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoComItem>();
		}
		if (_btn == null)
		{
			_btn = GetComponent<UIButton>();
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		BindUI();
		_btn?.onClick.AddListener(OnClick);
		ResetClick();
	}

	protected override void OnClose()
	{
		base.OnClose();
		_btn?.onClick.RemoveListener(OnClick);
		ClearExpireTimer();
	}

	public virtual ComItem ShowItemView(int itemId, long count, bool hideName = false)
	{
		_style = ItemStyle.RewardShow;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error($"当前传入id 不存在与配表中  id:{itemId}");
			return this;
		}
		ShowItemView(itemsBase, count, hideName);
		return this;
	}

	public virtual ComItem ShowItemView(RewardData data, bool hideName = false)
	{
		_style = ItemStyle.RewardShow;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)data.id);
		if (itemsBase == null)
		{
			CSnapLogInstance.Error($"当前传入id 不存在与配表中  id:{data.id}");
			return this;
		}
		RefreshBaseData(itemsBase, data.count, hideName);
		ItemState state = ItemState.Normal;
		if (data.itemState != 0)
		{
			state = (ItemState)data.itemState;
		}
		else if (data.isGet)
		{
			state = ItemState.Received;
		}
		SetState(state);
		SetTag((ItemTag)data.itemTag);
		return this;
	}

	public virtual ComItem ShowItemView(ItemInfo data, bool hideName = false)
	{
		_style = ItemStyle.ItemInfo;
		_itemInfo = data;
		RefreshBaseData(data.itemBase, data.count, hideName);
		ItemState state = (data.isLock ? ItemState.Received : ItemState.Normal);
		SetState(state);
		UIUtils.SetActive(_monoData.imgNew.gameObject, ItemInfo.CheckIsNew(data));
		return this;
	}

	public virtual ComItem ShowItemView(ItemsBase itemBase, long count, bool hideName = false)
	{
		_style = ItemStyle.RewardShow;
		RefreshBaseData(itemBase, count, hideName);
		return this;
	}

	public int GetItemId()
	{
		if (_itemInfo != null)
		{
			return (int)_itemInfo.id;
		}
		return _itemId;
	}

	protected void RefreshBaseData(ItemsBase itemBase, long count, bool hideName = false)
	{
		BindUI();
		_itemId = itemBase.Id;
		_count = count;
		if (_qualityItem != null)
		{
			_qualityItem.SetQuality(itemBase.Quality);
		}
		UIUtils.SetImageAsync(itemBase.Icon, _monoData.imgItem);
		UIUtils.SetActive(_monoData.txtName.gameObject, !hideName);
		UIUtils.SetActive(_monoData.goTrial, itemBase.Type == 118);
		if (!hideName)
		{
			_monoData.txtName.SetTBText(itemBase.Name);
		}
		SetNum(count);
		ClearAllEx();
		RefreshExpire();
	}

	public void SetNum(long num, bool forceHide = false)
	{
		if ((num <= 0) | forceHide)
		{
			UIUtils.SetActive(_monoData.goNum, flag: false);
			return;
		}
		UIUtils.SetActive(_monoData.goNum, flag: true);
		_monoData.txtNumber.SetText(UIUtils.Number2String(num));
	}

	public void SetNumStr(string str)
	{
		UIUtils.SetActive(_monoData.goNum, flag: true);
		_monoData.txtNumber.SetText(str);
	}

	public void SetState(ItemState state)
	{
		ClearState();
		switch (state)
		{
		case ItemState.Lock:
			UIUtils.SetActive(_monoData.goLock, flag: true);
			break;
		case ItemState.CanReceive:
			UIUtils.SetActive(_monoData.goCanReceiveFx, flag: true);
			break;
		case ItemState.Received:
			UIUtils.SetActive(_monoData.goReceived, flag: true);
			UIUtils.SetActive(_monoData.goDarkMask, flag: true);
			break;
		case ItemState.Dark:
			UIUtils.SetActive(_monoData.goDarkMask, flag: true);
			UIUtils.SetActive(_monoData.goReceived, flag: false);
			break;
		}
	}

	public void SetStateByActState(ACTIVITY_TASK_STATE state)
	{
		switch (state)
		{
		case ACTIVITY_TASK_STATE.AtsDoing:
			SetState(ItemState.Normal);
			break;
		case ACTIVITY_TASK_STATE.AtsComplete:
			SetState(ItemState.CanReceive);
			break;
		case ACTIVITY_TASK_STATE.AtsReceive:
			SetState(ItemState.Received);
			break;
		}
	}

	public void RefreshExpire()
	{
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		if (GetExpireTime() - serverTimeStampMs < 0)
		{
			ClearExpire();
			return;
		}
		UIUtils.SetActive(_monoData.goExpire, flag: true);
		ClearExpireTimer();
		OnRefreshExpire();
		bool flag = PbConfigManager.GetTables().TbItemsBase.Get(_itemId).Type == 132;
		UIUtils.SetActive(_monoData.goExpireTag, !flag);
		UIUtils.SetActive(_monoData.goUsingTag, flag);
	}

	public void OnRefreshExpire()
	{
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num = GetExpireTime() - serverTimeStampMs;
		num = ((num < 0) ? 0 : num);
		_monoData.txtExpire.SetText(UIUtils.TimeSpan2StringNoSeconds(TimeSpan.FromMilliseconds(num)));
	}

	public void ClearExpire()
	{
		UIUtils.SetActive(_monoData.goExpire, flag: false);
		ClearExpireTimer();
	}

	public void ClearExpireTimer()
	{
	}

	public void SetTag(ItemTag itemTag)
	{
		ClearTag();
		if (itemTag == ItemTag.GoldBonus)
		{
			UIUtils.SetActive(_monoData.goTag, flag: true);
		}
	}

	public void ClearTag()
	{
		UIUtils.SetActive(_monoData.goTag, flag: false);
	}

	public void ClearState()
	{
		UIUtils.SetActive(_monoData.goLock, flag: false);
		UIUtils.SetActive(_monoData.goDarkMask, flag: false);
		UIUtils.SetActive(_monoData.goReceived, flag: false);
		UIUtils.SetActive(_monoData.goCanReceiveFx, flag: false);
	}

	public void ClearAllEx()
	{
		ClearState();
		ClearTag();
		ClearExpire();
	}

	public long GetExpireTime()
	{
		if (_style == ItemStyle.RewardShow)
		{
			return 0L;
		}
		long num = _itemInfo.expireTime;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (string.IsNullOrEmpty(itemsBase.FixedTime))
		{
			return num;
		}
		long num2 = Util.TBConvertToUnixTimestampMs(itemsBase.FixedTime, itemsBase.IsLocalTime);
		if (num == 0L || num > num2)
		{
			num = num2;
		}
		return num;
	}

	public void SetClickItemAction(Action action)
	{
		_useCustomCallback = true;
		_onClickItem = action;
	}

	private void OnClick()
	{
		if (_itemInfo != null && _itemInfo.isNew)
		{
			ModelFacade4All.GetModel<ModelItem>()?.Req_ReadItem(_itemInfo.guid);
			UIUtils.SetActive(_monoData.imgNew.gameObject, flag: false);
		}
		if (!_useCustomCallback)
		{
			DefaultCallback();
		}
		else
		{
			_onClickItem?.Invoke();
		}
	}

	public void DefaultCallback()
	{
		if (_itemInfo != null)
		{
			ModelFacade4All.GetModel<ModelItem>()?.ShowItemUsePanel(_itemInfo);
			return;
		}
		_btn.interactable = false;
		ModelFacade4All.GetModel<ModelItem>()?.ShowItemDetailsTips(_itemId, _count, transform, ResetClick);
	}

	public void ResetClick()
	{
		if (_btn != null)
		{
			_btn.interactable = true;
		}
	}
}
