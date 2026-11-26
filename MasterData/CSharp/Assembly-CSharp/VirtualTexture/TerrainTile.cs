using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture;

public class TerrainTile
{
	public int2 Coord;

	public int2 LocalCoord;

	public Rect WorldBounds;

	public VTTextureObject TexObj;

	public VTRenderConfigs RenderConfigs = new VTRenderConfigs();

	public VTRenderConfigs RenderQuadConfigs = new VTRenderConfigs();
}
