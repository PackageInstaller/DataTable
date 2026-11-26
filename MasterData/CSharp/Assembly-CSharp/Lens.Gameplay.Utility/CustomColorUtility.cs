using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Utility;

public static class CustomColorUtility
{
	public static bool TryParseHDRHtmlString(string htmlString, float intensity, out Color color)
	{
		if (ColorUtility.TryParseHtmlString(htmlString, out color))
		{
			color.r *= intensity;
			color.g *= intensity;
			color.b *= intensity;
			return true;
		}
		return false;
	}

	public static ParticleSystem.MinMaxGradient ColorTransitionMinMaxGradient(Color color)
	{
		return new ParticleSystem.MinMaxGradient(color);
	}

	public static Gradient GenerateGradientLinear(Color color1, float alpha1, float time1, Color color2, float alpha2, float time2)
	{
		Gradient gradient = new Gradient();
		GradientColorKey[] colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(color1, time1),
			new GradientColorKey(color2, time2)
		};
		GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2]
		{
			new GradientAlphaKey(alpha1, time1),
			new GradientAlphaKey(alpha2, time2)
		};
		gradient.SetKeys(colorKeys, alphaKeys);
		return gradient;
	}

	public static Gradient GenerateGradientLinear(Color color1, float alpha1, float time1, Color color2, float alpha2, float time2, Color color3, float alpha3, float time3, Color color4, float alpha4, float time4, Color color5, float alpha5, float time5)
	{
		Gradient gradient = new Gradient();
		GradientColorKey[] colorKeys = new GradientColorKey[5]
		{
			new GradientColorKey(color1, time1),
			new GradientColorKey(color2, time2),
			new GradientColorKey(color3, time3),
			new GradientColorKey(color4, time4),
			new GradientColorKey(color5, time5)
		};
		GradientAlphaKey[] alphaKeys = new GradientAlphaKey[5]
		{
			new GradientAlphaKey(alpha1, time1),
			new GradientAlphaKey(alpha2, time2),
			new GradientAlphaKey(alpha3, time3),
			new GradientAlphaKey(alpha4, time4),
			new GradientAlphaKey(alpha5, time5)
		};
		gradient.SetKeys(colorKeys, alphaKeys);
		return gradient;
	}

	public static Gradient GenerateGradientLinear(Color color1, float alpha1, float time1, Color color2, float alpha2, float time2, Color color3, float alpha3, float time3, Color color4, float alpha4, float time4)
	{
		Gradient gradient = new Gradient();
		GradientColorKey[] colorKeys = new GradientColorKey[4]
		{
			new GradientColorKey(color1, time1),
			new GradientColorKey(color2, time2),
			new GradientColorKey(color3, time3),
			new GradientColorKey(color4, time4)
		};
		GradientAlphaKey[] alphaKeys = new GradientAlphaKey[4]
		{
			new GradientAlphaKey(alpha1, time1),
			new GradientAlphaKey(alpha2, time2),
			new GradientAlphaKey(alpha3, time3),
			new GradientAlphaKey(alpha4, time4)
		};
		gradient.SetKeys(colorKeys, alphaKeys);
		return gradient;
	}

	public static Gradient GenerateGradientLinear(Color color1, float alpha1, float time1, Color color2, float alpha2, float time2, Color color3, float alpha3, float time3)
	{
		Gradient gradient = new Gradient();
		GradientColorKey[] colorKeys = new GradientColorKey[3]
		{
			new GradientColorKey(color1, time1),
			new GradientColorKey(color2, time2),
			new GradientColorKey(color3, time3)
		};
		GradientAlphaKey[] alphaKeys = new GradientAlphaKey[3]
		{
			new GradientAlphaKey(alpha1, time1),
			new GradientAlphaKey(alpha2, time2),
			new GradientAlphaKey(alpha3, time3)
		};
		gradient.SetKeys(colorKeys, alphaKeys);
		return gradient;
	}

	public static Gradient GenerateGradientLinear(List<Tuple<string, float, float>> linearColors)
	{
		Gradient gradient = new Gradient();
		GradientColorKey[] array = new GradientColorKey[linearColors.Count];
		GradientAlphaKey[] array2 = new GradientAlphaKey[linearColors.Count];
		for (int i = 0; i < linearColors.Count; i++)
		{
			ColorUtility.TryParseHtmlString(linearColors.get_Item(i).Item1, out var color);
			array[i] = new GradientColorKey(color, linearColors.get_Item(i).Item3);
			array2[i] = new GradientAlphaKey(linearColors.get_Item(i).Item2, linearColors.get_Item(i).Item3);
		}
		gradient.SetKeys(array, array2);
		return gradient;
	}
}
