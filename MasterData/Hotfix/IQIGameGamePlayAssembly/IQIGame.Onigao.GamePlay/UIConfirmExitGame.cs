using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIConfirmExitGame : UIBaseWindow
{
	protected class UIB_UIConfirmExitGame
	{
		public ExButton btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public ExText textTitle { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public ExText textCancel { get; protected set; }

		public ExText textConfirm { get; protected set; }

		public ExText textContent { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value);
			btnCancel = value;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value2);
			btnConfirm = value2;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value3);
			textTitle = value3;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value4);
			btnClose = value4;
			__binding.TryGetVariableValue<ExText>("textCancel", out var value5);
			textCancel = value5;
			__binding.TryGetVariableValue<ExText>("textConfirm", out var value6);
			textConfirm = value6;
			__binding.TryGetVariableValue<ExText>("textContent", out var value7);
			textContent = value7;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIConfirmExitGame",
		layer = EUILayer.Pop
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIConfirmExitGame ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIConfirmExitGame();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		ShowView();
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
		ui.btnClose.onClick.AddListener(OnClickClose);
		ui.btnCancel.onClick.AddListener(OnClickClose);
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void ShowView()
	{
		CfgNotice cfgNotice = TableCenter.notice.Get(NoticeConstant.ID_EXIT_GAME);
		ui.textTitle.text = cfgNotice.Title;
		ui.textContent.text = cfgNotice.Describe;
		ui.textCancel.text = cfgNotice.ButtonText1;
		ui.textConfirm.text = cfgNotice.ButtonText2;
	}

	private void OnClickClose()
	{
		Close();
	}

	private void OnClickConfirm()
	{
		Application.Quit();
	}
}
