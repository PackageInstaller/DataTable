using UnityEngine;

public static class CardFormulaManager
{
	private static int Calc_Hp(int hpBase, int hpAdd, int minLv, int maxLv, int curLv, int bonus = 0, int fitBonusPercentage = 0, float kitPercent = 0f)
	{
		float f = ((float)hpBase + (float)hpAdd / (float)(maxLv - minLv) * (float)(curLv - 1)) * (1f + (float)fitBonusPercentage / 100f + kitPercent / 100f) + (float)bonus;
		return Mathf.RoundToInt(f);
	}

	public static int Calc_Hp(CardEliteStaticInfo model, int lv, int bonus, int fitBonusPercentage, float kitPercent = 0f)
	{
		float f = Calc_Hp(model.BaseHp, model.HpAdd, model.LvBase, model.LvMax, lv, bonus, fitBonusPercentage, kitPercent);
		return Mathf.RoundToInt(f);
	}

	private static int Calc_Armor(int armorBase, int armorAdd, int minLv, int maxLv, int curLv, int bonus = 0, int fitBonusPercentage = 0, float kitPercent = 0f)
	{
		float f = ((float)armorBase + (float)armorAdd / (float)(maxLv - minLv) * (float)(curLv - 1)) * (1f + (float)fitBonusPercentage / 100f + kitPercent / 100f) + (float)bonus;
		return Mathf.RoundToInt(f);
	}

	public static int Calc_Armor(CardEliteStaticInfo model, int curLv, int bonus, int fitBonusPercentage, float kitPercent = 0f)
	{
		float f = Calc_Armor(model.BaseArmor, model.ArmorAdd, model.LvBase, model.LvMax, curLv, bonus, fitBonusPercentage, kitPercent);
		return Mathf.RoundToInt(f);
	}

	private static int Calc_WeaponForce(int baseVal, int add, int minLv, int maxLv, int curLv, int bonus = 0, int fitBonusPercentage = 0, float kitPercent = 0f)
	{
		float f = ((float)baseVal + (float)add / (float)(maxLv - minLv) * (float)(curLv - 1)) * (1f + (float)fitBonusPercentage / 100f + kitPercent / 100f) + (float)bonus;
		return Mathf.RoundToInt(f);
	}

	public static int Calc_MainWeaponForce(CardEliteStaticInfo model, int curLv, int bonus, int fitBonusPercentage, float kitPercent = 0f)
	{
		return Calc_WeaponForce(model.BaseWeaponForce, model.WeaponForceAdd, model.LvBase, model.LvMax, curLv, bonus, fitBonusPercentage, kitPercent);
	}

	public static int Calc_SecondWeaponForce(CardEliteStaticInfo model, int curLv, int bonus, int fitBonusPercentage, float kitPercent = 0f)
	{
		return Calc_WeaponForce(model.SecondBaseWeaponForce, model.SecondWeaponForceAdd, model.LvBase, model.LvMax, curLv, bonus, fitBonusPercentage, kitPercent);
	}

	public static int Calc_MotorValue(int baseVal, int add, int minLv, int maxLv, int curLv, int bonus = 0, int fitBonusPercentage = 0, float kitPercent = 0f)
	{
		float f = ((float)baseVal + (float)add / (float)(maxLv - minLv) * (float)(curLv - 1)) * (1f + (float)fitBonusPercentage / 100f + kitPercent / 100f) + (float)bonus;
		return Mathf.RoundToInt(f);
	}

	public static int Calc_MotorValue(CardEliteStaticInfo model, int curLv, int bonus, int fitBonusPercentage, float kitPercent = 0f)
	{
		float f = Calc_MotorValue(model.BaseMotorValue, model.MotorValueAdd, model.LvBase, model.LvMax, curLv, bonus, fitBonusPercentage, kitPercent);
		return Mathf.RoundToInt(f);
	}

	private static int Calc_Defense(int baseVal, int add, int minLv, int maxLv, int curLv, int bonus = 0, int fitBonusPercentage = 0, float kitPercent = 0f)
	{
		float f = ((float)baseVal + (float)add / (float)(maxLv - minLv) * (float)(curLv - 1)) * (1f + (float)fitBonusPercentage / 100f + kitPercent / 100f) + (float)bonus;
		return Mathf.RoundToInt(f);
	}

