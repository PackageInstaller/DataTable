using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Gameplay.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class FadeClipComponent : MonoBehaviour
{
	private struct RendererMaterialCache
	{
		public Renderer renderer;

		public Material[] originalMaterials;

		public Material[] fadeMaterials;
	}

	private struct FadeMaterialState
	{
		public Shader shader;

		public bool hasFade;

		public bool hasFadeClip;

		public bool hasFadeOnMask;

		public float fade;

		public float fadeClip;

		public int fadeOnMask;

		public bool fadeKeyword;

		public bool isOriginalMaterial;

		public bool hasUnchangedAliasedBinding;
	}

	private static readonly int m_Fade = Shader.PropertyToID("_FADE");

	[SerializeField]
	private Renderer[] m_Renderers;

	[SerializeField]
	private float m_DurTime = 0.25f;

	private Action<EFadeMode> m_OnFadeComplete;

	private MaterialPropertyBlock m_Block;

	private float m_NowProgress;

	private EFadeMode m_CurFadeMode;

	private List<Material> m_Materials;

	private List<RendererMaterialCache> m_RendererMaterialCaches;

	private readonly Dictionary<Material, FadeMaterialState> m_FadeMaterialStates = new Dictionary<Material, FadeMaterialState>(4);

	private readonly List<Material> m_CurrentMaterialBuffer = new List<Material>(4);

	private float m_LastFadeClip;

	private bool m_BaseRendererSetted;

	private Renderer[] m_AllRenderersForHide;

	private readonly List<Renderer> m_NonFadeRenderers = new List<Renderer>();

	private ParticleFadeController[] m_FadeControllersToRestore;

	[HideInInspector]
	public bool isFading => m_CurFadeMode != EFadeMode.None;

	public bool EnableParticleFadeSync { get; set; }

	public void InitFadeComponent(Action<EFadeMode> onComplete, float duration, IModel model = null)
	{
		m_OnFadeComplete = onComplete;
		m_NowProgress = 0f;
		m_DurTime = duration;
		if (!m_BaseRendererSetted)
		{
			InitFadeRenderer(model);
			m_BaseRendererSetted = true;
			m_NowProgress = 0f;
			RefreshFadeRenderValue();
		}
	}

	private void InitFadeRenderer(IModel model)
	{
		if (m_Renderers == null)
		{
			if (model != null)
			{
				List<Renderer> list = new List<Renderer>();
				model.Gets(ref list);
				m_Renderers = list.ToArray();
			}
			else
			{
				m_Renderers = GetComponentsInChildren<Renderer>();
			}
		}
		ReleaseRenderMat();
		if (m_Materials == null)
		{
			m_Materials = new List<Material>();
		}
		if (m_RendererMaterialCaches == null)
		{
			m_RendererMaterialCaches = new List<RendererMaterialCache>();
		}
		Renderer[] renderers = m_Renderers;
		foreach (Renderer renderer in renderers)
		{
			if (!renderer)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			Material[] array = ((sharedMaterials != null) ? ((Material[])sharedMaterials.Clone()) : null);
			if (!HasFadeMaterial(array))
			{
				continue;
			}
			Material[] array2 = renderer.MaterialsGet("FadeClipComponent");
			CacheRendererMaterials(renderer, array, array2);
			Material[] array3 = array2;
			foreach (Material material in array3)
			{
				if ((bool)material)
				{
					CacheFadeMaterialState(material);
					EffectUtility.SetFade(material, 1f);
					EffectUtility.EnableFadeOnKeyword(material, enable: true);
					m_Materials.Add(material);
				}
			}
		}
	}

	public void ForceInitFadeRenderer()
	{
		m_NowProgress = 0f;
		m_Renderers = GetComponentsInChildren<Renderer>();
		if (m_Block == null)
		{
			m_Block = new MaterialPropertyBlock();
		}
		ReleaseRenderMat();
		if (m_Materials == null)
		{
			m_Materials = new List<Material>();
		}
		if (m_RendererMaterialCaches == null)
		{
			m_RendererMaterialCaches = new List<RendererMaterialCache>();
		}
		Renderer[] renderers = m_Renderers;
		foreach (Renderer renderer in renderers)
		{
			if (!renderer)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			Material[] originalMaterials = ((sharedMaterials != null) ? ((Material[])sharedMaterials.Clone()) : null);
			Material[] array = renderer.MaterialsGet("FadeClipComponent");
			CacheRendererMaterials(renderer, originalMaterials, array);
			Material[] array2 = array;
			foreach (Material material in array2)
			{
				if ((bool)material)
				{
					CacheFadeMaterialState(material);
					EffectUtility.SetFade(material, 1f);
					EffectUtility.EnableFadeOnKeyword(material, enable: true);
					m_Materials.Add(material);
				}
			}
		}
		m_BaseRendererSetted = true;
		m_NowProgress = 0f;
		RefreshFadeRenderValue();
	}

	public void ClearFade()
	{
		m_OnFadeComplete = null;
		m_NowProgress = 0f;
		m_DurTime = 0f;
		m_CurFadeMode = EFadeMode.None;
	}

	public void Dispose()
	{
		if (Macro.AOI_MATOPT_STATUS)
		{
			ReleaseForRecycle();
		}
		else
		{
			ClearFade();
		}
	}

	public void ReleaseForRecycle()
	{
		ClearFade();
		ReleaseRenderMat();
		FinishFadeForNonFadeRenderers();
		EnableParticleFadeSync = false;
		m_AllRenderersForHide = null;
		m_Renderers = null;
		m_BaseRendererSetted = false;
	}

	private void OnDestroy()
	{
		ReleaseRenderMat();
		m_Renderers = null;
		m_BaseRendererSetted = false;
	}

	public void StartFade(EFadeMode fadeMode, float duration = 0f)
	{
		if (duration > 0f)
		{
			m_DurTime = duration;
		}
		m_CurFadeMode = fadeMode;
		if (m_CurFadeMode != EFadeMode.None)
		{
			switch (m_CurFadeMode)
			{
			case EFadeMode.FadeIn:
				m_NowProgress = 0f;
				break;
			case EFadeMode.FadeOut:
				m_NowProgress = 1f;
				break;
			}
			PrepareFadeForNonFadeRenderers();
			RefreshFadeRenderValue();
		}
	}

	private void PrepareFadeForNonFadeRenderers()
	{
		m_NonFadeRenderers.Clear();
		m_FadeControllersToRestore = null;
		if (!EnableParticleFadeSync)
		{
			return;
		}
		if (m_AllRenderersForHide == null)
		{
			m_AllRenderersForHide = GetComponentsInChildren<Renderer>();
		}
		for (int i = 0; i < m_AllRenderersForHide.Length; i++)
		{
			Renderer renderer = m_AllRenderersForHide[i];
			if ((bool)renderer)
			{
				Material[] sharedMaterials = renderer.sharedMaterials;
				if (sharedMaterials != null && sharedMaterials.Length != 0 && (bool)sharedMaterials[0] && !sharedMaterials[0].HasProperty(m_Fade))
				{
					m_NonFadeRenderers.Add(renderer);
				}
			}
		}
		if (m_NonFadeRenderers.Count <= 0)
		{
			return;
		}
		m_FadeControllersToRestore = GetComponentsInChildren<ParticleFadeController>();
		for (int j = 0; j < m_FadeControllersToRestore.Length; j++)
		{
			if ((bool)m_FadeControllersToRestore[j])
			{
				m_FadeControllersToRestore[j].enabled = false;
			}
		}
	}

	private void UpdateNonFadeRenderFadeValue(float progress)
	{
		for (int i = 0; i < m_NonFadeRenderers.Count; i++)
		{
			Renderer renderer = m_NonFadeRenderers.get_Item(i);
			if ((bool)renderer)
			{
				renderer.GetPropertyBlock(m_Block);
				EffectUtility.SetFXFadeControl(m_Block, progress);
				renderer.SetPropertyBlock(m_Block);
			}
		}
	}

	private void FinishFadeForNonFadeRenderers()
	{
		if (m_NonFadeRenderers.Count > 0)
		{
			if (m_Block == null)
			{
				m_Block = new MaterialPropertyBlock();
			}
			UpdateNonFadeRenderFadeValue(1f);
			m_NonFadeRenderers.Clear();
		}
		if (m_FadeControllersToRestore == null)
		{
			return;
		}
		for (int i = 0; i < m_FadeControllersToRestore.Length; i++)
		{
			if ((bool)m_FadeControllersToRestore[i])
			{
				m_FadeControllersToRestore[i].enabled = true;
			}
		}
		m_FadeControllersToRestore = null;
	}

	private void RefreshFadeRenderValue()
	{
		using (new ProfilerScopeName("RefreshFadeRenderValue"))
		{
			if (!m_BaseRendererSetted || m_Renderers == null || m_Materials == null || m_Materials.Count == 0)
			{
				return;
			}
			for (int num = m_Materials.Count - 1; num >= 0; num--)
			{
				Material material = m_Materials.get_Item(num);
				if (!material)
				{
					m_Materials.RemoveAt(num);
				}
				else
				{
					EffectUtility.SetFadeClip(material, m_NowProgress, withFadeOn: false);
				}
			}
			m_LastFadeClip = m_NowProgress;
			if (m_NonFadeRenderers.Count > 0)
			{
				if (m_Block == null)
				{
					m_Block = new MaterialPropertyBlock();
				}
				UpdateNonFadeRenderFadeValue(m_NowProgress);
			}
			if (m_Materials.Count == 0)
			{
				m_CurFadeMode = EFadeMode.None;
			}
		}
	}

	public void OnUpdate(float deltaTime)
	{
		using (new ProfilerScopeName("FadeClipComponent.OnUpdate"))
		{
			if (m_CurFadeMode == EFadeMode.None)
			{
				return;
			}
			float num = deltaTime / m_DurTime;
			bool flag = false;
			switch (m_CurFadeMode)
			{
			case EFadeMode.FadeIn:
				m_NowProgress += num;
				if (m_NowProgress > 1f)
				{
					m_NowProgress = 1f;
					flag = true;
				}
				break;
			case EFadeMode.FadeOut:
				m_NowProgress -= num;
				if (m_NowProgress < 0f)
				{
					m_NowProgress = 0f;
					flag = true;
				}
				break;
			}
			RefreshFadeRenderValue();
			if (flag)
			{
				if (m_CurFadeMode == EFadeMode.FadeIn)
				{
					FinishFadeForNonFadeRenderers();
				}
				m_OnFadeComplete?.Invoke(m_CurFadeMode);
				m_CurFadeMode = EFadeMode.None;
			}
		}
	}

	public void SetRenderer(Renderer[] renderers)
	{
		m_Renderers = renderers;
	}

	public void FastSetFadeEnable(bool enable)
	{
		if (!m_BaseRendererSetted || m_Renderers == null || m_Materials == null || m_Materials.Count == 0)
		{
			return;
		}
		for (int num = m_Materials.Count - 1; num >= 0; num--)
		{
			Material material = m_Materials.get_Item(num);
			if (!material)
			{
				m_Materials.RemoveAt(num);
			}
			else
			{
				EffectUtility.SetFadeClip(material, enable ? 1 : 0, withFadeOn: false);
			}
		}
		m_LastFadeClip = (enable ? 1 : 0);
	}

	public void ForceFade()
	{
		if (m_CurFadeMode != EFadeMode.None)
		{
			switch (m_CurFadeMode)
			{
			case EFadeMode.FadeIn:
				m_NowProgress = 1f;
				break;
			case EFadeMode.FadeOut:
				m_NowProgress = 0f;
				break;
			}
			RefreshFadeRenderValue();
		}
	}

	private static bool HasFadeMaterial(Material[] materials)
	{
		if (materials == null)
		{
			return false;
		}
		foreach (Material material in materials)
		{
			if (material != null && material.HasProperty(m_Fade))
			{
				return true;
			}
		}
		return false;
	}

	private void CacheRendererMaterials(Renderer renderer, Material[] originalMaterials, Material[] fadeMaterials)
	{
		if ((bool)renderer && originalMaterials != null && fadeMaterials != null)
		{
			m_RendererMaterialCaches.Add(new RendererMaterialCache
			{
				renderer = renderer,
				originalMaterials = originalMaterials,
				fadeMaterials = fadeMaterials
			});
		}
	}

	private void ReleaseRenderMat()
	{
		RestoreAliasedFadeMaterialStates();
		RestoreRendererMaterials();
		DestroyRenderMat();
		m_FadeMaterialStates.Clear();
		m_RendererMaterialCaches?.Clear();
		m_RendererMaterialCaches = null;
	}

	private void CacheFadeMaterialState(Material material)
	{
		if (!m_FadeMaterialStates.ContainsKey(material))
		{
			FadeMaterialState value = new FadeMaterialState
			{
				shader = material.shader,
				hasFade = material.HasProperty(m_Fade),
				hasFadeClip = material.HasProperty(MaterialPropId.FadeClip),
				hasFadeOnMask = material.HasProperty(MaterialPropId.FadeOnMask),
				fadeKeyword = material.IsKeywordEnabled("_FADE_ON")
			};
			if (value.hasFade)
			{
				value.fade = material.GetFloat(m_Fade);
			}
			if (value.hasFadeClip)
			{
				value.fadeClip = material.GetFloat(MaterialPropId.FadeClip);
			}
			if (value.hasFadeOnMask)
			{
				value.fadeOnMask = material.GetInt(MaterialPropId.FadeOnMask);
			}
			m_FadeMaterialStates.Add(material, value);
		}
	}

	private void RestoreAliasedFadeMaterialStates()
	{
		CollectFadeMaterialBindings();
		foreach (KeyValuePair<Material, FadeMaterialState> fadeMaterialState in m_FadeMaterialStates)
		{
			Material key = fadeMaterialState.Key;
			if (!key || !fadeMaterialState.Value.isOriginalMaterial)
			{
				continue;
			}
			FadeMaterialState value = fadeMaterialState.Value;
			if (!value.hasUnchangedAliasedBinding)
			{
				LogFadeMaterialRestore(key, value, "skip-binding-changed");
				continue;
			}
			if (key.shader != value.shader || (value.hasFade && !key.GetFloat(m_Fade).Equals(1f)) || (value.hasFadeClip && !key.GetFloat(MaterialPropId.FadeClip).Equals(m_LastFadeClip)) || !key.IsKeywordEnabled("_FADE_ON") || (value.hasFadeOnMask && key.GetInt(MaterialPropId.FadeOnMask) != value.fadeOnMask))
			{
				LogFadeMaterialRestore(key, value, "skip-state-changed");
				continue;
			}
			LogFadeMaterialRestore(key, value, "restore");
			if (value.hasFade)
			{
				key.SetFloat(m_Fade, value.fade);
			}
			if (value.hasFadeClip)
			{
				key.SetFloat(MaterialPropId.FadeClip, value.fadeClip);
			}
			EffectUtility.EnableFadeOnKeyword(key, value.fadeKeyword);
		}
	}

	private void CollectFadeMaterialBindings()
	{
		if (m_RendererMaterialCaches == null || m_FadeMaterialStates.Count == 0)
		{
			return;
		}
		foreach (RendererMaterialCache rendererMaterialCache in m_RendererMaterialCaches)
		{
			if (rendererMaterialCache.originalMaterials == null)
			{
				continue;
			}
			m_CurrentMaterialBuffer.Clear();
			if ((bool)rendererMaterialCache.renderer)
			{
				rendererMaterialCache.renderer.GetSharedMaterials(m_CurrentMaterialBuffer);
			}
			for (int i = 0; i < rendererMaterialCache.originalMaterials.Length; i++)
			{
				Material material = rendererMaterialCache.originalMaterials[i];
				if ((bool)material && m_FadeMaterialStates.TryGetValue(material, out var value))
				{
					value.isOriginalMaterial = true;
					if (rendererMaterialCache.fadeMaterials != null && i < rendererMaterialCache.fadeMaterials.Length && i < m_CurrentMaterialBuffer.Count && rendererMaterialCache.fadeMaterials[i] == material && m_CurrentMaterialBuffer.get_Item(i) == material)
					{
						value.hasUnchangedAliasedBinding = true;
					}
					m_FadeMaterialStates.set_Item(material, value);
				}
			}
		}
		m_CurrentMaterialBuffer.Clear();
	}

	private void LogFadeMaterialRestore(Material material, FadeMaterialState state, string result)
	{
		_ = Macro.FADE_LOG;
	}

	private void RestoreRendererMaterials()
	{
		if (m_RendererMaterialCaches == null)
		{
			return;
		}
		for (int i = 0; i < m_RendererMaterialCaches.Count; i++)
		{
			RendererMaterialCache rendererMaterialCache = m_RendererMaterialCaches.get_Item(i);
			if (!rendererMaterialCache.renderer || rendererMaterialCache.originalMaterials == null || rendererMaterialCache.fadeMaterials == null)
			{
				continue;
			}
			Material[] sharedMaterials = rendererMaterialCache.renderer.sharedMaterials;
			int num = Mathf.Min(sharedMaterials.Length, Mathf.Min(rendererMaterialCache.originalMaterials.Length, rendererMaterialCache.fadeMaterials.Length));
			bool flag = false;
			for (int j = 0; j < num; j++)
			{
				if (!(sharedMaterials[j] != rendererMaterialCache.fadeMaterials[j]))
				{
					sharedMaterials[j] = rendererMaterialCache.originalMaterials[j];
					flag = true;
				}
			}
			if (flag)
			{
				rendererMaterialCache.renderer.sharedMaterials = sharedMaterials;
			}
		}
	}

	private bool IsOriginalMaterial(Material material)
	{
		if (!material || m_RendererMaterialCaches == null)
		{
			return false;
		}
		for (int i = 0; i < m_RendererMaterialCaches.Count; i++)
		{
			Material[] originalMaterials = m_RendererMaterialCaches.get_Item(i).originalMaterials;
			if (originalMaterials == null)
			{
				continue;
			}
			for (int j = 0; j < originalMaterials.Length; j++)
			{
				if (originalMaterials[j] == material)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsStillUsedByRenderers(Material material)
	{
		if (!material || m_Renderers == null)
		{
			return false;
		}
		Renderer[] renderers = m_Renderers;
		foreach (Renderer renderer in renderers)
		{
			if (!renderer)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			if (sharedMaterials == null)
			{
				continue;
			}
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (sharedMaterials[j] == material)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void DestroyRenderMat()
	{
		if (m_Materials == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (Material material in m_Materials)
		{
			if ((bool)material && !IsOriginalMaterial(material) && (!Macro.AOI_MATOPT_STATUS || !IsStillUsedByRenderers(material)) && hashSet.Add(material.GetInstanceID()))
			{
				material?.DestroyRendererGet("FadeClipComponent");
			}
		}
		m_Materials.Clear();
		m_Materials = null;
	}
}
