using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class DisableShadowCasting : MonoBehaviour
{
	private void OnEnable()
	{
		DisableShadowCastingForAllRenderers();
	}

	[ContextMenu("Disable Shadow Casting")]
	public void DisableShadowCastingForAllRenderers()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			Debug.Log("Disabled shadow casting for " + renderer.gameObject.name);
		}
		Debug.Log($"Disabled shadow casting for {componentsInChildren.Length} renderers");
	}
}
