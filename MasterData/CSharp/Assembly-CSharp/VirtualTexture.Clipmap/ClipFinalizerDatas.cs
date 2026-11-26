using UnityEngine;
using UnityEngine.Rendering;

namespace VirtualTexture.Clipmap;

public class ClipFinalizerDatas
{
	public RenderTexture[] RT;

	public RenderTargetIdentifier[] RTIds;

	public UnifiedFormatEncoder Encoder;

	public RenderTexture[] AtlasRT;

	public RenderTargetIdentifier[] AtlasRTIds;

	public UnifiedFormatEncoder AtlasEncoder;

	public int IdleFrameCount;

	public bool IsResourcesCreated
	{
		get
		{
			if (RT != null && RT.Length != 0)
			{
				return RT[0] != null;
			}
			return false;
		}
	}
}
