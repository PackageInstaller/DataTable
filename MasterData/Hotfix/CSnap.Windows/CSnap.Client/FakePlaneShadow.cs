using UnityEngine;

namespace CSnap.Client;

public class FakePlaneShadow : MonoBehaviour
{
	[Header("Material Settings")]
	[SerializeField]
	private Renderer targetRenderer;

	[SerializeField]
	private int materialIndex;

	private const string SHADOW_INTENSITY_PROPERTY = "_ShadowIntensity";

	public void SetShadowIntensity(float value)
	{
		if (targetRenderer == null)
		{
			Debug.LogError("FakePlaneShadow: Target renderer is null");
			return;
		}
		Material[] materials = targetRenderer.materials;
		if (materialIndex < 0 || materialIndex >= materials.Length)
		{
			Debug.LogError($"FakePlaneShadow: Material index {materialIndex} is out of range (0-{materials.Length - 1})");
			return;
		}
		Material material = materials[materialIndex];
		if (material.HasProperty("_ShadowIntensity"))
		{
			material.SetFloat("_ShadowIntensity", value);
		}
		else
		{
			Debug.LogWarning("FakePlaneShadow: Material does not have property '_ShadowIntensity'");
		}
	}
}
