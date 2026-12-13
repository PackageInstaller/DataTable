using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufBanlanceHp : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufBanlanceHp(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		list.Add(m_owner);
		int num = m_owner.GetHpPercent();
		int num2 = 1;
		foreach (BattleActorBase item in _0024nFC())
		{
			num2++;
			num += item.GetHpPercent();
			list.Add(item);
		}
		Fix64 fix = new Fix64(num) / new Fix64(num2);
		this._0024FU(fix, list, _1: false);
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024RK(), _0024sK(), _0024SK());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	private int _0024RK()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024sK()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024SK()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
