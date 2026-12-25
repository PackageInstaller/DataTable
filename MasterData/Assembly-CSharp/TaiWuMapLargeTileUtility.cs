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

	public static bool TryGetFootprint(string p1, out int p2, out int p3)
	{
		p2 = 1;
		p3 = 1;
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		Match match = FootprintPattern.Match(p1);
		if (!match.Success || !int.TryParse(match.Groups.get_Item(1).Value, out var result) || !int.TryParse(match.Groups.get_Item(2).Value, out var result2) || (result2 <= 1 && result <= 1))
		{
			return false;
		}
		p2 = Mathf.Max(1, result2);
		p3 = Mathf.Max(1, result);
		return true;
	}

	public static bool IsLargeTileCandidate(Image p1)
	{
		int p2;
		int p3;
		if (p1 != null && p1.sprite != null)
		{
			return TryGetFootprint(p1.sprite.name, out p2, out p3);
		}
		return false;
	}

	public static bool TryGetRegularTileCoordinates(string p1, out int p2, out int p3)
	{
		p2 = -1;
		p3 = -1;
		if (string.IsNullOrEmpty(p1) || !p1.StartsWith("Tile_R", StringComparison.Ordinal))
		{
			return false;
		}
		int num = p1.IndexOf("_C", "Tile_R".Length, StringComparison.Ordinal);
		if (num < 0)
		{
			return false;
		}
		int num2 = p1.IndexOf('_', num + 2);
		if (num2 < 0)
		{
			num2 = p1.Length;
		}
		string s = p1.Substring("Tile_R".Length, num - "Tile_R".Length);
		string s2 = p1.Substring(num + 2, num2 - num - 2);
		if (int.TryParse(s, out p2))
		{
			return int.TryParse(s2, out p3);
		}
		return false;
	}

	public static Vector2 CalculateGridPosition(float p1, float p2, float p3, float p4)
	{
		return new Vector2((p2 - p1) * p3, (0f - (p2 + p1)) * p4);
	}

	public static Vector2 GetGridOriginOffset(RectTransform p1, float p2, float p3)
	{
		if (p1 == null)
		{
			return Vector2.zero;
		}
		for (int i = 0; i < p1.childCount; i++)
		{
			RectTransform rectTransform = p1.GetChild(i) as RectTransform;
			if (!(rectTransform == null) && TryGetRegularTileCoordinates(rectTransform.name, out var p4, out var p5))
			{
				return rectTransform.anchoredPosition - CalculateGridPosition(p4, p5, p2, p3);
			}
		}
		return Vector2.zero;
	}

	public static Vector2 CalculateLargeTilePosition(RectTransform p1, int p2, int p3, int p4, int p5, float p6, float p7)
	{
		float p8 = (float)p2 + (float)(Mathf.Max(1, p4) - 1) * 0.5f;
		float p9 = (float)p3 + (float)(Mathf.Max(1, p5) - 1) * 0.5f;
		return GetGridOriginOffset(p1, p6, p7) + CalculateGridPosition(p8, p9, p6, p7);
	}

	public static void FindNearestAnchor(RectTransform p1, Vector2 p2, int p3, int p4, int p5, int p6, float p7, float p8, out int p9, out int p10)
	{
		p9 = 0;
		p10 = 0;
		float num = float.PositiveInfinity;
		int num2 = Mathf.Max(0, p3 - Mathf.Max(1, p5));
		int num3 = Mathf.Max(0, p4 - Mathf.Max(1, p6));
		for (int i = 0; i <= num2; i++)
		{
			for (int j = 0; j <= num3; j++)
			{
				float sqrMagnitude = (CalculateLargeTilePosition(p1, i, j, p5, p6, p7, p8) - p2).sqrMagnitude;
				if (!(sqrMagnitude >= num))
				{
					num = sqrMagnitude;
					p9 = i;
					p10 = j;
				}
			}
		}
	}

	public static TaiWuMapLargeTile Adopt(Image p1, RectTransform p2, int p3, int p4, float p5, float p6, bool p7)
	{
		if (p1 == null || p2 == null || !IsLargeTileCandidate(p1))
		{
			return null;
		}
		RectTransform rectTransform = p1.rectTransform;
		Vector3 position = rectTransform.position;
		rectTransform.SetParent(p2, worldPositionStays: true);
		rectTransform.position = position;
		TaiWuMapLargeTile taiWuMapLargeTile = p1.GetComponent<TaiWuMapLargeTile>();
		if (taiWuMapLargeTile == null)
		{
			taiWuMapLargeTile = p1.gameObject.AddComponent<TaiWuMapLargeTile>();
		}
		TryGetFootprint(p1.sprite.name, out var p8, out var p9);
		int p10 = taiWuMapLargeTile.AnchorRow;
		int p11 = taiWuMapLargeTile.AnchorColumn;
		Vector2 anchoredPosition = rectTransform.anchoredPosition;
		if (p7)
		{
			FindNearestAnchor(p2, rectTransform.anchoredPosition, p3, p4, p8, p9, p5, p6, out p10, out p11);
		}
		taiWuMapLargeTile.Configure(p10, p11, p8, p9, taiWuMapLargeTile.SiblingOffset, taiWuMapLargeTile.ReserveCoveredCells);
		taiWuMapLargeTile.PositionOffset = (p7 ? Vector2.zero : (anchoredPosition - CalculateLargeTilePosition(p2, p10, p11, p8, p9, p5, p6)));
		ApplyLayout(taiWuMapLargeTile, p2, p3, p4, p5, p6);
		return taiWuMapLargeTile;
	}

	public static Vector2 GetCurrentPositionOffset(TaiWuMapLargeTile p1, RectTransform p2, float p3, float p4)
	{
		if (p1 == null || p2 == null || p1.RectTransform == null)
		{
			return Vector2.zero;
		}
		Vector2 vector = CalculateLargeTilePosition(p2, p1.AnchorRow, p1.AnchorColumn, p1.FootprintRows, p1.FootprintColumns, p3, p4);
		return p1.RectTransform.anchoredPosition - vector;
	}

	public static void CapturePositionOffset(TaiWuMapLargeTile p1, RectTransform p2, float p3, float p4)
	{
		if (!(p1 == null) && !(p2 == null))
		{
			p1.PositionOffset = GetCurrentPositionOffset(p1, p2, p3, p4);
		}
	}

	public static void CapturePositionOffsets(RectTransform p1, float p2, float p3)
	{
		if (p1 == null)
		{
			return;
		}
		for (int i = 0; i < p1.childCount; i++)
		{
			TaiWuMapLargeTile component = p1.GetChild(i).GetComponent<TaiWuMapLargeTile>();
			if (component != null)
			{
				CapturePositionOffset(component, p1, p2, p3);
			}
		}
	}

	public static void ApplyLayout(TaiWuMapLargeTile p1, RectTransform p2, int p3, int p4, float p5, float p6)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		Image tileImage = p1.TileImage;
		RectTransform rectTransform = p1.RectTransform;
		if (!(tileImage == null) && !(tileImage.sprite == null) && !(rectTransform == null))
		{
			p1.FootprintRows = Mathf.Clamp(p1.FootprintRows, 1, Mathf.Max(1, p3));
			p1.FootprintColumns = Mathf.Clamp(p1.FootprintColumns, 1, Mathf.Max(1, p4));
			p1.AnchorRow = Mathf.Clamp(p1.AnchorRow, 0, Mathf.Max(0, p3 - p1.FootprintRows));
			p1.AnchorColumn = Mathf.Clamp(p1.AnchorColumn, 0, Mathf.Max(0, p4 - p1.FootprintColumns));
			if (rectTransform.parent != p2)
			{
				rectTransform.SetParent(p2, worldPositionStays: false);
			}
			Vector2 anchorMax = (rectTransform.anchorMin = FindRegularTileAnchor(p2));
			rectTransform.anchorMax = anchorMax;
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.anchoredPosition = CalculateLargeTilePosition(p2, p1.AnchorRow, p1.AnchorColumn, p1.FootprintRows, p1.FootprintColumns, p5, p6) + p1.PositionOffset;
			rectTransform.sizeDelta = new Vector2(tileImage.sprite.rect.width, tileImage.sprite.rect.height);
			rectTransform.localScale = Vector3.one;
			rectTransform.localRotation = Quaternion.identity;
			tileImage.type = Image.Type.Simple;
			tileImage.preserveAspect = false;
			tileImage.raycastTarget = false;
			p1.gameObject.name = string.Format("{0}{1:D2}_C{2:D2}_{3}X{4}_{5}", "Large_R", p1.AnchorRow, p1.AnchorColumn, p1.FootprintColumns, p1.FootprintRows, tileImage.sprite.name);
		}
	}

	public static void RefreshAndSort(RectTransform p1, int p2, int p3, float p4, float p5)
	{
		if (p1 == null)
		{
			return;
		}
		TaiWuMapLargeTile[] componentsInChildren = p1.GetComponentsInChildren<TaiWuMapLargeTile>(includeInactive: true);
		foreach (TaiWuMapLargeTile taiWuMapLargeTile in componentsInChildren)
		{
			if (!(taiWuMapLargeTile.transform.parent != p1))
			{
				ApplyLayout(taiWuMapLargeTile, p1, p2, p3, p4, p5);
			}
		}
		SortChildren(p1);
	}

	public static void SortChildren(RectTransform p1)
	{
		if (p1 == null)
		{
			return;
		}
		Dictionary<RectTransform, Vector3> dictionary = new Dictionary<RectTransform, Vector3>();
		List<SortEntry> list = new List<SortEntry>();
		for (int i = 0; i < p1.childCount; i++)
		{
			Transform child = p1.GetChild(i);
			RectTransform rectTransform = child as RectTransform;
			if (rectTransform != null)
			{
				dictionary.set_Item(rectTransform, rectTransform.anchoredPosition3D);
			}
			TaiWuMapLargeTile component = child.GetComponent<TaiWuMapLargeTile>();
			int p2;
			int p3;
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
			else if (TryGetRegularTileCoordinates(child.name, out p2, out p3))
			{
				TaiWuMapTileLayerOffset component2 = child.GetComponent<TaiWuMapTileLayerOffset>();
				list.Add(new SortEntry
				{
					transform = child,
					depth = p2 + p3,
					column = p3,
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
				int siblingIndex = Mathf.Clamp(sortEntry.transform.GetSiblingIndex() + sortEntry.siblingOffset, 0, p1.childCount - 1);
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

	private static Vector2 FindRegularTileAnchor(RectTransform p1)
	{
		for (int i = 0; i < p1.childCount; i++)
		{
			RectTransform rectTransform = p1.GetChild(i) as RectTransform;
			if (rectTransform != null && TryGetRegularTileCoordinates(rectTransform.name, out var _, out var _))
			{
				return rectTransform.anchorMin;
			}
		}
		return p1.pivot;
	}
}
