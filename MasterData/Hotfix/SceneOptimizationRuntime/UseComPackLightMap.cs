using UnityEngine;

public class UseComPackLightMap : MonoBehaviour
{
	public bool use;

	private void OnEnable()
	{
		if (use)
		{
			Shader.EnableKeyword("_USE_COMPACKED_LIGHTMAP");
		}
		else
		{
			Shader.DisableKeyword("_USE_COMPACKED_LIGHTMAP");
		}
	}
}
