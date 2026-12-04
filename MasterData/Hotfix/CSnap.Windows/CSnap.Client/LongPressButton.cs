using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CSnap.Client;

public class LongPressButton : Button
{
	[SerializeField]
	public float _triggerPressTime = 0.5f;

	[SerializeField]
	public float _triggerDownTime = 0.2f;

	[SerializeField]
	private float _unableMove;

	private ButtonClickedEvent onLongPressEvent;

	private ButtonClickedEvent onExitLongPressEvent;

	private ButtonClickedEvent onCancelLongPressEvent;

	private ButtonClickedEvent onDownLongPressEvent;

	private ButtonClickedEvent onUpLongPressEvent;

	private bool isPress;

	private bool isTriggerDown;

	private bool isTriggerPress;

	private float curTime;

	private bool isClickUp;

	private Vector3 downPoint;

	public bool enablePointExit = true;

	public bool isClick = true;

	public ButtonClickedEvent OnLongPressEvent
	{
		get
		{
			return onLongPressEvent;
		}
		set
		{
			onLongPressEvent = value;
		}
	}

	public ButtonClickedEvent OnExitLongPressEvent
	{
		get
		{
			return onExitLongPressEvent;
		}
		set
		{
			onExitLongPressEvent = value;
		}
	}

	public ButtonClickedEvent OnCancelLongPressEvent
	{
		get
		{
			return onCancelLongPressEvent;
		}
		set
		{
			onCancelLongPressEvent = value;
		}
	}

	public ButtonClickedEvent OnDownLongPressEvent
	{
		get
		{
			return onDownLongPressEvent;
		}
		set
		{
			onDownLongPressEvent = value;
		}
	}

	public ButtonClickedEvent OnUpLongPressEvent
	{
		get
		{
			return onUpLongPressEvent;
		}
		set
		{
			onUpLongPressEvent = value;
		}
	}

	protected LongPressButton()
	{
		onLongPressEvent = new ButtonClickedEvent();
		onExitLongPressEvent = new ButtonClickedEvent();
		onCancelLongPressEvent = new ButtonClickedEvent();
		onDownLongPressEvent = new ButtonClickedEvent();
		onUpLongPressEvent = new ButtonClickedEvent();
	}

	private void Update()
	{
		CheckPress();
	}

	private void CheckPress()
	{
		float num = Vector3.Distance(Input.mousePosition, downPoint);
		if (isClick && isClickUp && curTime < _triggerPressTime && _unableMove >= 0f && num <= _unableMove)
		{
			onClick.Invoke();
			isClickUp = false;
		}
		else
		{
			if (!isPress)
			{
				return;
			}
			if ((isTriggerDown || isTriggerPress) && _unableMove > 0f && Vector3.Distance(Input.mousePosition, downPoint) > _unableMove)
			{
				if (onCancelLongPressEvent != null)
				{
					onCancelLongPressEvent.Invoke();
				}
				isPress = false;
				isTriggerDown = false;
				isTriggerPress = false;
			}
			if (isTriggerPress)
			{
				return;
			}
			if (curTime >= _triggerDownTime && !isTriggerDown)
			{
				if (_unableMove > 0f && Vector3.Distance(Input.mousePosition, downPoint) > _unableMove)
				{
					isPress = false;
					isTriggerDown = false;
					isTriggerPress = false;
					return;
				}
				isTriggerDown = true;
				if (onDownLongPressEvent != null && GetTouchCount() == 1)
				{
					onDownLongPressEvent.Invoke();
				}
			}
			if (curTime >= _triggerPressTime)
			{
				isTriggerPress = true;
				if (onLongPressEvent != null && (_unableMove == 0f || (_unableMove > 0f && Vector3.Distance(Input.mousePosition, downPoint) < _unableMove)))
				{
					OnLongPress();
				}
			}
			curTime += Time.deltaTime;
		}
	}

	private int GetTouchCount()
	{
		return Input.touchCount;
	}

	public virtual void OnLongPress()
	{
		onLongPressEvent.Invoke();
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		base.OnPointerDown(eventData);
		downPoint = Input.mousePosition;
		curTime = 0f;
		isPress = true;
		isTriggerDown = false;
		isTriggerPress = false;
		isClickUp = false;
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		base.OnPointerUp(eventData);
		if (isTriggerPress && onExitLongPressEvent != null)
		{
			onExitLongPressEvent.Invoke();
		}
		if (isTriggerPress)
		{
			if (onUpLongPressEvent != null)
			{
				onUpLongPressEvent.Invoke();
			}
		}
		else if (onCancelLongPressEvent != null)
		{
			onCancelLongPressEvent.Invoke();
		}
		isPress = false;
		isTriggerDown = false;
		isTriggerPress = false;
		isClickUp = true;
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		if (enablePointExit)
		{
			base.OnPointerExit(eventData);
			if (isTriggerPress && onExitLongPressEvent != null)
			{
				onExitLongPressEvent.Invoke();
			}
			isPress = false;
			isTriggerDown = false;
			isTriggerPress = false;
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		if (!isClick)
		{
			base.OnPointerClick(eventData);
		}
	}
}
