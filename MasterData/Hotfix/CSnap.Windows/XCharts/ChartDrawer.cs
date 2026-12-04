using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace XCharts;

public static class ChartDrawer
{
	private static UIVertex[] vertex = new UIVertex[4];

	private static List<Vector3> s_CurvesPosList = new List<Vector3>();

	public static void DrawArrow(VertexHelper vh, Vector3 startPos, Vector3 arrowPos, float width, float height, float offset, float dent, Color32 color)
	{
		Vector3 normalized = (arrowPos - startPos).normalized;
		Vector3 vector = arrowPos + (offset + height / 2f) * normalized;
		Vector3 p = vector + (dent - height) * normalized;
		Vector3 vector2 = Vector3.Cross(normalized, Vector3.forward).normalized * width / 2f;
		Vector3 p2 = vector - height * normalized + vector2;
		Vector3 p3 = vector - height * normalized - vector2;
		DrawTriangle(vh, p, vector, p2, color);
		DrawTriangle(vh, p, vector, p3, color);
	}

	public static void DrawLine(VertexHelper vh, Vector3 p1, Vector3 p2, float size, Color32 color)
	{
		if (!(p1 == p2))
		{
			Vector3 vector = Vector3.Cross(p2 - p1, Vector3.forward).normalized * size;
			vertex[0].position = p1 - vector;
			vertex[1].position = p2 - vector;
			vertex[2].position = p2 + vector;
			vertex[3].position = p1 + vector;
			for (int i = 0; i < 4; i++)
			{
				vertex[i].color = color;
				vertex[i].uv0 = Vector2.zero;
			}
			vh.AddUIVertexQuad(vertex);
		}
	}

	public static void DrawDashLine(VertexHelper vh, Vector3 p1, Vector3 p2, float size, Color32 color, float dashLen = 15f, float blankLen = 7f, List<Vector3> posList = null)
	{
		float num = Vector3.Distance(p1, p2);
		if (!(num < 0.1f))
		{
			int num2 = Mathf.CeilToInt(num / (dashLen + blankLen));
			Vector3 normalized = (p2 - p1).normalized;
			Vector3 vector = p1;
			posList?.Clear();
			for (int i = 1; i <= num2; i++)
			{
				posList?.Add(vector);
				Vector3 vector2 = p1 + normalized * num * i / num2;
				Vector3 p3 = vector2 - normalized * blankLen;
				DrawLine(vh, vector, p3, size, color);
				vector = vector2;
			}
			posList?.Add(p2);
			DrawLine(vh, vector, p2, size, color);
		}
	}

	public static void DrawDotLine(VertexHelper vh, Vector3 p1, Vector3 p2, float size, Color32 color, float dotLen = 5f, float blankLen = 5f, List<Vector3> posList = null)
	{
		float num = Vector3.Distance(p1, p2);
		if (!(num < 0.1f))
		{
			int num2 = Mathf.CeilToInt(num / (dotLen + blankLen));
			Vector3 normalized = (p2 - p1).normalized;
			Vector3 vector = p1;
			posList?.Clear();
			for (int i = 1; i <= num2; i++)
			{
				posList?.Add(vector);
				Vector3 vector2 = p1 + normalized * num * i / num2;
				Vector3 p3 = vector2 - normalized * blankLen;
				DrawLine(vh, vector, p3, size, color);
				vector = vector2;
			}
			posList?.Add(p2);
			DrawLine(vh, vector, p2, size, color);
		}
	}

	public static void DrawDashDotLine(VertexHelper vh, Vector3 p1, Vector3 p2, float size, Color32 color, float dashLen = 15f, float blankDotLen = 15f, List<Vector3> posList = null)
	{
		float num = Vector3.Distance(p1, p2);
		if (!(num < 0.1f))
		{
			int num2 = Mathf.CeilToInt(num / (dashLen + blankDotLen));
			Vector3 normalized = (p2 - p1).normalized;
			Vector3 vector = p1;
			posList?.Clear();
			for (int i = 1; i <= num2; i++)
			{
				posList?.Add(vector);
				Vector3 vector2 = p1 + normalized * num * i / num2;
				Vector3 vector3 = vector2 - normalized * blankDotLen;
				DrawLine(vh, vector, vector3, size, color);
				posList?.Add(vector3);
				Vector3 vector4 = vector3 + (blankDotLen - 2f * size) / 2f * normalized;
				Vector3 p3 = vector4 + 2f * size * normalized;
				DrawLine(vh, vector4, p3, size, color);
				posList?.Add(vector4);
				vector = vector2;
			}
			posList?.Add(p2);
			DrawLine(vh, vector, p2, size, color);
		}
	}