	public static int Calc_Defense(CardEliteStaticInfo model, int curLv, int bonus, int fitBonusPercentage, float kitPercent = 0f)
	{
		float f = Calc_Defense(model.BaseDefense, model.DefenseAdd, model.LvBase, model.LvMax, curLv, bonus, fitBonusPercentage, kitPercent);
		return Mathf.RoundToInt(f);
	}

	private static int Calc_Causal(int baseVal, int add, int minLv, int maxLv, int curLv, int bonus = 0, int fitBonusPercentage = 0, float kitPercent = 0f)
	{
		float f = ((float)baseVal + (float)add / (float)(maxLv - minLv) * (float)(curLv - 1)) * (1f + (float)fitBonusPercentage / 100f + kitPercent / 100f) + (float)bonus;
		return Mathf.RoundToInt(f);
	}

	public static int Calc_Causal(CardEliteStaticInfo model, int curLv, int bonus, int fitBonusPercentage, float kitPercent = 0f)
	{
		float f = Calc_Causal(model.BaseCausalAmend, model.CausalAdd, model.LvBase, model.LvMax, curLv, bonus, fitBonusPercentage, kitPercent);
		return Mathf.RoundToInt(f);
	}

	private static int Calc_FireCtrl(int baseVal, int add, int minLv, int maxLv, int curLv, int bonus = 0, int fitBonusPercentage = 0, float kitPercent = 0f)
	{
		float f = ((float)baseVal + (float)add / (float)(maxLv - minLv) * (float)(curLv - 1)) * (1f + (float)fitBonusPercentage / 100f + kitPercent / 100f) + (float)bonus;
		return Mathf.RoundToInt(f);
	}

	public static int Calc_FireCtrl(CardEliteStaticInfo model, int curLv, int bonus, int fitBonusPercentage, float kitPercent = 0f)
	{
		float f = Calc_FireCtrl(model.BaseFireCtrl, model.FireCtrlAdd, model.LvBase, model.LvMax, curLv, bonus, fitBonusPercentage, kitPercent);
		return Mathf.RoundToInt(f);
	}

	public static int Calc_SecondFireCtrl(CardEliteStaticInfo model, int curLv, int bonus, int fitBonusPercentage, float kitPercent = 0f)
	{
		float f = Calc_FireCtrl(model.SecondBaseFireCtrl, model.SecondFireCtrlAdd, model.LvBase, model.LvMax, curLv, bonus, fitBonusPercentage, kitPercent);
		return Mathf.RoundToInt(f);
	}

	private static int Calc_Destroy(int baseVal, int add, int minLv, int maxLv, int curLv, int bonus = 0, float kitPercent = 0f)
	{
		float f = ((float)baseVal + (float)add / (float)(maxLv - minLv) * (float)(curLv - 1)) * (1f + kitPercent / 100f) + (float)bonus;
		return Mathf.RoundToInt(f);
	}

	public static int Calc_Destroy(CardEliteStaticInfo model, int curLv, int bonus, float kitPercent = 0f)
	{
		float f = Calc_Destroy(model.BaseDestroy, model.DestroyAdd, model.LvBase, model.LvMax, curLv, bonus, kitPercent);
		return Mathf.RoundToInt(f);
	}

	public static int Calc_SecondDestroy(CardEliteStaticInfo model, int curLv, int bonus, float kitPercent = 0f)
	{
		float f = Calc_Destroy(model.SecondBaseDestroy, model.SecondDestroyAdd, model.LvBase, model.LvMax, curLv, bonus, kitPercent);
		return Mathf.RoundToInt(f);
	}

	public static int Calc_FieldOfView(int baseField, float kitAddValue)
	{
		float f = (float)baseField + kitAddValue;
		return Mathf.RoundToInt(f);
	}

	public static float Calc_ExtraCrit(int motorValue)
	{
		return (float)motorValue * 0.0005f;
	}

	public static int Calc_BaseDamage(int weaponForce, int forceRate)
	{
		return Mathf.RoundToInt((float)(weaponForce * forceRate) / 100f);
	}
}
