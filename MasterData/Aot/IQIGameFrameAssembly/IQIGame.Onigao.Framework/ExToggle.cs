using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace IQIGame.Onigao.Framework;

public class ExToggle : Toggle, IUGUIEx
{
	[SerializeField]
	private SingleValueChangeUnityEvent _onValueChanged;

	[FormerlySerializedAs("_gobjSelected")]
	[SerializeField]
	private GameObject _gobjOn;

	[SerializeField]
	private GameObject _gobjOff;

	private HashSet<ExText> _texts;

	private bool _isOnCache;

	public object dynamicData { get; set; }

	public new SingleValueChangeUnityEvent onValueChanged => _onValueChanged;

	public Action<ExToggle, bool> systemOnValueChanged { get; set; }

	public Func<ExToggle, bool> funcCheckIsCanClick { get; set; }

	public Action onClickWhenForbidden { get; set; }

	public Action<ExToggle> systemCallClick { get; set; }

	public HashSet<ExText> texts
	{
		get
		{
			if (_texts == null)
			{
				_texts = new HashSet<ExText>();
				ExText[] componentsInChildren = GetComponentsInChildren<ExText>(includeInactive: true);
				foreach (ExText item in componentsInChildren)
				{
					_texts.Add(item);
				}
			}
			return _texts;
		}
	}

	protected ExToggle()
	{
		_onValueChanged = new SingleValueChangeUnityEvent(OnValueChanged);
		base.onValueChanged = _onValueChanged;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		ChangeViewState(isOn);
	}

	public void SetActive(bool isActive)
	{
		gameObject.SetActive(isActive);
	}

	private void OnValueChanged(bool isOn)
	{
		if (_isOnCache != isOn)
		{
			ChangeViewState(isOn);
			systemOnValueChanged?.Invoke(this, isOn);
		}
	}

	private void ChangeViewState(bool isOn)
	{
		_isOnCache = isOn;
		if (_gobjOn != null)
		{
			_gobjOn.SetActive(isOn);
		}
		if (_gobjOff != null)
		{
			_gobjOff.SetActive(!isOn);
		}
	}

	public new void SetIsOnWithoutNotify(bool value)
	{
		_ = isOn;
		base.SetIsOnWithoutNotify(value);
		ChangeViewState(value);
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		if (!CheckIsCanClick())
		{
			onClickWhenForbidden?.Invoke();
			return;
		}
		base.OnPointerClick(eventData);
		systemCallClick?.Invoke(this);
	}

	private bool CheckIsCanClick()
	{
		if (group != null && !group.allowSwitchOff && isOn)
		{
			return false;
		}
		if (funcCheckIsCanClick != null)
		{
			return funcCheckIsCanClick(this);
		}
		return true;
	}

	public override void OnSubmit(BaseEventData eventData)
	{
		if (CheckIsCanClick())
		{
			base.OnSubmit(eventData);
		}
	}

	public void UniformlySetAllTexts(string text)
	{
		foreach (ExText text2 in texts)
		{
			text2.text = text;
		}
	}
}
