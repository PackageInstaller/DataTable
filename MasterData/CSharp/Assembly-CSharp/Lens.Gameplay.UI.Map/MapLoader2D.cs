using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Asset.GO;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.Map;

public class MapLoader2D : MonoBehaviour
{
	public int loadRange = 2;

	public Vector2Int currentTile = new Vector2Int(-1, -1);

	private int currentQuadrant = -1;

	private List<Vector2Int> tilesToUnload = new List<Vector2Int>();

	private Dictionary<Vector2Int, GameObject> loadedTiles = new Dictionary<Vector2Int, GameObject>();

	private Vector2 m_tileSize = new Vector2(1024f, 1024f);

	private Vector2 m_mapSize = Vector2.zero;

	private Transform m_targetTrans;

	private int m_areaId;

	private Vector2 m_imgSize = Vector2.zero;

	private const string PATH_PAINTER = "Program/Map/pre_mapPainter.prefab";

	private const string PATH_MINIMAP = "UI/Texture/MiniMap/{0}/tex_miniMap_{1}_{2}_{3}.png";

	private GOLoader m_mapTileLoader;

	private GOLoader mapTileLoader
	{
		get
		{
			if (m_mapTileLoader == null || m_mapTileLoader.isDispose)
			{
				m_mapTileLoader = PrefabManager.Instance.GetLoader("MapLoader2D");
				m_mapTileLoader.UpdateSetting(GOLoaderSetting.Get(1, 1, 1));
			}
			return m_mapTileLoader;
		}
	}

	public void Init(Vector2 cellSize, int loadRange, int areaId, Vector2 imgSize)
	{
		this.loadRange = loadRange;
		m_areaId = areaId;
		m_imgSize = imgSize;
		m_mapSize = cellSize;
		if (loadedTiles.Count > 0)
		{
			ReleaseAllTiles();
			loadedTiles.Clear();
		}
	}

	public void InitPlayerPosition(Transform targetTrans)
	{
		m_targetTrans = targetTrans;
		currentTile = new Vector2Int(0, 0);
		currentQuadrant = GetQuadrantInTile(targetTrans.localPosition, currentTile);
		FirstLoadTiles(currentTile);
	}

	public void InitMapPaint(GameObject go, Vector2Int index, Vector2 anchoredPostion)
	{
		go.transform.Reset(transform, isResetScale: true);
		LImage img = go.GetComponent<LImage>();
		string image = GetImage(index.x, index.y);
		img.LoadSprite(image, isAtlas: false, ELImageLoadType.ForceAsync, () =>
		{
			img.enabled = true;
		});
		go.GetComponent<RectTransform>().anchoredPosition = anchoredPostion;
	}

	private void FirstLoadTiles(Vector2Int centerTile)
	{
		mapTileLoader.UpdateSetting(GOLoaderSetting.Get(1, 4, 4));
		LoadTilesAroundPlayer(centerTile);
	}

	public string GetImage(int x, int y)
	{
		if (m_areaId == 0)
		{
			MJLog.LogError("地图areaId不能为0");
		}
		return $"UI/Texture/MiniMap/{m_areaId}/tex_miniMap_{m_areaId}_{x}_{y}.png";
	}

	private void Update()
	{
		if (!(m_mapSize == Vector2.zero) && !(m_targetTrans == null))
		{
			Vector2Int tileFromPosition = GetTileFromPosition(m_targetTrans.localPosition);
			bool num = tileFromPosition.x != currentTile.x || tileFromPosition.y != currentTile.y;
			int quadrantInTile = GetQuadrantInTile(m_targetTrans.localPosition, tileFromPosition);
			bool flag = quadrantInTile != currentQuadrant;
			if (num | flag)
			{
				currentTile = tileFromPosition;
				currentQuadrant = quadrantInTile;
				LoadTilesAroundPlayer(currentTile);
			}
		}
	}

	private void OnDestroy()
	{
		m_mapSize = Vector2.zero;
		currentTile = new Vector2Int(-1, -1);
		currentQuadrant = -1;
		ReleaseAllTiles();
		loadedTiles.Clear();
		m_mapTileLoader = null;
	}

	private Vector2Int GetTileFromPosition(Vector3 position)
	{
		int y = Mathf.FloorToInt((m_imgSize.x + position.x) / m_tileSize.x);
		int x = Mathf.FloorToInt((m_imgSize.y - position.y) / m_tileSize.y);
		return new Vector2Int(x, y);
	}

	private int GetQuadrantInTile(Vector3 position, Vector2Int currentTile)
	{
		float num = (float)currentTile.y * m_tileSize.x - m_imgSize.x;
		float num2 = (m_mapSize.x - (float)currentTile.x - 1f) * m_tileSize.y - m_imgSize.y;
		float value = (position.x - num) / m_tileSize.x;
		float value2 = (position.y - num2) / m_tileSize.y;
		value = Mathf.Clamp01(value);
		value2 = Mathf.Clamp01(value2);
		if (value >= 0.5f && value2 >= 0.5f)
		{
			return 1;
		}
		if (value < 0.5f && value2 >= 0.5f)
		{
			return 2;
		}
		if (value < 0.5f && value2 < 0.5f)
		{
			return 3;
		}
		return 4;
	}

