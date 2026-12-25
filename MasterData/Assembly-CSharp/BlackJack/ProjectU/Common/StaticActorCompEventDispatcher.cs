using System;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompEventDispatcher : StaticActorCompBase, IStaticActorCompEventDispatcher, IStaticActorEventDispatcher
{
	private CommonActorCompBattlePower _0024KZA;

	protected StaticActorCompAchievement m_compAchievement;

	protected StaticActorCompStargazing m_compStargazing;

	protected StaticActorCompStarCrystal m_compStarCrystal;

	protected StaticActorCompWeapon m_compWeapon;

	protected StaticActorCompDivineWeapon m_compDivineWeapon;

	private StaticActorCompBasic _0024lZA;

	public StaticActorCompEventDispatcher(IStaticActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		base._0024BoC();
		_0024KZA = m_owner._0024ZFC() as CommonActorCompBattlePower;
		m_compStargazing = m_owner._0024ROd() as StaticActorCompStargazing;
		m_compAchievement = m_owner._0024rOd() as StaticActorCompAchievement;
		m_compStarCrystal = m_owner._0024sOd() as StaticActorCompStarCrystal;
		m_compWeapon = m_owner._0024UOd() as StaticActorCompWeapon;
		m_compDivineWeapon = m_owner._0024vOd() as StaticActorCompDivineWeapon;
		_0024lZA = m_owner._0024tOd() as StaticActorCompBasic;
		return true;
	}

	public override bool _0024coC()
	{
		base._0024coC();
		return true;
	}

	public void _0024MMd(Action p1)
	{
		m_owner._0024UHd()._0024VNC(p1);
	}

	public void _0024nMd(Action p1)
	{
		m_owner._0024UHd()._0024wNC(p1);
	}

	public void _0024NMd(Action<int, int, int> p1)
	{
		m_compStargazing.EventOnStargazingStepLevelUp += p1;
	}

	public void _0024oMd(Action<int, int, int> p1)
	{
		m_compStargazing.EventOnStargazingStepLevelUp -= p1;
	}

	public void _0024OMd(Action<int, int> p1)
	{
		m_compStargazing.EventOnStargazingStepUnlock += p1;
	}

	public void _0024pMd(Action<int, int> p1)
	{
		m_compStargazing.EventOnStargazingStepUnlock -= p1;
	}

	public void _0024PMd(Action<int, int> p1)
	{
		m_compAchievement.EventOnAchievementCompleted += p1;
	}

	public void _0024qMd(Action<int, int> p1)
	{
		m_compAchievement.EventOnAchievementCompleted -= p1;
	}

	public void _0024QMd(Action<int, int> p1)
	{
		m_compAchievement.EventOnAchievementGetReward += p1;
	}

	public void _0024rMd(Action<int, int> p1)
	{
		m_compAchievement.EventOnAchievementGetReward -= p1;
	}

	public void _0024RMd(Action<int> p1)
	{
		_0024KZA.EventOnBattlePowerChanged += p1;
	}

	public void _0024sMd(Action<int> p1)
	{
		_0024KZA.EventOnBattlePowerChanged -= p1;
	}

	public void _0024SMd(Action<int> p1)
	{
		m_compWeapon.EventOnWeaponEnhance += p1;
	}

	public void _0024tMd(Action<int> p1)
	{
		m_compWeapon.EventOnWeaponEnhance -= p1;
	}

	public void _0024TMd(Action<int, int, int> p1)
	{
		m_compStarCrystal.EventOnStarCrystalReplace += p1;
	}

	public void _0024uMd(Action<int, int, int> p1)
	{
		m_compStarCrystal.EventOnStarCrystalReplace -= p1;
	}

	public void _0024UMd(Action<int, int, int> p1)
	{
		m_compDivineWeapon.EventOnDivineWeaponSkillLevelChange += p1;
	}

	public void _0024vMd(Action<int, int, int> p1)
	{
		m_compDivineWeapon.EventOnDivineWeaponSkillLevelChange -= p1;
	}

	public void _0024VMd(Action<int, int> p1)
	{
		_0024lZA.EventOnAddSkin += p1;
	}

	public void _0024wMd(Action<int, int> p1)
	{
		_0024lZA.EventOnAddSkin -= p1;
	}
}
