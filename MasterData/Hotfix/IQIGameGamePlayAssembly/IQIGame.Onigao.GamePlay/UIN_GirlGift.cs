using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GirlGift : UIBaseNode
{
	protected class UIB_UIN_GirlGift
	{
		public ExLoopHorizontalScrollRect giftList { get; protected set; }

		public ExButtonBack giftBtn { get; protected set; }

		public ExText giftName { get; protected set; }

		public ExText giftLast_Num { get; protected set; }

		public ExText giftInclination { get; protected set; }

		public ExButton giveGift { get; protected set; }

		public GameObject giftInfo { get; protected set; }

		public ExSlider giftCountSlider { get; protected set; }

		public ExImage giftCountSliderHitArea { get; protected set; }

		public ExText giftCountText { get; protected set; }

		public GameObject emptyText { get; protected set; }

		public virtual void InitBinding(ObjectBinding binding)
		{
			binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("giftList", out var value);
			giftList = value;
			binding.TryGetVariableValue<ExButtonBack>("giftBtn", out var value2);
			giftBtn = value2;
			binding.TryGetVariableValue<ExText>("giftName", out var value3);
			giftName = value3;
			binding.TryGetVariableValue<ExText>("giftLast_Num", out var value4);
			giftLast_Num = value4;
			binding.TryGetVariableValue<ExText>("giftInclination", out var value5);
			giftInclination = value5;
			binding.TryGetVariableValue<ExButton>("giveGift", out var value6);
			giveGift = value6;
			binding.TryGetVariableValue<GameObject>("giftInfo", out var value7);
			giftInfo = value7;
			binding.TryGetVariableValue<ExSlider>("giftCountSlider", out var value8);
			giftCountSlider = value8;
			binding.TryGetVariableValue<ExImage>("giftCountSliderHitArea", out var value9);
			giftCountSliderHitArea = value9;
			binding.TryGetVariableValue<ExText>("giftCountText", out var value10);
			giftCountText = value10;
			binding.TryGetVariableValue<GameObject>("emptyText", out var value11);
			emptyText = value11;
		}
	}

	public readonly struct GiftResult(int soulId, int giftId, int itemId, int count)
	{
		public readonly int SoulId = soulId;

		public readonly int GiftId = giftId;

		public readonly int ItemId = itemId;

		public readonly int Count = count;
	}

	private LoopScrollAdapter<UIN_OneItem> _loopGiftList;

	private readonly List<ItemData> _gifts = new List<ItemData>();

	private SoulData _soul;

	private ItemData _selectedGift;

	private Action<GiftResult> _giftCompleted;

	private Action<int> _noticeRequested;

	private Action<string> _tipsRequested;

	private bool _isSending;

	private int _giftCount;

	private int _maxGiftCount;

	protected UIB_UIN_GirlGift ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GirlGift();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_loopGiftList = InitLoopScroll<UIN_OneItem>(ui.giftList, OnGiftChanged);
		_loopGiftList.InitSelector(UnitSelectType.ByExToggle, OnGiftSelected);
		ui.giftCountSlider.wholeNumbers = true;
		ui.giftCountSliderHitArea.raycastTarget = true;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.giftBtn.onClick.AddListener(Close);
		ui.giveGift.onClick.AddListener(OnBtnGiveGiftClicked);
		ui.giftCountSlider.onValueChanged.AddListener(OnGiftCountChanged);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<DailyResetPOD>(MsgEventType.DailyReset, OnDailyReset);
		uiMsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnItemChanged);
		uiMsgDispatcher.AddListener(MsgEventType.SoulGiveGiftSuccess, OnGiveGiftSuccess);
	}

	protected override void OnDispose()
	{
		_giftCompleted = null;
		_noticeRequested = null;
		_tipsRequested = null;
	}

	public void Open(SoulData soul, Action<GiftResult> giftCompleted, Action<int> noticeRequested, Action<string> tipsRequested)
	{
		if (soul != null)
		{
			_soul = soul;
			_giftCompleted = giftCompleted;
			_noticeRequested = noticeRequested;
			_tipsRequested = tipsRequested;
			_selectedGift = null;
			_giftCount = 0;
			_maxGiftCount = 0;
			Show();
			RefreshGift();
			RefreshRemainingCount();
			if (GetDailyRemainingCount() <= 0)
			{
				_tipsRequested?.Invoke(APIUIGirl.TodayGiftExhaustedTips);
			}
		}
	}

	public void Close()
	{
		ClearContext();
		Hide();
	}

	public void HideDirectly()
	{
		ClearContext();
		Hide();
	}

	private void ClearContext()
	{
		_soul = null;
		_selectedGift = null;
		_giftCompleted = null;
		_noticeRequested = null;
		_tipsRequested = null;
		_giftCount = 0;
		_maxGiftCount = 0;
	}

	private void RefreshGift(int preferredItemId = 0)
	{
		_gifts.Clear();
		_selectedGift = null;
		if (_soul == null)
		{
			ShowEmptyState();
			return;
		}
		foreach (CfgGift data in TableCenter.gift.DataList)
		{
			int itemId = data.ItemId;
			if (data.SpecificSoul.Count <= 0 || data.SpecificSoul.IndexOf(_soul.cid) >= 0)
			{
				ItemData itemById = Singleton<ItemModule>.Instance.GetItemById(itemId);
				if (itemById != null && itemById.num > 0)
				{
					_gifts.Add(itemById);
				}
			}
		}
		if (_gifts.Count == 0)
		{
			_loopGiftList.RefillCells(0);
			ShowEmptyState();
			return;
		}
		_gifts.Sort((ItemData x, ItemData y) =>
		{
			CfgGift byItemId = TableCenter.gift.GetByItemId(x.cid);
			CfgGift byItemId2 = TableCenter.gift.GetByItemId(y.cid);
			int num2 = byItemId.SoulId.IndexOf(_soul.cid);
			int num3 = byItemId2.SoulId.IndexOf(_soul.cid);
			int num4 = ((num2 >= 0) ? byItemId.Inclination.get_Item(num2) : 0);
			int num5 = ((num3 >= 0) ? byItemId2.Inclination.get_Item(num3) : 0);
			if (num4 != num5)
			{
				return num5.CompareTo(num4);
			}
			return (x.cfgData.Quality != y.cfgData.Quality) ? y.cfgData.Quality.CompareTo(x.cfgData.Quality) : x.cid.CompareTo(y.cid);
		});
		ShowGiftState();
		int defaultSelect = 0;
		if (preferredItemId > 0)
		{
			int num = _gifts.FindIndex((ItemData item) => item.cid == preferredItemId);
			if (num >= 0)
			{
				defaultSelect = num;
			}
		}
		_loopGiftList.RefillCells(_gifts.Count, defaultSelect);
	}

	private void OnGiftChanged(UIN_OneItem item, int index)
	{
		if (IsValidGiftIndex(index) && _soul != null)
		{
			ItemData itemData = _gifts.get_Item(index);
			CfgGift byItemId = TableCenter.gift.GetByItemId(itemData.cid);
			string favorType = string.Empty;
			int num = byItemId.SoulId.IndexOf(_soul.cid);
			if (num >= 0)
			{
				favorType = APIUIGirl.GetGiftInclinationIcon(byItemId.Inclination.get_Item(num));
			}
			item.ShowGift(itemData.cid, itemData.num, favorType);
			item.SetSelected(_selectedGift == itemData);
		}
	}

	private void OnGiftSelected(int index, UIN_OneItem item, bool isOn)
	{
		if (isOn && IsValidGiftIndex(index))
		{
			ShowGift(_gifts.get_Item(index));
		}
	}

	private void ShowGift(ItemData giftItem)
	{
		_selectedGift = giftItem;
		ui.giftName.text = giftItem?.cfgData?.Name ?? string.Empty;
		ui.giftInclination.text = string.Empty;
		if (giftItem != null && _soul != null)
		{
			CfgGift byItemId = TableCenter.gift.GetByItemId(giftItem.cid);
			int num = byItemId.SoulId.IndexOf(_soul.cid);
			if (num >= 0)
			{
				ui.giftInclination.text = APIUIGirl.GetGiftInclination(byItemId.Inclination.get_Item(num));
			}
		}
		RefreshGiftCount();
		RefreshGiveButtonState();
	}

	private void ShowEmptyState()
	{
		ui.giftName.text = string.Empty;
		ui.giftInclination.text = string.Empty;
		ui.giftInfo.SetActive(value: false);
		ui.emptyText.SetActive(value: true);
		_giftCount = 0;
		_maxGiftCount = 0;
		ui.giftCountSlider.minValue = 0f;
		ui.giftCountSlider.maxValue = 1f;
		ui.giftCountSlider.SetValueWithoutNotify(0f);
		ui.giftCountSlider.interactable = false;
		ui.giftCountText.text = "0";
		RefreshGiveButtonState();
	}

	private void ShowGiftState()
	{
		ui.giftInfo.SetActive(value: true);
		ui.emptyText.SetActive(value: false);
	}

	private void OnBtnGiveGiftClicked()
	{
		if (_isSending)
		{
			return;
		}
		if (_soul == null || _selectedGift == null || _selectedGift.num <= 0)
		{
			_noticeRequested?.Invoke(20108);
			return;
		}
		ItemData itemById = Singleton<ItemModule>.Instance.GetItemById(_selectedGift.cid);
		if (itemById == null || itemById.num <= 0)
		{
			_noticeRequested?.Invoke(20108);
			RefreshGift(_selectedGift.cid);
			return;
		}
		int dailyRemainingCount = GetDailyRemainingCount();
		if (dailyRemainingCount <= 0)
		{
			_noticeRequested?.Invoke(20107);
			return;
		}
		int num = Math.Min(itemById.num, dailyRemainingCount);
		if (_giftCount <= 0 || _giftCount > num)
		{
			RefreshGiftCount();
		}
		else
		{
			SendGiveGift().Forget();
		}
	}

	private async UniTaskVoid SendGiveGift()
	{
		int soulId = _soul.cid;
		int itemId = _selectedGift.cid;
		CfgGift byItemId = TableCenter.gift.GetByItemId(itemId);
		int giftId = byItemId.Id;
		int requestCount = _giftCount;
		Action<GiftResult> giftCompleted = _giftCompleted;
		_isSending = true;
		RefreshGiveButtonState();
		try
		{
			CNetSoul.GiveGiftResultData giveGiftResultData = await Singleton<SoulModule>.Instance.GiveGift(soulId, giftId, requestCount);
			if (giveGiftResultData.IsCanceled)
			{
				return;
			}
			if (giveGiftResultData.IsFail)
			{
				LogGame.LogError("送礼失败, errorCode = " + giveGiftResultData.code);
				return;
			}
		}
		finally
		{
			_isSending = false;
			if (isActive)
			{
				RefreshGiveButtonState();
			}
		}
		giftCompleted?.Invoke(new GiftResult(soulId, giftId, itemId, requestCount));
	}

	private void OnGiveGiftSuccess()
	{
		if (isActive)
		{
			RefreshRemainingCount();
			RefreshGiftCount();
		}
	}

	private void RefreshRemainingCount()
	{
		ui.giftLast_Num.text = GetDailyRemainingCount().ToString();
	}

	private void OnDailyReset(DailyResetPOD pod)
	{
		RefreshRemainingCount();
		RefreshGiftCount();
		RefreshGiveButtonState();
	}

	private void RefreshGiveButtonState()
	{
		ItemData itemData = ((_selectedGift == null) ? null : Singleton<ItemModule>.Instance.GetItemById(_selectedGift.cid));
		bool flag = itemData != null && itemData.num > 0;
		ui.giveGift.interactable = ((!_isSending && _soul != null) & flag) && _giftCount > 0 && _giftCount <= _maxGiftCount;
		ui.giftList.enabled = !_isSending;
		ui.giftCountSlider.interactable = !_isSending && _maxGiftCount > 0;
	}

	private void RefreshGiftCount()
	{
		int val = ((_selectedGift == null) ? null : Singleton<ItemModule>.Instance.GetItemById(_selectedGift.cid))?.num ?? 0;
		_maxGiftCount = Math.Min(val, GetDailyRemainingCount());
		_giftCount = ((_maxGiftCount > 0) ? 1 : 0);
		ui.giftCountSlider.minValue = 0f;
		if (_maxGiftCount > 0)
		{
			ui.giftCountSlider.maxValue = _maxGiftCount;
		}
		else
		{
			ui.giftCountSlider.maxValue = 1f;
		}
		ui.giftCountSlider.SetValueWithoutNotify(_giftCount);
		ui.giftCountText.text = _giftCount.ToString();
		RefreshGiveButtonState();
	}

	private void OnGiftCountChanged(float value)
	{
		if (_maxGiftCount <= 0)
		{
			_giftCount = 0;
		}
		else
		{
			_giftCount = Mathf.Clamp(Mathf.RoundToInt(value), 0, _maxGiftCount);
		}
		ui.giftCountText.text = _giftCount.ToString();
		RefreshGiveButtonState();
	}

	private int GetDailyRemainingCount()
	{
		return Math.Max(0, TableCenter.global.DailyGiveGiftMaxCount - GameDataCenter.PlayerData.todayGiveGiftCount);
	}

	private void OnItemChanged(ItemData itemData, ItemChangeType changeType)
	{
		if (_soul != null && itemData != null && IsGiftItem(itemData.cid))
		{
			int preferredItemId = _selectedGift?.cid ?? 0;
			RefreshGift(preferredItemId);
			RefreshRemainingCount();
		}
	}

	private bool IsGiftItem(int itemId)
	{
		return TableCenter.gift.itemIdMap.ContainsKey(itemId);
	}

	private bool IsValidGiftIndex(int index)
	{
		if (index >= 0)
		{
			return index < _gifts.Count;
		}
		return false;
	}
}
