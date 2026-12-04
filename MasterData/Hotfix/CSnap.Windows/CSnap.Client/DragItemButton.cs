using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CSnap.Client;

public class DragItemButton : Button, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	protected UnityEvent<BaseEventData> onDragBegin;

	protected UnityEvent<BaseEventData> onDragEnd;

	protected UnityEvent onDragStop;

	[Header("拖动时生成的目标对象")]
	[SerializeField]
	protected Transform _targetTrans;

	[Header("拖动对象的父节点")]
	[SerializeField]
	public Transform _parentTrans;

	[SerializeField]
	protected Vector3 _targetTransScale = Vector3.one;

	[Header("是否隐藏原有对象")]
	[SerializeField]
	protected bool _hideTargetTrans;

	[SerializeField]
	protected float _dragDis;

	[SerializeField]
	protected bool _dontDestroyDragTrans;

	[SerializeField]
	protected bool _ignoreOffset;

	[Header("Drag事件触发的阈值方向，false:x轴,true:y轴")]
	[SerializeField]
	protected bool _isVertical;

	[Header("Drag事件触发的最小阈值")]
	[SerializeField]
	protected float _moveThresholds;

	[Header("Drag事件未满足触发阈值时事件的传递对象")]
	[SerializeField]
	protected ScrollRect _passThroughTarget;

	private bool ignorePassTarget;

	protected Transform dragTrans;

	protected bool isDraging;

	private Vector2 beginPos;

	private Vector3 offset;

	private float triggerDis;

	protected bool isTrigger;

	protected ButtonClickedEvent onPointerEnterEvent;

	protected ButtonClickedEvent onPointerExitEvent;

	public bool canDrag;

	private DragGrid _dragGrid;

	protected bool _isBegin;

	private readonly int SINGLE_TOUCH = 1;

	public UnityEvent<BaseEventData> OnDragBegin
	{
		get
		{
			return onDragBegin;
		}
		set
		{
			onDragBegin = value;
		}
	}

	public UnityEvent<BaseEventData> OnDragEnd
	{
		get
		{
			return onDragEnd;
		}
		set
		{
			onDragEnd = value;
		}
	}

	public UnityEvent OnDragStop
	{
		get
		{
			return onDragStop;
		}
		set
		{
			onDragStop = value;
		}
	}

	public ButtonClickedEvent OnPointerEnterEvent
	{
		get
		{
			return onPointerEnterEvent;
		}
		set
		{
			onPointerEnterEvent = value;
		}
	}

	public ButtonClickedEvent OnPointerExitEvent
	{
		get
		{
			return onPointerExitEvent;
		}
		set
		{
			onPointerExitEvent = value;
		}
	}

	protected DragItemButton()
	{
		onDragBegin = new UnityEvent<BaseEventData>();
		onDragEnd = new UnityEvent<BaseEventData>();
		onDragStop = new UnityEvent();
		onPointerEnterEvent = new ButtonClickedEvent();
		onPointerExitEvent = new ButtonClickedEvent();
		canDrag = false;
		_isBegin = false;
	}

	protected override void Awake()
	{
		isTrigger = false;
		isDraging = false;
		_isBegin = false;
		dragTrans = null;
		if (_parentTrans == null)
		{
			_parentTrans = transform.parent;
		}
		triggerDis = _dragDis * _dragDis;
		_dragGrid = null;
	}

	public void SetTargetTrans(Transform trans)
	{
		_targetTrans = trans;
	}

	public virtual void OnBeginDrag(PointerEventData eventData)
	{
		if (_passThroughTarget != null)
		{
			_passThroughTarget.OnBeginDrag(eventData);
		}
		if (eventData.button == PointerEventData.InputButton.Left && GetTouchCount() <= 1 && canDrag && !_isBegin)
		{
			beginPos = new Vector2(eventData.position.x, eventData.position.y);
			isDraging = false;
			_isBegin = true;
			ignorePassTarget = false;
		}
	}

	public virtual void OnDrag(PointerEventData eventData)
	{
		if (!ignorePassTarget && _passThroughTarget != null)
		{
			Vector2 vector = new Vector2(eventData.position.x, eventData.position.y);
			if (_isVertical)
			{
				ignorePassTarget = System.Math.Abs(vector.y - beginPos.y) > _moveThresholds;
			}
			else
			{
				ignorePassTarget = System.Math.Abs(vector.x - beginPos.x) > _moveThresholds;
			}
			if (!ignorePassTarget)
			{
				_passThroughTarget.OnDrag(eventData);
				if (RectTransformUtility.ScreenPointToWorldPointInRectangle(transform as RectTransform, eventData.position, eventData.pressEventCamera, out var worldPoint))
				{
					offset.x = _targetTrans.position.x - worldPoint.x;
				}
			}
		}
		if (eventData.button != PointerEventData.InputButton.Left || GetTouchCount() > 1 || !canDrag || !_isBegin)
		{
			return;
		}
		if (isDraging)
		{
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(transform as RectTransform, eventData.position, eventData.pressEventCamera, out var worldPoint2))
			{
				dragTrans.position = (_ignoreOffset ? worldPoint2 : (worldPoint2 + offset));
			}
			GameObject gameObject = eventData.pointerCurrentRaycast.gameObject;
			if (gameObject != null)
			{
				DragGrid component = gameObject.GetComponent<DragGrid>();
				if (component != null)
				{
					if (_dragGrid != component)
					{
						ExitDragGrid();
						_dragGrid = component;
						_dragGrid.DoDragEnter(base.gameObject);
					}
				}
				else
				{
					ExitDragGrid();
				}
			}
			else
			{
				ExitDragGrid();
			}
		}
		else if ((eventData.position - beginPos).sqrMagnitude >= triggerDis)
		{
			CreatDragItem();
			isDraging = true;
			isTrigger = true;
			onDragBegin?.Invoke(eventData);
		}
	}

	private void ExitDragGrid()
	{
		if (_dragGrid != null)
		{
			_dragGrid.DoDragExit(gameObject);
			_dragGrid = null;
		}
	}

	public virtual void OnEndDrag(PointerEventData eventData)
	{
		if (_passThroughTarget != null)
		{
			_passThroughTarget.OnEndDrag(eventData);
		}
		_isBegin = false;
		if (eventData.button != PointerEventData.InputButton.Left || GetTouchCount() > 1 || !canDrag || !isDraging)
		{
			return;
		}
		isDraging = false;
		GameObject gameObject = eventData.pointerCurrentRaycast.gameObject;
		if (gameObject != null)
		{
			DragGrid component = gameObject.GetComponent<DragGrid>();
			if (component != null)
			{
				component.DoDragInto(base.gameObject);
			}
		}
		if (!_dontDestroyDragTrans)
		{
			UnityEngine.Object.Destroy(dragTrans.gameObject);
			dragTrans = null;
		}
		if (_hideTargetTrans)
		{
			_targetTrans.gameObject.SetActive(value: true);
		}
		ExitDragGrid();
		onDragEnd?.Invoke(eventData);
	}

	private void Update()
	{
		if (GetTouchCount() > 1)
		{
			StopDrag();
		}
	}

	private void StopDrag()
	{
		_isBegin = false;
		if (isDraging)
		{
			isDraging = false;
			onDragStop?.Invoke();
			if (!_dontDestroyDragTrans)
			{
				UnityEngine.Object.Destroy(dragTrans.gameObject);
				dragTrans = null;
			}
			if (_hideTargetTrans)
			{
				_targetTrans.gameObject.SetActive(value: true);
			}
			ExitDragGrid();
		}
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && GetTouchCount() <= 1)
		{
			base.OnPointerDown(eventData);
			isDraging = false;
			isTrigger = false;
			if (!(_targetTrans == null))
			{
				RectTransformUtility.ScreenPointToWorldPointInRectangle(transform as RectTransform, eventData.position, eventData.pressEventCamera, out var worldPoint);
				offset = _targetTrans.position - worldPoint;
			}
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && GetTouchCount() <= 1 && !isTrigger && !isDraging)
		{
			base.OnPointerClick(eventData);
			isTrigger = true;
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && GetTouchCount() <= 1)
		{
			base.OnPointerEnter(eventData);
			onPointerEnterEvent?.Invoke();
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && GetTouchCount() <= 1)
		{
			base.OnPointerExit(eventData);
			onPointerExitEvent?.Invoke();
		}
	}

	private void CreatDragItem()
	{
		dragTrans = UnityEngine.Object.Instantiate(_targetTrans, _parentTrans, worldPositionStays: false);
		if (_targetTrans is RectTransform)
		{
			RectTransform rectTransform = _targetTrans as RectTransform;
			RectTransform obj = dragTrans.transform as RectTransform;
			obj.anchorMin = new Vector2(0.5f, 0.5f);
			obj.anchorMax = new Vector2(0.5f, 0.5f);
			obj.sizeDelta = rectTransform.rect.size;
		}
		Image component = dragTrans.GetComponent<Image>();
		if (component != null)
		{
			component.raycastTarget = false;
		}
		if (!dragTrans.gameObject.activeSelf)
		{
			dragTrans.gameObject.SetActive(value: true);
		}
		dragTrans.name = "DragTrans";
		dragTrans.localScale = _targetTransScale;
		dragTrans.localEulerAngles = Vector3.zero;
		dragTrans.transform.position = transform.position;
		if (_hideTargetTrans)
		{
			_targetTrans.gameObject.SetActive(value: false);
		}
	}

	protected int GetTouchCount()
	{
		return Input.touchCount;
	}
}
