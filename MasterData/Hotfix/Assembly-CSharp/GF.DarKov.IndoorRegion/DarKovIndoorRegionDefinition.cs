using System;
using System.Collections.Generic;

namespace GF.DarKov.IndoorRegion;

[Serializable]
public sealed class DarKovIndoorRegionDefinition
{
	public string id = string.Empty;

	public string displayName = string.Empty;

	public List<DarKovIndoorBoxConfig> boxes = new List<DarKovIndoorBoxConfig>();

	public void EnsureDefaults()
	{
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
			boxes = new List<DarKovIndoorBoxConfig>();
		}
	}
}
