using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class ExButtonStory : Selectable, IPointerClickHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler
{
	[Header("2、4、8、16倍速出现时间")]
	public float pressDurationTime = 1.5f;

	public bool responseOnceByPress = true;

	public float pressRepeatInterval = 0.5f;

	public UnityEvent onClick;

	public UnityEvent onPress;

	public UnityEvent onPressUp;

	public UnityEvent onPressDown;

	public UnityEvent OnFirstExcute;

	public UnityEvent OnDragEvent;

	private int MouseDir = -1;

	[Header("滑动距离比值")]
	public float SliderInterval = 43f;

	[Header("进度条出现时间")]
	public float ProgressAppearTime = 0.5f;

	private int SlideDir = -1;

	[HideInInspector]
	public float Sliderdis;

	private bool isDown;

	private bool isPress;

	private float downTime;

	private float calctime;

	private float pressedTime;

	private int LastSlideDir;

	private float lastposy;

	private float nowposy;

	private float orginposy;

	private float turnposy;

	public bool closePressAction;

	private void Update()
	{
		if (!isDown || closePressAction)
		{
			return;
		}
		if (!isPress)
		{
			downTime += Time.unscaledDeltaTime;
			if (downTime >= ProgressAppearTime)
			{
				calctime += Time.unscaledDeltaTime;
				OnFirstExcute?.Invoke();
			}
			if (downTime >= pressDurationTime)
			{
				isPress = true;
				onPress.Invoke();
				downTime = 0f;
				calctime = 0f;
			}
		}
		else if (!responseOnceByPress)
		{
			pressedTime += Time.unscaledDeltaTime;
			downTime += Time.unscaledDeltaTime;
			if (downTime >= pressRepeatInterval)
			{
				onPress.Invoke();
				downTime = 0f;
				calctime = 0f;
			}
		}
	}

	public float GetCalcTime()
	{
		return calctime;
	}

	public float GetPressedTime()
	{
		return pressedTime;
	}

	public float GetDownTime()
	{
		return downTime;
	}

	public int GetMouseDir()
	{
		return MouseDir;
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left)
		{
			return;
		}
		if (IsActive() && IsInteractable())
		{
			float x = eventData.position.x;
			if (x >= 0f && x < (float)(Screen.width / 2))
			{
				MouseDir = 0;
			}
			else if (x >= (float)(Screen.width / 2) && x < (float)Screen.width)
			{
				MouseDir = 1;
			}
			onPressDown?.Invoke();
			isDown = true;
			pressedTime = 0f;
			downTime = 0f;
			calctime = 0f;
		}
		base.OnPointerDown(eventData);
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			calctime = 0f;
			isDown = false;
			onPressUp.Invoke();
			base.OnPointerUp(eventData);
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			isDown = false;
			if (isPress)
			{
				onPressUp.Invoke();
			}
			isPress = false;
			base.OnPointerExit(eventData);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && IsActive() && IsInteractable())
		{
			if (!isPress)
			{
				onClick.Invoke();
			}
			else
			{
				isPress = false;
			}
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		turnposy = eventData.position.y;
		nowposy = turnposy;
		LastSlideDir = SlideDir;
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (isPress)
		{
			lastposy = nowposy;
			nowposy = eventData.position.y;
			float num = nowposy - lastposy;
			if (num > 0f)
			{
				SlideDir = 0;
			}
			else if (num < 0f)
			{
				SlideDir = 1;
			}
			if (LastSlideDir != SlideDir)
			{
				turnposy = nowposy;
				LastSlideDir = SlideDir;
			}
			Sliderdis = nowposy - turnposy;
			OnDragEvent?.Invoke();
		}
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		isDown = false;
		onPressUp?.Invoke();
		isPress = false;
	}

	protected override void OnDisable()
	{
		if (isPress)
		{
			onPressUp.Invoke();
		}
		isDown = false;
		isPress = false;
		pressedTime = 0f;
		downTime = 0f;
		calctime = 0f;
	}
}
