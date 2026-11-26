using System;
using System.Collections.Generic;
using GPUSkinInstancing;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Azur.Gameplay.World;

public class VATRenderCtrl : IClass
{
	private bool isDissolving;

	private float m_dissolveTime;

	private float m_dissolveDuration;

	private float m_dissolveStartVal;

	private float m_dissolveEndVal = 1f;

	private float m_dissolveVal;

	private Action m_dissolveEnd;

	private int dissolveTexID = Shader.PropertyToID("_DissolveTex");

	private int dissolveColorID = Shader.PropertyToID("_DissolveColor");

	private int texDissolveRangeID = Shader.PropertyToID("_TexDissolveRange");

	private int texDissolveValueID = Shader.PropertyToID("_TexDissolveValue");

	private int uvDissolveRangeID = Shader.PropertyToID("_UvDissolveRange");

	private int uvDissolveValueID = Shader.PropertyToID("_UvDissolveValue");

	private int uvDissolveNoiseIntensityID = Shader.PropertyToID("_UvDissolveNoiseIntensity");

	private int alphaIntensityID = Shader.PropertyToID("_AlphaIntensity");

	private bool m_fading;

	private float m_fadeTime;

	private float m_fadeDuration;

	private float m_fadeStartVal;

	private float m_fadeEndVal = 1f;

	private float m_fadeVal = 1f;

	private Action m_fadeEnd;

	private bool m_isFadeOpen;

	protected List<Material> m_matList = new List<Material>(10);

	private readonly List<Material> m_sharedMaterials = new List<Material>(4);

	private bool dissolveActive
	{
		get
		{
			if (!(m_dissolveVal > 0f))
			{
				return isDissolving;
			}
			return true;
		}
	}

