using UnityEngine;

namespace Lens.RenderPipeline;

[ExecuteInEditMode]
public class ReflectSkybox : MonoBehaviour
{
	[SerializeField]
	private Material mat;

	private Renderer renderermesh;

	private void OnEnable()
	{
		renderermesh = gameObject.GetComponent<Renderer>();
		if (!(renderermesh == null))
		{
			mat = renderermesh.sharedMaterial;
		}
	}

	private void Update()
	{
		if (mat != null)
		{
			GetSkyboxPara();
		}
	}

	private void GetSkyboxPara()
	{
		Material skybox = RenderSettings.skybox;
		if (!(skybox == null) && skybox.shader.name.Contains("Skybox/Cubemap"))
		{
			Texture texture = skybox.GetTexture("_Tex");
			Color color = skybox.GetColor("_Tint");
			float value = skybox.GetFloat("_Exposure");
			value = Mathf.GammaToLinearSpace(value);
			mat.SetTexture("_SkyMap", texture);
			mat.SetColor("_SkyboxTint", color.linear);
			mat.SetFloat("_SkyboxExp", value);
		}
	}
}
