using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteAlways]
public class SceneScanAddOutline : SubEffectBase
{
	public Renderer scenescan;

	[Space(10f)]
	[Header("Scene Scan Range")]
	[Range(0f, 100f)]
	public float detectionRadius = 10f;

	public float rangeMutli = 1f;

	private MaterialPropertyBlock props;

	private new void OnEnable()
	{
		if (!Application.isPlaying && !scenescan)
		{
			Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				if (renderer.sharedMaterial.shader.name.Contains("SceneScan"))
				{
					scenescan = renderer;
				}
			}
		}
		props = new MaterialPropertyBlock();
	}

	private void OnDisable()
	{
		if ((bool)scenescan)
		{
			props.Clear();
			scenescan.AZSetPropertyBlock("SceneScanAddOutline", props);
		}
	}

	private void Update()
	{
		if (!(scenescan == null))
		{
			props.SetFloat("_Range", detectionRadius);
			props.SetFloat("_RangeMulti", detectionRadius);
			scenescan.AZSetPropertyBlock("SceneScanAddOutline", props);
			scenescan.gameObject.transform.localScale = new Vector3(detectionRadius, detectionRadius, detectionRadius) * 2.5f;
		}
	}
}
