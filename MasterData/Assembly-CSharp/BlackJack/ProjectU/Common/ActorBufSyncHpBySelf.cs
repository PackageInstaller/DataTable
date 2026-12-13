using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufSyncHpBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufSyncHpBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024RT(), _0024sT(), _0024ST());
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
		int num = 0;
		List<BattleActorBase> list = new List<BattleActorBase>();
		if (_0024rT() == 0)
		{
			num = m_owner.GetHpPercent();
			list.AddRange(_0024JkC());
		}
		else
		{
			num = _0024JkC().First().GetHpPercent();
			list.Add(m_owner);
		}
		this._0024fU(new Fix64(num), list, _1: false);
	}

	private int _0024rT()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024RT()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024sT()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024ST()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
