using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIActivityTips : UIBaseWindow
{
	protected class UIB_UIActivityTips
	{
		public ExText textDes { get; protected set; }

		public ExButton button { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textDes", out var value);
			textDes = value;
			__binding.TryGetVariableValue<ExButton>("button", out var value2);
			button = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIActivityTips",
		parentPath = "Activity",
		layer = EUILayer.Normal
	};

	public override IUICreateConfig createConfig => _createConfig;

	private UD_ActivityTips uD_ActivityTips => _data as UD_ActivityTips;

	protected UIB_UIActivityTips ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIActivityTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		Refresh();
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
		ui.button.onClick.AddListener(onButtonClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void Refresh()
	{
		string text = uD_ActivityTips?.msg;
		if (!string.IsNullOrEmpty(text))
		{
			ui.textDes.text = text;
		}
	}

	private void onButtonClick()
	{
		Close();
	}
}
