using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDuplicateBuf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected int m_bufFlow;

	protected ActorBufDuplicateBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		m_bufFlow = 0;
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024qmC(), _0024QmC());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		if (!m_owner._0024iGC())
		{
			return _0024yo().Count > 0;
		}
		return false;
	}

	protected override void _0024FlC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024rmC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024WDb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024rmC()}");
		}
		else
		{
			if (m_owner._0024iGC())
			{
				return;
			}
			if (m_bufFlow == 0)
			{
				m_owner._0024hAb();
				foreach (BattleActorBase item in _0024yo())
				{
					m_owner._0024NHC(item, configDataBufCategorySetInfo.Categories, _0024RmC());
				}
				m_owner._0024hAb();
			}
			else
			{
				if (m_bufFlow != 1)
				{
					return;
				}
				foreach (BattleActorBase item2 in _0024yo())
				{
					item2._0024hAb();
					item2._0024NHC(m_owner, configDataBufCategorySetInfo.Categories, _0024RmC());
					item2._0024hAb();
				}
			}
		}
	}

	public List<BattleActorBase> _0024yo()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected abstract int _0024qmC();

	protected abstract int _0024QmC();

	protected abstract int _0024rmC();

	protected abstract int _0024RmC();
}
