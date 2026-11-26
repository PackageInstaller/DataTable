using System;
using UnityEngine;

namespace Lens.UIOutline.UIFX;

public class Filters
{
	public static Vector2Int ReferenceResolution = new Vector2Int(1920, 1080);

	public static int LimitTextureResolution = 0;

	private const PerformanceHint PerfHint_Low = PerformanceHint.UseLessPrecision | PerformanceHint.AllowDownsampling;

	private const PerformanceHint PerfHint_Default = PerformanceHint.Default;

	public static readonly PerformanceHint PerfHint = PerformanceHint.Default;

	internal static float GetScaling(Camera renderCamera)
	{
		if (renderCamera != null)
		{
			return GetScaling(new Vector2(renderCamera.pixelWidth, renderCamera.pixelHeight));
		}
		return GetScaling(GetMonitorResolution());
	}

	internal static float GetScaling(Vector2 targetResolution)
	{
		float num = targetResolution.x * targetResolution.y;
		float num2 = ReferenceResolution.x * ReferenceResolution.y;
		float magnitude = targetResolution.magnitude;
		float magnitude2 = ReferenceResolution.magnitude;
		float result = magnitude / magnitude2;
		_ = num / num2;
		_ = targetResolution.x / (float)ReferenceResolution.x;
		_ = targetResolution.y / (float)ReferenceResolution.y;
		return result;
	}

	internal static Vector2Int GetMonitorResolution()
	{
		return new Vector2Int(Display.main.renderingWidth, Display.main.renderingHeight);
	}

	internal static int GetMaxiumumTextureSize()
	{
		int maxTextureSize = SystemInfo.maxTextureSize;
		int limitTextureResolution = LimitTextureResolution;
		int num = Math.Min(16384, maxTextureSize);
		if (limitTextureResolution > 0)
		{
			num = Math.Min(num, limitTextureResolution);
		}
		return num;
	}
}
