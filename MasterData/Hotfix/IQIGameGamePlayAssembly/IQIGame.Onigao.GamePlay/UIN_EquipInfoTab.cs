using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipInfoTab : UIBaseNode
{
	protected class UIB_UIN_EquipInfoTab
	{
		public ExImage icon { get; protected set; }

		public ExImage iconOn { get; protected set; }

		public ExText title { get; protected set; }

		public ExText titleOn { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public ExButton button { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExImage>("iconOn", out var value2);
			iconOn = value2;
			__binding.TryGetVariableValue<ExText>("title", out var value3);
			title = value3;
			__binding.TryGetVariableValue<ExText>("titleOn", out var value4);
			titleOn = value4;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value5);
			dynamicRedDot = value5;
			__binding.TryGetVariableValue<ExButton>("button", out var value6);
			button = value6;
		}
	}

	private UIEquipInfoTabType _viewType;

	private Action<UIEquipInfoTabType> _onNavigateRequested;

	protected UIB_UIN_EquipInfoTab ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipInfoTab();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void AddUGUIListener()
	{
		base.AddUGUIListener();
		ui.button.onClick.AddListener(OnClickNavigate);
	}

	private void OnClickNavigate()
	{
		_onNavigateRequested?.Invoke(_viewType);
	}

	public void RegisterOnNavigateRequested(Action<UIEquipInfoTabType> onNavigateRequested)
	{
		_onNavigateRequested = onNavigateRequested;
	}

	public void SetSelected(bool isSelected)
	{
		ui.button.SetSelectState(isSelected, needNotify: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ui.dynamicRedDot.RemoveSelf();
	}

	protected override void OnDispose()
	{
		_onNavigateRequested = null;
	}

	public void Show(int index, string lab, long equipmentId)
	{
		_viewType = (UIEquipInfoTabType)index;
		Show();
		ui.title.text = lab;
		ui.titleOn.text = lab;
		SetImageSprite(ui.iconOn, APIUIEquipInfo.GetTabIconPath(isOn: true, index));
		SetImageSprite(ui.icon, APIUIEquipInfo.GetTabIconPath(isOn: false, index));
		ui.dynamicRedDot.RemoveSelf();
		switch (index)
		{
		case 1:
			ui.dynamicRedDot.Refresh(RedDotId.EquipmentUpdate, equipmentId);
			break;
		case 2:
			ui.dynamicRedDot.Refresh(RedDotId.EquipmentUpStar, equipmentId);
			break;
		}
	}
}
