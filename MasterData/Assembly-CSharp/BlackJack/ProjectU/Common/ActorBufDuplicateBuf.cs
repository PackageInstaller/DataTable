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

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024SlC(), _0024tlC());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		if (!m_owner._0024MFC())
		{
			return _0024yo().Count > 0;
		}
		return false;
	}

	protected override void _0024ikC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024TlC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024rdb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024TlC()}");
		}
		else
		{
			if (m_owner._0024MFC())
			{
				return;
			}
			if (m_bufFlow == 0)
			{
				m_owner._0024Cab();
				foreach (BattleActorBase item in _0024yo())
				{
					m_owner._0024RGC(item, configDataBufCategorySetInfo.Categories, _0024ulC());
				}
				m_owner._0024Cab();
			}
			else
			{
				if (m_bufFlow != 1)
				{
					return;
				}
				foreach (BattleActorBase item2 in _0024yo())
				{
					item2._0024Cab();
					item2._0024RGC(m_owner, configDataBufCategorySetInfo.Categories, _0024ulC());
					item2._0024Cab();
				}
			}
		}
	}

	public List<BattleActorBase> _0024yo()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected abstract int _0024SlC();

	protected abstract int _0024tlC();

	protected abstract int _0024TlC();

	protected abstract int _0024ulC();
}
