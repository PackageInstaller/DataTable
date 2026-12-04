using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIQuestChapterStart : UIInteractTaskWindow<int>
{
	protected class UIB_UIQuestChapterStart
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
		prefabName = "UIQuestChapterStart",
		layer = EUILayer.Normal
	};

	private uint _timer;

	private UIN_QuestChapterPopView _popView;

	private int _showVersion;

	private bool _isLoadingView;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIQuestChapterStart ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIQuestChapterStart();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_QuestChapterStart uD_QuestChapterStart = data as UD_QuestChapterStart;
		Refresh(uD_QuestChapterStart.cfgQuestChapter).Forget();
	}

	protected override void OnHide()
	{
		ClearView();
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
		ClearView();
	}

	private async UniTask Refresh(CfgQuestChapter cfgQuestChapter)
	{
		int version = ClearView();
		while (_isLoadingView && IsCurrentShow(version))
		{
			await UniTask.Yield();
		}
		if (!IsCurrentShow(version))
		{
			return;
		}
		_isLoadingView = true;
		try
		{
			string popViewPath = APIUIQuestChapterStart.GetPopViewPath(cfgQuestChapter.PopupPrefab.get_Item(0));
			UIN_QuestChapterPopView uIN_QuestChapterPopView = await InitChildNodeAsync<UIN_QuestChapterPopView>(popViewPath, ui.viewRoot, showFollowParent: true);
			if (!IsCurrentShow(version))
			{
				if (uIN_QuestChapterPopView != null)
				{
					DestroyChildNode(uIN_QuestChapterPopView);
				}
				return;
			}
			if (uIN_QuestChapterPopView == null)
			{
				CallTaskComplete(isOK: false, 0);
				return;
			}
			_popView = uIN_QuestChapterPopView;
			uIN_QuestChapterPopView.Show(cfgQuestChapter);
			if (IsCurrentShow(version))
			{
				ui.btnClose.interactable = true;
				StartCloseCountdown(version).Forget();
			}
		}
		catch (Exception ex)
		{
			if (!(ex is OperationCanceledException))
			{
				LogGame.LogException(ex);
			}
			if (IsCurrentShow(version))
			{
				CallTaskComplete(isOK: false, 0);
			}
		}
		finally
		{
			_isLoadingView = false;
		}
	}

	private bool IsCurrentShow(int version)
	{
		if (version == _showVersion && isActive)
		{
			return !isDisposed;
		}
		return false;
	}

	private int ClearView()
	{
		int result = ++_showVersion;
		ui.btnClose.interactable = false;
		uint timer = _timer;
		_timer = 0u;
		UIN_QuestChapterPopView popView = _popView;
		_popView = null;
		if (timer != 0)
		{
			timer.StopTimer();
		}
		if (popView != null)
		{
			DestroyChildNode(popView);
		}
		return result;
	}

	private async UniTaskVoid StartCloseCountdown(int version)
	{
		try
		{
			uint timer = (_timer = ManagerCenter.Timer.StartOneTimer(2f));
			await timer.AwaitTimer();
			if (IsCurrentShow(version) && _timer == timer)
			{
				_timer = 0u;
				CallTaskComplete(isOK: true, 0);
			}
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
