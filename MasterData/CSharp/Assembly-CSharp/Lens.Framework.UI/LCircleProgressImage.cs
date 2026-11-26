using System;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LCircleProgressImage : LCircleImage
{
	[SerializeField]
	[Range(0f, 20f)]
	[Tooltip("弧形顶点个数")]
	private int m_scSegments = 9;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("最小值")]
	private float m_minPercentage;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("最大值")]
	private float m_maxPercentage = 1f;

	public int SemiSegments
	{
		get
		{
			return m_scSegments;
		}
		set
		{
			m_scSegments = value;
			SetParamDirty();
		}
	}

	private float MinPercentage
	{
		get
		{
			return m_minPercentage;
		}
		set
		{
			m_minPercentage = value;
			FillPercent = Mathf.Clamp(FillPercent, m_minPercentage, m_maxPercentage);
		}
	}

	private float MaxPercentage
	{
		get
		{
			return m_minPercentage;
		}
		set
		{
			m_maxPercentage = value;
			FillPercent = Mathf.Clamp(FillPercent, m_minPercentage, m_maxPercentage);
		}
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		m_fillPercent = Mathf.Clamp(FillPercent, m_minPercentage, m_maxPercentage);
		vh.Clear();
		m_innerVertices.Clear();
		m_outterVertices.Clear();
		float num = Mathf.Clamp(Thickness, 0f, rectTransform.rect.width / 2f);
		float num2 = MathF.PI * 2f * FillPercent;
		float num3 = StartAngle * (MathF.PI / 180f);
		float num4 = MathF.PI * 2f / (float)Segments;
		int num5 = Mathf.CeilToInt(num2 / num4);
		float width = rectTransform.rect.width;
		float height = rectTransform.rect.height;
		float num6 = rectTransform.pivot.x * width;
		float num7 = rectTransform.pivot.x * width - num;
		Vector4 vector = ((overrideSprite != null) ? DataUtility.GetOuterUV(overrideSprite) : Vector4.zero);
		float num8 = (vector.x + vector.z) * 0.5f;
		float num9 = (vector.y + vector.w) * 0.5f;
		float num10 = (vector.z - vector.x) / width;
		float num11 = (vector.w - vector.y) / height;
		float num12 = 0f;
		int num13 = num5 * 2;
		for (int i = 0; i < num13; i += 2)
		{
			float num14 = 0f;
			num14 = ((!Clockwise) ? num12 : (num12 * -1f));
			float num15 = Mathf.Cos(num14 + num3);
			float num16 = Mathf.Sin(num14 + num3);
			num12 = Mathf.Min(num2, num12 + num4);
			Vector2 vector2 = new Vector3(num15 * num7, num16 * num7);
			UIVertex v = new UIVertex
			{
				color = color,
				position = vector2,
				uv0 = new Vector2(vector2.x * num10 + num8, vector2.y * num11 + num9)
			};
			m_innerVertices.Add(vector2);
			vector2 = new Vector3(num15 * num6, num16 * num6);
			UIVertex v2 = new UIVertex
			{
				color = color,
				position = vector2,
				uv0 = new Vector2(vector2.x * num10 + num8, vector2.y * num11 + num9)
			};
			m_outterVertices.Add(vector2);
			if (Clockwise)
			{
				vh.AddVert(v2);
				vh.AddVert(v);
			}
			else
			{
				vh.AddVert(v);
				vh.AddVert(v2);
			}
		}
		int num17 = num5 * 3 * 2;
		int num18 = 0;
		int num19 = 0;
		while (num18 < num17 - 6)
		{
			vh.AddTriangle(num19 + 1, num19, num19 + 3);
			vh.AddTriangle(num19, num19 + 2, num19 + 3);
			num18 += 6;
			num19 += 2;
		}
		if (FillPercent >= 1f)
		{
			vh.AddTriangle(num13 - 1, num13 - 2, 1);
			vh.AddTriangle(num13 - 2, 0, 1);
		}
		else
		{
			if (num13 <= 0)
			{
				return;
			}
			float num20 = 0f;
			num20 = ((!Clockwise) ? num12 : (num12 * -1f));
			float num21 = num6 - num * 0.5f;
			float num22 = num21 * Mathf.Cos(num3);
			float num23 = num21 * Mathf.Sin(num3);
			float num24 = num21 * Mathf.Cos(num20 + num3);
			float num25 = num21 * Mathf.Sin(num20 + num3);
			float num26 = 180f / (float)(m_scSegments + 1) * (MathF.PI / 180f);
			float num27 = num * 0.5f;
			int idx = 1;
			int idx2 = num13 - 2;
			int idx3 = num13 - 1;
			if (Clockwise)
			{
				for (int num28 = m_scSegments; num28 > 0; num28--)
				{
					float num29 = (num26 + num26 * (float)num28) * -1f;
					Vector2 vector2 = new Vector3(Mathf.Cos(num3 - num29) * num27 + num22, Mathf.Sin(num3 - num29) * num27 + num23);
					vh.AddVert(new UIVertex
					{
						color = color,
						position = vector2,
						uv0 = new Vector2(vector2.x * num10 + num8, vector2.y * num11 + num9)
					});
					vh.AddTriangle(0, idx, num13);
					idx = num13;
					num13++;
					num29 = num29 + num20 + num3;
					vector2 = new Vector3(Mathf.Cos(num29) * num27 + num24, Mathf.Sin(num29) * num27 + num25);
					vh.AddVert(new UIVertex
					{
						color = color,
						position = vector2,
						uv0 = new Vector2(vector2.x * num10 + num8, vector2.y * num11 + num9)
					});
					vh.AddTriangle(idx2, num13, idx3);
					idx3 = num13;
					num13++;
				}
			}
			else
			{
				for (int j = 0; j < m_scSegments; j++)
				{
					float num30 = num26 + num26 * (float)j;
					Vector2 vector2 = new Vector3(Mathf.Cos(num3 - num30) * num27 + num22, Mathf.Sin(num3 - num30) * num27 + num23);
					vh.AddVert(new UIVertex
					{
						color = color,
						position = vector2,
						uv0 = new Vector2(vector2.x * num10 + num8, vector2.y * num11 + num9)
					});
					vh.AddTriangle(0, idx, num13);
					idx = num13;
					num13++;
					num30 = num30 + num20 + num3;
					vector2 = new Vector3(Mathf.Cos(num30) * num27 + num24, Mathf.Sin(num30) * num27 + num25);
					vh.AddVert(new UIVertex
					{
						color = color,
						position = vector2,
						uv0 = new Vector2(vector2.x * num10 + num8, vector2.y * num11 + num9)
					});
					vh.AddTriangle(idx2, num13, idx3);
					idx3 = num13;
					num13++;
				}
			}
		}
	}
}
