using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;

namespace IQIGame.Onigao.GamePlay;

public class UITailingGameEnd : UIEntityWindow
{
	protected class UIB_UITailingGameEnd
	{
		public ExButton btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public ExText textTitle { get; protected set; }

		public ExText textInfo { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value);
			btnCancel = value;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value2);
			btnConfirm = value2;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value3);
			textTitle = value3;
			__binding.TryGetVariableValue<ExText>("textInfo", out var value4);
			textInfo = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UITailingGameEnd",
		parentPath = "NpcTailing",
		layer = EUILayer.Pop
	};

	private int _cid;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UITailingGameEnd ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UITailingGameEnd();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_TailingGameEnd uD_TailingGameEnd)
		{
			CfgLevelPlayTailAfter cfgLevelPlayTailAfter = TableCenter.levelPlayTailAfter.Get(uD_TailingGameEnd.cid);
			_cid = uD_TailingGameEnd.cid;
			ui.textInfo.text = cfgLevelPlayTailAfter.EventEndMessage;
		}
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
		ui.btnCancel.onClick.AddListener(OnClickCancel);
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickCancel()
	{
		Close();
		OpenUIAsync<UITailingTips>(UD_TailingTips.Create(3, _cid));
	}

	private void OnClickConfirm()
	{
		Close();
		MsgDispatcher.Broadcast(MsgEventType.TailingGameRestart);
	}
}
