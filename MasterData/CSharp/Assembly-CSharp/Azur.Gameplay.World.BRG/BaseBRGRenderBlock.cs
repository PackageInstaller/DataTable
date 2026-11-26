using System;
using AzurEngine.Streaming.BRG;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.World.BRG;

[Serializable]
public struct BaseBRGRenderBlock
{
	public Bounds objBounds;

	public float objScreenSize;

	public float3x2 lodSrths;

	public LODData[] lodDataList;

	public RangeFilter filter;
}
