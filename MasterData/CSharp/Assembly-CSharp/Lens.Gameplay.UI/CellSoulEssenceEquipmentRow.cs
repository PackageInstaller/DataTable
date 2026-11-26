using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceEquipmentRow : UIModule
{
	protected const string LIST_RECOMMEND = "list_recommend";

	protected LListBinderModuleWrap<CellBasicItem> m_listRecommend;

	private List<CellBasicItemParams> m_soulessenceData;

	private readonly List<CellBasicItemParams> m_rowData = new List<CellBasicItemParams>(4);

	private Action<CellBasicItemParams, CellBasicItem> m_onSelectItemAction;

	private int m_curSelectGuid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listRecommend = new LListBinderModuleWrap<CellBasicItem>("list_recommend", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRecommend.Dispose();
	}

	public override void Created()
	{
		m_listRecommend.SetOnAddAction(_OnCellAdd);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_listRecommend.SetOnAddAction(null);
	}

	public void SetData(List<CellBasicItemParams> soulessenceData, Action<CellBasicItemParams, CellBasicItem> onSelectItemAction, int curSelectGuid)
	{
		m_soulessenceData = soulessenceData;
		m_curSelectGuid = curSelectGuid;
		m_onSelectItemAction = onSelectItemAction;
		m_listRecommend.Count = soulessenceData.Count;
	}

	public void SetDataRange(List<CellBasicItemParams> source, int start, int count, Action<CellBasicItemParams, CellBasicItem> onSelectItemAction, int curSelectGuid)
	{
		m_rowData.Clear();
		start = Math.Max(0, start);
		int num = ((start < source.Count) ? (start + Math.Min(source.Count - start, Math.Max(0, count))) : start);
		for (int i = start; i < num; i++)
		{
			m_rowData.Add(source.get_Item(i));
		}
		SetData(m_rowData, onSelectItemAction, curSelectGuid);
	}

	public void RelaodData(int curSelectGuid)
	{
		m_curSelectGuid = curSelectGuid;
		m_listRecommend.Count = m_soulessenceData.Count;
	}

	private void _OnSelectItem(CellBasicItemParams item, CellBasicItem cell)
	{
		m_onSelectItemAction?.Invoke(item, cell);
	}

	private void _OnCellAdd(GameObject go, int index, bool isAnim, CellBasicItem cell)
	{
		if (cell != null && index >= 0 && index < m_soulessenceData.Count)
		{
			m_soulessenceData.get_Item(index).callback = (CellBasicItemParams param) =>
			{
				_OnSelectItem(param, cell);
			};
			m_soulessenceData.get_Item(index).bSel = (int)m_soulessenceData.get_Item(index).guid == m_curSelectGuid;
			cell.SetDataContent(m_soulessenceData.get_Item(index), index);
			if (m_soulessenceData.get_Item(index).bSel)
			{
				m_onSelectItemAction?.Invoke(m_soulessenceData.get_Item(index), cell);
			}
		}
	}

	public CellBasicItem GetListCell(int index)
	{
		return (m_listRecommend.bindData.obj as LList)?.GetCSharpItemById(index) as CellBasicItem;
	}
}
