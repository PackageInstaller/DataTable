using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufBanlanceHp : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufBanlanceHp(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		list.Add(m_owner);
		int num = m_owner.GetHpPercent();
		int num2 = 1;
		foreach (BattleActorBase item in _0024hlC())
		{
			num2++;
			num += item.GetHpPercent();
			list.Add(item);
		}
		Fix64 p = new Fix64(num) / new Fix64(num2);
		this._0024GU(p, list, p4: false);
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024RK(), _0024sK(), _0024SK());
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

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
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
