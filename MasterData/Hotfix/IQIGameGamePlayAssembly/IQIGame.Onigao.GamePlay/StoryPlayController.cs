using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.Enum;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class StoryPlayController : TController
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public StoryPlayController _003C_003E4__this;

		public int jumpCid;

		internal bool _003CShowStoryInner_003Eb__2(StoryNodeConfig x)
		{
			return x.id == jumpCid;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_1
	{
		public int nDialogCid;

		public _003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals1;

		internal UniTask _003CShowStoryInner_003Eb__0(List<int> x)
		{
			return CS_0024_003C_003E8__locals1._003C_003E4__this.RepoSystemOptionSelection(nDialogCid, x);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowStoryInner_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public StoryPlayController _003C_003E4__this;

		public StoryManager.StoryPlayParam param;

		private _003C_003Ec__DisplayClass39_1 _003C_003E8__1;

		private _003C_003Ec__DisplayClass39_0 _003C_003E8__2;

		private StoryConfig _003Cconfig_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UIStoryOpening _003CrOpeningWindow_003E5__3;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			StoryPlayController storyPlayController = _003C_003E4__this;
			bool result;
			try
			{
				if ((uint)num <= 6u)
				{
					goto IL_0062;
				}
				UniTask.Awaiter awaiter;
				if (num == 7)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_07e1;
				}
				_003C_003E8__2 = new _003C_003Ec__DisplayClass39_0();
				_003C_003E8__2._003C_003E4__this = _003C_003E4__this;
				if (!storyPlayController._stopping)
				{
					storyPlayController._starting = true;
					_003C_003E8__2.jumpCid = param.jumpCid;
					goto IL_0062;
				}
				result = true;
				goto end_IL_000e;
				IL_07e1:
				awaiter.GetResult();
				result = true;
				goto end_IL_000e;
				IL_0715:
				storyPlayController._storyTask = AutoResetUniTaskCompletionSource.Create();
				UniTask task = storyPlayController._storyTask.Task;
				if (storyPlayController.context.config.nodes.Count > 0)
				{
					int num2 = 0;
					if (_003C_003E8__2.jumpCid != 0)
					{
						num2 = storyPlayController.context.config.nodes.FindIndex((StoryNodeConfig x) => x.id == _003C_003E8__2.jumpCid);
						if (num2 < 0)
						{
							num2 = 0;
						}
					}
					storyPlayController.Show(num2).Forget();
				}
				awaiter = task.GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 7);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_07e1;
				IL_0062:
				try
				{
					Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter3;
					UniTask<bool>.Awaiter awaiter2;
					bool result2;
					switch (num)
					{
					default:
						_003C_003E8__1 = new _003C_003Ec__DisplayClass39_1();
						_003C_003E8__1.CS_0024_003C_003E8__locals1 = _003C_003E8__2;
						if (param.startDelay > 0f)
						{
							storyPlayController._startDelayTimer = Singleton<TimerManager>.Instance.StartOneTimer(param.startDelay);
							awaiter = storyPlayController._startDelayTimer.AwaitTimer().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0131;
						}
						goto IL_014e;
					case 0:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0131;
					case 1:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ee;
					case 2:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02a8;
					case 3:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0344;
					case 4:
						awaiter3 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04c4;
					case 5:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_058e;
					case 6:
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_02d5:
						if (!storyPlayController._stopping)
						{
							awaiter = Singleton<StoryManager>.Instance.InitializeStoryGameObject(storyPlayController).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0344;
						}
						result = true;
						goto end_IL_0062;
						IL_04da:
						if (!storyPlayController._curSceneArea.isSceneReady)
						{
							awaiter3 = UniTask.Yield().GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__3 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
							goto IL_04c4;
						}
						if (Singleton<BattleManager>.Instance.ctrl == null && !_003Cconfig_003E5__2.dontSwitchPhasing)
						{
							storyPlayController._switchPhase = true;
							MsgDispatcher.Broadcast(MsgEventType.Story_SwitchPhasingToStageZone);
							storyPlayController._switchingPhase = true;
							awaiter2 = storyPlayController._curSceneArea.SwitchPhasing(GameScenePhasing.OnlyAreaEntity).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 5);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_058e;
						}
						goto IL_05ac;
						IL_0131:
						awaiter.GetResult();
						storyPlayController._startDelayTimer = 0u;
						if (!storyPlayController._stopping)
						{
							goto IL_014e;
						}
						result = true;
						goto end_IL_0062;
						IL_05ac:
						if (!storyPlayController._stopping && storyPlayController.context != null)
						{
							awaiter2 = storyPlayController.ShowUI(param.storyCid).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 6);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							break;
						}
						result = true;
						goto end_IL_0062;
						IL_014e:
						if (param.storyCid > 0 && TableCenter.storyDialog.Get(param.storyCid).Type != 0)
						{
							awaiter2 = ManagerCenter.UI.ShowWindowAsync<UIStoryOpening>(UD_StoryOpening.Create(param.storyCid)).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_01ee;
						}
						goto IL_02d5;
						IL_058e:
						awaiter2.GetResult();
						storyPlayController._switchingPhase = false;
						if (!storyPlayController._stopping)
						{
							goto IL_05ac;
						}
						result = true;
						goto end_IL_0062;
						IL_02a8:
						awaiter.GetResult();
						if (!storyPlayController._stopping)
						{
							ManagerCenter.UI.CloseWindow(_003CrOpeningWindow_003E5__3);
							_003CrOpeningWindow_003E5__3 = null;
							goto IL_02d5;
						}
						result = true;
						goto end_IL_0062;
						IL_0344:
						awaiter.GetResult();
						if (!storyPlayController._stopping)
						{
							_003Cconfig_003E5__2 = param.config;
							PlayableDirector playableDirector = param.playable;
							if (!playableDirector)
							{
								playableDirector = Singleton<StoryManager>.Instance.playableDirector;
							}
							if (!param.behavior)
							{
								param.behavior = Singleton<StoryManager>.Instance.behaviorFeatureComp;
							}
							Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.Story, null);
							storyPlayController.context = new StoryContext
							{
								storyCid = param.storyCid,
								storyName = param.storyName,
								conditionEntity = param.conditionEntity,
								behavior = param.behavior,
								config = _003Cconfig_003E5__2,
								playable = playableDirector,
								storyMode = param.storyMode
							};
							storyPlayController._ui = param.ui;
							if (storyPlayController._curSceneArea == null)
							{
								storyPlayController._curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
							}
							if (storyPlayController._curSceneArea != null)
							{
								goto IL_04da;
							}
							goto IL_05ac;
						}
						result = true;
						goto end_IL_0062;
						IL_01ee:
						result2 = awaiter2.GetResult();
						if (storyPlayController._stopping)
						{
							result = true;
						}
						else
						{
							_003CrOpeningWindow_003E5__3 = ManagerCenter.UI.GetEntityUI<UIStoryOpening>();
							if (result2 && _003CrOpeningWindow_003E5__3 != null)
							{
								awaiter = _003CrOpeningWindow_003E5__3.ToUniTask().GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_02a8;
							}
							LogGame.LogError($"启动剧情{param.storyCid}失败，应当是开启过程中关闭了所有UI");
							result = false;
						}
						goto end_IL_0062;
						IL_04c4:
						awaiter3.GetResult();
						if (!storyPlayController._stopping)
						{
							goto IL_04da;
						}
						result = true;
						goto end_IL_0062;
					}
					bool result3 = awaiter2.GetResult();
					if (storyPlayController._stopping || storyPlayController.context == null)
					{
						result = true;
					}
					else
					{
						if (result3)
						{
							_003C_003E8__1.nDialogCid = param.storyCid;
							switch (storyPlayController.context.storyMode)
							{
							case EStoryMode.Level:
								storyPlayController.context.InitFunc(storyPlayController.RepoLevelOptionSelection);
								break;
							case EStoryMode.System:
								storyPlayController.context.InitFunc((List<int> x) => _003C_003E8__1.CS_0024_003C_003E8__locals1._003C_003E4__this.RepoSystemOptionSelection(_003C_003E8__1.nDialogCid, x));
								break;
							case EStoryMode.SoulPlot:
								storyPlayController.context.InitFunc((List<int> x) => Singleton<SoulModule>.Instance.RepoSoulStoryPlot());
								break;
							}
							_003C_003E8__1 = null;
							_003Cconfig_003E5__2 = null;
							goto IL_0715;
						}
						result = false;
					}
					end_IL_0062:;
				}
				finally
				{
					if (num < 0)
					{
						storyPlayController._starting = false;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__2 = null;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowUI_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public StoryPlayController _003C_003E4__this;

		public int storyCid;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			StoryPlayController storyPlayController = _003C_003E4__this;
			bool result2;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					if (storyPlayController._ui != null)
					{
						goto IL_00c4;
					}
					awaiter = ManagerCenter.UI.ShowWindowAsync<UIStory>().GetAwaiter();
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
				bool result = awaiter.GetResult();
				UIStory entityUI = ManagerCenter.UI.GetEntityUI<UIStory>();
				if (!storyPlayController._stopping)
				{
					if (result)
					{
						storyPlayController._ui = entityUI;
					}
					goto IL_00c4;
				}
				if (result && entityUI != null && entityUI.isActive)
				{
					ManagerCenter.UI.CloseWindow(entityUI);
				}
				result2 = false;
				goto end_IL_000e;
				IL_00c4:
				if (storyPlayController._ui == null)
				{
					LogGame.LogError($"启动剧情{storyCid}失败，应当是开启过程中关闭了所有UI");
					result2 = false;
				}
				else
				{
					storyPlayController._ui.Clear();
					if (!storyPlayController._ui.isActive)
					{
						storyPlayController._ui.Show();
					}
					result2 = true;
				}
				end_IL_000e:;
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

	public StoryContext context;

	private IGameplaySceneArea _curSceneArea;

	private bool _autoWaiting;

	private bool _switchPhase;

	private UIStory _ui;

	private bool _starting;

	private bool _stopping;

	private uint _startDelayTimer;

	private readonly Action _showLoading = () =>
	{
		Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.Story, null);
	};

	private AutoResetUniTaskCompletionSource _storyTask;

	private readonly List<UniTask> _loadTask = new List<UniTask>();

	private readonly List<UniTask> _showTask = new List<UniTask>();

	private uint _forceNextTimer;

	private CancellationTokenSource _forceNextCancel;

	private uint _autoNextTimer;

	private bool _isPlayingVideo;

	private bool _isPreparingNode;

	private bool _switchingPhase;

	public StorySceneController sceneCtrl { get; private set; }

	public StoryTimelineController timelineCtrl { get; private set; }

	public bool isStopping => _stopping;

	public UIStory curUI => _ui;

	public List<UniTask> showTask => _showTask;

	public bool TryDetachUnexpectedHiddenUI(UIStory uiStory)
	{
		if (_ui != uiStory)
		{
			return false;
		}
		_ui = null;
		return true;
	}

	public void Initialize()
	{
		timelineCtrl = new StoryTimelineController();
		sceneCtrl = new StorySceneController();
		AddSubController(timelineCtrl);
		AddSubController(sceneCtrl);
	}

	public async UniTask DisposeAsync(bool lastStory, bool settlement = true)
	{
		StopStarting();
		await BeforeDispose(lastStory, settlement);
		Dispose();
	}

	private async UniTask BeforeDispose(bool lastStory, bool settlement)
	{
		sceneCtrl.RemoveScene();
		if (_curSceneArea != null)
		{
			if (settlement && Singleton<BattleManager>.Instance.ctrl == null)
			{
				if (_switchPhase)
				{
					_switchPhase = false;
					_switchingPhase = true;
					MsgDispatcher.Broadcast(MsgEventType.Story_SwitchPhasingToMain);
					await _curSceneArea.SwitchPhasing(GameScenePhasing.Main, context.config.endMainPos, context.config.endMainRot);
					_switchingPhase = false;
					if (Singleton<StoryManager>.Instance.shutDownSync)
					{
						return;
					}
				}
				else if (_switchingPhase)
				{
					LogGame.LogError("正在切换位面同时出现多次dispose，需要检查堆栈来源");
				}
				if (lastStory && Singleton<StoryManager>.Instance.shutDownSync)
				{
					return;
				}
			}
			_curSceneArea = null;
		}
		if (_ui != null)
		{
			UIStory rUI = _ui;
			_ui = null;
			await UniTask.Yield();
			if ((rUI.isActive && !rUI.isDisposed) & lastStory)
			{
				ManagerCenter.UI.CloseWindow(rUI);
				if (Singleton<StoryManager>.Instance.shutDownSync)
				{
					return;
				}
			}
		}
		if (!lastStory || context == null)
		{
			return;
		}
		if (context.config.cameraMoveTime > 0f)
		{
			CinemachineBrain rCameraBrain = ManagerCenter.UI.MainCamera.GetComponent<CinemachineBrain>();
			if ((bool)rCameraBrain)
			{
				float oldTime = rCameraBrain.m_DefaultBlend.m_Time;
				rCameraBrain.m_DefaultBlend.m_Time = context.config.cameraMoveTime;
				Singleton<StoryManager>.Instance.storyCameraRoot.SetActive(value: false);
				await Singleton<TimerManager>.Instance.StartOneTimer(context.config.cameraMoveTime).AwaitTimer();
				rCameraBrain.m_DefaultBlend.m_Time = oldTime;
			}
		}
		else
		{
			Singleton<StoryManager>.Instance.storyCameraRoot.SetActive(value: false);
		}
	}

	private void StopStarting()
	{
		_stopping = true;
		uint startDelayTimer = _startDelayTimer;
		_startDelayTimer = 0u;
		if (startDelayTimer != 0)
		{
			startDelayTimer.StopTimer();
		}
	}

	protected override void OnDispose()
	{
		StopStarting();
		if (_isPlayingVideo)
		{
			Singleton<CommonVideoPlayManager>.Instance.StopVideo();
			_isPlayingVideo = false;
		}
		context?.Stop();
		context = null;
		StopWaitingForceNext();
		StopWaitingAutoNext();
		if (_storyTask != null)
		{
			AutoResetUniTaskCompletionSource storyTask = _storyTask;
			_storyTask = null;
			storyTask.TrySetResult();
		}
		_loadTask.Clear();
		_showTask.Clear();
	}

	public async UniTask ShowStory(StoryManager.StoryPlayParam param)
	{
		bool complete = false;
		try
		{
			complete = await ShowStoryInner(param);
		}
		catch (OperationCanceledException) when (_stopping)
		{
			complete = true;
		}
		finally
		{
			if (complete)
			{
				param.Result();
			}
			else
			{
				param.Cancel();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CShowStoryInner_003Ed__39))]
	private UniTask<bool> ShowStoryInner(StoryManager.StoryPlayParam param)
	{
		_003CShowStoryInner_003Ed__39 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.param = param;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Next()
	{
		if (!_isPlayingVideo && !_isPreparingNode && !Singleton<StoryManager>.Instance.ending)
		{
			StopWaitingForceNext();
			StopWaitingAutoNext();
			if (context?.curNode?.customConfig == null || context.curNode.customConfig.ContainsKey(EStoryNodeType.End))
			{
				End().Forget();
			}
			else if (!context.curNode.customConfig.ContainsKey(EStoryNodeType.Option) && context.curNode.directJumpID > 0)
			{
				Jump(context.curNode.directJumpID);
			}
		}
	}

	public void Jump(int id)
	{
		if (!_isPreparingNode && !Singleton<StoryManager>.Instance.ending && context != null)
		{
			int index = context.config.GetIndex(id);
			if (index >= 0)
			{
				StopWaitingForceNext();
				Show(index).Forget();
			}
		}
	}

	public void Skip()
	{
		if (_isPreparingNode || Singleton<StoryManager>.Instance.ending || context == null)
		{
			return;
		}
		int num = 0;
		StoryNodeConfig storyNodeConfig = context.curNode;
		while (storyNodeConfig != null)
		{
			if (num++ > 10000)
			{
				LogGame.LogError("剧情" + context.storyName + "当前跳过有循环跳转行为，强制跳出");
				string text = "";
				int num2 = context.history.Count;
				while (num2 > 0 && num2 > context.history.Count - 50)
				{
					text = context.config.nodes.get_Item(context.history.get_Item(num2 - 1).Item1).id + "," + text;
					num2--;
				}
				LogGame.LogError("剧情跳过异常最后50条记录[" + text + "]");
				return;
			}
			int num3 = 0;
			int num4 = -1;
			SkipWithoutBreak(storyNodeConfig);
			if (storyNodeConfig.customConfig.ContainsKey(EStoryNodeType.End))
			{
				break;
			}
			if (storyNodeConfig.customConfig.TryGetValue(EStoryNodeType.Option, out var value))
			{
				if (value is StoryNode_Option storyNode_Option)
				{
					if (storyNode_Option.stopSkip)
					{
						if (context.curNode != storyNodeConfig)
						{
							if (context.history.Count > 0)
							{
								context.history.RemoveAt(context.history.Count - 1);
							}
							Jump(storyNodeConfig.id);
						}
						return;
					}
					num4 = 0;
					context.choose.Add(num4);
					num3 = storyNode_Option.choose.get_Item(num4).jumpID;
				}
			}
			else if (storyNodeConfig.customConfig.ContainsKey(EStoryNodeType.StopSkip))
			{
				if (context.curNode != storyNodeConfig)
				{
					context.history.RemoveAt(context.history.Count - 1);
					Jump(storyNodeConfig.id);
					return;
				}
			}
			else
			{
				num3 = storyNodeConfig.directJumpID;
			}
			if (num3 > 0)
			{
				int index = context.config.GetIndex(num3);
				if (index >= 0)
				{
					context.history.Add((index, num4));
					storyNodeConfig = context.config.nodes.get_Item(index);
					continue;
				}
			}
			storyNodeConfig = null;
		}
		End().Forget();
	}

	private void SkipWithoutBreak(StoryNodeConfig node)
	{
		if (node.customConfig.TryGetValue(EStoryNodeType.Effect, out var value) && value is StoryNode_Effect storyNode_Effect && string.IsNullOrEmpty(storyNode_Effect.effect))
		{
			_ui?.HideMainEffect();
		}
	}

	public async UniTaskVoid End()
	{
		if (Singleton<StoryManager>.Instance.ending)
		{
			LogGame.LogError("剧情结束的过程中再次尝试结束剧情");
			return;
		}
		StoryContext rContext = context;
		AutoResetUniTaskCompletionSource rCurTask = null;
		if (_storyTask != null)
		{
			rCurTask = _storyTask;
			_storyTask = null;
		}
		bool bLastStory = Singleton<StoryManager>.Instance.waitingStoryCount <= 0;
		try
		{
			Singleton<StoryManager>.Instance.ending = true;
			if (bLastStory)
			{
				Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.Story, null);
			}
			await Singleton<StoryManager>.Instance.OnStoryEnd(bLastStory);
			if (bLastStory)
			{
				Singleton<LoadingModule>.Instance.EndLoading();
			}
			if (rContext != null)
			{
				await rContext.SendEnd();
			}
		}
		finally
		{
			Singleton<StoryManager>.Instance.ending = false;
		}
		rCurTask?.TrySetResult();
	}

	public bool CanSkip()
	{
		if (Singleton<StoryManager>.Instance.ending || _starting || _stopping)
		{
			return false;
		}
		if (context?.curNode?.customConfig == null)
		{
			return false;
		}
		StoryNodeConfig curNode = context.curNode;
		if (curNode.customConfig.TryGetValue(EStoryNodeType.Option, out var value) && value is StoryNode_Option { stopSkip: not false })
		{
			return false;
		}
		if (curNode.customConfig.ContainsKey(EStoryNodeType.StopSkip))
		{
			return false;
		}
		return true;
	}

	private async UniTask Show(int index)
	{
		if (context == null || Singleton<StoryManager>.Instance.ending)
		{
			return;
		}
		context.curIndex = index;
		context.history.Add((index, -1));
		StoryNodeConfig rNode = context.config.nodes.get_Item(index);
		_autoWaiting = false;
		SortedDictionary<EStoryNodeType, SerializeCustomConfig> rConfig = context.curNode.customConfig;
		StoryContext rContext = context;
		_isPreparingNode = true;
		try
		{
			await LoadBeforeShow(rConfig);
		}
		finally
		{
			_isPreparingNode = false;
		}
		if (context != rContext || _ui == null || Singleton<StoryManager>.Instance.ending)
		{
			return;
		}
		Singleton<LoadingModule>.Instance.EndLoading();
		if (context == null || _ui == null)
		{
			return;
		}
		if (rNode.forceNext > 0f)
		{
			WaitForceNext(rNode.forceNext);
		}
		List<UniTask> collection = _ui.ShowStory(rNode);
		_showTask.Clear();
		_showTask.AddRange(collection);
		OnNewNodeStart();
		foreach (KeyValuePair<EStoryNodeType, SerializeCustomConfig> item in rConfig)
		{
			SerializeCustomConfig value = item.Value;
			if (!(value is StoryNode_Timeline))
			{
				if (!(value is StoryNode_Remove3DNpc storyNode_Remove3DNpc))
				{
					if (!(value is StoryNode_Bgm { bgmType: var bgmType } storyNode_Bgm))
					{
						if (!(value is StoryNode_Video storyNode_Video))
						{
							if (!(value is StoryNode_TimelineEnd))
							{
								if (!(value is StoryNode_Audio storyNode_Audio))
								{
									if (!(value is StoryNode_StopAudio storyNode_StopAudio))
									{
										if (!(value is StoryNode_NpcIdleState storyNode_NpcIdleState))
										{
											continue;
										}
										foreach (StoryNpcIdleStateConfig state in storyNode_NpcIdleState.states)
										{
											timelineCtrl.SetNpcIdleState(state.npc, state.idleName);
										}
									}
									else
									{
										Singleton<StoryManager>.Instance.StopAudio(storyNode_StopAudio.audio);
									}
								}
								else if (storyNode_Audio.stop)
								{
									Singleton<StoryManager>.Instance.StopAudio(storyNode_Audio.audio);
								}
								else
								{
									Singleton<StoryManager>.Instance.PlayAudio(storyNode_Audio.audio);
								}
							}
							else
							{
								timelineCtrl.Stop();
							}
						}
						else
						{
							string path = "Story/" + storyNode_Video.video;
							_showTask.Add(PlayVideo(path, storyNode_Video.skipTime));
						}
					}
					else
					{
						switch (bgmType)
						{
						case StoryNode_Bgm.EStoryBgmType.Add:
							Singleton<StoryManager>.Instance.PlayBGM(storyNode_Bgm.bgm);
							break;
						case StoryNode_Bgm.EStoryBgmType.Stop:
							Singleton<StoryManager>.Instance.StopBGM(storyNode_Bgm.bgm);
							break;
						}
					}
				}
				else
				{
					timelineCtrl.RemoveNpc(storyNode_Remove3DNpc.npc);
				}
			}
			else
			{
				_showTask.Add(timelineCtrl.PlayTimeline());
			}
		}
		await UniTask.WhenAll(_showTask);
		_showTask.Clear();
		if (context != null && context != null && rConfig == context.curNode.customConfig && !Singleton<StoryManager>.Instance.ending)
		{
			if (rConfig.ContainsKey(EStoryNodeType.Video) || (rConfig.TryGetValue(EStoryNodeType.Timeline, out var value2) && !((StoryNode_Timeline)value2).stopSkip))
			{
				Next();
			}
			else if (Singleton<StoryManager>.Instance.auto && !rConfig.ContainsKey(EStoryNodeType.Option))
			{
				_autoWaiting = true;
				_autoNextTimer = Singleton<TimerManager>.Instance.StartTimer(AutoNext, context.curNode.autoWait);
			}
		}
	}

	private void AutoNext()
	{
		_autoNextTimer = 0u;
		if (_autoWaiting)
		{
			Next();
		}
	}

	private void StopWaitingAutoNext()
	{
		if (_autoNextTimer != 0)
		{
			uint autoNextTimer = _autoNextTimer;
			_autoNextTimer = 0u;
			autoNextTimer.StopTimer();
		}
		_autoWaiting = false;
	}

	private void OnNewNodeStart()
	{
		Singleton<CommonVideoPlayManager>.Instance.StopVideo();
		_isPlayingVideo = false;
	}

	public void OnOptionChoose(int index)
	{
		List<(int, int)> history = context.history;
		if (history.Count > 0)
		{
			int index2 = history.Count - 1;
			if (history.get_Item(index2).Item1 == context.curIndex)
			{
				List<(int, int)> history2 = context.history;
				index2 = history2.Count - 1;
				history2.set_Item(index2, (context.curIndex, index));
			}
		}
		context.choose.Add(index);
	}

	private async UniTask LoadScene(int sceneID, Vector3 centerPos)
	{
		if (sceneID == -1)
		{
			sceneCtrl.RemoveScene();
		}
		else if (sceneID > 0)
		{
			if (sceneCtrl.sceneID != sceneID)
			{
				await sceneCtrl.EnterScene(sceneID, centerPos);
			}
			else if (sceneCtrl.centerPos != centerPos)
			{
				sceneCtrl.RefreshCenterPos(centerPos);
			}
		}
	}

	private void WaitForceNext(float duration)
	{
		StopWaitingForceNext();
		_forceNextTimer = Singleton<TimerManager>.Instance.StartTimer(Next, duration);
	}

	private void StopWaitingForceNext()
	{
		if (_forceNextTimer != 0)
		{
			uint forceNextTimer = _forceNextTimer;
			_forceNextTimer = 0u;
			forceNextTimer.StopTimer();
		}
	}

	private async UniTask LoadBeforeShow(SortedDictionary<EStoryNodeType, SerializeCustomConfig> config)
	{
		_loadTask.Clear();
		foreach (KeyValuePair<EStoryNodeType, SerializeCustomConfig> item2 in config)
		{
			SerializeCustomConfig value = item2.Value;
			if (!(value is StoryNode_Timeline storyNode_Timeline))
			{
				if (value is StoryNode_Scene { sceneID: not 0 } storyNode_Scene)
				{
					_loadTask.Add(LoadScene(storyNode_Scene.sceneID, new Vector3(storyNode_Scene.centerPosX, storyNode_Scene.centerPosY, storyNode_Scene.centerPosZ)));
					_showLoading?.Invoke();
				}
			}
			else
			{
				UniTask item = timelineCtrl.PrepareTimelineAsset(storyNode_Timeline.timeline, _showLoading);
				timelineCtrl.stopClickToNext = storyNode_Timeline.stopClickToNext;
				_loadTask.Add(item);
			}
		}
		await UniTask.WhenAll(_loadTask);
		_loadTask.Clear();
	}

	[AsyncStateMachine(typeof(_003CShowUI_003Ed__55))]
	private UniTask<bool> ShowUI(int storyCid)
	{
		_003CShowUI_003Ed__55 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.storyCid = storyCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private UniTask RepoLevelOptionSelection(List<int> selectionIndexes)
	{
		return CLevelLogicModule.NetCore.CS_RepoStoryDialogSelection(selectionIndexes);
	}

	private UniTask RepoSystemOptionSelection(int storyCid, List<int> selectionIndexes)
	{
		return Singleton<StoryModule>.Instance.StoryEnd(storyCid, selectionIndexes);
	}

	private async UniTask PlayVideo(string path, float skipTime)
	{
		_isPlayingVideo = true;
		try
		{
			await Singleton<CommonVideoPlayManager>.Instance.PlayVideo(path, skipTime);
		}
		finally
		{
			_isPlayingVideo = false;
		}
		Singleton<CommonVideoPlayManager>.Instance.StopVideo();
	}

	private void OnDrag(Vector2 drag)
	{
		if ((bool)Singleton<StoryManager>.Instance.storyFreeVisualCamera)
		{
			Transform follow = Singleton<StoryManager>.Instance.storyFreeVisualCamera.Follow;
			float num = (0f - drag.x) * 0.7f;
			float num2 = (0f - drag.y) * -0.2f;
			Vector3 eulerAngles = follow.rotation.eulerAngles;
			eulerAngles.x = ((eulerAngles.x > 180f) ? (eulerAngles.x - 360f) : eulerAngles.x);
			eulerAngles.y = ((eulerAngles.y > 180f) ? (eulerAngles.y - 360f) : eulerAngles.y);
			float x = Mathf.Clamp(eulerAngles.x - num2, 0f, 30f);
			float y = eulerAngles.y - num;
			follow.rotation = Quaternion.Euler(x, y, 0f);
		}
	}
}
