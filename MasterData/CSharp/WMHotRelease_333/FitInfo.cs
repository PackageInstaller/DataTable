using System.Collections.Generic;

public struct FitInfo
{
	public int Level;

	public int Exp;

	public int TotalPoints;

	public int HpAddPoints;

	public int ArmorAddPoints;

	public int WeaponForceAddPoints;

	public int CausalAddPoints;

	public int DefenseAddPoints;

	public int MotorAddPoints;

	public FitInfo(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		Level = int.Parse(dictionary.get_Item("lv").ToString());
		Exp = int.Parse(dictionary.get_Item("exp").ToString());
		TotalPoints = int.Parse(dictionary.get_Item("points").ToString());
		HpAddPoints = int.Parse(dictionary.get_Item("hp_pot").ToString());
		ArmorAddPoints = int.Parse(dictionary.get_Item("armor_pot").ToString());
		WeaponForceAddPoints = int.Parse(dictionary.get_Item("weapon_pot").ToString());
		CausalAddPoints = int.Parse(dictionary.get_Item("causal_pot").ToString());
		DefenseAddPoints = int.Parse(dictionary.get_Item("defense_pot").ToString());
		MotorAddPoints = int.Parse(dictionary.get_Item("motor_pot").ToString());
	}

	public bool Equals(FitInfo fitInfo)
	{
		return Level == fitInfo.Level && Exp == fitInfo.Exp && TotalPoints == fitInfo.TotalPoints && HpAddPoints == fitInfo.HpAddPoints && ArmorAddPoints == fitInfo.ArmorAddPoints && WeaponForceAddPoints == fitInfo.WeaponForceAddPoints && CausalAddPoints == fitInfo.CausalAddPoints && DefenseAddPoints == fitInfo.DefenseAddPoints && MotorAddPoints == fitInfo.MotorAddPoints;
	}
}
