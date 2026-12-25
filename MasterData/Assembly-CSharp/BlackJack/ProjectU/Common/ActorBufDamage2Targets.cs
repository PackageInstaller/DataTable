using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDamage2Targets(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4), ISkillDamageFactorProvider
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected DefaultSkillDamageFactorProvider m_skillDamageFactorProvider = new DefaultSkillDamageFactorProvider();

	protected Grid2D m_centerGridForSeveralAoeSkill = Grid2D.Null;

	protected Grid2D m_centerEfxGridForSeveralAoeSkill = Grid2D.Null;

	protected Grid2D m_lookAtTargetGrid = Grid2D.Null;

	protected override void _0024FlC()
	{
		_0024PM();
	}

	protected void _0024PM()
	{
		List<BattleActorBase> list = _0024hlC();
		if (!_0024ZLC() || list == null || list.Count <= 1)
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

	protected void _0024qM(IEnumerable<BattleActorBase> p1, bool p2 = true)
	{
		ActorSkillBase actorSkillBase = m_owner._0024RJC(8053, this);
		actorSkillBase._0024KdA(_0024vLC());
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024ldA(_0024VLC());
		actorSkillBase._0024LdA((int)(long)(new Fix64(_0024wLC()) * fix * _0024amC()));
		actorSkillBase._0024NdA(_0024WLC());
		actorSkillBase._0024odA(_0024xLC());
		for (int i = 0; i < 8; i++)
		{
			actorSkillBase._0024ndA((SkillDamageFactorType)i, (int)(long)(new Fix64(_0024YLC((SkillDamageFactorType)i)) * fix * _0024amC()));
		}
		actorSkillBase._0024WdA(m_centerGridForSeveralAoeSkill);
		actorSkillBase._0024xdA(m_centerEfxGridForSeveralAoeSkill);
		actorSkillBase._0024XdA(m_lookAtTargetGrid);
		if (_0024zLC())
		{
			actorSkillBase._0024ydA();
		}
		if (p2)
		{
			_0024yLC(p1);
		}
		_0024XLC(actorSkillBase, p1);
		if (p1 == null || !p1.Any())
		{
			return;
		}
		int num = _0024bmC();
		if (num <= 0)
		{
			return;
		}
		foreach (BattleActorBase item in p1)
		{
			item._0024AHC(num, 1, -1, BufSrcType.BuffApply, m_owner, actorSkillBase, null, this);
		}
	}

	protected virtual void _0024XLC(ActorSkillBase p1, IEnumerable<BattleActorBase> p2)
	{
		p1._0024sTC(null, p2);
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
		m_centerGridForSeveralAoeSkill = Grid2D.Null;
		m_centerEfxGridForSeveralAoeSkill = Grid2D.Null;
		m_lookAtTargetGrid = Grid2D.Null;
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected virtual void _0024yLC(IEnumerable<BattleActorBase> p1)
	{
		int num = _0024AmC();
		if (num > 0 && p1 != null && p1.Any())
		{
			Grid2D p2 = p1.First()._0024GGC();
			m_owner._0024NAb(m_owner, p2, p4: true, num);
		}
	}

	public int _0024YLC(SkillDamageFactorType p1)
	{
		return m_skillDamageFactorProvider._0024YLC(p1);
	}

	protected virtual bool _0024zLC()
	{
		return false;
	}

	protected virtual bool _0024ZLC()
	{
		return false;
	}

	protected abstract SkillDamageType _0024vLC();

	protected abstract ActorSign _0024VLC();

	protected abstract int _0024wLC();

	protected abstract int _0024WLC();

	protected abstract int _0024xLC();

	protected virtual Fix64 _0024amC()
	{
		return Fix64.One;
	}

	protected virtual int _0024AmC()
	{
		return 0;
	}

	protected virtual int _0024bmC()
	{
		return -1;
	}
}
