using System;

namespace GF.DarKov.PlayerLighting;

[Serializable]
public sealed class DarKovPlayerLightingBoxConfig
{
	public string id = string.Empty;

	public DarKovPlayerLightingFloat3 center;

	public DarKovPlayerLightingFloat3 size = new DarKovPlayerLightingFloat3(10f, 4f, 10f);

	public DarKovPlayerLightingFloat3 rotationEuler;

	public void EnsureDefaults()
	{
		if (id == null)
		{
			id = string.Empty;
		}
	}
}
