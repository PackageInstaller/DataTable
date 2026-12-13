using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompReferee4SouShenCard : BattleCompReferee
{
	public BattleCompReferee4SouShenCard(IBattleCompOwner _1)
		: base(_1)
	{
	}

	protected override void _0024jad(BattleEvent _1)
	{
		if (m_owner is BattleBase battleBase)
		{
			BattleType battleType = battleBase._0024MDC();
			if (battleType == BattleType.BattleType_SouShenBoss || battleType == BattleType.BattleType_XiyouBoss || battleType == BattleType.BattleType_XiyouStoryBoss)
			{
				base._0024jad(_1);
				return;
			}
		}
		bool flag = false;
		bool flag2 = false;
		if (m_attackWinCondGroups.Any((BattleWinCondGroup battleWinCondGroup) => battleWinCondGroup._0024iRA()))
		{
			m_winTeamType = BattleTeamType.TeamA;
			flag = true;
		}
		if (m_defendWinCondGroups.Any((BattleWinCondGroup battleWinCondGroup) => battleWinCondGroup._0024iRA()))
		{
			m_winTeamType = BattleTeamType.TeamB;
			flag2 = true;
		}
		if (flag & flag2)
		{
			m_winTeamType = _0024sad();
		}
		else if (m_isReachTurnMax && !flag && !flag2)
		{
			_0024KRA();
		}
		if (m_winTeamType.HasValue)
		{
			m_compRecord._0024XAd().m_winTeam = m_winTeamType;
		}
	}

	protected override BattleTeamType _0024sad()
	{
		return BattleTeamType.TeamB;
	}

	private void _0024KRA()
	{
		int num = 0;
		m_winTeamType = BattleTeamType.TeamC;
		int num2 = 0;
		foreach (BattleTeamBase item in m_compActorContainer._0024JUC())
		{
			BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(item._0024oHA());
			if (battleActorSouShenMonsterRefiner != null)
			{
				num2++;
				int hpPercent = battleActorSouShenMonsterRefiner.GetHpPercent();
				if (num > 0 && hpPercent == num)
				{
					m_winTeamType = BattleTeamType.TeamC;
					break;
				}
				if (hpPercent > num)
				{
					num = hpPercent;
					m_winTeamType = item._0024hHA();
				}
			}
		}
		if (num2 < 2)
		{
			m_winTeamType = BattleTeamType.TeamB;
		}
		else
		{
			m_compRecord._0024XAd().m_isAllAlive = true;
		}
		DebugUtility._0024qdb("CheckMonsterRefinerForWinner win team:{0}", m_winTeamType);
	}
}
