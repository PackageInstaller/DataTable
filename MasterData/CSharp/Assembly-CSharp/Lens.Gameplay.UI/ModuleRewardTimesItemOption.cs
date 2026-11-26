using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRewardTimesItemOption : UIModule
{
	private const string TOGGLE_TYPE8 = "toggle_type8";

	private const string TXT_TYPE8 = "txt_type8";

	private const string TOGGLE_DROPDOWN = "toggle_dropdown";

	private const string ACTIVE_DROPDOWN = "active_dropdown";

	private const string BTN_TYPE8 = "btn_type8";

	private LToggleBinderWrapBool m_toggleType8;

	private LTextMeshProUGUIBinderWrap<string> m_txtType8;

	private LToggleBinderWrapBool m_toggleDropdown;

	private GameObjectBinderWrapBool m_activeDropdown;

	private LButtonBinderWrap<UnityAction> m_btnType8;

	private const string LIST_CHOICE_ITEM = "list_choiceItem";

	private LList m_listChoice;

	private TableComponent<CellRewardTimesItem> m_cellChoiceItem;

	private List<int> m_staminaReward;

	private int m_curIndex;

	private Action<int> m_actionChange;

	private Action m_actionChangeState;

	private const string AREA_TIMES = "TimesRewardArea";

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleType8 = new LToggleBinderWrapBool("toggle_type8", bind);
		m_txtType8 = new LTextMeshProUGUIBinderWrap<string>("txt_type8", bind);
		m_toggleDropdown = new LToggleBinderWrapBool("toggle_dropdown", bind);
		m_activeDropdown = new GameObjectBinderWrapBool("active_dropdown", bind);
		m_btnType8 = new LButtonBinderWrap<UnityAction>("btn_type8", bind);
		m_listChoice = bind.GetComponent<LList>("list_choiceItem");
	}

	public override void Created()
	{
		m_cellChoiceItem = AddComponent<TableComponent<CellRewardTimesItem>>();
		LList listChoice = m_listChoice;
		listChoice.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listChoice.onAddHandler, new Action<GameObject, int, bool>(OnList_AddCell));
		m_btnType8.Add = OnClickType8;
	}

	public override void OnClose()
	{
		LList listChoice = m_listChoice;
		listChoice.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listChoice.onAddHandler, new Action<GameObject, int, bool>(OnList_AddCell));
		m_btnType8.Remove = OnClickType8;
		m_actionChange = null;
		m_actionChangeState = null;
		base.OnClose();
	}

	public void OnRefreshData(List<int> staminaReward)
	{
		m_staminaReward = staminaReward;
		m_curIndex = 0;
		RefreshView();
	}

	public void RefreshView()
	{
		m_toggleType8.Value = true;
		m_activeDropdown.Value = true;
		m_listChoice.totalCount = m_staminaReward.Count;
		m_listChoice.ReloadData();
		RefreshCurStamina();
	}

	public void RefreshCurStamina()
	{
		m_txtType8.Value = TDWordsTable.Get("dungeon_entrust_stamina_num", string.Empty, m_staminaReward.get_Item(m_curIndex));
	}

	private void OnList_AddCell(GameObject go, int index, bool isAnim)
	{
		CellRewardTimesItem cellRewardTimesItem = m_cellChoiceItem.Spawn(go, index);
		m_listChoice.SetTableComponent(bAdd: true, index, cellRewardTimesItem);
		string text = TDWordsTable.Get("dungeon_entrust_stamina_num", string.Empty, m_staminaReward.get_Item(index));
		cellRewardTimesItem.OnRefresh(index, text, text, index == m_curIndex, isLine: false, OnChangeCellTimes);
	}

	public void RefreshDropdown(bool isShow)
	{
		m_toggleDropdown.Value = isShow;
		if (!isShow)
		{
			return;
		}
		for (int i = 0; i < m_staminaReward.Count; i++)
		{
			CellRewardTimesItem cellRewardTimesItem = m_listChoice.GetCSharpItemById(i) as CellRewardTimesItem;
			if (i == m_curIndex)
			{
				cellRewardTimesItem.OnSetFocus(isFocus: true);
			}
			else
			{
				cellRewardTimesItem.OnSetFocus(isFocus: false);
			}
		}
	}

	public void SetChangeCallBack(Action<int> actionChange, Action actionChangeState)
	{
		m_actionChange = actionChange;
		m_actionChangeState = actionChangeState;
	}

	private void OnChangeCellTimes(int index)
	{
		m_curIndex = index;
		m_actionChange?.Invoke(index);
		RefreshCurStamina();
		UIPageAreaStateMachine.instance.RequireSwitchArea(GetParentPageName(), "Default", isReplace: false, -1, -1, isPop: true, ignoreSwitchCheck: false, popTargetArea: false);
	}

	private void OnClickType8()
	{
		m_actionChangeState?.Invoke();
		RefreshDropdown(isShow: true);
		UIPageAreaStateMachine.instance.RequireSwitchArea(GetParentPageName(), "TimesRewardArea");
	}
}
