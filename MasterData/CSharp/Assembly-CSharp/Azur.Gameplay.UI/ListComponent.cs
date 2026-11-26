using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ListComponent<T> : UIComponent, IEnumerable<T>, IEnumerable, IBevSystem, IUISystem where T : UIEntity
{
	private Dictionary<GameObject, T> m_table = new Dictionary<GameObject, T>();

	private List<T> m_queryList = new List<T>();

	public EUIStatus status { get; set; }

	public bool bOpen { get; set; }

	public bool bShow { get; set; }

	public int Count => m_queryList.Count;

	public T Spawn(GameObject go)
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
		m_queryList.Add(value);
		return value;
	}

	public void Despawn(int index)
	{
		if (index < 0 || index >= m_queryList.Count)
		{
			return;
		}
		T val = m_queryList.get_Item(index);
		m_queryList.RemoveAt(index);
		foreach (KeyValuePair<GameObject, T> item in m_table)
		{
			if (item.Value == val)
			{
				UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.Hide);
				UIEntityRegistry.RunBevSystem(item.Value, EUIStatus.Closed);
				UIEntityRegistry.ReleaseAndRemoveEntity(item.Value);
				Object.Destroy(item.Key);
				m_table.Remove(item.Key);
				break;
			}
		}
	}

	public T GetCellAt(int index)
	{
		if (index < 0 || index >= m_queryList.Count)
		{
			return null;
		}
		return m_queryList.get_Item(index);
	}

	public T GetCellByObject(GameObject go)
	{
		if (m_table.TryGetValue(go, out var value))
		{
			return value;
		}
		return null;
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
		m_queryList.Clear();
	}

	public override void OnReset()
	{
		Clear();
	}

	public IEnumerator<T> GetEnumerator()
	{
		foreach (T query in m_queryList)
		{
			yield return query;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
