using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageBySelfHurtAfterCastSkill : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufDamageBySelfHurtAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Kn(), _0024ln(), _0024Ln());
	}

	protected override void _0024ikC()
	{
		int num = _0024kn();
		ActorBufTriggerHelper._0024cU(m_owner, _0024JkC(), m_srcSkill, num);
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		if (_0024JkC().Count > 0)
		{
			return _0024kn() > 0;
		}
		return false;
	}

	private int _0024kn()
	{
		return ActorBufTriggerHelper._0024eU(m_owner);
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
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
