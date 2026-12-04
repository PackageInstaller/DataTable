using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

[AddComponentMenu("UIEx/ExButton")]
public class ExButton : Button, IUGUIEx
{
	private static readonly ListPoolImpl<RaycastResult> _listPool = new ListPoolImpl<RaycastResult>();

	public int eventPassFloor;

	[SerializeField]
	private GameObject _gobjSelected;

	private bool _isSelected;

	[SerializeField]
	private SingleClickUnityEvent _onClick;

	private UnityEvent<bool> _onValueChanged;

	private string _text;

	private ExText _label;

	private ExImage _background;

	public new SingleClickUnityEvent onClick => _onClick;

	public Action<ExButton> systemCallClick { get; set; }

	public Func<ExButton, bool> funcCheckIsCanClick { get; set; }

	public UnityEvent<bool> onValueChanged => _onValueChanged;

	public Action<ExButton, bool> systemOnValueChanged { get; set; }

	public Action onClickWhenForbidden { get; set; }

	public object dynamicData { get; set; }

	public bool isSelected => _isSelected;

	public bool isSelectable => _gobjSelected != null;

	public float durationNextClickTime { get; set; } = 0.5f;

	public float nextCanClickTime { get; set; }

	public ExText label
	{
		get
		{
			if (_label == null)
			{
				_label = GetComponentInChildren<ExText>();
			}
			return _label;
		}
	}

	public ExImage background
	{
		get
		{
			if (_background == null)
			{
				_background = GetComponentInChildren<ExImage>();
			}
			return _background;
		}
	}

	public string text
	{
		get
		{
			return _text;
		}
		set
		{
			if (_text != value)
			{
				_text = value;
				if (label != null)
				{
					label.text = value;
				}
			}
		}
	}

	protected bool IsCanNextClick => nextCanClickTime <= Time.realtimeSinceStartup;

	protected ExButton()
	{
		_onClick = new SingleClickUnityEvent(OnClickSelf);
		base.onClick = _onClick;
		_onValueChanged = new SingleValueChangeUnityEvent(OnValueChanged);
	}

	public void SetActive(bool isActive)
	{
		gameObject.SetActive(isActive);
	}

	public void SetSelectState(bool isSelected, bool needNotify = true)
	{
		if (isSelectable && _isSelected != isSelected)
		{
			_isSelected = isSelected;
			_gobjSelected?.SetActive(isSelected);
			if (enabled & needNotify)
			{
				onValueChanged?.Invoke(_isSelected);
			}
		}
	}

	protected virtual void OnClickSelf()
	{
		if (!_isSelected)
		{
			SetSelectState(isSelected: true);
		}
		systemCallClick?.Invoke(this);
	}

	private void OnValueChanged(bool isOn)
	{
		systemOnValueChanged?.Invoke(this, isOn);
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		if (!CheckIsCanClick())
		{
			onClickWhenForbidden?.Invoke();
		}
		else if (IsCanNextClick)
		{
			if (durationNextClickTime > 0f)
			{
				nextCanClickTime = Time.realtimeSinceStartup + durationNextClickTime;
			}
			base.OnPointerClick(eventData);
			PassEvent(eventData, ExecuteEvents.pointerClickHandler, eventPassFloor, CheckIsCanPass);
		}
	}

	private bool CheckIsCanClick()
	{
		if (funcCheckIsCanClick != null)
		{
			return funcCheckIsCanClick(this);
		}
		return true;
	}

	private bool CheckIsCanPass(GameObject go)
	{
		return go?.GetComponentInParent<ExButton>() != null;
	}

	public override void OnSubmit(BaseEventData eventData)
	{
		if (CheckIsCanClick() && IsCanNextClick)
		{
			if (durationNextClickTime > 0f)
			{
				nextCanClickTime = Time.realtimeSinceStartup + durationNextClickTime;
			}
			base.OnSubmit(eventData);
		}
	}

	private void PassEvent<T>(PointerEventData data, ExecuteEvents.EventFunction<T> funcEvent, int passFloor = 0, Func<GameObject, bool> funcFilterCanPass = null) where T : IEventSystemHandler
	{
		if (passFloor == 0)
		{
			return;
		}
		List<RaycastResult> list = _listPool.Get();
		try
		{
			EventSystem.current.RaycastAll(data, list);
			GameObject gameObject = data.pointerCurrentRaycast.gameObject;
			int i = 0;
			for (int count = list.Count; i < count; i++)
			{
				if (passFloor == 0)
				{
					break;
				}
				GameObject gameObject2 = list[i].gameObject;
				if (gameObject2 != gameObject && (funcFilterCanPass == null || funcFilterCanPass(gameObject2)))
				{
					passFloor--;
					ExecuteEvents.ExecuteHierarchy(gameObject2, data, funcEvent);
				}
			}
		}
		finally
		{
			_listPool.Put(list);
		}
	}
}
