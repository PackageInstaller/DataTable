using UnityEngine;

namespace Lens.UIOutline.UIFX;

public static class MaterialHelper
{
	public static bool MaterialOutputsPremultipliedAlpha(Material material)
	{
		if (material.HasProperty(UnityShaderProp.BlendSrc) && material.HasProperty(UnityShaderProp.BlendDst))
		{
			if (material.GetInt(UnityShaderProp.BlendSrc) == 1)
			{
				return material.GetInt(UnityShaderProp.BlendDst) == 10;
			}
			return false;
		}
		string tag = material.GetTag("OutputsPremultipliedAlpha", searchFallbacks: false, string.Empty);
		if (!string.IsNullOrEmpty(tag))
		{
			return tag.ToLower() == "true";
		}
		return true;
	}
}
