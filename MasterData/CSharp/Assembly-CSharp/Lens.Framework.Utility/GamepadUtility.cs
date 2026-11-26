using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.Utility;

public static class GamepadUtility
{
	private static PointerEventData s_LeftPointerEventData = null;

	private static List<RaycastResult> s_ClickRaycastResults = new List<RaycastResult>();

	private static Rect s_TargetRect = default;

	private static Rect s_ViewportRect = default;

	private static Vector3[] s_TargetCorners = new Vector3[4];

	private static Vector3[] s_ViewportCorners = new Vector3[4];

	public static void SimulateClick(Vector2 pos)
	{
		EventSystem current = EventSystem.current;
		if ((bool)current)
		{
			if (s_LeftPointerEventData == null)
			{
				s_LeftPointerEventData = new PointerEventData(current)
				{
					position = pos,
					button = PointerEventData.InputButton.Left
				};
			}
			else
			{
				s_LeftPointerEventData.button = PointerEventData.InputButton.Left;
				s_LeftPointerEventData.position = pos;
			}
			s_ClickRaycastResults.Clear();
			current.RaycastAll(s_LeftPointerEventData, s_ClickRaycastResults);
			if (s_ClickRaycastResults.Count != 0)
			{
				GameObject gameObject = s_ClickRaycastResults.get_Item(0).gameObject;
				ExecuteEvents.Execute(gameObject, s_LeftPointerEventData, ExecuteEvents.pointerDownHandler);
				ExecuteEvents.Execute(gameObject, s_LeftPointerEventData, ExecuteEvents.pointerUpHandler);
				ExecuteEvents.Execute(gameObject, s_LeftPointerEventData, ExecuteEvents.pointerClickHandler);
			}
		}
	}

	public static GameObject GetUIGameObjectAtPoint(Vector2 point, GameObject container = null)
	{
		EventSystem current = EventSystem.current;
		if (!current)
		{
			return null;
		}
		if (s_LeftPointerEventData == null)
		{
			s_LeftPointerEventData = new PointerEventData(current)
			{
				position = point,
				button = PointerEventData.InputButton.Left
			};
		}
		else
		{
			s_LeftPointerEventData.button = PointerEventData.InputButton.Left;
			s_LeftPointerEventData.position = point;
		}
		s_ClickRaycastResults.Clear();
		if (container == null || !container.GetComponent<GraphicRaycaster>())
		{
			current.RaycastAll(s_LeftPointerEventData, s_ClickRaycastResults);
		}
		else
		{
			container.GetComponent<GraphicRaycaster>().Raycast(s_LeftPointerEventData, s_ClickRaycastResults);
		}
		if (s_ClickRaycastResults.Count <= 0)
		{
			return null;
		}
		return s_ClickRaycastResults.get_Item(0).gameObject;
	}

	public static GameObject GetCurrentSelectedGameObject()
	{
		if ((bool)EventSystem.current)
		{
			return EventSystem.current.currentSelectedGameObject;
		}
		return null;
	}

	public static RectVisibleEdges GetVisibleInViewport(this RectTransform target, RectTransform viewport)
	{
		if (target == null || viewport == null)
		{
			return RectVisibleEdges.None;
		}
		target.GetWorldCorners(s_TargetCorners);
		viewport.GetWorldCorners(s_ViewportCorners);
		float x = s_TargetCorners[0].x;
		float y = s_TargetCorners[0].y;
		float x2 = s_TargetCorners[2].x;
		float y2 = s_TargetCorners[2].y;
		float x3 = s_ViewportCorners[0].x;
		float y3 = s_ViewportCorners[0].y;
		float x4 = s_ViewportCorners[2].x;
		float y4 = s_ViewportCorners[2].y;
		RectVisibleEdges rectVisibleEdges = RectVisibleEdges.None;
		if (x >= x3 && x <= x4)
		{
			rectVisibleEdges |= RectVisibleEdges.Left;
		}
		if (x2 >= x3 && x2 <= x4)
		{
			rectVisibleEdges |= RectVisibleEdges.Right;
		}
		if (y >= y3 && y <= y4)
		{
			rectVisibleEdges |= RectVisibleEdges.Bottom;
		}
		if (y2 >= y3 && y2 <= y4)
		{
			rectVisibleEdges |= RectVisibleEdges.Top;
		}
		return rectVisibleEdges;
	}

