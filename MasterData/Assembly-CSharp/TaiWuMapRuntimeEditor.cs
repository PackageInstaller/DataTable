using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class TaiWuMapRuntimeEditor : MonoBehaviour
{
	[Serializable]
	public class LayoutData
	{
		public int version = 5;

		public int rows;

		public string mapRootName;

		public int columns;

		public float stepX;

		public float stepY;

		public Vector2 rootPosition;

		public Vector2 rootScale;

		public float rootAlpha = 1f;

		public List<LayoutCellData> cells = new List<LayoutCellData>();

		public List<LargeTileData> largeTiles = new List<LargeTileData>();
	}

	[Serializable]
	public class LayoutCellData
	{
		public int row;

		public int column;

		public string spriteName;

		public int siblingOffset;
	}

	[Serializable]
	public class LargeTileData
	{
		public string spriteName;

		public int anchorRow;

		public int anchorColumn;

		public int footprintRows = 2;

		public int footprintColumns = 2;

		public int siblingOffset;

		public bool reserveCoveredCells = true;

		public Vector2 positionOffset;

		public bool hasSavedAnchoredPosition;

		public Vector2 savedAnchoredPosition;

		public Color color = Color.white;
	}

	private class RuntimeCell
	{
		public int row;

		public int column;

		public Sprite sprite;

		public Vector2 position;

		public Vector2 size;
	}

	private struct RuntimeBounds
	{
		public float minX;

		public float minY;

		public float maxX;

		public float maxY;
	}

	public const string GeneratedRootName = "GeneratedTiles";

	public const string DefaultSpriteFolderPath = "Assets/GameProject/RuntimeAssets/UI/UIImage/OB72TaiWuImage_ABS/taiwuNoTag";

	public const string EditorSaveRelativePath = "GameProject/EditorAssets/TaiWuMapRuntimeLayout.json";

	public const string DefaultTargetPrefabAssetPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuMap1.prefab";

	[SerializeField]
	private RectTransform mapBlockRoot;

	[SerializeField]
	private List<Sprite> availableSprites = new List<Sprite>();

	[SerializeField]
	private int rows = 6;

	[SerializeField]
	private int columns = 9;

	[SerializeField]
	private float stepX = 158f;

	[SerializeField]
	private float stepY = 83f;

	[SerializeField]
	private int m_originGridX;

	[SerializeField]
	private int m_originGridY;

	[SerializeField]
	[Tooltip("地图生成后根据 GeneratedTiles 实际包围盒统计出的地图根 RectTransform 宽高。运行时由 TaiWuLinkageMapController 只读消费。")]
	private Vector2 m_generatedMapRectSize;

	[SerializeField]
	private string targetPrefabAssetPath = string.Empty;

	private readonly List<Sprite> layoutSprites = new List<Sprite>();

	private RectTransform generatedRoot;

	private int selectedIndex = -1;

	private int brushIndex;

	private string statusText = "等待编辑";

	public string TargetPrefabAssetPath => targetPrefabAssetPath;

	public int Rows => rows;

	public int Columns => columns;

	public float StepX => stepX;

	public float StepY => stepY;

	public int OriginGridX => m_originGridX;

	public int OriginGridY => m_originGridY;

	public Vector2 GeneratedMapRectSize => m_generatedMapRectSize;

	public RectTransform MapBlockRoot => mapBlockRoot;

	private Sprite CurrentBrush
	{
		get
		{
			if (availableSprites == null || availableSprites.Count == 0)
			{
				return null;
			}
			brushIndex = Mathf.Clamp(brushIndex, 0, availableSprites.Count - 1);
			return availableSprites.get_Item(brushIndex);
		}
	}

	public static string GetSavePath(string _1 = null)
	{
		string text = (string.IsNullOrEmpty(_1) ? string.Empty : _1.Trim());
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		string path = ((string.IsNullOrEmpty(text) || string.Equals(text, "MapBlockRoot", StringComparison.Ordinal)) ? "TaiWuMapRuntimeLayout.json" : ("TaiWuMapRuntimeLayout." + text + ".json"));
		return Path.Combine(Application.persistentDataPath, path);
	}

	private string GetCurrentSavePath()
	{
		return GetSavePath((mapBlockRoot != null) ? mapBlockRoot.name : gameObject.name);
	}

	public void Configure(RectTransform _1, List<Sprite> _1, int _1, int _1, float _1, float _1)
	{
		mapBlockRoot = ((_1 != null) ? _1 : (transform as RectTransform));
		availableSprites = ((_1 != null) ? _1.Where((Sprite sprite) => sprite != null).Distinct().ToList() : new List<Sprite>());
		rows = Mathf.Max(1, _1);
		columns = Mathf.Max(1, _1);
		stepX = Mathf.Max(0.001f, _1);
		stepY = Mathf.Max(0.001f, _1);
		if (Application.isPlaying)
		{
			InitializeRuntimeState();
		}
	}

	public bool TryGetGeneratedRoot(out RectTransform _1)
	{
		FindGeneratedRoot();
		_1 = generatedRoot;
		return _1 != null;
	}

	public bool TryGetGeneratedMapRectSize(out Vector2 _1)
	{
		_1 = m_generatedMapRectSize;
		if (_1.x > 0f)
		{
			return _1.y > 0f;
		}
		return false;
	}

	public bool RefreshGeneratedMapRectSize()
	{
		RectTransform rectTransform = ((mapBlockRoot != null) ? mapBlockRoot : (transform as RectTransform));
		if (rectTransform == null)
		{
			m_generatedMapRectSize = Vector2.zero;
			return false;
		}
		if (mapBlockRoot == null)
		{
			mapBlockRoot = rectTransform;
		}
		FindGeneratedRoot();
		if (generatedRoot == null)
		{
			m_generatedMapRectSize = Vector2.zero;
			return false;
		}
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform, generatedRoot);
		if (bounds.size.x <= 0f || bounds.size.y <= 0f)
		{
			m_generatedMapRectSize = Vector2.zero;
			return false;
		}
		m_generatedMapRectSize = new Vector2(bounds.size.x, bounds.size.y);
		return true;
	}

	public void SetTargetPrefabAssetPath(string _1)
	{
		targetPrefabAssetPath = _1 ?? string.Empty;
	}

	private void Awake()
	{
		if (Application.isPlaying)
		{
			InitializeRuntimeState();
		}
	}

	private void OnEnable()
	{
	}

	private void InitializeRuntimeState()
	{
		if (mapBlockRoot == null)
		{
			mapBlockRoot = transform as RectTransform;
		}
		FindGeneratedRoot();
	}

	private void FindGeneratedRoot()
	{
		if (!(mapBlockRoot == null))
		{
			generatedRoot = mapBlockRoot.Find("GeneratedTiles") as RectTransform;
		}
	}

	private void ReadGridMetadata()
	{
		if (!(generatedRoot == null))
		{
			LayoutElement component = generatedRoot.GetComponent<LayoutElement>();
			if (!(component == null) && !(component.minHeight < 1f) && !(component.minWidth < 1f))
			{
				rows = Mathf.Max(1, Mathf.RoundToInt(component.minHeight));
				columns = Mathf.Max(1, Mathf.RoundToInt(component.minWidth));
			}
		}
	}

	private void RefreshLayoutFromHierarchy()
	{
		FindGeneratedRoot();
		if (generatedRoot == null)
		{
			EnsureLayoutSize();
			m_generatedMapRectSize = Vector2.zero;
			return;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < generatedRoot.childCount; i++)
		{
			if (TryGetTileCoordinates(generatedRoot.GetChild(i).name, out var , out var _2))
			{
				num = Mathf.Max(num, );
				num2 = Mathf.Max(num2, _2);
			}
		}
		rows = Mathf.Max(rows, num + 1);
		columns = Mathf.Max(columns, num2 + 1);
		EnsureLayoutSize(_1: true);
		for (int j = 0; j < generatedRoot.childCount; j++)
		{
			Transform child = generatedRoot.GetChild(j);
			if (TryGetTileCoordinates(child.name, out var _3, out var _4) && _3 >= 0 && _3 < rows && _4 >= 0 && _4 < columns)
			{
				Image component = child.GetComponent<Image>();
				if (component != null)
				{
					layoutSprites.set_Item(GetIndex(_3, _4), component.sprite);
				}
			}
		}
		RefreshGeneratedMapRectSize();
	}

	private void EnsureLayoutSize(bool _1 = false)
	{
		rows = Mathf.Max(1, rows);
		columns = Mathf.Max(1, columns);
		int num = rows * columns;
		if (_1)
		{
			layoutSprites.Clear();
		}
		while (layoutSprites.Count < num)
		{
			layoutSprites.Add(null);
		}
		if (layoutSprites.Count > num)
		{
			layoutSprites.RemoveRange(num, layoutSprites.Count - num);
		}
	}

	private void ResizeGrid(int _1, int _1)
	{
		_1 = Mathf.Max(1, _1);
		_1 = Mathf.Max(1, _1);
		EnsureLayoutSize();
		int a = rows;
		int num = columns;
		List<Sprite> list = new List<Sprite>(layoutSprites);
		rows = _1;
		columns = _1;
		layoutSprites.Clear();
		EnsureLayoutSize();
		int num2 = Mathf.Min(a, rows);
		int num3 = Mathf.Min(num, columns);
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num3; j++)
			{
				layoutSprites.set_Item(GetIndex(i, j), list.get_Item(i * num + j));
			}
		}
		selectedIndex = -1;
		RebuildGeneratedTiles();
		statusText = $"网格已调整为 {rows} × {columns}";
	}

	private void ChangeBrush(int _1)
	{
		if (availableSprites.Count != 0)
		{
			brushIndex = (brushIndex + _1) % availableSprites.Count;
			if (brushIndex < 0)
			{
				brushIndex += availableSprites.Count;
			}
		}
	}

	private void SetSelectedCell(Sprite _1)
	{
		EnsureLayoutSize();
		if (selectedIndex >= 0 && selectedIndex < layoutSprites.Count)
		{
			layoutSprites.set_Item(selectedIndex, _1);
			RebuildGeneratedTiles();
			statusText = ((_1 != null) ? ("已替换为 " + _1.name) : "已清空选中格子");
		}
	}

	private void FillEmptyCells()
	{
		Sprite currentBrush = CurrentBrush;
		if (currentBrush == null)
		{
			return;
		}
		EnsureLayoutSize();
		for (int i = 0; i < layoutSprites.Count; i++)
		{
			if (layoutSprites.get_Item(i) == null)
			{
				layoutSprites.set_Item(i, currentBrush);
			}
		}
		RebuildGeneratedTiles();
		statusText = "已铺满所有空余格子";
	}

	private void FillAllCells()
	{
		Sprite currentBrush = CurrentBrush;
		if (!(currentBrush == null))
		{
			EnsureLayoutSize();
			for (int i = 0; i < layoutSprites.Count; i++)
			{
				layoutSprites.set_Item(i, currentBrush);
			}
			RebuildGeneratedTiles();
			statusText = "已铺满全部格子";
		}
	}

	private void AdjustRootPosition(float _1, float _1)
	{
		FindGeneratedRoot();
		if (!(generatedRoot == null))
		{
			generatedRoot.anchoredPosition += new Vector2(_1, _1);
		}
	}

	private void AdjustRootAlpha(float _1)
	{
		FindGeneratedRoot();
		if (!(generatedRoot == null))
		{
			CanvasGroup orCreateCanvasGroup = GetOrCreateCanvasGroup();
			orCreateCanvasGroup.alpha = Mathf.Clamp01(orCreateCanvasGroup.alpha + _1);
		}
	}

	private CanvasGroup GetOrCreateCanvasGroup()
	{
		CanvasGroup canvasGroup = generatedRoot.GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			canvasGroup = generatedRoot.gameObject.AddComponent<CanvasGroup>();
		}
		return canvasGroup;
	}

	private void AdjustRootScale(float _1)
	{
		FindGeneratedRoot();
		if (!(generatedRoot == null))
		{
			float x = Mathf.Max(0.001f, generatedRoot.localScale.x + _1);
			float y = Mathf.Max(0.001f, generatedRoot.localScale.y + _1);
			generatedRoot.localScale = new Vector3(x, y, generatedRoot.localScale.z);
		}
	}

	private void RebuildGeneratedTiles()
	{
		EnsureLayoutSize();
		EnsureGeneratedRoot();
		if (generatedRoot == null)
		{
			return;
		}
		TaiWuMapLargeTileUtility.CapturePositionOffsets(generatedRoot, stepX, stepY);
		Dictionary<int, int> dictionary = CaptureRegularTileLayerOffsets();
		List<RuntimeCell> source = CreateRuntimeCells();
		source = (from runtimeCell2 in source
			orderby runtimeCell2.row + runtimeCell2.column, runtimeCell2.column
			select runtimeCell2).ToList();
		if (source.Count == 0)
		{
			m_originGridX = 0;
			m_originGridY = 0;
			ClearGeneratedChildren();
			WriteGridMetadata();
			TaiWuMapLargeTileUtility.SortChildren(generatedRoot);
			RefreshGeneratedMapRectSize();
			return;
		}
		RuntimeCell runtimeCell = source.get_Item(0);
		m_originGridX = runtimeCell.column;
		m_originGridY = runtimeCell.row;
		bool flag = false;
		Vector3 vector = Vector3.zero;
		Transform transform = FindTile(runtimeCell.row, runtimeCell.column);
		if (transform != null)
		{
			vector = transform.position;
			flag = true;
		}
		else
		{
			Transform transform2 = FindFirstExistingTile(out var , out var _2);
			if (transform2 != null)
			{
				Vector2 vector2 = CalculateCellPosition(, _2);
				Vector2 vector3 = runtimeCell.position - vector2;
				vector = transform2.position + generatedRoot.TransformVector(new Vector3(vector3.x, vector3.y, 0f));
				flag = true;
			}
		}
		RuntimeBounds runtimeBounds = CalculateBounds(source);
		Vector2 sizeDelta = new Vector2(runtimeBounds.maxX - runtimeBounds.minX, runtimeBounds.maxY - runtimeBounds.minY);
		Vector2 vector4 = new Vector2((sizeDelta.x > 0f) ? ((runtimeCell.position.x - runtimeBounds.minX) / sizeDelta.x) : 0.5f, (sizeDelta.y > 0f) ? ((runtimeCell.position.y - runtimeBounds.minY) / sizeDelta.y) : 0.5f);
		Quaternion localRotation = generatedRoot.localRotation;
		Vector3 localScale = generatedRoot.localScale;
		Vector3 position = generatedRoot.position;
		ClearGeneratedChildren();
		generatedRoot.anchorMin = new Vector2(0.5f, 0.5f);
		generatedRoot.anchorMax = new Vector2(0.5f, 0.5f);
		generatedRoot.pivot = vector4;
		generatedRoot.sizeDelta = sizeDelta;
		generatedRoot.localRotation = localRotation;
		generatedRoot.localScale = localScale;
		generatedRoot.position = (flag ? vector : position);
		WriteGridMetadata();
		foreach (RuntimeCell item in source)
		{
			GameObject gameObject = new GameObject($"Tile_R{item.row:D2}_C{item.column:D2}_{item.sprite.name}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			gameObject.layer = mapBlockRoot.gameObject.layer;
			gameObject.transform.SetParent(generatedRoot, worldPositionStays: false);
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.anchorMin = vector4;
			component.anchorMax = vector4;
			component.pivot = new Vector2(0.5f, 0.5f);
			component.sizeDelta = item.size;
			component.anchoredPosition = item.position - runtimeCell.position;
			component.localScale = Vector3.one;
			component.localRotation = Quaternion.identity;
			Image component2 = gameObject.GetComponent<Image>();
			component2.sprite = item.sprite;
			component2.color = Color.white;
			component2.raycastTarget = false;
			component2.type = Image.Type.Simple;
			component2.preserveAspect = false;
			if (dictionary.TryGetValue(GetIndex(item.row, item.column), out var value) && value != 0)
			{
				gameObject.AddComponent<TaiWuMapTileLayerOffset>().SiblingOffset = value;
			}
		}
		TaiWuMapLargeTileUtility.RefreshAndSort(generatedRoot, rows, columns, stepX, stepY);
		Canvas.ForceUpdateCanvases();
		RefreshGeneratedMapRectSize();
	}

	private List<RuntimeCell> CreateRuntimeCells()
	{
		List<RuntimeCell> list = new List<RuntimeCell>();
		for (int i = 0; i < rows; i++)
		{
			for (int j = 0; j < columns; j++)
			{
				Sprite sprite = layoutSprites.get_Item(GetIndex(i, j));
				if (!(sprite == null))
				{
					list.Add(new RuntimeCell
					{
						row = i,
						column = j,
						sprite = sprite,
						position = CalculateCellPosition(i, j),
						size = new Vector2(sprite.rect.width, sprite.rect.height)
					});
				}
			}
		}
		return list;
	}

	private Vector2 CalculateCellPosition(int _1, int _1)
	{
		return new Vector2((float)(_1 - _1) * stepX, (float)(-(_1 + _1)) * stepY);
	}

	private RuntimeBounds CalculateBounds(List<RuntimeCell> _1)
	{
		RuntimeBounds result = new RuntimeBounds
		{
			minX = float.PositiveInfinity,
			minY = float.PositiveInfinity,
			maxX = float.NegativeInfinity,
			maxY = float.NegativeInfinity
		};
		foreach (RuntimeCell item in _1)
		{
			Vector2 vector = item.size * 0.5f;
			result.minX = Mathf.Min(result.minX, item.position.x - vector.x);
			result.maxX = Mathf.Max(result.maxX, item.position.x + vector.x);
			result.minY = Mathf.Min(result.minY, item.position.y - vector.y);
			result.maxY = Mathf.Max(result.maxY, item.position.y + vector.y);
		}
		return result;
	}

	private void EnsureGeneratedRoot()
	{
		FindGeneratedRoot();
		if (!(generatedRoot != null) && !(mapBlockRoot == null))
		{
			GameObject gameObject = new GameObject("GeneratedTiles", typeof(RectTransform), typeof(LayoutElement), typeof(CanvasGroup));
			gameObject.layer = mapBlockRoot.gameObject.layer;
			gameObject.transform.SetParent(mapBlockRoot, worldPositionStays: false);
			generatedRoot = gameObject.GetComponent<RectTransform>();
			generatedRoot.anchorMin = new Vector2(0.5f, 0.5f);
			generatedRoot.anchorMax = new Vector2(0.5f, 0.5f);
			generatedRoot.pivot = new Vector2(0.5f, 0.5f);
		}
	}

	private void WriteGridMetadata()
	{
		if (!(generatedRoot == null))
		{
			LayoutElement layoutElement = generatedRoot.GetComponent<LayoutElement>();
			if (layoutElement == null)
			{
				layoutElement = generatedRoot.gameObject.AddComponent<LayoutElement>();
			}
			layoutElement.ignoreLayout = true;
			layoutElement.minWidth = columns;
			layoutElement.minHeight = rows;
		}
	}

	private Transform FindTile(int _1, int _1)
	{
		if (generatedRoot == null)
		{
			return null;
		}
		string value = $"Tile_R{_1:D2}_C{_1:D2}_";
		for (int i = 0; i < generatedRoot.childCount; i++)
		{
			Transform child = generatedRoot.GetChild(i);
			if (child.name.StartsWith(value, StringComparison.Ordinal))
			{
				return child;
			}
		}
		return null;
	}

	private Transform FindFirstExistingTile(out int _1, out int _1)
	{
		_1 = -1;
		_1 = -1;
		Transform transform = null;
		int num = int.MaxValue;
		if (generatedRoot == null)
		{
			return null;
		}
		for (int i = 0; i < generatedRoot.childCount; i++)
		{
			Transform child = generatedRoot.GetChild(i);
			if (TryGetTileCoordinates(child.name, out var _2, out var _3))
			{
				int num2 = _2 + _3;
				if (transform == null || num2 < num || (num2 == num && _3 < _1))
				{
					transform = child;
					_1 = _2;
					_1 = _3;
					num = num2;
				}
			}
		}
		return transform;
	}

	private void ClearGeneratedChildren()
	{
		if (generatedRoot == null)
		{
			return;
		}
		for (int num = generatedRoot.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject = generatedRoot.GetChild(num).gameObject;
			if (TryGetTileCoordinates(gameObject.name, out var _, out var _))
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}

	private Dictionary<int, int> CaptureRegularTileLayerOffsets()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (generatedRoot == null)
		{
			return dictionary;
		}
		for (int i = 0; i < generatedRoot.childCount; i++)
		{
			Transform child = generatedRoot.GetChild(i);
			if (TryGetTileCoordinates(child.name, out var , out var _2) &&  >= 0 &&  < rows && _2 >= 0 && _2 < columns)
			{
				TaiWuMapTileLayerOffset component = child.GetComponent<TaiWuMapTileLayerOffset>();
				if (component != null && component.SiblingOffset != 0)
				{
					dictionary.set_Item(GetIndex(, _2), component.SiblingOffset);
				}
			}
		}
		return dictionary;
	}

	public LayoutData CaptureCurrentLayoutData()
	{
		FindGeneratedRoot();
		RefreshLayoutFromHierarchy();
		EnsureLayoutSize();
		return CreateLayoutData();
	}

	private LayoutData CreateLayoutData()
	{
		EnsureLayoutSize();
		FindGeneratedRoot();
		LayoutData layoutData = new LayoutData
		{
			mapRootName = ((mapBlockRoot != null) ? mapBlockRoot.name : gameObject.name),
			rows = rows,
			columns = columns,
			stepX = stepX,
			stepY = stepY,
			rootPosition = ((generatedRoot != null) ? generatedRoot.anchoredPosition : Vector2.zero),
			rootScale = ((generatedRoot != null) ? new Vector2(generatedRoot.localScale.x, generatedRoot.localScale.y) : Vector2.one),
			rootAlpha = ((generatedRoot != null) ? GetOrCreateCanvasGroup().alpha : 1f)
		};
		for (int i = 0; i < rows; i++)
		{
			for (int j = 0; j < columns; j++)
			{
				Sprite sprite = layoutSprites.get_Item(GetIndex(i, j));
				if (!(sprite == null))
				{
					Transform transform = FindTile(i, j);
					TaiWuMapTileLayerOffset taiWuMapTileLayerOffset = ((transform != null) ? transform.GetComponent<TaiWuMapTileLayerOffset>() : null);
					layoutData.cells.Add(new LayoutCellData
					{
						row = i,
						column = j,
						spriteName = sprite.name,
						siblingOffset = ((taiWuMapTileLayerOffset != null) ? taiWuMapTileLayerOffset.SiblingOffset : 0)
					});
				}
			}
		}
		if (generatedRoot != null)
		{
			for (int k = 0; k < generatedRoot.childCount; k++)
			{
				TaiWuMapLargeTile component = generatedRoot.GetChild(k).GetComponent<TaiWuMapLargeTile>();
				Image image = ((component != null) ? component.TileImage : null);
				if (!(component == null) && !(image == null) && !(image.sprite == null))
				{
					TaiWuMapLargeTileUtility.CapturePositionOffset(component, generatedRoot, stepX, stepY);
					layoutData.largeTiles.Add(new LargeTileData
					{
						spriteName = image.sprite.name,
						anchorRow = component.AnchorRow,
						anchorColumn = component.AnchorColumn,
						footprintRows = component.FootprintRows,
						footprintColumns = component.FootprintColumns,
						siblingOffset = component.SiblingOffset,
						reserveCoveredCells = component.ReserveCoveredCells,
						positionOffset = component.PositionOffset,
						hasSavedAnchoredPosition = (component.RectTransform != null),
						savedAnchoredPosition = ((component.RectTransform != null) ? component.RectTransform.anchoredPosition : Vector2.zero),
						color = image.color
					});
				}
			}
		}
		return layoutData;
	}

	private void SaveLayout()
	{
		LayoutData layoutData = CreateLayoutData();
		string currentSavePath = GetCurrentSavePath();
		string directoryName = Path.GetDirectoryName(currentSavePath);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		File.WriteAllText(currentSavePath, JsonUtility.ToJson(layoutData, prettyPrint: true));
		statusText = $"已保存：{layoutData.cells.Count} 个 Tile";
		statusText = $"Saved: {layoutData.cells.Count} Tiles, {layoutData.largeTiles.Count} large tiles";
	}

	private int ApplyLargeTileData(List<LargeTileData> _1, bool _1)
	{
		EnsureGeneratedRoot();
		if (generatedRoot == null)
		{
			return _1?.Count ?? 0;
		}
		if (_1)
		{
			for (int num = generatedRoot.childCount - 1; num >= 0; num--)
			{
				GameObject gameObject = generatedRoot.GetChild(num).gameObject;
				if (!(gameObject.GetComponent<TaiWuMapLargeTile>() == null))
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
		int num2 = 0;
		if (_1 != null)
		{
			foreach (LargeTileData item in _1)
			{
				if (item == null || string.IsNullOrEmpty(item.spriteName))
				{
					continue;
				}
				Sprite sprite = FindSpriteByName(item.spriteName);
				if (sprite == null)
				{
					num2++;
					continue;
				}
				GameObject gameObject2 = new GameObject("LargeTile", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(TaiWuMapLargeTile));
				gameObject2.layer = ((mapBlockRoot != null) ? mapBlockRoot.gameObject.layer : base.gameObject.layer);
				gameObject2.transform.SetParent(generatedRoot, worldPositionStays: false);
				Image component = gameObject2.GetComponent<Image>();
				component.sprite = sprite;
				component.color = item.color;
				component.raycastTarget = false;
				component.type = Image.Type.Simple;
				component.preserveAspect = false;
				TaiWuMapLargeTile component2 = gameObject2.GetComponent<TaiWuMapLargeTile>();
				component2.Configure(item.anchorRow, item.anchorColumn, item.footprintRows, item.footprintColumns, item.siblingOffset, item.reserveCoveredCells);
				component2.PositionOffset = item.positionOffset;
				TaiWuMapLargeTileUtility.ApplyLayout(component2, generatedRoot, rows, columns, stepX, stepY);
				if (item.hasSavedAnchoredPosition && component2.RectTransform != null)
				{
					component2.RectTransform.anchoredPosition = item.savedAnchoredPosition;
					TaiWuMapLargeTileUtility.CapturePositionOffset(component2, generatedRoot, stepX, stepY);
				}
			}
		}
		TaiWuMapLargeTileUtility.RefreshAndSort(generatedRoot, rows, columns, stepX, stepY);
		Canvas.ForceUpdateCanvases();
		return num2;
	}

	private Sprite FindSpriteByName(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		Sprite sprite = availableSprites.FirstOrDefault((Sprite sprite2) => sprite2 != null && string.Equals(sprite2.name, _1, StringComparison.OrdinalIgnoreCase));
		if (sprite != null)
		{
			return sprite;
		}
		return null;
	}

	private void ApplyRegularTileLayerData(List<LayoutCellData> _1)
	{
		FindGeneratedRoot();
		if (generatedRoot == null)
		{
			return;
		}
		for (int i = 0; i < generatedRoot.childCount; i++)
		{
			Transform child = generatedRoot.GetChild(i);
			if (TryGetTileCoordinates(child.name, out var _, out var _))
			{
				TaiWuMapTileLayerOffset component = child.GetComponent<TaiWuMapTileLayerOffset>();
				if (component != null)
				{
					component.SiblingOffset = 0;
				}
			}
		}
		if (_1 != null)
		{
			foreach (LayoutCellData item in _1)
			{
				Transform transform = FindTile(item.row, item.column);
				if (!(transform == null) && item.siblingOffset != 0)
				{
					TaiWuMapTileLayerOffset taiWuMapTileLayerOffset = transform.GetComponent<TaiWuMapTileLayerOffset>();
					if (taiWuMapTileLayerOffset == null)
					{
						taiWuMapTileLayerOffset = transform.gameObject.AddComponent<TaiWuMapTileLayerOffset>();
					}
					taiWuMapTileLayerOffset.SiblingOffset = item.siblingOffset;
				}
			}
		}
		TaiWuMapLargeTileUtility.SortChildren(generatedRoot);
	}

	public int ApplyLayoutData(LayoutData _1)
	{
		if (_1 == null)
		{
			statusText = "布局数据为空";
			return -1;
		}
		rows = Mathf.Max(1, _1.rows);
		columns = Mathf.Max(1, _1.columns);
		if (_1.stepX > 0f)
		{
			stepX = _1.stepX;
		}
		if (_1.stepY > 0f)
		{
			stepY = _1.stepY;
		}
		layoutSprites.Clear();
		EnsureLayoutSize();
		Dictionary<string, Sprite> dictionary = (from sprite in availableSprites
			where sprite != null
			group sprite by sprite.name).ToDictionary((IGrouping<string, Sprite> grouping) => grouping.Key, (IGrouping<string, Sprite> source) => source.First());
		int num = 0;
		if (_1.cells != null)
		{
			foreach (LayoutCellData cell in _1.cells)
			{
				if (cell.row >= 0 && cell.row < rows && cell.column >= 0 && cell.column < columns)
				{
					if (!dictionary.TryGetValue(cell.spriteName, out var value))
					{
						num++;
					}
					else
					{
						layoutSprites.set_Item(GetIndex(cell.row, cell.column), value);
					}
				}
			}
		}
		RebuildGeneratedTiles();
		ApplyRegularTileLayerData(_1.cells);
		FindGeneratedRoot();
		if (generatedRoot != null)
		{
			generatedRoot.anchoredPosition = _1.rootPosition;
			generatedRoot.localScale = new Vector3((_1.rootScale.x > 0f) ? _1.rootScale.x : 1f, (_1.rootScale.y > 0f) ? _1.rootScale.y : 1f, generatedRoot.localScale.z);
			GetOrCreateCanvasGroup().alpha = Mathf.Clamp01(_1.rootAlpha);
		}
		int num2 = 0;
		if (_1.version >= 2)
		{
			num += ApplyLargeTileData(_1.largeTiles, _1: true);
			num2 = ((_1.largeTiles != null) ? _1.largeTiles.Count : 0);
		}
		else if (generatedRoot != null)
		{
			TaiWuMapLargeTileUtility.RefreshAndSort(generatedRoot, rows, columns, stepX, stepY);
		}
		RefreshGeneratedMapRectSize();
		int num3 = ((_1.cells != null) ? _1.cells.Count : 0);
		statusText = $"Applied: {num3} Tiles, {num2} large tiles; missing sprites: {num}";
		statusText = $"已应用：{num3} 个 Tile；缺失图片 {num} 个";
		statusText = $"Applied: {num3} Tiles, {num2} large tiles; missing sprites: {num}";
		return num;
	}

	public int ReplaceSpritesOnly(LayoutData _1)
	{
		if (_1 == null)
		{
			statusText = "仅换图数据为空";
			return -1;
		}
		FindGeneratedRoot();
		if (generatedRoot == null)
		{
			statusText = "没有找到 GeneratedTiles";
			if (_1.cells == null)
			{
				return 0;
			}
			return _1.cells.Count;
		}
		RefreshLayoutFromHierarchy();
		Dictionary<string, Sprite> dictionary = (from sprite in availableSprites
			where sprite != null
			group sprite by sprite.name).ToDictionary((IGrouping<string, Sprite> grouping) => grouping.Key, (IGrouping<string, Sprite> source) => source.First());
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (_1.cells != null)
		{
			foreach (LayoutCellData cell in _1.cells)
			{
				if (!dictionary.TryGetValue(cell.spriteName, out var value))
				{
					num2++;
					continue;
				}
				Transform transform = FindTile(cell.row, cell.column);
				if (transform == null)
				{
					num3++;
					continue;
				}
				Image component = transform.GetComponent<Image>();
				if (component == null)
				{
					num3++;
					continue;
				}
				component.sprite = value;
				transform.name = $"Tile_R{cell.row:D2}_C{cell.column:D2}_{value.name}";
				if (cell.row >= 0 && cell.row < rows && cell.column >= 0 && cell.column < columns)
				{
					layoutSprites.set_Item(GetIndex(cell.row, cell.column), value);
				}
				num++;
			}
		}
		Canvas.ForceUpdateCanvases();
		RefreshGeneratedMapRectSize();
		statusText = $"仅替换图片完成：{num} 个；" + $"缺失资源 {num2} 个；缺失格子 {num3} 个";
		return num2 + num3;
	}

	private void LoadSavedLayout()
	{
		string currentSavePath = GetCurrentSavePath();
		if (!File.Exists(currentSavePath))
		{
			statusText = "没有找到已保存的 JSON";
			return;
		}
		LayoutData layoutData;
		try
		{
			layoutData = JsonUtility.FromJson<LayoutData>(File.ReadAllText(currentSavePath));
		}
		catch (Exception exception)
		{
			statusText = "JSON 读取失败";
			UnityEngine.Debug.LogException(exception);
			return;
		}
		ApplyLayoutData(layoutData);
	}

	private bool TryGetTileCoordinates(string _1, out int _1, out int _1)
	{
		_1 = -1;
		_1 = -1;
		if (string.IsNullOrEmpty(_1) || !_1.StartsWith("Tile_R", StringComparison.Ordinal))
		{
			return false;
		}
		int num = _1.IndexOf("_C", "Tile_R".Length, StringComparison.Ordinal);
		if (num < 0)
		{
			return false;
		}
		int num2 = _1.IndexOf('_', num + 2);
		if (num2 < 0)
		{
			num2 = _1.Length;
		}
		string s = _1.Substring("Tile_R".Length, num - "Tile_R".Length);
		string s2 = _1.Substring(num + 2, num2 - num - 2);
		if (int.TryParse(s, out _1))
		{
			return int.TryParse(s2, out _1);
		}
		return false;
	}

	private int GetIndex(int _1, int _1)
	{
		return _1 * columns + _1;
	}
}
