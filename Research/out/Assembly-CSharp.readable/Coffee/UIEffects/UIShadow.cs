using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[RequireComponent(typeof(Graphic))]
[AddComponentMenu("UI/UIEffects/UIShadow", 100)]
public class UIShadow : BaseMeshEffect, IParameterTexture
{
	private static readonly List<UIShadow> tmpShadows = new List<UIShadow>();

	private static readonly List<UIVertex> s_Verts = new List<UIVertex>(4096);

	private int _graphicVertexCount;

	private UIEffect _uiEffect;

	[Tooltip("How far is the blurring shadow from the graphic.")]
	[FormerlySerializedAs("m_Blur")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_BlurFactor = 1f;

	[Tooltip("Shadow effect style.")]
	[SerializeField]
	private ShadowStyle m_Style = ShadowStyle.Shadow;

	[SerializeField]
	private Color m_EffectColor = new Color(0f, 0f, 0f, 0.5f);

	[SerializeField]
	private Vector2 m_EffectDistance = new Vector2(1f, -1f);

	[SerializeField]
	private bool m_UseGraphicAlpha = true;

	private const float kMaxEffectDistance = 600f;

	public Color effectColor
	{
		get
		{
			return m_EffectColor;
		}
		set
		{
			if (!(m_EffectColor == value))
			{
				m_EffectColor = value;
				SetVerticesDirty();
			}
		}
	}

	public Vector2 effectDistance
	{
		get
		{
			return m_EffectDistance;
		}
		set
		{
			if (value.x > 600f)
			{
				value.x = 600f;
			}
			if (value.x < -600f)
			{
				value.x = -600f;
			}
			if (value.y > 600f)
			{
				value.y = 600f;
			}
			if (value.y < -600f)
			{
				value.y = -600f;
			}
			if (!(m_EffectDistance == value))
			{
				m_EffectDistance = value;
				SetEffectParamsDirty();
			}
		}
	}

	public bool useGraphicAlpha
	{
		get
		{
			return m_UseGraphicAlpha;
		}
		set
		{
			if (m_UseGraphicAlpha != value)
			{
				m_UseGraphicAlpha = value;
				SetEffectParamsDirty();
			}
		}
	}

	public float blurFactor
	{
		get
		{
			return m_BlurFactor;
		}
		set
		{
			value = Mathf.Clamp(value, 0f, 2f);
			if (!Mathf.Approximately(m_BlurFactor, value))
			{
				m_BlurFactor = value;
				SetEffectParamsDirty();
			}
		}
	}

	public ShadowStyle style
	{
		get
		{
			return m_Style;
		}
		set
		{
			if (m_Style != value)
			{
				m_Style = value;
				SetEffectParamsDirty();
			}
		}
	}

	public int parameterIndex { get; set; }

	public ParameterTexture paramTex { get; private set; }

	protected override void OnEnable()
	{
		base.OnEnable();
		_uiEffect = GetComponent<UIEffect>();
		if ((bool)_uiEffect)
		{
			paramTex = _uiEffect.paramTex;
			paramTex.Register(this);
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		_uiEffect = null;
		if (paramTex != null)
		{
			paramTex.Unregister(this);
			paramTex = null;
		}
	}

	public override void ModifyMesh(VertexHelper p1, Graphic p2)
	{
		if (!isActiveAndEnabled || p1.currentVertCount <= 0 || m_Style == ShadowStyle.None)
		{
			return;
		}
		p1.GetUIVertexStream(s_Verts);
		GetComponents(tmpShadows);
		foreach (UIShadow tmpShadow in tmpShadows)
		{
			if (!tmpShadow.isActiveAndEnabled)
			{
				continue;
			}
			if (!(tmpShadow == this))
			{
				break;
			}
			foreach (UIShadow tmpShadow2 in tmpShadows)
			{
				tmpShadow2._graphicVertexCount = s_Verts.Count;
			}
			break;
		}
		tmpShadows.Clear();
		_uiEffect = (_uiEffect ? _uiEffect : GetComponent<UIEffect>());
		int p3 = s_Verts.Count - _graphicVertexCount;
		int p4 = s_Verts.Count;
		if (paramTex != null && (bool)_uiEffect && _uiEffect.isActiveAndEnabled)
		{
			paramTex.SetData(this, 0, _uiEffect.effectFactor);
			paramTex.SetData(this, 1, byte.MaxValue);
			paramTex.SetData(this, 2, m_BlurFactor);
		}
		ApplyShadow(s_Verts, effectColor, ref p3, ref p4, effectDistance, style, useGraphicAlpha);
		p1.Clear();
		p1.AddUIVertexTriangleStream(s_Verts);
		s_Verts.Clear();
	}

	private void ApplyShadow(List<UIVertex> p1, Color p2, ref int p3, ref int p4, Vector2 p5, ShadowStyle p6, bool p7)
	{
		if (p6 != ShadowStyle.None && !(p2.a <= 0f))
		{
			float x = p5.x;
			float y = p5.y;
			ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, x, y, p7);
			switch (p6)
			{
			case ShadowStyle.Shadow3:
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, x, 0f, p7);
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, 0f, y, p7);
				break;
			case ShadowStyle.Outline:
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, x, 0f - y, p7);
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, 0f - x, y, p7);
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, 0f - x, 0f - y, p7);
				break;
			case ShadowStyle.Outline8:
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, x, 0f - y, p7);
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, 0f - x, y, p7);
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, 0f - x, 0f - y, p7);
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, 0f - x, 0f, p7);
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, 0f, 0f - y, p7);
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, x, 0f, p7);
				ApplyShadowZeroAlloc(p1, p2, ref p3, ref p4, 0f, y, p7);
				break;
			}
		}
	}

	private void ApplyShadowZeroAlloc(List<UIVertex> p1, Color p2, ref int p3, ref int p4, float p5, float p6, bool p7)
	{
		int num = p4 - p3;
		int num2 = p1.Count + num;
		if (p1.Capacity < num2)
		{
			p1.Capacity *= 2;
		}
		float num3 = ((paramTex != null && (bool)_uiEffect && _uiEffect.isActiveAndEnabled) ? paramTex.GetNormalizedIndex(this) : (-1f));
		UIVertex item = default;
		for (int i = 0; i < num; i++)
		{
			p1.Add(item);
		}
		int num4 = p1.Count - 1;
		while (num <= num4)
		{
			p1.set_Item(num4, p1.get_Item(num4 - num));
			num4--;
		}
		for (int j = 0; j < num; j++)
		{
			item = p1.get_Item(j + p3 + num);
			Vector3 position = item.position;
			item.position.Set(position.x + p5, position.y + p6, position.z);
			Color color = effectColor;
			color.a = (p7 ? (p2.a * (float)(int)item.color.a / 255f) : p2.a);
			item.color = color;
			if (0f <= num3)
			{
				item.uv0 = new Vector2(item.uv0.x, num3);
			}
			p1.set_Item(j, item);
		}
		p3 = p4;
		p4 = p1.Count;
	}
}
