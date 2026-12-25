using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkill4MonsterRefiner : BattleActorCompSkill4Char
{
	protected ActorSkillBase m_spellEffectSkill;

	protected MonsterRefinerDiscoverCtx m_discoverCtx;

	public BattleActorCompSkill4MonsterRefiner(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override ActorSkillBase _0024XiC(int p1)
	{
		_0024wX(p1);
		return _0024VX(p1);
	}

	private ActorSkillBase _0024VX(int p1)
	{
		ActorSkillBase actorSkillBase = _0024piC(p1);
		if (actorSkillBase == null)
		{
			actorSkillBase = ActorSkillFactory._0024CFA(p1, m_owner._0024StC());
			if (actorSkillBase != null)
			{
				_0024yx(actorSkillBase);
			}
		}
		return actorSkillBase;
	}

	private void _0024wX(int p1)
	{
		if (m_spellEffectSkill == null || m_spellEffectSkill._0024wtC() != p1)
		{
			ActorSkillBase actorSkillBase = _0024piC(p1);
			if (actorSkillBase != null)
			{
				_0024Yx(actorSkillBase);
			}
		}
	}

	public override void _0024yiC(int p1)
	{
	}

	public void _0024WX(int p1)
	{
		if (m_spellEffectSkill == null || m_spellEffectSkill._0024wtC() != p1)
		{
			m_spellEffectSkill = _0024XiC(p1);
		}
	}

	public ActorSkillBase _0024xX()
	{
		return m_spellEffectSkill;
	}

	public void _0024XX(int p1)
	{
		m_discoverCtx = new MonsterRefinerDiscoverCtx();
		m_discoverCtx.m_effectId = p1;
		m_discoverCtx.m_randomSeed = m_owner._0024OtC()._0024Rgd(int.MaxValue);
	}

	public bool _0024yX()
	{
		return m_discoverCtx != null;
	}

	public int _0024YX()
	{
		if (m_discoverCtx != null)
		{
			return m_discoverCtx.m_effectId;
		}
		return 0;
	}

	public void _0024zX()
	{
		if (m_discoverCtx != null)
		{
			m_discoverCtx.m_randomSeed = m_owner._0024OtC()._0024Rgd(int.MaxValue);
		}
	}

	public List<int> _0024ZX()
	{
		if (m_discoverCtx == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		ControllerId p = m_owner._0024PtC()._0024cGC()._0024CiA();
		ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(m_discoverCtx.m_effectId);
		return m_owner._0024OtC()._0024FEd(p, m_discoverCtx.m_randomSeed, configDataSouShenEffectInfo);
	}
}
