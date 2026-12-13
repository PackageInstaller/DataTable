using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalBagFilter
{
	private HuanShouCrystalFilterFlag m_value;

	public HuanShouCrystalFilterFlag value => m_value;

	public void ClearAll()
	{
		m_value = (HuanShouCrystalFilterFlag)0;
	}

	public void SetFlagOn(HuanShouCrystalFilterFlag _1)
	{
		m_value |= _1;
	}

	public void SetFlagOff(HuanShouCrystalFilterFlag _1)
	{
		m_value &= ~_1;
	}

	public void SetFlagsOn(params HuanShouCrystalFilterFlag[] _1)
	{
		if (_1 != null && _1.Length != 0)
		{
			HuanShouCrystalFilterFlag huanShouCrystalFilterFlag = (HuanShouCrystalFilterFlag)0;
			for (int i = 0; i < _1.Length; i++)
			{
				huanShouCrystalFilterFlag |= _1[i];
			}
			m_value |= huanShouCrystalFilterFlag;
		}
	}

	public void SetFlagsOff(params HuanShouCrystalFilterFlag[] _1)
	{
		if (_1 != null && _1.Length != 0)
		{
			HuanShouCrystalFilterFlag huanShouCrystalFilterFlag = (HuanShouCrystalFilterFlag)0;
			for (int i = 0; i < _1.Length; i++)
			{
				huanShouCrystalFilterFlag |= _1[i];
			}
			m_value &= ~huanShouCrystalFilterFlag;
		}
	}

	public bool IsFlagOn(HuanShouCrystalFilterFlag _1)
	{
		return (m_value & _1) == _1;
	}

	public bool IsFlagOff(HuanShouCrystalFilterFlag _1)
	{
		return (m_value & _1) == 0;
	}

	public void Filt(List<SBSectHuanShouCrystalInstance> _1, List<SBSectHuanShouCrystalInstance> _1)
	{
	}
}
