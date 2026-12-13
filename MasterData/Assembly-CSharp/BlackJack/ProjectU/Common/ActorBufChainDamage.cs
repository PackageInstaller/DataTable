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
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(8));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(9));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(10));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(11));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(12));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(13));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, m_confInfo.FuncParams.get_Item(14));
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	protected override void _0024lFC()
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

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		m_effectInstanceId = _0024cm();
		int num = _0024bm();
		List<BattleActorBase> list = _0024nFC();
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
			actorBufEffectTargetsCollectorByTargetActor._0024vFC();
			actorBufEffectTargetsCollectorByTargetActor._0024yGC();
			List<BattleActorBase> list3 = actorBufEffectTargetsCollectorByTargetActor._0024YGC();
			for (int num = list3.Count - 1; num >= 0; num--)
			{
				BattleActorBase battleActorBase = list3.get_Item(num);
				if (Grid2D._0024ZEb(battleActorBase._0024pbC(), item._0024pbC()) && battleActorBase._0024EbC() != item._0024EbC())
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
		m_owner._0024Uab(_1: true);
		int num = _0024cm();
		if (num > 0 && _1.Count > 0)
		{
			foreach (BattleActorBase item in _1)
			{
				m_owner._0024jAb(item._0024pbC(), num, m_effectInstanceId, 0.5f);
				m_effectInstanceId++;
			}
		}
		ActorSkillBase actorSkillBase = null;
		if (_0024Bm())
		{
			actorSkillBase = m_owner._0024ZeC(8053, this);
			actorSkillBase._0024idA(_0024xL());
			Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
			actorSkillBase._0024IdA(_0024XL());
			actorSkillBase._0024jdA((int)(long)(new Fix64(_0024yL()) * fix * _0024Cm()));
			actorSkillBase._0024ldA(_0024YL());
			actorSkillBase._0024LdA(_0024zL());
			for (int i = 0; i < 8; i++)
			{
				actorSkillBase._0024KdA((SkillDamageFactorType)i, (int)(long)(new Fix64(_0024dm((SkillDamageFactorType)i)) * fix * _0024Cm()));
			}
			actorSkillBase._0024VoC(null, _1);
		}
		m_owner._0024Uab(_1: false);
		int num2 = _0024am();
		int num3 = _0024Am();
		if (num2 <= 0)
		{
			return;
		}
		foreach (BattleActorBase item2 in _1)
		{
			item2._0024jcC(num2, num3, -1, BufSrcType.BuffApply, m_owner, actorSkillBase, null, this);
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

	public override bool _0024BgC()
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

	public override bool _0024cgC()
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
		return m_skillDamageFactorProvider._0024EGC(_1);
	}
}
