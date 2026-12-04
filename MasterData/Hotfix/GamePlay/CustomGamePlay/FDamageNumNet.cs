namespace CustomGamePlay;

public struct FDamageNumNet
{
	public float InitTotalDamageNum;

	public float TotalDamageNum;

	public float NormalDamageNum;

	public float PenetrateArmorDamageNum;

	public float WeaponDamageRate;

	public float DamageCorrectCoe;

	public static FDamageNum GetDamageNumStruct(FDamageNumNet damageNumNet)
	{
		return new FDamageNum
		{
			InitTotalDamageNum = damageNumNet.InitTotalDamageNum,
			TotalDamageNum = damageNumNet.TotalDamageNum,
			NormalDamageNum = damageNumNet.NormalDamageNum,
			PenetrateArmorDamageNum = damageNumNet.PenetrateArmorDamageNum,
			WeaponDamageRate = damageNumNet.WeaponDamageRate,
			DamageCorrectCoe = damageNumNet.DamageCorrectCoe
		};
	}

	public static FDamageNumNet GetDamageNumNetStruct(FDamageNum damageNumStruct)
	{
		return new FDamageNumNet
		{
			InitTotalDamageNum = damageNumStruct.InitTotalDamageNum,
			TotalDamageNum = damageNumStruct.TotalDamageNum,
			NormalDamageNum = damageNumStruct.NormalDamageNum,
			PenetrateArmorDamageNum = damageNumStruct.PenetrateArmorDamageNum,
			WeaponDamageRate = damageNumStruct.WeaponDamageRate,
			DamageCorrectCoe = damageNumStruct.DamageCorrectCoe
		};
	}
}
