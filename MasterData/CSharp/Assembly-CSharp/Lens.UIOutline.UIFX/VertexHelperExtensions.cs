using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.UIOutline.UIFX;

public static class VertexHelperExtensions
{
	public static void ReplaceUIVertexTriangleStream(this VertexHelper vh, List<UIVertex> vertices)
	{
		vh.AddUIVertexTriangleStream(vertices);
	}
}
