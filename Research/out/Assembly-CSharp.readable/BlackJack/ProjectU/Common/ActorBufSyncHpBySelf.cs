using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufSyncHpBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufSyncHpBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024tT(), _0024TT(), _0024uT());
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
		int num = 0;
		List<BattleActorBase> list = new List<BattleActorBase>();
		if (_0024ST() == 0)
		{
			num = m_owner.GetHpPercent();
			list.AddRange(_0024hlC());
		}
		else
		{
			num = _0024hlC().First().GetHpPercent();
			list.Add(m_owner);
		}
		this._0024GU(new Fix64(num), list, p4: false);
	}

	private int _0024ST()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024tT()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024TT()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024uT()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
