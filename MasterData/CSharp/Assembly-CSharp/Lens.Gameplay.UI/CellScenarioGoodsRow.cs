using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScenarioGoodsRow : UIModule
{
	protected const string LIST_GOODS = "list_goods";

	protected LListBinderModuleWrap<CellScenarioGoodsCommon> m_listGoods;

	protected const string GRID_ANIM = "grid_anim";

	protected LGridAnim m_gridAnim;

	private List<GrowUpGoodInfo> m_goodsList;

	private string m_currencyIcon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listGoods = new LListBinderModuleWrap<CellScenarioGoodsCommon>("list_goods", bind, this);
		m_gridAnim = bind.GetComponent<LGridAnim>("grid_anim");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listGoods.Dispose();
	}

	public override void Created()
	{
		m_listGoods.SetOnAddAction(OnCellGoodsAdd);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_listGoods.SetOnAddAction(null);
	}

	public void SetData(List<GrowUpGoodInfo> goodsList, string currencyIcon, bool playAnim = true)
	{
		m_goodsList = goodsList;
		m_currencyIcon = currencyIcon;
		m_listGoods.Count = ((m_goodsList != null) ? m_goodsList.Count : 0);
		if (playAnim)
		{
			PlayGridShowAnim();
		}
		else
		{
			SnapGridAnimCellsToShow();
		}
	}

	private void SnapGridAnimCellsToShow()
	{
		ForEachActiveGridAnimCell((LGridAnimCell cell) =>
		{
			cell.SetStatus(show: true);
		});
	}

	private void PlayGridShowAnim()
	{
		if (m_gridAnim == null)
		{
			return;
		}
		float delay = m_gridAnim.globalDelay;
		float step = m_gridAnim.cellDelay;
		ForEachActiveGridAnimCell((LGridAnimCell cell) =>
		{
			if (!string.IsNullOrEmpty(m_gridAnim.showAnim))
			{
				cell.ShowAnim = m_gridAnim.showAnim;
			}
			if (!string.IsNullOrEmpty(m_gridAnim.hideAnim))
			{
				cell.HideAnim = m_gridAnim.hideAnim;
			}
			cell.SetStatus(show: false);
			cell.PlayAnim(delay, show: true);
			delay += step;
		});
	}

	private void ForEachActiveGridAnimCell(Action<LGridAnimCell> action)
	{
		if (m_gridAnim == null || action == null)
		{
			return;
		}
		LGridAnimCell[] componentsInChildren = m_gridAnim.GetComponentsInChildren<LGridAnimCell>(includeInactive: true);
		foreach (LGridAnimCell lGridAnimCell in componentsInChildren)
		{
			if (!(lGridAnimCell == null) && lGridAnimCell.enabled && lGridAnimCell.gameObject.activeInHierarchy)
			{
				action(lGridAnimCell);
			}
		}
	}

	private void OnCellGoodsAdd(GameObject go, int index, bool isAnim, CellScenarioGoodsCommon cell)
	{
		if (cell != null && m_goodsList != null && index >= 0 && index < m_goodsList.Count)
		{
			cell.SetData(m_goodsList.get_Item(index), m_currencyIcon);
		}
	}
}
