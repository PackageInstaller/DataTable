using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public struct HitBehaviourInfo
{
	public int damageWeight;

	public int showDamageHp;

	public int realDamageHp;

	public int showDamageShield;

	public int realDamageShield;

	public int hitEffect;

	public int extraHpBarCurIndex;

	public WeaponType weaponType;

	public AttackAngleType attackAngleType;

	public AttackStrengthType attackStrengthType;

	public MotionInterruptUnit motionUnit;

	public static readonly HitBehaviourInfo defaultValue = new HitBehaviourInfo
	{
		damageWeight = 0,
		hitEffect = 0,
		weaponType = WeaponType.WeaponType_None,
		attackAngleType = AttackAngleType.AttackAngleType_None,
		attackStrengthType = AttackStrengthType.AttackStrengthType_None,
		motionUnit = MotionInterruptUnit.empty,
		extraHpBarCurIndex = -1
	};
}
