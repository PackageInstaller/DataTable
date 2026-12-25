using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class XiYouDummyUIItemController : UIControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public Action<int, Vector2> EventOnDragBegin;

	public Action<Vector2> EventOnDraging;

	public Action<Vector2> EventOnDragEnd;

	private RectTransform m_parentTransform;

	private Camera m_canvasCamera;

	private bool m_isPointDown;

	private Vector3 m_pointDownPos;

	private bool m_isCheckDragState;

	private int m_pointerId = int.MaxValue;

	private bool m_isDrag4Formation;

	private bool m_isDisableUpdate;

	public int m_pos;

	[AutoBind("./Place", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_place;

	public void InitDragEvent(Action<int, Vector2> p1, Action<Vector2> p2, Action<Vector2> p3)
	{
		EventOnDragBegin = p1;
		EventOnDraging = p2;
		EventOnDragEnd = p3;
	}

	public void SetPosIndex(int p1)
	{
		m_pos = p1;
	}

	public void ShowDummy(bool p1, SectionShow p2)
	{
		m_place.SetActiveSafely(p1);
		if (p1)
		{
			ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(p2.ItemId);
			m_place.SetToUIStateExtra((configDataUnrealSeaXiYouItem.ItemType == UnrealSeaXiYouItemType.UnrealSeaXiYouItemType_Char) ? "Figure" : "Thing", p2: true);
		}
	}

	public void ShowPlaceState(UnrealSeaXiYouItemType p1)
	{
		m_place.SetToUIStateExtra((p1 == UnrealSeaXiYouItemType.UnrealSeaXiYouItemType_Char) ? "Renloop" : "Wuloop", p2: true);
	}

	public void EnableUpdate(bool p1)
	{
		m_isDisableUpdate = p1;
	}

	protected void Update()
	{
		if (!m_isDisableUpdate)
		{
			return;
		}
		if (m_isCheckDragState && m_isPointDown)
		{
			Vector3 vector = GetCurrentTouchPosition() - m_pointDownPos;
			if ((double)vector.magnitude >= (double)Screen.width * 0.01 * 0.8)
			{
				if (Mathf.Abs(Mathf.Atan2(vector.y, Mathf.Abs(vector.x)) * 57.29578f) > 20f)
				{
					OnDragBegin(GetCurrentTouchPosition());
					m_isDrag4Formation = true;
				}
				else if (EventSystem.current != null)
				{
					EventSystem.current.pixelDragThreshold = 5;
				}
				m_isCheckDragState = false;
			}
		}
		if (m_isDrag4Formation)
		{
			OnDrag(CommonUtility.GetTouchPosition());
		}
	}

	public void OnPointerDown(PointerEventData p1)
	{
		if (m_pointerId == int.MaxValue)
		{
			m_pointerId = p1.pointerId;
			m_isPointDown = true;
			m_isCheckDragState = true;
			m_pointDownPos = p1.position;
		}
	}

	public void OnPointerUp(PointerEventData p1)
	{
		if (m_pointerId == p1.pointerId)
		{
			m_isPointDown = false;
			OnDragEnd(p1.position);
			m_pointerId = int.MaxValue;
		}
	}

	private void OnDragEnd(Vector3 p1)
	{
		if (EventOnDragEnd != null)
		{
			EventOnDragEnd(p1);
		}
	}

	private void OnDragBegin(Vector3 p1)
	{
		if (EventOnDragBegin != null)
		{
			EventOnDragBegin(m_pos, p1);
		}
	}

	private void OnDrag(Vector3 p1)
	{
		if (EventOnDraging != null)
		{
			EventOnDraging(p1);
		}
	}

	public static Vector3 GetCurrentTouchPosition()
	{
		return Input.mousePosition;
	}
}
