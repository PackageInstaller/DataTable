using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_DevelopSettingCell : UIBaseNode
{
	protected class UIB_UIN_DevelopSettingCell
	{
		public ExText text { get; protected set; }

		public ExToggle toggle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text", out var value);
			text = value;
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value2);
			toggle = value2;
		}
	}

	private CfgDevelopSetting cfg;

	private Action<bool, CfgDevelopSetting> onOpenClose;

	protected UIB_UIN_DevelopSettingCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_DevelopSettingCell();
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
		ui.toggle.onValueChanged.AddListener(OnToggleValueChange);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(CfgDevelopSetting cfg, Action<bool, CfgDevelopSetting> funcOpenClose)
	{
		this.cfg = cfg;
		onOpenClose = null;
		ui.text.text = cfg.Name;
		bool isOn = Singleton<DevelopSettingModule>.Instance.GetIsOn(cfg.Type);
		SetToggleIsOn(isOn);
		onOpenClose = funcOpenClose;
	}

	private void OnToggleValueChange(bool value)
	{
		onOpenClose?.Invoke(value, cfg);
	}

	public void SetToggleIsOn(bool isOn)
	{
		ui.toggle.isOn = isOn;
	}
}
