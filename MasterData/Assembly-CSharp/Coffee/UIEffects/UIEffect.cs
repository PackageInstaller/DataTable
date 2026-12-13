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

	public override Hash128 GetMaterialHash(Material _1)
	{
		if (!isActiveAndEnabled || !_1 || !_1.shader)
		{
			return BaseMaterialEffect.k_InvalidHash;
		}
		uint num = (uint)(((int)m_EffectMode << 6) + ((int)m_ColorMode << 9) + ((int)m_BlurMode << 11) + ((m_AdvancedBlur ? 1 : 0) << 13));
		return new Hash128((uint)_1.GetInstanceID(), 16 + num, 0u, 0u);
	}

	public override void ModifyMaterial(Material _1, Graphic _1)
	{
		GraphicConnector.FindConnector(_1);
		string text = "UIEffect.shader";
		_1.shader = GetShader(text);
		SetShaderVariants(_1, m_EffectMode, m_ColorMode, m_BlurMode, m_AdvancedBlur ? BlurEx.Ex : BlurEx.None);
		paramTex.RegisterMaterial(_1);
	}

	public override void ModifyMesh(VertexHelper _1, Graphic _1)
	{
		if (!isActiveAndEnabled)
		{
			return;
		}
		float normalizedIndex = paramTex.GetNormalizedIndex(this);
		if (m_BlurMode != BlurMode.None && advancedBlur)
		{
			_1.GetUIVertexStream(BaseMaterialEffect.s_TempVerts);
			_1.Clear();
			int count = BaseMaterialEffect.s_TempVerts.Count;
			int num = (connector.IsText(_1) ? 6 : count);
			Rect _2 = default;
			Rect _3 = default;
			Vector3 a = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			float num2 = (float)blurMode * 6f * 2f;
			for (int i = 0; i < count; i += num)
			{
				GetBounds(BaseMaterialEffect.s_TempVerts, i, num, ref _2, ref _3, _1: true);
				Vector2 vector3 = new Vector2(UIEffectPacker.ToFloat(_3.xMin, _3.yMin), UIEffectPacker.ToFloat(_3.xMax, _3.yMax));
				for (int j = 0; j < num; j += 6)
				{
					Vector3 position = BaseMaterialEffect.s_TempVerts.get_Item(i + j + 1).position;
					Vector3 position2 = BaseMaterialEffect.s_TempVerts.get_Item(i + j + 4).position;
					bool flag = num == 6 || !_2.Contains(position) || !_2.Contains(position2);
					if (flag)
					{
						Vector3 vector4 = BaseMaterialEffect.s_TempVerts.get_Item(i + j + 1).uv0;
						Vector3 vector5 = BaseMaterialEffect.s_TempVerts.get_Item(i + j + 4).uv0;
						Vector3 vector6 = (position + position2) / 2f;
						Vector3 vector7 = (vector4 + vector5) / 2f;
						a = position - position2;
						a.x = 1f + num2 / Mathf.Abs(a.x);
						a.y = 1f + num2 / Mathf.Abs(a.y);
						a.z = 1f + num2 / Mathf.Abs(a.z);
						vector = vector6 - Vector3.Scale(a, vector6);
						vector2 = vector7 - Vector3.Scale(a, vector7);
					}
					for (int k = 0; k < 6; k++)
					{
						UIVertex _4 = BaseMaterialEffect.s_TempVerts.get_Item(i + j + k);
						Vector3 position3 = _4.position;
						Vector2 vector8 = _4.uv0;
						if (flag && (position3.x < _2.xMin || _2.xMax < position3.x))
						{
							position3.x = position3.x * a.x + vector.x;
							vector8.x = vector8.x * a.x + vector2.x;
						}
						if (flag && (position3.y < _2.yMin || _2.yMax < position3.y))
						{
							position3.y = position3.y * a.y + vector.y;
							vector8.y = vector8.y * a.y + vector2.y;
						}
						_4.uv0 = new Vector2(UIEffectPacker.ToFloat((vector8.x + 0.5f) / 2f, (vector8.y + 0.5f) / 2f), normalizedIndex);
						_4.position = position3;
						connector.SetExtraChannel(ref _4, vector3);
						BaseMaterialEffect.s_TempVerts.set_Item(i + j + k, _4);
					}
				}
			}
			_1.AddUIVertexTriangleStream(BaseMaterialEffect.s_TempVerts);
			BaseMaterialEffect.s_TempVerts.Clear();
		}
		else
		{
			int currentVertCount = _1.currentVertCount;
			UIVertex vertex = default;
			for (int l = 0; l < currentVertCount; l++)
			{
				_1.PopulateUIVertex(ref vertex, l);
				Vector2 vector9 = vertex.uv0;
				vertex.uv0 = new Vector2(UIEffectPacker.ToFloat((vector9.x + 0.5f) / 2f, (vector9.y + 0.5f) / 2f), normalizedIndex);
				_1.SetUIVertex(vertex, l);
			}
		}
	}

	protected override void SetEffectParamsDirty()
	{
		paramTex.SetData(this, 0, m_EffectFactor);
		paramTex.SetData(this, 1, m_ColorFactor);
		paramTex.SetData(this, 2, m_BlurFactor);
	}

	private static void GetBounds(List<UIVertex> _1, int _1, int _1, ref Rect _1, ref Rect _1, bool _1)
	{
		Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
		Vector2 vector3 = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 vector4 = new Vector2(float.MinValue, float.MinValue);
		for (int i = _1; i < _1 + _1; i++)
		{
			UIVertex uIVertex = _1.get_Item(i);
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
		_1.Set(vector.x + 0.001f, vector.y + 0.001f, vector2.x - vector.x - 0.002f, vector2.y - vector.y - 0.002f);
		_1.Set(vector3.x, vector3.y, vector4.x - vector3.x, vector4.y - vector3.y);
	}
}
