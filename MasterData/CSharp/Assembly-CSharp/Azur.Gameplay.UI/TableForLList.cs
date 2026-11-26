using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class TableForLList<TItem, TOptions> where TItem : class, ILListItem<TOptions>, IUIEntity
{
	private Dictionary<GameObject, TItem> m_Table = new Dictionary<GameObject, TItem>();

	private List<TItem> m_ItemList = new List<TItem>();

	public IUIEntity uiEntity { get; private set; }

	public LList list { get; private set; }

	public List<TOptions> optionsList { get; private set; } = new List<TOptions>();

	public void Init(UIEntity uiEntity, LList list)
	{
		this.list = list;
		this.uiEntity = uiEntity;
		list.onAddHandler = OnListAddCell;
		list.onDeleteHandler = OnListRemoveCell;
	}

	public void ReloadData()
	{
		list.totalCount = optionsList.Count;
		list.ReloadData();
	}

	public void MoveItemToLast(GameObject go, int fromIndex)
	{
		TItem val = m_ItemList.get_Item(fromIndex);
		m_ItemList.RemoveAt(fromIndex);
		m_ItemList.Add(val);
		go.transform.SetAsLastSibling();
		TOptions options = optionsList.get_Item(fromIndex);
		val.OnAddToLList(options);
	}

	private void OnListAddCell(GameObject go, int index, bool isAnim)
	{
		TItem val = Spawn(go);
		TOptions options = optionsList.get_Item(index);
		val.OnAddToLList(options);
	}

	private void OnListRemoveCell(GameObject go, int index, bool isAnim)
	{
		Despawn(go).OnRemoveFromLList();
	}

	private TItem Spawn(GameObject go)
	{
		if (m_Table.TryGetValue(go, out var value))
		{
			return value;
		}
		value = UIEntityRegistry.CreateAndAddEntity<TItem, GameObject>(go, uiEntity);
		m_Table.set_Item(go, value);
		m_ItemList.Add(value);
		return value;
	}

	private TItem Despawn(GameObject go)
	{
		if (m_Table.TryGetValue(go, out var value))
		{
			m_Table.Remove(go);
			UIEntityRegistry.ReleaseAndRemoveEntity(value);
			m_ItemList.Remove(value);
		}
		return value;
	}

	public IEnumerable<TItem> GetItems()
	{
		return m_ItemList;
	}

	public TItem GetItemByObject(GameObject go)
	{
		m_Table.TryGetValue(go, out var value);
		return value;
	}
}
