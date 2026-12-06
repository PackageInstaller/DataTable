using UnityEngine;

public static class SpecialFormula_WeaponForce
{
	public static int CalcValueByConfig(string str, params int[] paras)
	{
		string[] array = str.Split(';');
		if (array[0] == "1")
		{
			return Calc_MainWeaponForce(int.Parse(array[1]), paras[0], paras[1], paras[2], paras[3]);
		}
		Debug.LogError("特殊火力公式参数配置错误");
		return 0;
	}

	private static int Calc_MainWeaponForce(int para, int base_force, int level, int elite, int bonus)
	{
		float f = (((float)base_force + (float)(2 * (level - 1))) * (float)para + (float)bonus) * (1f + (float)(elite - 1) * 0f);
		return Mathf.FloorToInt(f);
	}
}
