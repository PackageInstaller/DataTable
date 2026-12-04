using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIQuestChapterEnd : UIBaseWindow
{
	protected class UIB_UIQuestChapterEnd
	{
		public ExButtonBack btnClose { get; protected set; }

		public RectTransform viewRoot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<RectTransform>("viewRoot", out var value2);
			viewRoot = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIQuestChapterEnd",
		layer = EUILayer.Normal
	};

	private uint _timer;

	private UIN_QuestChapterPopView _popView;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIQuestChapterEnd ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIQuestChapterEnd();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_QuestChapterEnd uD_QuestChapterEnd = data as UD_QuestChapterEnd;
		Refresh(uD_QuestChapterEnd.cfgQuestChapter).Forget();
	}

	protected override void OnHide()
	{
		if (_timer != 0)
		{
			_timer.StopTimer();
			_timer = 0u;
		}
		if (_popView != null)
		{
			DestroyChildNode(_popView);
			_popView = null;
		}
		ui.btnClose.interactable = false;
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(Close);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private async UniTask Refresh(CfgQuestChapter cfgQuestChapter)
	{
		ui.btnClose.interactable = false;
		string popViewPath = APIUIQuestChapterStart.GetPopViewPath(cfgQuestChapter.PopupPrefab.get_Item(1));
		_popView = await InitChildNodeAsync<UIN_QuestChapterPopView>(popViewPath, ui.viewRoot, showFollowParent: true);
		if (!isActive)
		{
			DestroyChildNode(_popView);
			_popView = null;
		}
		else
		{
			_popView.Show(cfgQuestChapter);
			StartCloseCountdown().Forget();
			ui.btnClose.interactable = true;
		}
	}

	private async UniTaskVoid StartCloseCountdown()
	{
		try
		{
			_timer = ManagerCenter.Timer.StartOneTimer(2f);
			await _timer.AwaitTimer();
			_timer = 0u;
			Close();
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}
}
