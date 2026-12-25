using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDamageBySelfByShieldBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufDamageBySelfByShieldBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Dn(), _0024en(), _0024En());
	}

	protected override void _0024FlC()
	{
		int p = _0024dn();
		ActorBufTriggerHelper._0024DU(m_owner, _0024hlC(), m_srcSkill, p);
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		if (_0024dn() > 0)
		{
			return base._0024GlC();
		}
		return false;
	}

	private int _0024dn()
	{
		return (int)((long)m_owner._0024VkC() * (long)_0024fn() / 10000);
	}

	private int _0024Dn()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024en()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024En()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024fn()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
