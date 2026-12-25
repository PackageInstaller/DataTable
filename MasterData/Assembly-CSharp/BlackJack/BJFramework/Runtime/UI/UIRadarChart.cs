using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

[AddComponentMenu("UIExtend/UIRadarChart", 16)]
public class UIRadarChart : MaskableGraphic
{
	public bool isFill = true;

	[Range(0f, 0.99f)]
	public float fillPercent = 0.8f;

	[Range(0f, 1f)]
	public float[] values;

	[Range(0f, 360f)]
	public float angleOffset;

	public bool useStateLine = true;

	public Color lineColor = Color.white;

	public float lineWidth = 0.5f;

	[Range(0f, 1f)]
	public float lineLength = 0.8f;

	protected override void OnPopulateMesh(VertexHelper p1)
	{
		Vector2 p2 = GetComponent<RectTransform>().rect.size / 2f;
		p1.Clear();
		int num = values.Length;
		for (int i = 0; i < num; i++)
		{
			Vector2 vector = GetPoint(p2, i) * values[i];
			Vector2 vector2 = (isFill ? Vector2.zero : (vector * fillPercent));
			Vector2 vector3 = ((i + 1 >= num) ? (GetPoint(p2, 0) * values[0]) : (GetPoint(p2, i + 1) * values[i + 1]));
			Vector2 vector4 = (isFill ? Vector2.zero : (vector3 * fillPercent));
			p1.AddUIVertexQuad(GetQuad(vector, vector2, vector4, vector3));
			if (useStateLine)
			{
				if (i != 0)
				{
					Vector2 p3 = GetPoint(p2, i) * lineLength;
					Vector2 zero = Vector2.zero;
					p1.AddUIVertexQuad(GetLine(zero, p3));
				}
				if (i + 1 == num)
				{
					Vector2 p4 = GetPoint(p2, 0) * lineLength;
					Vector2 zero2 = Vector2.zero;
					p1.AddUIVertexQuad(GetLine(zero2, p4));
				}
			}
		}
	}

	private UIVertex[] GetLine(Vector2 p1, Vector2 p2)
	{
		UIVertex[] array = new UIVertex[4];
		Vector2[] array2 = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f)
		};
		Vector2 vector = p2 - p1;
		Vector2 vector2 = ((vector.y == 0f) ? new Vector2(0f, 1f) : new Vector2(1f, (0f - vector.x) / vector.y));
		vector2.Normalize();
		vector2 *= lineWidth / 2f;
		Vector2[] array3 = new Vector2[4]
		{
			p1 + vector2,
			p2 + vector2,
			p2 - vector2,
			p1 - vector2
		};
		for (int i = 0; i < 4; i++)
		{
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.color = lineColor;
			simpleVert.position = array3[i];
			simpleVert.uv0 = array2[i];
			array[i] = simpleVert;
		}
		return array;
	}

	private Vector2 GetPoint(Vector2 p1, int p2)
	{
		int num = values.Length;
		float num2 = 360f / (float)num * (float)p2 + angleOffset;
		float num3 = Mathf.Sin(num2 * ((float)Math.PI / 180f));
		float num4 = Mathf.Cos(num2 * ((float)Math.PI / 180f));
		return new Vector2(p1.x * num4, p1.y * num3);
	}

	private UIVertex[] GetQuad(params Vector2[] p1)
	{
		UIVertex[] array = new UIVertex[4];
		Vector2[] array2 = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f)
		};
		for (int i = 0; i < 4; i++)
		{
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.color = color;
			simpleVert.position = p1[i];
			simpleVert.uv0 = array2[i];
			array[i] = simpleVert;
		}
		return array;
	}
}
