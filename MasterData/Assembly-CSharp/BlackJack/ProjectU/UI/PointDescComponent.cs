using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PointDescComponent : UIControllerBase, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
	private GameObject m_checkBoundaryGo;

	private GameObject m_draggingGo;

	private bool m_isDragging;

	private GameObject emptyImageGo;

	private GameObject m_downGo;

	private GameObject m_enterGo;

	public bool IsNeedExcuteEvent { get; set; }

	public event Action EventOnClose;

	public void SetGameObject(GameObject _1, bool _1, GameObject _1 = null, GameObject _1 = null)
	{
		if (_1 == null)
		{
			_1 = _1;
		}
		IsNeedExcuteEvent = _1;
		for (int i = 0; i < _1.transform.childCount; i++)
		{
			Transform child = _1.transform.GetChild(i);
			if (child.name == "ReturnBgImage" && child.GetComponent<EmptyImage>() != null)
			{
				return;
			}
		}
		emptyImageGo = new GameObject();
		emptyImageGo.AddComponent<CanvasRenderer>();
		emptyImageGo.AddComponent<EmptyImage>();
		emptyImageGo.GetComponent<RectTransform>().sizeDelta = new Vector2(10000f, 10000f);
		emptyImageGo.name = "ReturnBgImage";
		emptyImageGo.transform.SetParent(_1.transform, worldPositionStays: false);
		emptyImageGo.transform.SetAsFirstSibling();
		if (_1 != null)
		{
			m_checkBoundaryGo = _1;
		}
		else
		{
			m_checkBoundaryGo = _1;
		}
	}

	public void ShowReturnBgImage(bool _1)
	{
		if (emptyImageGo != null)
		{
			emptyImageGo.SetActive(_1);
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (!CheckPositionBoundary(_1) && !m_isDragging)
		{
			if (EventOnClose != null)
			{
				EventOnClose();
			}
			PassEvent(_1, ExecuteEvents.pointerClickHandler);
		}
	}

	public void OnPointerDown(PointerEventData _1)
	{
		if (!CheckPositionBoundary(_1) && !m_isDragging)
		{
			PassEvent(_1, ExecuteEvents.pointerEnterHandler);
			PassEvent(_1, ExecuteEvents.pointerDownHandler);
		}
	}

	public virtual void OnPointerUp(PointerEventData _1)
	{
		if (!CheckPositionBoundary(_1) && !m_isDragging)
		{
			PassEvent(_1, ExecuteEvents.pointerUpHandler);
		}
		PassEvent(_1, ExecuteEvents.pointerExitHandler);
	}

	public void OnBeginDrag(PointerEventData _1)
	{
		PassEvent(_1, ExecuteEvents.beginDragHandler);
	}

	public void OnEndDrag(PointerEventData _1)
	{
		PassEvent(_1, ExecuteEvents.endDragHandler);
	}

	public void OnDrag(PointerEventData _1)
	{
		if (m_isDragging)
		{
			PassEvent(_1, ExecuteEvents.dragHandler);
		}
	}

	private bool CheckPositionBoundary(PointerEventData _1)
	{
		if (m_checkBoundaryGo == null)
		{
			return true;
		}
		return RectTransformUtility.RectangleContainsScreenPoint(m_checkBoundaryGo.GetComponent<RectTransform>(), _1.position, gameObject.GetComponentInParent<Camera>());
	}

	public void PassEvent<T>(PointerEventData _1, ExecuteEvents.EventFunction<T> _1) where T : IEventSystemHandler
	{
		if (!IsNeedExcuteEvent)
		{
			return;
		}
		List<RaycastResult> list = new List<RaycastResult>();
		if (EventSystem.current == null)
		{
			return;
		}
		EventSystem.current.RaycastAll(_1, list);
		GameObject gameObject = _1.pointerCurrentRaycast.gameObject;
		GameObject gameObject2 = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (gameObject != list.get_Item(i).gameObject)
			{
				if (!list.get_Item(i).gameObject.transform.IsChildOf(base.gameObject.transform))
				{
					if (typeof(T) == typeof(IBeginDragHandler))
					{
						m_draggingGo = list.get_Item(i).gameObject;
						gameObject2 = m_draggingGo;
						m_isDragging = m_draggingGo.GetComponentInParent<ScrollRect>() != null;
					}
					else if (typeof(T) == typeof(IDragHandler))
					{
						gameObject2 = m_draggingGo;
					}
					else if (typeof(T) == typeof(IEndDragHandler))
					{
						m_isDragging = false;
						gameObject2 = m_draggingGo;
						m_draggingGo = null;
					}
					else if (typeof(T) == typeof(IPointerDownHandler))
					{
						m_downGo = list.get_Item(i).gameObject;
						gameObject2 = m_downGo;
					}
					else if (typeof(T) == typeof(IPointerEnterHandler))
					{
						m_enterGo = list.get_Item(i).gameObject;
						gameObject2 = m_enterGo;
					}
					else
					{
						gameObject2 = list.get_Item(i).gameObject;
					}
					ExecuteEvents.ExecuteHierarchy(gameObject2, _1, _1);
					break;
				}
			}
			else if (gameObject != m_downGo)
			{
				if (typeof(T) == typeof(IPointerUpHandler))
				{
					ExecuteEvents.ExecuteHierarchy(m_downGo, _1, _1);
					break;
				}
				if (typeof(T) == typeof(IPointerExitHandler))
				{
					ExecuteEvents.ExecuteHierarchy(m_enterGo, _1, _1);
					break;
				}
			}
			else if (gameObject != m_enterGo && typeof(T) == typeof(IPointerExitHandler))
			{
				ExecuteEvents.ExecuteHierarchy(m_enterGo, _1, _1);
				break;
			}
		}
		if (list.Count == 0)
		{
			if (typeof(T) == typeof(IEndDragHandler))
			{
				m_isDragging = false;
				gameObject2 = m_draggingGo;
				m_draggingGo = null;
			}
			else if (typeof(T) == typeof(IPointerUpHandler) || typeof(T) == typeof(IPointerClickHandler))
			{
				gameObject2 = m_downGo;
				m_downGo = null;
			}
			else if (typeof(T) == typeof(IPointerExitHandler))
			{
				gameObject2 = m_enterGo;
				m_enterGo = null;
			}
			if (gameObject2 != null)
			{
				ExecuteEvents.ExecuteHierarchy(gameObject2, _1, _1);
			}
		}
	}
}
