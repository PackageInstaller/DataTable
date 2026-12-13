using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public static class TaiWuMapLargeTileUtility
{
	private sealed class SortEntry
	{
		public Transform transform;

		public int depth;

		public int column;

		public int originalIndex;

		public int siblingOffset;

		public bool isLarge;
	}

	private static readonly Regex FootprintPattern = new Regex("(\\d+)X(\\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private const string RegularTilePrefix = "Tile_R";

	private const string LargeTilePrefix = "Large_R";

	public static bool TryGetFootprint(string _1, out int _1, out int _1)
	{
		_1 = 1;
		_1 = 1;
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		Match match = FootprintPattern.Match(_1);
		if (!match.Success || !int.TryParse(match.Groups.get_Item(1).Value, out var result) || !int.TryParse(match.Groups.get_Item(2).Value, out var result2) || (result2 <= 1 && result <= 1))
		{
			return false;
		}
		_1 = Mathf.Max(1, result2);
		_1 = Mathf.Max(1, result);
		return true;
	}

	public static bool IsLargeTileCandidate(Image _1)
	{
		int _2;
		int _3;
		if (_1 != null && _1.sprite != null)
		{
			return TryGetFootprint(_1.sprite.name, out _2, out _3);
		}
		return false;
	}

	public static bool TryGetRegularTileCoordinates(string _1, out int _1, out int _1)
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

	public static Vector2 CalculateGridPosition(float _1, float _1, float _1, float _1)
	{
		return new Vector2((_1 - _1) * _1, (0f - (_1 + _1)) * _1);
	}

	public static Vector2 GetGridOriginOffset(RectTransform _1, float _1, float _1)
	{
		if (_1 == null)
		{
			return Vector2.zero;
		}
		for (int i = 0; i < _1.childCount; i++)
		{
			RectTransform rectTransform = _1.GetChild(i) as RectTransform;
			if (!(rectTransform == null) && TryGetRegularTileCoordinates(rectTransform.name, out var _2, out var _3))
			{
				return rectTransform.anchoredPosition - CalculateGridPosition(_2, _3, _1, _1);
			}
		}
		return Vector2.zero;
	}

	public static Vector2 CalculateLargeTilePosition(RectTransform _1, int _1, int _1, int _1, int _1, float _1, float _1)
	{
		float num = (float)_1 + (float)(Mathf.Max(1, _1) - 1) * 0.5f;
		float num2 = (float)_1 + (float)(Mathf.Max(1, _1) - 1) * 0.5f;
		return GetGridOriginOffset(_1, _1, _1) + CalculateGridPosition(num, num2, _1, _1);
	}

	public static void FindNearestAnchor(RectTransform _1, Vector2 _1, int _1, int _1, int _1, int _1, float _1, float _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		float num = float.PositiveInfinity;
		int num2 = Mathf.Max(0, _1 - Mathf.Max(1, _1));
		int num3 = Mathf.Max(0, _1 - Mathf.Max(1, _1));
		for (int i = 0; i <= num2; i++)
		{
			for (int j = 0; j <= num3; j++)
			{
				float sqrMagnitude = (CalculateLargeTilePosition(_1, i, j, _1, _1, _1, _1) - _1).sqrMagnitude;
				if (!(sqrMagnitude >= num))
				{
					num = sqrMagnitude;
					_1 = i;
					_1 = j;
				}
			}
		}
	}

	public static TaiWuMapLargeTile Adopt(Image _1, RectTransform _1, int _1, int _1, float _1, float _1, bool _1)
	{
		if (_1 == null || _1 == null || !IsLargeTileCandidate(_1))
		{
			return null;
		}
		RectTransform rectTransform = _1.rectTransform;
		Vector3 position = rectTransform.position;
		rectTransform.SetParent(_1, worldPositionStays: true);
		rectTransform.position = position;
		TaiWuMapLargeTile taiWuMapLargeTile = _1.GetComponent<TaiWuMapLargeTile>();
		if (taiWuMapLargeTile == null)
		{
			taiWuMapLargeTile = _1.gameObject.AddComponent<TaiWuMapLargeTile>();
		}
		TryGetFootprint(_1.sprite.name, out var _2, out var _3);
		int _4 = taiWuMapLargeTile.AnchorRow;
		int _5 = taiWuMapLargeTile.AnchorColumn;
		Vector2 anchoredPosition = rectTransform.anchoredPosition;
		if (_1)
		{
			FindNearestAnchor(_1, rectTransform.anchoredPosition, _1, _1, _2, _3, _1, _1, out _4, out _5);
		}
		taiWuMapLargeTile.Configure(_4, _5, _2, _3, taiWuMapLargeTile.SiblingOffset, taiWuMapLargeTile.ReserveCoveredCells);
		taiWuMapLargeTile.PositionOffset = (_1 ? Vector2.zero : (anchoredPosition - CalculateLargeTilePosition(_1, _4, _5, _2, _3, _1, _1)));
		ApplyLayout(taiWuMapLargeTile, _1, _1, _1, _1, _1);
		return taiWuMapLargeTile;
	}

	public static Vector2 GetCurrentPositionOffset(TaiWuMapLargeTile _1, RectTransform _1, float _1, float _1)
	{
		if (_1 == null || _1 == null || _1.RectTransform == null)
		{
			return Vector2.zero;
		}
		Vector2 vector = CalculateLargeTilePosition(_1, _1.AnchorRow, _1.AnchorColumn, _1.FootprintRows, _1.FootprintColumns, _1, _1);
		return _1.RectTransform.anchoredPosition - vector;
	}

	public static void CapturePositionOffset(TaiWuMapLargeTile _1, RectTransform _1, float _1, float _1)
	{
		if (!(_1 == null) && !(_1 == null))
		{
			_1.PositionOffset = GetCurrentPositionOffset(_1, _1, _1, _1);
		}
	}

	public static void CapturePositionOffsets(RectTransform _1, float _1, float _1)
	{
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < _1.childCount; i++)
		{
			TaiWuMapLargeTile component = _1.GetChild(i).GetComponent<TaiWuMapLargeTile>();
			if (component != null)
			{
				CapturePositionOffset(component, _1, _1, _1);
			}
		}
	}

	public static void ApplyLayout(TaiWuMapLargeTile _1, RectTransform _1, int _1, int _1, float _1, float _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		Image tileImage = _1.TileImage;
		RectTransform rectTransform = _1.RectTransform;
		if (!(tileImage == null) && !(tileImage.sprite == null) && !(rectTransform == null))
		{
			_1.FootprintRows = Mathf.Clamp(_1.FootprintRows, 1, Mathf.Max(1, _1));
			_1.FootprintColumns = Mathf.Clamp(_1.FootprintColumns, 1, Mathf.Max(1, _1));
			_1.AnchorRow = Mathf.Clamp(_1.AnchorRow, 0, Mathf.Max(0, _1 - _1.FootprintRows));
			_1.AnchorColumn = Mathf.Clamp(_1.AnchorColumn, 0, Mathf.Max(0, _1 - _1.FootprintColumns));
			if (rectTransform.parent != _1)
			{
				rectTransform.SetParent(_1, worldPositionStays: false);
			}
			Vector2 anchorMax = (rectTransform.anchorMin = FindRegularTileAnchor(_1));
			rectTransform.anchorMax = anchorMax;
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.anchoredPosition = CalculateLargeTilePosition(_1, _1.AnchorRow, _1.AnchorColumn, _1.FootprintRows, _1.FootprintColumns, _1, _1) + _1.PositionOffset;
			rectTransform.sizeDelta = new Vector2(tileImage.sprite.rect.width, tileImage.sprite.rect.height);
			rectTransform.localScale = Vector3.one;
			rectTransform.localRotation = Quaternion.identity;
			tileImage.type = Image.Type.Simple;
			tileImage.preserveAspect = false;
			tileImage.raycastTarget = false;
			_1.gameObject.name = string.Format("{0}{1:D2}_C{2:D2}_{3}X{4}_{5}", "Large_R", _1.AnchorRow, _1.AnchorColumn, _1.FootprintColumns, _1.FootprintRows, tileImage.sprite.name);
		}
	}

	public static void RefreshAndSort(RectTransform _1, int _1, int _1, float _1, float _1)
	{
		if (_1 == null)
		{
			return;
		}
		TaiWuMapLargeTile[] componentsInChildren = _1.GetComponentsInChildren<TaiWuMapLargeTile>(includeInactive: true);
		foreach (TaiWuMapLargeTile taiWuMapLargeTile in componentsInChildren)
		{
			if (!(taiWuMapLargeTile.transform.parent != _1))
			{
				ApplyLayout(taiWuMapLargeTile, _1, _1, _1, _1, _1);
			}
		}
		SortChildren(_1);
	}

	public static void SortChildren(RectTransform _1)
	{
		if (_1 == null)
		{
			return;
		}
		Dictionary<RectTransform, Vector3> dictionary = new Dictionary<RectTransform, Vector3>();
		List<SortEntry> list = new List<SortEntry>();
		for (int i = 0; i < _1.childCount; i++)
		{
			Transform child = _1.GetChild(i);
			RectTransform rectTransform = child as RectTransform;
			if (rectTransform != null)
			{
				dictionary.set_Item(rectTransform, rectTransform.anchoredPosition3D);
			}
			TaiWuMapLargeTile component = child.GetComponent<TaiWuMapLargeTile>();
			int _2;
			int _3;
			if (component != null)
			{
				int num = component.AnchorRow + component.FootprintRows - 1;
				int num2 = component.AnchorColumn + component.FootprintColumns - 1;
				list.Add(new SortEntry
				{
					transform = child,
					depth = num + num2,
					column = num2,
					originalIndex = i,
					siblingOffset = component.SiblingOffset,
					isLarge = true
				});
			}
			else if (TryGetRegularTileCoordinates(child.name, out _2, out _3))
			{
				TaiWuMapTileLayerOffset component2 = child.GetComponent<TaiWuMapTileLayerOffset>();
				list.Add(new SortEntry
				{
					transform = child,
					depth = _2 + _3,
					column = _3,
					originalIndex = i,
					siblingOffset = ((component2 != null) ? component2.SiblingOffset : 0)
				});
			}
			else
			{
				list.Add(new SortEntry
				{
					transform = child,
					depth = 536870911,
					column = i,
					originalIndex = i
				});
			}
		}
		list.Sort((SortEntry sortEntry2, SortEntry sortEntry3) =>
		{
			int num5 = sortEntry2.depth.CompareTo(sortEntry3.depth);
			if (num5 != 0)
			{
				return num5;
			}
			num5 = sortEntry2.column.CompareTo(sortEntry3.column);
			return (num5 == 0) ? sortEntry2.originalIndex.CompareTo(sortEntry3.originalIndex) : num5;
		});
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			list.get_Item(num3).transform.SetSiblingIndex(num3);
		}
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			SortEntry sortEntry = list.get_Item(num4);
			if (sortEntry.siblingOffset != 0)
			{
				int siblingIndex = Mathf.Clamp(sortEntry.transform.GetSiblingIndex() + sortEntry.siblingOffset, 0, _1.childCount - 1);
				sortEntry.transform.SetSiblingIndex(siblingIndex);
			}
		}
		Canvas.ForceUpdateCanvases();
		foreach (KeyValuePair<RectTransform, Vector3> item in dictionary)
		{
			if (item.Key != null)
			{
				item.Key.anchoredPosition3D = item.Value;
			}
		}
	}

	private static Vector2 FindRegularTileAnchor(RectTransform _1)
	{
		for (int i = 0; i < _1.childCount; i++)
		{
			RectTransform rectTransform = _1.GetChild(i) as RectTransform;
			if (rectTransform != null && TryGetRegularTileCoordinates(rectTransform.name, out var _, out var _))
			{
				return rectTransform.anchorMin;
			}
		}
		return _1.pivot;
	}
}
