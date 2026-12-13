using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EquipSeparatorDataContainerBase : IEquipSeparatorDataContainerBase
{
	private EquipSeparatorDataSectionBase _0024epb;

	public virtual void _0024jZd(EquipSeparatorDataSectionBase _1)
	{
		_0024epb = _1;
	}

	public IEnumerable<EquipSeparatorEntityInfo> _0024Qre()
	{
		return _0024epb._0024cQc();
	}

	public EquipSeparatorEntityInfo _0024rre(EquipSeparatorType _1)
	{
		return _0024epb._0024BQc(_1);
	}

	public bool _0024Rre(EquipSeparatorEntityInfo _1)
	{
		if (_0024epb._0024BQc(_1.ESType) != null)
		{
			return false;
		}
		_0024epb._0024AQc(_1);
		return true;
	}

	public void _0024sre(EquipSeparatorType _1)
	{
		_0024epb._0024bQc(_1);
	}

	public void _0024Sre(EquipSeparatorEntityInfo _1)
	{
		_0024epb._0024CQc(_1);
	}
}
