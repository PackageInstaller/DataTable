using UnityEngine;

public static class CardAttributeUp
{
	public static int Calc_Hp_Up(int addLevel, int elite)
	{
		float f = 2f * (float)addLevel * 9f * (1f + (float)(elite - 1) * 0f);
		return Mathf.FloorToInt(f);
	}

	public static int Calc_CalForce_Up(int addLevel)
	{
		return 2 * addLevel;
	}

	public static int Calc_LuckyValue_Up(int addLevel)
	{
		return 2 * addLevel;
	}

	public static int Calc_Armor_Up(int addLevel, int elite)
	{
		float f = 2f * (float)addLevel * 5f * (1f + (float)(elite - 1) * 0f);
		return Mathf.FloorToInt(f);
	}

	public static int Calc_DefenseFront_Up(int addLevel, int elite)
	{
		float f = 2f * (float)addLevel * 4f * (1f + (float)(elite - 1) * 0f);
		return Mathf.FloorToInt(f);
	}

	public static int Calc_MotorValue_Up(int addLevel)
	{
		return 2 * addLevel;
	}

	public static int Calc_IgnoreValue_Up(int addLuckyValue, int addMotorValue)
	{
		float f = (float)(addLuckyValue + addMotorValue) * 0.8f;
		return Mathf.FloorToInt(f);
	}
}
