using System;

namespace BlackJack.ProjectU.UI.RewardToastUI;

[Serializable]
public struct FatigueToastData(int p1, M_FatigueType p2) : IToastData
{
	public int Value = p1;

	public M_FatigueType m_energyType = p2;
}
