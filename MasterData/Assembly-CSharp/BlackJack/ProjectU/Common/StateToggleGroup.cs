using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class StateToggleGroup
{
	public bool canClickSame;

	private List<ToggleStateBtnUIController> _0024mzA = new List<ToggleStateBtnUIController>();

	private ToggleStateBtnUIController _0024MzA;

	public Action<ToggleStateBtnUIController> actionOnSelectionChanged;

	public void _0024NSb(ToggleStateBtnUIController _1)
	{
		_0024OSb(_1);
	}

	public void _0024oSb(int _1, bool _1 = false, bool _1 = true)
	{
		ToggleStateBtnUIController valueSafely = _0024mzA.GetValueSafely(_1);
		if (!(valueSafely == null))
		{
			_0024OSb(valueSafely, _1, _1);
		}
	}

	public void _0024OSb(ToggleStateBtnUIController _1, bool _1 = false, bool _1 = true)
	{
		if (!(_1 == _0024MzA) || canClickSame || _1)
		{
			_0024MzA = _1;
			_0024PSb();
			if ((actionOnSelectionChanged != null) & _1)
			{
				actionOnSelectionChanged(_1);
			}
		}
	}

	public void _0024pSb(ToggleStateBtnUIController _1)
	{
		_0024MzA = _1;
	}

	private void _0024PSb()
	{
		foreach (ToggleStateBtnUIController item in _0024mzA)
		{
			if (item.gameObject.activeSelf)
			{
				item._0024RSb(item == _0024MzA);
			}
		}
	}

	public void _0024qSb(ToggleStateBtnUIController _1)
	{
		_1._0024rSb(this);
		_1._0024QSb();
		_0024mzA.Add(_1);
	}
}
