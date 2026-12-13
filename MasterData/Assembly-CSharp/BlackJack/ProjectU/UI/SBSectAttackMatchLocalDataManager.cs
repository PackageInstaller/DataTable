using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectAttackMatchLocalDataManager : SingletonLocalDataManager<SBSectAttackMatchLocalDataManager, AttackMatchData>
{
	private const string prefKey = "{0}_SBSectAttackMatch";

	protected override string GetRealPrefKey()
	{
		string arg = GameStaticVar.gamePlayer._0024ojD();
		return $"{arg}_SBSectAttackMatch";
	}

	public void Save(ulong _1, long _1)
	{
		m_localData = new AttackMatchData
		{
			ChallengeInstanceId = _1,
			MatchEndTime = _1
		};
		Save(_1: true);
	}

	public AttackMatchData GetResult(bool _1 = false)
	{
		AttackMatchData localData = m_localData;
		if (_1 && localData != null)
		{
			m_localData = null;
			Save(_1: true);
		}
		return localData;
	}

	public void Clear()
	{
		m_localData = null;
		Save(_1: true);
	}
}
