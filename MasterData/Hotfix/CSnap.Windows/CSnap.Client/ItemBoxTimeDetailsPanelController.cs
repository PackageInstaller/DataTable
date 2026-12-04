#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ItemBoxTimeDetailsPanelController : APanelController
{
	private enum UIState
	{
		Error = -1,
		CanOpen = 2,
		Opening = 3,
		CanReceive = 4,
		Temp = 1001
	}

	protected enum TreasureChestTag
	{
		None,
		Little,
		Lots,
		Huge
	}

	private MonoItemBoxTimeDetailsPanelController monoData;

	private CarouselIndicatorItem _carouselIndicatorItem;

	private ModelTreasureChest _modelTreasureChest;

	private TimeTreasureChestSlot _treasureData;

	private ItemsBase _tbItemBase;

	private int _chestSlot;

	private int _itemUnlockTime;

	private uint _timerId;

	private int _costItemId;

	private int _costItemNum;

	private List<int> _tempList = new List<int>();

	private int _tempIndex = -1;

	private UIState _uiState;

	private readonly string[] BGQUALITYANIM = new string[6] { "", "", "", "Ani_ItemBoxTimeDetailsPanelController_rarity_1", "Ani_ItemBoxTimeDetailsPanelController_rarity_2", "Ani_ItemBoxTimeDetailsPanelController_rarity_3" };

	protected override void OnOpen()
	{
		if (_modelTreasureChest == null)
		{
			_modelTreasureChest = ModelFacade4All.GetModel<ModelTreasureChest>();
		}
		if (Data != null)
		{
			ItemBoxTimeDetailsSlot itemBoxTimeDetailsSlot = (ItemBoxTimeDetailsSlot)Data;
			_chestSlot = itemBoxTimeDetailsSlot.slot;
		}
		RefreshData();
		Signals.Get<TreasureChestCountTimeRefresh>().AddListener(OnTreasureChestCountTimeRefresh);
		Signals.Get<TreasureChestDataRefresh>().AddListener(OnTreasureChestDataRefresh);
		Signals.Get<TreasureChestTempDataRefresh>().AddListener(OnTreasureChestTempDataRefresh);
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeUpdate, 0f, -1, 0.1f);
	}

	protected override void OnClose()
	{
		Signals.Get<TreasureChestCountTimeRefresh>().RemoveListener(OnTreasureChestCountTimeRefresh);
		Signals.Get<TreasureChestDataRefresh>().RemoveListener(OnTreasureChestDataRefresh);
		Signals.Get<TreasureChestTempDataRefresh>().RemoveListener(OnTreasureChestTempDataRefresh);
		_tempList.Clear();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void RefreshData()
	{
		if (_chestSlot > -1)
		{
			_treasureData = _modelTreasureChest.GetTreasureChestInfo(_chestSlot);
		}
		else
		{
			_treasureData = new TimeTreasureChestSlot();
			_treasureData.Id = _chestSlot;
			_treasureData.TreasureChestId = GetTempTreasureChestId();
		}
		if (_treasureData == null)
		{
			CSnapLogInstance.Error($"尝试查找一个不存在的宝箱:{_chestSlot}");
			return;
		}
		_tbItemBase = PbConfigManager.GetTables().TbItemsBase.Get(_treasureData.TreasureChestId);
		if (_tbItemBase == null)
		{
			CSnapLogInstance.Error($"尝试查找一个不存在的物品id:{_treasureData.TreasureChestId}");
		}
		else if (_tbItemBase.Cost.Count > 0)
		{
			foreach (KeyValuePair<int, int> item in _tbItemBase.Cost)
			{
				_ = item.Key;
				_costItemId = item.Key;
				_costItemNum = item.Value;
			}
			_itemUnlockTime = _tbItemBase.Param1 * 1000;
			RefreshState();
			RefreshUI();
		}
		else
		{
			CSnapLogInstance.Error($"这个宝箱开启消耗为0:{_treasureData.TreasureChestId}");
		}
	}

	private void RefreshState()
	{
		if (_chestSlot < 0)
		{
			RefreshTempUIState();
		}
		else if (_treasureData.StartTime == 0L)
		{
			RefreshUIState(UIState.CanOpen);
		}
		else if (GetDifferTime() > 0)
		{
			RefreshUIState(UIState.Opening);
		}
		else if (GetDifferTime() <= 0)
		{
			RefreshUIState(UIState.CanReceive);
		}
		else
		{
			RefreshUIState(UIState.Error);
		}
	}

	private void RefreshUI()
	{
		if (string.IsNullOrEmpty(BGQUALITYANIM[_tbItemBase.Quality]))
		{
			CSnapLogInstance.Error(" ！！！出现了界面中没有的宝箱品质 ！！！");
			monoData.animationGrpBg.Play(BGQUALITYANIM[3]);
		}
		else
		{
			monoData.animationGrpBg.Play(BGQUALITYANIM[_tbItemBase.Quality]);
		}
		_modelTreasureChest.SetCRBoxImage(_treasureData.TreasureChestId, monoData.rawimgIconBox, ECRBoxImageType.BigItemIcon);
		LocalizationManager.Instance.TryGetLanguage((ulong)_tbItemBase.Name, out var value);
		monoData.txtBoxName.SetText(value);
		LocalizationManager.Instance.TryGetLanguage((ulong)_tbItemBase.Explain.Value, out value);
		monoData.txtBoxDes.SetText(value);
		monoData.scrollRewardList.Clear();
		List<RewardData> list = new List<RewardData>();
		for (int i = 0; i < _tbItemBase.ItemsShow.Length; i++)
		{
			int[] array = _tbItemBase.ItemsShow[i];
			list.Add(new RewardData
			{
				id = (uint)array[0],
				count = -1L
			});
			list.Sort(UIUtils.CommonRewardItemSort);
		}
		monoData.scrollRewardList.UpdateScrollView(list);
	}

	private void RefreshUIState(UIState state)
	{
		_uiState = state;
		UIUtils.SetActive(monoData.goStart, _uiState == UIState.CanOpen);
		UIUtils.SetActive(monoData.goBuy, _uiState != UIState.Error);
		UIUtils.SetActive(monoData.goGrpLock, _uiState == UIState.CanOpen);
		UIUtils.SetActive(monoData.goGrpOpen, _uiState > UIState.CanOpen);
		UIUtils.SetActive(monoData.goDel, _uiState == UIState.Temp);
		UIUtils.SetActive(monoData.goTemp, _uiState == UIState.Temp);
		UIUtils.SetActive(monoData.btnClose.gameObject, _uiState != UIState.Temp);
		switch (_uiState)
		{
		case UIState.CanOpen:
		{
			string text = Util.TimeFormatParse(_itemUnlockTime / 1000);
			monoData.txtTime.SetText(text);
			RefreshCostNum();
			break;
		}
		case UIState.Opening:
			RefreshSlider();
			break;
		case UIState.CanReceive:
			RefreshSlider();
			break;
		case UIState.Error:
		case (UIState)0:
		case (UIState)1:
			break;
		}
	}

	private void RefreshTempUIState()
	{
		_uiState = UIState.Temp;
		UIUtils.SetActive(monoData.goDel, flag: true);
		UIUtils.SetActive(monoData.goTemp, flag: true);
		UIUtils.SetActive(monoData.goStart, flag: false);
		UIUtils.SetActive(monoData.goBuy.gameObject, flag: true);
		UIUtils.SetActive(monoData.goGrpLock.gameObject, flag: true);
		UIUtils.SetActive(monoData.goGrpOpen.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnClose.gameObject, flag: false);
		bool flag = _tempIndex <= 0;
		bool flag2 = _tempIndex >= _tempList.Count - 1;
		UIUtils.SetActive(monoData.btnLeft.gameObject, !flag);
		UIUtils.SetActive(monoData.btnRight.gameObject, !flag2);
		string text = Util.TimeFormatParse(_itemUnlockTime / 1000);
		monoData.txtTime.SetText(text);
		RefreshCostNum();
		RefreshCarouselIndicator(_tempIndex, _tempList.Count);
	}

	private void RefreshSlider()
	{
		int num = 0;
		if (_uiState == UIState.Opening)
		{
			num = GetDifferTime();
			if (num < 0)
			{
				_modelTreasureChest?.TimeCrossGuideCheck();
				num = 0;
				RefreshState();
				return;
			}
		}
		if (num > 0)
		{
			LocalizationManager.Instance.TryGetLanguage(721uL, out var value);
			string text = Util.TimeFormatParse((int)math.ceil((float)num / 1000f), ":");
			monoData.txtOpen.SetText(value + text);
		}
		else
		{
			monoData.txtOpen.SetTBText(197);
		}
		monoData.sliderOpening.value = 1f - (float)num / (float)_itemUnlockTime;
		RefreshCostNum();
	}

	private int GetDifferItemCostNum()
	{
		UIState uiState = _uiState;
		if (uiState == UIState.CanOpen || uiState == UIState.Temp)
		{
			return _costItemNum;
		}
		int differTime = GetDifferTime();
		if (differTime < 0)
		{
			return 0;
		}
		return Mathf.CeilToInt((float)_costItemNum * ((float)differTime / (float)_itemUnlockTime));
	}

	private void RefreshCostNum()
	{
		ComBtnV2ItemConsume component = monoData.transItemConsume.GetComponent<ComBtnV2ItemConsume>();
		if (component != null)
		{
			component.ItemClear();
			component.AddConsumeData(_costItemId, GetDifferItemCostNum());
			component.Apply();
		}
	}

	private void RefreshCarouselIndicator(int curIndex, int totalCount)
	{
		monoData.txtTempNum.SetText(IntToStringCache.ToStringCached(curIndex + 1) + "/" + IntToStringCache.ToStringCached(totalCount));
		_carouselIndicatorItem.SetData(curIndex, totalCount);
	}

	private int GetDifferTime()
	{
		if (_treasureData == null || _treasureData.StartTime < 0)
		{
			return 0;
		}
		int num = (int)(Util.GetServerTimeStampMs() - _treasureData.StartTime);
		if (num < 0)
		{
			num = 0;
		}
		return _itemUnlockTime - num;
	}

	private int GetTempTreasureChestId()
	{
		if (_tempList.Count == 0)
		{
			_tempList = _modelTreasureChest.GetTempCRBoxList();
		}
		if (_tempList.Count <= 0)
		{
			CloseUI();
		}
		_tempIndex = math.clamp(_tempIndex, 0, _tempList.Count - 1);
		if (_tempIndex > _tempList.Count - 1)
		{
			return 0;
		}
		return _tempList.get_Item(_tempIndex);
	}

	private void OnTreasureChestCountTimeRefresh(int index)
	{
		if (index == _chestSlot)
		{
			RefreshData();
		}
	}

	private void OnTreasureChestDataRefresh(int index)
	{
		if (index < 0 || index == _chestSlot)
		{
			_treasureData = _modelTreasureChest.GetTreasureChestInfo(_chestSlot);
			if (_treasureData == null || _treasureData.TreasureChestId == 0)
			{
				CloseUI();
			}
		}
	}

	private void OnTreasureChestTempDataRefresh()
	{
		CloseUI();
	}

	private void OnTimeUpdate()
	{
		if (_uiState == UIState.Opening)
		{
			RefreshSlider();
		}
	}

	private void OnBtnBgClick()
	{
		if (_uiState != UIState.Temp)
		{
			CloseUI();
		}
	}

	private void OnBtnBuyClick()
	{
		if (_uiState == UIState.Temp)
		{
			if (!PlayerPrefsManager.IsTodayNoTips("TodayNoTips_TreasureChest_Open"))
			{
				ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_costItemId);
				LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
				LocalizationManager.Instance.TryGetLanguage(198uL, out var value2);
				LocalizationManager.Instance.TryGetLanguage(201uL, out var value3);
				int differItemCostNum = GetDifferItemCostNum();
				string message = string.Format(value2, differItemCostNum, value);
				MonoSingleton<UIViewManager>.Instance.ShowMessageBox(message, value3, 4, () =>
				{
					_modelTreasureChest.Req_GetTemporaryTimeTreasureReward(_treasureData.TreasureChestId);
				}, null, null, (bool isOn) =>
				{
					if (isOn)
					{
						PlayerPrefsManager.SetTodayNoTips("TodayNoTips_TreasureChest_Open");
					}
				});
			}
			else
			{
				_modelTreasureChest.Req_GetTemporaryTimeTreasureReward(_treasureData.TreasureChestId);
			}
		}
		else if (_uiState == UIState.CanReceive)
		{
			_modelTreasureChest.Req_GetTimeTreasureReward(_chestSlot);
		}
		else if (!PlayerPrefsManager.IsTodayNoTips("TodayNoTips_TreasureChest_Open"))
		{
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(_costItemId);
			LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase2.Name, out var value4);
			LocalizationManager.Instance.TryGetLanguage(198uL, out var value5);
			LocalizationManager.Instance.TryGetLanguage(201uL, out var value6);
			int differItemCostNum2 = GetDifferItemCostNum();
			string message2 = string.Format(value5, differItemCostNum2, value4);
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(message2, value6, 4, () =>
			{
				_modelTreasureChest.Req_GetTimeTreasureReward(_chestSlot);
			}, null, null, (bool isOn) =>
			{
				if (isOn)
				{
					PlayerPrefsManager.SetTodayNoTips("TodayNoTips_TreasureChest_Open");
				}
			});
		}
		else
		{
			_modelTreasureChest.Req_GetTimeTreasureReward(_chestSlot);
		}
	}

	private void OnBtnStartClick()
	{
		bool flag = false;
		bool flag2 = false;
		foreach (TreasureChestSlots data in PbConfigManager.GetTables().TbTreasureChestSlots.DataList)
		{
			if (data.Id != _chestSlot)
			{
				TimeTreasureChestSlot treasureChestInfo = _modelTreasureChest.GetTreasureChestInfo(data.Id);
				if (treasureChestInfo != null && treasureChestInfo.StartTime > 0)
				{
					int num = (int)(Util.GetServerTimeStampMs() - treasureChestInfo.StartTime);
					flag2 = PbConfigManager.GetTables().TbItemsBase.Get(treasureChestInfo.TreasureChestId).Param1 * 1000 - num < 0;
					flag = true;
					break;
				}
			}
		}
		if (flag2)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9149uL);
		}
		else if (flag)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9103uL);
		}
		else
		{
			_modelTreasureChest.Req_NextUnlockTimeTreasureSlot(_chestSlot);
		}
	}

	private void OnBtnCloseClick()
	{
		if (_uiState != UIState.Temp)
		{
			CloseUI();
		}
	}

	private void OnBtnDelClick()
	{
		_modelTreasureChest.Req_AbandonTemporaryTimeTreasure(_treasureData.TreasureChestId);
		_tempList.RemoveAt(_tempIndex);
		if (_tempList.Count <= 0)
		{
			CloseUI();
		}
		else
		{
			RefreshData();
		}
	}

	private void OnBtnLeftClick()
	{
		_tempIndex--;
		if (_tempIndex < 0)
		{
			_tempIndex = 0;
		}
		RefreshData();
	}

	private void OnBtnRightClick()
	{
		_tempIndex++;
		if (_tempIndex > _tempList.Count - 1)
		{
			_tempIndex = _tempList.Count - 1;
		}
		RefreshData();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoItemBoxTimeDetailsPanelController>();
		}
		if (_carouselIndicatorItem == null)
		{
			_carouselIndicatorItem = monoData.transCarouselIndicatorItem.GetComponent<CarouselIndicatorItem>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnBuy.onClick.AddListener(OnBtnBuyClick);
		monoData.btnStart.onClick.AddListener(OnBtnStartClick);
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
		monoData.btnDel.onClick.AddListener(OnBtnDelClick);
		monoData.btnLeft.onClick.AddListener(OnBtnLeftClick);
		monoData.btnRight.onClick.AddListener(OnBtnRightClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnBuy.onClick.RemoveListener(OnBtnBuyClick);
		monoData.btnStart.onClick.RemoveListener(OnBtnStartClick);
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
		monoData.btnDel.onClick.RemoveListener(OnBtnDelClick);
		monoData.btnLeft.onClick.RemoveListener(OnBtnLeftClick);
		monoData.btnRight.onClick.RemoveListener(OnBtnRightClick);
	}
}
