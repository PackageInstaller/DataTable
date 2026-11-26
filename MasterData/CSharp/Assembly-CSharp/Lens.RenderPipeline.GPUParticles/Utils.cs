using UnityEngine;

namespace Lens.RenderPipeline.GPUParticles;

public static class Utils
{
	public static void ChangeKeyword(Material mat, string keyword, bool active)
	{
		if (active)
		{
			mat.EnableKeyword(keyword);
		}
		else
		{
			mat.DisableKeyword(keyword);
		}
	}
}
