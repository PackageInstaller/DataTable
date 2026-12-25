using System.Collections;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompRuleNormalBase : BattleCompRuleBase
{
	protected readonly List<BattleTeamBase> m_tempTeamList = new List<BattleTeamBase>();

	private int _0024cU;

	public BattleCompRuleNormalBase(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public override IEnumerator _0024Tbd()
	{
		BattleActorChar battleActorChar;
		while (true)
		{
			battleActorChar = _0024jsA();
			if (battleActorChar == null || m_curActionCamp == battleActorChar._0024cGC()._0024ciA())
			{
				break;
			}
			m_curActionCamp = battleActorChar._0024cGC()._0024ciA();
			yield return _0024hsA(m_curActionCamp.Value);
		}
		if (battleActorChar != null)
		{
			BattleTeamBase battleTeamBase = battleActorChar._0024cGC();
			if (battleTeamBase._0024xHA() != 0 && !battleActorChar._0024kkC())
			{
				yield return _0024ybd(battleTeamBase);
				m_nextDefaultActionActor = battleActorChar;
				yield return _0024HsA(m_nextDefaultActionActor);
			}
		}
		else
		{
			yield return _0024Ybd();
		}
	}

	public override void _0024lVC(BattleEvent p1)
	{
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnActorTeleportBySkill)
		{
			int actorId = (p1 as BattleEventOnActorTeleportBySkill).ActorId;
			_0024cU = actorId;
		}
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnActorExtraActive)
		{
			int actorId2 = (p1 as BattleEventOnActorExtraActive).ActorId;
			_0024cU = actorId2;
		}
		base._0024lVC(p1);
	}

	protected override BattleTeamBase _0024Wbd()
	{
		BattleTeamBase battleTeamBase = base._0024Wbd();
		if (battleTeamBase != null)
		{
			return battleTeamBase;
		}
		m_tempTeamList.Clear();
		foreach (BattleTeamBase item in m_compActorContainer._0024kVC())
		{
			m_tempTeamList.Add(item);
		}
		m_tempTeamList.Sort(TeamActionComparison);
		foreach (BattleTeamBase tempTeam in m_tempTeamList)
		{
			if (tempTeam._0024NiA())
			{
				return tempTeam;
			}
		}
		return null;
	}

	protected BattleActorChar _0024jsA()
	{
		BattleTeamBase battleTeamBase = _0024Wbd();
		if (battleTeamBase != null)
		{
			BattleActorChar battleActorChar = battleTeamBase._0024zHA();
			if (battleActorChar != null)
			{
				return battleActorChar;
			}
			if (_0024cU != 0)
			{
				if (battleTeamBase._0024aiA().Count == 0 && battleTeamBase._0024XHA(_0024cU) is BattleActorChar battleActorChar2 && battleActorChar2._0024vHC() && battleActorChar2._0024dGC())
				{
					_0024cU = 0;
					return battleActorChar2;
				}
				_0024cU = 0;
			}
			return battleTeamBase._0024YHA() as BattleActorChar;
		}
		return null;
	}

	private int _0024JsA()
	{
		return m_lastActionActorId;
	}
}
