using UnityEngine;

public static class BattleRandom
{
	public static bool IsHitByRate(float hitRate)
	{
		int num = 100;
		if (hitRate <= 0f)
		{
			return false;
		}
		if (hitRate >= (float)num)
		{
			return true;
		}
		return (float)Random.Range(0, num) <= hitRate;
	}
}