	public static void DrawDashDotDotLine(VertexHelper vh, Vector3 p1, Vector3 p2, float size, Color32 color, float dashLen = 15f, float blankDotLen = 20f, List<Vector3> posList = null)
	{
		float num = Vector3.Distance(p1, p2);
		if (!(num < 0.1f))
		{
			int num2 = Mathf.CeilToInt(num / (dashLen + blankDotLen));
			Vector3 normalized = (p2 - p1).normalized;
			Vector3 vector = p1;
			posList?.Clear();
			for (int i = 1; i <= num2; i++)
			{
				posList?.Add(vector);
				Vector3 vector2 = p1 + normalized * num * i / num2;
				Vector3 vector3 = vector2 - normalized * blankDotLen;
				DrawLine(vh, vector, vector3, size, color);
				posList?.Add(vector3);
				Vector3 vector4 = vector3 + (blankDotLen / 2f - 2f * size) / 2f * normalized;
				Vector3 vector5 = vector4 + 2f * size * normalized;
				DrawLine(vh, vector4, vector5, size, color);
				posList?.Add(vector5);
				Vector3 vector6 = vector3 + blankDotLen / 2f * normalized;
				vector6 += (blankDotLen / 4f - 2f * size) / 2f * normalized;
				Vector3 vector7 = vector6 + 2f * size * normalized;
				DrawLine(vh, vector6, vector7, size, color);
				posList?.Add(vector7);
				vector = vector2;
			}
			posList?.Add(p2);
			DrawLine(vh, vector, p2, size, color);
		}
	}

	public static void DrawZebraLine(VertexHelper vh, Vector3 p1, Vector3 p2, float size, float zebraWidth, float zebraGap, Color32 color)
	{
		DrawDotLine(vh, p1, p2, size, color, zebraWidth, zebraGap);
	}

	public static void DrawPolygon(VertexHelper vh, Vector3 p, float radius, Color32 color, bool vertical = true)
	{
		Vector3 p2;
		Vector3 p3;
		Vector3 p4;
		Vector3 p5;
		if (vertical)
		{
			p2 = new Vector3(p.x + radius, p.y - radius);
			p3 = new Vector3(p.x - radius, p.y - radius);
			p4 = new Vector3(p.x - radius, p.y + radius);
			p5 = new Vector3(p.x + radius, p.y + radius);
		}
		else
		{
			p2 = new Vector3(p.x - radius, p.y - radius);
			p3 = new Vector3(p.x - radius, p.y + radius);
			p4 = new Vector3(p.x + radius, p.y + radius);
			p5 = new Vector3(p.x + radius, p.y - radius);
		}
		DrawPolygon(vh, p2, p3, p4, p5, color, color);
	}

	public static void DrawPolygon(VertexHelper vh, Vector3 p1, Vector3 p2, float radius, Color32 color)
	{
		DrawPolygon(vh, p1, p2, radius, color, color);
	}

	public static void DrawPolygon(VertexHelper vh, Vector3 p1, Vector3 p2, float radius, Color32 color, Color32 toColor)
	{
		Vector3 normalized = Vector3.Cross((p2 - p1).normalized, Vector3.forward).normalized;
		Vector3 p3 = p1 + normalized * radius;
		Vector3 p4 = p1 - normalized * radius;
		Vector3 p5 = p2 - normalized * radius;
		Vector3 p6 = p2 + normalized * radius;
		DrawPolygon(vh, p3, p4, p5, p6, color, toColor);
	}

	public static void DrawPolygon(VertexHelper vh, Vector3 p, float xRadius, float yRadius, Color32 color, bool vertical = true)
	{
		DrawPolygon(vh, p, xRadius, yRadius, color, color, vertical);
	}

