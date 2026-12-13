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

	public void InitDragEvent(Action<int, Vector2> _1, Action<Vector2> _1, Action<Vector2> _1)
	{
		EventOnDragBegin = _1;
		EventOnDraging = _1;
		EventOnDragEnd = _1;
	}

	public void SetPosIndex(int _1)
	{
		m_pos = _1;
	}

	public void ShowDummy(bool _1, SectionShow _1)
	{
		m_place.SetActiveSafely(_1);
		if (_1)
		{
			ConfigDataUnrealSeaXiYouItem configDataUnrealSeaXiYouItem = ConfigDataLoader.Instance.GetConfigDataUnrealSeaXiYouItem(_1.ItemId);
			m_place.SetToUIStateExtra((configDataUnrealSeaXiYouItem.ItemType == UnrealSeaXiYouItemType.UnrealSeaXiYouItemType_Char) ? "Figure" : "Thing", true);
		}
	}

	public void ShowPlaceState(UnrealSeaXiYouItemType _1)
	{
		m_place.SetToUIStateExtra((_1 == UnrealSeaXiYouItemType.UnrealSeaXiYouItemType_Char) ? "Renloop" : "Wuloop", true);
	}

	public void EnableUpdate(bool _1)
	{
		m_isDisableUpdate = _1;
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

	public void OnPointerDown(PointerEventData _1)
	{
		if (m_pointerId == int.MaxValue)
		{
			m_pointerId = _1.pointerId;
			m_isPointDown = true;
			m_isCheckDragState = true;
			m_pointDownPos = _1.position;
		}
	}

	public void OnPointerUp(PointerEventData _1)
	{
		if (m_pointerId == _1.pointerId)
		{
			m_isPointDown = false;
			OnDragEnd(_1.position);
			m_pointerId = int.MaxValue;
		}
	}

	private void OnDragEnd(Vector3 _1)
	{
		if (EventOnDragEnd != null)
		{
			EventOnDragEnd(_1);
		}
	}

	private void OnDragBegin(Vector3 _1)
	{
		if (EventOnDragBegin != null)
		{
			EventOnDragBegin(m_pos, _1);
		}
	}

	private void OnDrag(Vector3 _1)
	{
		if (EventOnDraging != null)
		{
			EventOnDraging(_1);
		}
	}

	public static Vector3 GetCurrentTouchPosition()
	{
		if (Input.touchCount >= 1)
		{
			return Input.GetTouch(0).position;
		}
		return Vector3.zero;
	}
}
