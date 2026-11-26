using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Framework.UI;

public class LListBinderHelper<TC, TD> : ListBinderHelper<TC, TD> where TC : UIModule, IListCell<TD>
{
	protected readonly TableComponent<TC> p_table;

	protected readonly LList p_list;

	private readonly UIEntity p_parent;

	private readonly int p_multiKey;

	private readonly bool p_multiComponentRegistered;

	public LListBinderHelper(UIEntity parent, LList list)
		: base(parent)
	{
		p_parent = parent;
		p_multiKey = 0;
		p_multiComponentRegistered = false;
		if (parent != null && list != null)
		{
			p_multiKey = list.GetInstanceID();
			p_table = parent.AddComponentMulti<TableComponent<TC>>(p_multiKey);
			p_multiComponentRegistered = true;
		}
		else
		{
			p_table = null;
		}
		p_list = list;
		if (p_list != null)
		{
			list.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(list.onAddHandler, new Action<GameObject, int, bool>(OnAddToList));
			list.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(list.onDeleteHandler, new Action<GameObject, int, bool>(OnRemoveFromList));
		}
	}

	public override void OnDestroy()
	{
		if (p_list != null)
		{
			LList lList = p_list;
			lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddToList));
			LList lList2 = p_list;
			lList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList2.onDeleteHandler, new Action<GameObject, int, bool>(OnRemoveFromList));
		}
		if (p_table != null && p_multiComponentRegistered)
		{
			p_parent?.RemoveComponentMulti<TableComponent<TC>>(p_multiKey);
		}
	}

	private void OnAddToList(GameObject obj, int id, bool isAnim)
	{
		TC val = p_table.Spawn(obj, obj.GetInstanceID());
		val.parent = p_table.parent;
		val.Refresh(p_dataList.get_Item(id));
		p_list.SetTableComponent(bAdd: true, id, val);
	}

	private void OnRemoveFromList(GameObject obj, int id, bool isAnim)
	{
		p_table.GetCellByObject(obj).Clear();
		p_list.SetTableComponent(bAdd: false, id);
		p_table.Despawn(obj.GetInstanceID());
	}

	public sealed override bool TryGetCell(int index, out TC cell)
	{
		cell = p_list.GetCSharpItemById(index) as TC;
		return cell != null;
	}

	public override void Insert(int index, in TD data)
	{
		for (int i = 0; i < count; i++)
		{
			if (TryGetCell(i, out var cell))
			{
				p_dataList.set_Item(i, cell.data);
			}
		}
		p_dataList.Insert(index, data);
		p_list.totalCount = p_dataList.Count;
		p_list.ReloadData();
	}

	public override void RemoveAt(int index)
	{
		for (int i = 0; i < count; i++)
		{
			if (TryGetCell(i, out var cell))
			{
				p_dataList.set_Item(i, cell.data);
			}
		}
		p_dataList.RemoveAt(index);
		p_list.totalCount = p_dataList.Count;
		p_list.ReloadData();
	}

	protected override void Reload()
	{
		p_list.totalCount = count;
		p_list.ReloadData();
	}
}
