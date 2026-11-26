using System;
using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellAccessorySmeltingItem : UIModule
{
	protected const string ACTIVE_WAIT_DECOMPOSE = "active_wait_decompose";

	protected GameObjectBinderWrapBool m_activeWaitDecompose;

	protected const string ANIM_ITEM = "anim_item";

	protected const string TRAN_ITEM = "tran_item";

	protected Animation m_animItem;

	protected RectTransform m_tranItem;

	private CellBasicItem m_cellItem;

	private CellBasicItemParams m_cellItemParams;

	private ModuleItemDecompose.SelectItem m_data;

	private int m_index;

	private Action<CellAccessorySmeltingItem> m_onSelect;

	public ModuleItemDecompose.SelectItem Data => m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animItem = bind.GetComponent<Animation>("anim_item");
		m_tranItem = bind.GetComponent<RectTransform>("tran_item");
		m_activeWaitDecompose = new GameObjectBinderWrapBool("active_wait_decompose", bind);
	}

	public void PlayShowAnim()
	{
		m_animItem.Stop();
		AnimationState animationState = m_animItem.get_Item("anim_cellicon_Nget");
		if (!(animationState == null))
		{
			animationState.time = 0f;
			animationState.enabled = true;
			animationState.weight = 1f;
			m_animItem.Sample();
			m_animItem.Play("anim_cellicon_Nget");
		}
	}

	public override void Created()
	{
		m_cellItem = AddModule<CellBasicItem, GameObject>(this, m_tranItem.gameObject);
	}

	public override void OnClose()
	{
		if (m_cellItemParams != null)
		{
			m_cellItem?.SetDataContent(null, m_index);
			ClassManager.Free(m_cellItemParams);
			m_cellItemParams = null;
		}
		base.OnClose();
	}

	public void SetEmpty(int index, Action<CellAccessorySmeltingItem> onSelect)
	{
		SetData(new ModuleItemDecompose.SelectItem(), index, onSelect);
	}

	public void SetData(ModuleItemDecompose.SelectItem data, int index, Action<CellAccessorySmeltingItem> onSelect)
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
			m_cellItem.SetNumInfo($"+{data.level}");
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
		m_onSelect?.Invoke(this);
	}
}
