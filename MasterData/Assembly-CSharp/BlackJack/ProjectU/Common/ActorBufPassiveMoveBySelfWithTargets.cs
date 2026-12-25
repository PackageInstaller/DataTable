using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveBySelfWithTargets : ActorBufPassiveMove4Targets, IActorBufPassiveMoveActionProcess
{
	protected BattleActorBase m_srcActor4Interface;

	protected List<BattleActorBase> m_targets4Interface;

	protected ActorBufPassiveMoveBySelfWithTargets(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024xMC()
	{
		if (m_passiveMoveCenterActor != null)
		{
			m_passiveMoveCenterGrid = m_passiveMoveCenterActor._0024oGC();
		}
	}

	public override List<BattleActorBase> _0024hlC()
	{
		if (m_targets4Interface == null)
		{
			return EnumerableEmptyRefs.EmptyActorList;
		}
		return m_targets4Interface;
	}

	protected override PassiveMoveType _0024XMC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024yMC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024YMC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int? _0024zMC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int? _0024ZMC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override bool _0024anC()
	{
		return m_confInfo.FuncParams.get_Item(5) > 0;
	}

	protected override void _0024ilC()
	{
		if (m_srcBuf is IActorBufWithSrcAndTargets actorBufWithSrcAndTargets)
		{
			m_srcActor4Interface = actorBufWithSrcAndTargets._0024QLC();
			m_targets4Interface = actorBufWithSrcAndTargets._0024rLC();
		}
		m_passiveMoveCenterActor = m_srcActor4Interface as BattleActorChar;
		_0024xMC();
	}

	protected override bool _0024GlC()
	{
		if (m_srcActor4Interface == null || m_targets4Interface == null || m_targets4Interface.Count == 0)
		{
			return false;
		}
		return base._0024GlC();
	}

	public int _0024AnC()
	{
		return m_triggerAnnounceProcessId;
	}

	public override bool _0024MLC()
	{
		return true;
	}
}
