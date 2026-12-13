using System;
using System.Collections;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompRuleBase(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompRule, IBattleCompBase, IBattleEventProcessor
{
	protected Comparison<BattleTeamBase> TeamActionComparison;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompEventPipe m_compEventPipe;

	protected BattleCamp? m_curActionCamp;

	protected BattleTeamBase m_lastActionTeam;

	protected BattleActorChar m_nextDefaultActionActor;

	protected BattleCamp m_firstActionCamp = BattleCamp.Invalid;

	protected int m_lastActionActorId;

	protected int[] m_priority = new int[8] { -1, 1, 0, 3, 2, 5, 4, 6 };

	private static readonly int[] _0024lu = new int[8] { -1, 1, 0, 3, 2, 5, 4, 6 };

	private static readonly int[] _0024Lu = new int[8] { -1, 0, 1, 2, 3, 4, 5, 6 };

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compActorContainer = m_owner._0024rCd();
		m_compEventPipe = m_owner._0024tCd();
		_0024yad();
		_0024pRA();
		return true;
	}

	public abstract IEnumerator _0024Sad();

	public string _0024tad()
	{
		if (m_firstActionCamp == BattleCamp.Invalid)
		{
			return string.Empty;
		}
		IBattleCompFormationSetupBase battleCompFormationSetupBase = m_owner._0024RCd();
		ControllerId controllerId = BattleTeamControllerHelper._0024Beb(m_firstActionCamp, 0);
		return battleCompFormationSetupBase._0024BXC(controllerId);
	}

	public BattleCamp _0024Tad()
	{
		return m_firstActionCamp;
	}

	public void _0024uad(BattleCamp _1)
	{
		m_firstActionCamp = _1;
	}

	public virtual void _0024Uad(BattleTeamBase _1)
	{
	}

	public virtual bool _0024vad(BattleTeamBase _1)
	{
		return false;
	}

	protected virtual BattleTeamBase _0024Vad()
	{
		return _0024MRA();
	}

	protected bool _0024mRA()
	{
		if (m_nextDefaultActionActor != null && !m_nextDefaultActionActor._0024ojC() && !m_nextDefaultActionActor._0024MFC())
		{
			return m_nextDefaultActionActor._0024KjC();
		}
		return false;
	}

	protected BattleTeamBase _0024MRA()
	{
		if (_0024mRA())
		{
			return m_nextDefaultActionActor._0024GFC();
		}
		if (m_lastActionTeam != null && m_lastActionTeam._0024lHA())
		{
			return m_lastActionTeam;
		}
		return null;
	}

	public virtual void _0024KUC(BattleEvent _1)
	{
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnActorActionExec)
		{
			BattleEventOnActorActionExec battleEventOnActorActionExec = _1 as BattleEventOnActorActionExec;
			_0024wad(battleEventOnActorActionExec.Actor);
		}
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnActorActionEnd)
		{
			BattleEventOnActorActionEnd battleEventOnActorActionEnd = _1 as BattleEventOnActorActionEnd;
			_0024Wad(battleEventOnActorActionEnd.Actor);
		}
	}

	protected virtual void _0024wad(BattleActorChar _1)
	{
		if (!_1._0024MFC())
		{
			m_nextDefaultActionActor = _1;
		}
		else
		{
			m_nextDefaultActionActor = null;
		}
		m_lastActionActorId = _1._0024AFC();
		m_lastActionTeam = _1._0024GFC();
	}

	protected virtual void _0024Wad(BattleActorChar _1)
	{
		m_lastActionActorId = _1._0024AFC();
		m_lastActionTeam = _1._0024GFC();
	}

	public static bool _0024nRA(int _1)
	{
		return _1 % 2 == 0;
	}

	protected int _0024NRA(BattleTeamType _1)
	{
		return m_priority[(int)_1];
	}

	protected IEnumerator _0024oRA(BattleCamp _1)
	{
		BattleEventOnBattleCampStart battleEventOnBattleCampStart = new BattleEventOnBattleCampStart(m_owner._0024TCd()._0024izC(), _1);
		_0024gyA(battleEventOnBattleCampStart);
		yield return null;
	}

	protected virtual IEnumerator _0024xad(BattleTeamBase _1)
	{
		BattleEventTeamActive battleEventTeamActive = new BattleEventTeamActive(_1);
		_0024gyA(battleEventTeamActive);
		yield return null;
	}

	protected IEnumerator _0024ORA(BattleActorChar _1)
	{
		BattleEventDefaultActorActive battleEventDefaultActorActive = new BattleEventDefaultActorActive(_1);
		_0024gyA(battleEventDefaultActorActive);
		yield return null;
	}

	protected virtual IEnumerator _0024Xad()
	{
		m_curActionCamp = null;
		BattleEventAllActorActionEnd battleEventAllActorActionEnd = new BattleEventAllActorActionEnd();
		_0024gyA(battleEventAllActorActionEnd);
		yield return null;
	}

	protected void _0024pRA()
	{
		TeamActionComparison = (BattleTeamBase battleTeamBase, BattleTeamBase battleTeamBase2) =>
		{
			int num = _0024NRA(battleTeamBase._0024hHA());
			int num2 = _0024NRA(battleTeamBase2._0024hHA());
			if (num < num2)
			{
				return -1;
			}
			if (num > num2)
			{
				return 1;
			}
			if (battleTeamBase._0024oHA() < battleTeamBase2._0024oHA())
			{
				return -1;
			}
			if (battleTeamBase._0024oHA() > battleTeamBase2._0024oHA())
			{
				return 1;
			}
			return (battleTeamBase._0024GHA() - battleTeamBase2._0024GHA() <= 0) ? 1 : (-1);
		};
	}

	protected virtual void _0024yad()
	{
		if (m_compBasicCtx._0024dDC().TeamActionPriority == 0)
		{
			m_priority = _0024lu;
		}
		else if (m_compBasicCtx._0024dDC().TeamActionPriority == 1)
		{
			m_priority = _0024Lu;
		}
		else
		{
			m_priority = _0024lu;
		}
	}
}
