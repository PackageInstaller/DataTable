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

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Dn(), _0024en(), _0024En());
	}

	protected override void _0024ikC()
	{
		int num = _0024dn();
		ActorBufTriggerHelper._0024cU(m_owner, _0024JkC(), m_srcSkill, num);
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		if (_0024dn() > 0)
		{
			return base._0024jkC();
		}
		return false;
	}

	private int _0024dn()
	{
		return (int)((long)m_owner._0024XjC() * (long)_0024fn() / 10000);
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
