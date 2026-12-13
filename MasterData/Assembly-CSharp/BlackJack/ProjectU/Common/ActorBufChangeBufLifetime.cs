using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufChangeBufLifetime : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufChangeBufLifetime(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		_0024im();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		List<BufCategory> list = new List<BufCategory>();
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Im());
		if (configDataBufCategorySetInfo != null)
		{
			list = configDataBufCategorySetInfo.Categories;
		}
		m_owner._0024bab();
		ActorBufTriggerHelper._0024bU(_0024nFC(), list, _0024jm(), _0024Jm(), _0024km(), _0024Km(), _0024lm(), _0024Lm());
		m_owner._0024bab();
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected void _0024im()
	{
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected int _0024Im()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024jm()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return -1;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Jm()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024km()
	{
		if (m_confInfo.FuncParams.Count <= 3)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024Km()
	{
		if (m_confInfo.FuncParams.Count <= 4)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024lm()
	{
		if (m_confInfo.FuncParams.Count <= 5)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected int _0024Lm()
	{
		if (m_confInfo.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(6);
	}
}
