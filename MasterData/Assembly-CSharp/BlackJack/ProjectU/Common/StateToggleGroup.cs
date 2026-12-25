using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class StateToggleGroup
{
	public bool canClickSame;

	private List<ToggleStateBtnUIController> _0024fBb = new List<ToggleStateBtnUIController>();

	private ToggleStateBtnUIController _0024FBb;

	public Action<ToggleStateBtnUIController> actionOnSelectionChanged;

	public void _0024Ztb(ToggleStateBtnUIController p1)
	{
		_0024ATb(p1);
	}

	public void _0024aTb(int p1, bool p2 = false, bool p3 = true)
	{
		ToggleStateBtnUIController valueSafely = _0024fBb.GetValueSafely(p1);
		if (!(valueSafely == null))
		{
			_0024ATb(valueSafely, p2, p3);
		}
	}

	public void _0024ATb(ToggleStateBtnUIController p1, bool p2 = false, bool p3 = true)
	{
		if (!(p1 == _0024FBb) || canClickSame || p2)
		{
			_0024FBb = p1;
			_0024BTb();
			if ((actionOnSelectionChanged != null) & p3)
			{
				actionOnSelectionChanged(p1);
			}
		}
	}

	public void _0024bTb(ToggleStateBtnUIController p1)
	{
		_0024FBb = p1;
	}

	private void _0024BTb()
	{
		foreach (ToggleStateBtnUIController item in _0024fBb)
		{
			if (item.gameObject.activeSelf)
			{
				item._0024DTb(item == _0024FBb);
			}
		}
	}

	public void _0024cTb(ToggleStateBtnUIController p1)
	{
		p1._0024dTb(this);
		p1._0024CTb();
		_0024fBb.Add(p1);
	}
}
