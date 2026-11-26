using System;
using Azur.Gameplay.Log;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LTMPInputField : TMP_InputField, ILNavigation
{
	[SerializeField]
	private bool m_ShouldBeManaged = true;

	public void SetNavigation(bool enabled)
	{
		Navigation navigation = base.navigation;
		navigation.mode = (enabled ? Navigation.Mode.Automatic : Navigation.Mode.None);
		base.navigation = navigation;
	}

	public void SetNavigation(Navigation nav)
	{
		navigation = nav;
	}

	public bool IsNavigationEnabled()
	{
		return navigation.mode != Navigation.Mode.None;
	}

	public void SetShouldBeManaged(bool shouldBeNavigated)
	{
		m_ShouldBeManaged = shouldBeNavigated;
	}

	public bool ShouldBeManaged()
	{
		return m_ShouldBeManaged;
	}

	public void SetAutoSubmitAfterNavigate(bool isEnabled)
	{
	}

	protected override void Awake()
	{
		base.Awake();
		onValidateInput = (OnValidateInput)Delegate.Combine(onValidateInput, new OnValidateInput(SingeLingeValidateInput));
		Navigation navigation = base.navigation;
		navigation.mode = Navigation.Mode.None;
		base.navigation = navigation;
		CloudGamingTextInputBridge.Attach(this);
	}

	protected char SingeLingeValidateInput(string text, int charIndex, char addedChar)
	{
		char c = Validate(text, charIndex, addedChar);
		if (c == '\0')
		{
			return '\0';
		}
		if (lineType == LineType.SingleLine && (c == '\n' || c == '\r'))
		{
			return '\0';
		}
		return c;
	}

	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		WindowsIMEGuard.NotifyInputFieldSelected(GetInstanceID());
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		WindowsIMEGuard.NotifyInputFieldWillDeselect(GetInstanceID());
		base.OnDeselect(eventData);
	}

	protected override void OnDisable()
	{
		WindowsIMEGuard.NotifyInputFieldDeactivated(GetInstanceID());
		base.OnDisable();
	}

	protected override void OnDestroy()
	{
		try
		{
			WindowsIMEGuard.NotifyInputFieldDeactivated(GetInstanceID());
			base.OnDestroy();
		}
		catch (Exception ex)
		{
			MJLog.LogError("[LInputField] 销毁加固异常：{0}", ex.Message);
			base.OnDestroy();
		}
	}
}
