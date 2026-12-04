using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIFunctionOn : UIBaseWindow
{
	protected class UIB_UIFunctionOn
	{
		public ExText textName { get; protected set; }

		public ExText textDesc { get; protected set; }

		public ExText textAutoClose { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textName", out var value);
			textName = value;
			__binding.TryGetVariableValue<ExText>("textDesc", out var value2);
			textDesc = value2;
			__binding.TryGetVariableValue<ExText>("textAutoClose", out var value3);
			textAutoClose = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIFunctionOn",
		layer = EUILayer.Notify,
		businessType = 2
	};

	private CfgFunctionType cfgFunction;

	private Action actionOnClose;

	private float cooldown;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIFunctionOn ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIFunctionOn();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		SetData(data as UD_FunctionOn);
		ShowView();
	}

	protected override void OnHide()
	{
		actionOnClose?.Invoke();
		actionOnClose = null;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void SetData(UD_FunctionOn data)
	{
		cfgFunction = TableCenter.functionType.Get(data.functionTypeId);
		actionOnClose = data.onFormUIClose;
		cooldown = APIUIFunctionOn.CD_AutoCloseUISec;
		isUpdate = true;
	}

	private void ShowView()
	{
		ui.textName.text = cfgFunction.Name;
		ui.textDesc.text = cfgFunction.LockNotice;
		ShowAutoClose();
	}

	private void ShowAutoClose()
	{
		ui.textAutoClose.text = APIUIFunctionOn.GetAutoCloseCDStr(cooldown);
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		ShowAutoClose();
		cooldown -= dt;
		if (cooldown <= 0f)
		{
			isUpdate = false;
			Close();
		}
	}
}
