using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAttachBuf2Targets : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected virtual bool IsParallelAttach => false;

	protected ActorBufAttachBuf2Targets(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		_0024ak();
	}

	protected override bool _0024jkC()
	{
		if (m_confInfo.GroundBufID > 0)
		{
			return true;
		}
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		m_owner._0024Cab();
		BattleActorChar battleActorChar = null;
		if (_0024OkC())
		{
			battleActorChar = m_owner;
		}
		else
		{
			battleActorChar = ((_0024bl() != null) ? _0024bl() : m_owner);
		}
		ActorBufTriggerHelper._0024xu(_0024JkC(), _0024NkC(), _0024okC(), -1, BufSrcType.BuffApply, battleActorChar, null, this, IsParallelAttach, IsBreakWhenOwnerIsDead);
		if (m_confInfo.IsBatchAttachBuf == 1)
		{
			m_owner._0024RZA(m_owner, 1f);
		}
		m_owner._0024Cab();
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected void _0024ak()
	{
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected abstract int _0024NkC();

	protected abstract int _0024okC();

	protected virtual bool _0024OkC()
	{
		return false;
	}
}
