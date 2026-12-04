using CSnap.CPURaster;
using UnityEngine;
using UnityEngine.Rendering;

public static class HLODRendererUtils
{
	public static bool EnableDhlodMode = true;

	public static bool EnableCullOptimize = true;

	public static void SetShadowCastingMode(this Renderer renderer, ShadowCastingMode mode)
	{
		if (null == renderer)
		{
			Debug.LogWarning("SetShadowCastingMode failed. renderer is null.");
		}
		else if (mode != renderer.shadowCastingMode)
		{
			renderer.shadowCastingMode = mode;
		}
	}

	public static void SetForceRenderingOff(this Renderer renderer, bool value, bool isBRScene = false)
	{
		if (!(null == renderer))
		{
			int instanceID = renderer.GetInstanceID();
			if (CPURasterizer.hlodVisableDict.ContainsKey(instanceID))
			{
				CPURasterizer.hlodVisableDict.set_Item(instanceID, value);
			}
			else
			{
				CPURasterizer.hlodVisableDict.Add(instanceID, value);
			}
			if (value != renderer.forceRenderingOff)
			{
				renderer.forceRenderingOff = value;
			}
		}
	}
}
