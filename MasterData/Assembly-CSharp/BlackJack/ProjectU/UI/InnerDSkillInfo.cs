using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public struct InnerDSkillInfo
{
	public int m_charId;

	public InnerPowerBranch InnerBranch;

	public ConfigDataInnerPowerUnitInfo InnerInfo;

	public InnerDSkillInfo(int p1, int p2, InnerPowerType p3, InnerPowerBranch p4)
	{
		m_charId = p1;
		InnerBranch = p4;
		InnerInfo = ConfigDataHelper.ConfigDataLoader.GetInnerInfoByCharLev(p1, InnerBranch, p2);
	}
}
