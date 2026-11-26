using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteInEditMode]
public class EffectWallScaleToMaterial : MonoManualUpdate
{
	public Renderer[] xScaleRenderers;

	public Renderer[] zScaleRenderers;

	public bool useScaleY = true;

	public override string ClassName => "EffectWallScaleToMaterial";

	public override int UpdateInterval { get; set; } = 1;

	public override bool ForceUpdateEveryFrame => false;

	public override ManualUpdateLodPreset LODPreset => ManualUpdateLodPreset.RenderDefault;

	protected override void OnEnable()
	{
		EnsureNativeFallbackDriver();
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<EffectWallScaleToMaterial, EffectWallScaleToMaterialFallbackDriver>(this);
	}

	public void MonoUpdate()
	{
		if (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE)
		{
			UpdateMaterialProperties();
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			UpdateMaterialProperties();
		}
	}

	public override void ManualUpdate()
	{
		OnUpdate(Time.deltaTime);
		transform.hasChanged = false;
	}

	protected override bool CheckDirty()
	{
		if (transform.hasChanged)
		{
			if (xScaleRenderers == null || xScaleRenderers.Length == 0)
			{
				if (zScaleRenderers != null)
				{
					return zScaleRenderers.Length != 0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void UpdateMaterialProperties()
	{
		float x = transform.localScale.x;
		float y = transform.localScale.y;
		float z = transform.localScale.z;
		Renderer[] array = xScaleRenderers;
		foreach (Renderer renderer in array)
		{
			if (!(renderer != null))
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if (material != null && material.HasProperty("_ScaleTilingX") && material.HasProperty("_ScaleTilingY"))
				{
					material.SetFloat("_ScaleTilingX", x);
					if (useScaleY)
					{
						material.SetFloat("_ScaleTilingY", y);
					}
					else
					{
						material.SetFloat("_ScaleTilingY", 1f);
					}
				}
			}
		}
		array = zScaleRenderers;
		foreach (Renderer renderer2 in array)
		{
			if (!(renderer2 != null))
			{
				continue;
			}
			Material[] sharedMaterials = renderer2.sharedMaterials;
			foreach (Material material2 in sharedMaterials)
			{
				if (material2 != null && material2.HasProperty("_ScaleTilingX") && material2.HasProperty("_ScaleTilingY"))
				{
					material2.SetFloat("_ScaleTilingX", z);
					if (useScaleY)
					{
						material2.SetFloat("_ScaleTilingY", y);
					}
					else
					{
						material2.SetFloat("_ScaleTilingY", 1f);
					}
				}
			}
		}
	}
}
