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

	public override ActorSkillBase _0024gdC(int _1)
	{
		_0024uX(_1);
		return _0024TX(_1);
	}

	private ActorSkillBase _0024TX(int _1)
	{
		ActorSkillBase actorSkillBase = _0024XCC(_1);
		if (actorSkillBase == null)
		{
			actorSkillBase = ActorSkillFactory._0024zfA(_1, m_owner._0024xNC());
			if (actorSkillBase != null)
			{
				_0024wx(actorSkillBase);
			}
		}
		return actorSkillBase;
	}

	private void _0024uX(int _1)
	{
		if (m_spellEffectSkill == null || m_spellEffectSkill._0024AoC() != _1)
		{
			ActorSkillBase actorSkillBase = _0024XCC(_1);
			if (actorSkillBase != null)
			{
				_0024Wx(actorSkillBase);
			}
		}
	}

	public override void _0024GdC(int _1)
	{
	}

	public void _0024UX(int _1)
	{
		if (m_spellEffectSkill == null || m_spellEffectSkill._0024AoC() != _1)
		{
			m_spellEffectSkill = _0024gdC(_1);
		}
	}

	public ActorSkillBase _0024vX()
	{
		return m_spellEffectSkill;
	}

	public void _0024VX(int _1)
	{
		m_discoverCtx = new MonsterRefinerDiscoverCtx();
		m_discoverCtx.m_effectId = _1;
		m_discoverCtx.m_randomSeed = m_owner._0024tNC()._0024NAd(int.MaxValue);
	}

	public bool _0024wX()
	{
		return m_discoverCtx != null;
	}

	public int _0024WX()
	{
		if (m_discoverCtx != null)
		{
			return m_discoverCtx.m_effectId;
		}
		return 0;
	}

	public void _0024xX()
	{
		if (m_discoverCtx != null)
		{
			m_discoverCtx.m_randomSeed = m_owner._0024tNC()._0024NAd(int.MaxValue);
		}
	}

	public List<int> _0024XX()
	{
		if (m_discoverCtx == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		ControllerId controllerId = m_owner._0024uNC()._0024KbC()._0024rHA();
		ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(m_discoverCtx.m_effectId);
		return m_owner._0024tNC()._0024BzC(controllerId, m_discoverCtx.m_randomSeed, configDataSouShenEffectInfo);
	}
}
