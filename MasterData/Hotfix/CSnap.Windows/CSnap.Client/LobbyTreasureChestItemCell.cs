#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LobbyTreasureChestItemCell : AUILoopCell
{
	private enum UIState
	{
		Error = -1,
		Lock,
		Empty,
		CanOpen,
		Opening,
		Queue,
		CanReceive
	}

	private enum UIStyle
	{
		None,
		Common,
		sp,
		spShowSFX
	}

	private MonoLobbyTreasureChestItem _monoData;

	private UIButton _uiBtn;

	private ModelTreasureChest _modelTreasureChest;

	private TreasureChestSlots _tbSlotData;

	private ItemsBase _tbItemBase;

	private TimeTreasureChestSlot _treasureData;

	private int _slot;

	private uint _timerId;

	private int _itemUnlockTime;

	private int _costItemId;

	private int _costItemNum;

	private UIState _uiState;

	private UIStyle _uiStyle;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoLobbyTreasureChestItem>();
		}
		if (_uiBtn == null)
		{
			_uiBtn = GetComponent<UIButton>();
		}
		if (_modelTreasureChest == null)
		{
			_modelTreasureChest = ModelFacade4All.GetModel<ModelTreasureChest>();
		}
		_uiBtn.onClick.AddListener(OnClick);
		Signals.Get<TreasureChestCountTimeRefresh>().AddListener(OnRefreshBoxSlots);
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnItemUpdate, 0f, -1, 1f);
	}

	public override void OnReleaseCell()
	{
		_uiBtn.onClick.RemoveListener(OnClick);
		Signals.Get<TreasureChestCountTimeRefresh>().RemoveListener(OnRefreshBoxSlots);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		TreasureChestItemParam treasureChestItemParam = (TreasureChestItemParam)dataList.get_Item(index);
		_slot = treasureChestItemParam.slotId;
		_uiStyle = (UIStyle)treasureChestItemParam.style;
		RefreshCell();
	}

	private void OnItemUpdate()
	{
		if (_uiState == UIState.Opening && TryGetDifferTime(out var differ))
		{
			if (differ < 0)
			{
				RefreshCell();
				return;
			}
			differ /= 1000;
			_monoData.txtTime.SetText(Util.TimeFormatParse(differ, ":", Util.TimeFormatEnum.HMS));
			int differItemCostNum = GetDifferItemCostNum();
			bool flag = ModelFacade4All.GetModel<ModelItem>().CheckIsEnough(_costItemId, differItemCostNum);
			_monoData.txtItemNumber.SetText(IntToStringCache.ToStringCached(differItemCostNum));
			_monoData.txtItemNumber.color = (flag ? Color.black : Color.red);
		}
	}

	private void OnClick()
	{
		switch (_uiState)
		{
		case UIState.Lock:
			if (_tbSlotData.Condition.Length != 0)
			{
				int[][] condition = _tbSlotData.Condition;
				foreach (int[] source in condition)
				{
					int num = source.FirstOrDefault();
					if (num != 0 && !MonoSingleton<ConditionManager>.Instance.CheckCondition(num, showTips: true, source.Skip(1).ToArray()))
					{
						break;
					}
				}
			}
			else
			{
				if (_tbSlotData.Cost.Count <= 0)
				{
					break;
				}
				TreasureChestSlots treasureChestSlots = PbConfigManager.GetTables().TbTreasureChestSlots.Get(_slot);
				if (treasureChestSlots == null)
				{
					CSnapLogInstance.Error("UnLockTreasureChestSlot Error,TreasureChestSlots TableData Empty,Slot:{0}", _slot.ToString());
					break;
				}
				int num2 = 0;
				int num3 = 0;
				foreach (KeyValuePair<int, int> item in treasureChestSlots.Cost)
				{
					num2 = item.Key;
					num3 = item.Value;
				}
				if (num2 == 0 || num3 == 0)
				{
					CSnapLogInstance.Error("UnLockTreasureChestSlot Error,Slot Don't Need Unlock,Slot:{0}", _slot.ToString());
				}
				else if (!PlayerPrefsManager.IsTodayNoTips("TodayNoTips_TreasureChest_Slot"))
				{
					ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(num2);
					LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value2);
					LocalizationManager.Instance.TryGetLanguage(200uL, out var value3);
					LocalizationManager.Instance.TryGetLanguage(203uL, out var value4);
					string message = string.Format(value3, num3, value2);
					MonoSingleton<UIViewManager>.Instance.ShowMessageBox(message, value4, 4, () =>
					{
						_modelTreasureChest.Req_UnlockTimeTreasureSlot(_slot);
					}, null, null, (bool isOn) =>
					{
						if (isOn)
						{
							PlayerPrefsManager.SetTodayNoTips("TodayNoTips_TreasureChest_Slot");
						}
					});
				}
				else
				{
					_modelTreasureChest.Req_UnlockTimeTreasureSlot(_slot);
				}
			}
			break;
		case UIState.Empty:
		{
			LocalizationManager.Instance.TryGetLanguage(7201uL, out var value);
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(value);
			break;
		}
		case UIState.CanOpen:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemBoxTimeDetailsPanelController", new ItemBoxTimeDetailsSlot(_slot));
			break;
		case UIState.Opening:
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemBoxTimeDetailsPanelController", new ItemBoxTimeDetailsSlot(_slot));
			break;
		case UIState.CanReceive:
			_modelTreasureChest.Req_GetTimeTreasureReward(_slot);
			break;
		case UIState.Queue:
			break;
		}
	}

	private void OnRefreshBoxSlots(int index)
	{
		if (_slot == index)
		{
			RefreshCell();
		}
	}

	private void RefreshCell()
	{
		_tbSlotData = PbConfigManager.GetTables().TbTreasureChestSlots.Get(_slot);
		if (_tbSlotData == null)
		{
			RefreshState(UIState.Error);
			return;
		}
		TimeTreasureChestSlot treasureChestInfo = _modelTreasureChest.GetTreasureChestInfo(_slot);
		if (treasureChestInfo == null)
		{
			RefreshState(UIState.Lock);
			return;
		}
		_treasureData = treasureChestInfo;
		if (!_treasureData.IsUnlock)
		{
			RefreshState(UIState.Lock);
			return;
		}
		if (_uiStyle == UIStyle.sp && _modelTreasureChest.IsNeedShowCacheBox(_slot))
		{
			RefreshState(UIState.Empty);
			return;
		}
		if (_treasureData.TreasureChestId == 0)
		{
			RefreshState(UIState.Empty);
			return;
		}
		_tbItemBase = PbConfigManager.GetTables().TbItemsBase.Get(_treasureData.TreasureChestId);
		if (_tbItemBase == null)
		{
			CSnapLogInstance.Error($"尝试查找一个不存在的物品id:{_treasureData.TreasureChestId}");
			return;
		}
		_modelTreasureChest.SetCRBoxImage(_treasureData.TreasureChestId, _monoData.imgNormalIcon, ECRBoxImageType.Lobby);
		_modelTreasureChest.SetCRBoxImage(_treasureData.TreasureChestId, _monoData.imgReceiveIcon, ECRBoxImageType.Lobby);
		if (_tbItemBase.Cost.Count > 0)
		{
			foreach (KeyValuePair<int, int> item in _tbItemBase.Cost)
			{
				_ = item.Key;
				_costItemId = item.Key;
				_costItemNum = item.Value;
			}
		}
		_itemUnlockTime = _tbItemBase.Param1 * 1000;
		int differ;
		if (_treasureData.StartTime == 0L)
		{
			RefreshState(UIState.CanOpen);
		}
		else if (!TryGetDifferTime(out differ))
		{
			RefreshState(UIState.Error);
		}
		else if (differ > 0)
		{
			RefreshState(UIState.Opening);
		}
		else
		{
			RefreshState(UIState.CanReceive);
		}
	}

	private void RefreshState(UIState state)
	{
		_uiState = state;
		if (_uiState != UIState.Error)
		{
			UIUtils.SetActive(_monoData.goLock, _uiState == UIState.Lock);
			UIUtils.SetActive(_monoData.goEmpty, _uiState == UIState.Empty);
			GameObject go = _monoData.txtDesc.gameObject;
			UIState uiState = _uiState;
			UIUtils.SetActive(go, uiState == UIState.CanOpen || uiState == UIState.Queue);
			UIUtils.SetActive(_monoData.goNormal, _uiState > UIState.Empty && _uiState < UIState.CanReceive);
			UIUtils.SetActive(_monoData.txtTime.gameObject, _uiState == UIState.Opening);
			UIUtils.SetActive(_monoData.goCost, _uiState == UIState.Opening);
			UIUtils.SetActive(_monoData.goReceive, _uiState == UIState.CanReceive);
			switch (_uiState)
			{
			case UIState.CanOpen:
				_monoData.txtDesc.SetText(724uL);
				break;
			case UIState.Queue:
				_monoData.txtDesc.SetText(724uL);
				break;
			case UIState.Opening:
				UIUtils.SetImageAsync(PbConfigManager.GetTables().TbItemsBase.Get(_costItemId).Icon, _monoData.imgItemIcon);
				OnItemUpdate();
				break;
			}
			if (_uiStyle == UIStyle.spShowSFX)
			{
				gameObject.transform.GetChild(0).GetComponent<Animation>().Play("Ani_LobbyTreasureChestItem_GetCRBox");
			}
		}
	}

	private int GetDifferItemCostNum()
	{
		if (_uiState == UIState.CanOpen)
		{
			return _costItemNum;
		}
		TryGetDifferTime(out var differ);
		if (differ < 0)
		{
			return 0;
		}
		return Mathf.CeilToInt((float)_costItemNum * ((float)differ / (float)_itemUnlockTime));
	}

	private bool TryGetDifferTime(out int differ)
	{
		differ = 0;
		if (_treasureData == null || _treasureData.StartTime <= 0)
		{
			return false;
		}
		int num = (int)(Util.GetServerTimeStampMs() - _treasureData.StartTime);
		if (num < 0)
		{
			num = 0;
		}
		differ = _itemUnlockTime - num;
		return true;
	}
}
