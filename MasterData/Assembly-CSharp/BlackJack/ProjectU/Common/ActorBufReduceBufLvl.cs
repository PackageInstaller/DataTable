using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReduceBufLvl : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufReduceBufLvl(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		base._0024HkC();
		if (_0024yQ() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024YQ(), _0024zQ());
		}
	}

	private int _0024yQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024YQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024zQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024ZQ()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024ar()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		foreach (BattleActorBase item in _0024JkC())
		{
			ActorBufBase actorBufBase = item._0024mgC(_0024ZQ());
			if (actorBufBase != null)
			{
				item._0024gGC(actorBufBase, _0024ar());
			}
		}
	}
}
