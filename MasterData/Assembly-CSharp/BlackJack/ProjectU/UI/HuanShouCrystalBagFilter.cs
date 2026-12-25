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

	public void SetFlagOn(HuanShouCrystalFilterFlag p1)
	{
		m_value |= p1;
	}

	public void SetFlagOff(HuanShouCrystalFilterFlag p1)
	{
		m_value &= ~p1;
	}

	public void SetFlagsOn(params HuanShouCrystalFilterFlag[] p1)
	{
		if (p1 != null && p1.Length != 0)
		{
			HuanShouCrystalFilterFlag huanShouCrystalFilterFlag = (HuanShouCrystalFilterFlag)0;
			for (int i = 0; i < p1.Length; i++)
			{
				huanShouCrystalFilterFlag |= p1[i];
			}
			m_value |= huanShouCrystalFilterFlag;
		}
	}

	public void SetFlagsOff(params HuanShouCrystalFilterFlag[] p1)
	{
		if (p1 != null && p1.Length != 0)
		{
			HuanShouCrystalFilterFlag huanShouCrystalFilterFlag = (HuanShouCrystalFilterFlag)0;
			for (int i = 0; i < p1.Length; i++)
			{
				huanShouCrystalFilterFlag |= p1[i];
			}
			m_value &= ~huanShouCrystalFilterFlag;
		}
	}

	public bool IsFlagOn(HuanShouCrystalFilterFlag p1)
	{
		return (m_value & p1) == p1;
	}

	public bool IsFlagOff(HuanShouCrystalFilterFlag p1)
	{
		return (m_value & p1) == 0;
	}

	public void Filt(List<SBSectHuanShouCrystalInstance> p1, List<SBSectHuanShouCrystalInstance> p2)
	{
	}
}