	private List<Vector2Int> GetTilesToLoadByQuadrant(int quadrant)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		switch (quadrant)
		{
		case 1:
			list.Add(new Vector2Int(-1, 0));
			list.Add(new Vector2Int(-1, 1));
			list.Add(new Vector2Int(0, 1));
			break;
		case 2:
			list.Add(new Vector2Int(-1, 0));
			list.Add(new Vector2Int(-1, -1));
			list.Add(new Vector2Int(0, -1));
			break;
		case 3:
			list.Add(new Vector2Int(1, 0));
			list.Add(new Vector2Int(1, -1));
			list.Add(new Vector2Int(0, -1));
			break;
		case 4:
			list.Add(new Vector2Int(1, 0));
			list.Add(new Vector2Int(1, 1));
			list.Add(new Vector2Int(0, 1));
			break;
		}
		return list;
	}

	private void LoadTilesAroundPlayer(Vector2Int centerTile)
	{
		int quadrantInTile = GetQuadrantInTile(m_targetTrans.localPosition, centerTile);
		List<Vector2Int> list = new List<Vector2Int>();
		list.Add(centerTile);
		foreach (Vector2Int item2 in GetTilesToLoadByQuadrant(quadrantInTile))
		{
			Vector2Int item = new Vector2Int(centerTile.x + item2.x, centerTile.y + item2.y);
			if (item.x >= 0 && (float)item.x < m_mapSize.x && item.y >= 0 && (float)item.y < m_mapSize.y)
			{
				list.Add(item);
			}
		}
		foreach (Vector2Int key in loadedTiles.Keys)
		{
			if (!list.Contains(key))
			{
				tilesToUnload.Add(key);
			}
		}
		foreach (Vector2Int item3 in tilesToUnload)
		{
			UnloadTile(item3);
		}
		if (tilesToUnload.Count > 0)
		{
			tilesToUnload.Clear();
		}
		foreach (Vector2Int item4 in list)
		{
			if (!loadedTiles.ContainsKey(item4))
			{
				float x = (float)(1024 * item4.y) - m_imgSize.x + 512f;
				float y = 1024f * (m_mapSize.x - (float)item4.x) - m_imgSize.y - 512f;
				LoadTile(anchoredPosition: new Vector2(x, y), tile: item4);
				continue;
			}
			GameObject gameObject = loadedTiles.get_Item(item4);
			if (gameObject == null || gameObject.Equals(null))
			{
				loadedTiles.Remove(item4);
				float x2 = (float)(1024 * item4.y) - m_imgSize.x + 512f;
				float y2 = 1024f * (m_mapSize.x - (float)item4.x) - m_imgSize.y - 512f;
				LoadTile(anchoredPosition: new Vector2(x2, y2), tile: item4);
			}
		}
	}

	private void LoadTile(Vector2Int tile, Vector2 anchoredPosition)
	{
		string text = $"Tile_{tile.x}_{tile.y}";
		GameObject gameObject = mapTileLoader.Spawn("Program/Map/pre_mapPainter.prefab");
		gameObject.GetComponent<LImage>().enabled = true;
		InitMapPaint(gameObject, tile, anchoredPosition);
		gameObject.name = text;
		loadedTiles.Add(tile, gameObject);
	}

	private void UnloadTile(Vector2Int tile)
	{
		if (loadedTiles.ContainsKey(tile))
		{
			GameObject gameObject = loadedTiles.get_Item(tile);
			if (gameObject == null || gameObject.Equals(null))
			{
				loadedTiles.Remove(tile);
				return;
			}
			ReleaseTileObject(gameObject);
			loadedTiles.Remove(tile);
		}
	}

	private void ReleaseAllTiles()
	{
		foreach (KeyValuePair<Vector2Int, GameObject> loadedTile in loadedTiles)
		{
			ReleaseTileObject(loadedTile.Value);
		}
	}

	private void ReleaseTileObject(GameObject tileObject)
	{
		if (tileObject == null || tileObject.Equals(null))
		{
			return;
		}
		try
		{
			LImage component = tileObject.GetComponent<LImage>();
			if (component != null)
			{
				component.enabled = false;
				component.sprite = null;
			}
		}
		finally
		{
			BoundGameObject.Unbind(tileObject);
			if (m_mapTileLoader != null && !m_mapTileLoader.isDispose)
			{
				m_mapTileLoader.Recycle(tileObject);
			}
			else
			{
				Object.Destroy(tileObject);
			}
		}
	}
}
