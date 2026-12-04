using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LobbyActivityListItem : AUIItemView
{
	private MonoLobbyActivityListItem _monoData;

	private ModelActivity _modelActivity;

	private uint _timerId;

	private List<int> _itemList = new List<int>();

	private List<int> _itemExpandList = new List<int>();

	private bool isExpand = true;

	private const int NoExpandLimit = 1;

	private const int ExpandLimit = 4;

	private const int _PopupGift = -999;

	private LobbyActivityBtnItem.CustomActData _popupGiftData;

	private LobbyActivityBtnItem _popupGiftItem;

	protected override void OnOpen()
	{
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoLobbyActivityListItem>();
		}
		_monoData.toggleExpand.SetIsOnWithoutNotify(isOn: false);
		isExpand = false;
		Signals.Get<UpdateActivityClosedSignal>().AddListener(OnUpdateActivityClosedSignal);
		Signals.Get<UpdateTaskEndSignal>().AddListener(OnUpdateTaskEndSignal);
		Signals.Get<UpdateActivityInitSignal>().AddListener(OnUpdateActivityInitSignal);
		Signals.Get<ActivitySignDataRefreshSignal>().AddListener(OnActivitySignDataRefreshSignal);
		Signals.Get<LookActivitySignal>().AddListener(OnLookActivitySignal);
		Signals.Get<LanguageSwitchSignal>().AddListener(OnLanguageSwitchSignal);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
		_monoData.toggleExpand.onValueChanged.AddListener(OnExpandChanged);
		MonoSingleton<TimerManager>.Instance.AddTimer(RefreshActivityEntrance, 0f);
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		Signals.Get<UpdateActivityClosedSignal>().RemoveListener(OnUpdateActivityClosedSignal);
		Signals.Get<UpdateTaskEndSignal>().RemoveListener(OnUpdateTaskEndSignal);
		Signals.Get<UpdateActivityInitSignal>().RemoveListener(OnUpdateActivityInitSignal);
		Signals.Get<ActivitySignDataRefreshSignal>().RemoveListener(OnActivitySignDataRefreshSignal);
		Signals.Get<LookActivitySignal>().RemoveListener(OnLookActivitySignal);
		_monoData.toggleExpand.onValueChanged.RemoveListener(OnExpandChanged);
		Signals.Get<LanguageSwitchSignal>().RemoveListener(OnLanguageSwitchSignal);
	}

	private void OnLookActivitySignal()
	{
		RefreshExpand();
	}

	private void OnRefreshTime()
	{
	}

	public void RefreshActivityEntrance()
	{
		if (!(_monoData.listActivityItem == null))
		{
			_monoData.listActivityItem.IdleAll();
			_popupGiftItem = null;
			_monoData.listEmpty.Clear();
			_itemList.Clear();
			_itemExpandList.Clear();
			List<int> list = CollectionPool<List<int>, int>.Get();
			_modelActivity.GetActListByEntranceType(ActivityEntranceType.MegaActivity, ref list);
			_itemList.AddRange(list);
			list.Clear();
			_modelActivity.GetActListByEntranceType(ActivityEntranceType.NewPlayer, ref list);
			_modelActivity.GetActListByEntranceType(ActivityEntranceType.NewPlayerOfMain, ref list);
			_itemList.AddRange(list);
			list.Clear();
			if (IsShowPopupGift())
			{
				_itemExpandList.Add(-999);
			}
			_modelActivity.GetActListByEntranceType(ActivityEntranceType.PayActivity, ref list);
			_modelActivity.GetActListByEntranceType(ActivityEntranceType.PayActivityOfMain, ref list);
			_itemExpandList.AddRange(list);
			list.Clear();
			RefreshActivityEntranceList();
			CollectionPool<List<int>, int>.Release(list);
			RefreshExpand();
		}
	}

	public void RefreshExpand()
	{
		if (_itemExpandList.Count <= 1)
		{
			UIUtils.SetActive(_monoData.toggleExpand.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(_monoData.toggleExpand.gameObject, flag: true);
		if (isExpand)
		{
			UIUtils.SetActive(_monoData.goToggleRedDot, flag: false);
		}
		else
		{
			UIUtils.SetActive(_monoData.goToggleRedDot, GetOtherRedDot() > 0);
		}
		_monoData.toggleExpand.transform.SetAsLastSibling();
	}

	public void RefreshActivityEntranceList()
	{
		AddActivityEntranceList(_itemList, isCheckExpand: false, 0);
		AddActivityEntranceList(_itemExpandList, isCheckExpand: true, _itemList.Count);
	}

	public void AddActivityEntranceList(List<int> list, bool isCheckExpand, int frontNum)
	{
		for (int i = 0; i < list.Count && (!isCheckExpand || isExpand || i + 1 <= 1); i++)
		{
			int num = list.get_Item(i);
			if (num == -999)
			{
				AddPopupGift();
			}
			else
			{
				AddActivityEntranceList(num);
			}
			if (i + 1 < list.Count && (frontNum + i + 1) % 4 == 0)
			{
				AddEmtpyEntranceList();
			}
		}
	}

	public void AddActivityEntranceList(int id)
	{
		GameObject gameObject = _monoData.listActivityItem.AddListItem();
		gameObject.transform.SetAsLastSibling();
		gameObject.name = $"LobbyActivityBtnItem_{id}";
		gameObject.GetComponent<LobbyActivityBtnItem>().SetActData(id);
	}

	public void AddEmtpyEntranceList()
	{
		_monoData.listEmpty.AddListItem().transform.SetAsLastSibling();
	}

	public void AddPopupGift()
	{
		RefreshPopupGift();
	}

	private bool IsShowPopupGift()
	{
		return ModelFacade4Lobby.GetModel<ModelPopupGift>().GetGiftList().Count > 0;
	}

	private int GetOtherRedDot()
	{
		int result = 0;
		for (int i = 1; i < _itemExpandList.Count; i++)
		{
			int num = _itemExpandList.get_Item(i);
			if (num != -999 && (_modelActivity.GetActivityNewDot(num) > 0 || _modelActivity.GetActivityPlayNewDot(num) > 0 || _modelActivity.GetActivityRedDot(num) > 0))
			{
				return 1;
			}
		}
		return result;
	}

	private void OnLanguageSwitchSignal()
	{
		RefreshActivityEntrance();
	}

	private void OnUpdateActivityClosedSignal(int id)
	{
		if (_itemList.Contains(id))
		{
			RefreshActivityEntrance();
		}
	}

	private void OnUpdateTaskEndSignal()
	{
		RefreshActivityEntrance();
	}

	private void OnActivitySignDataRefreshSignal()
	{
		RefreshActivityEntrance();
	}

	private void OnUpdateActivityInitSignal()
	{
		RefreshActivityEntrance();
	}

	private void OnExpandChanged(bool arg0)
	{
		isExpand = arg0;
		RefreshActivityEntrance();
	}

	private void RefreshPopupGift()
	{
		ModelPopupGift model = ModelFacade4Lobby.GetModel<ModelPopupGift>();
		Dictionary<int, ProtoObject.PopUpPackage> giftList = model.GetGiftList();
		if (giftList.Count == 0)
		{
			if (_popupGiftData != null)
			{
				_popupGiftData.Clear();
			}
			if (_popupGiftItem != null)
			{
				_monoData.listActivityItem.IdleItem(_popupGiftItem.gameObject);
				_popupGiftItem = null;
				Debug.LogError("[ActItem] IdleItem PopupGift");
			}
			return;
		}
		if (_popupGiftData == null)
		{
			_popupGiftData = new LobbyActivityBtnItem.CustomActData();
			_popupGiftData.iconId = 211029;
			_popupGiftData.lanId = 100127uL;
			_popupGiftData.redDot_type = eRedDotType.NUMBER;
			_popupGiftData.click_callback = OnBtnPopupGiftClick;
		}
		long num = 0L;
		int popupid = 0;
		foreach (ProtoObject.PopUpPackage value in giftList.Values)
		{
			cfg.common.PopUpPackage popUpPackage = PbConfigManager.GetTables().TbPopUpPackage.Get(value.Id);
			if (popUpPackage != null)
			{
				long num2 = value.UnlockTime + popUpPackage.Duration * 60 * 60 * 1000;
				if (num == 0L || num2 < num)
				{
					num = num2;
					popupid = value.Id;
				}
			}
		}
		model.IsTimeout(popupid);
		_popupGiftData.redDot_value = giftList.Count;
		_popupGiftData.endTime = num;
		if (_popupGiftItem == null)
		{
			GameObject gameObject = _monoData.listActivityItem.AddListItem();
			gameObject.name = "PopupGift";
			_popupGiftItem = gameObject.GetComponent<LobbyActivityBtnItem>();
		}
		_popupGiftItem.transform.SetAsLastSibling();
		_popupGiftItem.SetCustomData(_popupGiftData);
	}

	private void OnBtnPopupGiftClick()
	{
		if (ModelFacade4Lobby.GetModel<ModelPopupGift>().IsShow())
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("ActivityPopGiftPanelController");
		}
	}
}
