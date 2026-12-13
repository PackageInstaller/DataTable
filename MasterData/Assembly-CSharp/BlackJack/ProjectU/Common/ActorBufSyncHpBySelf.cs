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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024sT(), _0024ST(), _0024tT());
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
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

	protected override void _0024LFC()
	{
		int num = 0;
		List<BattleActorBase> list = new List<BattleActorBase>();
		if (_0024RT() == 0)
		{
			num = m_owner.GetHpPercent();
			list.AddRange(_0024nFC());
		}
		else
		{
			num = _0024nFC().First().GetHpPercent();
			list.Add(m_owner);
		}
		this._0024FU(new Fix64(num), list, _1: false);
	}

	private int _0024RT()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024sT()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024ST()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024tT()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
