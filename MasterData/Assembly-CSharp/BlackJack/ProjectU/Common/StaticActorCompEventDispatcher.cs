using System;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompEventDispatcher : StaticActorCompBase, IStaticActorCompEventDispatcher, IStaticActorEventDispatcher
{
	private CommonActorCompBattlePower _0024wxA;

	protected StaticActorCompAchievement m_compAchievement;

	protected StaticActorCompStargazing m_compStargazing;

	protected StaticActorCompStarCrystal m_compStarCrystal;

	protected StaticActorCompWeapon m_compWeapon;

	protected StaticActorCompDivineWeapon m_compDivineWeapon;

	private StaticActorCompBasic _0024WxA;

	public StaticActorCompEventDispatcher(IStaticActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024GIC()
	{
		base._0024GIC();
		_0024wxA = m_owner._0024iAC() as CommonActorCompBattlePower;
		m_compStargazing = m_owner._0024Mjd() as StaticActorCompStargazing;
		m_compAchievement = m_owner._0024mjd() as StaticActorCompAchievement;
		m_compStarCrystal = m_owner._0024njd() as StaticActorCompStarCrystal;
		m_compWeapon = m_owner._0024Pjd() as StaticActorCompWeapon;
		m_compDivineWeapon = m_owner._0024qjd() as StaticActorCompDivineWeapon;
		_0024WxA = m_owner._0024ojd() as StaticActorCompBasic;
		return true;
	}

	public override bool _0024hIC()
	{
		base._0024hIC();
		return true;
	}

	public void _0024ihd(Action _1)
	{
		m_owner._0024Qcd()._0024AIC(_1);
	}

	public void _0024Ihd(Action _1)
	{
		m_owner._0024Qcd()._0024bIC(_1);
	}

	public void _0024jhd(Action<int, int, int> _1)
	{
		m_compStargazing.EventOnStargazingStepLevelUp += _1;
	}

	public void _0024Jhd(Action<int, int, int> _1)
	{
		m_compStargazing.EventOnStargazingStepLevelUp -= _1;
	}

	public void _0024khd(Action<int, int> _1)
	{
		m_compStargazing.EventOnStargazingStepUnlock += _1;
	}

	public void _0024Khd(Action<int, int> _1)
	{
		m_compStargazing.EventOnStargazingStepUnlock -= _1;
	}

	public void _0024lhd(Action<int, int> _1)
	{
		m_compAchievement.EventOnAchievementCompleted += _1;
	}

	public void _0024Lhd(Action<int, int> _1)
	{
		m_compAchievement.EventOnAchievementCompleted -= _1;
	}

	public void _0024mhd(Action<int, int> _1)
	{
		m_compAchievement.EventOnAchievementGetReward += _1;
	}

	public void _0024Mhd(Action<int, int> _1)
	{
		m_compAchievement.EventOnAchievementGetReward -= _1;
	}

	public void _0024nhd(Action<int> _1)
	{
		_0024wxA.EventOnBattlePowerChanged += _1;
	}

	public void _0024Nhd(Action<int> _1)
	{
		_0024wxA.EventOnBattlePowerChanged -= _1;
	}

	public void _0024ohd(Action<int> _1)
	{
		m_compWeapon.EventOnWeaponEnhance += _1;
	}

	public void _0024Ohd(Action<int> _1)
	{
		m_compWeapon.EventOnWeaponEnhance -= _1;
	}

	public void _0024phd(Action<int, int, int> _1)
	{
		m_compStarCrystal.EventOnStarCrystalReplace += _1;
	}

	public void _0024Phd(Action<int, int, int> _1)
	{
		m_compStarCrystal.EventOnStarCrystalReplace -= _1;
	}

	public void _0024qhd(Action<int, int, int> _1)
	{
		m_compDivineWeapon.EventOnDivineWeaponSkillLevelChange += _1;
	}

	public void _0024Qhd(Action<int, int, int> _1)
	{
		m_compDivineWeapon.EventOnDivineWeaponSkillLevelChange -= _1;
	}

	public void _0024rhd(Action<int, int> _1)
	{
		_0024WxA.EventOnAddSkin += _1;
	}

	public void _0024Rhd(Action<int, int> _1)
	{
		_0024WxA.EventOnAddSkin -= _1;
	}
}
