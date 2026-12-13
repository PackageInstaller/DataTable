using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

public class UIControllerBase : PrefabControllerBase
{
	protected class ButtonListenerInfo
	{
		public ButtonEx buttonEx;

		public Action<UIControllerBase>[] actions;
	}

	protected enum EButtonEventId
	{
		Click,
		DoubleClick,
		LongPressStart,
		LongPressing,
		LongPressEnd,
		Max
	}

	protected Dictionary<string, Action<UIControllerBase>> m_buttonClickListenerDict;

	protected Dictionary<string, Action<UIControllerBase, bool>> m_toggleValueChangedListenerDict;

	protected Dictionary<string, ButtonListenerInfo> m_buttonExListenerDict = new Dictionary<string, ButtonListenerInfo>();

	private static int m_lastButtonClickFrameCount = -1;

	public override void Initlize(string _1, bool _1)
	{
		base.Initlize(_1, _1);
	}

	public override void BindFields()
	{
		base.BindFields();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected override UnityEngine.Object BindFieldImpl(Type _1, string _1, AutoBindAttribute.InitState _1, string _1, string _1 = null, bool _1 = false)
	{
		UnityEngine.Object result;
		if (_1.IsSubclassOf(typeof(Selectable)))
		{
			GameObject childByPath = GetChildByPath(_1);
			if (childByPath == null)
			{
				if (!_1)
				{
					Debug.LogError($"BindFields fail can not found child {_1} uictrl:{m_ctrlName}", gameObject);
				}
				return null;
			}
			Component component = childByPath.GetComponent(_1);
			if (component == null)
			{
				if (!_1)
				{
					Debug.LogError($"BindFields fail can not found comp in child path:{_1} compType:{_1.Name} ctrlName:{m_ctrlName}", gameObject);
				}
				return null;
			}
			result = component;
			switch (_1)
			{
			case AutoBindAttribute.InitState.Active:
				childByPath.SetActive(value: true);
				break;
			case AutoBindAttribute.InitState.Inactive:
				childByPath.SetActive(value: false);
				break;
			}
			switch (_1.Name)
			{
			case "Button":
			{
				Button button = component as Button;
				if (button != null)
				{
					button.onClick.AddListener(() =>
					{
						OnButtonClick(button, _1);
					});
				}
				break;
			}
			case "ButtonEx":
			{
				ButtonEx buttonEx = component as ButtonEx;
				if (buttonEx != null)
				{
					buttonEx.onClick.AddListener(() =>
					{
						OnButtonExClick(_1);
					});
					buttonEx.onDoubleClick.AddListener(() =>
					{
						OnButtonExDoubleClick(_1);
					});
					buttonEx.onLongPressStart.AddListener(() =>
					{
						OnButtonExLongPressStart(_1);
					});
					buttonEx.onLongPressing.AddListener(() =>
					{
						OnButtonExLongPressing(_1);
					});
					buttonEx.onLongPressEnd.AddListener(() =>
					{
						OnButtonExLongPressEnd(_1);
					});
				}
				if (!m_buttonExListenerDict.TryGetValue(_1, out var value))
				{
					value = new ButtonListenerInfo();
					m_buttonExListenerDict.Add(_1, value);
				}
				value.buttonEx = buttonEx;
				break;
			}
			case "Toggle":
			{
				Toggle toggle2 = component as Toggle;
				if (toggle2 != null)
				{
					toggle2.onValueChanged.AddListener((bool flag) =>
					{
						OnToggleValueChanged(toggle2, _1, flag);
					});
				}
				break;
			}
			case "ToggleEx":
			{
				ToggleEx toggle = component as ToggleEx;
				if (toggle != null)
				{
					toggle.onValueChanged.AddListener((bool flag) =>
					{
						OnToggleValueChanged(toggle, _1, flag);
					});
				}
				break;
			}
			}
		}
		else
		{
			result = base.BindFieldImpl(_1, _1, _1, _1, _1, _1);
		}
		return result;
	}

	[Conditional("DEBUG_LOC")]
	private void DebugDynamicLocalization(Type _1, string _1, bool _1)
	{
		if (!(_1 == typeof(Text)))
		{
			return;
		}
		GameObject childByPath = GetChildByPath(_1);
		if (childByPath == null)
		{
			if (!_1)
			{
				Debug.LogError($"BindFields fail can not found child {_1}");
			}
		}
		else if (childByPath.GetComponent(typeof(UITextLocalizationHelper)) != null)
		{
			UnityEngine.Debug.LogError($"UITextLocalizationHelper cannot be used for dynamic text {_1} Root:{gameObject.name}", childByPath);
		}
	}

	public virtual void Clear()
	{
		foreach (KeyValuePair<string, ButtonListenerInfo> item in m_buttonExListenerDict)
		{
			item.Value.buttonEx = null;
			item.Value.actions = null;
		}
		m_buttonExListenerDict.Clear();
		m_toggleValueChangedListenerDict = null;
	}

	protected void OnButtonClick(Button _1, string _1)
	{
		if (m_buttonClickListenerDict != null && CheckAndUpdateCurrFrameButtonClickStateInfo() && m_buttonClickListenerDict.TryGetValue(_1, out var value))
		{
			value?.Invoke(this);
		}
	}

	public static bool CheckAndUpdateCurrFrameButtonClickStateInfo()
	{
		int currFrameCount = Timer.GetCurrFrameCount();
		if (currFrameCount == m_lastButtonClickFrameCount)
		{
			return false;
		}
		m_lastButtonClickFrameCount = currFrameCount;
		return true;
	}

	private void OnButtonExClick(string _1)
	{
		HandleButtonExEvent(_1, EButtonEventId.Click);
	}

	private void OnButtonExDoubleClick(string _1)
	{
		HandleButtonExEvent(_1, EButtonEventId.DoubleClick);
	}

	private void OnButtonExLongPressStart(string _1)
	{
		HandleButtonExEvent(_1, EButtonEventId.LongPressStart);
	}

	private void OnButtonExLongPressing(string _1)
	{
		HandleButtonExEvent(_1, EButtonEventId.LongPressing);
	}

	private void OnButtonExLongPressEnd(string _1)
	{
		HandleButtonExEvent(_1, EButtonEventId.LongPressEnd);
	}

	private bool HandleButtonExEvent(string _1, EButtonEventId _1)
	{
		if (m_buttonExListenerDict.TryGetValue(_1, out var value) && value.actions != null)
		{
			Action<UIControllerBase> action = value.actions[(int)_1];
			if (action != null)
			{
				action(this);
				return true;
			}
		}
		return false;
	}

	private bool SetButtonExEvent(string _1, EButtonEventId _1, Action<UIControllerBase> _1, bool _1 = false)
	{
		if (m_buttonExListenerDict.TryGetValue(_1, out var value))
		{
			if (value.actions == null)
			{
				value.actions = new Action<UIControllerBase>[5];
			}
			value.actions[(int)_1] = _1;
			if (_1)
			{
				value.buttonEx.SetCanTriggerLongPress(_1: true);
			}
			return true;
		}
		return false;
	}

	public void SetButtonClickListener(string _1, Action<UIControllerBase> _1)
	{
		if (!SetButtonExEvent(_1, EButtonEventId.Click, _1))
		{
			if (m_buttonClickListenerDict == null)
			{
				m_buttonClickListenerDict = new Dictionary<string, Action<UIControllerBase>>();
			}
			m_buttonClickListenerDict.set_Item(_1, _1);
		}
	}

	public void SetButtonDoubleClickListener(string _1, Action<UIControllerBase> _1)
	{
		SetButtonExEvent(_1, EButtonEventId.DoubleClick, _1);
	}

	public void SetButtonLongPressStartListener(string _1, Action<UIControllerBase> _1)
	{
		SetButtonExEvent(_1, EButtonEventId.LongPressStart, _1, _1: true);
	}

	public void SetButtonLongPressingListener(string _1, Action<UIControllerBase> _1)
	{
		SetButtonExEvent(_1, EButtonEventId.LongPressing, _1, _1: true);
	}

	public void SetButtonLongPressEndListener(string _1, Action<UIControllerBase> _1)
	{
		SetButtonExEvent(_1, EButtonEventId.LongPressEnd, _1, _1: true);
	}

	private void OnToggleValueChanged(Toggle _1, string _1, bool _1)
	{
		if (m_toggleValueChangedListenerDict != null && m_toggleValueChangedListenerDict.TryGetValue(_1, out var value))
		{
			value?.Invoke(this, _1);
		}
	}

	public void SetToggleValueChangedListener(string _1, Action<UIControllerBase, bool> _1)
	{
		if (m_toggleValueChangedListenerDict == null)
		{
			m_toggleValueChangedListenerDict = new Dictionary<string, Action<UIControllerBase, bool>>();
		}
		m_toggleValueChangedListenerDict.set_Item(_1, _1);
	}

	public void SetToggleValueChangedListener(string[] _1, Action<UIControllerBase, bool> _1)
	{
		foreach (string key in _1)
		{
			if (m_toggleValueChangedListenerDict == null)
			{
				m_toggleValueChangedListenerDict = new Dictionary<string, Action<UIControllerBase, bool>>();
			}
			m_toggleValueChangedListenerDict.set_Item(key, _1);
		}
	}

	protected virtual void OnDestroy()
	{
		Type type = GetType();
		if (!(type.GetField("m_luaObjHelper", BindingFlags.Instance | BindingFlags.NonPublic) != null))
		{
			return;
		}
		do
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				if ((object)fieldInfo.FieldType != null)
				{
					fieldInfo.SetValue(this, null);
				}
			}
			type = type.BaseType;
		}
		while (type != typeof(UIControllerBase).BaseType);
	}

	public override string ToString()
	{
		return $"{base.ToString()}:{m_ctrlName}";
	}
}
