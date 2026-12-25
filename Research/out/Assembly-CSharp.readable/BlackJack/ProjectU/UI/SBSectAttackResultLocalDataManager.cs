using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectAttackResultLocalDataManager : SingletonLocalDataManager<SBSectAttackResultLocalDataManager, AttackResultData>
{
	private const string prefKey = "{0}_SBSectAttackResult";

	protected override string GetRealPrefKey()
	{
		string arg = GameStaticVar.gamePlayer._0024qkD();
		return $"{arg}_SBSectAttackResult";
	}

	public void Save(ulong p1, bool p2, bool p3, int p4)
	{
		m_localData = new AttackResultData
		{
			ChallengeInstanceId = p1,
			IsWin = p2,
			IsTimeOut = p3,
			AddForce = p4
		};
		Save(p1: true);
	}

	public AttackResultData GetResult(bool p1 = false)
	{
		AttackResultData localData = m_localData;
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
