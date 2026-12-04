using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class Joystick : MonoBehaviour
{
	[Tooltip("编辑器按键支持")]
	public bool editorKeySupport;

	[Tooltip("编辑器按键检测是否能够点击")]
	public bool editorKeyCheckValid = true;

	[HideInInspector]
	public Camera eventCamera;

	[Tooltip("摇杆的transform(摇杆绘制整体，如果移动摇杆的话，自身不能动，必须是子节点)")]
	public RectTransform jsTransform;

	[SerializeField]
	private Graphic _freeRaycastTarget;

	[Tooltip("摇杆的拖动中心块")]
	public RectTransform Stick;

	[Tooltip("摇杆的半径")]
	public float StickRadius = 200f;

	[Tooltip("摇杆的方向边缘指示光")]
	public RectTransform DirEdgeIndicator;

	[Tooltip("摇杆是否是固定的")]
	public bool CenterPosFixed = true;

	[Tooltip("动态摇杆移动半径(固定摇杆时该参数不需要)")]
	public float MoveRadius = 300f;

	[Tooltip("动态摇杆最小移动半径或固定摇杆的最大响应半径")]
	public float MoveMinRadius = 120f;

	[Tooltip("摇杆还原时间")]
	public float replaceTime = 0.1f;

	[Tooltip("摇杆的最小移动阈值距离")]
	public float minMoveThreshold = 6f;

	private Vector2 selfDefaultPosition;

	private Vector2 stackDefaultLocalPos;

	public JoystickData data = new JoystickData();

	private bool isReplace;

	private float replaceCount;

	private Vector2 selfReplaceSpd;

	private Vector2 stickReplaceSpd;

	private bool isDragged;

	private bool isStarted;

	protected virtual RectTransform JoyStickTransform
	{
		get
		{
			if (jsTransform == null)
			{
				jsTransform = transform as RectTransform;
			}
			return jsTransform;
		}
	}

	public Graphic freeRaycastTarget
	{
		get
		{
			if (_freeRaycastTarget == null)
			{
				_freeRaycastTarget = GetComponent<Graphic>();
			}
			return _freeRaycastTarget;
		}
	}

	protected virtual bool isFreeJoystick => true;

	protected virtual float MinMoveThreshold => minMoveThreshold;

	protected bool IsStarted => isStarted;

	public event Action onTouchDown;

	public event Action<JoystickData> onTouchMove;

	public event Action onTouchUp;

	public event Action onReset;

	private void Awake()
	{
		InitJoyStick();
		EventTriggerListener.Get(gameObject).onDrag += OnJoystickDragAction;
		EventTriggerListener.Get(gameObject).onUp += OnJoystickUpAction;
		EventTriggerListener.Get(gameObject).onDown += OnJoystickDownAction;
		EventTriggerListener.Get(gameObject).onEndDrag += OnJoystickEndDragAction;
		EventTriggerListener.Get(gameObject).DeselectTriggerEndDrag = false;
	}

	public void InitJoyStick()
	{
		selfDefaultPosition = JoyStickTransform.anchoredPosition;
		stackDefaultLocalPos = Stick.anchoredPosition;
		HideDirEdgeIndicator();
	}

	private void OnDisable()
	{
		Reset();
	}

	private void Update()
	{
		if (isFreeJoystick && GameDataCenter.PlayerData?.setting != null && CenterPosFixed == GameDataCenter.PlayerData.setting.freeJoystick)
		{
			CenterPosFixed = !GameDataCenter.PlayerData.setting.freeJoystick;
			freeRaycastTarget.enabled = !CenterPosFixed;
		}
		if (isDragged && onTouchMove != null)
		{
			onTouchMove(data);
		}
		if (isReplace)
		{
			replaceCount += Time.deltaTime;
			if (replaceCount < replaceTime)
			{
				JoyStickTransform.anchoredPosition += selfReplaceSpd * Time.deltaTime;
				Stick.anchoredPosition += stickReplaceSpd * Time.deltaTime;
			}
			else
			{
				isReplace = false;
				JoyStickTransform.anchoredPosition = selfDefaultPosition;
				Stick.anchoredPosition = stackDefaultLocalPos;
			}
		}
		EditorKeyAdapt();
		OnUpdate();
	}

	protected virtual void OnUpdate()
	{
	}

	private void EditorKeyAdapt()
	{
	}

	private void OnJoystickDownAction(GameObject go, PointerEventData eventData)
	{
		TouchDown(eventData);
	}

	private void OnJoystickDragAction(GameObject go, PointerEventData eventData)
	{
		if (isStarted)
		{
			Vector2 touchLocalPostion = GetTouchLocalPostion(eventData, Stick.parent as RectTransform);
			TouchMove(touchLocalPostion);
		}
	}

	protected virtual void OnJoystickUpAction(GameObject go, PointerEventData eventData)
	{
		if (isStarted)
		{
			TouchUp();
		}
	}

	private void OnJoystickEndDragAction(GameObject go, PointerEventData eventData)
	{
		if (isStarted)
		{
			TouchUp();
		}
	}

	private Vector2 GetTouchLocalPostion(PointerEventData eventData, RectTransform rectTransform)
	{
		Camera pressEventCamera = eventCamera;
		if (pressEventCamera == null)
		{
			pressEventCamera = eventData.pressEventCamera;
		}
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, pressEventCamera, out var localPoint))
		{
			return Vector2.zero;
		}
		return localPoint;
	}

	protected virtual void TouchDown(PointerEventData eventData)
	{
		if (isStarted)
		{
			return;
		}
		isStarted = true;
		isReplace = false;
		if (onTouchDown != null)
		{
			onTouchDown();
		}
		Vector2 touchLocalPostion = GetTouchLocalPostion(eventData, JoyStickTransform.parent as RectTransform);
		if (!CenterPosFixed)
		{
			Vector2 vector = touchLocalPostion - selfDefaultPosition;
			float num = vector.SqrMagnitude();
			if (num > MoveRadius * MoveRadius)
			{
				float f = Mathf.Atan2(vector.y, vector.x);
				num = MoveRadius;
				float num2 = Mathf.Cos(f) * num;
				float num3 = Mathf.Sin(f) * num;
				Vector3 vector2 = selfDefaultPosition;
				vector2.x += num2;
				vector2.y += num3;
				JoyStickTransform.anchoredPosition = vector2;
				Vector2 touchLocalPostion2 = GetTouchLocalPostion(eventData, Stick.parent as RectTransform);
				TouchMove(touchLocalPostion2);
			}
			else if (num < MoveMinRadius * MoveMinRadius)
			{
				Vector2 touchLocalPostion3 = GetTouchLocalPostion(eventData, Stick.parent as RectTransform);
				TouchMove(touchLocalPostion3);
			}
			else
			{
				JoyStickTransform.anchoredPosition = touchLocalPostion;
				Vector2 touchLocalPostion4 = GetTouchLocalPostion(eventData, Stick.parent as RectTransform);
				TouchMove(touchLocalPostion4);
			}
		}
		else
		{
			Vector2 touchLocalPostion5 = GetTouchLocalPostion(eventData, Stick.parent as RectTransform);
			TouchMove(touchLocalPostion5);
		}
	}

	protected virtual void TouchMove(Vector3 inputPosition)
	{
		Vector3 vector = stackDefaultLocalPos;
		float num = Vector3.Distance(inputPosition, vector);
		if ((double)num < 0.01)
		{
			return;
		}
		Vector3 vector2 = inputPosition - vector;
		float num2 = Mathf.Atan2(vector2.y, vector2.x);
		if (Stick != null)
		{
			if (num > StickRadius)
			{
				num = StickRadius;
			}
			float num3 = Mathf.Cos(num2) * num;
			float num4 = Mathf.Sin(num2) * num;
			Vector3 vector3 = stackDefaultLocalPos;
			vector3.x += num3;
			vector3.y += num4;
			Stick.anchoredPosition = vector3;
		}
		if (MinMoveThreshold > 0f && num < MinMoveThreshold)
		{
			isDragged = false;
			HideDirEdgeIndicator();
			return;
		}
		isDragged = true;
		data.power = num / StickRadius;
		data.radians = num2;
		data.angle = num2 * 57.29578f;
		data.angle360 = ((data.angle < 0f) ? (360f + data.angle) : data.angle);
		data.direction = vector2;
		if (DirEdgeIndicator != null)
		{
			DirEdgeIndicator.localScale = Vector3.one;
			DirEdgeIndicator.localRotation = Quaternion.Euler(0f, 0f, data.angle360);
		}
	}

	protected virtual void TouchUp()
	{
		isDragged = false;
		isStarted = false;
		if (replaceTime > 0f)
		{
			isReplace = true;
			replaceCount = 0f;
			selfReplaceSpd = (selfDefaultPosition - JoyStickTransform.anchoredPosition) / replaceTime;
			stickReplaceSpd = (stackDefaultLocalPos - Stick.anchoredPosition) / replaceTime;
			HideDirEdgeIndicator();
		}
		else
		{
			ReplaceImmediate();
		}
		if (onTouchUp != null)
		{
			onTouchUp();
		}
	}

	public void ReplaceImmediate()
	{
		isReplace = false;
		JoyStickTransform.anchoredPosition = selfDefaultPosition;
		Stick.anchoredPosition = stackDefaultLocalPos;
		HideDirEdgeIndicator();
	}

	private void HideDirEdgeIndicator()
	{
		if (DirEdgeIndicator != null)
		{
			DirEdgeIndicator.localScale = Vector3.zero;
		}
	}

	public void Reset()
	{
		isDragged = false;
		isReplace = false;
		isStarted = false;
		ReplaceImmediate();
		OnReset();
		onReset?.Invoke();
	}

	protected virtual void OnReset()
	{
	}
}
