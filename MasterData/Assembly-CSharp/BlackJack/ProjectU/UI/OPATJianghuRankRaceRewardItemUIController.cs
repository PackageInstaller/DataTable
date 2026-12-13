using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class OPATJianghuRankRaceRewardItemUIController : OPATJianghuChallengePanelRewardItemUIController
{
	private int m_rankCount;

	public void UpdateInfo(int _1)
	{
		m_rankCount = _1;
	}

	protected override bool CanGetReward()
	{
		int  = 0;
		bool result = GameStaticVar.gamePlayer._0024qOD(m_challengeId, m_index + 1, m_rankCount, out );
		m_isGot =  == 12237;
		return result;
	}
}
