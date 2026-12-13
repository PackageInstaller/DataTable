using System.Collections;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompRuleNormalBase : BattleCompRuleBase
{
	protected readonly List<BattleTeamBase> m_tempTeamList = new List<BattleTeamBase>();

	private int _0024ru;

	public BattleCompRuleNormalBase(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override IEnumerator _0024Sad()
	{
		BattleActorChar battleActorChar;
		while (true)
		{
			battleActorChar = _0024qRA();
			if (battleActorChar == null || m_curActionCamp == battleActorChar._0024GFC()._0024NHA())
			{
				break;
			}
			m_curActionCamp = battleActorChar._0024GFC()._0024NHA();
			yield return _0024oRA(m_curActionCamp.Value);
		}
		if (battleActorChar != null)
		{
			BattleTeamBase battleTeamBase = battleActorChar._0024GFC();
			if (battleTeamBase._0024IHA() != 0 && !battleActorChar._0024ojC())
			{
				yield return _0024xad(battleTeamBase);
				m_nextDefaultActionActor = battleActorChar;
				yield return _0024ORA(m_nextDefaultActionActor);
			}
		}
		else
		{
			yield return _0024Xad();
		}
	}

	public override void _0024KUC(BattleEvent _1)
	{
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnActorTeleportBySkill)
		{
			int actorId = (_1 as BattleEventOnActorTeleportBySkill).ActorId;
			_0024ru = actorId;
		}
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnActorExtraActive)
		{
			int actorId2 = (_1 as BattleEventOnActorExtraActive).ActorId;
			_0024ru = actorId2;
		}
		base._0024KUC(_1);
	}

	protected override BattleTeamBase _0024Vad()
	{
		BattleTeamBase battleTeamBase = base._0024Vad();
		if (battleTeamBase != null)
		{
			return battleTeamBase;
		}
		m_tempTeamList.Clear();
		foreach (BattleTeamBase item in m_compActorContainer._0024JUC())
		{
			m_tempTeamList.Add(item);
		}
		m_tempTeamList.Sort(TeamActionComparison);
		foreach (BattleTeamBase tempTeam in m_tempTeamList)
		{
			if (tempTeam._0024zHA())
			{
				return tempTeam;
			}
		}
		return null;
	}

	protected BattleActorChar _0024qRA()
	{
		BattleTeamBase battleTeamBase = _0024Vad();
		if (battleTeamBase != null)
		{
			BattleActorChar battleActorChar = battleTeamBase._0024KHA();
			if (battleActorChar != null)
			{
				return battleActorChar;
			}
			if (_0024ru != 0)
			{
				if (battleTeamBase._0024LHA().Count == 0 && battleTeamBase._0024jHA(_0024ru) is BattleActorChar battleActorChar2 && battleActorChar2._0024zGC() && battleActorChar2._0024HFC())
				{
					_0024ru = 0;
					return battleActorChar2;
				}
				_0024ru = 0;
			}
			return battleTeamBase._0024kHA() as BattleActorChar;
		}
		return null;
	}

	private int _0024QRA()
	{
		return m_lastActionActorId;
	}
}
