using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EquipSeparatorDataContainerBase : IEquipSeparatorDataContainerBase
{
	private EquipSeparatorDataSectionBase _0024Asb;

	public virtual void _0024GED(EquipSeparatorDataSectionBase _1)
	{
		_0024Asb = _1;
	}

	public IEnumerable<EquipSeparatorEntityInfo> _0024KXe()
	{
		return _0024Asb._0024xUc();
	}

	public EquipSeparatorEntityInfo _0024lXe(EquipSeparatorType _1)
	{
		return _0024Asb._0024WUc(_1);
	}

	public bool _0024LXe(EquipSeparatorEntityInfo _1)
	{
		if (_0024Asb._0024WUc(_1.ESType) != null)
		{
			return false;
		}
		_0024Asb._0024VUc(_1);
		return true;
	}

	public void _0024mXe(EquipSeparatorType _1)
	{
		_0024Asb._0024wUc(_1);
	}

	public void _0024MXe(EquipSeparatorEntityInfo _1)
	{
		_0024Asb._0024XUc(_1);
	}
}
