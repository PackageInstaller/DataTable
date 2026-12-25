using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[ExecuteInEditMode]
[RequireComponent(typeof(Graphic))]
[DisallowMultipleComponent]
[AddComponentMenu("UI/UIEffects/UIEffect", 1)]
public class UIEffect : BaseMaterialEffect, IMaterialModifier
{
	private enum BlurEx
	{
		None,
		Ex
	}

	private const uint k_ShaderId = 16u;

	private static readonly ParameterTexture s_ParamTex = new ParameterTexture(4, 1024, "_ParamTex");

	[FormerlySerializedAs("m_ToneLevel")]
	[Tooltip("Effect factor between 0(no effect) and 1(complete effect).")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_EffectFactor = 1f;

	[Tooltip("Color effect factor between 0(no effect) and 1(complete effect).")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_ColorFactor = 1f;

	[FormerlySerializedAs("m_Blur")]
	[Tooltip("How far is the blurring from the graphic.")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_BlurFactor = 1f;

	[FormerlySerializedAs("m_ToneMode")]
	[Tooltip("Effect mode")]
	[SerializeField]
	private EffectMode m_EffectMode;

	[Tooltip("Color effect mode")]
	[SerializeField]
	private ColorMode m_ColorMode;

	[Tooltip("Blur effect mode")]
	[SerializeField]
	private BlurMode m_BlurMode;

	[Tooltip("Advanced blurring remove common artifacts in the blur effect for uGUI.")]
	[SerializeField]
	private bool m_AdvancedBlur;

	public AdditionalCanvasShaderChannels uvMaskChannel => connector.extraChannel;

	public float effectFactor
	{
		get
		{
			return m_EffectFactor;
		}
		set
		{
			value = Mathf.Clamp(value, 0f, 1f);
			if (!Mathf.Approximately(m_EffectFactor, value))
			{
				m_EffectFactor = value;
				SetEffectParamsDirty();
			}
		}
	}

	public float colorFactor
	{
		get
		{
			return m_ColorFactor;
		}
		set
		{
			value = Mathf.Clamp(value, 0f, 1f);
			if (!Mathf.Approximately(m_ColorFactor, value))
			{
				m_ColorFactor = value;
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
			value = Mathf.Clamp(value, 0f, 1f);
			if (!Mathf.Approximately(m_BlurFactor, value))
			{
				m_BlurFactor = value;
				SetEffectParamsDirty();
			}
		}
	}

	public EffectMode effectMode
	{
		get
		{
			return m_EffectMode;
		}
		set
		{
			if (m_EffectMode != value)
			{
				m_EffectMode = value;
				SetMaterialDirty();
			}
		}
	}

	public ColorMode colorMode
	{
		get
		{
			return m_ColorMode;
		}
		set
		{
			if (m_ColorMode != value)
			{
				m_ColorMode = value;
				SetMaterialDirty();
			}
		}
	}

	public BlurMode blurMode
	{
		get
		{
			return m_BlurMode;
		}
		set
		{
			if (m_BlurMode != value)
			{
				m_BlurMode = value;
				SetMaterialDirty();
			}
		}
	}

	public override ParameterTexture paramTex => s_ParamTex;

	public bool advancedBlur
	{
		get
		{
			return m_AdvancedBlur;
		}
		set
		{
			if (m_AdvancedBlur != value)
			{
				m_AdvancedBlur = value;
				SetVerticesDirty();
				SetMaterialDirty();
			}
		}
	}

	public override Hash128 GetMaterialHash(Material p1)
	{
		if (!isActiveAndEnabled || !p1 || !p1.shader)
		{
			return BaseMaterialEffect.k_InvalidHash;
		}
		uint num = (uint)(((int)m_EffectMode << 6) + ((int)m_ColorMode << 9) + ((int)m_BlurMode << 11) + ((m_AdvancedBlur ? 1 : 0) << 13));
		return new Hash128((uint)p1.GetInstanceID(), 16 + num, 0u, 0u);
	}

	public override void ModifyMaterial(Material p1, Graphic p2)
	{
		GraphicConnector.FindConnector(p2);
		string p3 = "UIEffect.shader";
		p1.shader = GetShader(p3);
		SetShaderVariants(p1, m_EffectMode, m_ColorMode, m_BlurMode, m_AdvancedBlur ? BlurEx.Ex : BlurEx.None);
		paramTex.RegisterMaterial(p1);
	}

	public override void ModifyMesh(VertexHelper p1, Graphic p2)
	{
		if (!isActiveAndEnabled)
		{
			return;
		}
		float normalizedIndex = paramTex.GetNormalizedIndex(this);
		if (m_BlurMode != BlurMode.None && advancedBlur)
		{
			p1.GetUIVertexStream(BaseMaterialEffect.s_TempVerts);
			p1.Clear();
			int count = BaseMaterialEffect.s_TempVerts.Count;
			int num = (connector.IsText(p2) ? 6 : count);
			Rect p3 = default;
			Rect p4 = default;
			Vector3 a = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			float num2 = (float)blurMode * 6f * 2f;
			for (int i = 0; i < count; i += num)
			{
				GetBounds(BaseMaterialEffect.s_TempVerts, i, num, ref p3, ref p4, p6: true);
				Vector2 p5 = new Vector2(UIEffectPacker.ToFloat(p4.xMin, p4.yMin), UIEffectPacker.ToFloat(p4.xMax, p4.yMax));
				for (int j = 0; j < num; j += 6)
				{
					Vector3 position = BaseMaterialEffect.s_TempVerts.get_Item(i + j + 1).position;
					Vector3 position2 = BaseMaterialEffect.s_TempVerts.get_Item(i + j + 4).position;
					bool flag = num == 6 || !p3.Contains(position) || !p3.Contains(position2);
					if (flag)
					{
						Vector3 vector3 = BaseMaterialEffect.s_TempVerts.get_Item(i + j + 1).uv0;
						Vector3 vector4 = BaseMaterialEffect.s_TempVerts.get_Item(i + j + 4).uv0;
						Vector3 vector5 = (position + position2) / 2f;
						Vector3 vector6 = (vector3 + vector4) / 2f;
						a = position - position2;
						a.x = 1f + num2 / Mathf.Abs(a.x);
						a.y = 1f + num2 / Mathf.Abs(a.y);
						a.z = 1f + num2 / Mathf.Abs(a.z);
						vector = vector5 - Vector3.Scale(a, vector5);
						vector2 = vector6 - Vector3.Scale(a, vector6);
					}
					for (int k = 0; k < 6; k++)
					{
						UIVertex p6 = BaseMaterialEffect.s_TempVerts.get_Item(i + j + k);
						Vector3 position3 = p6.position;
						Vector2 vector7 = p6.uv0;
						if (flag && (position3.x < p3.xMin || p3.xMax < position3.x))
						{
							position3.x = position3.x * a.x + vector.x;
							vector7.x = vector7.x * a.x + vector2.x;
						}
						if (flag && (position3.y < p3.yMin || p3.yMax < position3.y))
						{
							position3.y = position3.y * a.y + vector.y;
							vector7.y = vector7.y * a.y + vector2.y;
						}
						p6.uv0 = new Vector2(UIEffectPacker.ToFloat((vector7.x + 0.5f) / 2f, (vector7.y + 0.5f) / 2f), normalizedIndex);
						p6.position = position3;
						connector.SetExtraChannel(ref p6, p5);
						BaseMaterialEffect.s_TempVerts.set_Item(i + j + k, p6);
					}
				}
			}
			p1.AddUIVertexTriangleStream(BaseMaterialEffect.s_TempVerts);
			BaseMaterialEffect.s_TempVerts.Clear();
		}
		else
		{
			int currentVertCount = p1.currentVertCount;
			UIVertex vertex = default;
			for (int l = 0; l < currentVertCount; l++)
			{
				p1.PopulateUIVertex(ref vertex, l);
				Vector2 vector8 = vertex.uv0;
				vertex.uv0 = new Vector2(UIEffectPacker.ToFloat((vector8.x + 0.5f) / 2f, (vector8.y + 0.5f) / 2f), normalizedIndex);
				p1.SetUIVertex(vertex, l);
			}
		}
	}

	protected override void SetEffectParamsDirty()
	{
		paramTex.SetData(this, 0, m_EffectFactor);
		paramTex.SetData(this, 1, m_ColorFactor);
		paramTex.SetData(this, 2, m_BlurFactor);
	}

	private static void GetBounds(List<UIVertex> p1, int p2, int p3, ref Rect p4, ref Rect p5, bool p6)
	{
		Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
		Vector2 vector3 = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 vector4 = new Vector2(float.MinValue, float.MinValue);
		for (int i = p2; i < p2 + p3; i++)
		{
			UIVertex uIVertex = p1.get_Item(i);
			Vector2 vector5 = uIVertex.uv0;
			Vector3 position = uIVertex.position;
			if (vector.x >= position.x && vector.y >= position.y)
			{
				vector = position;
			}
			else if (vector2.x <= position.x && vector2.y <= position.y)
			{
				vector2 = position;
			}
			if (vector3.x >= vector5.x && vector3.y >= vector5.y)
			{
				vector3 = vector5;
			}
			else if (vector4.x <= vector5.x && vector4.y <= vector5.y)
			{
				vector4 = vector5;
			}
		}
		p4.Set(vector.x + 0.001f, vector.y + 0.001f, vector2.x - vector.x - 0.002f, vector2.y - vector.y - 0.002f);
		p5.Set(vector3.x, vector3.y, vector4.x - vector3.x, vector4.y - vector3.y);
	}
}
