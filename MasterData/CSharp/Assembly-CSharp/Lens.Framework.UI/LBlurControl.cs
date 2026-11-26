using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Framework.UI;

public class LBlurControl : MonoBehaviour
{
	public bool overrideRadius = true;

	public BlurBackgroundFeatureSetting feature;

	public float radius;

	private void OnEnable()
	{
		if (!TryGetComponent<FeatureSettings>(out var component))
		{
			return;
		}
		foreach (FeatureSetting setting in component.runtimeProfile.settings)
		{
			if (setting as BlurBackgroundFeatureSetting != null)
			{
				feature = setting as BlurBackgroundFeatureSetting;
			}
		}
	}

	private void Update()
	{
		if (overrideRadius)
		{
			feature.radius = radius;
		}
	}
}
