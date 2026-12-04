using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UISettingTime : UIBaseWindow
{
	protected class UIB_UISettingTime
	{
		public ExButton button_Close { get; protected set; }

		public GameObject setting_Time { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<GameObject>("setting_Time", out var value2);
			setting_Time = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UISettingTime",
		layer = EUILayer.Normal
	};

	private UIN_TimeSetting _timeSetting;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UISettingTime ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UISettingTime();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_timeSetting = InitChildNode<UIN_TimeSetting>(ui.setting_Time, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.AddClickEvent(Close);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}
}
