using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDamageBySelfByShieldBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufDamageBySelfByShieldBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Dn(), _0024en(), _0024En());
	}

	protected override void _0024LFC()
	{
		int num = _0024dn();
		ActorBufTriggerHelper._0024CU(m_owner, _0024nFC(), m_srcSkill, num);
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		if (_0024dn() > 0)
		{
			return base._0024MFC();
		}
		return false;
	}

	private int _0024dn()
	{
		return (int)((long)m_owner._0024BfC() * (long)_0024fn() / 10000);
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
