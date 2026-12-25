using System;
using System.Collections;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompRuleBase(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompRule, IBattleCompBase, IBattleEventProcessor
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

	private static readonly int[] _0024wu = new int[8] { -1, 1, 0, 3, 2, 5, 4, 6 };

	private static readonly int[] _0024Wu = new int[8] { -1, 0, 1, 2, 3, 4, 5, 6 };

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compActorContainer = m_owner._0024tDd();
		m_compEventPipe = m_owner._0024vDd();
		_0024zbd();
		_0024isA();
		return true;
	}

	public abstract IEnumerator _0024Tbd();

	public string _0024ubd()
	{
		if (m_firstActionCamp == BattleCamp.Invalid)
		{
			return string.Empty;
		}
		IBattleCompFormationSetupBase battleCompFormationSetupBase = m_owner._0024TDd();
		ControllerId p = BattleTeamControllerHelper._0024hEb(m_firstActionCamp, 0);
		return battleCompFormationSetupBase._0024cYC(p);
	}

	public BattleCamp _0024Ubd()
	{
		return m_firstActionCamp;
	}

	public void _0024vbd(BattleCamp p1)
	{
		m_firstActionCamp = p1;
	}

	public virtual void _0024Vbd(BattleTeamBase p1)
	{
	}

	public virtual bool _0024wbd(BattleTeamBase p1)
	{
		return false;
	}

	protected virtual BattleTeamBase _0024Wbd()
	{
		return _0024FsA();
	}

	protected bool _0024fsA()
	{
		if (m_nextDefaultActionActor != null && !m_nextDefaultActionActor._0024kkC() && !m_nextDefaultActionActor._0024iGC())
		{
			return m_nextDefaultActionActor._0024GkC();
		}
		return false;
	}

	protected BattleTeamBase _0024FsA()
	{
		if (_0024fsA())
		{
			return m_nextDefaultActionActor._0024cGC();
		}
		if (m_lastActionTeam != null && m_lastActionTeam._0024ZHA())
		{
			return m_lastActionTeam;
		}
		return null;
	}

	public virtual void _0024lVC(BattleEvent p1)
	{
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnActorActionExec)
		{
			BattleEventOnActorActionExec battleEventOnActorActionExec = p1 as BattleEventOnActorActionExec;
			_0024xbd(battleEventOnActorActionExec.Actor);
		}
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnActorActionEnd)
		{
			BattleEventOnActorActionEnd battleEventOnActorActionEnd = p1 as BattleEventOnActorActionEnd;
			_0024Xbd(battleEventOnActorActionEnd.Actor);
		}
	}

	protected virtual void _0024xbd(BattleActorChar p1)
	{
		if (!p1._0024iGC())
		{
			m_nextDefaultActionActor = p1;
		}
		else
		{
			m_nextDefaultActionActor = null;
		}
		m_lastActionActorId = p1._0024wgC();
		m_lastActionTeam = p1._0024cGC();
	}

	protected virtual void _0024Xbd(BattleActorChar p1)
	{
		m_lastActionActorId = p1._0024wgC();
		m_lastActionTeam = p1._0024cGC();
	}

	public static bool _0024gsA(int p1)
	{
		return p1 % 2 == 0;
	}

	protected int _0024GsA(BattleTeamType p1)
	{
		return m_priority[(int)p1];
	}

	protected IEnumerator _0024hsA(BattleCamp p1)
	{
		BattleEventOnBattleCampStart p2 = new BattleEventOnBattleCampStart(m_owner._0024VDd()._0024jad(), p1);
		_0024aYA(p2);
		yield return null;
	}

	protected virtual IEnumerator _0024ybd(BattleTeamBase p1)
	{
		BattleEventTeamActive p2 = new BattleEventTeamActive(p1);
		_0024aYA(p2);
		yield return null;
	}

	protected IEnumerator _0024HsA(BattleActorChar p1)
	{
		BattleEventDefaultActorActive p2 = new BattleEventDefaultActorActive(p1);
		_0024aYA(p2);
		yield return null;
	}

	protected virtual IEnumerator _0024Ybd()
	{
		m_curActionCamp = null;
		BattleEventAllActorActionEnd p = new BattleEventAllActorActionEnd();
		_0024aYA(p);
		yield return null;
	}

	protected void _0024isA()
	{
		TeamActionComparison = (BattleTeamBase p1, BattleTeamBase p2) =>
		{
			int num = _0024GsA(p1._0024VHA());
			int num2 = _0024GsA(p2._0024VHA());
			if (num < num2)
			{
				return -1;
			}
			if (num > num2)
			{
				return 1;
			}
			if (p1._0024CiA() < p2._0024CiA())
			{
				return -1;
			}
			if (p1._0024CiA() > p2._0024CiA())
			{
				return 1;
			}
			return (p1._0024vHA() - p2._0024vHA() <= 0) ? 1 : (-1);
		};
	}

	protected virtual void _0024zbd()
	{
		if (m_compBasicCtx._0024yeC().TeamActionPriority == 0)
		{
			m_priority = _0024wu;
		}
		else if (m_compBasicCtx._0024yeC().TeamActionPriority == 1)
		{
			m_priority = _0024Wu;
		}
		else
		{
			m_priority = _0024wu;
		}
	}
}
