using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI.Effects;

[RequireComponent(typeof(Text))]
public class TextGradient : BaseMeshEffect
{
	public Color TopColor;

	public Color BottomColor;

	public float Center = 0.5f;

	public override void ModifyMesh(VertexHelper vh)
	{
		if (!IsActive())
		{
			return;
		}
		int currentVertCount = vh.currentVertCount;
		List<UIVertex> list = new List<UIVertex>();
		for (int i = 0; i < currentVertCount; i++)
		{
			UIVertex vertex = default;
			vh.PopulateUIVertex(ref vertex, i);
			list.Add(vertex);
		}
		if (currentVertCount != 0)
		{
			float num = list.get_Item(0).position.y;
			float num2 = list.get_Item(0).position.y;
			for (int j = 1; j < currentVertCount; j++)
			{
				float y = list.get_Item(j).position.y;
				num2 = Mathf.Min(y, num2);
				num = Mathf.Max(y, num);
			}
			float num3 = num - num2;
			for (int k = 0; k < currentVertCount; k++)
			{
				UIVertex vertex2 = list.get_Item(k);
				Color color = CenterColor(BottomColor, TopColor, (vertex2.position.y - num2) / num3);
				vertex2.color = color;
				vh.SetUIVertex(vertex2, k);
			}
		}
	}

	private Color CenterColor(Color bc, Color tc, float time)
	{
		if (Center == 0f)
		{
			return bc;
		}
		if (Center == 1f)
		{
			return tc;
		}
		Color color = Color.Lerp(BottomColor, TopColor, 0.5f);
		Color color2 = tc;
		if (time < Center)
		{
			return Color.Lerp(BottomColor, color, time / Center);
		}
		return Color.Lerp(color, TopColor, (time - Center) / (1f - Center));
	}
}
