using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(LImage))]
public class LGuideVirtualButton : LSelectable, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, ISubmitHandler
{
	private struct GuidePointerPress
	{
		internal GameObject target;

		internal LGuideFxManager.GuideInputContext context;
	}

	private LImage m_lImage;

	private List<RaycastResult> m_results = new List<RaycastResult>();

	private Dictionary<int, GameObject> m_downRaycastGameObjectDic = new Dictionary<int, GameObject>();

	private LGuideFxManager.GuideInputContext m_GuideInputContext;

	private readonly Dictionary<int, GuidePointerPress> m_GuidePresses = new Dictionary<int, GuidePointerPress>();

	private readonly Dictionary<int, GuidePointerPress> m_GuideReleasedPresses = new Dictionary<int, GuidePointerPress>();

	public Action<PointerEventData> onPointerClick { get; set; }

	internal void SetGuideInputContext(LGuideFxManager.GuideInputContext context)
	{
		m_GuideInputContext = context;
		m_GuidePresses.Clear();
		m_GuideReleasedPresses.Clear();
		m_downRaycastGameObjectDic.Clear();
	}

	private LGuideFxManager.GuideInputContext GetGuideInputContext()
	{
		if (m_GuideInputContext == null)
		{
			LGuideFxManager componentInParent = GetComponentInParent<LGuideFxManager>();
			if (componentInParent != null)
			{
				m_GuideInputContext = componentInParent.InputContext;
			}
		}
		return m_GuideInputContext;
	}