	private bool fadeActive
	{
		get
		{
			if (!(m_fadeVal < 1f))
			{
				return m_fading;
			}
			return true;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(VATInstance instance)
	{
		if (!(instance == null))
		{
			CollectMaterials(instance);
			Reset();
		}
	}

	public void RefreshMaterials(VATInstance instance)
	{
		if (instance == null)
		{
			return;
		}
		try
		{
			CollectMaterials(instance);
			UpdateMatFadeKeyWordSt(force: true);
			if (dissolveActive)
			{
				InitDissolveConfig();
				SetDissolveValue(m_dissolveVal);
			}
			SetFadeValue(m_fadeVal);
		}
		finally
		{
		}
	}

	private void CollectMaterials(VATInstance instance)
	{
		try
		{
			m_matList.Clear();
			GPUSkinNPCController activeGPUAnimControl = instance.GetActiveGPUAnimControl();
			activeGPUAnimControl?.GetAllRuntimeMaterials(m_matList);
			if (m_matList.Count > 0 || activeGPUAnimControl != null)
			{
				return;
			}
			MeshRenderer[] componentsInChildren = instance.transform.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				m_sharedMaterials.Clear();
				componentsInChildren[i].GetSharedMaterials(m_sharedMaterials);
				for (int j = 0; j < m_sharedMaterials.Count; j++)
				{
					Material material = m_sharedMaterials.get_Item(j);
					if ((bool)material)
					{
						m_matList.Add(material);
					}
				}
			}
		}
		finally
		{
		}
	}

	public void StartDissolve(DissolveArgs args)
	{
		bool isShow = args.isShow;
		m_dissolveDuration = args.dissolveTime;
		m_dissolveEnd = args.endCallback;
		m_dissolveVal = 0f;
		isDissolving = m_dissolveDuration > 0f;
		m_dissolveTime = 0f;
		UpdateMatFadeKeyWordSt();
		InitDissolveConfig(args.customConfig);
		m_dissolveStartVal = (isShow ? 1f : 0f);
		m_dissolveEndVal = (isShow ? 0f : 1f);
		if (isDissolving)
		{
			OnUpdateDissolve(0f);
		}
		else
		{
			SetDissolveValue(m_dissolveEndVal);
		}
	}

	public void InitDissolveConfig(DissolveConfig dissolveConfig = null)
	{
		if (dissolveConfig == null)
		{
			dissolveConfig = BattleConfigManager.GetDissolveConfig();
		}
		EffectUtility.DissolveArgs args = new EffectUtility.DissolveArgs
		{
			tex = dissolveConfig.dissolveTex,
			color = dissolveConfig.dissolveColor,
			texDissolveRange = dissolveConfig.texDissolveRange,
			uvDissolveRange = dissolveConfig.uvDissolveRange,
			uvDissolveNoiseIntensity = dissolveConfig.uvDissolveNoiseIntensity
		};
		int i = 0;
		for (int count = m_matList.Count; i < count; i++)
		{
			Material material = m_matList.get_Item(i);
			if (!(material == null))
			{
				EffectUtility.InitDissolveConfig(material, in args, EffectUtility.DissolveValueMode.ValueAndAlpha);
			}
		}
	}

	private void SetDissolveValue(float dissolveValue)
	{
		m_dissolveVal = dissolveValue;
		int i = 0;
		for (int count = m_matList.Count; i < count; i++)
		{
			Material material = m_matList.get_Item(i);
			if (!(material == null))
			{
				EffectUtility.SetDissolveValue(material, dissolveValue, EffectUtility.DissolveValueMode.ValueAndAlpha);
			}
		}
	}

	private void OnUpdateDissolve(float deltaTime)
	{
		if (!isDissolving)
		{
			return;
		}
		m_dissolveTime += deltaTime;
		float num = m_dissolveTime / m_dissolveDuration;
		if (num >= 1f)
		{
			SetDissolveValue(m_dissolveEndVal);
			isDissolving = false;
			if (!dissolveActive)
			{
				ClearConfig(dissolve: true, fade: false);
			}
			UpdateMatFadeKeyWordSt();
			if (m_dissolveEnd != null)
			{
				m_dissolveEnd();
				m_dissolveEnd = null;
			}
		}
		else
		{
			float dissolveValue = Mathf.Lerp(m_dissolveStartVal, m_dissolveEndVal, num);
			SetDissolveValue(dissolveValue);
		}
	}

	public void StartFade(GraduallyFadeArgs args)
	{
		m_fading = true;
		m_fadeTime = 0f;
		m_fadeDuration = args.duration;
		m_fadeEnd = args.endCallback;
		m_fadeStartVal = (args.visible ? 0f : 1f);
		m_fadeEndVal = (args.visible ? 1f : 0f);
		UpdateMatFadeKeyWordSt();
		OnUpdateFade(0f);
	}

	public float GetFadeVal()
	{
		return m_fadeVal;
	}

	public void SetFade(float val)
	{
		SetFadeValue(val);
		UpdateMatFadeKeyWordSt();
	}

	private void OnUpdateFade(float deltaTime)
	{
		if (m_fading)
		{
			m_fadeTime += deltaTime;
			float num = ((m_fadeDuration > 0f) ? (m_fadeTime / m_fadeDuration) : 1f);
			if (num >= 1f)
			{
				SetFadeValue(m_fadeEndVal);
				ForceFadeEnd();
			}
			else
			{
				float fadeValue = Mathf.Lerp(m_fadeStartVal, m_fadeEndVal, num);
				SetFadeValue(fadeValue);
			}
		}
	}

	private void SetFadeValue(float fadeVal)
	{
		m_fadeVal = fadeVal;
		int i = 0;
		for (int count = m_matList.Count; i < count; i++)
		{
			Material material = m_matList.get_Item(i);
			if (!(material == null))
			{
				EffectUtility.SetFadeClip(material, fadeVal, withFadeOn: false);
			}
		}
	}

	private void ForceFadeEnd()
	{
		if (m_fading)
		{
			m_fadeTime = 0f;
			m_fadeDuration = 0f;
			m_fadeStartVal = 0f;
			m_fadeEndVal = 1f;
			m_fading = false;
			if (!fadeActive)
			{
				ClearConfig(dissolve: false);
			}
			UpdateMatFadeKeyWordSt();
			if (m_fadeEnd != null)
			{
				Action fadeEnd = m_fadeEnd;
				m_fadeEnd = null;
				fadeEnd();
			}
		}
	}

	private void UpdateMatFadeKeyWordSt(bool force = false)
	{
		bool flag = dissolveActive || fadeActive;
		if (!force && flag == m_isFadeOpen)
		{
			return;
		}
		m_isFadeOpen = flag;
		if (m_matList == null)
		{
			return;
		}
		int i = 0;
		for (int count = m_matList.Count; i < count; i++)
		{
			Material material = m_matList.get_Item(i);
			if (!(material == null))
			{
				UpdateMatFadeKeyWord(material);
			}
		}
	}

	private void UpdateMatFadeKeyWord(Material mat)
	{
		if (m_isFadeOpen)
		{
			mat.EnableKeyword("_FADE_ON", "_FadeOnMask", 23);
			EffectUtility.SetFade(mat, 1f);
		}
		else
		{
			mat.DisableKeyword("_FADE_ON", "_FadeOnMask", 23);
			EffectUtility.SetFade(mat, 0f);
		}
	}

	public void ClearConfig(bool dissolve = true, bool fade = true)
	{
		int i = 0;
		for (int count = m_matList.Count; i < count; i++)
		{
			Material material = m_matList.get_Item(i);
			if (!(material == null))
			{
				if (dissolve && !dissolveActive)
				{
					EffectUtility.ClearDissolveConfig(material, EffectUtility.DissolveValueMode.ValueAndAlpha);
				}
				if (fade && !fadeActive)
				{
					EffectUtility.SetFadeClip(material, 1f, withFadeOn: false);
				}
			}
		}
	}

	public void Update(float dt)
	{
		OnUpdateDissolve(dt);
		OnUpdateFade(dt);
	}

	private void Reset()
	{
		m_dissolveDuration = 0f;
		m_dissolveVal = 0f;
		m_dissolveEnd = null;
		isDissolving = false;
		m_fadeDuration = 0f;
		m_fadeVal = 1f;
		m_fading = false;
		m_fadeEnd = null;
		UpdateMatFadeKeyWordSt();
		ClearConfig();
	}

	public void OnReset()
	{
		m_matList.Clear();
	}
}
