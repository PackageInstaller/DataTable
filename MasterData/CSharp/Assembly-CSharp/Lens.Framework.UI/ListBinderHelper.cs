using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Framework.UI;

public class ListBinderHelper<TC, TD> : UIComponent, IListBinderHelper where TC : IListCell<TD>
{
	protected List<TD> p_dataList;

	public int count => p_dataList.Count;

	IListBinderHelper IListBinderHelper.next { get; set; }

	public virtual bool TryGetCell(int index, out TC cell)
	{
		cell = default;
		return false;
	}

	public ListBinderHelper(UIEntity parent)
	{
		base.parent = parent;
		p_dataList = new List<TD>();
		parent.EnsureComponents();
		if (parent.components.TryGetValue(typeof(IListBinderHelper), out var value))
		{
			ListBinderHelperLinked.Register(value as IListBinderHelper, this);
		}
		else
		{
			parent.components.Add(typeof(IListBinderHelper), this);
		}
	}

	public TD GetData(int index)
	{
		if (TryGetCell(index, out var cell))
		{
			return cell.data;
		}
		return p_dataList.get_Item(index);
	}

	public void SetData(int index, in TD data)
	{
		p_dataList.set_Item(index, data);
		if (TryGetCell(index, out var cell))
		{
			TD data2 = data;
			cell.Refresh(data2);
		}
	}

	public virtual void Insert(int index, in TD data)
	{
		p_dataList.Insert(index, data);
		Reload();
	}

	public virtual void RemoveAt(int index)
	{
		p_dataList.RemoveAt(index);
		Reload();
	}

	public void ClearAll()
	{
		p_dataList.Clear();
		Reload();
	}

	public void Refresh(in IList<TD> dataList)
	{
		ClearAll();
		if (p_dataList.Capacity < dataList.Count)
		{
			p_dataList.Capacity = dataList.Count;
		}
		foreach (TD data in dataList)
		{
			p_dataList.Add(data);
		}
		Reload();
	}

	public void ReplacementRefresh(List<TD> dataList)
	{
		ClearAll();
		p_dataList = dataList;
		Reload();
	}

	protected virtual void Reload()
	{
	}

	public virtual void OnDestroy()
	{
	}

	public sealed override void OnReset()
	{
		ListBinderHelperLinked.DestroyList(this);
	}
}
