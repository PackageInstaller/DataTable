using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceDecomposeItem : UIModule
{
	protected const string ACTIVE_WAIT_DECOMPOSE = "active_wait_decompose";

	protected GameObjectBinderWrapBool m_activeWaitDecompose;

	protected const string TRAN_ITEM = "tran_item";

	protected RectTransform m_tranItem;

	private CellBasicItem m_cellItem;

	private CellBasicItemParams m_cellItemParams;

	private SoulEssenceDecomposeData m_data;

	private int m_index;

	private Action<int> m_onSelect;

	public SoulEssenceDecomposeData Data => m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranItem = bind.GetComponent<RectTransform>("tran_item");
		m_activeWaitDecompose = new GameObjectBinderWrapBool("active_wait_decompose", bind);
	}

	public override void Created()
	{
		m_cellItem = AddModule<CellBasicItem, GameObject>(this, m_tranItem.gameObject);
		AzurWorld.SoulEssenceMgr.RegisterEvent(EBagEvent.SoulEssenceDecomposeAllSelect, _OnAllSelect);
	}

	public override void OnClose()
	{
		AzurWorld.SoulEssenceMgr.UnregisterEvent(EBagEvent.SoulEssenceDecomposeAllSelect, _OnAllSelect);
		if (m_cellItemParams != null)
		{
			ClassManager.Free(m_cellItemParams);
		}
		base.OnClose();
	}

	public void SetData(SoulEssenceDecomposeData data, int index, Action<int> onSelect)
	{
		if (data != null)
		{
			m_data = data;
			m_index = index;
			m_onSelect = onSelect;
			if (m_cellItemParams == null)
			{
				m_cellItemParams = ClassManager.Get<CellBasicItemParams>();
			}
			m_cellItemParams.OnReset();
			m_cellItemParams.index = index;
			m_cellItemParams.itemType = data.itemType;
			m_cellItemParams.itemId = data.itemId;
			m_cellItemParams.guid = (ulong)data.guid;
			m_cellItemParams.noTip = true;
			m_cellItemParams.noReddot = true;
			m_cellItemParams.callback = _OnClick;
			m_cellItemParams.selectCallback = OnCellSelect;
			m_cellItemParams.deselectCallback = OnCellDeselect;
			m_cellItem.SetDataContent(m_cellItemParams, m_index);
			RefreshSelectStatus();
		}
	}

	private void OnCellSelect()
	{
		m_data?.OnCellSelectCallback?.Invoke(this);
	}

	private void OnCellDeselect()
	{
		m_data?.OnCellDeselectCallback?.Invoke(this);
	}

	public void RefreshSelectStatus()
	{
		if (!m_data.bLock)
		{
			m_activeWaitDecompose.Value = m_data.waitDecompose;
			m_cellItem.setSel(m_data.waitDecompose || m_data.bSelected);
		}
		else
		{
			m_activeWaitDecompose.Value = false;
			m_cellItem.setSel(m_data.bSelected);
		}
	}

	private void _OnClick(CellBasicItemParams param)
	{
		m_onSelect?.Invoke(m_index);
	}

	private void _OnAllSelect(EBagEvent eType, VarList varList)
	{
		RefreshSelectStatus();
	}
}
