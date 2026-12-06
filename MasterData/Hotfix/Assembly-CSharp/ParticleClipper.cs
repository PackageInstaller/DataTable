using Framework.Helper;
using UnityEngine;

[RequireComponent(typeof(UIPanel))]
public class ParticleClipper : MonoBehaviour
{
	private const float ClipInterval = 0.5f;

	private UIPanel _panel;

	private void Start()
	{
		_panel = GetComponent<UIPanel>();
		InvokeRepeating("Clip", 0f, 0.5f);
	}

	private void OnDestroy()
	{
		CancelInvoke("Clip");
	}

	private void Clip()
	{
		Vector4 clipArea = CalcClipArea();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			ModifyMaterial(renderer.material, ref clipArea);
			ParticleSystemRenderer particleSystemRenderer = renderer as ParticleSystemRenderer;
			if (particleSystemRenderer != null)
			{
				Material trailMaterial = particleSystemRenderer.trailMaterial;
				if (trailMaterial != null)
				{
					ModifyMaterial(trailMaterial, ref clipArea);
				}
			}
		}
	}

	private Vector4 CalcClipArea()
	{
		Vector4 finalClipRegion = _panel.finalClipRegion;
		Vector4 vector = new Vector4
		{
			x = finalClipRegion.x - finalClipRegion.z / 2f,
			y = finalClipRegion.y - finalClipRegion.w / 2f,
			z = finalClipRegion.x + finalClipRegion.z / 2f,
			w = finalClipRegion.y + finalClipRegion.w / 2f
		};
		UIRoot root = MonoSingleton<GUIRoot>.Get().Root;
		Vector3 vector2 = _panel.transform.position - root.transform.position;
		float x = root.transform.localScale.x;
		return new Vector4
		{
			x = vector2.x + vector.x * x,
			y = vector2.y + vector.y * x,
			z = vector2.x + vector.z * x,
			w = vector2.y + vector.w * x
		};
	}

	private void ModifyMaterial(Material mat, ref Vector4 clipArea)
	{
		if (!mat.IsKeywordEnabled("AREA_ON"))
		{
			mat.EnableKeyword("AREA_ON");
		}
		mat.SetVector("_Area", clipArea);
	}
}
