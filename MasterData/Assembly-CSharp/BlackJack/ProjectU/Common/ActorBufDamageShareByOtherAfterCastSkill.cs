using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageShareByOtherAfterCastSkill : ActorBufTriggerable, IActorBufModifyDamageValueBySkillCanBeATriggerSrc
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected int? m_cachedDamageValue;

	protected int m_cachedMaxHp;

	public ActorBufDamageShareByOtherAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024oN(), _0024ON(), _0024pN());
	}

	public int _0024hmC(int p1)
	{
		m_cachedMaxHp = m_owner._0024UGC();
		if (!m_cachedDamageValue.HasValue)
		{
			m_cachedDamageValue = p1;
		}
		else
		{
			m_cachedDamageValue += p1;
		}
		Fix64 fix = new Fix64(p1) * (new Fix64(_0024MN()) / Formula.Fix64_10000);
		if (fix < Fix64.One)
		{
			fix = Fix64.One;
		}
		return (int)(long)fix;
	}

	protected override void _0024FlC()
	{
		int num;
		if (m_cachedDamageValue.HasValue)
		{
			num = m_cachedDamageValue.Value;
			m_cachedDamageValue = null;
		}
		else
		{
			num = _0024nN();
		}
		if (num > 0)
		{
			Fix64 fix = new Fix64(num) * (new Fix64(_0024NN()) / Formula.Fix64_10000);
			if (fix < Fix64.One)
			{
				fix = Fix64.One;
			}
			int num2 = (int)(long)fix;
			if (m_cachedMaxHp == 0)
			{
				m_cachedMaxHp = m_owner._0024UGC();
			}
			if (num2 > m_cachedMaxHp)
			{
				num2 = m_cachedMaxHp;
			}
			m_cachedMaxHp = 0;
			ActorBufTriggerHelper._0024DU(m_owner, _0024hlC(), m_srcSkill, num2);
		}
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		if (_0024hlC().Count > 0)
		{
			return _0024nN() > 0;
		}
		return false;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	private int _0024MN()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024nN()
	{
		return ActorBufTriggerHelper._0024FU(m_owner);
	}

	private int _0024NN()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024oN()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024ON()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024pN()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