	protected override void Awake()
	{
		base.Awake();
		m_lImage = transform.GetComponent<LImage>();
		m_lImage.cullNoneSprite = true;
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		if (GetGuideInputContext() != null)
		{
			PassEvent(eventData, ExecuteEvents.pointerDownHandler);
			return;
		}
		base.OnPointerDown(eventData);
		PassEvent(eventData, ExecuteEvents.pointerDownHandler);
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		LGuideFxManager.GuideInputContext guideInputContext = GetGuideInputContext();
		if (guideInputContext != null)
		{
			PassGuideEvent(eventData, ExecuteEvents.pointerUpHandler, guideInputContext);
			return;
		}
		base.OnPointerUp(eventData);
		if (m_downRaycastGameObjectDic.TryGetValue(eventData.pointerId, out var value))
		{
			ExecuteEvents.Execute(value, eventData, ExecuteEvents.pointerUpHandler);
			m_downRaycastGameObjectDic.Remove(eventData.pointerId);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (GetGuideInputContext() != null)
		{
			if (onPointerClick != null)
			{
				PassEvent(eventData, ExecuteEvents.pointerClickHandler);
			}
		}
		else if (onPointerClick != null)
		{
			onPointerClick?.Invoke(eventData);
			onPointerClick = null;
			PassEvent(eventData, ExecuteEvents.pointerClickHandler);
		}
	}

	public void OnSubmit(BaseEventData eventData)
	{
		if (GetGuideInputContext() != null)
		{
			if (onPointerClick != null)
			{
				PassEvent(eventData, ExecuteEvents.submitHandler);
			}
		}
		else if (onPointerClick != null && PassEvent(eventData, ExecuteEvents.submitHandler))
		{
			onPointerClick?.Invoke(null);
			onPointerClick = null;
		}
	}

	public bool PassEvent<T>(BaseEventData data, ExecuteEvents.EventFunction<T> function) where T : IEventSystemHandler
	{
		LGuideFxManager.GuideInputContext guideInputContext = GetGuideInputContext();
		if (guideInputContext != null)
		{
			return PassGuideEvent(data, function, guideInputContext);
		}
		m_results.Clear();
		PointerEventData pointerEventData = data as PointerEventData;
		if (pointerEventData == null)
		{
			Vector2 position = RectTransformUtility.WorldToScreenPoint(m_lImage.canvas.worldCamera, data.selectedObject.transform.position);
			pointerEventData = new PointerEventData(EventSystem.current)
			{
				position = position
			};
		}
		EventSystem.current.RaycastAll(pointerEventData, m_results);
		GameObject gameObject = (pointerEventData.pointerCurrentRaycast.gameObject ? pointerEventData.pointerCurrentRaycast.gameObject : data.selectedObject);
		for (int i = 0; i < m_results.Count; i++)
		{
			GameObject gameObject2 = m_results.get_Item(i).gameObject;
			if (!(gameObject != gameObject2))
			{
				continue;
			}
			GameObject eventHandler = GetEventHandler<Selectable>(gameObject2);
			if ((bool)eventHandler)
			{
				ExecuteEvents.Execute(eventHandler, pointerEventData, function);
				if (function.GetType() == ExecuteEvents.pointerDownHandler.GetType())
				{
					m_downRaycastGameObjectDic.Add(pointerEventData.pointerId, eventHandler);
				}
				return true;
			}
		}
		return false;
	}

	private bool PassGuideEvent<T>(BaseEventData data, ExecuteEvents.EventFunction<T> function, LGuideFxManager.GuideInputContext context) where T : IEventSystemHandler
	{
		PointerEventData pointerEventData = data as PointerEventData;
		if (!context.IsLive || EventSystem.current == null)
		{
			if (pointerEventData != null && typeof(T) == typeof(IPointerUpHandler))
			{
				m_GuidePresses.Remove(pointerEventData.pointerId);
				m_GuideReleasedPresses.Remove(pointerEventData.pointerId);
			}
			return false;
		}
		if (pointerEventData == null)
		{
			GameObject gameObject = data?.selectedObject;
			if (gameObject == null || m_lImage == null || m_lImage.canvas == null)
			{
				return false;
			}
			pointerEventData = new PointerEventData(EventSystem.current)
			{
				position = RectTransformUtility.WorldToScreenPoint(m_lImage.canvas.worldCamera, gameObject.transform.position)
			};
		}
		if (typeof(T) == typeof(IPointerUpHandler))
		{
			if (!m_GuidePresses.TryGetValue(pointerEventData.pointerId, out var value))
			{
				return false;
			}
			m_GuidePresses.Remove(pointerEventData.pointerId);
			m_GuideReleasedPresses.Remove(pointerEventData.pointerId);
			if (value.context != context || !context.CanInput("UI/Click", value.target))
			{
				return false;
			}
			if (!this)
			{
				return false;
			}
			m_GuideReleasedPresses.set_Item(pointerEventData.pointerId, value);
			ExecuteEvents.Execute(value.target, pointerEventData, function);
			return true;
		}
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		GameObject gameObject2 = ((pointerEventData.pointerCurrentRaycast.gameObject != null) ? pointerEventData.pointerCurrentRaycast.gameObject : data?.selectedObject);
		bool flag = typeof(T) == typeof(ISubmitHandler);
		bool flag2 = typeof(T) == typeof(IPointerClickHandler);
		bool flag3 = typeof(T) == typeof(IPointerDownHandler);
		string action = (flag ? "UI/Submit" : "UI/Click");
		GuidePointerPress value2 = default;
		if (flag2)
		{
			if (!m_GuideReleasedPresses.TryGetValue(pointerEventData.pointerId, out value2))
			{
				return false;
			}
			m_GuideReleasedPresses.Remove(pointerEventData.pointerId);
			if (value2.context != context)
			{
				return false;
			}
		}
		foreach (RaycastResult item in list)
		{
			if (item.gameObject == gameObject2)
			{
				continue;
			}
			GameObject eventHandler = GetEventHandler<Selectable>(item.gameObject);
			if (eventHandler == null || eventHandler == base.gameObject)
			{
				continue;
			}
			if (flag2 && eventHandler != value2.target)
			{
				return false;
			}
			if (!context.CanInput(action, eventHandler))
			{
				return false;
			}
			if (!this)
			{
				return false;
			}
			Action<PointerEventData> completion = onPointerClick;
			if (flag | flag2)
			{
				PointerEventData completionData = (flag ? null : pointerEventData);
				context.CaptureCompletion(() =>
				{
					completion?.Invoke(completionData);
					return true;
				});
				if (!context.TryAccept(action, eventHandler))
				{
					return false;
				}
				if (!this)
				{
					return false;
				}
				onPointerClick = null;
			}
			if (flag3)
			{
				m_GuideReleasedPresses.Remove(pointerEventData.pointerId);
				m_GuidePresses.set_Item(pointerEventData.pointerId, new GuidePointerPress
				{
					target = eventHandler,
					context = context
				});
			}
			ExecuteEvents.Execute(eventHandler, pointerEventData, function);
			if (flag | flag2)
			{
				context.TryRunAcceptedCompletion(action, eventHandler);
			}
			return true;
		}
		return false;
	}

	private GameObject GetEventHandler<T>(GameObject root) where T : IEventSystemHandler
	{
		if (root == null)
		{
			return null;
		}
		Transform parent = root.transform;
		while (parent != null)
		{
			if (parent.GetComponent<Selectable>() != null)
			{
				return parent.gameObject;
			}
			parent = parent.parent;
		}
		return null;
	}
}
