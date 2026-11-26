using System;
using Lens.Framework.Manager;
using TMPro;
using UnityEngine;

namespace Lens.Framework.UI;

[Serializable]
public class LTMPStyle : IInstanceProperties, IClone<LTMPStyle>, IEquatable<LTMPStyle>
{
	public bool enable;

	[Header("Outline")]
	public bool useOutline;

	[Range(0f, 1f)]
	public float outlineWidth;

	public Color outlineColor = Color.black;

	[Header("Underlay")]
	public bool useUnderlay;

	public Color underlayColor = new Color(0f, 0f, 0f, 0.5f);

	public Vector2 underlayOffset;

	[Range(-1f, 1f)]
	public float underlayDilate;

	[Range(0f, 1f)]
	public float underlaySoftness;

	[Header("Glow (MSDF)")]
	public bool useGlow;

	public Color glowColor = Color.white;

	[Range(0f, 1f)]
	public float glowOffset;

	[Range(0f, 1f)]
	public float glowInner;

	[Range(0f, 1f)]
	public float glowOuter;

	[Range(1f, 0f)]
	public float glowPower;

	[Header("Render")]
	public int renderQueue;

	protected Texture p_mainTex;

	protected float p_dilateOffset;

	public static float extraDilate = 0f;

	private static MaterialInstanceManager<LTMPStyle> s_materialInstanceManager = new MaterialInstanceManager<LTMPStyle>();

	private Material m_instanceMaterial;

	public Texture mainTex
	{
		get
		{
			return p_mainTex;
		}
		set
		{
			p_mainTex = value;
		}
	}

	public float dilateOffset
	{
		get
		{
			return p_dilateOffset + extraDilate;
		}
		set
		{
			p_dilateOffset = value;
		}
	}

	public static void ClearCache()
	{
		s_materialInstanceManager.DestroyAll();
	}

	public ApplyResult Apply(LTextMeshProUGUI t)
	{
		if (t == null)
		{
			return ApplyResult.Error;
		}
		TMP_FontAsset font = t.font;
		if (font == null)
		{
			return ApplyResult.Error;
		}
		if (t.fontSharedMaterial == null)
		{
			return ApplyResult.Error;
		}
		if (!useOutline && !useUnderlay && !useGlow && t.fontSharedMaterial.mainTexture == font.material.mainTexture && dilateOffset == 0f && renderQueue == 0)
		{
			return ApplyResult.NoRedirect;
		}
		p_mainTex = font.material.mainTexture;
		Material material = s_materialInstanceManager.Get(font.material, this);
		if (renderQueue > 0)
		{
			material.renderQueue = renderQueue;
		}
		t.fontSharedMaterial = material;
		if (m_instanceMaterial != null)
		{
			s_materialInstanceManager.Release(m_instanceMaterial);
		}
		m_instanceMaterial = material;
		return ApplyResult.CreatedShared;
	}

	public void Release(LTextMeshProUGUI t)
	{
		s_materialInstanceManager.Release(m_instanceMaterial);
		m_instanceMaterial = null;
		if (t != null && t.font != null)
		{
			t.fontSharedMaterial = t.font.material;
		}
	}

