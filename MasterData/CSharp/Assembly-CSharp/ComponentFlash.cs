using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

public class ComponentFlash : MonoManualUpdate
{
	[Header("受击闪白")]
	public bool useBlink = true;

	[Tooltip("闪白颜色")]
	public Color blinkColor = Color.white;

	[Range(0f, 1f)]
	[Tooltip("闪白范围")]
	public float blinkRange = 0.3f;

	[Range(0f, 1f)]
	[Tooltip("闪白强度")]
	public float intensity = 1f;

	[Tooltip("闪白时间")]
	public float duration = 0.2f;

	private List<SkinnedMeshRenderer> renderers;

	private Dictionary<Renderer, Material[]> m_cachedMaterials = new Dictionary<Renderer, Material[]>();

	private float m_flashTimer;

	private bool m_flashFlag;

	private Material m_material;

	private readonly LiteTimer _manualUpdateTimer = new LiteTimer();

	public override string ClassName => "ComponentFlash";

	public override int UpdateInterval { get; set; } = 1;

	public override bool ForceUpdateEveryFrame => false;

	public override ManualUpdateLodPreset LODPreset => ManualUpdateLodPreset.EffectDefault;

	private void Start()
	{
		if (renderers == null)
		{
			renderers = new List<SkinnedMeshRenderer>();
			GetComponent<BiologyAvatar>().GetRenderers(renderers);
		}
	}

	private void OnDestroy()
	{
		foreach (SkinnedMeshRenderer renderer in renderers)
		{
			renderer.MaterialsDestroy();
		}
		m_cachedMaterials.Clear();
	}

	protected override void OnEnable()
	{
		_manualUpdateTimer.OnReset();
		EnsureNativeFallbackDriver();
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	public void Flash()
	{
		m_flashFlag = true;
		MarkDirty();
		m_flashTimer = duration;
		if (!UseManualUpdatePath())
		{
			InternalUpdate(0f);
		}
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<ComponentFlash, ComponentFlashFallbackDriver>(this);
	}

	public void MonoUpdate()
	{
		if (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE)
		{
			InternalUpdate(Time.deltaTime);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			InternalUpdate(deltaTime);
		}
	}

	public override void ManualUpdate()
	{
		_manualUpdateTimer.Update(TimeManager.globalTimeAsDouble);
		InternalUpdate(_manualUpdateTimer.deltaTime);
	}

	private void InternalUpdate(float deltaTime)
	{
		if (useBlink && m_flashFlag)
		{
			if (m_flashTimer <= 0f)
			{
				SetFlash(flag: false);
				m_flashFlag = false;
			}
			else
			{
				SetFlash(flag: true);
			}
			m_flashTimer -= deltaTime;
		}
	}

	private void SetFlash(bool flag)
	{
		float lightIntensity = (flag ? intensity : 0f);
		float fresnelPower = (1f - blinkRange) * 2f;
		EffectUtility.RimLightArgs args = new EffectUtility.RimLightArgs(blinkColor, lightIntensity, fresnelPower);
		foreach (SkinnedMeshRenderer renderer in renderers)
		{
			Material[] array = renderer.MaterialsGet("ComponentFlash");
			foreach (Material material in array)
			{
				if ((bool)material)
				{
					EffectUtility.SetRimLightIntensity(material, in args);
				}
			}
		}
	}

	protected override bool CheckDirty()
	{
		if (useBlink)
		{
			return m_flashFlag;
		}
		return false;
	}

	private bool UseManualUpdatePath()
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			return Application.isPlaying;
		}
		return false;
	}
}
