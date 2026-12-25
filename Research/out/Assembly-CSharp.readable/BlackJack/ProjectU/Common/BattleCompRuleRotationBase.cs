using System.Collections;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompRuleRotationBase : BattleCompRuleBase
{
	private readonly List<BattleTeamBase> _0024eU = new List<BattleTeamBase>();

	private bool _0024EU;

	private bool _0024fU;

	public BattleCompRuleRotationBase(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compActorContainer = m_owner._0024tDd();
		m_compEventPipe = m_owner._0024vDd();
		return true;
	}

	public override IEnumerator _0024Tbd()
	{
		BattleActorChar battleActorChar = _0024LsA();
		if (battleActorChar != null)
		{
			if (m_curActionCamp != battleActorChar._0024cGC()._0024ciA())
			{
				m_curActionCamp = battleActorChar._0024cGC()._0024ciA();
				if ((m_curActionCamp == BattleCamp.Attack && !_0024EU) || (m_curActionCamp == BattleCamp.Defend && !_0024fU))
				{
					yield return _0024hsA(m_curActionCamp.Value);
				}
			}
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

	protected override IEnumerator _0024Ybd()
	{
		BattleEventAllActorActionEnd p = new BattleEventAllActorActionEnd();
		_0024aYA(p);
		yield return null;
	}

	private BattleCamp _0024ksA()
	{
		return m_firstActionCamp;
	}

	private BattleCamp? _0024KsA()
	{
		if (_0024fsA())
		{
			return m_nextDefaultActionActor._0024cGC()._0024ciA();
		}
		BattleCamp? result = null;
		BattleCamp? curActionCamp = m_curActionCamp;
		if (!curActionCamp.HasValue)
		{
			return _0024ksA();
		}
		if (curActionCamp == BattleCamp.Attack)
		{
			result = BattleCamp.Defend;
		}
		else if (curActionCamp == BattleCamp.Defend)
		{
			result = BattleCamp.Attack;
		}
		if (result.HasValue && _0024lsA(result.Value))
		{
			return result;
		}
		if (_0024lsA(curActionCamp.Value))
		{
			return curActionCamp;
		}
		return null;
	}

	private bool _0024lsA(BattleCamp p1)
	{
		foreach (BattleTeamBase item in m_compActorContainer._0024kVC())
		{
			if (item._0024ciA() == p1 && item._0024NiA())
			{
				return true;
			}
		}
		return false;
	}

	protected override BattleTeamBase _0024Wbd()
	{
		BattleTeamBase battleTeamBase = base._0024Wbd();
		if (battleTeamBase != null)
		{
			return battleTeamBase;
		}
		BattleCamp? battleCamp = _0024KsA();
		if (!battleCamp.HasValue)
		{
			return null;
		}
		_0024eU.Clear();
		foreach (BattleTeamBase item in m_compActorContainer._0024kVC())
		{
			if (item._0024ciA() == battleCamp)
			{
				_0024eU.Add(item);
			}
		}
		_0024eU.Sort(TeamActionComparison);
		foreach (BattleTeamBase item2 in _0024eU)
		{
			if (item2._0024NiA())
			{
				return item2;
			}
		}
		return null;
	}

	public override void _0024lVC(BattleEvent p1)
	{
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			_0024EU = false;
			_0024fU = false;
		}
		else
		{
			base._0024lVC(p1);
		}
	}

	private BattleActorChar _0024LsA()
	{
		BattleTeamBase battleTeamBase = _0024Wbd();
		if (battleTeamBase != null)
		{
			return battleTeamBase._0024YHA() as BattleActorChar;
		}
		return null;
	}
}
