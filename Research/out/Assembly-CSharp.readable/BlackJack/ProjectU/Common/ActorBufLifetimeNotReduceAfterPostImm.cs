using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufLifetimeNotReduceAfterPostImm : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufLifetimeNotReduceAfterPostImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		_0024Yp();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		List<BufCategory> p = new List<BufCategory>();
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024zp());
		if (configDataBufCategorySetInfo != null)
		{
			p = configDataBufCategorySetInfo.Categories;
		}
		ActorBufTriggerHelper._0024CU(_0024hlC(), p, _0024Zp(), _0024aP());
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected void _0024Yp()
	{
		m_bufEffectTargetsCollector._0024smC();
	}

	protected int _0024zp()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Zp()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return -1;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024aP()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}
}
