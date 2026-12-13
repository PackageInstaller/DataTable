using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveBySelfWithTargets : ActorBufPassiveMove4Targets, IActorBufPassiveMoveActionProcess
{
	protected BattleActorBase m_srcActor4Interface;

	protected List<BattleActorBase> m_targets4Interface;

	protected ActorBufPassiveMoveBySelfWithTargets(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ZLC()
	{
		if (m_passiveMoveCenterActor != null)
		{
			m_passiveMoveCenterGrid = m_passiveMoveCenterActor._0024SFC();
		}
	}

	public override List<BattleActorBase> _0024JkC()
	{
		if (m_targets4Interface == null)
		{
			return EnumerableEmptyRefs.EmptyActorList;
		}
		return m_targets4Interface;
	}

	protected override PassiveMoveType _0024amC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024AmC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024bmC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int? _0024BmC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int? _0024cmC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override bool _0024CmC()
	{
		return m_confInfo.FuncParams.get_Item(5) > 0;
	}

	protected override void _0024KkC()
	{
		if (m_srcBuf is IActorBufWithSrcAndTargets actorBufWithSrcAndTargets)
		{
			m_srcActor4Interface = actorBufWithSrcAndTargets._0024tKC();
			m_targets4Interface = actorBufWithSrcAndTargets._0024TKC();
		}
		m_passiveMoveCenterActor = m_srcActor4Interface as BattleActorChar;
		_0024ZLC();
	}

	protected override bool _0024jkC()
	{
		if (m_srcActor4Interface == null || m_targets4Interface == null || m_targets4Interface.Count == 0)
		{
			return false;
		}
		return base._0024jkC();
	}

	public int _0024dmC()
	{
		return m_triggerAnnounceProcessId;
	}

	public override bool _0024pKC()
	{
		return true;
	}
}
