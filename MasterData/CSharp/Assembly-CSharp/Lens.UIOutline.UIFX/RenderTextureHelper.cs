using UnityEngine;

namespace Lens.UIOutline.UIFX;

public static class RenderTextureHelper
{
	public static void ReleaseTemporary(ref RenderTexture rt)
	{
		if ((bool)rt)
		{
			RenderTexture.ReleaseTemporary(rt);
			rt = null;
		}
	}
}
