using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_DropdownItem : UIBaseNode
{
	protected class UIB_UIN_DropdownItem
	{
		public ExToggle toggle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value);
			toggle = value;
		}
	}

	private int _index;

	protected UIB_UIN_DropdownItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public bool isOn
	{
		get
		{
			return ui.toggle.isOn;
		}
		set
		{
			ui.toggle.isOn = value;
		}
	}

	public string text { get; private set; }

	public event Action<bool, int> onValueChanged;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_DropdownItem();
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
		onValueChanged = null;
		_index = 0;
		text = null;
	}

	protected override void AddUGUIListener()
	{
		ui.toggle.onValueChanged.AddListener(OnMainToggleValueChanged);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetData(string optionText, int index)
	{
		text = optionText;
		ui.toggle.UniformlySetAllTexts(optionText);
		_index = index;
	}

	private void OnMainToggleValueChanged(bool isOn)
	{
		onValueChanged?.Invoke(isOn, _index);
	}

	public void SetIsOnNoNotify(bool isOn)
	{
		ui.toggle.SetIsOnWithoutNotify(isOn);
	}
}
