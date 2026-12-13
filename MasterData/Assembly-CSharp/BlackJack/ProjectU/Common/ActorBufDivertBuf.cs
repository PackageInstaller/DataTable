using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDivertBuf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected int m_bufFlow;

	protected ActorBufDivertBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_bufFlow = 0;
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024qGC(), _0024QGC());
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
			return _0024Jo().Count > 0;
		}
		return false;
	}

	protected override void _0024LFC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024rGC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024Pdb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024rGC()}");
		}
		else
		{
			if (m_owner._0024QbC())
			{
				return;
			}
			int num = _0024RGC();
			int num2 = 0;
			int num3 = _0024sGC();
			int num4 = _0024SGC();
			int num5 = _0024tGC();
			if (m_bufFlow == 0)
			{
				m_owner._0024bab();
				foreach (BattleActorBase item in _0024Jo())
				{
					int num6 = m_owner._0024WcC(item, configDataBufCategorySetInfo.Categories, num);
					if (num6 > 0 && num3 >= 0)
					{
						item._0024jcC(num3, num6, -1, BufSrcType.BuffApply, m_owner, null, null, this);
					}
					num2 += num6;
				}
				m_owner._0024bab();
				if (num2 >= num && num4 >= 0)
				{
					m_owner._0024jcC(num4, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				if (num2 > 0 && num5 > 0)
				{
					m_owner._0024jcC(num5, num2, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
			}
			else
			{
				if (m_bufFlow != 1)
				{
					return;
				}
				foreach (BattleActorBase item2 in _0024Jo())
				{
					item2._0024bab();
					int num7 = item2._0024WcC(m_owner, configDataBufCategorySetInfo.Categories, num);
					if (num7 >= num && num4 >= 0)
					{
						item2._0024jcC(num4, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
					}
					num2 += num7;
					item2._0024bab();
				}
				if (num2 > 0 && num3 >= 0)
				{
					m_owner._0024jcC(num3, num2, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				if (num2 > 0 && num5 > 0)
				{
					m_owner._0024jcC(num5, num2, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
			}
		}
	}

	public List<BattleActorBase> _0024Jo()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected abstract int _0024qGC();

	protected abstract int _0024QGC();

	protected abstract int _0024rGC();

	protected abstract int _0024RGC();

	protected virtual int _0024sGC()
	{
		return -1;
	}

	protected virtual int _0024SGC()
	{
		return -1;
	}

	protected virtual int _0024tGC()
	{
		return -1;
	}
}
