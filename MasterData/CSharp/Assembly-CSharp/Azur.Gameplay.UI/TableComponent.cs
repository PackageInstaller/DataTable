using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class TableComponent<T> : UIComponent, IEnumerable<T>, IEnumerable, IBevSystem, IUISystem where T : UIEntity
{
	private Dictionary<GameObject, T> m_table = new Dictionary<GameObject, T>();

	private Dictionary<int, T> m_queryTable = new Dictionary<int, T>();

	public EUIStatus status { get; set; }

	public bool bOpen { get; set; }

	public bool bShow { get; set; }

	public T Spawn(GameObject go, int index = -1)
	{
		if (!m_table.TryGetValue(go, out var value))
		{
			value = UIEntityRegistry.CreateAndAddEntity<T, GameObject>(go, parent);
			m_table.Add(go, value);
			if (parent is IBevSystem { status: not EUIStatus.None, status: not EUIStatus.PreOpen, status: not EUIStatus.Opened } bevSystem)
			{
				if (bevSystem.status == EUIStatus.Showed)
				{
					UIEntityRegistry.RunBevSystem(value, EUIStatus.Opened);
				}
				else
				{
					UIEntityRegistry.RunBevSystem(value, EUIStatus.Opened);
					UIEntityRegistry.RunBevSystem(value, EUIStatus.Showed);
				}
			}
		}
		m_queryTable.set_Item(index, value);
		return value;
	}

	public void Despawn(int index)
	{
		if (!m_queryTable.TryGetValue(index, out var value))
		{
			return;
		}
		m_queryTable.Remove(index);
		foreach (KeyValuePair<GameObject, T> item in m_table)
		{
			if (item.Value == value)
			{
				UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.Hide);
				UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.Closed);
				UIEntityRegistry.ReleaseAndRemoveEntity(item.Value);
				m_table.Remove(item.Key);
				break;
			}
		}
	}

	public T GetCellByIndex(int index)
	{
		return m_queryTable.get_Item(index);
	}

	public T GetCellByObject(GameObject go)
	{
		return m_table.get_Item(go);
	}

	public bool TryGetCell(int index, out T cell)
	{
		return m_queryTable.TryGetValue(index, out cell);
	}

	public int IndexOf(T item)
	{
		foreach (KeyValuePair<int, T> item2 in m_queryTable)
		{
			if (item2.Value == item)
			{
				return item2.Key;
			}
		}
		return -1;
	}

	public Dictionary<GameObject, T> GetCells()
	{
		return m_table;
	}

	public virtual void OnPreOpen()
	{
		foreach (KeyValuePair<GameObject, T> item in m_table)
		{
			UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.PreOpen);
		}
	}

	public virtual void OnOpen()
	{
		foreach (KeyValuePair<GameObject, T> item in m_table)
		{
			UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.Opened);
		}
		if (parent == null)
		{
			Debug.LogError("应使用 AddComponent 添加 TableComponent");
		}
	}

	public virtual void OnShow()
	{
		foreach (KeyValuePair<GameObject, T> item in m_table)
		{
			UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.Showed);
		}
	}

	public virtual void OnHide()
	{
		foreach (KeyValuePair<GameObject, T> item in m_table)
		{
			UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.Hide);
		}
	}

	public virtual void OnClose()
	{
		foreach (KeyValuePair<GameObject, T> item in m_table)
		{
			UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.Closed);
		}
	}

	public virtual void OnTopChange()
	{
	}

	public void Clear()
	{
		foreach (KeyValuePair<GameObject, T> item in m_table)
		{
			UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.Hide);
			UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.Closed);
			UIEntityRegistry.ReleaseAndRemoveEntity(item.Value);
		}
		m_table.Clear();
		m_queryTable.Clear();
	}

	public override void OnReset()
	{
		Clear();
	}

	public int Count()
	{
		return m_queryTable.Count;
	}

	public Dictionary<int, T>.ValueCollection.Enumerator GetEnumerator()
	{
		return m_queryTable.Values.GetEnumerator();
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
