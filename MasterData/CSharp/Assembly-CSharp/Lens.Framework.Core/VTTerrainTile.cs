using Unity.Mathematics;
using UnityEngine;
using VirtualTexture;

namespace Lens.Framework.Core;

public class VTTerrainTile
{
	public int2 Coord;

	public int2 LocalCoord;

	public Rect WorldBounds;

	public VTTextureObject TexObj;

	public VTRenderConfigs RenderConfigs = new VTRenderConfigs();

	public VTRenderConfigs RenderQuadConfigs = new VTRenderConfigs();
}
