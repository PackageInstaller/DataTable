public class DamageChangeParam : IParam
{
	public DamageType Type;

	public WeaponShootWay ShootWay = WeaponShootWay.Undefined;

	public BaseUnitCtrl Target;

	public int AttackerId;

	public int SkillId = -1;

	public PerformData PerformData;

	public override void Clear()
	{
		Target = null;
		SkillId = -1;
		ShootWay = WeaponShootWay.Undefined;
		Type = DamageType.None;
		PerformData = null;
		AttackerId = -1;
	}
}
