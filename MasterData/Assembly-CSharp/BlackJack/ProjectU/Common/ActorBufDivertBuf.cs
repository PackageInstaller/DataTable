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

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024MlC(), _0024nlC());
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
			return _0024Jo().Count > 0;
		}
		return false;
	}

	protected override void _0024ikC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024NlC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024rdb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024NlC()}");
		}
		else
		{
			if (m_owner._0024MFC())
			{
				return;
			}
			int num = _0024olC();
			int num2 = 0;
			int num3 = _0024OlC();
			int num4 = _0024plC();
			int num5 = _0024PlC();
			if (m_bufFlow == 0)
			{
				m_owner._0024Cab();
				foreach (BattleActorBase item in _0024Jo())
				{
					int num6 = m_owner._0024sGC(item, configDataBufCategorySetInfo.Categories, num);
					if (num6 > 0 && num3 >= 0)
					{
						item._0024EGC(num3, num6, -1, BufSrcType.BuffApply, m_owner, null, null, this);
					}
					num2 += num6;
				}
				m_owner._0024Cab();
				if (num2 >= num && num4 >= 0)
				{
					m_owner._0024EGC(num4, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				if (num2 > 0 && num5 > 0)
				{
					m_owner._0024EGC(num5, num2, -1, BufSrcType.BuffApply, m_owner, null, null, this);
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
					item2._0024Cab();
					int num7 = item2._0024sGC(m_owner, configDataBufCategorySetInfo.Categories, num);
					if (num7 >= num && num4 >= 0)
					{
						item2._0024EGC(num4, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
					}
					num2 += num7;
					item2._0024Cab();
				}
				if (num2 > 0 && num3 >= 0)
				{
					m_owner._0024EGC(num3, num2, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				if (num2 > 0 && num5 > 0)
				{
					m_owner._0024EGC(num5, num2, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
			}
		}
	}

	public List<BattleActorBase> _0024Jo()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected abstract int _0024MlC();

	protected abstract int _0024nlC();

	protected abstract int _0024NlC();

	protected abstract int _0024olC();

	protected virtual int _0024OlC()
	{
		return -1;
	}

	protected virtual int _0024plC()
	{
		return -1;
	}

	protected virtual int _0024PlC()
	{
		return -1;
	}
}
