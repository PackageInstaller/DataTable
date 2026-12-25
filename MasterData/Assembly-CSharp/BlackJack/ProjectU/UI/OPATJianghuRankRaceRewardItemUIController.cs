using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class OPATJianghuRankRaceRewardItemUIController : OPATJianghuChallengePanelRewardItemUIController
{
	private int m_rankCount;

	public void UpdateInfo(int p1)
	{
		m_rankCount = p1;
	}

	protected override bool CanGetReward()
	{
		int p = 0;
		bool result = GameStaticVar.gamePlayer._0024sPD(m_challengeId, m_index + 1, m_rankCount, out p);
		m_isGot = p == 12237;
		return result;
	}
}
