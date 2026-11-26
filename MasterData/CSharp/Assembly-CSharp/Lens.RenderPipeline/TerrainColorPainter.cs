using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline;

[ExecuteInEditMode]
public class TerrainColorPainter : MonoBehaviour
{
	public enum PaintTarget
	{
		[InspectorName("TintMap (地形染色)")]
		TintMap
	}

	public enum BlendMode
	{
		[InspectorName("柔光 (Soft Light)")]
		SoftLight = 2
	}

	[Header("绘制目标")]
	public PaintTarget paintTarget;

	[Header("笔刷设置")]
	[Range(1f, 50f)]
	public float brushSize = 5f;

	[Range(0f, 1f)]
	public float brushStrength = 0.5f;

	public Texture2D brushTexture;

	[Header("TintMap 颜色设置")]
	[ColorUsage(true, true)]
	public Color paintColor = Color.white;

	[Range(0f, 1f)]
	public float colorOpacity = 0.5f;

	[Header("DetailTexture 颜色设置")]
	public Gradient detailColor;

	[Range(0f, 1f)]
	public float detailRate = 1f;

	[HideInInspector]
	public int detailChannel = -1;

	[Header("DetailTexture 填充")]
	public Texture2D detailNoise;

	public Vector2 detailTiling = Vector2.one;

	public Vector2 detailOffset;

	[Header("地形数据")]
	[HideInInspector]
	public Terrain targetTerrain;

	[Header("贴图")]
	[HideInInspector]
	public int tintArraySliceIndex = -1;

	[HideInInspector]
	public Texture2D tintMap;

	[HideInInspector]
	private static Texture2DArray _tintMapArray;

	[HideInInspector]
	public string tintMapPath;

	[HideInInspector]
	public Texture2D detailTexture;

	private MaterialPropertyBlock detailPropertyBlock;

	private static readonly int DetailTextureId = Shader.PropertyToID("_TerrainDetailTexture");

	public static Action onTintMapInit;

	public static Action onTintMapCleanup;

	private static int _lastInitSceneHandle;

	private static readonly List<TerrainColorPainter> _allInstances = new List<TerrainColorPainter>();

	public static IReadOnlyList<TerrainColorPainter> AllInstances => _allInstances;

	public Texture2D ActiveTexture
	{
		get
		{
			if (paintTarget != PaintTarget.TintMap)
			{
				return detailTexture;
			}
			return tintMap;
		}
	}

	private void Awake()
	{
		int handle = gameObject.scene.handle;
		if (_lastInitSceneHandle != handle)
		{
			_lastInitSceneHandle = handle;
			onTintMapInit?.Invoke();
		}
	}

	private void OnEnable()
	{
		if (!_allInstances.Contains(this))
		{
			_allInstances.Add(this);
		}
		if (targetTerrain == null)
		{
			targetTerrain = GetComponentInParent<Terrain>();
		}
		if (detailColor == null)
		{
			detailColor = new Gradient();
			detailColor.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}, new GradientAlphaKey[2]
			{
				new GradientAlphaKey(1f, 0f),
				new GradientAlphaKey(1f, 1f)
			});
		}
	}

	private void OnDisable()
	{
		_allInstances.Remove(this);
		if (paintTarget == PaintTarget.TintMap)
		{
			ClearTintFromMaterial();
		}
		else
		{
			ClearDetailFromMaterial();
		}
	}

	private void OnDestroy()
	{
		onTintMapCleanup?.Invoke();
	}

	public void EnsureTexture(TerrainData terrainData)
	{
		if (paintTarget == PaintTarget.TintMap)
		{
			EnsureTintMap(terrainData);
		}
		else
		{
			EnsureDetailTexture(terrainData);
		}
	}

	public void SetToMaterial()
	{
		if (paintTarget == PaintTarget.TintMap)
		{
			SetTintToMaterial();
		}
		else
		{
			SetDetailToMaterial();
		}
	}

	private void EnsureTintMap(TerrainData terrainData)
	{
		if (!(tintMap != null))
		{
			int num = (int)terrainData.size.x;
			tintMap = new Texture2D(num, num, TextureFormat.RGBA32, mipChain: false)
			{
				name = "TerrainTintMap",
				wrapMode = TextureWrapMode.Clamp,
				filterMode = FilterMode.Bilinear
			};
			Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);
			Color32[] array = new Color32[num * num];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = color;
			}
			tintMap.SetPixels32(array);
			tintMap.Apply();
		}
	}

	public void SetTintToMaterial()
	{
	}

	public void ClearTintFromMaterial()
	{
	}

	private void EnsureDetailTexture(TerrainData terrainData)
	{
		if (!(detailTexture != null))
		{
			int num = (int)((float)terrainData.alphamapResolution * 0.5f);
			detailTexture = new Texture2D(num, num, TextureFormat.RGBA32, mipChain: true)
			{
				name = "TerrainDetailTexture",
				wrapMode = TextureWrapMode.Clamp,
				filterMode = FilterMode.Bilinear
			};
			Color32[] array = new Color32[num * num];
			Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = color;
			}
			detailTexture.SetPixels32(array);
			detailTexture.Apply();
		}
	}

	public void SetDetailToMaterial()
	{
		if (!(targetTerrain == null) && !(detailTexture == null))
		{
			if (detailPropertyBlock == null)
			{
				detailPropertyBlock = new MaterialPropertyBlock();
			}
			detailPropertyBlock.SetTexture(DetailTextureId, detailTexture);
			targetTerrain.SetSplatMaterialPropertyBlock(detailPropertyBlock);
		}
	}

	public void ClearDetailFromMaterial()
	{
		if (!(targetTerrain == null))
		{
			if (detailPropertyBlock == null)
			{
				detailPropertyBlock = new MaterialPropertyBlock();
			}
			detailPropertyBlock.SetTexture(DetailTextureId, Texture2D.whiteTexture);
			targetTerrain.SetSplatMaterialPropertyBlock(detailPropertyBlock);
		}
	}

	public void ClearDetailTexture()
	{
		if (!(detailTexture == null))
		{
			Color32[] array = new Color32[detailTexture.width * detailTexture.height];
			Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = color;
			}
			detailTexture.SetPixels32(array);
			detailTexture.Apply();
		}
	}

	private void OnDrawGizmosSelected()
	{
		Terrain terrain = ((targetTerrain != null) ? targetTerrain : GetComponentInParent<Terrain>());
		if ((bool)terrain)
		{
			Vector3 vector = new Vector3(terrain.terrainData.size.x, 0f, terrain.terrainData.size.z);
			Gizmos.color = Color.yellow;
			Gizmos.DrawWireCube(terrain.GetPosition() + vector * 0.5f, vector);
		}
	}
}
