using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class EmptyImage : Graphic
{
	public bool m_visible;

	protected override void OnPopulateMesh(VertexHelper p1)
	{
		if (m_visible)
		{
			base.OnPopulateMesh(p1);
		}
		else
		{
			p1.Clear();
		}
	}
}
