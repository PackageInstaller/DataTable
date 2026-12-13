using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDamage2Targets(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1), ISkillDamageFactorProvider
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected DefaultSkillDamageFactorProvider m_skillDamageFactorProvider = new DefaultSkillDamageFactorProvider();

	protected Grid2D m_centerGridForSeveralAoeSkill = Grid2D.Null;

	protected Grid2D m_centerEfxGridForSeveralAoeSkill = Grid2D.Null;

	protected Grid2D m_lookAtTargetGrid = Grid2D.Null;

	protected override void _0024LFC()
	{
		_0024PM();
	}

	protected void _0024PM()
	{
		List<BattleActorBase> list = _0024nFC();
		if (!_0024FGC() || list == null || list.Count <= 1)
		{
			_0024qM(list);
			return;
		}
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		foreach (BattleActorBase item in list)
		{
			list2.Clear();
			list2.Add(item);
			_0024qM(list2);
		}
	}

	protected void _0024qM(IEnumerable<BattleActorBase> _1, bool _1 = true)
	{
		ActorSkillBase actorSkillBase = m_owner._0024ZeC(8053, this);
		actorSkillBase._0024idA(_0024bGC());
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024IdA(_0024BGC());
		actorSkillBase._0024jdA((int)(long)(new Fix64(_0024cGC()) * fix * _0024gGC()));
		actorSkillBase._0024ldA(_0024CGC());
		actorSkillBase._0024LdA(_0024dGC());
		for (int i = 0; i < 8; i++)
		{
			actorSkillBase._0024KdA((SkillDamageFactorType)i, (int)(long)(new Fix64(_0024EGC((SkillDamageFactorType)i)) * fix * _0024gGC()));
		}
		actorSkillBase._0024udA(m_centerGridForSeveralAoeSkill);
		actorSkillBase._0024UdA(m_centerEfxGridForSeveralAoeSkill);
		actorSkillBase._0024vdA(m_lookAtTargetGrid);
		if (_0024fGC())
		{
			actorSkillBase._0024VdA();
		}
		if (_1)
		{
			_0024eGC(_1);
		}
		_0024DGC(actorSkillBase, _1);
		if (_1 == null || !_1.Any())
		{
			return;
		}
		int num = _0024hGC();
		if (num <= 0)
		{
			return;
		}
		foreach (BattleActorBase item in _1)
		{
			item._0024jcC(num, 1, -1, BufSrcType.BuffApply, m_owner, actorSkillBase, null, this);
		}
	}

	protected virtual void _0024DGC(ActorSkillBase _1, IEnumerable<BattleActorBase> _1)
	{
		_1._0024VoC(null, _1);
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
		m_centerGridForSeveralAoeSkill = Grid2D.Null;
		m_centerEfxGridForSeveralAoeSkill = Grid2D.Null;
		m_lookAtTargetGrid = Grid2D.Null;
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected virtual void _0024eGC(IEnumerable<BattleActorBase> _1)
	{
		int num = _0024GGC();
		if (num > 0 && _1 != null && _1.Any())
		{
			Grid2D grid2D = _1.First()._0024pbC();
			m_owner._0024Hab(m_owner, grid2D, _1: true, num);
		}
	}

	public int _0024EGC(SkillDamageFactorType _1)
	{
		return m_skillDamageFactorProvider._0024EGC(_1);
	}

	protected virtual bool _0024fGC()
	{
		return false;
	}

	protected virtual bool _0024FGC()
	{
		return false;
	}

	protected abstract SkillDamageType _0024bGC();

	protected abstract ActorSign _0024BGC();

	protected abstract int _0024cGC();

	protected abstract int _0024CGC();

	protected abstract int _0024dGC();

	protected virtual Fix64 _0024gGC()
	{
		return Fix64.One;
	}

	protected virtual int _0024GGC()
	{
		return 0;
	}

	protected virtual int _0024hGC()
	{
		return -1;
	}
}
