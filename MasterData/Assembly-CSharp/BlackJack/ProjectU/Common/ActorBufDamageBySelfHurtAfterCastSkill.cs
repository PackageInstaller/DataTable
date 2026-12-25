using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageBySelfHurtAfterCastSkill : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufDamageBySelfHurtAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Kn(), _0024ln(), _0024Ln());
	}

	protected override void _0024FlC()
	{
		int p = _0024kn();
		ActorBufTriggerHelper._0024DU(m_owner, _0024hlC(), m_srcSkill, p);
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		if (_0024hlC().Count > 0)
		{
			return _0024kn() > 0;
		}
		return false;
	}

	private int _0024kn()
	{
		return ActorBufTriggerHelper._0024FU(m_owner);
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	private int _0024Kn()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024ln()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Ln()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
