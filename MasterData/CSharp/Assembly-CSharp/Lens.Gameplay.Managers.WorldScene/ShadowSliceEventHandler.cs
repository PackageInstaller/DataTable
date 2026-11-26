using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Managers.WorldScene;

public class ShadowSliceEventHandler : ILightSliceEventHandler
{
	private Dictionary<int, List<Texture2D>> m_shadowSlicesDict;

	public ShadowSliceEventHandler(Dictionary<int, List<Texture2D>> shadowSlicesDict)
	{
		m_shadowSlicesDict = shadowSlicesDict;
	}

	public int GetSliceCount(LightType lightType)
	{
		return LightConstants.GetPunctualLightShadowSlicesCount(in lightType);
	}

	public string GetAssetName(int lightId, int sliceIndex)
	{
		return LightConstants.GetShadowSliceAssetName(lightId, sliceIndex);
	}

	public void OnSlicesLoaded(LightSliceData data)
	{
		m_shadowSlicesDict.set_Item(data.lightId, data.slices);
		PunctualLightShadowCasterPass.SetShadowSlicesTextureDirty(data.lightId);
	}

	public void OnSlicesUnloaded(int lightId)
	{
		m_shadowSlicesDict.Remove(lightId);
	}
}
