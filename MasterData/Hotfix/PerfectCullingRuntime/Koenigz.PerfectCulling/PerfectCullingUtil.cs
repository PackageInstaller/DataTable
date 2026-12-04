using System.Collections.Generic;
using CSnap.CPURaster;
using UnityEngine;
using UnityEngine.Rendering;

namespace Koenigz.PerfectCulling;

public static class PerfectCullingUtil
{
	public static string FormatNumber(int number)
	{
		if (number >= 100000000)
		{
			return ((float)number / 1000000f).ToString("0.#M");
		}
		if (number >= 1000000)
		{
			return ((float)number / 1000000f).ToString("0.##M");
		}
		if (number >= 100000)
		{
			return ((float)number / 1000f).ToString("0.#k");
		}
		if (number >= 10000)
		{
			return ((float)number / 1000f).ToString("0.##k");
		}
		return number.ToString("#,0");
	}

	public static void ToggleRenderer(Renderer r, bool visible, bool forceNullCheck, ShadowCastingMode defaultShadowCastingMode)
	{
		if (forceNullCheck && r == null)
		{
			return;
		}
		Dictionary<int, bool> hlodVisableDict = CPURasterizer.hlodVisableDict;
		int instanceID = r.GetInstanceID();
		if (hlodVisableDict != null && hlodVisableDict.ContainsKey(instanceID))
		{
			if (!CPURasterizer.hlodVisableDict.get_Item(r.GetInstanceID()))
			{
				r.forceRenderingOff = !visible;
			}
		}
		else
		{
			r.forceRenderingOff = !visible;
		}
	}
}
