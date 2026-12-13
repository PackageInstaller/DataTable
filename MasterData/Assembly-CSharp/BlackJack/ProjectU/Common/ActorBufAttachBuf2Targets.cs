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

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		_0024ak();
	}

	protected override bool _0024MFC()
	{
		if (m_confInfo.GroundBufID > 0)
		{
			return true;
		}
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		m_owner._0024bab();
		BattleActorChar battleActorChar = null;
		if (_0024sFC())
		{
			battleActorChar = m_owner;
		}
		else
		{
			battleActorChar = ((_0024bl() != null) ? _0024bl() : m_owner);
		}
		ActorBufTriggerHelper._0024Xu(_0024nFC(), _0024rFC(), _0024RFC(), -1, BufSrcType.BuffApply, battleActorChar, null, this, IsParallelAttach, IsBreakWhenOwnerIsDead);
		if (m_confInfo.IsBatchAttachBuf == 1)
		{
			m_owner._0024qZA(m_owner, 1f);
		}
		m_owner._0024bab();
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected void _0024ak()
	{
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected abstract int _0024rFC();

	protected abstract int _0024RFC();

	protected virtual bool _0024sFC()
	{
		return false;
	}
}
