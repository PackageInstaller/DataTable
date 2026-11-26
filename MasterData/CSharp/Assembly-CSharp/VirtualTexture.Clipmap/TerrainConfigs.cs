using System;
using Unity.Mathematics;

namespace VirtualTexture.Clipmap;

[Serializable]
public class TerrainConfigs
{
	public int SectorSize = 256;

	public float3 OriginPos = float3.zero;
}
