using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

public struct LGridViewBinderModuleWrap<T> where T : UIEntity
{
	public BindDataComponent.BindData bindData;

	private TableComponent<T> m_uiModuleTable;

	private UIEntity m_parent;

	private int m_multiKey;

	private bool m_multiComponentRegistered;

	private UnityAction<GameObject, int, bool, T> m_onAdd;

	private UnityAction<GameObject, int, bool, T> m_onDelete;

	private bool m_deleteHandlerRegistered;

	public TableComponent<T> ModuleTable => m_uiModuleTable;

	public int Count
	{
		get
		{
			return UIBinding.GetLinker(bindData.binderType)?.GetListCount(bindData.obj, bindData.linkId) ?? 0;
		}
		set
		{
			UIBinding.GetLinker(bindData.binderType)?.SetListCount(bindData.obj, bindData.linkId, value);
		}
	}

	public void SetOnAddAction(UnityAction<GameObject, int, bool, T> onAdd)
	{
		if (bindData.linkId == 10201)
		{
			m_onAdd = onAdd;
			UIBinding.GetLinker(bindData.binderType)?.SetListOnAddAction(bindData.obj, bindData.linkId, OnAddHandler);
			RegisterDeleteHandlerIfNeeded();
		}
	}

	public void SetOnDeleteAction(UnityAction<GameObject, int, bool, T> onDelete)
	{
		if (bindData.linkId == 10201)
		{
			m_onDelete = onDelete;
			RegisterDeleteHandlerIfNeeded();
		}
	}

	private void RegisterDeleteHandlerIfNeeded()
	{
		if (!m_deleteHandlerRegistered && m_uiModuleTable != null)
		{
			UIBinding.GetLinker(bindData.binderType)?.SetListOnDeleteAction(bindData.obj, bindData.linkId, OnDeleteHandler);
			m_deleteHandlerRegistered = true;
		}
	}

	private void OnAddHandler(GameObject go, int index, bool isReload)
	{
		if (m_uiModuleTable != null)
		{
			T val = m_uiModuleTable.Spawn(go, index);
			m_onAdd?.Invoke(go, index, isReload, val);
			UIBinding.GetLinker(bindData.binderType)?.SetListItemModule(bindData.obj, bindData.linkId, isAdd: true, index, val as UIModule);
		}
	}

	private void OnDeleteHandler(GameObject go, int index, bool isReload)
	{
		if (m_uiModuleTable != null && m_uiModuleTable.TryGetCell(index, out var cell))
		{
			m_onDelete?.Invoke(go, index, isReload, cell);
			m_uiModuleTable.Despawn(index);
			UIBinding.GetLinker(bindData.binderType)?.SetListItemModule(bindData.obj, bindData.linkId, isAdd: false, index, null);
		}
	}

	public Dictionary<GameObject, T> GetCells()
	{
		if (m_uiModuleTable != null)
		{
			return m_uiModuleTable.GetCells();
		}
		return null;
	}

	public void Dispose()
	{
		m_onAdd = null;
		m_onDelete = null;
		m_deleteHandlerRegistered = false;
		if (m_uiModuleTable != null && m_multiComponentRegistered)
		{
			m_parent?.RemoveComponentMulti<TableComponent<T>>(m_multiKey);
		}
		UIBinding.GetLinker(bindData.binderType)?.RemoveAllAction(bindData.obj);
		m_uiModuleTable = null;
		m_parent = null;
		m_multiComponentRegistered = false;
	}

	public LGridViewBinderModuleWrap(string NodeName, BindDataComponent bind, UIEntity parent)
	{
		bind.GetBinder(NodeName, out bindData);
		m_onAdd = null;
		m_onDelete = null;
		m_deleteHandlerRegistered = false;
		m_parent = parent;
		m_multiKey = 0;
		m_multiComponentRegistered = false;
		if (parent != null && bindData.obj != null)
		{
			m_multiKey = bindData.obj.GetInstanceID();
			m_uiModuleTable = parent.AddComponentMulti<TableComponent<T>>(m_multiKey);
			m_multiComponentRegistered = true;
		}
		else
		{
			m_uiModuleTable = null;
		}
	}
}
