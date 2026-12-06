using System;

namespace GF.DarKov.IndoorRegion;

[Serializable]
public sealed class DarKovIndoorBoxConfig
{
	public string id = string.Empty;

	public DarKovIndoorFloat3 center;

	public DarKovIndoorFloat3 size = new DarKovIndoorFloat3(10f, 4f, 10f);

	public DarKovIndoorFloat3 rotationEuler;
}
