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

	public override void Initlize(string p1, bool p2)
	{
		base.Initlize(p1, p2);
	}

	public override void BindFields()
	{
		base.BindFields();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected override UnityEngine.Object BindFieldImpl(Type p1, string p2, AutoBindAttribute.InitState p3, string p4, string p5 = null, bool p6 = false)
	{
		UnityEngine.Object result;
		if (p1.IsSubclassOf(typeof(Selectable)))
		{
			GameObject childByPath = GetChildByPath(p2);
			if (childByPath == null)
			{
				if (!p6)
				{
					Debug.LogError($"BindFields fail can not found child {p2} uictrl:{m_ctrlName}", gameObject);
				}
				return null;
			}
			Component component = childByPath.GetComponent(p1);
			if (component == null)
			{
				if (!p6)
				{
					Debug.LogError($"BindFields fail can not found comp in child path:{p2} compType:{p1.Name} ctrlName:{m_ctrlName}", gameObject);
				}
				return null;
			}
			result = component;
			switch (p3)
			{
			case AutoBindAttribute.InitState.Active:
				childByPath.SetActive(value: true);
				break;
			case AutoBindAttribute.InitState.Inactive:
				childByPath.SetActive(value: false);
				break;
			}
			switch (p1.Name)
			{
			case "Button":
			{
				Button button = component as Button;
				if (button != null)
				{
					button.onClick.AddListener(() =>
					{
						OnButtonClick(button, p4);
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
						OnButtonExClick(p4);
					});
					buttonEx.onDoubleClick.AddListener(() =>
					{
						OnButtonExDoubleClick(p4);
					});
					buttonEx.onLongPressStart.AddListener(() =>
					{
						OnButtonExLongPressStart(p4);
					});
					buttonEx.onLongPressing.AddListener(() =>
					{
						OnButtonExLongPressing(p4);
					});
					buttonEx.onLongPressEnd.AddListener(() =>
					{
						OnButtonExLongPressEnd(p4);
					});
				}
				if (!m_buttonExListenerDict.TryGetValue(p4, out var value))
				{
					value = new ButtonListenerInfo();
					m_buttonExListenerDict.Add(p4, value);
				}
				value.buttonEx = buttonEx;
				break;
			}
			case "Toggle":
			{
				Toggle toggle2 = component as Toggle;
				if (toggle2 != null)
				{
					toggle2.onValueChanged.AddListener((bool p7) =>
					{
						OnToggleValueChanged(toggle2, p4, p7);
					});
				}
				break;
			}
			case "ToggleEx":
			{
				ToggleEx toggle = component as ToggleEx;
				if (toggle != null)
				{
					toggle.onValueChanged.AddListener((bool p7) =>
					{
						OnToggleValueChanged(toggle, p4, p7);
					});
				}
				break;
			}
			}
		}
		else
		{
			result = base.BindFieldImpl(p1, p2, p3, p4, p5, p6);
		}
		return result;
	}

	[Conditional("DEBUG_LOC")]
	private void DebugDynamicLocalization(Type p1, string p2, bool p3)
	{
		if (!(p1 == typeof(Text)))
		{
			return;
		}
		GameObject childByPath = GetChildByPath(p2);
		if (childByPath == null)
		{
			if (!p3)
			{
				Debug.LogError($"BindFields fail can not found child {p2}");
			}
		}
		else if (childByPath.GetComponent(typeof(UITextLocalizationHelper)) != null)
		{
			UnityEngine.Debug.LogError($"UITextLocalizationHelper cannot be used for dynamic text {p2} Root:{gameObject.name}", childByPath);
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

	protected void OnButtonClick(Button p1, string p2)
	{
		if (m_buttonClickListenerDict != null && CheckAndUpdateCurrFrameButtonClickStateInfo() && m_buttonClickListenerDict.TryGetValue(p2, out var value))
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

	private void OnButtonExClick(string p1)
	{
		HandleButtonExEvent(p1, EButtonEventId.Click);
	}

	private void OnButtonExDoubleClick(string p1)
	{
		HandleButtonExEvent(p1, EButtonEventId.DoubleClick);
	}

	private void OnButtonExLongPressStart(string p1)
	{
		HandleButtonExEvent(p1, EButtonEventId.LongPressStart);
	}

	private void OnButtonExLongPressing(string p1)
	{
		HandleButtonExEvent(p1, EButtonEventId.LongPressing);
	}

	private void OnButtonExLongPressEnd(string p1)
	{
		HandleButtonExEvent(p1, EButtonEventId.LongPressEnd);
	}

	private bool HandleButtonExEvent(string p1, EButtonEventId p2)
	{
		if (m_buttonExListenerDict.TryGetValue(p1, out var value) && value.actions != null)
		{
			Action<UIControllerBase> action = value.actions[(int)p2];
			if (action != null)
			{
				action(this);
				return true;
			}
		}
		return false;
	}

	private bool SetButtonExEvent(string p1, EButtonEventId p2, Action<UIControllerBase> p3, bool p4 = false)
	{
		if (m_buttonExListenerDict.TryGetValue(p1, out var value))
		{
			if (value.actions == null)
			{
				value.actions = new Action<UIControllerBase>[5];
			}
			value.actions[(int)p2] = p3;
			if (p4)
			{
				value.buttonEx.SetCanTriggerLongPress(p1: true);
			}
			return true;
		}
		return false;
	}

	public void SetButtonClickListener(string p1, Action<UIControllerBase> p2)
	{
		if (!SetButtonExEvent(p1, EButtonEventId.Click, p2))
		{
			if (m_buttonClickListenerDict == null)
			{
				m_buttonClickListenerDict = new Dictionary<string, Action<UIControllerBase>>();
			}
			m_buttonClickListenerDict.set_Item(p1, p2);
		}
	}

	public void SetButtonDoubleClickListener(string p1, Action<UIControllerBase> p2)
	{
		SetButtonExEvent(p1, EButtonEventId.DoubleClick, p2);
	}

	public void SetButtonLongPressStartListener(string p1, Action<UIControllerBase> p2)
	{
		SetButtonExEvent(p1, EButtonEventId.LongPressStart, p2, p4: true);
	}

	public void SetButtonLongPressingListener(string p1, Action<UIControllerBase> p2)
	{
		SetButtonExEvent(p1, EButtonEventId.LongPressing, p2, p4: true);
	}

	public void SetButtonLongPressEndListener(string p1, Action<UIControllerBase> p2)
	{
		SetButtonExEvent(p1, EButtonEventId.LongPressEnd, p2, p4: true);
	}

	private void OnToggleValueChanged(Toggle p1, string p2, bool p3)
	{
		if (m_toggleValueChangedListenerDict != null && m_toggleValueChangedListenerDict.TryGetValue(p2, out var value))
		{
			value?.Invoke(this, p3);
		}
	}

	public void SetToggleValueChangedListener(string p1, Action<UIControllerBase, bool> p2)
	{
		if (m_toggleValueChangedListenerDict == null)
		{
			m_toggleValueChangedListenerDict = new Dictionary<string, Action<UIControllerBase, bool>>();
		}
		m_toggleValueChangedListenerDict.set_Item(p1, p2);
	}

	public void SetToggleValueChangedListener(string[] p1, Action<UIControllerBase, bool> p2)
	{
		foreach (string key in p1)
		{
			if (m_toggleValueChangedListenerDict == null)
			{
				m_toggleValueChangedListenerDict = new Dictionary<string, Action<UIControllerBase, bool>>();
			}
			m_toggleValueChangedListenerDict.set_Item(key, p2);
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
