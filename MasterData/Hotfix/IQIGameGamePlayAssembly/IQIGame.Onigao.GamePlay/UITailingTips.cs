using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UITailingTips : UIBaseWindow
{
	protected class UIB_UITailingTips
	{
		public GameObject game { get; protected set; }

		public GameObject quit { get; protected set; }

		public GameObject confirmQuit { get; protected set; }

		public ExText txtTitle { get; protected set; }

		public ExText txtStart { get; protected set; }

		public ExButton btnStartCancel { get; protected set; }

		public ExButton btnStartConfirm { get; protected set; }

		public ExText txtQuit { get; protected set; }

		public ExText txtQuitContent { get; protected set; }

		public ExButton btnQuitCancel { get; protected set; }

		public ExButton btnQuitConfirm { get; protected set; }

		public ExButton btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("game", out var value);
			game = value;
			__binding.TryGetVariableValue<GameObject>("quit", out var value2);
			quit = value2;
			__binding.TryGetVariableValue<GameObject>("confirmQuit", out var value3);
			confirmQuit = value3;
			__binding.TryGetVariableValue<ExText>("txtTitle", out var value4);
			txtTitle = value4;
			__binding.TryGetVariableValue<ExText>("txtStart", out var value5);
			txtStart = value5;
			__binding.TryGetVariableValue<ExButton>("btnStartCancel", out var value6);
			btnStartCancel = value6;
			__binding.TryGetVariableValue<ExButton>("btnStartConfirm", out var value7);
			btnStartConfirm = value7;
			__binding.TryGetVariableValue<ExText>("txtQuit", out var value8);
			txtQuit = value8;
			__binding.TryGetVariableValue<ExText>("txtQuitContent", out var value9);
			txtQuitContent = value9;
			__binding.TryGetVariableValue<ExButton>("btnQuitCancel", out var value10);
			btnQuitCancel = value10;
			__binding.TryGetVariableValue<ExButton>("btnQuitConfirm", out var value11);
			btnQuitConfirm = value11;
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value12);
			btnCancel = value12;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value13);
			btnConfirm = value13;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UITailingTips",
		parentPath = "NpcTailing",
		layer = EUILayer.Normal
	};

	private Action _startAction;

	private int _viewType;

	private int _cid;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UITailingTips ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UITailingTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_TailingTips uD_TailingTips)
		{
			_startAction = uD_TailingTips.startAction;
			ShowView(uD_TailingTips);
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
		ui.btnStartCancel.onClick.AddListener(OnClickClose);
		ui.btnCancel.onClick.AddListener(OnClickCancelQuit);
		ui.btnQuitCancel.onClick.AddListener(OnClickCancelQuit);
		ui.btnStartConfirm.onClick.AddListener(OnClickStart);
		ui.btnQuitConfirm.onClick.AddListener(OnClickQuit);
		ui.btnConfirm.onClick.AddListener(OnClickConfirmQuit);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void ShowView(UD_TailingTips data)
	{
		_cid = data.cid;
		_viewType = data.viewType;
		ui.game.SetActive(data.viewType == 1);
		ui.quit.SetActive(data.viewType == 2);
		ui.confirmQuit.SetActive(data.viewType == 3);
		if (data.viewType == 1)
		{
			CfgLevelPlayTailAfter cfgLevelPlayTailAfter = TableCenter.levelPlayTailAfter.Get(data.cid);
			ui.txtTitle.text = cfgLevelPlayTailAfter.StartTaskTitle;
			ui.txtStart.text = cfgLevelPlayTailAfter.StartTaskName;
		}
		else if (data.viewType == 2)
		{
			CfgLevelPlayTailAfter cfgLevelPlayTailAfter2 = TableCenter.levelPlayTailAfter.Get(data.cid);
			ui.txtTitle.text = cfgLevelPlayTailAfter2.AbandonQuestTitle;
			ui.txtQuit.text = cfgLevelPlayTailAfter2.AbandonTaskName;
			ui.txtQuitContent.text = cfgLevelPlayTailAfter2.AbandonQuestMessage;
		}
		else
		{
			ui.txtTitle.text = "提示";
		}
	}

	private void OnClickCancelQuit()
	{
		if (_viewType == 2)
		{
			MsgDispatcher.Broadcast(MsgEventType.TailingGamePause, arg1: false);
			Close();
		}
		else
		{
			Close();
			OpenUIAsync<UITailingGameEnd>(UD_TailingGameEnd.Create(_cid)).Forget();
		}
	}

	private void OnClickClose()
	{
		Close();
	}

	private void OnClickQuit()
	{
		ui.quit.SetActive(value: false);
		ui.confirmQuit.SetActive(value: true);
	}

	private void OnClickConfirmQuit()
	{
		MsgDispatcher.Broadcast(MsgEventType.TailingGameExit, arg1: false);
		Close();
	}

	private void OnClickStart()
	{
		_startAction?.Invoke();
		Close();
	}
}
