using UnityEngine;

namespace IQIGame.Rendering;

[ExecuteAlways]
public class ShaderLoader : MonoBehaviour
{
	public ShaderResourcesData resource;

	private void OnEnable()
	{
		if (!(resource == null) && resource.shaders != null)
		{
			for (int i = 0; i < resource.shaders.Length; i++)
			{
				Shader shader = resource.shaders[i];
				string text = shader.name;
				GameRender.Instance.SetGlobalShader(text, shader);
			}
		}
	}
}
