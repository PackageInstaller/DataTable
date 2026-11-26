using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class VertexStream
{
	public IList<Vector2> vertexs;

	public Color color;

	public VertexStream(IList<Vector2> vertexs, Color color0)
	{
		this.vertexs = vertexs;
		color = color0;
	}
}
