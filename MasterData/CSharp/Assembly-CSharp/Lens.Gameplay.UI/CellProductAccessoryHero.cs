using System;
using Azur.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellProductAccessoryHero : UIModule
{
	protected const string ACTIVE_LOCK = "active_lock";

	protected const string ACTIVE_TAG = "active_tag";

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeTag;

	protected const string CELL_ICON_UNIT_TRAN = "cellIconUnitTran";

	protected RectTransform m_cellIconUnitTran;

	private CellIconUnit m_cellIconUnit;

	private int m_heroId;

	private Action<int> m_clickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellIconUnitTran = bind.GetComponent<RectTransform>("cellIconUnitTran");
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeTag = new GameObjectBinderWrapBool("active_tag", bind);
	}

	public override void Created()
	{
		m_cellIconUnit = AddModule<CellIconUnit, GameObject>(this, m_cellIconUnitTran.gameObject);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_clickCallback = null;
	}

	public void SetClickCallback(Action<int> callback)
	{
		m_clickCallback = callback;
	}

	public void SetCellData(int heroId, LuaTable data, bool isSelected = false, bool isLock = false, ulong heroGuid = 0uL)
	{
		m_heroId = heroId;
		Action<LuaTable> value = OnClick_select;
		data.Set("callback", value);
		m_cellIconUnit.SetHeroDataContent(heroGuid, data);
		m_cellIconUnit.ManulBindData(heroGuid);
		m_cellIconUnit.SetSelectedShow(isSelected);
		SetLockState(isLock);
	}

	private void OnClick_select(LuaTable heroCell)
	{
		if (m_clickCallback != null && m_heroId > 0)
		{
			m_clickCallback(m_heroId);
		}
	}

	public void SetLockState(bool isLock)
	{
		m_activeLock.Value = isLock;
	}

	public void SetSelected(bool isSelected)
	{
		if (m_cellIconUnit != null)
		{
			m_cellIconUnit.SetSelectedShow(isSelected);
		}
	}

	public void SetTagShow(bool isShow)
	{
		m_activeTag.Value = isShow;
	}

	public int GetHeroId()
	{
		return m_heroId;
	}
}
