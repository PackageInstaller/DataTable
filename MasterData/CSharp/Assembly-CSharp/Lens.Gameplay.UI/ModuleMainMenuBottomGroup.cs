using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMainMenuBottomGroup : UIModule
{
	private const string LIST_BOTTOM = "list_bottom";

	private const string ONCLICK_MORE_BTN = "onclick_more_btn";

	private const string ACTIVE_MORE_BTN = "active_more_btn";

	private const string ACTIVE_MORE_BTN_RED_DOT = "active_more_btn_red_dot";

	private LListBinderModuleWrap<CellMainMenuButton> m_listBottom;

	private LButtonBinderWrap<UnityAction> m_onclickMoreBtn;

	private GameObjectBinderWrapBool m_activeMoreBtn;

	private GameObjectBinderWrapBool m_activeMoreBtnRedDot;

	public List<PageMainMenu.ButtonItem> m_buttonItemList = new List<PageMainMenu.ButtonItem>();

	private Dictionary<int, GameObject> m_buttonItemDict = new Dictionary<int, GameObject>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listBottom = new LListBinderModuleWrap<CellMainMenuButton>("list_bottom", bind, this);
		m_onclickMoreBtn = new LButtonBinderWrap<UnityAction>("onclick_more_btn", bind);
		m_activeMoreBtn = new GameObjectBinderWrapBool("active_more_btn", bind);
		m_activeMoreBtnRedDot = new GameObjectBinderWrapBool("active_more_btn_red_dot", bind);
	}

	public override void UnBindComponent()
	{
		m_onclickMoreBtn.Remove = OnMoreBtnClick;
		base.UnBindComponent();
		m_listBottom.Dispose();
	}

	public override void Created()
	{
		m_listBottom.SetOnAddAction(OnMainMenuBottomCell);
		m_listBottom.SetOnDeleteAction(OnDeleteMainMenuBottomCell);
		m_onclickMoreBtn.Add = OnMoreBtnClick;
		m_buttonItemDict = new Dictionary<int, GameObject>();
	}

	public void BuildButtons(List<PageMainMenu.ButtonItem> buttonList, bool showMoreButton)
	{
		m_activeMoreBtn.Value = showMoreButton;
		if (showMoreButton)
		{
			buttonList.Sort((PageMainMenu.ButtonItem a, PageMainMenu.ButtonItem b) =>
			{
				int order = b.m_order;
				return order.CompareTo(a.m_order);
			});
			if (buttonList.Count % 2 == 1)
			{
				buttonList.Add(new PageMainMenu.ButtonItem(0, open: true, showButton: true, 0));
			}
			buttonList.Insert(buttonList.Count / 2, new PageMainMenu.ButtonItem(-1, open: true, showButton: true, 0));
			m_buttonItemList = buttonList;
			m_listBottom.Count = m_buttonItemList.Count;
		}
		else
		{
			buttonList.Sort((PageMainMenu.ButtonItem a, PageMainMenu.ButtonItem b) =>
			{
				int order = b.m_order;
				return order.CompareTo(a.m_order);
			});
			m_buttonItemList = buttonList;
			m_listBottom.Count = Mathf.Min(m_buttonItemList.Count, 9);
		}
	}

	public GameObject GetBtnGoById(int id)
	{
		GameObject value = null;
		m_buttonItemDict.TryGetValue(id, out value);
		return value;
	}

	public override void OnShow()
	{
		base.OnShow();
		bool value = false;
		AzurWorld.RedDotMgr.RefreshRedDot("1001");
		if (!m_activeMoreBtn.Value)
		{
			return;
		}
		foreach (KeyValuePair<int, TDMainBottomButtons> item in TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance())
		{
			TDMainBottomButtons value2 = item.Value;
			if (value2.extendOrder == 0)
			{
				continue;
			}
			int id = value2.id;
			if (!AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(id))
			{
				continue;
			}
			if (id == 172)
			{
				if (AzurWorld.RedDotMgr.GetRedDotState("1001"))
				{
					value = true;
					break;
				}
				continue;
			}
			if (CellMainMenuButton.m_systemId2RedDotDic.TryGetValue(id, out var value3) && LuaShitManager.L_ReddotManager.DoFunc<string, bool>("getRedDotState", value3))
			{
				value = true;
				break;
			}
			if (CellMainMenuButton.m_systemId2CppRedDotDic.TryGetValue(id, out var value4) && AzurWorld.RedDotMgr.GetRedDotState(value4))
			{
				value = true;
				break;
			}
		}
		m_activeMoreBtnRedDot.Value = value;
	}

	public override void OnClose()
	{
		m_buttonItemDict.Clear();
		base.OnClose();
	}

	private void OnMoreBtnClick()
	{
		if (parent is PageMainMenu pageMainMenu)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_MainMenu_Overflow_Open");
			pageMainMenu.ChangeExpandState(expand: true);
		}
	}

	private void OnMainMenuBottomCell(GameObject go, int index, bool isAnim, CellMainMenuButton cell)
	{
		m_buttonItemDict.set_Item(m_buttonItemList.get_Item(index).m_systemId, go);
		cell.Refresh(m_buttonItemList.get_Item(index).m_systemId, m_buttonItemList.get_Item(index).m_open, m_buttonItemList.get_Item(index).m_showButton);
	}

	private void OnDeleteMainMenuBottomCell(GameObject go, int index, bool isAnim, CellMainMenuButton cell)
	{
		m_buttonItemDict.Remove(cell.m_systemId);
	}
}
