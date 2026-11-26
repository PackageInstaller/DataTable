using UnityEngine;

[ExecuteAlways]
public class CharacterRainControlTest : MonoBehaviour
{
	[Range(0f, 1f)]
	public float lightDirUpBias;

	[Range(0f, 1f)]
	public float lightDirViewBias;

	private static readonly int lightDirUpBiasID = Shader.PropertyToID("_LightDirUpBias");

	private static readonly int lightDirViewBiasID = Shader.PropertyToID("_LightDirViewBias");

	private void OnEnable()
	{
		Shader.SetGlobalFloat(lightDirUpBiasID, lightDirUpBias);
		Shader.SetGlobalFloat(lightDirViewBiasID, lightDirViewBias);
	}

	private void Update()
	{
		Shader.SetGlobalFloat(lightDirUpBiasID, lightDirUpBias);
		Shader.SetGlobalFloat(lightDirViewBiasID, lightDirViewBias);
	}

	private void OnDisable()
	{
		Shader.SetGlobalFloat(lightDirUpBiasID, 0f);
		Shader.SetGlobalFloat(lightDirViewBiasID, 0f);
	}

	private void OnDestroy()
	{
		Shader.SetGlobalFloat(lightDirUpBiasID, 0f);
		Shader.SetGlobalFloat(lightDirViewBiasID, 0f);
	}
}
