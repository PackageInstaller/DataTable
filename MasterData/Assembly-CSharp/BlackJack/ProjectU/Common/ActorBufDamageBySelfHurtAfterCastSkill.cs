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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Kn(), _0024ln(), _0024Ln());
	}

	protected override void _0024LFC()
	{
		int num = _0024kn();
		ActorBufTriggerHelper._0024CU(m_owner, _0024nFC(), m_srcSkill, num);
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		if (_0024nFC().Count > 0)
		{
			return _0024kn() > 0;
		}
		return false;
	}

	private int _0024kn()
	{
		return ActorBufTriggerHelper._0024EU(m_owner);
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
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
