using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIMainFormation
{
	public const float AlternateAlpha = 0.6f;

	public static Color GetHpBarColor(float curHp, float maxHp)
	{
		if (maxHp <= 0f)
		{
			return Color.white;
		}
		float num = curHp / maxHp;
		if (num <= 0.2f)
		{
			return ColorExt.FromHex(16711680);
		}
		if (num > 0.2f && num <= 0.5f)
		{
			return ColorExt.FromHex(16744448);
		}
		return Color.white;
	}
}
