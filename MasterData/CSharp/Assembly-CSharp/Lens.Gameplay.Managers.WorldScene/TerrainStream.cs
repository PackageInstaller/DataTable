using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class TerrainStream : IDisposable
{
	public enum TextureType
	{
		SplatWeight,
		SplatID,
		IDEdge,
		Height,
		Normal
	}

	public class Grid
	{
		public WrapData<Texture2D> splatWeightMap;

		public WrapData<Texture2D> splatIDMap;

		public WrapData<Texture2D> idEdgeMap;

		public WrapData<Texture2D> heightMap;

		public WrapData<Texture2D> normalMap;
	}

	public const int GRID_SIZE = 256;

	public const int RT_SIZE = 2048;

	private TerrainStreamData data;

	private Dictionary<Vector2Int, Grid> gridMap;

	private Dictionary<TextureType, HashSet<Vector2Int>> packSet;

	private List<Vector2Int> packs;

	private Dictionary<TextureType, PackTexture> packTextureMap;

	private Vector2Int currentGridPos;

	private Array textureTypes;

	private string sceneName;

	private bool first;

	public Camera Camera { get; set; }

	public int Range
	{
		get
		{
			if (!Camera)
			{
				return 0;
			}
			return Mathf.CeilToInt(Camera.farClipPlane / 256f) + 1;
		}
	}

	public int FixedableRange
	{
		get
		{
			if (!Active)
			{
				return 0;
			}
			float farClipPlane = Camera.farClipPlane;
			float b = data.size.magnitude * 0.5f;
			return Mathf.CeilToInt(Mathf.Min(farClipPlane, b) / 256f) + 1;
		}
	}

	public Vector2Int GridSize => new Vector2Int(Mathf.CeilToInt(data.size.x / 256f), Mathf.CeilToInt(data.size.z / 256f));

	public Vector2Int CameraOriginGridPos
	{
		get
		{
			int range = Range;
			Vector2Int result = ToGridPos(CameraPosition);
			Vector2Int gridSize = GridSize;
			result.x = Mathf.Clamp(result.x - range, 0, gridSize.x);
			result.y = Mathf.Clamp(result.y - range, 0, gridSize.y);
			return result;
		}
	}

	public Vector3 CameraOriginPosition
	{
		get
		{
			Vector2Int cameraOriginGridPos = CameraOriginGridPos;
			return ToPosition(cameraOriginGridPos, noCenter: true);
		}
	}

	public Vector3 CameraPosition
	{
		get
		{
			if (!Active)
			{
				return Vector3.zero;
			}
			return Camera.transform.position - data.origin;
		}
	}

	public Vector3 CameraSize
	{
		get
		{
			int range = Range;
			if (range == 0)
			{
				return Vector3.zero;
			}
			int num = (range * 2 + 1) * 256;
			return new Vector3(num, num, num);
		}
	}

	public Vector3 FixedableSize
	{
		get
		{
			int fixedableRange = FixedableRange;
			if (fixedableRange == 0)
			{
				return Vector3.zero;
			}
			int num = (fixedableRange * 2 + 1) * 256;
			return new Vector3(num, num, num);
		}
	}

	public bool Active
	{
		get
		{
			if ((bool)data && (bool)Camera)
			{
				return gridMap != null;
			}
			return false;
		}
	}

	public static Vector2Int ToGridPos(Vector3 position)
	{
		return new Vector2Int((int)(position.x / 256f), (int)(position.z / 256f));
	}

	public TerrainStream(TerrainStreamData data, string sceneName, Camera camera)
	{
		this.data = data;
		this.sceneName = sceneName;
		Camera = camera;
	}

	public void Init()
	{
		if ((bool)data)
		{
			Dispose();
			packs = new List<Vector2Int>();
			gridMap = new Dictionary<Vector2Int, Grid>();
			textureTypes = Enum.GetValues(typeof(TextureType));
			packTextureMap = new Dictionary<TextureType, PackTexture>
			{
				{
					TextureType.SplatWeight,
					new PackTexture(2048, RenderTextureFormat.ARGB32, data.packShader, Color.black, linear: true)
				},
				{
					TextureType.SplatID,
					new PackTexture(2048, RenderTextureFormat.ARGB64, data.packShader, Color.black)
				},
				{
					TextureType.IDEdge,
					new PackTexture(2048, RenderTextureFormat.RG16, data.packShader, Color.black)
				},
				{
					TextureType.Normal,
					new PackTexture(2048, RenderTextureFormat.RG16, data.packShader, Color.black)
				},
				{
					TextureType.Height,
					new PackTexture(2048, RenderTextureFormat.RG32, data.packShader, Color.black)
				}
			};
			packSet = new Dictionary<TextureType, HashSet<Vector2Int>>
			{
				{
					TextureType.SplatWeight,
					new HashSet<Vector2Int>()
				},
				{
					TextureType.SplatID,
					new HashSet<Vector2Int>()
				},
				{
					TextureType.IDEdge,
					new HashSet<Vector2Int>()
				},
				{
					TextureType.Normal,
					new HashSet<Vector2Int>()
				},
				{
					TextureType.Height,
					new HashSet<Vector2Int>()
				}
			};
			for (int i = 0; i < data.grids.Length; i++)
			{
				Vector2Int key = data.grids[i];
				gridMap.Add(key, new Grid());
			}
			first = true;
		}
	}

	public void Dispose()
	{
		if (packTextureMap != null)
		{
			foreach (KeyValuePair<TextureType, PackTexture> item in packTextureMap)
			{
				item.Value.Dispose();
			}
			packTextureMap = null;
		}
		if (gridMap == null)
		{
			return;
		}
		foreach (KeyValuePair<Vector2Int, Grid> item2 in gridMap)
		{
			item2.Value.splatWeightMap?.RemoveRef();
			item2.Value.splatIDMap?.RemoveRef();
			item2.Value.idEdgeMap?.RemoveRef();
			item2.Value.normalMap?.RemoveRef();
			item2.Value.heightMap?.RemoveRef();
		}
		gridMap = null;
	}

	public bool Update()
	{
		if (!Active)
		{
			return false;
		}
		Vector2Int vector2Int = ToGridPos(CameraPosition);
		if (first || currentGridPos != vector2Int)
		{
			FlushGrids();
			return true;
		}
		return false;
	}

	public void DrawGizmos()
	{
		if (!Active)
		{
			return;
		}
		Vector3 center = data.origin + data.size * 0.5f;
		Gizmos.color = Color.green;
		Gizmos.DrawWireCube(center, data.size);
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(data.origin, 10f);
		Vector2Int vector2Int = ToGridPos(CameraPosition);
		Vector3 center2 = ToPosition(vector2Int);
		int range = Range;
		Vector3 cameraSize = CameraSize;
		Vector2Int cameraOriginGridPos = CameraOriginGridPos;
		Vector3 center3 = ToPosition(cameraOriginGridPos, noCenter: true);
		Gizmos.color = Color.blue;
		Gizmos.DrawSphere(center3, 10f);
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(center2, cameraSize);
		foreach (KeyValuePair<Vector2Int, Grid> item in gridMap)
		{
			Vector2Int key = item.Key;
			Vector3 center4 = ToPosition(key);
			Gizmos.color = (InRange(vector2Int, key, range) ? Color.red : Color.white);
			Gizmos.DrawWireCube(center4, Vector3.one * 256f);
		}
	}

	public void DrawGUI(TextureType textureType)
	{
		if (packTextureMap != null && (packTextureMap.ContainsKey(textureType) || (bool)packTextureMap.get_Item(textureType).RenderTexture))
		{
			GUI.DrawTexture(new Rect(0f, 0f, 512f, 512f), packTextureMap.get_Item(textureType).RenderTexture);
		}
	}

	public void FlushGrids()
	{
		if (!Active)
		{
			return;
		}
		Vector2Int vector2Int = ToGridPos(CameraPosition);
		int range = Range;
		foreach (Vector2Int pack in packs)
		{
			Grid grid = gridMap.get_Item(pack);
			grid.splatWeightMap?.RemoveRef();
			grid.splatIDMap?.RemoveRef();
			grid.idEdgeMap?.RemoveRef();
			grid.normalMap?.RemoveRef();
			grid.heightMap?.RemoveRef();
		}
		packs.Clear();
		foreach (TextureType textureType in textureTypes)
		{
			packTextureMap.get_Item(textureType).Clear();
			packSet.get_Item(textureType).Clear();
		}
		for (int i = vector2Int.x - range; i <= vector2Int.x + range; i++)
		{
			for (int j = vector2Int.y - range; j <= vector2Int.y + range; j++)
			{
				Vector2Int vector2Int2 = new Vector2Int(i, j);
				if (!gridMap.ContainsKey(vector2Int2))
				{
					continue;
				}
				foreach (object textureType2 in textureTypes)
				{
					packSet.get_Item((TextureType)textureType2).Add(vector2Int2);
				}
				packs.Add(vector2Int2);
			}
		}
		foreach (Vector2Int pack2 in packs)
		{
			if (gridMap.get_Item(pack2).splatWeightMap == null)
			{
				LoadGridTexture(pack2, TextureType.SplatWeight, PackTexture).Forget();
			}
			else
			{
				PackTexture(pack2, TextureType.SplatWeight);
			}
			if (gridMap.get_Item(pack2).splatIDMap == null)
			{
				LoadGridTexture(pack2, TextureType.SplatID, PackTexture).Forget();
			}
			else
			{
				PackTexture(pack2, TextureType.SplatID);
			}
			if (gridMap.get_Item(pack2).idEdgeMap == null)
			{
				LoadGridTexture(pack2, TextureType.IDEdge, PackTexture).Forget();
			}
			else
			{
				PackTexture(pack2, TextureType.IDEdge);
			}
			if (gridMap.get_Item(pack2).normalMap == null)
			{
				LoadGridTexture(pack2, TextureType.Normal, PackTexture).Forget();
			}
			else
			{
				PackTexture(pack2, TextureType.Normal);
			}
			if (gridMap.get_Item(pack2).heightMap == null)
			{
				LoadGridTexture(pack2, TextureType.Height, PackTexture).Forget();
			}
			else
			{
				PackTexture(pack2, TextureType.Height);
			}
		}
		currentGridPos = vector2Int;
		first = false;
	}

	public RenderTexture GetPackTexture(TextureType textureType)
	{
		if (!packTextureMap.ContainsKey(textureType))
		{
			return null;
		}
		return packTextureMap.get_Item(textureType).RenderTexture;
	}

	private Vector3 ToPosition(Vector2Int gridPos, bool noCenter = false)
	{
		Vector3 origin = data.origin;
		origin.x += gridPos.x * 256;
		origin.z += gridPos.y * 256;
		if (!noCenter)
		{
			origin.x += 128f;
			origin.z += 128f;
		}
		return origin;
	}

	private bool InRange(Vector2Int center, Vector2Int target, int range)
	{
		if (Mathf.Abs(center.x - target.x) <= range)
		{
			return Mathf.Abs(center.y - target.y) <= range;
		}
		return false;
	}

	private WrapData<Texture2D> GetTextureAsset(Grid grid, TextureType textureType)
	{
		WrapData<Texture2D> result = null;
		switch (textureType)
		{
		case TextureType.SplatWeight:
			result = grid.splatWeightMap;
			break;
		case TextureType.SplatID:
			result = grid.splatIDMap;
			break;
		case TextureType.IDEdge:
			result = grid.idEdgeMap;
			break;
		case TextureType.Normal:
			result = grid.normalMap;
			break;
		case TextureType.Height:
			result = grid.heightMap;
			break;
		}
		return result;
	}

	private void SetTextureAsset(Grid grid, TextureType textureType, WrapData<Texture2D> asset)
	{
		switch (textureType)
		{
		case TextureType.SplatWeight:
			grid.splatWeightMap = asset;
			break;
		case TextureType.SplatID:
			grid.splatIDMap = asset;
			break;
		case TextureType.IDEdge:
			grid.idEdgeMap = asset;
			break;
		case TextureType.Normal:
			grid.normalMap = asset;
			break;
		case TextureType.Height:
			grid.heightMap = asset;
			break;
		}
	}

	private void PackTexture(Vector2Int gridPos, TextureType textureType)
	{
		if (!packSet.get_Item(textureType).Contains(gridPos) || !gridMap.ContainsKey(gridPos))
		{
			return;
		}
		Grid grid = gridMap.get_Item(gridPos);
		WrapData<Texture2D> textureAsset = GetTextureAsset(grid, textureType);
		if (textureAsset != null && !textureAsset.IsNull())
		{
			int fixedableRange = FixedableRange;
			if (fixedableRange != 0)
			{
				textureAsset.AddRef();
				Vector2Int cameraOriginGridPos = CameraOriginGridPos;
				Vector2Int gridSize = GridSize;
				gridPos.x = Mathf.Clamp(gridPos.x - cameraOriginGridPos.x, 0, gridSize.x);
				gridPos.y = Mathf.Clamp(gridPos.y - cameraOriginGridPos.y, 0, gridSize.y);
				fixedableRange = fixedableRange * 2 + 1;
				data.packShader.FindKernel("Pack");
				int num = packTextureMap.get_Item(textureType).RenderTexture.width / fixedableRange;
				Vector2Int vector2Int = new Vector2Int(gridPos.x * num, gridPos.y * num);
				packTextureMap.get_Item(textureType).Pack(num, vector2Int, textureAsset.GetValue());
				packSet.get_Item(textureType).Remove(gridPos);
			}
		}
	}

	private async UniTaskVoid LoadGridTexture(Vector2Int gridPos, TextureType textureType, Action<Vector2Int, TextureType> OnCompleted)
	{
		if (!gridMap.ContainsKey(gridPos))
		{
			return;
		}
		Grid grid = gridMap.get_Item(gridPos);
		WrapData<Texture2D> asset = GetTextureAsset(grid, textureType);
		if (asset == null)
		{
			string filePath = Path.Combine("Scene", sceneName, "Terrain", textureType.ToString(), "ast_" + gridPos.x + "_" + gridPos.y + ".asset");
			int id = (int)textureType * 100 + gridPos.y * 10 + gridPos.x;
			asset = WorldSource.GetTexture2D(filePath, id);
			while (asset.IsNull())
			{
				await Task.Yield();
			}
			SetTextureAsset(grid, textureType, asset);
			OnCompleted(gridPos, textureType);
		}
	}
}
