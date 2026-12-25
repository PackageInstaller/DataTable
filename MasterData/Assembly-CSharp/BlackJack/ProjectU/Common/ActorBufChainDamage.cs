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

	public ActorBufChainDamage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(8));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(9));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(10));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(11));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(12));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(13));
		m_skillDamageFactorProvider._0024mhA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, m_confInfo.FuncParams.get_Item(14));
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	protected override void _0024flC()
	{
		int num = _0024vL();
		int p = _0024VL();
		int p2 = _0024wL();
		if (num == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySkillTarget(this, p, p2);
		}
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		m_effectInstanceId = _0024cm();
		int num = _0024bm();
		List<BattleActorBase> list = _0024hlC();
		for (int i = 0; i < num; i++)
		{
			list = _0024TL(list);
			if (list.Count == 0)
			{
				break;
			}
		}
	}

	protected List<BattleActorBase> _0024TL(List<BattleActorBase> p1)
	{
		List<BattleActorBase> p2 = new List<BattleActorBase>();
		_0024UL(m_allChainTargets, p1);
		_0024UL(p2, p1);
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleActorBase item in p1)
		{
			ActorBufEffectTargetsCollectorByTargetActor actorBufEffectTargetsCollectorByTargetActor = new ActorBufEffectTargetsCollectorByTargetActor(this, item, item, _0024WL(), _0024ZL(), _0024wL());
			actorBufEffectTargetsCollectorByTargetActor._0024plC();
			actorBufEffectTargetsCollectorByTargetActor._0024smC();
			List<BattleActorBase> list2 = actorBufEffectTargetsCollectorByTargetActor._0024SmC();
			for (int num = list2.Count - 1; num >= 0; num--)
			{
				BattleActorBase battleActorBase = list2.get_Item(num);
				if (Grid2D._0024hFb(battleActorBase._0024GGC(), item._0024GGC()) && battleActorBase._0024wgC() != item._0024wgC())
				{
					list2.RemoveAt(num);
				}
			}
			_0024UL(m_allChainTargets, list2, list);
			_0024UL(p2, list2);
		}
		_0024uL(p2, p1);
		return list;
	}

	protected void _0024uL(List<BattleActorBase> p1, List<BattleActorBase> p2)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		m_owner._0024Abb(p2: true);
		int num = _0024cm();
		if (num > 0 && p2.Count > 0)
		{
			foreach (BattleActorBase item in p2)
			{
				m_owner._0024Pbb(item._0024GGC(), num, m_effectInstanceId, 0.5f);
				m_effectInstanceId++;
			}
		}
		ActorSkillBase actorSkillBase = null;
		if (_0024Bm())
		{
			actorSkillBase = m_owner._0024RJC(8053, this);
			actorSkillBase._0024KdA(_0024xL());
			Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
			actorSkillBase._0024ldA(_0024XL());
			actorSkillBase._0024LdA((int)(long)(new Fix64(_0024yL()) * fix * _0024Cm()));
			actorSkillBase._0024NdA(_0024YL());
			actorSkillBase._0024odA(_0024zL());
			for (int i = 0; i < 8; i++)
			{
				actorSkillBase._0024ndA((SkillDamageFactorType)i, (int)(long)(new Fix64(_0024dm((SkillDamageFactorType)i)) * fix * _0024Cm()));
			}
			actorSkillBase._0024sTC(null, p1);
		}
		m_owner._0024Abb(p2: false);
		int num2 = _0024am();
		int p3 = _0024Am();
		if (num2 <= 0)
		{
			return;
		}
		foreach (BattleActorBase item2 in p1)
		{
			item2._0024AHC(num2, p3, -1, BufSrcType.BuffApply, m_owner, actorSkillBase, null, this);
		}
	}

	protected void _0024UL(List<BattleActorBase> p1, List<BattleActorBase> p2, List<BattleActorBase> p3 = null)
	{
		foreach (BattleActorBase item in p2)
		{
			if (!p1.Contains(item))
			{
				p1.Add(item);
				p3?.Add(item);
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

	public override bool _0024VlC()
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

	public override bool _0024wlC()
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

	public int _0024dm(SkillDamageFactorType p1)
	{
		return m_skillDamageFactorProvider._0024YLC(p1);
	}
}
