using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Framework.UI;

public class UIEntityPrefabPool<T> where T : UIEntity
{
	private GOPrefabPool goPool;

	private TableComponent<T> m_uiModuleTable;

	private int m_Index;

	public UIEntityPrefabPool(UIEntity parent, GameObject prefab, Transform defaultTrans = null, PoolSetting setting = default(PoolSetting))
	{
		goPool = new GOPrefabPool(prefab, defaultTrans, setting);
		m_uiModuleTable = parent.AddComponent<TableComponent<T>>();
		m_Index = 0;
	}

	public T Get()
	{
		GameObject gameObject = goPool.Get();
		if (gameObject == null)
		{
			return null;
		}
		return m_uiModuleTable.Spawn(gameObject, m_Index++);
	}

	public void Release(GameObject go)
	{
		goPool.Recycle(go);
		m_uiModuleTable.Despawn(m_uiModuleTable.IndexOf(m_uiModuleTable.GetCellByObject(go)));
	}

	public bool TryRelease(GameObject go)
	{
		if (go == null || !m_uiModuleTable.GetCells().ContainsKey(go))
		{
			return false;
		}
		Release(go);
		return true;
	}

	public void Clear()
	{
		goPool.ReleaseAll();
		m_uiModuleTable.Clear();
	}
}
