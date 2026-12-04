using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SecondarySystemNoticePanel : UIBaseNode
{
	protected class UIB_UIN_SecondarySystemNoticePanel
	{
		public RectTransform container { get; protected set; }

		public GameObject mouldIconText { get; protected set; }

		public GameObject mouldPureText { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("container", out var value);
			container = value;
			__binding.TryGetVariableValue<GameObject>("mouldIconText", out var value2);
			mouldIconText = value2;
			__binding.TryGetVariableValue<GameObject>("mouldPureText", out var value3);
			mouldPureText = value3;
		}
	}

	private Dictionary<Type, object> _poolsCache = new Dictionary<Type, object>();

	private UIItemPool<UIN_SecondarySysNoticeIconTextItem> _iconTextPool;

	private UIItemPool<UIN_SecondarySysNoticePureTextItem> _pureTextPool;

	private List<UIN_BaseSecSysNoticeItem> _activeItems = new List<UIN_BaseSecSysNoticeItem>();

	protected UIB_UIN_SecondarySystemNoticePanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SecondarySystemNoticePanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		_iconTextPool = InitPool<UIN_SecondarySysNoticeIconTextItem>(ui.mouldIconText);
		_pureTextPool = InitPool<UIN_SecondarySysNoticePureTextItem>(ui.mouldPureText);
	}

	protected override void OnShow()
	{
		ShowPendingGetItemNotices();
	}

	protected override void OnHide()
	{
		foreach (UIN_BaseSecSysNoticeItem activeItem in _activeItems)
		{
			Put2Pool(activeItem);
		}
		_activeItems.Clear();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.SecondarySysNoticePanel_AddItem, ShowPendingGetItemNotices);
		uiMsgDispatcher.AddListener<ItemData, int, int>(MsgEventType.ItemNumChanged, OnItemNumChanged);
		uiMsgDispatcher.AddListener<PlayerInfoKey, int>(MsgEventType.PlayerInfoChangedWithOldIntValue, OnPlayerInfoChanged);
		uiMsgDispatcher.AddListener<List<QuestPOD>>(MsgEventType.QuestAdd, OnQuestAdd);
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		foreach (UIN_BaseSecSysNoticeItem activeItem in _activeItems)
		{
			activeItem.Update(dt, unscaledDt);
		}
		for (int num = _activeItems.Count - 1; num >= 0; num--)
		{
			UIN_BaseSecSysNoticeItem uIN_BaseSecSysNoticeItem = _activeItems.get_Item(num);
			if (uIN_BaseSecSysNoticeItem.isExpired)
			{
				_activeItems.RemoveAt(num);
				Put2Pool(uIN_BaseSecSysNoticeItem);
			}
		}
	}

	protected override void OnDispose()
	{
	}

	private void Put2Pool(UIN_BaseSecSysNoticeItem item)
	{
		if (item is UIN_SecondarySysNoticeIconTextItem item2)
		{
			_iconTextPool.HideOne(item2);
		}
		else if (item is UIN_SecondarySysNoticePureTextItem item3)
		{
			_pureTextPool.HideOne(item3);
		}
	}

	private void ShowPendingGetItemNotices()
	{
		(int, int) notice;
		while (NoticeModule.TryPeekSecondarySystemItemNotice(out notice))
		{
			AddGetItemNotice(notice.Item1, notice.Item2);
			NoticeModule.RemoveSecondarySystemItemNotice();
		}
	}

	private void OnItemNumChanged(ItemData itemData, int oldValue, int newValue)
	{
		if (newValue < oldValue)
		{
			AddCostItemNotice(itemData.cid, oldValue - newValue);
		}
		else if (itemData.cid == 4)
		{
			CfgPlayerLevel cfgPlayerLevel = TableCenter.playerLevel.Get(GameDataCenter.PlayerData.level);
			if (newValue >= cfgPlayerLevel.EnergyMax)
			{
				AddEnergyFullNotice();
			}
		}
	}

	private void OnPlayerInfoChanged(PlayerInfoKey key, int oldValue)
	{
		if (key == PlayerInfoKey.Level)
		{
			AddLevelUpNotice(oldValue, GameDataCenter.PlayerData.level);
			CfgPlayerLevel cfgPlayerLevel = TableCenter.playerLevel.Get(oldValue);
			CfgPlayerLevel cfgPlayerLevel2 = TableCenter.playerLevel.Get(GameDataCenter.PlayerData.level);
			if (cfgPlayerLevel.EnergyMax != cfgPlayerLevel2.EnergyMax)
			{
				AddMaxEnergyChangeNotice(cfgPlayerLevel.EnergyMax, cfgPlayerLevel2.EnergyMax);
			}
		}
	}

	private void OnQuestAdd(List<QuestPOD> quests)
	{
		foreach (QuestPOD quest in quests)
		{
			if (TableCenter.quest.Get(quest.cid).CanFail)
			{
				string canFailQuestIcon = APIUISecondarySystemNoticePanel.GetCanFailQuestIcon();
				var (text, text2) = APIUISecondarySystemNoticePanel.GetAddCanFailQuestNoticeText();
				AddIconTextItem(canFailQuestIcon, text);
				AddPureTextItem(text2);
				break;
			}
		}
	}

	private void AddGetItemNotice(int itemCid, int itemNum)
	{
		CfgItem cfgItem = TableCenter.item.Get(itemCid);
		if (cfgItem.IsVisible)
		{
			string addItemText = APIUISecondarySystemNoticePanel.GetAddItemText(cfgItem.Name, cfgItem.Quality, itemNum);
			AddIconTextItem(cfgItem.Icon_fullPath, addItemText);
		}
	}

	private void AddCostItemNotice(int itemCid, int reduceNum)
	{
		CfgItem cfgItem = TableCenter.item.Get(itemCid);
		if (cfgItem.IsVisible)
		{
			string costItemText = APIUISecondarySystemNoticePanel.GetCostItemText(cfgItem.Name, cfgItem.Quality, reduceNum);
			AddIconTextItem(cfgItem.Icon_fullPath, costItemText);
		}
	}

	private void AddLevelUpNotice(int oldValue, int newValue)
	{
		string levelUpText = APIUISecondarySystemNoticePanel.GetLevelUpText(oldValue, newValue);
		AddPureTextItem(levelUpText);
	}

	private void AddMaxEnergyChangeNotice(int oldValue, int newValue)
	{
		string maxEnergyChangeText = APIUISecondarySystemNoticePanel.GetMaxEnergyChangeText(oldValue, newValue);
		AddPureTextItem(maxEnergyChangeText);
	}

	private void AddEnergyFullNotice()
	{
		string energyFullText = APIUISecondarySystemNoticePanel.GetEnergyFullText();
		AddPureTextItem(energyFullText);
	}

	private void MovePrevBeforeAdd(out float minPosY)
	{
		minPosY = 0f;
		foreach (UIN_BaseSecSysNoticeItem activeItem in _activeItems)
		{
			minPosY = Math.Min(activeItem.transform.anchoredPosition.y, minPosY);
			activeItem.MoveUp();
		}
	}

	private void AddIconTextItem(string path, string text)
	{
		MovePrevBeforeAdd(out var minPosY);
		UIN_SecondarySysNoticeIconTextItem one = _iconTextPool.GetOne();
		one.transform.SetParent(ui.container, worldPositionStays: false);
		one.transform.anchoredPosition = new Vector2(0f, minPosY - one.height);
		one.Show(path, text);
		_activeItems.Add(one);
	}

	private void AddPureTextItem(string text)
	{
		MovePrevBeforeAdd(out var minPosY);
		UIN_SecondarySysNoticePureTextItem one = _pureTextPool.GetOne();
		one.transform.SetParent(ui.container, worldPositionStays: false);
		one.transform.anchoredPosition = new Vector2(0f, minPosY - one.height);
		one.Show(text);
		_activeItems.Add(one);
	}
}
