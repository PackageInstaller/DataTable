using System.Collections;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompRuleRotationBase : BattleCompRuleBase
{
	private readonly List<BattleTeamBase> _0024pu = new List<BattleTeamBase>();

	private bool _0024Pu;

	private bool _0024qu;

	public BattleCompRuleRotationBase(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compActorContainer = m_owner._0024pyC();
		m_compEventPipe = m_owner._0024ryC();
		return true;
	}

	public override IEnumerator _0024QVC()
	{
		BattleActorChar battleActorChar = _0024qRA();
		if (battleActorChar != null)
		{
			if (m_curActionCamp != battleActorChar._0024KbC()._0024QHA())
			{
				m_curActionCamp = battleActorChar._0024KbC()._0024QHA();
				if ((m_curActionCamp == BattleCamp.Attack && !_0024Pu) || (m_curActionCamp == BattleCamp.Defend && !_0024qu))
				{
					yield return _0024LRA(m_curActionCamp.Value);
				}
			}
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

	protected override IEnumerator _0024VVC()
	{
		BattleEventAllActorActionEnd battleEventAllActorActionEnd = new BattleEventAllActorActionEnd();
		_0024EyA(battleEventAllActorActionEnd);
		yield return null;
	}

	private BattleCamp _0024ORA()
	{
		return m_firstActionCamp;
	}

	private BattleCamp? _0024pRA()
	{
		if (_0024JRA())
		{
			return m_nextDefaultActionActor._0024KbC()._0024QHA();
		}
		BattleCamp? result = null;
		BattleCamp? curActionCamp = m_curActionCamp;
		if (!curActionCamp.HasValue)
		{
			return _0024ORA();
		}
		if (curActionCamp == BattleCamp.Attack)
		{
			result = BattleCamp.Defend;
		}
		else if (curActionCamp == BattleCamp.Defend)
		{
			result = BattleCamp.Attack;
		}
		if (result.HasValue && _0024PRA(result.Value))
		{
			return result;
		}
		if (_0024PRA(curActionCamp.Value))
		{
			return curActionCamp;
		}
		return null;
	}

	private bool _0024PRA(BattleCamp _1)
	{
		foreach (BattleTeamBase item in m_compActorContainer._0024hqC())
		{
			if (item._0024QHA() == _1 && item._0024ciA())
			{
				return true;
			}
		}
		return false;
	}

	protected override BattleTeamBase _0024TVC()
	{
		BattleTeamBase battleTeamBase = base._0024TVC();
		if (battleTeamBase != null)
		{
			return battleTeamBase;
		}
		BattleCamp? battleCamp = _0024pRA();
		if (!battleCamp.HasValue)
		{
			return null;
		}
		_0024pu.Clear();
		foreach (BattleTeamBase item in m_compActorContainer._0024hqC())
		{
			if (item._0024QHA() == battleCamp)
			{
				_0024pu.Add(item);
			}
		}
		_0024pu.Sort(TeamActionComparison);
		foreach (BattleTeamBase item2 in _0024pu)
		{
			if (item2._0024ciA())
			{
				return item2;
			}
		}
		return null;
	}

	public override void _0024iqC(BattleEvent _1)
	{
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			_0024Pu = false;
			_0024qu = false;
		}
		else
		{
			base._0024iqC(_1);
		}
	}

	private BattleActorChar _0024qRA()
	{
		BattleTeamBase battleTeamBase = _0024TVC();
		if (battleTeamBase != null)
		{
			return battleTeamBase._0024nHA() as BattleActorChar;
		}
		return null;
	}
}
