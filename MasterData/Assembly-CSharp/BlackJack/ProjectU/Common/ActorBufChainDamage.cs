using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufChainDamage : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected DefaultSkillDamageFactorProvider m_skillDamageFactorProvider = new DefaultSkillDamageFactorProvider();

	protected readonly List<BattleActorBase> m_allChainTargets = new List<BattleActorBase>();

	protected int m_effectInstanceId;

	public ActorBufChainDamage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(8));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(9));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(10));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(11));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(12));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(13));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, m_confInfo.FuncParams.get_Item(14));
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	protected override void _0024HkC()
	{
		int num = _0024vL();
		int num2 = _0024VL();
		int num3 = _0024wL();
		if (num == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySkillTarget(this, num2, num3);
		}
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		m_effectInstanceId = _0024cm();
		int num = _0024bm();
		List<BattleActorBase> list = _0024JkC();
		for (int i = 0; i < num; i++)
		{
			list = _0024TL(list);
			if (list.Count == 0)
			{
				break;
			}
		}
	}

	protected List<BattleActorBase> _0024TL(List<BattleActorBase> _1)
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		_0024UL(m_allChainTargets, _1);
		_0024UL(list, _1);
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		foreach (BattleActorBase item in _1)
		{
			ActorBufEffectTargetsCollectorByTargetActor actorBufEffectTargetsCollectorByTargetActor = new ActorBufEffectTargetsCollectorByTargetActor(this, item, item, _0024WL(), _0024ZL(), _0024wL());
			actorBufEffectTargetsCollectorByTargetActor._0024RkC();
			actorBufEffectTargetsCollectorByTargetActor._0024UlC();
			List<BattleActorBase> list3 = actorBufEffectTargetsCollectorByTargetActor._0024vlC();
			for (int num = list3.Count - 1; num >= 0; num--)
			{
				BattleActorBase battleActorBase = list3.get_Item(num);
				if (Grid2D._0024bfb(battleActorBase._0024lFC(), item._0024lFC()) && battleActorBase._0024AFC() != item._0024AFC())
				{
					list3.RemoveAt(num);
				}
			}
			_0024UL(m_allChainTargets, list3, list2);
			_0024UL(list, list3);
		}
		_0024uL(list, _1);
		return list2;
	}

	protected void _0024uL(List<BattleActorBase> _1, List<BattleActorBase> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		m_owner._0024wab(_1: true);
		int num = _0024cm();
		if (num > 0 && _1.Count > 0)
		{
			foreach (BattleActorBase item in _1)
			{
				m_owner._0024KAb(item._0024lFC(), num, m_effectInstanceId, 0.5f);
				m_effectInstanceId++;
			}
		}
		ActorSkillBase actorSkillBase = null;
		if (_0024Bm())
		{
			actorSkillBase = m_owner._0024VIC(8053, this);
			actorSkillBase._0024FdA(_0024xL());
			Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
			actorSkillBase._0024gdA(_0024XL());
			actorSkillBase._0024GdA((int)(long)(new Fix64(_0024yL()) * fix * _0024Cm()));
			actorSkillBase._0024IdA(_0024YL());
			actorSkillBase._0024jdA(_0024zL());
			for (int i = 0; i < 8; i++)
			{
				actorSkillBase._0024idA((SkillDamageFactorType)i, (int)(long)(new Fix64(_0024dm((SkillDamageFactorType)i)) * fix * _0024Cm()));
			}
			actorSkillBase._0024SSC(null, _1);
		}
		m_owner._0024wab(_1: false);
		int num2 = _0024am();
		int num3 = _0024Am();
		if (num2 <= 0)
		{
			return;
		}
		foreach (BattleActorBase item2 in _1)
		{
			item2._0024EGC(num2, num3, -1, BufSrcType.BuffApply, m_owner, actorSkillBase, null, this);
		}
	}

	protected void _0024UL(List<BattleActorBase> _1, List<BattleActorBase> _1, List<BattleActorBase> _1 = null)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!_1.Contains(item))
			{
				_1.Add(item);
				_1?.Add(item);
			}
		}
	}

	protected int _0024vL()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024VL()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024wL()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024WL()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected SkillDamageType _0024xL()
	{
		return (SkillDamageType)m_confInfo.FuncParams.get_Item(4);
	}

	protected ActorSign? _0024XL()
	{
		return (ActorSign)m_confInfo.FuncParams.get_Item(5);
	}

	public override bool _0024ykC()
	{
		return m_confInfo.FuncParams.get_Item(6) == 1;
	}

	protected int _0024yL()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	protected int _0024YL()
	{
		return m_confInfo.FuncParams.get_Item(15);
	}

	protected int _0024zL()
	{
		return m_confInfo.FuncParams.get_Item(16);
	}

	public override bool _0024YkC()
	{
		return m_confInfo.FuncParams.get_Item(17) == 1;
	}

	protected int _0024ZL()
	{
		return m_confInfo.FuncParams.get_Item(18);
	}

	protected int _0024am()
	{
		return m_confInfo.FuncParams.get_Item(19);
	}

	protected int _0024Am()
	{
		return m_confInfo.FuncParams.get_Item(20);
	}

	protected int _0024bm()
	{
		int num = m_confInfo.FuncParams.get_Item(21);
		if (num < 0)
		{
			return int.MaxValue;
		}
		return num;
	}

	protected bool _0024Bm()
	{
		return m_confInfo.FuncParams.get_Item(22) > 0;
	}

	protected int _0024cm()
	{
		if (m_confInfo.FuncParams.Count > 23)
		{
			return m_confInfo.FuncParams.get_Item(23);
		}
		return 0;
	}

	protected Fix64 _0024Cm()
	{
		return Fix64.One;
	}

	public int _0024dm(SkillDamageFactorType _1)
	{
		return m_skillDamageFactorProvider._0024blC(_1);
	}
}
