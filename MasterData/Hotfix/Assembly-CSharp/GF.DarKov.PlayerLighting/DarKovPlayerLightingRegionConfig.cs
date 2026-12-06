using System;
using System.Collections.Generic;

namespace GF.DarKov.PlayerLighting;

[Serializable]
public sealed class DarKovPlayerLightingRegionConfig
{
	public string id = string.Empty;

	public string regionId = string.Empty;

	public string displayName = string.Empty;

	public float transitionTime = 0.25f;

	public List<DarKovPlayerLightingBoxConfig> boxes = new List<DarKovPlayerLightingBoxConfig>();

	public void OIDNMLNFFEI()
	{
		if (regionId == null)
		{
			regionId = string.Empty;
		}
		if (id == null)
		{
			id = string.Empty;
		}
		if (displayName == null)
		{
			displayName = string.Empty;
		}
		if (boxes == null)
		{
			boxes = new List<DarKovPlayerLightingBoxConfig>();
		}
		for (int i = 0; i < boxes.Count; i++)
		{
			boxes.get_Item(i)?.EnsureDefaults();
		}
	}
}
