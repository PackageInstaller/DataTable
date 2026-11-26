using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class ModelFadeAction : WorldInteractActionBase
{
	private const string ORIGIN_NODE_NAME = "origin";

	private const string FADE_NODE_NAME = "preview";

	private int m_FadeEffectSID;

	private Transform m_FadeTrans;

	private bool bFirstInit;

	private readonly Dictionary<Material, Material> m_PreviewMaterials = new Dictionary<Material, Material>();

	private readonly HashSet<Renderer> m_PreviewRenderers = new HashSet<Renderer>();

	private readonly List<Renderer> m_RendererBuffer = new List<Renderer>();

	protected override void OnDestroy()
	{
		ClearFadeEffect();
		ReleasePreviewMaterials();
		m_FadeTrans = null;
		bFirstInit = false;
		base.OnDestroy();
	}

	public override void InitAction(WorldInteractObject interact)
	{
		ClearFadeEffect();
		ReleasePreviewMaterials();
		m_FadeTrans = null;
		bFirstInit = false;
		base.InitAction(interact);
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null)
		{
			Transform transform = worldEntity.transform.gameObject.transform.Find("origin");
			if ((object)transform == null)
			{
				transform = worldEntity.GetTransform().GetChild(0)?.Find("origin");
			}
			m_FadeTrans = transform?.Find("preview");
			bFirstInit = true;
			HidePreview();
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return inRange;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		switch (reason)
		{
		case WorldInteractActionInvoker.InteractReason.Enter:
		{
			float startOverride2 = float.NaN;
			if (m_FadeEffectSID > 0)
			{
				if (ModelEffectMgr.TryGetCurrentValue(m_FadeEffectSID, out var value2))
				{
					startOverride2 = value2;
				}
				ClearFadeEffect();
			}
			if (!(null == m_FadeTrans))
			{
				PreparePreviewMaterials();
				m_FadeEffectSID = ModelEffectMgr.Play(m_FadeTrans.gameObject, ModelEffectType.Alpha, "fadein", OnFadeInEnd, 1f, startOverride2);
				if (m_FadeEffectSID > 0)
				{
					bFirstInit = false;
				}
				else
				{
					ReleasePreviewMaterials();
				}
			}
			break;
		}
		case WorldInteractActionInvoker.InteractReason.Leave:
		{
			float startOverride = float.NaN;
			if (m_FadeEffectSID > 0)
			{
				if (ModelEffectMgr.TryGetCurrentValue(m_FadeEffectSID, out var value))
				{
					startOverride = value;
				}
				ClearFadeEffect();
			}
			if (null == m_FadeTrans)
			{
				break;
			}
			if (bFirstInit)
			{
				HidePreview();
				break;
			}
			PreparePreviewMaterials();
			m_FadeEffectSID = ModelEffectMgr.Play(m_FadeTrans.gameObject, ModelEffectType.Alpha, "fadeout", OnFadeOutEnd, 1f, startOverride);
			if (m_FadeEffectSID <= 0)
			{
				ReleasePreviewMaterials();
			}
			break;
		}
		}
	}

	private void OnFadeInEnd(int obj)
	{
		if (obj > 0 && obj == m_FadeEffectSID)
		{
			m_FadeEffectSID = 0;
		}
	}

	private void OnFadeOutEnd(int obj)
	{
		if (obj > 0 && obj == m_FadeEffectSID)
		{
			m_FadeEffectSID = 0;
			HidePreview();
		}
	}

	private void ClearFadeEffect()
	{
		int fadeEffectSID = m_FadeEffectSID;
		m_FadeEffectSID = 0;
		if (fadeEffectSID > 0)
		{
			ModelEffectMgr.Remove(fadeEffectSID);
		}
	}

	private void HidePreview()
	{
		if (!(null == m_FadeTrans))
		{
			m_FadeTrans.gameObject.SetActive(value: false);
		}
	}

	private void PreparePreviewMaterials()
	{
		m_RendererBuffer.Clear();
		m_FadeTrans.GetComponentsInChildren(includeInactive: true, m_RendererBuffer);
		foreach (Renderer item in m_RendererBuffer)
		{
			if (!item)
			{
				continue;
			}
			m_PreviewRenderers.Add(item);
			Material[] sharedMaterials = item.sharedMaterials;
			bool flag = false;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				Material material = sharedMaterials[i];
				if ((bool)material && !m_PreviewMaterials.ContainsKey(material))
				{
					Material material2 = AssetManager.Instance.NewMaterial("ModelFadeAction", material);
					m_PreviewMaterials.Add(material2, material);
					sharedMaterials[i] = material2;
					flag = true;
				}
			}
			if (flag)
			{
				item.sharedMaterials = sharedMaterials;
			}
		}
		m_RendererBuffer.Clear();
	}

	private void ReleasePreviewMaterials()
	{
		foreach (Renderer previewRenderer in m_PreviewRenderers)
		{
			if (!previewRenderer)
			{
				continue;
			}
			Material[] sharedMaterials = previewRenderer.sharedMaterials;
			bool flag = false;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				Material material = sharedMaterials[i];
				if ((bool)material && m_PreviewMaterials.TryGetValue(material, out var value))
				{
					sharedMaterials[i] = value;
					flag = true;
				}
			}
			if (flag)
			{
				previewRenderer.sharedMaterials = sharedMaterials;
			}
		}
		foreach (KeyValuePair<Material, Material> previewMaterial in m_PreviewMaterials)
		{
			if ((bool)previewMaterial.Key)
			{
				AssetManager.Instance.DestroyNewAsset(previewMaterial.Key);
			}
		}
		m_PreviewMaterials.Clear();
		m_PreviewRenderers.Clear();
		m_RendererBuffer.Clear();
	}
}
