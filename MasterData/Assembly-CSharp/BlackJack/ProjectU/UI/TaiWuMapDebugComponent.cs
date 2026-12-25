using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TaiWuMapDebugComponent : TaiWuMapComponentBase
{
	private const float GridCoordinateLabelWidth = 80f;

	private const float GridCoordinateLabelHeight = 32f;

	private const int GridCoordinateLabelFontSize = 20;

	private static readonly Color GridCoordinateLabelColor = new Color(1f, 0.92f, 0.15f, 0.95f);

	private const string GridCoordinateDebugRootName = "GridCoordinateDebugRoot";

	public bool ToggleGridCoordinateLabels()
	{
		if (Owner == null || Owner.CurrentMapId <= 0)
		{
			return false;
		}
		TaiWuMapLoadedRuntime taiWuMapLoadedRuntime = Owner.GetMapComponent<TaiWuMapLoaderComponent>()?.GetLoadedRuntime(Owner.CurrentMapId);
		if (taiWuMapLoadedRuntime == null || taiWuMapLoadedRuntime.MapEditor == null)
		{
			return false;
		}
		if (taiWuMapLoadedRuntime.GeneratedRoot == null && !taiWuMapLoadedRuntime.MapEditor.TryGetGeneratedRoot(out taiWuMapLoadedRuntime.GeneratedRoot))
		{
			return false;
		}
		if (taiWuMapLoadedRuntime.GeneratedRoot == null)
		{
			return false;
		}
		if (taiWuMapLoadedRuntime.DebugRoot == null)
		{
			taiWuMapLoadedRuntime.DebugRoot = FindOrCreateGridCoordinateDebugRoot(taiWuMapLoadedRuntime);
		}
		if (taiWuMapLoadedRuntime.DebugRoot == null)
		{
			return false;
		}
		if (taiWuMapLoadedRuntime.DebugRoot.childCount == 0)
		{
			BuildGridCoordinateLabels(taiWuMapLoadedRuntime);
		}
		taiWuMapLoadedRuntime.DebugRoot.gameObject.SetActiveSafely(!taiWuMapLoadedRuntime.DebugRoot.gameObject.activeSelf);
		return true;
	}

	private RectTransform FindOrCreateGridCoordinateDebugRoot(TaiWuMapLoadedRuntime p1)
	{
		if (p1 == null || p1.GeneratedRoot == null)
		{
			return null;
		}
		RectTransform rectTransform = TaiWuUnrealSeaUIUtility.FindRectTransform(p1.GeneratedRoot, "GridCoordinateDebugRoot");
		if (rectTransform != null)
		{
			rectTransform.gameObject.SetActiveSafely(p2: false);
			return rectTransform;
		}
		GameObject gameObject = new GameObject("GridCoordinateDebugRoot", typeof(RectTransform));
		gameObject.layer = p1.GeneratedRoot.gameObject.layer;
		gameObject.transform.SetParent(p1.GeneratedRoot, worldPositionStays: false);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.one;
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		component.pivot = p1.GeneratedRoot.pivot;
		component.localRotation = Quaternion.identity;
		component.localScale = Vector3.one;
		component.gameObject.SetActiveSafely(p2: false);
		return component;
	}

	private void BuildGridCoordinateLabels(TaiWuMapLoadedRuntime p1)
	{
		if (p1 == null || p1.MapEditor == null || p1.DebugRoot == null)
		{
			return;
		}
		Font builtinResource = Resources.GetBuiltinResource<Font>("Arial.ttf");
		for (int i = 0; i < p1.MapEditor.Rows; i++)
		{
			for (int j = 0; j < p1.MapEditor.Columns; j++)
			{
				CreateGridCoordinateLabel(p1, builtinResource, j, i);
			}
		}
	}

	private void CreateGridCoordinateLabel(TaiWuMapLoadedRuntime p1, Font p2, int p3, int p4)
	{
		GameObject gameObject = new GameObject($"Grid_{p3}_{p4}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
		gameObject.layer = p1.DebugRoot.gameObject.layer;
		gameObject.transform.SetParent(p1.DebugRoot, worldPositionStays: false);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.anchorMin = p1.DebugRoot.pivot;
		component.anchorMax = p1.DebugRoot.pivot;
		component.pivot = new Vector2(0.5f, 0.5f);
		component.sizeDelta = new Vector2(80f, 32f);
		component.anchoredPosition = CalculateVisualCenterLocalInDebugRoot(p1, p3, p4);
		component.localRotation = Quaternion.identity;
		component.localScale = Vector3.one;
		Text component2 = gameObject.GetComponent<Text>();
		component2.font = p2;
		component2.text = $"{p3},{p4}";
		component2.fontSize = 20;
		component2.alignment = TextAnchor.MiddleCenter;
		component2.color = GridCoordinateLabelColor;
		component2.raycastTarget = false;
	}

	private Vector2 CalculateVisualCenterLocalInDebugRoot(TaiWuMapLoadedRuntime p1, int p2, int p3)
	{
		TaiWuMapGridComponent taiWuMapGridComponent = ((Owner != null) ? Owner.GetMapComponent<TaiWuMapGridComponent>() : null);
		if (taiWuMapGridComponent != null && taiWuMapGridComponent.TryGetGridLocalPosition(p1.MapId, p2, p3, p1.DebugRoot, out var p4))
		{
			return p4;
		}
		return Vector2.zero;
	}
}
