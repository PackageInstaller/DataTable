using UnityEngine;

namespace Lens.RenderPipeline;

public class TerrainTintMapConfig : ScriptableObject
{
	[Header("网格信息")]
	public Vector2 gridOrigin;

	public float tileSize = 256f;

	public int gridCountX;

	public int gridCountY;

	public int minGridX;

	public int minGridY;

	[Header("贴图")]
	public Texture2DArray tintMapArray;

	public void SetToGlobalShader()
	{
		if (tintMapArray != null)
		{
			Shader.SetGlobalTexture("_TintMapArray", tintMapArray);
		}
		Shader.SetGlobalVector("_TintMapGridParams", new Vector4(gridOrigin.x, gridOrigin.y, tileSize, 0f));
		Shader.SetGlobalVector("_TintMapGridSize", new Vector4(gridCountX, gridCountY, minGridX, minGridY));
	}
}
