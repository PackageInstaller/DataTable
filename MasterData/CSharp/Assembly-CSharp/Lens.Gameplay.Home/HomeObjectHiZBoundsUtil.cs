using System.Collections.Generic;
using Azur.Gameplay.Table;
using Runtime.Geometry;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Home;

public static class HomeObjectHiZBoundsUtil
{
	private static readonly GBox kDefaultBoundsOS = new GBox(0f, 2f);

	public static GBox BuildBoundsOS(TDHomeObject config)
	{
		List<float> boxParams = config.GetBoxParams();
		if (boxParams == null || boxParams.Count < 6)
		{
			return kDefaultBoundsOS;
		}
		GBox result = default;
		bool flag = false;
		int num = boxParams.Count / 6;
		for (int i = 0; i < num; i++)
		{
			int num2 = i * 6;
			float3 float5 = new float3(boxParams.get_Item(num2), boxParams.get_Item(num2 + 1), boxParams.get_Item(num2 + 2));
			float3 center = new float3(boxParams.get_Item(num2 + 3), boxParams.get_Item(num2 + 4), boxParams.get_Item(num2 + 5));
			GBox gBox = new GBox(center, float5 * 0.5f);
			result = (flag ? result.Encapsulate(gBox) : gBox);
			flag = true;
		}
		if (!flag)
		{
			return kDefaultBoundsOS;
		}
		return result;
	}

	public static GBox TransformBoundsWS(GBox boundsOS, Transform transform)
	{
		return transform.localToWorldMatrix * boundsOS;
	}
}
