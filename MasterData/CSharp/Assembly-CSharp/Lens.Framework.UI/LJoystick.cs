using System;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LJoystick", 50)]
public class LJoystick : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	private enum MoveState
	{
		Stay,
		Walk,
		Run
	}

	public bool IsValid;

	private bool m_canDrag;

	public bool isButton;

	public Action<bool> onPointerUpHandler;

	public Action onPointerDownHandler;

	[SerializeField]
	private float handleRange = 1f;

	[SerializeField]
	private float handleNewRange = 1f;

	[SerializeField]
	private float deadZone;

	[SerializeField]
	private AxisOptions axisOptions;

	[SerializeField]
	private bool snapX;

	[SerializeField]
	private bool snapY;

	public RectTransform background;

	public RectTransform handle;

	public RectTransform dir;

	public AnimationClip dirAnimation;

	public RectTransform handleNew;

	public LImage handleStandIcon;

	public LImage handleWalkIcon;

	public LImage handleRunIcon;

	public CanvasGroup runDots;

	private Animation m_animation;

	private RectTransform baseRect;

	public LImage backGroudImage;

	public LImage pressImage;

	private Canvas canvas;

	private Camera cam;

	private Vector2 input = Vector2.zero;

	private bool m_dragged;

	public float Horizontal
	{
		get
		{
			if (!snapX)
			{
				return input.x;
			}
			return SnapFloat(input.x, AxisOptions.Horizontal);
		}
	}

	public float Vertical
	{
		get
		{
			if (!snapY)
			{
				return input.y;
			}
			return SnapFloat(input.y, AxisOptions.Vertical);
		}
	}

	public Vector2 Direction => new Vector2(Horizontal, Vertical);

	public float HandleRange
	{
		get
		{
			return handleRange;
		}
		set
		{
			handleRange = Mathf.Abs(value);
		}
	}

	public float DeadZone
	{
		get
		{
			return deadZone;
		}
		set
		{
			deadZone = Mathf.Abs(value);
		}
	}

	public AxisOptions AxisOptions
	{
		get
		{
			return AxisOptions;
		}
		set
		{
			axisOptions = value;
		}
	}

	public bool SnapX
	{
		get
		{
			return snapX;
		}
		set
		{
			snapX = value;
		}
	}

	public bool SnapY
	{
		get
		{
			return snapY;
		}
		set
		{
			snapY = value;
		}
	}

	public bool IsDragged => m_dragged;

	protected void OnEnable()
	{
		ResetState();
	}

	protected virtual void Start()
	{
		HandleRange = handleRange;
		DeadZone = deadZone;
		baseRect = GetComponent<RectTransform>();
		canvas = GetComponentInParent<Canvas>();
		if (canvas == null)
		{
			MJLog.LogError("The Joystick is not placed inside a canvas");
		}
		Vector2 vector = new Vector2(0.5f, 0.5f);
		background.pivot = vector;
		backGroudImage = background.transform.Find("BG")?.GetComponent<LImage>();
		handle.anchorMin = vector;
		handle.anchorMax = vector;
		handle.pivot = vector;
		handle.anchoredPosition = Vector2.zero;
		if (pressImage != null)
		{
			Hide(pressImage.transform, hide: true);
		}
		if (dirAnimation != null && (!gameObject.TryGetComponent<Animation>(out m_animation) || m_animation.GetClip(dirAnimation.name) != dirAnimation))
		{
			dirAnimation = null;
		}
	}

	public void Hide(Transform transform, bool hide)
	{
		Vector3 localPosition = transform.localPosition;
		if (hide && localPosition.y < 10000f)
		{
			localPosition.y += 100000f;
			transform.localPosition = localPosition;
		}
		if (!hide && localPosition.y > 10000f)
		{
			localPosition.y -= 100000f;
			transform.localPosition = localPosition;
		}
	}

	private void ChangePressImage(bool press)
	{
		if (pressImage != null)
		{
			Hide(pressImage.transform, !press);
		}
	}

	public virtual void OnPointerDown(PointerEventData eventData)
	{
		m_canDrag = true;
		m_dragged = false;
		if (backGroudImage != null)
		{
			backGroudImage.enabled = false;
		}
		onPointerDownHandler?.Invoke();
		if (eventData != null)
		{
			ChangePressImage(press: true);
		}
		if ((bool)dir)
		{
			dir.gameObject.SetActive(value: false);
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (!isButton)
		{
			m_dragged = true;
			if (backGroudImage != null)
			{
				backGroudImage.enabled = true;
			}
			cam = null;
			if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
			{
				cam = canvas.worldCamera;
			}
			Vector2 vector = RectTransformUtility.WorldToScreenPoint(cam, background.position);
			Vector2 vector2 = background.sizeDelta / 2f;
			input = (eventData.position - vector) / (vector2 * canvas.scaleFactor);
			FormatInput();
			HandleInput(input.magnitude, input.normalized, vector2, cam);
			handle.anchoredPosition = input * vector2 * handleRange;
			RefreshDir();
			RefreshHandleIcon(Direction.sqrMagnitude, input, vector2);
			if (!JoystickManager.GetIsBanJoystick() && Direction.magnitude > 0f && IsValid && m_canDrag)
			{
				InputManager.OnUITriggerAxis(InputManager.EInputAxisType.EMainMoveMent, Direction);
				InputManager.OnUITriggerAxis(InputManager.EInputAxisType.EArenaRotateCamera, Direction);
			}
		}
	}

	protected virtual void HandleInput(float magnitude, Vector2 normalised, Vector2 radius, Camera cam)
	{
		if (magnitude > deadZone)
		{
			if (magnitude > 1f)
			{
				input = normalised;
			}
		}
		else
		{
			input = Vector2.zero;
		}
	}

	private void RefreshHandleIcon(float sqrMagnitude, Vector2 input, Vector2 radius)
	{
		MoveState moveState = ((sqrMagnitude != 0f) ? ((sqrMagnitude <= 0.5f) ? MoveState.Walk : MoveState.Run) : MoveState.Stay);
		SetIconAlpha(handleStandIcon, moveState == MoveState.Stay);
		SetIconAlpha(handleWalkIcon, moveState == MoveState.Walk);
		SetIconAlpha(handleRunIcon, moveState == MoveState.Run);
		SetDotsAlpha(moveState == MoveState.Run);
		if (moveState == MoveState.Stay)
		{
			if (handleNew != null)
			{
				handleNew.anchoredPosition = Vector2.zero;
			}
		}
		else if (handleNew != null)
		{
			handleNew.anchoredPosition = input * radius * handleNewRange;
		}
	}

	private static void SetIconAlpha(LImage icon, bool visible)
	{
		if (!(icon == null))
		{
			icon.color = new Color(1f, 1f, 1f, visible ? 1f : 0f);
		}
	}

	private void SetDotsAlpha(bool visible)
	{
		if (!(runDots == null))
		{
			runDots.alpha = (visible ? 1f : 0f);
		}
	}

	private void HideHandleIcon()
	{
		SetIconAlpha(handleStandIcon, visible: true);
		SetIconAlpha(handleWalkIcon, visible: false);
		SetIconAlpha(handleRunIcon, visible: false);
		SetDotsAlpha(visible: false);
		if (handleNew != null)
		{
			handleNew.anchoredPosition = Vector2.zero;
		}
	}

	private void FormatInput()
	{
		if (axisOptions == AxisOptions.Horizontal)
		{
			input = new Vector2(input.x, 0f);
		}
		else if (axisOptions == AxisOptions.Vertical)
		{
			input = new Vector2(0f, input.y);
		}
	}

	private float SnapFloat(float value, AxisOptions snapAxis)
	{
		if (value == 0f)
		{
			return value;
		}
		if (axisOptions == AxisOptions.Both)
		{
			float num = Vector2.Angle(input, Vector2.up);
			switch (snapAxis)
			{
			case AxisOptions.Horizontal:
				if (num < 22.5f || num > 157.5f)
				{
					return 0f;
				}
				return (value > 0f) ? 1 : (-1);
			case AxisOptions.Vertical:
				if (num > 67.5f && num < 112.5f)
				{
					return 0f;
				}
				return (value > 0f) ? 1 : (-1);
			default:
				return value;
			}
		}
		if (value > 0f)
		{
			return 1f;
		}
		if (value < 0f)
		{
			return -1f;
		}
		return 0f;
	}

	public void ResetState()
	{
		m_canDrag = false;
		input = Vector2.zero;
		handle.anchoredPosition = Vector2.zero;
		if (backGroudImage != null)
		{
			backGroudImage.enabled = false;
		}
		ChangePressImage(press: false);
		m_dragged = false;
		RefreshDir();
		HideHandleIcon();
		if (!JoystickManager.GetIsBanJoystick() && IsValid)
		{
			InputManager.OnUITriggerAxis(InputManager.EInputAxisType.EMainMoveMent, Direction);
			InputManager.OnUITriggerAxis(InputManager.EInputAxisType.EArenaRotateCamera, Direction);
		}
	}

	public virtual void OnPointerUp(PointerEventData eventData = null)
	{
		m_canDrag = false;
		input = Vector2.zero;
		handle.anchoredPosition = Vector2.zero;
		onPointerUpHandler?.Invoke(m_dragged);
		if (backGroudImage != null)
		{
			backGroudImage.enabled = false;
		}
		if (eventData != null)
		{
			ChangePressImage(press: false);
		}
		m_dragged = false;
		RefreshDir();
		HideHandleIcon();
		if (!JoystickManager.GetIsBanJoystick() && IsValid)
		{
			InputManager.OnUITriggerAxis(InputManager.EInputAxisType.EMainMoveMent, Direction);
			InputManager.OnUITriggerAxis(InputManager.EInputAxisType.EArenaRotateCamera, Direction);
		}
	}

	protected Vector2 ScreenPointToAnchoredPosition(Vector2 screenPosition)
	{
		Vector2 localPoint = Vector2.zero;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect, screenPosition, cam, out localPoint))
		{
			Vector2 vector = baseRect.pivot * baseRect.sizeDelta;
			return localPoint - background.anchorMax * baseRect.sizeDelta + vector;
		}
		return Vector2.zero;
	}

	protected void RefreshDir()
	{
		if ((bool)dir)
		{
			bool flag = Horizontal != 0f || Vertical != 0f;
			if (flag != dir.gameObject.activeSelf)
			{
				dir.gameObject.SetActive(flag);
			}
			if (flag)
			{
				Vector3 eulerAngles = Quaternion.LookRotation(Vector3.back, Direction).eulerAngles;
				dir.localEulerAngles = eulerAngles;
			}
			if (dirAnimation != null && m_animation != null)
			{
				AnimationState animationState = m_animation.get_Item(dirAnimation.name);
				animationState.time = Math.Clamp(input.magnitude, 0f, 1f);
				animationState.enabled = true;
				animationState.weight = 1f;
				m_animation.Sample();
				animationState.enabled = false;
			}
		}
	}
}
