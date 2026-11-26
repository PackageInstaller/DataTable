using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

public class LTableViewBinderWrapTable
{
	public BindDataComponent.BindData bindData;

	private LTableView m_value;

	private UnityAction<GameObject, int, bool, string> m_onAdd;

	private Func<int, string> m_identifier;

	private bool m_isReuseIdentifierRegistered;

	public LTableView Value => m_value;

	public int Count
	{
		get
		{
			return m_value.totalCount;
		}
		set
		{
			m_value.totalCount = value;
			m_value.ReloadData();
		}
	}

	public void SetOnAddAction(UnityAction<GameObject, int, bool, string> action)
	{
		if (bindData.linkId == 10201)
		{
			m_onAdd = action;
		}
	}

	public void ReuseIdentifier(Func<int, string> action)
	{
		if (bindData.linkId != 10201)
		{
			return;
		}
		m_identifier = action;
		if (m_value != null && action != null)
		{
			if (!m_isReuseIdentifierRegistered)
			{
				LTableView value = m_value;
				value.getCellReuseIdentifierDelegate = (GetCellReuseIdentifierDelegate)Delegate.Combine(value.getCellReuseIdentifierDelegate, new GetCellReuseIdentifierDelegate(IdentifierDelegate));
				m_isReuseIdentifierRegistered = true;
			}
		}
		else if (m_value != null && m_isReuseIdentifierRegistered)
		{
			LTableView value2 = m_value;
			value2.getCellReuseIdentifierDelegate = (GetCellReuseIdentifierDelegate)Delegate.Remove(value2.getCellReuseIdentifierDelegate, new GetCellReuseIdentifierDelegate(IdentifierDelegate));
			m_isReuseIdentifierRegistered = false;
		}
	}

	public LTableViewBinderWrapTable(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_onAdd = null;
		m_identifier = null;
		m_isReuseIdentifierRegistered = false;
		LTableView lTableView = bindData.obj as LTableView;
		if (lTableView != null)
		{
			lTableView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(lTableView.cellOnUseDelegate, new CellOnUseDelegate(CellOnUseDelegate));
		}
		m_value = lTableView;
	}

	private string IdentifierDelegate(int index)
	{
		return m_identifier?.Invoke(index);
	}

	private void CellOnUseDelegate(LTableViewCell cell, bool isStart, bool isReload)
	{
		if (cell != null)
		{
			int id = cell.id;
			GameObject gameObject = cell.gameObject;
			m_onAdd?.Invoke(gameObject, id, isStart, cell.reuseIdentifier);
		}
	}

	public void Dispose()
	{
		m_onAdd = null;
		m_identifier = null;
		if (m_value != null)
		{
			LTableView value = m_value;
			value.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(value.cellOnUseDelegate, new CellOnUseDelegate(CellOnUseDelegate));
			if (m_isReuseIdentifierRegistered)
			{
				LTableView value2 = m_value;
				value2.getCellReuseIdentifierDelegate = (GetCellReuseIdentifierDelegate)Delegate.Remove(value2.getCellReuseIdentifierDelegate, new GetCellReuseIdentifierDelegate(IdentifierDelegate));
			}
		}
		m_isReuseIdentifierRegistered = false;
		m_value = null;
	}
}
