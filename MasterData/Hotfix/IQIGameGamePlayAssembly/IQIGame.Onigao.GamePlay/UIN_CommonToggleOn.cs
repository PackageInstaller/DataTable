using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonToggleOn : UIBaseNode
{
	protected class UIB_UIN_CommonToggleOn
	{
		public ExToggle toggle { get; protected set; }

		public ExText title { get; protected set; }

		public ExText titleOn { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value);
			toggle = value;
			__binding.TryGetVariableValue<ExText>("title", out var value2);
			title = value2;
			__binding.TryGetVariableValue<ExText>("titleOn", out var value3);
			titleOn = value3;
		}
	}

	private Action<int, bool> callOnValChanged;

	private int currIndex;

	protected CanvasGroup cvsGroup { get; private set; }

	protected UIB_UIN_CommonToggleOn ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonToggleOn();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.toggle.onValueChanged.AddListener(OnTogValueChanged);
		ToggleGroup toggleGroup = ui.toggle.group;
		if (toggleGroup != null && toggleGroup.allowSwitchOff)
		{
			cvsGroup = gameObject.GetOrAddComponent<CanvasGroup>();
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		callOnValChanged = null;
	}

	protected virtual void OnTogValueChanged(bool isOn)
	{
		if (cvsGroup != null)
		{
			cvsGroup.interactable = !isOn;
		}
		callOnValChanged?.Invoke(currIndex, isOn);
	}

	public void Show(int index, string label = null)
	{
		Show();
		currIndex = index;
		if (!string.IsNullOrEmpty(label))
		{
			ui.title.text = label;
			ui.titleOn.text = label;
		}
	}

	public void SetCallOnValChanged(Action<int, bool> onValChanged)
	{
		callOnValChanged = onValChanged;
	}

	public void SetDefaultIsOn(bool isOn)
	{
		Action<int, bool> action = callOnValChanged;
		callOnValChanged = null;
		SetIsOn(isOn);
		callOnValChanged = action;
	}

	public void SetIsOn(bool isOn)
	{
		ui.toggle.isOn = isOn;
	}
}
