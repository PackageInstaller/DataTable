using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class LRadarChart : MaskableGraphic
{
	[SerializeField]
	[Tooltip("顶点数量")]
	private int dimensions = 6;

	[SerializeField]
	[Tooltip("雷达图最大半径")]
	private float radius = 100f;

	[SerializeField]
	[Tooltip("每个顶点的数值（0~1），设置顶点数量时会自动填充")]
	private float[] values;

	[SerializeField]
	[Tooltip("是否绘制中间填充区域图形")]
	private bool drawFill = true;

	[SerializeField]
	[Tooltip("是否绘制中间图形的外轮廓")]
	private bool drawOutline = true;

	[SerializeField]
	[Tooltip("轮廓线宽度")]
	private float outlineThickness = 2f;

	[SerializeField]
	[Tooltip("轮廓线颜色")]
	private Color outlineColor = Color.white;

	[SerializeField]
	[Tooltip("是否绘制背景网格")]
	private bool drawGrid = true;

	[SerializeField]
	[Tooltip("背景网格层数")]
	private int gridCount = 4;

	[SerializeField]
	[Tooltip("背景网格线宽")]
	private float gridThickness = 1f;

	[SerializeField]
	[Tooltip("背景网格颜色")]
	private Color gridColor = Color.white;

	[SerializeField]
	[Tooltip("是否绘制从中心到每个顶点方向的轴线")]
	private bool drawAxes = true;

	[SerializeField]
	[Tooltip("轴线宽度")]
	private float axesThickness = 1f;

	[SerializeField]
	[Tooltip("轴线颜色")]
	private Color axesColor = Color.white;

	public int SetDimensions
	{
		get
		{
			return dimensions;
		}
		set
		{
			int num = Mathf.Clamp(value, 3, 12);
			if (dimensions != num)
			{
				dimensions = num;
				ResizeValueArray();
				SetVerticesDirty();
			}
		}
	}

	public float Radius
	{
		get
		{
			return radius;
		}
		set
		{
			float b = Mathf.Max(0f, value);
			if (!Mathf.Approximately(radius, b))
			{
				radius = b;
				SetVerticesDirty();
			}
		}
	}

	public float[] Values => values;

	public void SetValue(int index, float value)
	{
		if (values != null && index >= 0 && index < values.Length)
		{
			values[index] = Mathf.Clamp01(value);
			SetVerticesDirty();
		}
	}

	public void SetValues(float[] newValues)
	{
		if (newValues != null && newValues.Length >= 3)
		{
			dimensions = Mathf.Clamp(newValues.Length, 3, 12);
			values = new float[dimensions];
			for (int i = 0; i < dimensions; i++)
			{
				values[i] = Mathf.Clamp01(newValues[i]);
			}
			SetVerticesDirty();
		}
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
		if (dimensions >= 3 && values != null && values.Length == dimensions)
		{
			Vector2 zero = Vector2.zero;
			if (drawGrid)
			{
				DrawGrid(vh, zero);
			}
			if (drawAxes)
			{
				DrawAxes(vh, zero);
			}
			if (drawFill)
			{
				DrawFill(vh, zero);
			}
			if (drawOutline)
			{
				DrawOutline(vh, zero);
			}
		}
	}

	private void ResizeValueArray()
	{
		if (values == null)
		{
			values = CreateDefaultValues(dimensions);
		}
		else
		{
			if (values.Length == dimensions)
			{
				return;
			}
			float[] array = values;
			values = new float[dimensions];
			for (int i = 0; i < dimensions; i++)
			{
				if (i < array.Length)
				{
					values[i] = Mathf.Clamp01(array[i]);
				}
				else
				{
					values[i] = 1f;
				}
			}
		}
	}

	private float[] CreateDefaultValues(int count)
	{
		float[] array = new float[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = 1f;
		}
		return array;
	}

	private void DrawFill(VertexHelper vh, Vector2 center)
	{
		int currentVertCount = vh.currentVertCount;
		AddVertex(vh, center, color);
		for (int i = 0; i < dimensions; i++)
		{
			Vector2 pointByValue = GetPointByValue(center, i, values[i], radius);
			AddVertex(vh, pointByValue, color);
		}
		for (int j = 0; j < dimensions; j++)
		{
			int idx = currentVertCount;
			int idx2 = currentVertCount + j + 1;
			int idx3 = currentVertCount + (j + 1) % dimensions + 1;
			vh.AddTriangle(idx, idx2, idx3);
		}
	}

	private void DrawGrid(VertexHelper vh, Vector2 center)
	{
		if (gridCount <= 0 || gridThickness <= 0f)
		{
			return;
		}
		for (int i = 1; i <= gridCount; i++)
		{
			float value = (float)i / (float)gridCount;
			Vector2[] array = new Vector2[dimensions];
			for (int j = 0; j < dimensions; j++)
			{
				array[j] = GetPointByValue(center, j, value, radius);
			}
			for (int k = 0; k < dimensions; k++)
			{
				Vector2 start = array[k];
				Vector2 end = array[(k + 1) % dimensions];
				AddLine(vh, start, end, gridThickness, gridColor);
			}
		}
	}

	private void DrawAxes(VertexHelper vh, Vector2 center)
	{
		if (!(axesThickness <= 0f))
		{
			for (int i = 0; i < dimensions; i++)
			{
				Vector2 pointByValue = GetPointByValue(center, i, 1f, radius);
				AddLine(vh, center, pointByValue, axesThickness, axesColor);
			}
		}
	}

	private void DrawOutline(VertexHelper vh, Vector2 center)
	{
		if (!(outlineThickness <= 0f))
		{
			Vector2[] array = new Vector2[dimensions];
			for (int i = 0; i < dimensions; i++)
			{
				array[i] = GetPointByValue(center, i, values[i], radius);
			}
			for (int j = 0; j < dimensions; j++)
			{
				Vector2 start = array[j];
				Vector2 end = array[(j + 1) % dimensions];
				AddLine(vh, start, end, outlineThickness, outlineColor);
			}
		}
	}

	private void ClampAllValues()
	{
		if (values != null)
		{
			for (int i = 0; i < values.Length; i++)
			{
				values[i] = Mathf.Clamp01(values[i]);
			}
		}
	}

	private Vector2 GetPointByValue(Vector2 center, int index, float value01, float maxRadius)
	{
		float num = MathF.PI * 2f / (float)dimensions;
		float f = MathF.PI / 2f - (float)index * num;
		float num2 = maxRadius * Mathf.Clamp01(value01);
		Vector2 vector = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
		return center + vector * num2;
	}

	private void AddVertex(VertexHelper vh, Vector2 position, Color vertexColor)
	{
		UIVertex simpleVert = UIVertex.simpleVert;
		simpleVert.color = vertexColor;
		simpleVert.position = position;
		vh.AddVert(simpleVert);
	}

	private void AddLine(VertexHelper vh, Vector2 start, Vector2 end, float thickness, Color lineColor)
	{
		Vector2 normalized = (end - start).normalized;
		if (!(normalized == Vector2.zero))
		{
			Vector2 vector = new Vector2(0f - normalized.y, normalized.x) * (thickness * 0.5f);
			int currentVertCount = vh.currentVertCount;
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.color = lineColor;
			simpleVert.position = start - vector;
			vh.AddVert(simpleVert);
			simpleVert.position = start + vector;
			vh.AddVert(simpleVert);
			simpleVert.position = end + vector;
			vh.AddVert(simpleVert);
			simpleVert.position = end - vector;
			vh.AddVert(simpleVert);
			vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
			vh.AddTriangle(currentVertCount, currentVertCount + 2, currentVertCount + 3);
		}
	}
}
