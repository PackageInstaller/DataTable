using System;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.Tools;

[Serializable]
public class DissolveBehaviour : PlayableBehaviour
{
	private int m_dissolveTexID = Shader.PropertyToID("_DissolveTex");

	private int m_dissolveColorID = Shader.PropertyToID("_DissolveColor");

	private int m_texDissolveRangeID = Shader.PropertyToID("_TexDissolveRange");

	private int m_texDissolveValueID = Shader.PropertyToID("_TexDissolveValue");

	private int m_uvDissolveRangeID = Shader.PropertyToID("_UvDissolveRange");

	private int m_uvDissolveValueID = Shader.PropertyToID("_UvDissolveValue");

	private int m_uvDissolveNoiseIntensityID = Shader.PropertyToID("_UvDissolveNoiseIntensity");

	private int m_alphaIntensityID = Shader.PropertyToID("_AlphaIntensity");

	private Renderer m_renderer;

	private bool m_hasInit;

	public float dissolveValue;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		m_renderer = playerData as Renderer;
		if (!(m_renderer == null))
		{
			UpdateDissolveValue();
			base.ProcessFrame(playable, info, playerData);
		}
	}

	private void InitDissolveConfig()
	{
		if (m_hasInit)
		{
			return;
		}
		m_hasInit = true;
		if (!Application.isPlaying)
		{
			return;
		}
		DissolveConfig dissolveConfig = BattleConfigManager.GetDissolveConfig();
		EffectUtility.DissolveArgs args = new EffectUtility.DissolveArgs
		{
			tex = dissolveConfig.dissolveTex,
			color = dissolveConfig.dissolveColor,
			texDissolveRange = dissolveConfig.texDissolveRange,
			uvDissolveRange = dissolveConfig.uvDissolveRange,
			uvDissolveNoiseIntensity = dissolveConfig.uvDissolveNoiseIntensity
		};
		Renderer renderer = m_renderer;
		for (int i = 0; i < renderer.sharedMaterials.Length; i++)
		{
			Material material = renderer.sharedMaterials[i];
			if (material != null)
			{
				EffectUtility.InitDissolveConfig(material, in args, EffectUtility.DissolveValueMode.ValueAndAlpha);
			}
		}
	}

	private void UpdateDissolveValue()
	{
		if (dissolveValue > 0f)
		{
			InitDissolveConfig();
		}
		else
		{
			ClearDissolveConfig();
		}
		if (dissolveValue >= 1f)
		{
			UpdateMaterialShaderPass(enabled: true);
		}
		SetDissolveValue(dissolveValue);
	}

	private void UpdateMaterialShaderPass(bool enabled)
	{
		Material[] sharedMaterials = m_renderer.sharedMaterials;
		foreach (Material material in sharedMaterials)
		{
			if (!CSharpExtension.IsNull(material))
			{
				EffectUtility.SetOutlineOn(material, enabled);
			}
		}
	}

	private void SetDissolveValue(float dissolveValue)
	{
		Renderer renderer = m_renderer;
		for (int i = 0; i < renderer.sharedMaterials.Length; i++)
		{
			Material material = renderer.sharedMaterials[i];
			if (material != null)
			{
				EffectUtility.SetDissolveValue(material, dissolveValue, EffectUtility.DissolveValueMode.ValueAndAlpha);
			}
		}
	}

	public void ClearDissolveConfig()
	{
		if (!m_hasInit)
		{
			return;
		}
		m_hasInit = false;
		Renderer renderer = m_renderer;
		for (int i = 0; i < renderer.sharedMaterials.Length; i++)
		{
			Material material = renderer.sharedMaterials[i];
			if (material != null)
			{
				EffectUtility.ClearDissolveConfig(material, EffectUtility.DissolveValueMode.ValueAndAlpha);
			}
		}
	}
}
