using System.Collections.Generic;
using UnityEngine;

public class TerrainTextureArrayInfo
{
	public Texture2D IDMap;

	public Texture2DArray albedoArray;

	public Texture2DArray normalArray;

	public Texture2DArray maskArray;

	public List<Vector4> tillOffset;

	public List<float> normalScale;
}
