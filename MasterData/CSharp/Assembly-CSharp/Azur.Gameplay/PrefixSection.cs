using System;

namespace Azur.Gameplay;

[Serializable]
public struct PrefixSection
{
	public string assetPathPrefix { get; set; }

	public string luaPathPrefix { get; set; }
}
