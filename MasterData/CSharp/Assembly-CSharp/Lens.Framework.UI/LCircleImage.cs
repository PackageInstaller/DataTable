using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LCircleImage : LImage
{
	[SerializeField]
	[Tooltip("圆形或扇形填充比例")]
	[Range(0f, 1f)]
	protected float m_fillPercent = 1f;

	[SerializeField]
	[Tooltip("是否填充圆形")]
	protected bool m_fill = true;

	[SerializeField]
	[Tooltip("圆环宽度")]
	protected float m_thickness = 5f;

	[SerializeField]
	[Tooltip("片段数量")]
	[Range(3f, 128f)]
	protected int m_segments = 20;

	[SerializeField]
	[Range(-360f, 360f)]
	[Tooltip("设置进度条起始点位置")]
	protected float m_startAngle;

	[SerializeField]
	[Tooltip("是否顺时针")]
	protected bool m_clockwise = true;

	[SerializeField]
	[Tooltip("是否使用圆环Shader模式")]
	private bool m_shaderMode;

	[SerializeField]
	[Tooltip("是否使用笔刷模式（Sprite使用横条图片）")]
	private bool m_brushMode;

	protected List<Vector3> m_innerVertices;

	protected List<Vector3> m_outterVertices;

	public float FillPercent
	{
		get
		{
			return m_fillPercent;
		}
		set
		{
			m_fillPercent = value;
			SetParamDirty();
		}
	}

	public bool Fill
	{
		get
		{
			return m_fill;
		}
		set
		{
			m_fill = value;
			SetParamDirty();
		}
	}

	public float Thickness
	{
		get
		{
			return m_thickness;
		}
		set
		{
			m_thickness = value;
			SetParamDirty();
		}
	}

	public int Segments
	{
		get
		{
			return m_segments;
		}
		set
		{
			m_segments = value;
			SetParamDirty();
		}
	}

	public float StartAngle
	{
		get
		{
			return m_startAngle;
		}
		set
		{
			m_startAngle = value;
			SetParamDirty();
		}
	}

	public bool Clockwise
	{
		get
		{
			return m_clockwise;
		}
		set
		{
			m_clockwise = value;
			SetParamDirty();
		}
	}

	public bool ShaderMode
	{
		get
		{
			return m_shaderMode;
		}
		set
		{
			m_shaderMode = value;
			SetAllDirty();
		}
	}

	public bool BrushMode
	{
		get
		{
			return m_brushMode;
		}
		set
		{
			m_brushMode = value;
			SetParamDirty();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_innerVertices = new List<Vector3>();
		m_outterVertices = new List<Vector3>();
	}

	protected void SetParamDirty()
	{
		if (m_shaderMode)
		{
			SetMaterialDirty();
		}
		else
		{
			SetVerticesDirty();
		}
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		if (m_shaderMode)
		{
			base.OnPopulateMesh(vh);
			return;
		}
		vh.Clear();
		m_innerVertices.Clear();
		m_outterVertices.Clear();
		float num = Mathf.Clamp(m_thickness, 0f, rectTransform.rect.width / 2f);
		float num2 = MathF.PI * 2f / (float)Segments;
		int num3 = (int)((float)m_segments * m_fillPercent);
		float num4 = m_startAngle * (MathF.PI / 180f);
		float width = rectTransform.rect.width;
		float height = rectTransform.rect.height;
		float num5 = rectTransform.pivot.x * width;
		float num6 = rectTransform.pivot.x * width - num;
		Vector4 vector = ((overrideSprite != null) ? DataUtility.GetOuterUV(overrideSprite) : Vector4.zero);
		float num7 = (vector.x + vector.z) * 0.5f;
		float num8 = (vector.y + vector.w) * 0.5f;
		float num9 = (vector.z - vector.x) / width;
		float num10 = (vector.w - vector.y) / height;
		float num11 = 0f;
		int num12;
		int num16;
		if (m_fill)
		{
			Vector2 zero = Vector2.zero;
			num12 = num3 + 1;
			UIVertex v = new UIVertex
			{
				color = color,
				position = zero,
				uv0 = Vector4.zero
			};
			if (m_brushMode)
			{
				v.uv0.x = 0f;
				v.uv0.y = 0.5f;
			}
			else
			{
				v.uv0.x = zero.x * num9 + num7;
				v.uv0.y = zero.y * num10 + num8;
			}
			vh.AddVert(v);
			for (int i = 1; i < num12; i++)
			{
				float num13 = 0f;
				num13 = ((!Clockwise) ? num11 : (num11 * -1f));
				float num14 = Mathf.Cos(num13 + num4);
				float num15 = Mathf.Sin(num13 + num4);
				zero = new Vector2(num14 * num5, num15 * num5);
				num11 += num2;
				v = new UIVertex
				{
					color = color,
					position = zero,
					uv0 = Vector4.zero
				};
				if (m_brushMode)
				{
					v.uv0.x = 1f;
					v.uv0.y = 0.5f;
				}
				else
				{
					v.uv0.x = zero.x * num9 + num7;
					v.uv0.y = zero.y * num10 + num8;
				}
				vh.AddVert(v);
				m_outterVertices.Add(zero);
			}
			num16 = num3 * 3;
			int num17 = 0;
			int num18 = 1;
			while (num17 < num16 - 3)
			{
				vh.AddTriangle(num18, 0, num18 + 1);
				num17 += 3;
				num18++;
			}
			if (m_fillPercent >= 1f)
			{
				vh.AddTriangle(num12 - 1, 0, 1);
			}
			return;
		}
		num12 = num3 * 2;
		for (int j = 0; j < num12; j += 2)
		{
			float num19 = 0f;
			num19 = ((!Clockwise) ? num11 : (num11 * -1f));
			float num20 = Mathf.Cos(num19 + num4);
			float num21 = Mathf.Sin(num19 + num4);
			num11 += num2;
			Vector2 zero = new Vector3(num20 * num6, num21 * num6);
			UIVertex v = new UIVertex
			{
				color = color,
				position = zero,
				uv0 = Vector4.zero
			};
			if (m_brushMode)
			{
				v.uv0.x = 0f;
				v.uv0.y = 0.5f;
			}
			else
			{
				v.uv0.x = zero.x * num9 + num7;
				v.uv0.y = zero.y * num10 + num8;
			}
			vh.AddVert(v);
			m_innerVertices.Add(zero);
			zero = new Vector3(num20 * num5, num21 * num5);
			v = new UIVertex
			{
				color = color,
				position = zero,
				uv0 = Vector4.zero
			};
			if (m_brushMode)
			{
				v.uv0.x = 1f;
				v.uv0.y = 0.5f;
			}
			else
			{
				v.uv0.x = zero.x * num9 + num7;
				v.uv0.y = zero.y * num10 + num8;
			}
			vh.AddVert(v);
			m_outterVertices.Add(zero);
		}
		num16 = num3 * 3 * 2;
		int num22 = 0;
		int num23 = 0;
		while (num22 < num16 - 6)
		{
			vh.AddTriangle(num23 + 1, num23, num23 + 3);
			vh.AddTriangle(num23, num23 + 2, num23 + 3);
			num22 += 6;
			num23 += 2;
		}
		if (m_fillPercent >= 1f)
		{
			vh.AddTriangle(num12 - 1, num12 - 2, 1);
			vh.AddTriangle(num12 - 2, 0, 1);
		}
	}

	public override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		if (m_shaderMode)
		{
			return base.IsRaycastLocationValid(screenPoint, eventCamera);
		}
		if (overrideSprite == null)
		{
			return true;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out var localPoint);
		return IsPointInCircle(localPoint, m_outterVertices, m_innerVertices);
	}

	public override void Rebuild(CanvasUpdate update)
	{
		if (m_shaderMode)
		{
			material.SetFloat("_OuterRadius", 1f);
			float value = 0f;
			if (!m_fill)
			{
				float num = rectTransform.rect.width / 2f;
				float num2 = Mathf.Clamp(m_thickness, 0f, num);
				value = 1f - num2 / num;
			}
			material.SetFloat("_InnerRadius", value);
			material.SetFloat("_StartAngle", m_startAngle);
			material.SetFloat("_Clockwise", m_clockwise ? 1f : 0f);
			material.SetFloat("_FillPercent", m_fillPercent);
		}
		base.Rebuild(update);
	}

	private bool IsPointInCircle(Vector2 p, List<Vector3> outterVertices, List<Vector3> innerVertices)
	{
		int crossNumber = 0;
		RayCrossing(p, innerVertices, ref crossNumber);
		RayCrossing(p, outterVertices, ref crossNumber);
		return (crossNumber & 1) == 1;
	}

	private void RayCrossing(Vector2 p, List<Vector3> vertices, ref int crossNumber)
	{
		int i = 0;
		for (int count = vertices.Count; i < count; i++)
		{
			Vector3 vector = vertices.get_Item(i);
			Vector3 vector2 = vertices.get_Item((i + 1) % count);
			if (((vector.y <= p.y && vector2.y > p.y) || (vector.y > p.y && vector2.y <= p.y)) && p.x < vector.x + (p.y - vector.y) / (vector2.y - vector.y) * (vector2.x - vector.x))
			{
				crossNumber++;
			}
		}
	}
}
