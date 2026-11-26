using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class CookieSliceEventHandler : ILightSliceEventHandler
{
	private StreamingLightRenderer m_lightRenderer;

	public CookieSliceEventHandler(StreamingLightRenderer lightRenderer)
	{
		m_lightRenderer = lightRenderer;
	}

	public int GetSliceCount(LightType lightType)
	{
		return 1;
	}

	public string GetAssetName(int lightId, int sliceIndex)
	{
		return LightConstants.GetCookiesAssetName(lightId);
	}

	public void OnSlicesLoaded(LightSliceData data)
	{
		m_lightRenderer.OnCookieAdded(data.lightId, data.slices.get_Item(0));
	}

	public void OnSlicesUnloaded(int lightId)
	{
	}
}
