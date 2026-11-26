using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteInEditMode]
public class PlantGlobalDisableNearFade : MonoBehaviour
{
	private static class ShaderConstants
	{
		public static readonly int _DisableFadeGlobal = Shader.PropertyToID("_DisableFadeGlobal");
	}

	private void OnEnable()
	{
		Shader.SetGlobalFloat(ShaderConstants._DisableFadeGlobal, 1f);
	}

	private void OnDisable()
	{
		Shader.SetGlobalFloat(ShaderConstants._DisableFadeGlobal, 0f);
	}
}
