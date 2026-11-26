using UnityEngine;

[ExecuteInEditMode]
public class RimLightTest : MonoBehaviour
{
	public Renderer[] renderers;

	public Color rimColor = Color.white;

	public float rimIntensity = 1f;

	public float rimPower = 5f;

	private MaterialPropertyBlock materialPropertyBlock;

	private int _RimLightColor = Shader.PropertyToID("_RimLightColor");

	private int _RimLightIntensity = Shader.PropertyToID("_RimLightIntensity");

	private int _FresnelPow = Shader.PropertyToID("_FresnelPow");

	private void OnEnable()
	{
		renderers = GetComponentsInChildren<Renderer>();
		materialPropertyBlock = new MaterialPropertyBlock();
	}

	private void Update()
	{
		Renderer[] array = renderers;
		foreach (Renderer r in array)
		{
			r.AZGetPropertyBlock("RimLightTest", materialPropertyBlock);
			materialPropertyBlock.SetColor(_RimLightColor, rimColor);
			materialPropertyBlock.SetFloat(_RimLightIntensity, rimIntensity);
			materialPropertyBlock.SetFloat(_FresnelPow, rimPower);
			r.AZSetPropertyBlock("RimLightTest", materialPropertyBlock);
		}
	}
}
