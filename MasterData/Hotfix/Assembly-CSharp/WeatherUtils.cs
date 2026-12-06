using UnityEngine;

public class WeatherUtils
{
	public static Color GetHDRColor(Color originColor, float hdrIntensity)
	{
		if (hdrIntensity <= 1f)
		{
			return originColor;
		}
		float num = Mathf.Pow(2f, hdrIntensity);
		originColor.r *= num;
		originColor.g *= num;
		originColor.b *= num;
		return originColor;
	}
}
