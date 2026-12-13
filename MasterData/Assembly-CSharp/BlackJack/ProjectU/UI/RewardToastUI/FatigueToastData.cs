using System;

namespace BlackJack.ProjectU.UI.RewardToastUI;

[Serializable]
public struct FatigueToastData(int _1, M_FatigueType _1) : IToastData
{
	public int Value = _1;

	public M_FatigueType m_energyType = _1;
}
