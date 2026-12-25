using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReduceBufLvl : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufReduceBufLvl(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		base._0024flC();
		if (_0024zQ() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024ZQ(), _0024ar());
		}
	}

	private int _0024zQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024ZQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024ar()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024Ar()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024br()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		foreach (BattleActorBase item in _0024hlC())
		{
			ActorBufBase actorBufBase = item._0024ihC(_0024Ar());
			if (actorBufBase != null)
			{
				item._0024cHC(actorBufBase, _0024br());
			}
		}
	}
}
