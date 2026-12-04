using System;
using UnityEngine;

[Serializable]
internal struct LightmapRendererInfo
{
	public Renderer renderer;

	public int lightmapIndex;

	public Vector4 lightmapOffsetScale;
}
