using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIDailyActivityTips : UIBaseWindow
{
	protected class UIB_UIDailyActivityTips
	{
		public ExText TextContent { get; protected set; }

		public ExButton button_Close { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("TextContent", out var value);
			TextContent = value;
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value2);
			button_Close = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIDailyActivityTips",
		layer = EUILayer.Normal
	};

	public override IUICreateConfig createConfig => _createConfig;

	private UD_UIDailyActivityTips _ud => _data as UD_UIDailyActivityTips;

	protected UIB_UIDailyActivityTips ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIDailyActivityTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshUI();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnCloseBtnClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void RefreshUI()
	{
		string description = _ud.description;
		if (!string.IsNullOrEmpty(description))
		{
			ui.TextContent.text = description;
		}
	}

	private void OnCloseBtnClick()
	{
		Close();
	}
}
