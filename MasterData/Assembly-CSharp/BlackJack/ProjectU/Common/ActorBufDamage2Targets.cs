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

	protected override void _0024ikC()
	{
		_0024PM();
	}

	protected void _0024PM()
	{
		List<BattleActorBase> list = _0024JkC();
		if (!_0024clC() || list == null || list.Count <= 1)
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
		ActorSkillBase actorSkillBase = m_owner._0024VIC(8053, this);
		actorSkillBase._0024FdA(_0024XKC());
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024gdA(_0024yKC());
		actorSkillBase._0024GdA((int)(long)(new Fix64(_0024YKC()) * fix * _0024ClC()));
		actorSkillBase._0024IdA(_0024zKC());
		actorSkillBase._0024jdA(_0024ZKC());
		for (int i = 0; i < 8; i++)
		{
			actorSkillBase._0024idA((SkillDamageFactorType)i, (int)(long)(new Fix64(_0024blC((SkillDamageFactorType)i)) * fix * _0024ClC()));
		}
		actorSkillBase._0024RdA(m_centerGridForSeveralAoeSkill);
		actorSkillBase._0024sdA(m_centerEfxGridForSeveralAoeSkill);
		actorSkillBase._0024SdA(m_lookAtTargetGrid);
		if (_0024BlC())
		{
			actorSkillBase._0024tdA();
		}
		if (_1)
		{
			_0024AlC(_1);
		}
		_0024alC(actorSkillBase, _1);
		if (_1 == null || !_1.Any())
		{
			return;
		}
		int num = _0024DlC();
		if (num <= 0)
		{
			return;
		}
		foreach (BattleActorBase item in _1)
		{
			item._0024EGC(num, 1, -1, BufSrcType.BuffApply, m_owner, actorSkillBase, null, this);
		}
	}

	protected virtual void _0024alC(ActorSkillBase _1, IEnumerable<BattleActorBase> _1)
	{
		_1._0024SSC(null, _1);
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
		m_centerGridForSeveralAoeSkill = Grid2D.Null;
		m_centerEfxGridForSeveralAoeSkill = Grid2D.Null;
		m_lookAtTargetGrid = Grid2D.Null;
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected virtual void _0024AlC(IEnumerable<BattleActorBase> _1)
	{
		int num = _0024dlC();
		if (num > 0 && _1 != null && _1.Any())
		{
			Grid2D grid2D = _1.First()._0024lFC();
			m_owner._0024jab(m_owner, grid2D, _1: true, num);
		}
	}

	public int _0024blC(SkillDamageFactorType _1)
	{
		return m_skillDamageFactorProvider._0024blC(_1);
	}

	protected virtual bool _0024BlC()
	{
		return false;
	}

	protected virtual bool _0024clC()
	{
		return false;
	}

	protected abstract SkillDamageType _0024XKC();

	protected abstract ActorSign _0024yKC();

	protected abstract int _0024YKC();

	protected abstract int _0024zKC();

	protected abstract int _0024ZKC();

	protected virtual Fix64 _0024ClC()
	{
		return Fix64.One;
	}

	protected virtual int _0024dlC()
	{
		return 0;
	}

	protected virtual int _0024DlC()
	{
		return -1;
	}
}
