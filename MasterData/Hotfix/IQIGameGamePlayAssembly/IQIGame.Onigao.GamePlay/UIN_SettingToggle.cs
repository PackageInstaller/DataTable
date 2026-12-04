using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SettingToggle : UIBaseNode
{
	protected class UIB_UIN_SettingToggle
	{
		public ExToggle toggleOn { get; protected set; }

		public ExToggle toggleOff { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggleOn", out var value);
			toggleOn = value;
			__binding.TryGetVariableValue<ExToggle>("toggleOff", out var value2);
			toggleOff = value2;
		}
	}

	private Action<bool> _onValueChanged;

	protected UIB_UIN_SettingToggle ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SettingToggle();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.toggleOn.funcCheckIsCanClick = CanSelectToggleOn;
		ui.toggleOff.funcCheckIsCanClick = CanSelectToggleOff;
		ui.toggleOn.onValueChanged.AddListener(OnToggleOnValueChanged);
		ui.toggleOff.onValueChanged.AddListener(OnToggleOffValueChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
		_onValueChanged = null;
	}

	public void SetValue(bool value)
	{
		ui.toggleOn.isOn = value;
		ui.toggleOff.isOn = !value;
	}

	public void SetOnValueChanged(Action<bool> onValueChanged)
	{
		_onValueChanged = onValueChanged;
	}

	private bool CanSelectToggleOn(ExToggle toggle)
	{
		return !toggle.isOn;
	}

	private bool CanSelectToggleOff(ExToggle toggle)
	{
		return !toggle.isOn;
	}

	private void OnToggleOnValueChanged(bool isOn)
	{
		if (isOn)
		{
			SetValue(value: true);
			_onValueChanged?.Invoke(obj: true);
		}
	}

	private void OnToggleOffValueChanged(bool isOn)
	{
		if (isOn)
		{
			SetValue(value: false);
			_onValueChanged?.Invoke(obj: false);
		}
	}
}