	public static void DrawPolygon(VertexHelper vh, Vector3 p, float xRadius, float yRadius, Color32 color, Color toColor, bool vertical = true)
	{
		Vector3 p2;
		Vector3 p3;
		Vector3 p4;
		Vector3 p5;
		if (vertical)
		{
			p2 = new Vector3(p.x + xRadius, p.y - yRadius);
			p3 = new Vector3(p.x - xRadius, p.y - yRadius);
			p4 = new Vector3(p.x - xRadius, p.y + yRadius);
			p5 = new Vector3(p.x + xRadius, p.y + yRadius);
		}
		else
		{
			p2 = new Vector3(p.x - xRadius, p.y - yRadius);
			p3 = new Vector3(p.x - xRadius, p.y + yRadius);
			p4 = new Vector3(p.x + xRadius, p.y + yRadius);
			p5 = new Vector3(p.x + xRadius, p.y - yRadius);
		}
		DrawPolygon(vh, p2, p3, p4, p5, color, toColor);
	}

	public static void DrawPolygon(VertexHelper vh, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Color32 color)
	{
		DrawPolygon(vh, p1, p2, p3, p4, color, color);
	}

	public static void DrawPolygon(VertexHelper vh, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Color32 startColor, Color32 toColor)
	{
		vertex[0].position = p1;
		vertex[1].position = p2;
		vertex[2].position = p3;
		vertex[3].position = p4;
		for (int i = 0; i < 4; i++)
		{
			vertex[i].color = ((i >= 2) ? toColor : startColor);
			vertex[i].uv0 = Vector2.zero;
		}
		vh.AddUIVertexQuad(vertex);
	}

	public static void DrawBorder(VertexHelper vh, Vector3 p, float rectWidth, float rectHeight, float borderWidth, Color32 color)
	{
		float num = rectWidth / 2f;
		float num2 = rectHeight / 2f;
		Vector3 vector = new Vector3(p.x - num, p.y - num2);
		Vector3 vector2 = new Vector3(p.x - num - borderWidth, p.y - num2 - borderWidth);
		Vector3 vector3 = new Vector3(p.x - num, p.y + num2);
		Vector3 vector4 = new Vector3(p.x - num - borderWidth, p.y + num2 + borderWidth);
		Vector3 vector5 = new Vector3(p.x + num, p.y + num2);
		Vector3 vector6 = new Vector3(p.x + num + borderWidth, p.y + num2 + borderWidth);
		Vector3 vector7 = new Vector3(p.x + num, p.y - num2);
		Vector3 vector8 = new Vector3(p.x + num + borderWidth, p.y - num2 - borderWidth);
		DrawPolygon(vh, vector, vector2, vector4, vector3, color);
		DrawPolygon(vh, vector3, vector4, vector6, vector5, color);
		DrawPolygon(vh, vector5, vector6, vector8, vector7, color);
		DrawPolygon(vh, vector7, vector8, vector2, vector, color);
	}

	public static void DrawTriangle(VertexHelper vh, Vector3 p1, Vector3 p2, Vector3 p3, Color32 color)
	{
		DrawTriangle(vh, p1, p2, p3, color, color, color);
	}

	public static void DrawTriangle(VertexHelper vh, Vector3 p1, Vector3 p2, Vector3 p3, Color32 color, Color32 color2, Color32 color3)
	{
		UIVertex v = new UIVertex
		{
			position = p1,
			color = color,
			uv0 = Vector3.zero
		};
		UIVertex v2 = new UIVertex
		{
			position = p2,
			color = color2,
			uv0 = Vector3.zero
		};
		UIVertex v3 = new UIVertex
		{
			position = p3,
			color = color3,
			uv0 = Vector3.zero
		};
		int currentVertCount = vh.currentVertCount;
		vh.AddVert(v);
		vh.AddVert(v2);
		vh.AddVert(v3);
		vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
	}

	public static void DrawCricle(VertexHelper vh, Vector3 p, float radius, Color32 color, float smoothness = 2f)
	{
		DrawSector(vh, p, radius, color, 0f, 360f, smoothness);
	}

