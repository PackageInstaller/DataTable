using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectAttackResultLocalDataManager : SingletonLocalDataManager<SBSectAttackResultLocalDataManager, AttackResultData>
{
	private const string prefKey = "{0}_SBSectAttackResult";

	protected override string GetRealPrefKey()
	{
		string arg = GameStaticVar.gamePlayer._0024PeD();
		return $"{arg}_SBSectAttackResult";
	}

	public void Save(ulong _1, bool _1, bool _1, int _1)
	{
		m_localData = new AttackResultData
		{
			ChallengeInstanceId = _1,
			IsWin = _1,
			IsTimeOut = _1,
			AddForce = _1
		};
		Save(_1: true);
	}

	public AttackResultData GetResult(bool _1 = false)
	{
		AttackResultData localData = m_localData;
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
