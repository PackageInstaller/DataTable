using System;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompEventDispatcher : StaticActorCompBase, IStaticActorCompEventDispatcher, IStaticActorEventDispatcher
{
	private CommonActorCompBattlePower _0024nzA;

	protected StaticActorCompAchievement m_compAchievement;

	protected StaticActorCompStargazing m_compStargazing;

	protected StaticActorCompStarCrystal m_compStarCrystal;

	protected StaticActorCompWeapon m_compWeapon;

	protected StaticActorCompDivineWeapon m_compDivineWeapon;

	private StaticActorCompBasic _0024NzA;

	public StaticActorCompEventDispatcher(IStaticActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dnC()
	{
		base._0024dnC();
		_0024nzA = m_owner._0024efC() as CommonActorCompBattlePower;
		m_compStargazing = m_owner._0024PNd() as StaticActorCompStargazing;
		m_compAchievement = m_owner._0024pNd() as StaticActorCompAchievement;
		m_compStarCrystal = m_owner._0024qNd() as StaticActorCompStarCrystal;
		m_compWeapon = m_owner._0024SNd() as StaticActorCompWeapon;
		m_compDivineWeapon = m_owner._0024tNd() as StaticActorCompDivineWeapon;
		_0024NzA = m_owner._0024rNd() as StaticActorCompBasic;
		return true;
	}

	public override bool _0024DnC()
	{
		base._0024DnC();
		return true;
	}

	public void _0024KLd(Action _1)
	{
		m_owner._0024SGd()._0024xMC(_1);
	}

	public void _0024lLd(Action _1)
	{
		m_owner._0024SGd()._0024XMC(_1);
	}

	public void _0024LLd(Action<int, int, int> _1)
	{
		m_compStargazing.EventOnStargazingStepLevelUp += _1;
	}

	public void _0024mLd(Action<int, int, int> _1)
	{
		m_compStargazing.EventOnStargazingStepLevelUp -= _1;
	}

	public void _0024MLd(Action<int, int> _1)
	{
		m_compStargazing.EventOnStargazingStepUnlock += _1;
	}

	public void _0024nLd(Action<int, int> _1)
	{
		m_compStargazing.EventOnStargazingStepUnlock -= _1;
	}

	public void _0024NLd(Action<int, int> _1)
	{
		m_compAchievement.EventOnAchievementCompleted += _1;
	}

	public void _0024oLd(Action<int, int> _1)
	{
		m_compAchievement.EventOnAchievementCompleted -= _1;
	}

	public void _0024OLd(Action<int, int> _1)
	{
		m_compAchievement.EventOnAchievementGetReward += _1;
	}

	public void _0024pLd(Action<int, int> _1)
	{
		m_compAchievement.EventOnAchievementGetReward -= _1;
	}

	public void _0024PLd(Action<int> _1)
	{
		_0024nzA.EventOnBattlePowerChanged += _1;
	}

	public void _0024qLd(Action<int> _1)
	{
		_0024nzA.EventOnBattlePowerChanged -= _1;
	}

	public void _0024QLd(Action<int> _1)
	{
		m_compWeapon.EventOnWeaponEnhance += _1;
	}

	public void _0024rLd(Action<int> _1)
	{
		m_compWeapon.EventOnWeaponEnhance -= _1;
	}

	public void _0024RLd(Action<int, int, int> _1)
	{
		m_compStarCrystal.EventOnStarCrystalReplace += _1;
	}

	public void _0024sLd(Action<int, int, int> _1)
	{
		m_compStarCrystal.EventOnStarCrystalReplace -= _1;
	}

	public void _0024SLd(Action<int, int, int> _1)
	{
		m_compDivineWeapon.EventOnDivineWeaponSkillLevelChange += _1;
	}

	public void _0024tLd(Action<int, int, int> _1)
	{
		m_compDivineWeapon.EventOnDivineWeaponSkillLevelChange -= _1;
	}

	public void _0024TLd(Action<int, int> _1)
	{
		_0024NzA.EventOnAddSkin += _1;
	}

	public void _0024uLd(Action<int, int> _1)
	{
		_0024NzA.EventOnAddSkin -= _1;
	}
}