	public Material ApplyProperties(Material instance)
	{
		instance.hideFlags = HideFlags.DontSave;
		float num = instance.GetFloat(ShaderUtilities.ID_FaceDilate);
		instance.SetTexture(ShaderUtilities.ID_MainTex, p_mainTex);
		instance.SetFloat(ShaderUtilities.ID_FaceDilate, num + dilateOffset);
		if (useOutline)
		{
			instance.EnableKeyword("OUTLINE_ON");
			instance.SetFloat(ShaderUtilities.ID_OutlineWidth, outlineWidth);
			instance.SetColor(ShaderUtilities.ID_OutlineColor, outlineColor);
		}
		else
		{
			instance.DisableKeyword("OUTLINE_ON");
			instance.SetFloat(ShaderUtilities.ID_OutlineWidth, 0f);
		}
		if (useUnderlay)
		{
			instance.EnableKeyword("UNDERLAY_ON");
			instance.SetColor(ShaderUtilities.ID_UnderlayColor, underlayColor);
			instance.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, underlayOffset.x);
			instance.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, underlayOffset.y);
			instance.SetFloat(ShaderUtilities.ID_UnderlayDilate, underlayDilate);
			instance.SetFloat(ShaderUtilities.ID_UnderlaySoftness, underlaySoftness);
		}
		else
		{
			instance.DisableKeyword("UNDERLAY_ON");
		}
		int nameID = Shader.PropertyToID("_GlowColor");
		int nameID2 = Shader.PropertyToID("_GlowOffset");
		int nameID3 = Shader.PropertyToID("_GlowInner");
		int nameID4 = Shader.PropertyToID("_GlowOuter");
		int nameID5 = Shader.PropertyToID("_GlowPower");
		if (useGlow)
		{
			instance.EnableKeyword("GLOW_ON");
			if (instance.HasProperty(nameID))
			{
				instance.SetColor(nameID, glowColor);
			}
			if (instance.HasProperty(nameID2))
			{
				instance.SetFloat(nameID2, glowOffset);
			}
			if (instance.HasProperty(nameID3))
			{
				instance.SetFloat(nameID3, glowInner);
			}
			if (instance.HasProperty(nameID4))
			{
				instance.SetFloat(nameID4, glowOuter);
			}
			if (glowPower != 0f && instance.HasProperty(nameID5))
			{
				instance.SetFloat(nameID5, glowPower);
			}
		}
		else
		{
			instance.DisableKeyword("GLOW_ON");
		}
		if (renderQueue > 0)
		{
			instance.renderQueue = renderQueue;
		}
		return instance;
	}

	public LTMPStyle Clone()
	{
		LTMPStyle lTMPStyle = new LTMPStyle();
		lTMPStyle.CopyFrom(this);
		lTMPStyle.p_mainTex = p_mainTex;
		lTMPStyle.p_dilateOffset = p_dilateOffset;
		return lTMPStyle;
	}

	public void CopyFrom(LTMPStyle o)
	{
		useOutline = o.useOutline;
		useGlow = o.useGlow;
		useUnderlay = o.useUnderlay;
		glowColor = o.glowColor;
		glowInner = o.glowInner;
		glowOuter = o.glowOuter;
		glowOffset = o.glowOffset;
		glowPower = o.glowPower;
		outlineColor = o.outlineColor;
		outlineWidth = o.outlineWidth;
		underlayOffset = o.underlayOffset;
		underlayColor = o.underlayColor;
		underlayDilate = o.underlayDilate;
		underlaySoftness = o.underlaySoftness;
		renderQueue = o.renderQueue;
	}

	public bool Equals(LTMPStyle o)
	{
		if (o == null || renderQueue != o.renderQueue || useOutline != o.useOutline || useUnderlay != o.useUnderlay || useGlow != o.useGlow || p_mainTex != o.p_mainTex || !p_dilateOffset.Equals(o.p_dilateOffset))
		{
			return false;
		}
		if (useOutline && (!outlineWidth.Equals(o.outlineWidth) || !outlineColor.Equals(o.outlineColor)))
		{
			return false;
		}
		if (useUnderlay && (!underlayColor.Equals(o.underlayColor) || !underlayOffset.Equals(o.underlayOffset) || !underlaySoftness.Equals(o.underlaySoftness)))
		{
			return false;
		}
		if (useGlow && (!glowColor.Equals(o.glowColor) || !glowOffset.Equals(o.glowOffset) || !glowInner.Equals(o.glowInner) || !glowOuter.Equals(o.glowOuter) || !glowPower.Equals(o.glowPower)))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		int hashCode = renderQueue.GetHashCode();
		hashCode = hashCode * 31 + (useOutline ? 1 : 0);
		if (useOutline)
		{
			hashCode = hashCode * 31 + outlineWidth.GetHashCode();
			hashCode = hashCode * 31 + outlineColor.GetHashCode();
		}
		hashCode = hashCode * 31 + (useUnderlay ? 1 : 0);
		if (useUnderlay)
		{
			hashCode = hashCode * 31 + underlayColor.GetHashCode();
			hashCode = hashCode * 31 + underlayOffset.GetHashCode();
			hashCode = hashCode * 31 + underlaySoftness.GetHashCode();
		}
		hashCode = hashCode * 31 + (useGlow ? 1 : 0);
		if (useGlow)
		{
			hashCode = hashCode * 31 + glowColor.GetHashCode();
			hashCode = hashCode * 31 + glowOffset.GetHashCode();
			hashCode = hashCode * 31 + glowInner.GetHashCode();
			hashCode = hashCode * 31 + glowOuter.GetHashCode();
			hashCode = hashCode * 31 + glowPower.GetHashCode();
		}
		hashCode = hashCode * 31 + (p_mainTex?.GetHashCode() ?? 0);
		return hashCode * 31 + p_dilateOffset.GetHashCode();
	}
}
