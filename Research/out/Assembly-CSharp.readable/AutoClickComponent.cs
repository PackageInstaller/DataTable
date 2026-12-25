using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AutoClickComponent : MonoBehaviour
{
	public bool isStart;

	public float delayTime;

	private float tempTimestamp;

	private GraphicRaycaster m_raycaster;

	private static List<RaycastResult> m_RaycastResultCache = new List<RaycastResult>();

	private void LateUpdate()
	{
		if ((double)Mathf.Abs(delayTime) < 1E-05)
		{
			TryClick();
		}
		else if (Time.realtimeSinceStartup - tempTimestamp > delayTime)
		{
			tempTimestamp = Time.realtimeSinceStartup;
			TryClick();
		}
	}

	private void TryClick()
	{
		if (isStart && EventSystem.current != null)
		{
			Vector2 position = RectTransformUtility.WorldToScreenPoint(SceneManager.Instance.m_uiSceneGroup1Camera, transform.position);
			PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
			pointerEventData.Reset();
			pointerEventData.position = position;
			pointerEventData.delta = Vector2.zero;
			EventSystem.current.RaycastAll(pointerEventData, m_RaycastResultCache);
			RaycastResult raycastResult = FindFirstRaycast(m_RaycastResultCache);
			m_RaycastResultCache.Clear();
			Click(raycastResult.gameObject, pointerEventData);
		}
	}

	protected static RaycastResult FindFirstRaycast(List<RaycastResult> p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (!(p1.get_Item(i).gameObject == null))
			{
				return p1.get_Item(i);
			}
		}
		return default;
	}

	public static void Click(GameObject p1, PointerEventData p2)
	{
		if (p1 == null)
		{
			return;
		}
		bool p3 = false;
		bool p4 = false;
		bool p5 = false;
		bool p6 = false;
		Transform parent = p1.transform;
		while (parent != null)
		{
			HandleEvent(ref p3, parent, p2, (IPointerEnterHandler pointerEnterHandler, PointerEventData eventData) =>
			{
				pointerEnterHandler.OnPointerEnter(eventData);
			});
			HandleEvent(ref p4, parent, p2, (IPointerDownHandler pointerDownHandler, PointerEventData eventData) =>
			{
				pointerDownHandler.OnPointerDown(eventData);
			});
			HandleEvent(ref p5, parent, p2, (IPointerUpHandler pointerUpHandler, PointerEventData eventData) =>
			{
				pointerUpHandler.OnPointerUp(eventData);
			});
			HandleEvent(ref p6, parent, p2, (IPointerClickHandler pointerClickHandler, PointerEventData eventData) =>
			{
				pointerClickHandler.OnPointerClick(eventData);
			});
			parent = parent.parent;
		}
	}

	private static void HandleEvent<T>(ref bool p1, Transform p2, PointerEventData p3, Action<T, PointerEventData> p4) where T : IEventSystemHandler
	{
		if (!p1)
		{
			T componentInParent = p2.GetComponentInParent<T>();
			if (componentInParent != null)
			{
				p1 = true;
				p4(componentInParent, p3);
			}
		}
	}
}
