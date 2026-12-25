using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

[AddComponentMenu("UI/Effects/Gradient")]
public class Gradient : BaseMeshEffect
{
	public GradientDirection m_gradientDir;

	public Color m_color1 = Color.white;

	public Color m_color2 = Color.black;

	public override void ModifyMesh(VertexHelper p1)
	{
		if (!IsActive())
		{
			return;
		}
		UIVertex vertex = UIVertex.simpleVert;
		float num = float.MaxValue;
		float num2 = float.MinValue;
		for (int i = 0; i < p1.currentVertCount; i++)
		{
			p1.PopulateUIVertex(ref vertex, i);
			float b = ((m_gradientDir == GradientDirection.Vertical) ? vertex.position.y : vertex.position.x);
			num = Mathf.Min(num, b);
			num2 = Mathf.Max(num2, b);
		}
		float num3 = num2 - num;
		if (num3 > 0f)
		{
			for (int j = 0; j < p1.currentVertCount; j++)
			{
				p1.PopulateUIVertex(ref vertex, j);
				ref Color32 color = ref vertex.color;
				color *= Color.Lerp(m_color2, m_color1, (((m_gradientDir == GradientDirection.Vertical) ? vertex.position.y : vertex.position.x) - num) / num3);
				p1.SetUIVertex(vertex, j);
			}
		}
	}
}
