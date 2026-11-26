using System;

namespace Azur.Gameplay.World.BRG;

[Serializable]
public struct BRGRenderUnit
{
	public int meshAssetId;

	public string[] matAssetIds;

	public string meshPath;

	public string[] matPaths;
}
