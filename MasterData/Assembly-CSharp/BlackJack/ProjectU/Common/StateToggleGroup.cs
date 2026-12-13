using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class StateToggleGroup
{
	public bool canClickSame;

	private List<ToggleStateBtnUIController> _0024Hbb = new List<ToggleStateBtnUIController>();

	private ToggleStateBtnUIController _0024ibb;

	public Action<ToggleStateBtnUIController> actionOnSelectionChanged;

	public void _0024sSb(ToggleStateBtnUIController _1)
	{
		_0024tSb(_1);
	}

	public void _0024SSb(int _1, bool _1 = false, bool _1 = true)
	{
		ToggleStateBtnUIController valueSafely = _0024Hbb.GetValueSafely(_1);
		if (!(valueSafely == null))
		{
			_0024tSb(valueSafely, _1, _1);
		}
	}

	public void _0024tSb(ToggleStateBtnUIController _1, bool _1 = false, bool _1 = true)
	{
		if (!(_1 == _0024ibb) || canClickSame || _1)
		{
			_0024ibb = _1;
			_0024uSb();
			if ((actionOnSelectionChanged != null) & _1)
			{
				actionOnSelectionChanged(_1);
			}
		}
	}

	public void _0024TSb(ToggleStateBtnUIController _1)
	{
		_0024ibb = _1;
	}

	private void _0024uSb()
	{
		foreach (ToggleStateBtnUIController item in _0024Hbb)
		{
			if (item.gameObject.activeSelf)
			{
				item._0024wSb(item == _0024ibb);
			}
		}
	}

	public void _0024USb(ToggleStateBtnUIController _1)
	{
		_1._0024VSb(this);
		_1._0024vSb();
		_0024Hbb.Add(_1);
	}
}
