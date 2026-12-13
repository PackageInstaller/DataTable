using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class EmptyImage : Graphic
{
	public bool m_visible;

	protected override void OnPopulateMesh(VertexHelper _1)
	{
		if (m_visible)
		{
			base.OnPopulateMesh(_1);
		}
		else
		{
			_1.Clear();
		}
	}
}
