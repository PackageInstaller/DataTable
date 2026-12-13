using System.Collections;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompRuleRotationBase : BattleCompRuleBase
{
	private readonly List<BattleTeamBase> _0024tu = new List<BattleTeamBase>();

	private bool _0024Tu;

	private bool _0024uu;

	public BattleCompRuleRotationBase(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compActorContainer = m_owner._0024rCd();
		m_compEventPipe = m_owner._0024tCd();
		return true;
	}

	public override IEnumerator _0024Sad()
	{
		BattleActorChar battleActorChar = _0024SRA();
		if (battleActorChar != null)
		{
			if (m_curActionCamp != battleActorChar._0024GFC()._0024NHA())
			{
				m_curActionCamp = battleActorChar._0024GFC()._0024NHA();
				if ((m_curActionCamp == BattleCamp.Attack && !_0024Tu) || (m_curActionCamp == BattleCamp.Defend && !_0024uu))
				{
					yield return _0024oRA(m_curActionCamp.Value);
				}
			}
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

	protected override IEnumerator _0024Xad()
	{
		BattleEventAllActorActionEnd battleEventAllActorActionEnd = new BattleEventAllActorActionEnd();
		_0024gyA(battleEventAllActorActionEnd);
		yield return null;
	}

	private BattleCamp _0024rRA()
	{
		return m_firstActionCamp;
	}

	private BattleCamp? _0024RRA()
	{
		if (_0024mRA())
		{
			return m_nextDefaultActionActor._0024GFC()._0024NHA();
		}
		BattleCamp? result = null;
		BattleCamp? curActionCamp = m_curActionCamp;
		if (!curActionCamp.HasValue)
		{
			return _0024rRA();
		}
		if (curActionCamp == BattleCamp.Attack)
		{
			result = BattleCamp.Defend;
		}
		else if (curActionCamp == BattleCamp.Defend)
		{
			result = BattleCamp.Attack;
		}
		if (result.HasValue && _0024sRA(result.Value))
		{
			return result;
		}
		if (_0024sRA(curActionCamp.Value))
		{
			return curActionCamp;
		}
		return null;
	}

	private bool _0024sRA(BattleCamp _1)
	{
		foreach (BattleTeamBase item in m_compActorContainer._0024JUC())
		{
			if (item._0024NHA() == _1 && item._0024zHA())
			{
				return true;
			}
		}
		return false;
	}

	protected override BattleTeamBase _0024Vad()
	{
		BattleTeamBase battleTeamBase = base._0024Vad();
		if (battleTeamBase != null)
		{
			return battleTeamBase;
		}
		BattleCamp? battleCamp = _0024RRA();
		if (!battleCamp.HasValue)
		{
			return null;
		}
		_0024tu.Clear();
		foreach (BattleTeamBase item in m_compActorContainer._0024JUC())
		{
			if (item._0024NHA() == battleCamp)
			{
				_0024tu.Add(item);
			}
		}
		_0024tu.Sort(TeamActionComparison);
		foreach (BattleTeamBase item2 in _0024tu)
		{
			if (item2._0024zHA())
			{
				return item2;
			}
		}
		return null;
	}

	public override void _0024KUC(BattleEvent _1)
	{
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			_0024Tu = false;
			_0024uu = false;
		}
		else
		{
			base._0024KUC(_1);
		}
	}

	private BattleActorChar _0024SRA()
	{
		BattleTeamBase battleTeamBase = _0024Vad();
		if (battleTeamBase != null)
		{
			return battleTeamBase._0024kHA() as BattleActorChar;
		}
		return null;
	}
}
