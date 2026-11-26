using System;
using UnityEngine;

namespace Lens.RenderPipeline;

[Serializable]
public class LensFlareSetting
{
	public float positionOffset;

	public Vector2 size = new Vector2(0.1f, 0.1f);

	[ColorUsage(true, true)]
	public Color color = Color.white;

	public bool colorInfluenceByLight = true;

	public Material mat;

	public LensFlareSetting()
	{
		mat = null;
		positionOffset = 0f;
		size = new Vector2(0.1f, 0.1f);
		color = Color.white;
		colorInfluenceByLight = true;
	}
}
