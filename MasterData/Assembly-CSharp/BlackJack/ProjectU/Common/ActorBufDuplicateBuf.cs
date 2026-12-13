using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDuplicateBuf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected int m_bufFlow;

	protected ActorBufDuplicateBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_bufFlow = 0;
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024wGC(), _0024WGC());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		if (!m_owner._0024QbC())
		{
			return _0024yo().Count > 0;
		}
		return false;
	}

	protected override void _0024LFC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024xGC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024Pdb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024xGC()}");
		}
		else
		{
			if (m_owner._0024QbC())
			{
				return;
			}
			if (m_bufFlow == 0)
			{
				m_owner._0024bab();
				foreach (BattleActorBase item in _0024yo())
				{
					m_owner._0024wcC(item, configDataBufCategorySetInfo.Categories, _0024XGC());
				}
				m_owner._0024bab();
			}
			else
			{
				if (m_bufFlow != 1)
				{
					return;
				}
				foreach (BattleActorBase item2 in _0024yo())
				{
					item2._0024bab();
					item2._0024wcC(m_owner, configDataBufCategorySetInfo.Categories, _0024XGC());
					item2._0024bab();
				}
			}
		}
	}

	public List<BattleActorBase> _0024yo()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected abstract int _0024wGC();

	protected abstract int _0024WGC();

	protected abstract int _0024xGC();

	protected abstract int _0024XGC();
}
