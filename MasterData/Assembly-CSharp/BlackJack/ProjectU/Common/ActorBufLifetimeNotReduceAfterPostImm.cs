using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufLifetimeNotReduceAfterPostImm : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufLifetimeNotReduceAfterPostImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		_0024Yp();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		List<BufCategory> list = new List<BufCategory>();
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024zp());
		if (configDataBufCategorySetInfo != null)
		{
			list = configDataBufCategorySetInfo.Categories;
		}
		ActorBufTriggerHelper._0024BU(_0024nFC(), list, _0024Zp(), _0024aP());
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected void _0024Yp()
	{
		m_bufEffectTargetsCollector._0024yGC();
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