	public static void DrawEmptyCricle(VertexHelper vh, Vector3 p, float radius, float tickness, Color32 color, Color emptyColor, float smoothness = 2f)
	{
		DrawDoughnut(vh, p, radius - tickness, radius, color, emptyColor, smoothness);
	}

	public static void DrawSector(VertexHelper vh, Vector3 p, float radius, Color32 color, float startDegree, float toDegree, float smoothness = 2f)
	{
		int num = (int)(MathF.PI * 2f * radius / ((smoothness < 0f) ? 2f : smoothness));
		float num2 = startDegree * (MathF.PI / 180f);
		float num3 = (toDegree - startDegree) * (MathF.PI / 180f) / (float)num;
		Vector3 p2 = new Vector3(p.x + radius * Mathf.Sin(num2), p.y + radius * Mathf.Cos(num2));
		for (int i = 0; i <= num; i++)
		{
			float f = num2 + (float)i * num3;
			Vector3 vector = new Vector3(p.x + radius * Mathf.Sin(f), p.y + radius * Mathf.Cos(f));
			DrawTriangle(vh, p, p2, vector, color);
			p2 = vector;
		}
	}

	public static void DrawDoughnut(VertexHelper vh, Vector3 p, float insideRadius, float outsideRadius, Color32 color, Color emptyColor, float smoothness = 2f, float startDegree = 0f, float toDegree = 360f)
	{
		if (insideRadius <= 0f)
		{
			DrawSector(vh, p, outsideRadius, color, startDegree, toDegree, smoothness);
			return;
		}
		int num = (int)(MathF.PI * 2f * outsideRadius / ((smoothness < 0f) ? 2f : smoothness));
		float num2 = startDegree * (MathF.PI / 180f);
		float num3 = (toDegree - startDegree) * (MathF.PI / 180f) / (float)num;
		Vector3 vector = new Vector3(p.x + insideRadius * Mathf.Sin(num2), p.y + insideRadius * Mathf.Cos(num2));
		Vector3 p2 = new Vector3(p.x + outsideRadius * Mathf.Sin(num2), p.y + outsideRadius * Mathf.Cos(num2));
		for (int i = 0; i <= num; i++)
		{
			float f = num2 + (float)i * num3;
			Vector3 vector2 = new Vector3(p.x + outsideRadius * Mathf.Sin(f), p.y + outsideRadius * Mathf.Cos(f));
			Vector3 vector3 = new Vector3(p.x + insideRadius * Mathf.Sin(f), p.y + insideRadius * Mathf.Cos(f));
			if (emptyColor != Color.clear)
			{
				DrawTriangle(vh, p, vector, vector3, emptyColor);
			}
			DrawPolygon(vh, vector, p2, vector2, vector3, color);
			vector = vector3;
			p2 = vector2;
		}
	}

	public static void DrawCurves(VertexHelper vh, Vector3 sp, Vector3 ep, Vector3 cp1, Vector3 cp2, float lineWidth, Color lineColor, float smoothness)
	{
		int segment = (int)(Vector3.Distance(sp, ep) / ((smoothness <= 0f) ? 2f : smoothness));
		ChartHelper.GetBezierList2(ref s_CurvesPosList, sp, ep, segment, cp1, cp2);
		if (s_CurvesPosList.Count > 1)
		{
			Vector3 vector = s_CurvesPosList.get_Item(0);
			_ = Vector3.zero;
			Vector3 vector2 = Vector3.Cross(s_CurvesPosList.get_Item(1) - vector, Vector3.forward).normalized * lineWidth;
			Vector3 p = vector - vector2;
			Vector3 p2 = vector + vector2;
			for (int i = 1; i < s_CurvesPosList.Count; i++)
			{
				Vector3 vector3 = s_CurvesPosList.get_Item(i);
				vector2 = Vector3.Cross(vector3 - vector, Vector3.forward).normalized * lineWidth;
				Vector3 vector4 = vector3 - vector2;
				Vector3 vector5 = vector3 + vector2;
				DrawPolygon(vh, p, vector4, vector5, p2, lineColor);
				p = vector4;
				p2 = vector5;
				vector = vector3;
			}
		}
	}
}
