using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class LineChart3 : BaseLineChart
{
	public override VertexHelper DrawLineChart(VertexHelper vh, Rect vRect, LineChartData VBasis)
	{
		vh = base.DrawLineChart(vh, vRect, VBasis);
		foreach (KeyValuePair<int, VertexStream> line in lines)
		{
			if (line.Value.vertexs.Count <= 1)
			{
				continue;
			}
			Vector2 vector = GetPos(line.Value.vertexs.get_Item(0));
			UIVertex[] array = new UIVertex[0];
			for (int i = 1; i < line.Value.vertexs.Count; i++)
			{
				Vector2 pos = GetPos(line.Value.vertexs.get_Item(i));
				Vector2 point = new Vector2(vector.x, origin.y);
				Vector2 point2 = new Vector2(pos.x, origin.y);
				Color color = new Color(line.Value.color.r, line.Value.color.g, line.Value.color.b, 0.3f);
				vh.AddUIVertexQuad(new UIVertex[4]
				{
					GetUIVertex(point, color),
					GetUIVertex(vector, color),
					GetUIVertex(pos, color),
					GetUIVertex(point2, color)
				});
				UIVertex[] quad = GetQuad(vector, pos, VBasis.LineColors, 1f);
				if (array.Length.Equals(0))
				{
					array = quad;
				}
				else
				{
					vh.AddUIVertexQuad(new UIVertex[4]
					{
						array[1],
						quad[1],
						array[2],
						quad[0]
					});
					vh.AddUIVertexQuad(new UIVertex[4]
					{
						quad[0],
						array[1],
						quad[3],
						array[2]
					});
					array = quad;
				}
				vh.AddUIVertexQuad(quad);
				vector = pos;
			}
		}
		return vh;
	}
}
