using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class BaseLineChart : ILineChart
{
	protected Rect rect;

	protected Vector2 size;

	protected Vector2 origin;

	protected LineChartData basis;

	protected Dictionary<int, VertexStream> lines;

	public virtual VertexHelper DrawLineChart(VertexHelper vh, Rect vRect, LineChartData vBasis)
	{
		basis = vBasis;
		lines = vBasis.Lines;
		rect = vRect;
		size = rect.size;
		origin = new Vector2((0f - size.x) / 2f, (0f - size.y) / 2f);
		vh = DrawMesh(vh);
		vh = DrawAxis(vh);
		return vh;
	}

	public virtual VertexHelper DrawAxis(VertexHelper vh)
	{
		if (!basis.IsDrawAxis)
		{
			return vh;
		}
		Vector2 vector = origin + new Vector2((0f - basis.AxisWidth) / 2f, 0f);
		Vector2 vector2 = vector + new Vector2(size.x + basis.AxisWidth / 2f, 0f);
		Vector2 vector3 = origin + new Vector2(0f, (0f - basis.AxisWidth) / 2f);
		Vector2 vector4 = vector3 + new Vector2(0f, size.y + basis.AxisWidth / 2f);
		vh.AddUIVertexQuad(GetQuad(vector, vector2, basis.AxisColor, basis.AxisWidth));
		vh.AddUIVertexQuad(GetQuad(vector3, vector4, basis.AxisColor, basis.AxisWidth));
		if (basis.ShowArrow)
		{
			Vector2 point = vector2 + new Vector2(0f, basis.AxisWidth);
			Vector2 point2 = vector2 + new Vector2(1.73f * basis.AxisWidth, 0f);
			Vector2 point3 = vector2 + new Vector2(0f, 0f - basis.AxisWidth);
			vh.AddUIVertexQuad(new UIVertex[4]
			{
				GetUIVertex(point, basis.AxisColor),
				GetUIVertex(point2, basis.AxisColor),
				GetUIVertex(point3, basis.AxisColor),
				GetUIVertex(vector2, basis.AxisColor)
			});
			Vector2 point4 = vector4 + new Vector2(0f - basis.AxisWidth, 0f);
			Vector2 point5 = vector4 + new Vector2(0f, 1.73f * basis.AxisWidth);
			Vector2 point6 = vector4 + new Vector2(basis.AxisWidth, 0f);
			vh.AddUIVertexQuad(new UIVertex[4]
			{
				GetUIVertex(point4, basis.AxisColor),
				GetUIVertex(point5, basis.AxisColor),
				GetUIVertex(point6, basis.AxisColor),
				GetUIVertex(vector4, basis.AxisColor)
			});
		}
		return vh;
	}

	public virtual VertexHelper DrawMesh(VertexHelper vh)
	{
		if (!basis.IsDrawMeshX && !basis.IsDrawMeshY)
		{
			return vh;
		}
		if (basis.IsDrawMeshX)
		{
			if (!basis.IsImaginaryLine)
			{
				for (float num = 0f; num <= size.y; num += basis.MeshCellSize.y)
				{
					Vector2 vector = origin + new Vector2(0f, num);
					Vector2 endPos = vector + new Vector2(size.x, 0f);
					vh.AddUIVertexQuad(GetQuad(vector, endPos, basis.MeshColor, basis.MeshWidth));
				}
			}
			else
			{
				for (float num2 = 0f; num2 <= size.y; num2 += basis.MeshCellSize.y)
				{
					Vector2 vector2 = origin + new Vector2(0f, num2);
					Vector2 endPos2 = vector2 + new Vector2(8f, 0f);
					for (float num3 = 0f; num3 < size.x; num3 += 10f)
					{
						vh.AddUIVertexQuad(GetQuad(vector2, endPos2, basis.MeshColor, basis.MeshWidth));
						vector2 += new Vector2(10f, 0f);
						endPos2 = vector2 + new Vector2(8f, 0f);
						if (endPos2.x > size.x / 2f)
						{
							endPos2 = new Vector2(size.x / 2f, endPos2.y);
						}
					}
				}
			}
		}
		if (basis.IsDrawMeshY)
		{
			if (!basis.IsImaginaryLine)
			{
				for (float num4 = 0f; num4 <= size.x; num4 += basis.MeshCellSize.x)
				{
					Vector2 vector3 = origin + new Vector2(num4, 0f);
					Vector2 endPos3 = vector3 + new Vector2(0f, size.y);
					vh.AddUIVertexQuad(GetQuad(vector3, endPos3, basis.MeshColor, basis.MeshWidth));
				}
			}
			else
			{
				for (float num5 = 0f; num5 <= size.x; num5 += basis.MeshCellSize.x)
				{
					Vector2 vector4 = origin + new Vector2(num5, 0f);
					Vector2 endPos4 = vector4 + new Vector2(0f, 8f);
					for (float num6 = 0f; num6 < size.y; num6 += 10f)
					{
						vh.AddUIVertexQuad(GetQuad(vector4, endPos4, basis.MeshColor, basis.MeshWidth));
						vector4 += new Vector2(0f, 10f);
						endPos4 = vector4 + new Vector2(0f, 8f);
						if (endPos4.y > size.y / 2f)
						{
							endPos4 = new Vector2(endPos4.x, size.y / 2f);
						}
					}
				}
			}
		}
		return vh;
	}

	protected UIVertex[] GetQuad(Vector2 startPos, Vector2 endPos, Color color0, float LineWidth = 2f)
	{
		float num = Vector2.Distance(startPos, endPos);
		float num2 = LineWidth * 0.5f * (endPos.x - startPos.x) / num;
		float num3 = LineWidth * 0.5f * (endPos.y - startPos.y) / num;
		if (num2 <= 0f)
		{
			num2 = 0f - num2;
		}
		else
		{
			num3 = 0f - num3;
		}
		UIVertex[] array = new UIVertex[4];
		array[0].position = new Vector3(startPos.x + num3, startPos.y + num2);
		array[1].position = new Vector3(endPos.x + num3, endPos.y + num2);
		array[2].position = new Vector3(endPos.x - num3, endPos.y - num2);
		array[3].position = new Vector3(startPos.x - num3, startPos.y - num2);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].color = color0;
		}
		return array;
	}

	protected UIVertex GetUIVertex(Vector2 point, Color color0)
	{
		return new UIVertex
		{
			position = point,
			color = color0
		};
	}

	protected Vector2 GetPos(Vector2 pos)
	{
		pos.y /= basis.maxDamage;
		pos += new Vector2(-0.5f, -0.5f);
		return new Vector2(pos.x * size.x, pos.y * size.y);
	}
}
