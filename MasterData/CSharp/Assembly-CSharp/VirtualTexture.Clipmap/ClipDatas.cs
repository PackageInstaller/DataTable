using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture.Clipmap;

public class ClipDatas
{
	public ClipPageDatas PageDatas;

	public ClipPageTempDatas PageTempDatas;

	public ClipTileDatas TileDatas;

	public ClipITDatas ITDatas;

	public ClipITTempDatas ITTempDatas;

	public ClipFinalizerDatas FinalizerDatas;

	public Texture2DArray[] PhysicalTextures;

	public RenderTargetIdentifier[] PhysicalIds;
}
