using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_SelectCharacter : UIBase
{
	[Header("队伍列表")]
	public UICtrl_SelectPlayerList uiCtrl_selectPlayer;

	[Header("队伍调整")]
	public UIComponent_buddy[] arrCom_buddyAdjust = new UIComponent_buddy[3];

	public UIGrid grid_top;

	[Header("排序")]
	public UIInst_Sort uiInst_sort;

	private int _select;

	private List<Buddy> _allBuddyList = new List<Buddy>();

	private Action<int> _sureAction;

	private SortType _sortType = SortType.Level;

	private SortOrder _sortOrder;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SelectCharacter_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SelectCharacter_ClickBuddySelect>(CallBack_ClickBuddySelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SelectCharacter_SetSortType>(CallBack_SetSortType);
		InitSort();
		InitBuddyList();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SelectCharacter_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SelectCharacter_ClickBuddySelect>(CallBack_ClickBuddySelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SelectCharacter_SetSortType>(CallBack_SetSortType);
	}

	private void CallBack_SetSortType(SortType sortType, SortOrder orders)
	{
		_sortType = sortType;
		_sortOrder = orders;
		RefreshList();
	}

	private void CallBack_RefreshPanel(int current, Action<int> action)
	{
		_sureAction = action;
		_select = current;
		RefreshList();
		RefreshTop();
		RefreshSelect();
	}

	private void CallBack_ClickBuddySelect(int buddyId)
	{
		if (_select == buddyId)
		{
			_select = 0;
		}
		else
		{
			_select = buddyId;
		}
		RefreshTop();
		RefreshSelect();
	}

	private void RefreshTop()
	{
		for (int i = 0; i < arrCom_buddyAdjust.Length; i++)
		{
			if (i < 1)
			{
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(_select);
				GLMisc.SetActive(arrCom_buddyAdjust[i], in_enable: true);
				arrCom_buddyAdjust[i].RefreshData(buddy, (UIComponent_buddy com) =>
				{
					_select = 0;
					RefreshTop();
					RefreshSelect();
				});
			}
			else
			{
				GLMisc.SetActive(arrCom_buddyAdjust[i], in_enable: false);
			}
		}
		grid_top.Reposition();
	}

	private void RefreshSelect()
	{
		List<Buddy> list = new List<Buddy>();
		Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(_select);
		if (buddy != null)
		{
			list.Add(buddy);
		}
		uiCtrl_selectPlayer.InTeam(list.ToArray());
	}

	private void RefreshList()
	{
		SortBuddyList();
		uiCtrl_selectPlayer.RefreshData(_allBuddyList, new List<int>(), new List<int>());
		uiCtrl_selectPlayer.ShowComponent();
	}

	private void InitBuddyList()
	{
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		_allBuddyList.Clear();
		for (int i = 0; i < collection.Length; i++)
		{
			if (collection[i] != null && GlobalConfig.OpendBuddyId.Contains(collection[i].ID))
			{
				_allBuddyList.Add(collection[i]);
			}
		}
	}

	private void InitSort()
	{
		List<string> nameList = new List<string>
		{
			GLMisc.GetSortTypeText(SortType.Level),
			Localization.Get("CS_AutoExportText139")
		};
		List<SortType> list = new List<SortType>
		{
			SortType.Level,
			SortType.Star
		};
		uiInst_sort.Init(list, nameList, (SortType type, SortOrder order) =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_SelectCharacter_SetSortType>()?.Invoke(type, order);
		}, SortOrder.Descend);
	}

	private void SortBuddyList()
	{
		int order = ((_sortOrder != SortOrder.Descend) ? 1 : (-1));
		_allBuddyList.Sort((Buddy x, Buddy y) =>
		{
			int compareFactor = GetCompareFactor(x, _sortType);
			int compareFactor2 = GetCompareFactor(y, _sortType);
			return (compareFactor == compareFactor2) ? (x.ID - y.ID) : (order * (compareFactor - compareFactor2));
		});
	}

	private int GetCompareFactor(Buddy buddy, SortType type)
	{
		int result = 0;
		if (buddy == null)
		{
			return result;
		}
		switch (type)
		{
		case SortType.Level:
			result = buddy.Level * 1000 + buddy.Stars;
			break;
		case SortType.Star:
			result = buddy.Stars * 1000 + buddy.Level;
			break;
		}
		return result;
	}

	public void CB_ClickSureBtn()
	{
		_sureAction?.Invoke(_select);
		closeMe();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
