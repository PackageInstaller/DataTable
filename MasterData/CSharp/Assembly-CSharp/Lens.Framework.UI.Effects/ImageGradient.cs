using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI.Effects;

[AddComponentMenu("UI/Effects/Gradient")]
public class ImageGradient : BaseMeshEffect
{
	private enum Direction
	{
		Vertical,
		Horizontal
	}

	[SerializeField]
	private Direction mDirection;

	[SerializeField]
	private Color color = Color.white;

	[SerializeField]
	private bool isMid = true;

	public override void ModifyMesh(VertexHelper vh)
	{
		if (!IsActive() || vh.currentVertCount == 0)
		{
			return;
		}
		if (isMid)
		{
			List<UIVertex> list = new List<UIVertex>();
			for (int i = 0; i < vh.currentVertCount; i += 4)
			{
				UIVertex vertex = default;
				UIVertex vertex2 = default;
				UIVertex vertex3 = default;
				UIVertex vertex4 = default;
				vh.PopulateUIVertex(ref vertex, i);
				vh.PopulateUIVertex(ref vertex2, i + 1);
				vh.PopulateUIVertex(ref vertex3, i + 2);
				vh.PopulateUIVertex(ref vertex4, i + 3);
				UIVertex item = new UIVertex
				{
					position = (vertex2.position + vertex3.position) / 2f,
					uv0 = (vertex2.uv0 + vertex3.uv0) / 2f,
					color = color,
					normal = vertex.normal,
					tangent = vertex.tangent
				};
				UIVertex item2 = new UIVertex
				{
					position = (vertex.position + vertex4.position) / 2f,
					uv0 = (vertex.uv0 + vertex4.uv0) / 2f,
					color = color,
					normal = vertex.normal,
					tangent = vertex.tangent
				};
				list.Add(vertex);
				list.Add(vertex2);
				list.Add(item);
				list.Add(vertex3);
				list.Add(vertex4);
				list.Add(item2);
			}
			List<int> list2 = new List<int>();
			for (int j = 0; j < list.Count; j += 6)
			{
				list2.Add(j);
				list2.Add(j + 1);
				list2.Add(j + 2);
				list2.Add(j);
				list2.Add(j + 2);
				list2.Add(j + 5);
				list2.Add(j + 2);
				list2.Add(j + 3);
				list2.Add(j + 4);
				list2.Add(j + 2);
				list2.Add(j + 4);
				list2.Add(j + 5);
			}
			vh.Clear();
			vh.AddUIVertexStream(list, list2);
			return;
		}
		List<UIVertex> list3 = new List<UIVertex>();
		vh.GetUIVertexStream(list3);
		if (list3 == null || list3.Count == 0)
		{
			return;
		}
		Color a = list3.get_Item(0).color;
		float num = list3.get_Item(0).position.x;
		float num2 = list3.get_Item(0).position.x;
		float num3 = list3.get_Item(0).position.y;
		float num4 = list3.get_Item(0).position.y;
		for (int k = 1; k < list3.Count; k++)
		{
			float y = list3.get_Item(k).position.y;
			if (y > num4)
			{
				num4 = y;
			}
			else if (y < num3)
			{
				num3 = y;
			}
			float x = list3.get_Item(k).position.x;
			if (x > num2)
			{
				num2 = x;
			}
			else if (x < num)
			{
				num = x;
			}
		}
		for (int l = 0; l < list3.Count; l++)
		{
			UIVertex value = list3.get_Item(l);
			float num5 = 0f;
			value.color = Color.Lerp(t: (mDirection != Direction.Vertical) ? ((value.position.x - num) / (num2 - num)) : ((value.position.y - num3) / (num4 - num3)), a: a, b: color);
			list3.set_Item(l, value);
		}
		vh.Clear();
		vh.AddUIVertexTriangleStream(list3);
	}
}
