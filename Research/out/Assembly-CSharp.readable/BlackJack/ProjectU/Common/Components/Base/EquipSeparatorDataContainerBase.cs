using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EquipSeparatorDataContainerBase : IEquipSeparatorDataContainerBase
{
	private EquipSeparatorDataSectionBase _0024xsb;

	public virtual void _0024IFD(EquipSeparatorDataSectionBase p1)
	{
		_0024xsb = p1;
	}

	public IEnumerable<EquipSeparatorEntityInfo> _0024ZYe()
	{
		return _0024xsb._0024sVc();
	}

	public EquipSeparatorEntityInfo _0024aze(EquipSeparatorType p1)
	{
		return _0024xsb._0024RVc(p1);
	}

	public bool _0024Aze(EquipSeparatorEntityInfo p1)
	{
		if (_0024xsb._0024RVc(p1.ESType) != null)
		{
			return false;
		}
		_0024xsb._0024QVc(p1);
		return true;
	}

	public void _0024bze(EquipSeparatorType p1)
	{
		_0024xsb._0024rVc(p1);
	}

	public void _0024Bze(EquipSeparatorEntityInfo p1)
	{
		_0024xsb._0024SVc(p1);
	}
}
