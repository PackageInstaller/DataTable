using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectAttackMatchLocalDataManager : SingletonLocalDataManager<SBSectAttackMatchLocalDataManager, AttackMatchData>
{
	private const string prefKey = "{0}_SBSectAttackMatch";

	protected override string GetRealPrefKey()
	{
		string arg = GameStaticVar.gamePlayer._0024qkD();
		return $"{arg}_SBSectAttackMatch";
	}

	public void Save(ulong p1, long p2)
	{
		m_localData = new AttackMatchData
		{
			ChallengeInstanceId = p1,
			MatchEndTime = p2
		};
		Save(p1: true);
	}

	public AttackMatchData GetResult(bool p1 = false)
	{
		AttackMatchData localData = m_localData;
		if (p1 && localData != null)
		{
			m_localData = null;
			Save(p1: true);
		}
		return localData;
	}

	public void Clear()
	{
		m_localData = null;
		Save(p1: true);
	}
}
