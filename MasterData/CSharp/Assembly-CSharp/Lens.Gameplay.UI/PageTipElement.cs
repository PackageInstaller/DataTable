using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageTipElement")]
public class PageTipElement : Page
{
	private const string LIST_ELEMENT = "list_element";

	private const string ON_CLICK_CLOSE_PAGE = "onClick_closePage";

	private const string ON_POINTER_ENTER_CLOSE_PAGE = "onPointerEnter_closePage";

	private const string TXT_TIPS = "txt_tips";

	private LButtonBinderWrap<UnityAction> m_onClickClosePage;

	private LButtonBinderWrap<UnityAction> m_onPointerEnterClosePage;

	private LTextMeshProUGUIBinderWrap<string> m_txtTips;

	private const string HOT_AREA = "HotArea";

	private RectTransform m_hotArea;

	private LGridView m_elementGridView;

	private TableComponent<CellElement> m_cellElement;

	private IReadOnlyList<int> m_currencyElementList;

	private Vector3 Pos;

	public override void BindComponent()
	{
		base.BindComponent();
		m_hotArea = bind.GetComponent<RectTransform>("HotArea");
		m_onClickClosePage = new LButtonBinderWrap<UnityAction>("onClick_closePage", bind);
		m_onPointerEnterClosePage = new LButtonBinderWrap<UnityAction>("onPointerEnter_closePage", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_tips", bind);
	}

	public override void Created()
	{
		m_onClickClosePage.Add = OnClickClosePage;
		m_onPointerEnterClosePage.Add = OnPointerEnterClosePage;
		m_currencyElementList = TDGameExtend.listVal(TDGameTable.GetData("ELEMENT_CURRENCY_SINGLE"));
		m_elementGridView = bind.Get<LGridView>("list_element");
		m_cellElement = AddComponent<TableComponent<CellElement>>();
		LGridView elementGridView = m_elementGridView;
		elementGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(elementGridView.cellOnUseDelegate, new CellOnUseDelegate(AddCellElement));
		m_elementGridView.totalCount = m_currencyElementList.Count;
		m_elementGridView.ReloadData();
		if (options is LuaUIOptions luaUIOptions)
		{
			Pos = luaUIOptions.Get<Vector3>("pos");
		}
		string value = TDWordsTable.Get("ui_element_currency_limit_upgrade_notice_text");
		if (!string.IsNullOrEmpty(value))
		{
			m_txtTips.Value = value;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RectTransform hotArea = m_hotArea;
		RectTransform rectTransform = ((hotArea != null) ? (hotArea.parent as RectTransform) : null);
		if (rectTransform != null)
		{
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(CameraManager.uiCamera, Pos);
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, CameraManager.uiCamera, out var localPoint))
			{
				hotArea.anchoredPosition = localPoint;
				Vector3 localPosition = hotArea.localPosition + new Vector3(-150f, 90f, 0f);
				hotArea.localPosition = localPosition;
			}
			else
			{
				hotArea.position = Pos;
			}
		}
		else
		{
			m_hotArea.position = Pos;
		}
	}

	public override void OnClose()
	{
		LGridView elementGridView = m_elementGridView;
		elementGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(elementGridView.cellOnUseDelegate, new CellOnUseDelegate(AddCellElement));
		base.OnClose();
	}

	private void OnClickClosePage()
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			UIManager.Close(name);
		}
	}

	private void OnPointerEnterClosePage()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			UIManager.Close(name);
		}
	}

	public void AddCellElement(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellElement cellElement = m_cellElement.Spawn(cell.gameObject);
		cellElement.Refresh(cell.id, m_currencyElementList.get_Item(cell.id));
		if ((m_currencyElementList.Count & 1) == 0)
		{
			cellElement.HasLastElement(cell.id + 1 == m_currencyElementList.Count - 1 || cell.id + 1 == m_currencyElementList.Count);
		}
		else
		{
			cellElement.HasLastElement(cell.id + 1 == m_currencyElementList.Count);
		}
	}
}
