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

	public ActorBufDamageShareByOtherAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024oN(), _0024ON(), _0024pN());
	}

	public int _0024JlC(int _1)
	{
		m_cachedMaxHp = m_owner._0024zFC();
		if (!m_cachedDamageValue.HasValue)
		{
			m_cachedDamageValue = _1;
		}
		else
		{
			m_cachedDamageValue += _1;
		}
		Fix64 fix = new Fix64(_1) * (new Fix64(_0024MN()) / Formula.Fix64_10000);
		if (fix < Fix64.One)
		{
			fix = Fix64.One;
		}
		return (int)(long)fix;
	}

	protected override void _0024ikC()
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
				m_cachedMaxHp = m_owner._0024zFC();
			}
			if (num2 > m_cachedMaxHp)
			{
				num2 = m_cachedMaxHp;
			}
			m_cachedMaxHp = 0;
			ActorBufTriggerHelper._0024cU(m_owner, _0024JkC(), m_srcSkill, num2);
		}
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		if (_0024JkC().Count > 0)
		{
			return _0024nN() > 0;
		}
		return false;
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	private int _0024MN()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024nN()
	{
		return ActorBufTriggerHelper._0024eU(m_owner);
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
