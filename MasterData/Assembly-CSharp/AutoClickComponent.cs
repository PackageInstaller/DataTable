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

	protected static RaycastResult FindFirstRaycast(List<RaycastResult> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (!(_1.get_Item(i).gameObject == null))
			{
				return _1.get_Item(i);
			}
		}
		return default;
	}

	public static void Click(GameObject _1, PointerEventData _1)
	{
		if (_1 == null)
		{
			return;
		}
		bool _2 = false;
		bool _3 = false;
		bool _4 = false;
		bool _5 = false;
		Transform parent = _1.transform;
		while (parent != null)
		{
			HandleEvent(ref _2, parent, _1, (IPointerEnterHandler pointerEnterHandler, PointerEventData eventData) =>
			{
				pointerEnterHandler.OnPointerEnter(eventData);
			});
			HandleEvent(ref _3, parent, _1, (IPointerDownHandler pointerDownHandler, PointerEventData eventData) =>
			{
				pointerDownHandler.OnPointerDown(eventData);
			});
			HandleEvent(ref _4, parent, _1, (IPointerUpHandler pointerUpHandler, PointerEventData eventData) =>
			{
				pointerUpHandler.OnPointerUp(eventData);
			});
			HandleEvent(ref _5, parent, _1, (IPointerClickHandler pointerClickHandler, PointerEventData eventData) =>
			{
				pointerClickHandler.OnPointerClick(eventData);
			});
			parent = parent.parent;
		}
	}

	private static void HandleEvent<T>(ref bool _1, Transform _1, PointerEventData _1, Action<T, PointerEventData> _1) where T : IEventSystemHandler
	{
		if (!_1)
		{
			T componentInParent = _1.GetComponentInParent<T>();
			if (componentInParent != null)
			{
				_1 = true;
				_1(componentInParent, _1);
			}
		}
	}
}
