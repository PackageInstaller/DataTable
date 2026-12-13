using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkill4MonsterRefiner : BattleActorCompSkill4Char
{
	protected ActorSkillBase m_spellEffectSkill;

	protected MonsterRefinerDiscoverCtx m_discoverCtx;

	public BattleActorCompSkill4MonsterRefiner(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override ActorSkillBase _0024BHC(int _1)
	{
		_0024TX(_1);
		return _0024tX(_1);
	}

	private ActorSkillBase _0024tX(int _1)
	{
		ActorSkillBase actorSkillBase = _0024thC(_1);
		if (actorSkillBase == null)
		{
			actorSkillBase = ActorSkillFactory._0024xfA(_1, m_owner._0024usC());
			if (actorSkillBase != null)
			{
				_0024Vx(actorSkillBase);
			}
		}
		return actorSkillBase;
	}

	private void _0024TX(int _1)
	{
		if (m_spellEffectSkill == null || m_spellEffectSkill._0024XsC() != _1)
		{
			ActorSkillBase actorSkillBase = _0024thC(_1);
			if (actorSkillBase != null)
			{
				_0024wx(actorSkillBase);
			}
		}
	}

	public override void _0024cHC(int _1)
	{
	}

	public void _0024uX(int _1)
	{
		if (m_spellEffectSkill == null || m_spellEffectSkill._0024XsC() != _1)
		{
			m_spellEffectSkill = _0024BHC(_1);
		}
	}

	public ActorSkillBase _0024UX()
	{
		return m_spellEffectSkill;
	}

	public void _0024vX(int _1)
	{
		m_discoverCtx = new MonsterRefinerDiscoverCtx();
		m_discoverCtx.m_effectId = _1;
		m_discoverCtx.m_randomSeed = m_owner._0024qsC()._0024Pfd(int.MaxValue);
	}

	public bool _0024VX()
	{
		return m_discoverCtx != null;
	}

	public int _0024wX()
	{
		if (m_discoverCtx != null)
		{
			return m_discoverCtx.m_effectId;
		}
		return 0;
	}

	public void _0024WX()
	{
		if (m_discoverCtx != null)
		{
			m_discoverCtx.m_randomSeed = m_owner._0024qsC()._0024Pfd(int.MaxValue);
		}
	}

	public List<int> _0024xX()
	{
		if (m_discoverCtx == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		ControllerId controllerId = m_owner._0024rsC()._0024GFC()._0024oHA();
		ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(m_discoverCtx.m_effectId);
		return m_owner._0024qsC()._0024DDd(controllerId, m_discoverCtx.m_randomSeed, configDataSouShenEffectInfo);
	}
}
