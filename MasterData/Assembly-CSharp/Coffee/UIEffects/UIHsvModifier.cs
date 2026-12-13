using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[AddComponentMenu("UI/UIEffects/UIHsvModifier", 4)]
public class UIHsvModifier : BaseMaterialEffect
{
	private const uint k_ShaderId = 48u;

	private static readonly ParameterTexture s_ParamTex = new ParameterTexture(7, 128, "_ParamTex");

	[Header("Target")]
	[Tooltip("Target color to affect hsv shift.")]
	[SerializeField]
	[ColorUsage(false)]
	private Color m_TargetColor = Color.red;

	[Tooltip("Color range to affect hsv shift [0 ~ 1].")]
	[SerializeField]
	[Range(0f, 1f)]
	private float m_Range = 0.1f;

	[Header("Adjustment")]
	[Tooltip("Hue shift [-0.5 ~ 0.5].")]
	[SerializeField]
	[Range(-0.5f, 0.5f)]
	private float m_Hue;

	[Tooltip("Saturation shift [-0.5 ~ 0.5].")]
	[SerializeField]
	[Range(-0.5f, 0.5f)]
	private float m_Saturation;

	[Tooltip("Value shift [-0.5 ~ 0.5].")]
	[SerializeField]
	[Range(-0.5f, 0.5f)]
	private float m_Value;

	public Color targetColor
	{
		get
		{
			return m_TargetColor;
		}
		set
		{
			if (!(m_TargetColor == value))
			{
				m_TargetColor = value;
				SetEffectParamsDirty();
			}
		}
	}

	public float range
	{
		get
		{
			return m_Range;
		}
		set
		{
			value = Mathf.Clamp(value, 0f, 1f);
			if (!Mathf.Approximately(m_Range, value))
			{
				m_Range = value;
				SetEffectParamsDirty();
			}
		}
	}

	public float saturation
	{
		get
		{
			return m_Saturation;
		}
		set
		{
			value = Mathf.Clamp(value, -0.5f, 0.5f);
			if (!Mathf.Approximately(m_Saturation, value))
			{
				m_Saturation = value;
				SetEffectParamsDirty();
			}
		}
	}

	public float value
	{
		get
		{
			return m_Value;
		}
		set
		{
			value = Mathf.Clamp(value, -0.5f, 0.5f);
			if (!Mathf.Approximately(m_Value, value))
			{
				m_Value = value;
				SetEffectParamsDirty();
			}
		}
	}

	public float hue
	{
		get
		{
			return m_Hue;
		}
		set
		{
			value = Mathf.Clamp(value, -0.5f, 0.5f);
			if (!Mathf.Approximately(m_Hue, value))
			{
				m_Hue = value;
				SetEffectParamsDirty();
			}
		}
	}

	public override ParameterTexture paramTex => s_ParamTex;

	public override Hash128 GetMaterialHash(Material _1)
	{
		if (!isActiveAndEnabled || !_1 || !_1.shader)
		{
			return BaseMaterialEffect.k_InvalidHash;
		}
		return new Hash128((uint)_1.GetInstanceID(), 48u, 0u, 0u);
	}

	public override void ModifyMaterial(Material _1, Graphic _1)
	{
		GraphicConnector.FindConnector(_1);
		string text = "UIHsvModifier.shader";
		_1.shader = GetShader(text);
		paramTex.RegisterMaterial(_1);
	}

	public override void ModifyMesh(VertexHelper _1, Graphic _1)
	{
		if (isActiveAndEnabled)
		{
			float normalizedIndex = paramTex.GetNormalizedIndex(this);
			UIVertex vertex = default;
			int currentVertCount = _1.currentVertCount;
			for (int i = 0; i < currentVertCount; i++)
			{
				_1.PopulateUIVertex(ref vertex, i);
				vertex.uv0 = new Vector2(UIEffectPacker.ToFloat(vertex.uv0.x, vertex.uv0.y), normalizedIndex);
				_1.SetUIVertex(vertex, i);
			}
		}
	}

	protected override void SetEffectParamsDirty()
	{
		Color.RGBToHSV(m_TargetColor, out var H, out var S, out var V);
		paramTex.SetData(this, 0, H);
		paramTex.SetData(this, 1, S);
		paramTex.SetData(this, 2, V);
		paramTex.SetData(this, 3, m_Range);
		paramTex.SetData(this, 4, m_Hue + 0.5f);
		paramTex.SetData(this, 5, m_Saturation + 0.5f);
		paramTex.SetData(this, 6, m_Value + 0.5f);
	}
}
