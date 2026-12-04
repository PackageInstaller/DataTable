namespace UnityEngine.UI;

public static class HollowOutMaterialExt
{
	private static readonly int _HollowTex = Shader.PropertyToID("_HollowTex");

	private static readonly int _HollowRect = Shader.PropertyToID("_HollowRect");

	private static readonly string _HollowClip = "CJ_UI_HOLLOW_CLIP";

	public static void SetHollowTexture(this Material self, Texture texture)
	{
		self.SetTexture(_HollowTex, texture);
	}

	public static void SetHollowClipEnable(this Material self, bool active)
	{
		if (active)
		{
			self.EnableKeyword(_HollowClip);
		}
		else
		{
			self.DisableKeyword(_HollowClip);
		}
	}

	public static void SetHollowRect(this Material self, Rect rect)
	{
		self.SetVector(value: new Vector4(rect.xMin, rect.yMin, rect.xMax, rect.yMax), nameID: _HollowRect);
	}
}
