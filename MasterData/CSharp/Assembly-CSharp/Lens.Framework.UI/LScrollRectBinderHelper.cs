using System;
using Azur.Gameplay.UI;

namespace Lens.Framework.UI;

public class LScrollRectBinderHelper<TC, TD> : ListBinderHelper<TC, TD> where TC : UIModule, IListCell<TD>
{
	protected readonly TableComponent<TC> p_table;

	protected readonly LScrollRect p_scrollRect;

	private readonly UIEntity p_parent;

	private readonly int p_multiKey;

	private readonly bool p_multiComponentRegistered;

	public LScrollRectBinderHelper(UIEntity parent, LScrollRect scrollRect)
		: base(parent)
	{
		p_parent = parent;
		p_multiKey = 0;
		p_multiComponentRegistered = false;
		if (parent != null && scrollRect != null)
		{
			p_multiKey = scrollRect.GetInstanceID();
			p_table = parent.AddComponentMulti<TableComponent<TC>>(p_multiKey);
			p_multiComponentRegistered = true;
		}
		else
		{
			p_table = null;
		}
		p_scrollRect = scrollRect;
		if (p_scrollRect != null)
		{
			LScrollRect lScrollRect = p_scrollRect;
			lScrollRect.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(lScrollRect.cellOnUseDelegate, new CellOnUseDelegate(CellOnUse));
			LScrollRect lScrollRect2 = p_scrollRect;
			lScrollRect2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(lScrollRect2.cellOnUnuseDelegate, new CellOnUnUseDelegate(CellOnUnuse));
		}
	}

	public override void OnDestroy()
	{
		if (p_scrollRect != null)
		{
			LScrollRect lScrollRect = p_scrollRect;
			lScrollRect.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(lScrollRect.cellOnUseDelegate, new CellOnUseDelegate(CellOnUse));
			LScrollRect lScrollRect2 = p_scrollRect;
			lScrollRect2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Remove(lScrollRect2.cellOnUnuseDelegate, new CellOnUnUseDelegate(CellOnUnuse));
		}
		if (p_table != null && p_multiComponentRegistered)
		{
			p_parent?.RemoveComponentMulti<TableComponent<TC>>(p_multiKey);
		}
	}

	private void CellOnUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		if (p_table.TryGetCell(cell.GetInstanceID(), out var cell2))
		{
			UIEntityRegistry.RunBevSystem(cell2, EUIStatus.Showed);
		}
		else
		{
			cell2 = p_table.Spawn(cell.gameObject, cell.GetInstanceID());
		}
		cell2.Refresh(p_dataList.get_Item(cell.id));
		p_scrollRect.SetTableComponent(bAdd: true, cell.id, cell2);
	}

	private void CellOnUnuse(LTableViewCell cell)
	{
		if (p_table.TryGetCell(cell.GetInstanceID(), out var cell2))
		{
			if (cell.id < p_dataList.Count)
			{
				p_dataList.set_Item(cell.id, cell2.data);
			}
			cell2.Clear();
			UIEntityRegistry.RunBevSystem(cell2, EUIStatus.Hide);
		}
		p_scrollRect.SetTableComponent(bAdd: false, cell.id);
	}

	public sealed override bool TryGetCell(int index, out TC cell)
	{
		cell = p_scrollRect.GetCSharpItemById(index) as TC;
		return cell != null;
	}

	public override void Insert(int index, in TD data)
	{
		p_scrollRect.ReloadData();
		p_dataList.Insert(index, data);
		p_scrollRect.totalCount = p_dataList.Count;
	}

	public override void RemoveAt(int index)
	{
		p_scrollRect.ReloadData();
		p_dataList.RemoveAt(index);
		p_scrollRect.totalCount = p_dataList.Count;
	}

	protected override void Reload()
	{
		p_scrollRect.totalCount = count;
		p_scrollRect.ReloadData();
	}
}
