using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class CollectGPUSkinObjects : MonoBehaviour
{
	public List<Renderer> meshRenderers = new List<Renderer>();

	public bool debugRenderEnable;

	public bool IsShowOutLine { get; private set; }

	private void Awake()
	{
		SetRenderersEnabled(enabled: false, forceRefresh: true);
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	public void CollectObjectsWithSuffix()
	{
		meshRenderers.Clear();
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			if ((transform.name.EndsWith("_gpuskin_sol") || transform.name.EndsWith("_gpuSkin_sol") || transform.name.EndsWith("_lod0_sol")) && transform.TryGetComponent<Renderer>(out var component))
			{
				meshRenderers.Add(component);
			}
		}
	}

	public void SetRenderersEnabled(bool enabled, bool forceRefresh = false)
	{
		if (enabled == IsShowOutLine && !forceRefresh)
		{
			return;
		}
		IsShowOutLine = enabled;
		if (meshRenderers.Count <= 0)
		{
			return;
		}
		foreach (Renderer meshRenderer in meshRenderers)
		{
			if (meshRenderer != null)
			{
				meshRenderer.enabled = enabled;
			}
		}
	}

	public void ToggleRenderers()
	{
		if (meshRenderers.Count > 0)
		{
			bool flag = !meshRenderers.get_Item(0).enabled;
			SetRenderersEnabled(flag);
		}
	}
}
