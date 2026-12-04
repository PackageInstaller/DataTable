using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIInteractOption : UIEntityWindow
{
	public enum ResultType
	{
		DefaultInteract,
		Quest,
		StoryDialog
	}

	public struct Result
	{
		public ResultType type;

		public int index;

		public bool isCanceled;
	}

	protected class UIB_UIInteractOption
	{
		public GameObject OptionItemSrc { get; protected set; }

		public RectTransform ItemContainer { get; protected set; }

		public ExButton closeBtn { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("OptionItemSrc", out var value);
			OptionItemSrc = value;
			__binding.TryGetVariableValue<RectTransform>("ItemContainer", out var value2);
			ItemContainer = value2;
			__binding.TryGetVariableValue<ExButton>("closeBtn", out var value3);
			closeBtn = value3;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowOptions_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Result> _003C_003Et__builder;

		public UIInteractOption _003C_003E4__this;

		public List<int> questList;

		public List<int> dialogList;

		public bool showDefaultInteract;

		public TViewEntity interactEntity;

		public CfgEntityInteractType interactCfg;

		public Vector3 worldRootPos;

		private Result _003Cresult_003E5__2;

		private UniTask<(ResultType, int)>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIInteractOption uIInteractOption = _003C_003E4__this;
			Result result2;
			try
			{
				if (num != 0)
				{
					uIInteractOption._completeTaskSource = AutoResetUniTaskCompletionSource<(ResultType, int)>.Create();
					uIInteractOption._curItems.Clear();
					for (int i = 0; i < questList.Count; i++)
					{
						CfgQuest cfgQuest = TableCenter.quest.Get(questList.get_Item(i));
						string text = (string.IsNullOrEmpty(cfgQuest.Name) ? "<color=red>Quest.Name</color>" : cfgQuest.Name);
						uIInteractOption.AddOptionItem(ResultType.Quest, i, text, uIInteractOption._callTaskComplete, (int)cfgQuest.Type);
					}
					bool flag = false;
					for (int j = 0; j < dialogList.Count; j++)
					{
						CfgStoryDialog cfgStoryDialog = TableCenter.storyDialog.Get(dialogList.get_Item(j));
						string text2 = (string.IsNullOrEmpty(cfgStoryDialog.NpcSelectionName) ? "<color=red>StoryDialog.NpcSelectionName</color>" : cfgStoryDialog.NpcSelectionName);
						flag |= cfgStoryDialog.QuestType != 0;
						uIInteractOption.AddOptionItem(ResultType.StoryDialog, j, text2, uIInteractOption._callTaskComplete, cfgStoryDialog.QuestType);
					}
					if (showDefaultInteract)
					{
						int questType = ((questList.Count == 0 && !flag) ? GetTrackingQuestType(interactEntity) : 0);
						uIInteractOption.AddOptionItem(ResultType.DefaultInteract, -1, interactCfg.Name, uIInteractOption._callTaskComplete, questType, interactCfg.OptionIcon_fullPath);
					}
					Vector2 vector = ManagerCenter.UI.World2UIPosition(worldRootPos);
					uIInteractOption.ui.ItemContainer.localPosition = vector;
					_003Cresult_003E5__2 = default;
				}
				try
				{
					UniTask<(ResultType, int)>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = uIInteractOption._completeTaskSource.Task.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					(ResultType, int) result = awaiter.GetResult();
					ResultType item = result.Item1;
					int item2 = result.Item2;
					_003Cresult_003E5__2.type = item;
					_003Cresult_003E5__2.index = item2;
					uIInteractOption.Close();
				}
				catch (OperationCanceledException)
				{
					_003Cresult_003E5__2.type = ResultType.DefaultInteract;
					_003Cresult_003E5__2.index = 0;
					_003Cresult_003E5__2.isCanceled = true;
				}
				catch (Exception e)
				{
					_003Cresult_003E5__2.type = ResultType.DefaultInteract;
					_003Cresult_003E5__2.index = 0;
					_003Cresult_003E5__2.isCanceled = true;
					LogGame.LogException(e);
				}
				result2 = _003Cresult_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIInteractOption",
		layer = EUILayer.Main,
		businessType = 1
	};

	private UIItemPool<UIN_InteractOptionItem> _optionItemPool;

	private List<UIN_InteractOptionItem> _curItems = new List<UIN_InteractOptionItem>();

	private AutoResetUniTaskCompletionSource<(ResultType, int)> _completeTaskSource;

	private Action<ResultType, int> _callTaskComplete;

	protected UIB_UIInteractOption ui { get; set; }

	public override IUICreateConfig createConfig => _createConfig;

	private UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIInteractOption();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_callTaskComplete = CallTaskComplete;
		_optionItemPool = InitPool<UIN_InteractOptionItem>(ui.OptionItemSrc);
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
		if (_completeTaskSource != null)
		{
			AutoResetUniTaskCompletionSource<(ResultType, int)> completeTaskSource = _completeTaskSource;
			_completeTaskSource = null;
			completeTaskSource.TrySetCanceled();
		}
		foreach (UIN_InteractOptionItem curItem in _curItems)
		{
			_optionItemPool.HideOne(curItem);
		}
	}

	[AsyncStateMachine(typeof(_003CShowOptions_003Ed__20))]
	public UniTask<Result> ShowOptions(List<int> questList, List<int> dialogList, CfgEntityInteractType interactCfg, Vector3 worldRootPos, bool showDefaultInteract, TViewEntity interactEntity)
	{
		_003CShowOptions_003Ed__20 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<Result>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.questList = questList;
		stateMachine.dialogList = dialogList;
		stateMachine.interactCfg = interactCfg;
		stateMachine.worldRootPos = worldRootPos;
		stateMachine.showDefaultInteract = showDefaultInteract;
		stateMachine.interactEntity = interactEntity;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static int GetTrackingQuestType(TViewEntity interactEntity)
	{
		List<QuestEntityForMap> list = ListPool<QuestEntityForMap>.Get();
		try
		{
			GameScenePlayUtil.GetQuestTrackEntitiesInCurRegion(list, includeArea: false);
			foreach (QuestEntityForMap item in list)
			{
				if (item.entity == interactEntity)
				{
					return (int)TableCenter.quest.Get(item.mainQuestCid).Type;
				}
			}
			return 0;
		}
		finally
		{
			foreach (QuestEntityForMap item2 in list)
			{
				ClassPool<QuestEntityForMap>.Put(item2);
			}
			ListPool<QuestEntityForMap>.Put(list);
		}
	}

	private void AddOptionItem(ResultType type, int index, string text, Action<ResultType, int> onClick, int questType, string defaultInteractCustomIcon = null)
	{
		UIN_InteractOptionItem one = _optionItemPool.GetOne();
		one.SetData(type, index, text, onClick, questType, defaultInteractCustomIcon);
		one.gameObject.transform.SetParent(ui.ItemContainer, worldPositionStays: false);
		_curItems.Add(one);
	}

	private void CallTaskComplete(ResultType type, int index)
	{
		if (_completeTaskSource != null)
		{
			AutoResetUniTaskCompletionSource<(ResultType, int)> completeTaskSource = _completeTaskSource;
			_completeTaskSource = null;
			completeTaskSource.TrySetResult((type, index));
		}
	}

	protected override void AddUGUIListener()
	{
		ui.closeBtn.AddClickEvent(OnClickCloseBtn);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<float>(MsgEventType.PlayerEntityStartMove, OnEntityStartMove);
	}

	private void OnClickCloseBtn()
	{
		Close();
	}

	private void OnEntityStartMove(float stickPower)
	{
		Close();
	}

	protected override void OnDispose()
	{
	}
}
