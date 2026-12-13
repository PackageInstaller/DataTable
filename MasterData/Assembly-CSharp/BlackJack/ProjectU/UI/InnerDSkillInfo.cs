using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public struct InnerDSkillInfo
{
	public int m_charId;

	public InnerPowerBranch InnerBranch;

	public ConfigDataInnerPowerUnitInfo InnerInfo;

	public InnerDSkillInfo(int _1, int _1, InnerPowerType _1, InnerPowerBranch _1)
	{
		m_charId = _1;
		InnerBranch = _1;
		InnerInfo = ConfigDataHelper.ConfigDataLoader.GetInnerInfoByCharLev(_1, InnerBranch, _1);
	}
}
