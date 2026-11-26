using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Asset.GO;
using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.Map;

public class BigMapLoader2D : MonoBehaviour
{
	private static int loaderCnt;

	public int loadRange = 2;

	public Vector2Int currentTile = new Vector2Int(-1, -1);

	private List<Vector2Int> tilesToUnload = new List<Vector2Int>();

	private Dictionary<Vector2Int, GameObject> loadedTiles = new Dictionary<Vector2Int, GameObject>();

	private Vector2 m_tileSize = new Vector2(1024f, 1024f);

	private Vector2 m_mapSize = Vector2.zero;

	private Transform m_targetTrans;

	private int m_areaId;

	private Vector2 m_imgSize = Vector2.zero;

	private RectTransform m_screenRect;

	private RectTransform m_containRect;

	private float m_initScale = 1f;

	private bool m_hasMapScale;

	private bool m_needRefreshTilesAfterPosition;

	private const string PATH_PAINTER = "Program/Map/pre_mapPainter.prefab";

	private const string PATH_MINIMAP = "UI/Texture/MiniMap/{0}/tex_miniMap_{1}_{2}_{3}.png";

	private GOLoader m_mapTileLoader;

	private GOLoader mapTileLoader
	{
		get
		{
			if (m_mapTileLoader == null || m_mapTileLoader.isDispose)
			{
				m_mapTileLoader = PrefabManager.Instance.GetLoader("BigMapLoader2D");
				loaderCnt++;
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
	}

	public void InitCenterPosition(Transform targetTrans)
	{
		m_targetTrans = targetTrans;
		m_screenRect = targetTrans.GetComponent<RectTransform>();
		m_containRect = transform.GetComponent<RectTransform>();
		FirstLoadTiles(new Vector2Int(0, 0));
	}

	public void SetMapScale(float imgScale)
	{
		m_initScale = imgScale;
		m_hasMapScale = true;
		m_needRefreshTilesAfterPosition = true;
	}

	public void InitMapPaint(GameObject go, Vector2Int index, Vector2 anchoredPostion)
	{
		go.transform.Reset(transform, isResetScale: true);
		LImage component = go.GetComponent<LImage>();
		component.enabled = true;
		string image = GetImage(index.x, index.y);
		component.LoadSprite(image, isAtlas: false);
		go.GetComponent<RectTransform>().anchoredPosition = anchoredPostion;
	}

	private void FirstLoadTiles(Vector2Int centerTile)
	{
		int num = 0;
		for (int i = centerTile.x - loadRange; i <= centerTile.x + loadRange; i++)
		{
			for (int j = centerTile.y - loadRange; j <= centerTile.y + loadRange; j++)
			{
				if (i >= 0 && !((float)i > m_mapSize.x - 1f) && j >= 0 && !((float)j > m_mapSize.y - 1f))
				{
					Vector2Int key = new Vector2Int(i, j);
					if (!loadedTiles.ContainsKey(key))
					{
						num++;
					}
				}
			}
		}
		GOLoader gOLoader = mapTileLoader;
		int maxEachGameObjectCacheCount = num;
		gOLoader.UpdateSetting(GOLoaderSetting.Get(1, num, maxEachGameObjectCacheCount));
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
		if (!(m_mapSize == Vector2.zero) && !(m_targetTrans == null) && m_hasMapScale)
		{
			Vector2Int tileFromPosition = GetTileFromPosition();
			if (m_needRefreshTilesAfterPosition)
			{
				m_needRefreshTilesAfterPosition = false;
				currentTile = tileFromPosition;
				LoadTilesAroundPlayer(currentTile);
			}
			else if (tileFromPosition.x != currentTile.x || tileFromPosition.y != currentTile.y)
			{
				currentTile = tileFromPosition;
				LoadTilesAroundPlayer(currentTile);
			}
		}
	}

	private void OnDestroy()
	{
		m_mapSize = Vector2.zero;
		foreach (GameObject value in loadedTiles.Values)
		{
			m_mapTileLoader?.Recycle(value);
		}
		loadedTiles.Clear();
		loaderCnt--;
		if (loaderCnt == 0)
		{
			m_mapTileLoader?.Dispose();
		}
		m_mapTileLoader = null;
	}

	private Vector2Int GetTileFromPosition()
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(screenPoint: new Vector2(Screen.width / 2, Screen.height / 2), rect: m_containRect, cam: CameraManager.uiCamera, localPoint: out var localPoint);
		int y = Mathf.FloorToInt((m_imgSize.x + localPoint.x) / m_tileSize.x);
		int x = Mathf.FloorToInt((m_imgSize.y - localPoint.y) / m_tileSize.y);
		return new Vector2Int(x, y);
	}

	private void LoadTilesAroundPlayer(Vector2Int centerTile)
	{
		float num = m_screenRect.rect.width / (m_tileSize.x * m_initScale) / 2f;
		int num2 = (((double)num + 0.5 >= (double)Mathf.CeilToInt(num)) ? Mathf.CeilToInt(num) : Mathf.FloorToInt(num));
		float num3 = m_screenRect.rect.height / (m_tileSize.y * m_initScale) / 2f;
		int num4 = (((double)num3 + 0.5 >= (double)Mathf.CeilToInt(num3)) ? Mathf.CeilToInt(num3) : Mathf.FloorToInt(num3));
		foreach (Vector2Int key in loadedTiles.Keys)
		{
			if (Mathf.Abs(key.x - centerTile.x) > loadRange + num4 || Mathf.Abs(key.y - centerTile.y) > loadRange + num2)
			{
				tilesToUnload.Add(key);
			}
		}
		foreach (Vector2Int item in tilesToUnload)
		{
			UnloadTile(item);
		}
		if (tilesToUnload.Count > 0)
		{
			tilesToUnload.Clear();
		}
		for (int i = centerTile.x - (loadRange + num4); i <= centerTile.x + (loadRange + num4); i++)
		{
			for (int j = centerTile.y - (loadRange + num2); j <= centerTile.y + (loadRange + num2); j++)
			{
				if (i >= 0 && !((float)i > m_mapSize.x - 1f) && j >= 0 && !((float)j > m_mapSize.y - 1f))
				{
					Vector2Int vector2Int = new Vector2Int(i, j);
					if (!loadedTiles.ContainsKey(vector2Int))
					{
						float x = (float)(1024 * j) - m_imgSize.x + 512f;
						float y = 1024f * (m_mapSize.x - (float)i) - m_imgSize.y - 512f;
						Vector2 anchoredPosition = new Vector2(x, y);
						LoadTile(vector2Int, anchoredPosition);
					}
				}
			}
		}
	}

	private void LoadTile(Vector2Int tile, Vector2 anchoredPosition)
	{
		string text = $"Tile_{tile.x}_{tile.y}";
		GameObject gameObject = mapTileLoader.Spawn("Program/Map/pre_mapPainter.prefab");
		InitMapPaint(gameObject, tile, anchoredPosition);
		gameObject.name = text;
		loadedTiles.Add(tile, gameObject);
	}

	private void UnloadTile(Vector2Int tile)
	{
		if (loadedTiles.TryGetValue(tile, out var value))
		{
			m_mapTileLoader?.Recycle(value);
			loadedTiles.Remove(tile);
		}
	}
}
