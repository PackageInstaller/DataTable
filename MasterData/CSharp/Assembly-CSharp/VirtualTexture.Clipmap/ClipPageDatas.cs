using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture.Clipmap;

public class ClipPageDatas
{
	public NativeArray<ClipPageData> Pages;

	public NativeArray<ClipMips> Mips;

	public RenderTexture IndirectionTexture;

	public RenderTargetIdentifier IndirectionId;
}
