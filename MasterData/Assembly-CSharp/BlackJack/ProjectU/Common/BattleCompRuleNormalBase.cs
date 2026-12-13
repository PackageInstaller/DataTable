using System.Collections;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompRuleNormalBase : BattleCompRuleBase
{
	protected readonly List<BattleTeamBase> m_tempTeamList = new List<BattleTeamBase>();

	private int _0024nu;

	public BattleCompRuleNormalBase(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override IEnumerator _0024QVC()
	{
		BattleActorChar battleActorChar;
		while (true)
		{
			battleActorChar = _0024NRA();
			if (battleActorChar == null || m_curActionCamp == battleActorChar._0024KbC()._0024QHA())
			{
				break;
			}
			m_curActionCamp = battleActorChar._0024KbC()._0024QHA();
			yield return _0024LRA(m_curActionCamp.Value);
		}
		if (battleActorChar != null)
		{
			BattleTeamBase battleTeamBase = battleActorChar._0024KbC();
			if (battleTeamBase._0024LHA() != 0 && !battleActorChar._0024sEC())
			{
				yield return _0024vVC(battleTeamBase);
				m_nextDefaultActionActor = battleActorChar;
				yield return _0024mRA(m_nextDefaultActionActor);
			}
		}
		else
		{
			yield return _0024VVC();
		}
	}

	public override void _0024iqC(BattleEvent _1)
	{
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnActorTeleportBySkill)
		{
			int actorId = (_1 as BattleEventOnActorTeleportBySkill).ActorId;
			_0024nu = actorId;
		}
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnActorExtraActive)
		{
			int actorId2 = (_1 as BattleEventOnActorExtraActive).ActorId;
			_0024nu = actorId2;
		}
		base._0024iqC(_1);
	}

	protected override BattleTeamBase _0024TVC()
	{
		BattleTeamBase battleTeamBase = base._0024TVC();
		if (battleTeamBase != null)
		{
			return battleTeamBase;
		}
		m_tempTeamList.Clear();
		foreach (BattleTeamBase item in m_compActorContainer._0024hqC())
		{
			m_tempTeamList.Add(item);
		}
		m_tempTeamList.Sort(TeamActionComparison);
		foreach (BattleTeamBase tempTeam in m_tempTeamList)
		{
			if (tempTeam._0024ciA())
			{
				return tempTeam;
			}
		}
		return null;
	}

	protected BattleActorChar _0024NRA()
	{
		BattleTeamBase battleTeamBase = _0024TVC();
		if (battleTeamBase != null)
		{
			BattleActorChar battleActorChar = battleTeamBase._0024NHA();
			if (battleActorChar != null)
			{
				return battleActorChar;
			}
			if (_0024nu != 0)
			{
				if (battleTeamBase._0024OHA().Count == 0 && battleTeamBase._0024mHA(_0024nu) is BattleActorChar battleActorChar2 && battleActorChar2._0024DCC() && battleActorChar2._0024LbC())
				{
					_0024nu = 0;
					return battleActorChar2;
				}
				_0024nu = 0;
			}
			return battleTeamBase._0024nHA() as BattleActorChar;
		}
		return null;
	}

	private int _0024oRA()
	{
		return m_lastActionActorId;
	}
}
