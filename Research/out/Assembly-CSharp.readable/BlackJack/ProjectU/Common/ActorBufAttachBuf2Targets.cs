using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAttachBuf2Targets : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected virtual bool IsParallelAttach => false;

	protected ActorBufAttachBuf2Targets(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		_0024ak();
	}

	protected override bool _0024GlC()
	{
		if (m_confInfo.GroundBufID > 0)
		{
			return true;
		}
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		m_owner._0024hAb();
		BattleActorChar battleActorChar = null;
		ActorBufTriggerHelper._0024Yu(p6: (!_0024mlC()) ? ((_0024bl() != null) ? _0024bl() : m_owner) : m_owner, p1: _0024hlC(), p2: _0024llC(), p3: _0024LlC(), p4: -1, p5: BufSrcType.BuffApply, p7: null, p8: this, p9: IsParallelAttach, p10: IsBreakWhenOwnerIsDead);
		if (m_confInfo.IsBatchAttachBuf == 1)
		{
			m_owner._0024wab(m_owner, 1f);
		}
		m_owner._0024hAb();
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected void _0024ak()
	{
		m_bufEffectTargetsCollector._0024smC();
	}

	protected abstract int _0024llC();

	protected abstract int _0024LlC();

	protected virtual bool _0024mlC()
	{
		return false;
	}
}
