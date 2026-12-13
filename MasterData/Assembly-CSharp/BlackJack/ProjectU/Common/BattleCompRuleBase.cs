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

	private static readonly int[] _0024hu = new int[8] { -1, 1, 0, 3, 2, 5, 4, 6 };

	private static readonly int[] _0024Hu = new int[8] { -1, 0, 1, 2, 3, 4, 5, 6 };

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compActorContainer = m_owner._0024pyC();
		m_compEventPipe = m_owner._0024ryC();
		_0024wVC();
		_0024MRA();
		return true;
	}

	public abstract IEnumerator _0024QVC();

	public string _0024rVC()
	{
		if (m_firstActionCamp == BattleCamp.Invalid)
		{
			return string.Empty;
		}
		IBattleCompFormationSetupBase battleCompFormationSetupBase = m_owner._0024PyC();
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(m_firstActionCamp, 0);
		return battleCompFormationSetupBase._0024zSC(controllerId);
	}

	public BattleCamp _0024RVC()
	{
		return m_firstActionCamp;
	}

	public void _0024sVC(BattleCamp _1)
	{
		m_firstActionCamp = _1;
	}

	public virtual void _0024SVC(BattleTeamBase _1)
	{
	}

	public virtual bool _0024tVC(BattleTeamBase _1)
	{
		return false;
	}

	protected virtual BattleTeamBase _0024TVC()
	{
		return _0024kRA();
	}

	protected bool _0024JRA()
	{
		if (m_nextDefaultActionActor != null && !m_nextDefaultActionActor._0024sEC() && !m_nextDefaultActionActor._0024QbC())
		{
			return m_nextDefaultActionActor._0024OEC();
		}
		return false;
	}

	protected BattleTeamBase _0024kRA()
	{
		if (_0024JRA())
		{
			return m_nextDefaultActionActor._0024KbC();
		}
		if (m_lastActionTeam != null && m_lastActionTeam._0024oHA())
		{
			return m_lastActionTeam;
		}
		return null;
	}

	public virtual void _0024iqC(BattleEvent _1)
	{
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnActorActionExec)
		{
			BattleEventOnActorActionExec battleEventOnActorActionExec = _1 as BattleEventOnActorActionExec;
			_0024uVC(battleEventOnActorActionExec.Actor);
		}
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnActorActionEnd)
		{
			BattleEventOnActorActionEnd battleEventOnActorActionEnd = _1 as BattleEventOnActorActionEnd;
			_0024UVC(battleEventOnActorActionEnd.Actor);
		}
	}

	protected virtual void _0024uVC(BattleActorChar _1)
	{
		if (!_1._0024QbC())
		{
			m_nextDefaultActionActor = _1;
		}
		else
		{
			m_nextDefaultActionActor = null;
		}
		m_lastActionActorId = _1._0024EbC();
		m_lastActionTeam = _1._0024KbC();
	}

	protected virtual void _0024UVC(BattleActorChar _1)
	{
		m_lastActionActorId = _1._0024EbC();
		m_lastActionTeam = _1._0024KbC();
	}

	public static bool _0024KRA(int _1)
	{
		return _1 % 2 == 0;
	}

	protected int _0024lRA(BattleTeamType _1)
	{
		return m_priority[(int)_1];
	}

	protected IEnumerator _0024LRA(BattleCamp _1)
	{
		BattleEventOnBattleCampStart battleEventOnBattleCampStart = new BattleEventOnBattleCampStart(m_owner._0024RyC()._0024gUC(), _1);
		_0024EyA(battleEventOnBattleCampStart);
		yield return null;
	}

	protected virtual IEnumerator _0024vVC(BattleTeamBase _1)
	{
		BattleEventTeamActive battleEventTeamActive = new BattleEventTeamActive(_1);
		_0024EyA(battleEventTeamActive);
		yield return null;
	}

	protected IEnumerator _0024mRA(BattleActorChar _1)
	{
		BattleEventDefaultActorActive battleEventDefaultActorActive = new BattleEventDefaultActorActive(_1);
		_0024EyA(battleEventDefaultActorActive);
		yield return null;
	}

	protected virtual IEnumerator _0024VVC()
	{
		m_curActionCamp = null;
		BattleEventAllActorActionEnd battleEventAllActorActionEnd = new BattleEventAllActorActionEnd();
		_0024EyA(battleEventAllActorActionEnd);
		yield return null;
	}

	protected void _0024MRA()
	{
		TeamActionComparison = (BattleTeamBase battleTeamBase, BattleTeamBase battleTeamBase2) =>
		{
			int num = _0024lRA(battleTeamBase._0024kHA());
			int num2 = _0024lRA(battleTeamBase2._0024kHA());
			if (num < num2)
			{
				return -1;
			}
			if (num > num2)
			{
				return 1;
			}
			if (battleTeamBase._0024rHA() < battleTeamBase2._0024rHA())
			{
				return -1;
			}
			if (battleTeamBase._0024rHA() > battleTeamBase2._0024rHA())
			{
				return 1;
			}
			return (battleTeamBase._0024JHA() - battleTeamBase2._0024JHA() <= 0) ? 1 : (-1);
		};
	}

	protected virtual void _0024wVC()
	{
		if (m_compBasicCtx._0024hzc().TeamActionPriority == 0)
		{
			m_priority = _0024hu;
		}
		else if (m_compBasicCtx._0024hzc().TeamActionPriority == 1)
		{
			m_priority = _0024Hu;
		}
		else
		{
			m_priority = _0024hu;
		}
	}
}
