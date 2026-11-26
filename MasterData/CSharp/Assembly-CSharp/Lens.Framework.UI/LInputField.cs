using System;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LInputField", 33)]
public class LInputField : InputField, ILNavigation
{
	[SerializeField]
	private bool m_ShouldBeManaged = true;

	protected override void Awake()
	{
		base.Awake();
		Navigation navigation = base.navigation;
		navigation.mode = Navigation.Mode.None;
		base.navigation = navigation;
		CloudGamingTextInputBridge.Attach(this);
	}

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

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (isFocused)
		{
			int num = Mathf.CeilToInt(1f / textComponent.canvas.scaleFactor);
			if (caretWidth < num)
			{
				caretWidth = num;
			}
		}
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
