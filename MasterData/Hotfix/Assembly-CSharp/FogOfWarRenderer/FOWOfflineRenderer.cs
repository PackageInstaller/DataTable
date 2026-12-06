using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FogOfWarRenderer;

[ExecuteInEditMode]
public class FOWOfflineRenderer : MonoBehaviour
{
	public Color fogColor = new Color(0f, 0f, 0f, 1f);

	[Range(0f, 1f)]
	public float exploredFogFactor = 0.3f;

	public float blurOffset = 0.005f;

	public int blurIteration = 3;

	public Vector2 terrainOriginPos = Vector2.zero;

	public float unitsPerPoint = 0.9f;

	public Vector2 originPoint = Vector2.zero;

	public Transform target;

	public float radius = 5f;

	public Vector2Int maskTextureSize = new Vector2Int(80, 80);

	private Texture2D IKDIFOHHKML;

	private void Update()
	{
		if (!(target == null))
		{
			LOMFNPCNFHP();
			float num = 1f / unitsPerPoint;
			Vector2 vector = new Vector2(maskTextureSize.x, maskTextureSize.y) * unitsPerPoint;
			FogOfWar component = VolumeManager.instance.stack.GetComponent<FogOfWar>();
			component.active = true;
			component.fogColor = fogColor;
			component.exploredFogFactor = exploredFogFactor;
			component.blurIteration = blurIteration;
			component.blurOffset = blurOffset;
			component.fowMaskTexture = IKDIFOHHKML;
			component.fowFullMaskTexture = null;
			component.mapParams = new Vector4(num / (float)IKDIFOHHKML.width, num / (float)IKDIFOHHKML.height, target.transform.position.x - vector.x / 2f + terrainOriginPos.x, target.transform.position.z - vector.y / 2f + terrainOriginPos.y);
			component.miniMapRTId = -1;
			component.fullMapRTId = -1;
			component.renderSceneFogOfWar = true;
			component.renderMiniMapFogOfWar = false;
			component.miniMapMaskTextureSize = Vector2.zero;
		}
	}

	private void LOMFNPCNFHP()
	{
		if (IKDIFOHHKML == null)
		{
			IKDIFOHHKML = new Texture2D(maskTextureSize.x, maskTextureSize.y, TextureFormat.RG16, mipChain: false);
		}
		if (!(IKDIFOHHKML != null))
		{
			return;
		}
		Vector2 a = new Vector2(maskTextureSize.x, maskTextureSize.y) * unitsPerPoint / 2f;
		for (int i = 0; i < IKDIFOHHKML.width; i++)
		{
			for (int j = 0; j < IKDIFOHHKML.height; j++)
			{
				Vector2 b = new Vector2(i, j) * unitsPerPoint;
				Color color = ((Vector2.Distance(a, b) < radius) ? new Color(1f, 1f, 0f) : new Color(0f, 0f, 0f));
				IKDIFOHHKML.SetPixel(i, j, color);
			}
		}
		IKDIFOHHKML.Apply();
	}

	private void OnDestroy()
	{
		if (IKDIFOHHKML != null)
		{
			Object.DestroyImmediate(IKDIFOHHKML);
		}
	}
}