	public static bool IsEdgeVisibleInViewport(this RectTransform target, RectTransform viewport, RectVisibleEdges edge)
	{
		return (target.GetVisibleInViewport(viewport) & edge) == edge;
	}

	public static bool IsPartiallyVisibleInViewport(this RectTransform target, RectTransform viewport)
	{
		return target.GetVisibleInViewport(viewport) != RectVisibleEdges.None;
	}

	public static Vector2 GetEffectiveIndicatorSize(this LSelectable lSel)
	{
		if (lSel == null)
		{
			return Vector2.zero;
		}
		RectTransform rectTransform = lSel.transform as RectTransform;
		if (rectTransform == null)
		{
			return Vector2.zero;
		}
		Vector3 indicatorScale = lSel.IndicatorScale;
		float indicatorPadding = lSel.IndicatorPadding;
		float x = rectTransform.rect.width * indicatorScale.x + indicatorPadding * 2f;
		float y = rectTransform.rect.height * indicatorScale.y + indicatorPadding * 2f;
		return new Vector2(x, y);
	}

	public static RectVisibleEdges GetVisibleInViewport(this RectTransform target, RectTransform viewport, Vector2 effectiveSize)
	{
		if (target == null || viewport == null)
		{
			return RectVisibleEdges.None;
		}
		Vector3 position = target.position;
		Vector3 lossyScale = target.lossyScale;
		float num = effectiveSize.x * 0.5f * lossyScale.x;
		float num2 = effectiveSize.y * 0.5f * lossyScale.y;
		float num3 = position.x - num;
		float num4 = position.x + num;
		float num5 = position.y - num2;
		float num6 = position.y + num2;
		viewport.GetWorldCorners(s_ViewportCorners);
		float x = s_ViewportCorners[0].x;
		float y = s_ViewportCorners[0].y;
		float x2 = s_ViewportCorners[2].x;
		float y2 = s_ViewportCorners[2].y;
		RectVisibleEdges rectVisibleEdges = RectVisibleEdges.None;
		if (num3 >= x && num3 <= x2)
		{
			rectVisibleEdges |= RectVisibleEdges.Left;
		}
		if (num4 >= x && num4 <= x2)
		{
			rectVisibleEdges |= RectVisibleEdges.Right;
		}
		if (num5 >= y && num5 <= y2)
		{
			rectVisibleEdges |= RectVisibleEdges.Bottom;
		}
		if (num6 >= y && num6 <= y2)
		{
			rectVisibleEdges |= RectVisibleEdges.Top;
		}
		return rectVisibleEdges;
	}

	public static void InitBindingScript(this GameObject target, string runtimePageName)
	{
		UINavigationBinding component = target.GetComponent<UINavigationBinding>();
		if ((bool)component)
		{
			component.runtimePageName = runtimePageName;
			component.OnModuleCreated();
		}
		UIInputActionBinding component2 = target.GetComponent<UIInputActionBinding>();
		if ((bool)component2)
		{
			component2.runtimePageName = runtimePageName;
			component2.OnModuleCreated();
		}
	}

	public static void ClearBindingScript(this GameObject target)
	{
		UINavigationBinding component = target.GetComponent<UINavigationBinding>();
		if ((bool)component)
		{
			component.OnModuleDestroyed();
		}
		UIInputActionBinding component2 = target.GetComponent<UIInputActionBinding>();
		if ((bool)component2)
		{
			component2.OnModuleDestroyed();
		}
	}

	public static bool CheckShowGamepadHud()
	{
		EWorldType worldType = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId).WorldType;
		bool flag = worldType == EWorldType.Home || worldType == EWorldType.HomeBase || worldType == EWorldType.HomeDorm || worldType == EWorldType.HomeStory;
		if (InputManager.IsEnableGamePad)
		{
			return !flag;
		}
		return false;
	}
}
