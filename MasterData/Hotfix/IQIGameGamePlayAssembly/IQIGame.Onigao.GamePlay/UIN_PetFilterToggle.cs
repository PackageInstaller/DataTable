using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetFilterToggle : UIBaseNode
{
	protected class UIB_UIN_PetFilterToggle
	{
		public ExToggle toggle { get; protected set; }

		public ExText title { get; protected set; }

		public ExText titleOn { get; protected set; }

		public ExImage icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value);
			toggle = value;
			__binding.TryGetVariableValue<ExText>("title", out var value2);
			title = value2;
			__binding.TryGetVariableValue<ExText>("titleOn", out var value3);
			titleOn = value3;
			__binding.TryGetVariableValue<ExImage>("icon", out var value4);
			icon = value4;
		}
	}

	private Action<int, bool> callOnValChanged;

	private int currIndex;

	protected UIB_UIN_PetFilterToggle ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetFilterToggle();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.toggle.onValueChanged.AddListener(OnTogValueChanged);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		callOnValChanged = null;
	}

	protected void OnTogValueChanged(bool isOn)
	{
		callOnValChanged?.Invoke(currIndex, isOn);
	}

	public void Show(int index, string label, string imageUrl)
	{
		Show();
		currIndex = index;
		ui.title.text = label;
		ui.titleOn.text = label;
		SetImageSprite(ui.icon, imageUrl);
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
