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

	private RectTransform FindOrCreateGridCoordinateDebugRoot(TaiWuMapLoadedRuntime _1)
	{
		if (_1 == null || _1.GeneratedRoot == null)
		{
			return null;
		}
		RectTransform rectTransform = TaiWuUnrealSeaUIUtility.FindRectTransform(_1.GeneratedRoot, "GridCoordinateDebugRoot");
		if (rectTransform != null)
		{
			rectTransform.gameObject.SetActiveSafely(_1: false);
			return rectTransform;
		}
		GameObject gameObject = new GameObject("GridCoordinateDebugRoot", typeof(RectTransform));
		gameObject.layer = _1.GeneratedRoot.gameObject.layer;
		gameObject.transform.SetParent(_1.GeneratedRoot, worldPositionStays: false);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.one;
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		component.pivot = _1.GeneratedRoot.pivot;
		component.localRotation = Quaternion.identity;
		component.localScale = Vector3.one;
		component.gameObject.SetActiveSafely(_1: false);
		return component;
	}

	private void BuildGridCoordinateLabels(TaiWuMapLoadedRuntime _1)
	{
		if (_1 == null || _1.MapEditor == null || _1.DebugRoot == null)
		{
			return;
		}
		Font builtinResource = Resources.GetBuiltinResource<Font>("Arial.ttf");
		for (int i = 0; i < _1.MapEditor.Rows; i++)
		{
			for (int j = 0; j < _1.MapEditor.Columns; j++)
			{
				CreateGridCoordinateLabel(_1, builtinResource, j, i);
			}
		}
	}

	private void CreateGridCoordinateLabel(TaiWuMapLoadedRuntime _1, Font _1, int _1, int _1)
	{
		GameObject gameObject = new GameObject($"Grid_{_1}_{_1}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
		gameObject.layer = _1.DebugRoot.gameObject.layer;
		gameObject.transform.SetParent(_1.DebugRoot, worldPositionStays: false);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.anchorMin = _1.DebugRoot.pivot;
		component.anchorMax = _1.DebugRoot.pivot;
		component.pivot = new Vector2(0.5f, 0.5f);
		component.sizeDelta = new Vector2(80f, 32f);
		component.anchoredPosition = CalculateVisualCenterLocalInDebugRoot(_1, _1, _1);
		component.localRotation = Quaternion.identity;
		component.localScale = Vector3.one;
		Text component2 = gameObject.GetComponent<Text>();
		component2.font = _1;
		component2.text = $"{_1},{_1}";
		component2.fontSize = 20;
		component2.alignment = TextAnchor.MiddleCenter;
		component2.color = GridCoordinateLabelColor;
		component2.raycastTarget = false;
	}

	private Vector2 CalculateVisualCenterLocalInDebugRoot(TaiWuMapLoadedRuntime _1, int _1, int _1)
	{
		TaiWuMapGridComponent taiWuMapGridComponent = ((Owner != null) ? Owner.GetMapComponent<TaiWuMapGridComponent>() : null);
		if (taiWuMapGridComponent != null && taiWuMapGridComponent.TryGetGridLocalPosition(_1.MapId, _1, _1, _1.DebugRoot, out var _2))
		{
			return _2;
		}
		return Vector2.zero;
	}
}
