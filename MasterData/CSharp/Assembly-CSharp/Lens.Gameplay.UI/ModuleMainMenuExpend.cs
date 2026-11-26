using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleMainMenuExpend : UIModule
{
	protected const string LIST_BOTTOM = "list_bottom";

	protected const string ONCLICK_CLOSE_BTN = "onclick_close_btn";

	protected const string ONCLICK_BACK_BTN = "onclick_back_btn";

	protected const string ACTIVE_BTN_RETURN = "active_btn_return";

	protected LListBinderModuleWrap<CellMainMenuButton> m_listBottom;

	protected LButtonBinderWrap<UnityAction> m_onclickCloseBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickBackBtn;

	protected GameObjectBinderWrapBool m_activeBtnReturn;

	protected const string GRID_ANIM = "grid_anim";

	protected LGridAnim m_gridAnim;

	public List<PageMainMenu.ButtonItem> m_buttonItemList = new List<PageMainMenu.ButtonItem>();

	private Dictionary<int, GameObject> m_buttonItemDict = new Dictionary<int, GameObject>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridAnim = bind.GetComponent<LGridAnim>("grid_anim");
		m_listBottom = new LListBinderModuleWrap<CellMainMenuButton>("list_bottom", bind, this);
		m_onclickCloseBtn = new LButtonBinderWrap<UnityAction>("onclick_close_btn", bind);
		m_onclickBackBtn = new LButtonBinderWrap<UnityAction>("onclick_back_btn", bind);
		m_activeBtnReturn = new GameObjectBinderWrapBool("active_btn_return", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBottom.Dispose();
	}

	public override void Created()
	{
		m_listBottom.SetOnAddAction(OnMainMenuBottomCell);
		m_listBottom.SetOnDeleteAction(OnDeleteMainMenuBottomCell);
		m_onclickCloseBtn.Add = OnCloseBtnClick;
		m_onclickBackBtn.Add = OnCloseBtnClick;
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		RefreshReturnBtnVisible();
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		m_buttonItemDict.Clear();
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshReturnBtnVisible();
		AzurWorld.RedDotMgr.RefreshRedDot("1001");
	}

	public void BuildButtons(List<PageMainMenu.ButtonItem> buttonList, bool playAnim = false)
	{
		buttonList.Sort((PageMainMenu.ButtonItem a, PageMainMenu.ButtonItem b) =>
		{
			int order = b.m_order;
			return order.CompareTo(a.m_order);
		});
		m_buttonItemList = buttonList;
		m_listBottom.Count = m_buttonItemList.Count;
		if (m_listBottom.bindData.obj is LList { transform: RectTransform transform })
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(transform);
		}
		RefreshGridAnim(playAnim);
	}

	private void RefreshGridAnim(bool playAnim)
	{
		if (m_gridAnim == null)
		{
			return;
		}
		List<LGridAnimCell> cellList = m_gridAnim.CellList;
		float num = m_gridAnim.globalDelay;
		for (int i = 0; i < cellList.Count; i++)
		{
			LGridAnimCell lGridAnimCell = cellList.get_Item(i);
			lGridAnimCell.SetStatus(!playAnim);
			if (playAnim)
			{
				lGridAnimCell.PlayAnim(num, show: true);
				num += m_gridAnim.cellDelay;
			}
		}
	}

	public GameObject GetBtnGoById(int id)
	{
		GameObject value = null;
		m_buttonItemDict.TryGetValue(id, out value);
		return value;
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

	private void OnCloseBtnClick()
	{
		if (parent is PageMainMenu pageMainMenu)
		{
			pageMainMenu.ChangeExpandState(expand: false);
			GameAudioManager.PlaySound("Play_SFX_System_UI_MainMenu_Overflow_Close");
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshReturnBtnVisible();
	}

	private void RefreshReturnBtnVisible()
	{
		m_activeBtnReturn.Value = !InputManager.IsEnableGamePad;
	}
}
