using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDivertBuf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected int m_bufFlow;

	protected ActorBufDivertBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		m_bufFlow = 0;
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024kmC(), _0024KmC());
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
			return _0024Jo().Count > 0;
		}
		return false;
	}

	protected override void _0024FlC()
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024lmC());
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024WDb($"UnValid BuffCategory:ID:{m_confInfo.ID} Cat:{_0024lmC()}");
		}
		else
		{
			if (m_owner._0024iGC())
			{
				return;
			}
			int num = _0024LmC();
			int num2 = 0;
			int num3 = _0024mmC();
			int num4 = _0024MmC();
			int num5 = _0024nmC();
			if (m_bufFlow == 0)
			{
				m_owner._0024hAb();
				foreach (BattleActorBase item in _0024Jo())
				{
					int num6 = m_owner._0024cIe(item, configDataBufCategorySetInfo.Categories, num);
					if (num6 > 0 && num3 >= 0)
					{
						item._0024AHC(num3, num6, -1, BufSrcType.BuffApply, m_owner, null, null, this);
					}
					num2 += num6;
				}
				m_owner._0024hAb();
				if (num2 >= num && num4 >= 0)
				{
					m_owner._0024AHC(num4, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				if (num2 > 0 && num5 > 0)
				{
					m_owner._0024AHC(num5, num2, -1, BufSrcType.BuffApply, m_owner, null, null, this);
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
					item2._0024hAb();
					int num7 = item2._0024cIe(m_owner, configDataBufCategorySetInfo.Categories, num);
					if (num7 >= num && num4 >= 0)
					{
						item2._0024AHC(num4, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
					}
					num2 += num7;
					item2._0024hAb();
				}
				if (num2 > 0 && num3 >= 0)
				{
					m_owner._0024AHC(num3, num2, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				if (num2 > 0 && num5 > 0)
				{
					m_owner._0024AHC(num5, num2, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
			}
		}
	}

	public List<BattleActorBase> _0024Jo()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected abstract int _0024kmC();

	protected abstract int _0024KmC();

	protected abstract int _0024lmC();

	protected abstract int _0024LmC();

	protected virtual int _0024mmC()
	{
		return -1;
	}

	protected virtual int _0024MmC()
	{
		return -1;
	}

	protected virtual int _0024nmC()
	{
		return -1;
	}
}
