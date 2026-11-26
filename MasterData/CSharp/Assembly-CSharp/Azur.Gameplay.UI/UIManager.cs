using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Asset.GO;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.WebView;
using MJUnionSDK;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Rendering.Azur;
using UnityEngine.UI;
using XLua;

namespace Azur.Gameplay.UI;

public class UIManager : Singleton<UIManager>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass78_0
	{
		public string pageName;

		public UIOpenData openData;

		public int curId;

		internal void _003CDoOpenAsync_003Eb__0(FunctionJumpAction action)
		{
			OnJumpOpenConfig(action, pageName, openData);
		}

		internal void _003CDoOpenAsync_003Eb__1(BlockedReason reason)
		{
			OnJumpOpenBlocked(reason, curId, openData);
		}

		internal bool _003CDoOpenAsync_003Eb__2(Page p)
		{
			if (p.config.mode == EUIMode.Exclusive)
			{
				return p.name != openData.config.name;
			}
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDoOpenAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIOpenData openData;

		private _003C_003Ec__DisplayClass78_0 _003C_003E8__1;

		private bool _003Cresult_003E5__2;

		private UIGroupBase _003Cgroup_003E5__3;

		private bool _003CtempSkipForbidInput_003E5__4;

		private object _003C_003E7__wrap4;

		private int _003C_003E7__wrap5;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_024d;
				}
				UniTask.Awaiter awaiter;
				if (num == 1)
				{
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03fa;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass78_0();
				_003C_003E8__1.openData = openData;
				_003C_003E8__1.pageName = _003C_003E8__1.openData.config.name;
				_003C_003E8__1.curId = GetFuncJumpId(_003C_003E8__1.pageName);
				bool flag = false;
				if (_003C_003E8__1.curId == -1)
				{
					goto IL_012d;
				}
				flag = !FunctionJumpManager.Instance.IsActive(_003C_003E8__1.curId);
				if (FunctionJumpManager.Instance.Open(_003C_003E8__1.curId, (FunctionJumpAction action) =>
				{
					OnJumpOpenConfig(action, _003C_003E8__1.pageName, _003C_003E8__1.openData);
				}, (BlockedReason reason) =>
				{
					OnJumpOpenBlocked(reason, _003C_003E8__1.curId, _003C_003E8__1.openData);
				}))
				{
					goto IL_012d;
				}
				InvokeCallback(_003C_003E8__1.openData.callback, result: false);
				if (_003C_003E8__1.openData.options != null && _003C_003E8__1.openData.options.objIndex != 0)
				{
					ClassManager.Free(_003C_003E8__1.openData.options);
				}
				result = false;
				goto end_IL_0007;
				IL_024d:
				try
				{
					try
					{
						UniTask<bool>.Awaiter awaiter2;
						if (num != 0)
						{
							if (_003Cgroup_003E5__3.config.openMask && !_003CtempSkipForbidInput_003E5__4)
							{
								InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.UILoading);
								SetGloableMaskEnable(_003C_003E8__1.openData.config.name, enable: true);
								isOpenPageProcessing = true;
							}
							awaiter2 = _003Cgroup_003E5__3.OpenAsync(_003C_003E8__1.openData).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
						}
						else
						{
							awaiter2 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						bool result2 = awaiter2.GetResult();
						_003Cresult_003E5__2 = result2;
					}
					catch (Exception ex)
					{
						_003Cresult_003E5__2 = false;
						MJLog.LogError("OpenAsync exception {0} {1}", _003C_003E8__1.openData.config.name, ex.ToString(), ELogModule.UIMgr);
					}
				}
				catch (object obj)
				{
					_003C_003E7__wrap4 = obj;
				}
				InvokeCallback(_003C_003E8__1.openData.callback, _003Cresult_003E5__2);
				if (_003Cgroup_003E5__3.config.openMask && !_003CtempSkipForbidInput_003E5__4)
				{
					awaiter = UniTask.DelayFrame(1).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_03fa;
				}
				goto IL_042b;
				IL_042b:
				object obj2 = _003C_003E7__wrap4;
				if (obj2 != null)
				{
					ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
				}
				_003C_003E7__wrap4 = null;
				if (!_003Cresult_003E5__2)
				{
					Close(_003C_003E8__1.openData.config.name, null, null, igNoreAnim: true);
				}
				else
				{
					Condition_CheckAndSend(_003C_003E8__1.openData);
					UIStackGroup uIStackGroup = GetGroup(EUIGroup.Stack) as UIStackGroup;
					int memoryWeight = recorder.GetMemoryWeight();
					if (uIStackGroup.IsMemoryWeightOverLimit(memoryWeight))
					{
						AudioMiddleware middleware = m_sensor.Remove<AudioMiddleware>();
						uIStackGroup.BackToMemoryWeight(memoryWeight);
						m_sensor.Add(middleware);
					}
				}
				_003Cgroup_003E5__3 = null;
				goto IL_054e;
				IL_03fa:
				awaiter.GetResult();
				InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.UILoading);
				SetGloableMaskEnable(_003C_003E8__1.openData.config.name, enable: false);
				isOpenPageProcessing = false;
				goto IL_042b;
				IL_054e:
				result = _003Cresult_003E5__2;
				goto end_IL_0007;
				IL_012d:
				_003Cresult_003E5__2 = CheckOpen(_003C_003E8__1.openData);
				if (_003Cresult_003E5__2)
				{
					if (_003C_003E8__1.openData.config.group == EUIGroup.Stack && _003C_003E8__1.openData.config.mode == EUIMode.Exclusive)
					{
						UIGroupBase uIGroupBase = GetGroup(EUIGroup.Stack);
						if (uIGroupBase != null)
						{
							Page page = uIGroupBase.FindPage((Page p) => p.config.mode == EUIMode.Exclusive && p.name != _003C_003E8__1.openData.config.name);
							if (page != null && page.options != null && page.options.clearStackOnGoToNextStack)
							{
								MJLog.LogError("OpenAsync {0} {1}", _003C_003E8__1.openData.config.name, page.name);
								List<string> list = AzurCollectionPool<List<string>, string>.Get();
								list.Add("pageMainCity");
								BackAllWithExclusion(list);
								AzurCollectionPool<List<string>, string>.Release(list);
							}
						}
					}
					_003Cgroup_003E5__3 = GetGroup(_003C_003E8__1.openData.config.group);
					_003CtempSkipForbidInput_003E5__4 = _003C_003E8__1.pageName == "pagePlayableMain";
					_003C_003E7__wrap4 = null;
					_003C_003E7__wrap5 = 0;
					goto IL_024d;
				}
				if (flag)
				{
					FunctionJumpManager.Instance?.Close(_003C_003E8__1.curId);
				}
				InvokeCallback(_003C_003E8__1.openData.callback, result: false);
				if (_003C_003E8__1.openData.options != null && _003C_003E8__1.openData.options.objIndex != 0)
				{
					ClassManager.Free(_003C_003E8__1.openData.options);
				}
				goto IL_054e;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003COpenAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIOpenData openData;

		private UIGroupBase _003Cstack_003E5__2;

		private bool _003Csuccess_003E5__3;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result2;
			try
			{
				UniTask<bool>.Awaiter awaiter2;
				UniTask.Awaiter awaiter;
				bool result;
				ScriptablePageMode top;
				switch (num)
				{
				default:
				{
					string name = openData.config.name;
					_003Cstack_003E5__2 = GetGroup(EUIGroup.Stack);
					Page page = _003Cstack_003E5__2.GetPage(name);
					bool flag = page != null && page.config.mode == EUIMode.Coexist && name != "pageDungeonMaterialDetail" && name != "pageMainEntrustDetail";
					if ((page == null) | flag)
					{
						awaiter2 = DoOpenAsync(openData).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_00da;
					}
					UISceneManager.SuspendSceneVisibleRefresh();
					UniTask<bool> uniTask;
					try
					{
						AudioMiddleware middleware = m_sensor.Remove<AudioMiddleware>();
						bool flag2 = !IsPageInStackTop(name);
						_003Cstack_003E5__2.BackToPage(name, flag2);
						m_sensor.Add(middleware);
						if (flag2)
						{
							openData.config.resConfig.forceSync = true;
						}
						if (page.config.mode == EUIMode.Coexist)
						{
							_003Cstack_003E5__2.TransitionShowOrHideAll(showOrHide: true, null, 1);
						}
						uniTask = DoOpenAsync(openData);
					}
					finally
					{
						if (num < 0)
						{
							UISceneManager.ResumeSceneVisibleRefresh();
						}
					}
					awaiter2 = uniTask.GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_01c1;
				}
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				case 1:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c1;
				case 2:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0246;
					}
					IL_01c1:
					result = awaiter2.GetResult();
					_003Csuccess_003E5__3 = result;
					if (_003Csuccess_003E5__3)
					{
						break;
					}
					top = _003Cstack_003E5__2.top;
					if (top == null)
					{
						break;
					}
					awaiter = top.ShowOrHideAsync(showOrHide: true).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0246;
					IL_0246:
					awaiter.GetResult();
					break;
					IL_00da:
					result2 = awaiter2.GetResult();
					goto end_IL_0007;
				}
				result2 = _003Csuccess_003E5__3;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cstack_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cstack_003E5__2 = null;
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

	public static UIRecorder recorder = new UIRecorder();

	private static Dictionary<EUIGroup, UIGroupBase> m_groupMode = new Dictionary<EUIGroup, UIGroupBase>();

	private static EventAdapter<EUIStatus> m_event;

	private static List<bool> m_cubismStack;

	private static MiddlewareSensor m_sensor = new MiddlewareSensor();

	private static bool isOpenPageProcessing = false;

	private static List<string> s_tempList = new List<string>();

	private static bool s_backToRootInProgress;

	private static Action<bool> s_backToRootPendingCallback;

	private GOLoader _uiLoader;

	private Dictionary<string, AssetPreloader> _pagePreloader = new Dictionary<string, AssetPreloader>();

	private static bool m_isEscAlwaysPressed = false;

	private const string ACTION_CANCEL = "UI/Cancel";

	private static int m_pageUpdateHandlerId = 0;

	private const uint UIOpenCountConditionId = 12217u;

	private Dictionary<string, int> m_pageJumpGroup = new Dictionary<string, int>();

	private static bool m_initSafeArea;

	private static Vector2 m_customSafeAreaMargin;

	public static readonly Vector3 SceneLoadDefaultPosition = new Vector3(400f, 0f, 400f);

	private static HashSet<string> pageNamesCloseASM = new HashSet<string> { "pageHero", "pageFormationMain", "pagePet", "pageBigMap", "pageDungeonEntrustEntrance", "pageStarJourney", "pageGameAct", "pageBattlePassMain", "pagePetBox" };

	private static Dictionary<Type, Page> m_referencePool = new Dictionary<Type, Page>();

	private static bool forbidState = false;

	private static pageCommonCutInUIOptions cutinOptions = new pageCommonCutInUIOptions();

	public static bool isAsyncInstantiate = true;

	public static bool isForceSyncLoad = false;

	public static bool isAsyncLoadImage = false;

	private static HashSet<LSortingOrderFromCanvas> m_lSortingOrderList;

	public static Transform root => recorder.root;

	public static PageConfigMap pageConfigMap => recorder.configMap;

	public static GamepadConfigMap gamepadConfigMap => recorder.gamepadConfigMap;

	public static ModuleConfigMap moduleConfigMap => recorder.mouduleConfigMap;

	public static ShortCutInputMap shorCutInputMap => recorder.shorCutInputMap;

	public static LoadMiddleware loadMiddleware { get; private set; }

	public static AudioMiddleware audioMiddleware { get; private set; }

	public static LuaMiddleware luaMiddleware { get; private set; }

	public static CameraMiddleware cameraMiddleware { get; private set; }

	public static InputMiddleware inputMiddleware { get; private set; }

	public static TagMiddleware tagMiddleware { get; private set; }

	public static UIListenerMiddleware uiListenerMiddleware { get; private set; }

	public static PriorityQueueMiddleware priorityQueueMiddleware { get; private set; }

	public static GOLoader uiLoader
	{
		get
		{
			if (Singleton<UIManager>.Instance._uiLoader == null || Singleton<UIManager>.Instance._uiLoader.isDispose)
			{
				Singleton<UIManager>.Instance._uiLoader = PrefabManager.Instance.GetLoader("UILoader");
				Singleton<UIManager>.Instance._uiLoader.UpdateSetting(GOLoaderSetting.Get(10, 0, 0, 0, 20f));
			}
			return Singleton<UIManager>.Instance._uiLoader;
		}
	}

	public static int GetPageUpdateHandlerId()
	{
		return ++m_pageUpdateHandlerId;
	}

	public static void ResetPageUpdateHandlerId()
	{
		m_pageUpdateHandlerId = 0;
	}

	public static bool CheckPageInPriorityPageData(string pageName)
	{
		return priorityQueueMiddleware.IsPending(pageName);
	}

	public override void Initialize(Options options = null)
	{
		recorder.Initialize();
		m_event = EventAdapter<EUIStatus>.CreateInstance();
		m_groupMode.Add(EUIGroup.Stack, new UIStackGroup());
		m_groupMode.Add(EUIGroup.Freedom, new UIFreedomGroup());
		loadMiddleware = m_sensor.Add<LoadMiddleware>();
		audioMiddleware = m_sensor.Add<AudioMiddleware>();
		cameraMiddleware = m_sensor.Add<CameraMiddleware>();
		luaMiddleware = m_sensor.Add<LuaMiddleware>();
		inputMiddleware = m_sensor.Add<InputMiddleware>();
		tagMiddleware = m_sensor.Add<TagMiddleware>();
		uiListenerMiddleware = m_sensor.Add<UIListenerMiddleware>();
		priorityQueueMiddleware = m_sensor.Add<PriorityQueueMiddleware>();
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryFree, priorityQueueMiddleware.OnStoryFree);
		tagMiddleware.executor.onExecute = Open;
		RegisterEvent(EUIStatus.PreOpen, OnPageOpened);
		RegisterEvent(EUIStatus.Closed, OnPageClose);
		recorder.gamepadConfigMap.BindConfigEvents();
		InitPageJumpGroup();
		SetCancelActionStateChangeCheck(isEnabled: true);
		RegisterEscShortCut();
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		Singleton<ScreenAdapterManager>.GetInstance().Initialize();
	}

	public void OnPageOpened(EUIStatus state, VarList args)
	{
		string item = args.GetString(0);
		if (pageNamesCloseASM.Contains(item))
		{
			UniversalRenderPipeline.GamePlayEnterMiniScene(enable: true);
		}
	}

	public void OnPageClose(EUIStatus state, VarList args)
	{
		string text = args.GetString(0);
		if (pageNamesCloseASM.Contains(text))
		{
			UniversalRenderPipeline.GamePlayEnterMiniScene(enable: false);
		}
		if (text == "pagePlayerCard")
		{
			GetPage<PageMultiSettlementNew>("PageMultiSettlement")?.SetAlpha(1f);
			GetPage<PageMainMenu>("pageMainMenu")?.SetAlpha(1f);
		}
		if (text == "pageFullScreenWeb" || text == "pageCommonWeb")
		{
			WebViewEngineThrottle.Restore();
			GameSettingUtil.RevertMute();
		}
	}

	public override void Dispose()
	{
		if (priorityQueueMiddleware != null)
		{
			EventAdapter<EStoryEvent>.instance?.Cancel(EStoryEvent.StoryFree, priorityQueueMiddleware.OnStoryFree);
		}
		priorityQueueMiddleware?.Clear();
		uiListenerMiddleware?.ReleaseMouseControls();
		uiListenerMiddleware?.ClearCameraControl();
		UnregisterEvent(EUIStatus.PreOpen, OnPageOpened);
		UnregisterEvent(EUIStatus.Closed, OnPageClose);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		recorder.gamepadConfigMap.UnbindConfigEvents();
		ClearPageJumpGroup();
		SetCancelActionStateChangeCheck(isEnabled: false);
		RemoveEscShortCut();
		ClearAllPreloadCache();
		_uiLoader?.Dispose();
		_uiLoader = null;
	}

	public static void Enqueue(string pName, UIOptions options)
	{
		priorityQueueMiddleware.Push(pName, options);
	}

	public static void Open(string pName, UIOptions options = null, Action<bool> callback = null, bool ignoreQueue = false)
	{
		if (!ignoreQueue && TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(pName, out var _))
		{
			if (!priorityQueueMiddleware.Push(pName, options, callback))
			{
				InvokeCallback(callback, result: false);
			}
			return;
		}
		PageConfig pageConfig = GetPageConfig(pName, options);
		if (!pageConfig.isValid)
		{
			InvokeCallback(callback, result: false);
			if (options != null && options.objIndex != 0)
			{
				ClassManager.Free(options);
			}
		}
		else
		{
			Open(pageConfig, options, callback);
		}
	}

	public static void Open<T>(UIOptions options = null, Action<bool> callback = null) where T : Page
	{
		PageConfig pageConfig = GetPageConfig<T>(options);
		if (!pageConfig.isValid)
		{
			InvokeCallback(callback, result: false);
			if (options != null && options.objIndex != 0)
			{
				ClassManager.Free(options);
			}
		}
		else
		{
			Open(pageConfig, options, callback);
		}
	}

	public static void ShowOrHide(string pName, bool showOrHide, bool isTransition = true)
	{
		GetGroup(GetPageConfig(pName).group).TransitionShowOrHide(pName, showOrHide, isTransition);
	}

	private static void Open(PageConfig pageConfig, UIOptions options, Action<bool> callback)
	{
		Open(new UIOpenData
		{
			config = pageConfig,
			options = options,
			callback = callback
		});
	}

	private static void Open(UIOpenData data)
	{
		OpenAsync(data).Forget();
	}

	[AsyncStateMachine(typeof(_003COpenAsync_003Ed__77))]
	private static UniTask<bool> OpenAsync(UIOpenData openData)
	{
		_003COpenAsync_003Ed__77 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.openData = openData;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDoOpenAsync_003Ed__78))]
	private static UniTask<bool> DoOpenAsync(UIOpenData openData)
	{
		_003CDoOpenAsync_003Ed__78 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.openData = openData;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void InitPageJumpGroup()
	{
		foreach (KeyValuePair<int, TDUiPage> item in TDBaseTable<TDUiPageTable, TDUiPage, int>.GetInstance())
		{
			if (item.Value.activeGroup == 1)
			{
				string pageName = item.Value.pageName;
				if (!m_pageJumpGroup.TryAdd(pageName, item.Key))
				{
					MJLog.LogError("TDUiPageTable {0} is repeated", pageName);
				}
			}
		}
	}

	private void ClearPageJumpGroup()
	{
		m_pageJumpGroup.Clear();
	}

	private static int GetFuncJumpId(string pageName)
	{
		if (string.IsNullOrEmpty(pageName))
		{
			return -1;
		}
		if (Singleton<UIManager>.Instance.m_pageJumpGroup.ContainsKey(pageName))
		{
			return Singleton<UIManager>.Instance.m_pageJumpGroup.get_Item(pageName);
		}
		return -1;
	}

	private static string GetFuncJumpDes(int funcId)
	{
		TDUiPage data = TDBaseTable<TDUiPageTable, TDUiPage, int>.GetData(funcId);
		if (data == null)
		{
			return string.Empty;
		}
		return data.groupDes;
	}

	private static void OnJumpOpenConfig(FunctionJumpAction action, string pageName, UIOpenData openData)
	{
		action.OnInterrupted = () =>
		{
			OnJumpOpenInterrupted(pageName, openData);
		};
	}

	private static void OnJumpOpenBlocked(BlockedReason blockedReason, int id, UIOpenData openData)
	{
		ShowJumpOpenBlockedFlyMsg(blockedReason, id);
		TryInvokeRewardCloseCallback(openData.options);
	}

	private static void ShowJumpOpenBlockedFlyMsg(BlockedReason blockedReason, int id)
	{
		int num = blockedReason.Blockers.First();
		TDFunctionMutex data = TDBaseTable<TDFunctionMutexTable, TDFunctionMutex, int>.GetData(num);
		if (!(data == null) && !string.IsNullOrEmpty(data.blockedTipKey))
		{
			string funcJumpDes = GetFuncJumpDes(num);
			string funcJumpDes2 = GetFuncJumpDes(id);
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get(data.blockedTipKey, funcJumpDes, funcJumpDes2));
		}
	}

	private static void TryInvokeRewardCloseCallback(UIOptions options)
	{
		if (options is pageRewardUIOptions { closeCallBack: var action } pageRewardUIOptions2)
		{
			if (action == null)
			{
				action = pageRewardUIOptions2.callback;
			}
			action?.Invoke();
		}
		else if (options is LuaUIOptions { table: not null } luaUIOptions && luaUIOptions.table.ContainsKey("callback"))
		{
			luaUIOptions.Get<Action>("callback")?.Invoke();
		}
	}

	private static void InvokeCallback(Action<bool> callback, bool result)
	{
		try
		{
			callback?.Invoke(result);
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
		}
	}

	private static void OnJumpOpenOpen(string pageName)
	{
		WorldAdapter.ShowFlyMsg(string.Format(TDWordsTable.GetValue("ui_jumpfunction_system_ui_02"), pageName));
	}

	private static void OnJumpOpenInterrupted(string pageName, UIOpenData openData)
	{
		Close(pageName);
		TryInvokeRewardCloseCallback(openData.options);
	}

	private static void Condition_CheckAndSend(UIOpenData openData)
	{
		uint pageIDByName = TDCommonConditionOpenpageTable.GetPageIDByName(openData.config.name);
		if (pageIDByName != 0)
		{
			CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
			cSClientBehaviourRecord.key = 12217u;
			cSClientBehaviourRecord.args = new uint[2] { pageIDByName, 1u };
			TDCommonConditionOpenpage data = TDBaseTable<TDCommonConditionOpenpageTable, TDCommonConditionOpenpage, int>.GetData((int)pageIDByName);
			if (!string.IsNullOrEmpty(data.condition) && !AzurWorld.ConditionMgr.CheckCond(Singleton<TableMgr>.Instance.GetListInt(data.conditionVStr)))
			{
				DispatchEvent(EUIStatus.FirstOpen, openData.config.name);
			}
			NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord);
		}
	}

	private static bool CheckOpen(UIOpenData openData)
	{
		bool result = true;
		Type csType = openData.config.csType;
		if (typeof(ICheckable).IsAssignableFrom(csType))
		{
			if (!m_referencePool.TryGetValue(csType, out var value))
			{
				value = Activator.CreateInstance(csType) as Page;
				m_referencePool.Add(csType, value);
			}
			ICheckable obj = value as ICheckable;
			value.config = openData.config;
			result = obj.Check(openData.options);
		}
		return result;
	}

	public static void Close(string pName, UIOptions options = null, Action callback = null, bool igNoreAnim = false)
	{
		if (string.IsNullOrEmpty(pName))
		{
			CloseAsync(pName, options, igNoreAnim);
			return;
		}
		PageConfig pageConfig = GetPageConfig(pName);
		Page page = GetPage(pName);
		if (pageConfig.csType.FullName == "Azur.Gameplay.UI.LuaPage")
		{
			if (callback != null)
			{
				LuaUIOptions luaOptions = luaMiddleware.GetLuaOptions();
				luaOptions.Set("closeCallback", callback);
				options = luaOptions;
				page?.SetCloseOptions(luaOptions);
			}
			CloseAsync(pName, options, igNoreAnim);
		}
		else
		{
			page?.SetCSharpCloseCallback(callback);
			CloseAsync(pName, options, igNoreAnim);
		}
	}

	public static void Close<T>(UIOptions options = null, Action callback = null, int? cutoutTypeOverride = null) where T : Page
	{
		PageConfig pageConfig = GetPageConfig<T>();
		Page page = GetPage(pageConfig.name);
		if (pageConfig.csType?.FullName == "Azur.Gameplay.UI.LuaPage")
		{
			if (callback != null)
			{
				LuaUIOptions luaOptions = luaMiddleware.GetLuaOptions();
				luaOptions.Set("closeCallback", callback);
				options = luaOptions;
				page?.SetCloseOptions(luaOptions);
			}
			CloseAsync<T>(options, igNoreAnim: false, cutoutTypeOverride);
		}
		else
		{
			page?.SetCSharpCloseCallback(callback);
			CloseAsync<T>(options, igNoreAnim: false, cutoutTypeOverride);
		}
	}

	internal static void ClosePageFunctionJump(string pageName)
	{
		try
		{
			int funcJumpId = GetFuncJumpId(pageName);
			if (funcJumpId != -1)
			{
				FunctionJumpManager.Instance?.Close(funcJumpId);
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
		}
	}

	private static async UniTask CloseAsync(string pName, UIOptions options = null, bool igNoreAnim = false)
	{
		await CloseAsync(string.IsNullOrEmpty(pName) ? new PageConfig
		{
			group = EUIGroup.Stack
		} : GetPageConfig(pName), options, igNoreAnim);
	}

	private static async UniTask CloseAsync<T>(UIOptions options = null, bool igNoreAnim = false, int? cutoutTypeOverride = null) where T : Page
	{
		PageConfig pageConfig = GetPageConfig<T>();
		if (cutoutTypeOverride.HasValue)
		{
			pageConfig.cutoutType = cutoutTypeOverride.Value;
		}
		await CloseAsync(pageConfig, options, igNoreAnim);
	}

	private static async UniTask CloseAsync(PageConfig config, UIOptions options = null, bool igNoreAnim = false)
	{
		GraphicRaycaster closingRaycaster = (config.isValid ? GetPage(config.name) : GetTopPage(config.group))?.raycaster;
		bool prevRaycasterEnabled = closingRaycaster != null && closingRaycaster.enabled;
		if (closingRaycaster != null)
		{
			closingRaycaster.enabled = false;
		}
		try
		{
			UIGroupBase group = GetGroup(config.group);
			if (!IsPageShowed(config.name))
			{
				await group.CloseAsync(config, options, !igNoreAnim);
			}
			else
			{
				bool needWait = false;
				int cutoutType = config.cutoutType;
				if (config.group == EUIGroup.Stack)
				{
					ScriptablePageMode preTop = group.preTop;
					if (preTop != null && preTop.page.needCutback)
					{
						needWait = true;
						if (cutoutType == 0)
						{
							cutoutType = 1;
						}
					}
				}
				if (cutoutType > 0)
				{
					OpenCutin(cutoutType);
					await WaitForCutin();
				}
				await group.CloseAsync(config, options, !igNoreAnim);
				if (cutoutType > 0 && !needWait)
				{
					CloseCutin();
				}
			}
			if (SmartGC.Instance.CheckClearOnUIClose(config))
			{
				SmartGC.Instance.GCClearTiming(EGCClearTiming.UIClose);
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
		}
		finally
		{
			if (closingRaycaster != null)
			{
				closingRaycaster.enabled = prevRaycasterEnabled;
			}
		}
	}

	public static void Dequeue(string name)
	{
		priorityQueueMiddleware.Pop(name);
	}

	public static void OpenRoot(string pName, UIOptions options = null, Action<bool> callback = null, List<string> exclusionList = null)
	{
		if (exclusionList != null)
		{
			BackAllWithExclusion(exclusionList);
		}
		else
		{
			BackAll();
		}
		Open(pName, options, callback);
	}

	public static void BackAll()
	{
		AudioMiddleware middleware = m_sensor.Remove<AudioMiddleware>();
		GetGroup(EUIGroup.Stack).BackTo();
		m_sensor.Add(middleware);
	}

	public static void BackAllWithExclusion(List<string> exclusionList)
	{
		AudioMiddleware middleware = m_sensor.Remove<AudioMiddleware>();
		GetGroup(EUIGroup.Stack).BackToWithExclusion(exclusionList);
		m_sensor.Add(middleware);
	}

	public static void Lua_BackAllWithExclusion(LuaTable luaTable)
	{
		List<string> exclusionList = new List<string>();
		luaTable.ForEach((int key, string value) =>
		{
			exclusionList.Add(value);
		});
		BackAllWithExclusion(exclusionList);
	}

	public static void BackAllFree()
	{
		UIGroupBase uIGroupBase = GetGroup(EUIGroup.Freedom);
		if (uIGroupBase == null)
		{
			return;
		}
		List<Page> allPages = uIGroupBase.GetAllPages();
		foreach (Page item in allPages)
		{
			if (!UIDefine.FreedomWhiteList.Contains(item.name))
			{
				Close(item.name);
			}
		}
		allPages.Clear();
	}

	public static void BackToRoot(Action<bool> callback = null)
	{
		if (s_backToRootInProgress)
		{
			s_backToRootPendingCallback = (Action<bool>)System.Delegate.Combine(s_backToRootPendingCallback, callback);
		}
		else
		{
			BackToRootAsync(callback).Forget();
		}
	}

	private static async UniTaskVoid BackToRootAsync(Action<bool> callback)
	{
		s_backToRootInProgress = true;
		bool result = false;
		try
		{
			UIGroupBase uIGroupBase = GetGroup(EUIGroup.Stack);
			if (uIGroupBase.root != null && uIGroupBase.root == uIGroupBase.top)
			{
				result = true;
				return;
			}
			AudioMiddleware middleware = m_sensor.Remove<AudioMiddleware>();
			uIGroupBase.BackTo(1);
			m_sensor.Add(middleware);
			if (uIGroupBase.top != null)
			{
				result = await uIGroupBase.OpenAsync(new UIOpenData
				{
					config = uIGroupBase.top.config
				});
			}
		}
		finally
		{
			s_backToRootInProgress = false;
			Action<bool> action = s_backToRootPendingCallback;
			s_backToRootPendingCallback = null;
			callback?.Invoke(result);
			action?.Invoke(result);
		}
	}

	public static void BackToPageBelowFirstExclusiveAboveRoot(Action<bool> callback = null)
	{
		if (!(GetGroup(EUIGroup.Stack) is UIStackGroup uIStackGroup))
		{
			callback?.Invoke(obj: false);
			return;
		}
		AudioMiddleware middleware = m_sensor.Remove<AudioMiddleware>();
		try
		{
			uIStackGroup.BackToPageBelowFirstExclusiveAboveRoot(callback);
		}
		finally
		{
			m_sensor.Add(middleware);
		}
	}

	[Obsolete("这个方法已过时，待删除，跳转界面直接使用 UIManager.Open")]
	public static void BackToPage(string pageName, UIOptions options = null, Action<bool> callback = null)
	{
		OpenAsync(new UIOpenData
		{
			config = pageConfigMap.GetConfig(pageName),
			options = options,
			callback = callback
		}).Forget();
	}

	public static void CloseAllAbovePage(string pageName)
	{
		UIStackGroup uIStackGroup = GetGroup(EUIGroup.Stack) as UIStackGroup;
		Page page = uIStackGroup?.GetPage(pageName);
		if (page != null)
		{
			AudioMiddleware middleware = m_sensor.Remove<AudioMiddleware>();
			try
			{
				uIStackGroup.BackToPage(pageName);
			}
			finally
			{
				m_sensor.Add(middleware);
			}
			uIStackGroup.OpenAsync(new UIOpenData
			{
				config = page.config
			}).Forget();
		}
	}

	public static void CleanHidePage()
	{
		foreach (Page allPage in GetAllPages(EUIGroup.Stack))
		{
			if (allPage != null && IsPageHidden(allPage.name))
			{
				CloseInstanceAsync(allPage.name, EUIGroup.Stack);
			}
		}
		foreach (Page allPage2 in GetAllPages(EUIGroup.Freedom))
		{
			if (allPage2 != null && IsPageHidden(allPage2.name))
			{
				CloseInstanceAsync(allPage2.name, EUIGroup.Freedom);
			}
		}
	}

	private static async UniTask CloseInstanceAsync(string pName, EUIGroup type, UIOptions options = null)
	{
		PageConfig config = (string.IsNullOrEmpty(pName) ? new PageConfig
		{
			group = EUIGroup.Stack
		} : GetPageConfig(pName));
		await GetGroup(config.group).CloseInstanceAsync(config, options);
	}

	public static bool IsPageShowed(string pName)
	{
		return GetPage(pName)?.isShowed ?? false;
	}

	public static bool IsPageHidden(string pName)
	{
		return GetPage(pName)?.isHidden ?? true;
	}

	public static bool IsPageOpeningOrOpened(string pName)
	{
		Page page = GetPage(pName);
		if (page == null)
		{
			goto IL_003b;
		}
		switch (page.status)
		{
		case EUIStatus.ReqOpen:
		case EUIStatus.PreOpen:
		case EUIStatus.Opened:
		case EUIStatus.Showed:
			break;
		default:
			goto IL_003b;
		}
		bool flag = true;
		goto IL_003d;
		IL_003b:
		flag = false;
		goto IL_003d;
		IL_003d:
		if (flag)
		{
			return true;
		}
		return false;
	}

	public static bool IsPageInStackTop(string pageName)
	{
		UIGroupBase uIGroupBase = GetGroup(EUIGroup.Stack);
		if (uIGroupBase == null)
		{
			return false;
		}
		if (uIGroupBase.GetPage(pageName) == null)
		{
			return false;
		}
		if (uIGroupBase.top != null)
		{
			return uIGroupBase.top.name.Equals(pageName);
		}
		return false;
	}

	public static EUIStatus GetPageStatus(string pName)
	{
		return GetPage(pName)?.status ?? EUIStatus.None;
	}

	public static Page GetPage(string pName)
	{
		return GetGroup(GetPageConfig(pName).group).GetPage(pName);
	}

	public static T GetPage<T>(string pName) where T : Page
	{
		return GetPage(pName) as T;
	}

	public static UIGroupBase GetGroup(EUIGroup group)
	{
		return m_groupMode.get_Item(group);
	}

	public static bool HasGroup(EUIGroup group)
	{
		return m_groupMode.ContainsKey(group);
	}

	public static void ForeachGroup_Unsafe(Func<EUIGroup, UIGroupBase, bool> walk)
	{
		Dictionary<EUIGroup, UIGroupBase>.Enumerator enumerator = m_groupMode.GetEnumerator();
		while (enumerator.MoveNext() && !walk(enumerator.Current.Key, enumerator.Current.Value))
		{
		}
	}

	public static Page GetTopPage(EUIGroup groupType)
	{
		return GetGroup(groupType).top?.page;
	}

	public static Page GetPreTopPage(EUIGroup groupType)
	{
		return GetGroup(groupType).preTop?.page;
	}

	public static Page GetShowedTopPage(EUIGroup groupType)
	{
		return GetGroup(groupType).showedTop?.page;
	}

	public static List<Page> GetAllPages(EUIGroup groupType)
	{
		return GetGroup(groupType).GetAllPages();
	}

	public static int GetAllPagesCount(EUIGroup groupType)
	{
		return GetGroup(groupType).GetAllPagesCount();
	}

	public static void ForeachPage_Unsafe(Predicate<Page> walk)
	{
		bool willStop = false;
		ForeachGroup_Unsafe((EUIGroup groupType, UIGroupBase group) =>
		{
			group.ForeachPage_Unsafe((Page page) =>
			{
				willStop = walk(page);
				return willStop;
			});
			return willStop;
		});
	}

	public static void ForeachPage_Unsafe(EUIGroup groupType, Predicate<Page> walk)
	{
		GetGroup(groupType)?.ForeachPage_Unsafe(walk);
	}

	public static int GetPageCount()
	{
		int total = 0;
		ForeachGroup_Unsafe((EUIGroup type, UIGroupBase g) =>
		{
			total += g.pageCount;
			return false;
		});
		return total;
	}

	public static int GetPageCount(EUIGroup group)
	{
		return GetGroup(group)?.pageCount ?? 0;
	}

	public static Page GetRootPage(EUIGroup groupType)
	{
		return GetGroup(groupType).root?.page;
	}

	public static Page Find(EUIGroup groupType, Predicate<Page> match)
	{
		return GetGroup(groupType).FindPage(match);
	}

	public static void SetGloableMaskEnable(string pName, bool enable)
	{
		if (recorder.RefreshMask(pName, enable))
		{
			enable = recorder.maskState;
			InputMiddleware inputMiddleware = m_sensor.Get<InputMiddleware>();
			recorder.mask.ActiveTrans(enable);
			inputMiddleware.TrySetAllPlayerInput(!enable);
		}
	}

	internal static bool IsPageControlExcluded(string strPageName)
	{
		if (!(strPageName == "pageCommonCutIn"))
		{
			return strPageName == "pageBottomGamepadCuts";
		}
		return true;
	}

	public static void TriggerBehaviour(EUIStatus status, Page page)
	{
		if (page == null)
		{
			return;
		}
		m_sensor.PreTrigger(status, page);
		if (status != EUIStatus.ReqOpen)
		{
			try
			{
				UIEntityRegistry.RunBevSystem(page, status);
			}
			catch (Exception ex)
			{
				MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
			}
		}
		if (!IsPageControlExcluded(page.config.name))
		{
			m_sensor.PostTrigger(status, page);
		}
		DispatchEvent(status, page.config.name);
	}

	private static void DispatchEvent(EUIStatus eventType, string pageName)
	{
		VarList varList = VarList.Get();
		varList.AddString(pageName);
		m_event.Dispatch(eventType, varList);
		luaMiddleware.SendMsg(eventType, pageName);
	}

	public static void RegisterEvent(EUIStatus eventType, IEventDispatcher<EUIStatus>.Listener listener)
	{
		m_event.Listen(eventType, listener);
	}

	public static void UnregisterEvent(EUIStatus eventType, IEventDispatcher<EUIStatus>.Listener listener)
	{
		m_event.UnregisterEvent(eventType, listener);
	}

	public static PageConfig GetPageConfig<T>(UIOptions options = null) where T : Page
	{
		PageConfig config = pageConfigMap.GetConfig<T>();
		if (options != null)
		{
			if (options.transition.HasValue)
			{
				config.transition = options.transition.Value;
			}
			if (options.mode.HasValue)
			{
				config.mode = options.mode.Value;
			}
			if (options.controlMove.HasValue)
			{
				config.control.controlMove = options.controlMove.Value;
			}
			if (options.displayMode.HasValue)
			{
				config.displayMode = options.displayMode.Value;
			}
		}
		return config;
	}

	public static PageConfig GetPageConfig(string pName, UIOptions options = null)
	{
		PageConfig config = pageConfigMap.GetConfig(pName);
		if (options != null)
		{
			if (options.transition.HasValue)
			{
				config.transition = options.transition.Value;
			}
			if (options.mode.HasValue)
			{
				config.mode = options.mode.Value;
			}
			if (options.controlMove.HasValue)
			{
				config.control.controlMove = options.controlMove.Value;
			}
			if (options.displayMode.HasValue)
			{
				config.displayMode = options.displayMode.Value;
			}
		}
		return config;
	}

	public static bool GetPageIsControlMove(string pName)
	{
		return GetPageConfig(pName).control.controlMove;
	}

	public static UIConfigData GetUIConfigData()
	{
		return recorder.configMap.GetUIConfigData();
	}

	public static bool QueryPageType(string pName, out Type type)
	{
		return pageConfigMap.TryGetValueByKey(pName, out type);
	}

	public static void RegisterEscShortCut()
	{
		RemoveEscShortCut();
		InputManager.AddKeyListener(EInputKeyType.EBack, OnListenEsc);
	}

	public static void RemoveEscShortCut()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EBack, OnListenEsc);
	}

	public static void changeAudioState(string pageName, string s)
	{
		if (!string.IsNullOrEmpty(pageName) && pageConfigMap != null && pageConfigMap.TryUpdateAudioState(pageName, s))
		{
			Page page = GetPage(pageName);
			if (page != null && page.isShowed)
			{
				audioMiddleware?.PlayState(page);
			}
		}
	}

	public static void OnListenEsc(bool isPress)
	{
		if ((isPress || InputManager.IsEnableGamePad) && (!m_isEscAlwaysPressed || !InputManager.IsEnableGamePad) && LuaShitManager.ShortCutManager.DoFunc<bool>("getIsShortCutEscAllow") && !isOpenPageProcessing && !(UnityEngine.Object.FindAnyObjectByType<LSharedCommonAlert>() != null))
		{
			Page topPage = GetTopPage(EUIGroup.Stack);
			if (topPage != null && !topPage.GamepadEsc() && !topPage.HasBanDefaultESC() && !TryTriggerSystemEsc(topPage))
			{
				Close(topPage.name);
			}
		}
	}

	public static bool TryTriggerSystemEsc(Page page)
	{
		if (page != null)
		{
			if (page is LuaPage { scriptObject: not null } luaPage && luaPage.scriptObject.Get<LuaFunction>("escHandle") != null)
			{
				luaPage.scriptObject.DoAction("escHandle");
				return true;
			}
			if (page.SystemEsc())
			{
				return true;
			}
		}
		return false;
	}

	public static void EnableCubismMaskSetting(bool enable)
	{
		FeatureSettingManager.GetSetting<CubismMaskSetting>().isEnable = enable;
	}

	public static void pushPopUIRTStack(bool bcubism)
	{
		if (m_cubismStack == null)
		{
			m_cubismStack = new List<bool>(8);
		}
		m_cubismStack.Add(bcubism);
		EnableCubismMaskSetting(m_cubismStack.Count > 0 && m_cubismStack.get_Item(m_cubismStack.Count - 1));
	}

	public static void popUIRTStack()
	{
		if (m_cubismStack.Count > 0)
		{
			m_cubismStack.RemoveAt(m_cubismStack.Count - 1);
		}
		EnableCubismMaskSetting(m_cubismStack.Count > 0 && m_cubismStack.get_Item(m_cubismStack.Count - 1));
	}

	public static void OpenCutin(int type, bool autoClose, int tag = 1)
	{
		OpenCutin(string.Empty, type, null, autoClose, tag);
	}

	public static void OpenCutin(int type, int tag = 1)
	{
		OpenCutin(string.Empty, type, null, autoClose: false, tag);
	}

	public static void OpenCutin(int type, Action openDelayEndCallback, int tag = 1)
	{
		OpenCutin(string.Empty, type, openDelayEndCallback, autoClose: false, tag);
	}

	public static void OpenCutin(string pageName, int type, int tag = 1)
	{
		OpenCutin(pageName, type, null, autoClose: false, tag);
	}

	public static void OpenCutin(string pageName, int type, Action openDelayEndCallback, bool autoClose, int tag = 1)
	{
		if (forbidState)
		{
			forbidState = false;
			return;
		}
		pageCommonCutIn.curTag |= 1 << tag;
		if (!string.IsNullOrEmpty(pageName))
		{
			pageCommonCutIn.pageName = pageName;
		}
		if (!pageCommonCutIn.IsCutin())
		{
			pageCommonCutIn.PreCutin();
			cutinOptions.OnReset();
			cutinOptions.name = pageName;
			cutinOptions.type = type;
			cutinOptions.tag = tag;
			cutinOptions.onOpenDelayEnd = openDelayEndCallback;
			cutinOptions.autoClose = autoClose;
			Open("pageCommonCutIn", cutinOptions);
		}
	}

	public static void CloseCutin(string pageName)
	{
		if (!(pageName != pageCommonCutIn.pageName))
		{
			CloseCutin(2);
		}
	}

	public static void CloseCutin(int tag = 1)
	{
		pageCommonCutIn.curTag &= ~(1 << tag);
		if (pageCommonCutIn.curTag <= 0 && GetPage("pageCommonCutIn") is pageCommonCutIn { isShowed: not false } pageCommonCutIn2)
		{
			pageCommonCutIn2.CloseCutin();
		}
	}

	public static async UniTask WaitForCutin()
	{
		if (!pageCommonCutIn.IsCutin())
		{
			return;
		}
		pageCommonCutIn pageCutin = GetPage("pageCommonCutIn") as pageCommonCutIn;
		if (pageCutin != null)
		{
			await UniTask.WaitUntil(() => pageCutin.CutinEnd);
		}
	}

	public static void ForbidCutinOnce()
	{
		forbidState = true;
	}

	public static void OnLoginSuccess()
	{
		(GetGroup(EUIGroup.Freedom) as UIFreedomGroup)?.OnLoginSuccess();
	}

	public static void SetIsAsyncInstantiate(bool value)
	{
		isAsyncInstantiate = value;
	}

	public static void SetIsAsyncLoadImage(bool value)
	{
		isAsyncLoadImage = value;
	}

	public static AssetPreloader GetPreloader(string pageName)
	{
		if (!Singleton<UIManager>.Instance._pagePreloader.TryGetValue(pageName, out var value) || value.isDispose)
		{
			value = AssetPreloader.Create(pageName);
			value.SetOnDispose((AssetPreloader _) =>
			{
				Singleton<UIManager>.Instance._pagePreloader.Remove(pageName);
			});
			Singleton<UIManager>.Instance._pagePreloader.set_Item(pageName, value);
		}
		return value;
	}

	public static void PreloadPage(string pageName, float expireTime = 60f, Action<bool> callback = null)
	{
		if (string.IsNullOrEmpty(pageName))
		{
			callback?.Invoke(obj: false);
			return;
		}
		PageConfig pageConfig = GetPageConfig(pageName);
		if (!pageConfig.isValid)
		{
			callback?.Invoke(obj: false);
			return;
		}
		string assetRelateName = pageConfig.resConfig.assetRelateName;
		AssetPreloader preloader = GetPreloader(pageName);
		preloader.SetAutoClear(expireTime, clearAndDispose: false);
		preloader.Preload<GameObject>(assetRelateName, callback);
	}

	public static void CancelPreload(string pageName, float delay = 0f)
	{
		if (string.IsNullOrEmpty(pageName))
		{
			return;
		}
		PageConfig pageConfig = GetPageConfig(pageName);
		if (pageConfig.isValid)
		{
			_ = pageConfig.resConfig;
			if (Singleton<UIManager>.Instance._pagePreloader.TryGetValue(pageName, out var value))
			{
				value.Clear(delay);
				value.Dispose();
				Singleton<UIManager>.Instance._pagePreloader.Remove(pageName);
			}
		}
	}

	public static bool IsPreloading(string pageName)
	{
		if (string.IsNullOrEmpty(pageName))
		{
			return false;
		}
		PageConfig pageConfig = GetPageConfig(pageName);
		if (!pageConfig.isValid)
		{
			return false;
		}
		_ = pageConfig.resConfig;
		if (Singleton<UIManager>.Instance._pagePreloader.TryGetValue(pageName, out var value))
		{
			if (value.count > 0)
			{
				return !value.isLoadEnd;
			}
			return false;
		}
		return false;
	}

	public static bool IsPreloaded(string pageName)
	{
		if (string.IsNullOrEmpty(pageName))
		{
			return false;
		}
		PageConfig pageConfig = GetPageConfig(pageName);
		if (!pageConfig.isValid)
		{
			return false;
		}
		_ = pageConfig.resConfig;
		if (Singleton<UIManager>.Instance._pagePreloader.TryGetValue(pageName, out var value))
		{
			if (value.count > 0)
			{
				return value.isLoadEnd;
			}
			return false;
		}
		return false;
	}

	public static void ClearAllPreloadCache()
	{
		foreach (KeyValuePair<string, AssetPreloader> item in Singleton<UIManager>.Instance._pagePreloader)
		{
			item.Value.Clear(0f);
			item.Value.Dispose();
		}
		Singleton<UIManager>.Instance._pagePreloader.Clear();
	}

	public static bool CheckPageOcclusion(string targetPageName, string checkPageName)
	{
		Page page = GetPage(targetPageName);
		Page page2 = GetPage(checkPageName);
		if (page == null || page2 == null || page.canvas == null || page2.canvas == null)
		{
			return false;
		}
		if (page.canvas.sortingOrder != page2.canvas.sortingOrder)
		{
			return page2.canvas.sortingOrder > page.canvas.sortingOrder;
		}
		if (!Mathf.Approximately(page.gameObject.transform.localPosition.z, 0f))
		{
			MJLog.LogError("[CheckPageOcclusion] {0} localPosition z value is not 0", targetPageName, ELogModule.UIMgr);
		}
		if (!Mathf.Approximately(page2.gameObject.transform.localPosition.z, 0f))
		{
			MJLog.LogError("[CheckPageOcclusion] {0} localPosition z value is not 0", checkPageName, ELogModule.UIMgr);
		}
		Transform uIRootChildTransform = GetUIRootChildTransform(page.gameObject.transform);
		Transform uIRootChildTransform2 = GetUIRootChildTransform(page2.gameObject.transform);
		if (uIRootChildTransform == null || uIRootChildTransform2 == null)
		{
			return false;
		}
		return uIRootChildTransform2.GetSiblingIndex() > uIRootChildTransform.GetSiblingIndex();
	}

	public static Transform GetUIRootChildTransform(Transform pageTransform)
	{
		Transform transform = pageTransform;
		while (transform.parent != root)
		{
			if (transform.parent != null)
			{
				transform = transform.parent;
				continue;
			}
			return null;
		}
		return transform;
	}

	public static bool CheckPriorityQueueClean()
	{
		return priorityQueueMiddleware.IsClean();
	}

	public static void PausePriorityQueue()
	{
		priorityQueueMiddleware.Pause();
	}

	public static void ResumePriorityQueue()
	{
		priorityQueueMiddleware.Resume();
	}

	public static void SetPriorityQueueWhiteList(LuaTable enabledPages)
	{
		s_tempList.Clear();
		enabledPages.ForEach((int k, string v) =>
		{
			s_tempList.Add(v);
		});
		priorityQueueMiddleware.SetWhiteList(s_tempList);
		s_tempList.Clear();
	}

	public static void CloseMidStackPages(string topName = "")
	{
		UIStackGroup obj = GetGroup(EUIGroup.Stack) as UIStackGroup;
		AudioMiddleware middleware = m_sensor.Remove<AudioMiddleware>();
		obj?.CloseMidStackPages(topName);
		m_sensor.Add(middleware);
	}

	public static void RegisterLSortingOrder(LSortingOrderFromCanvas inst)
	{
		if (m_lSortingOrderList == null)
		{
			m_lSortingOrderList = new HashSet<LSortingOrderFromCanvas>();
		}
		m_lSortingOrderList.Add(inst);
	}

	public static void UnregisterLSortingOrder(LSortingOrderFromCanvas inst)
	{
		if (m_lSortingOrderList != null)
		{
			m_lSortingOrderList.Remove(inst);
		}
	}

	public static void RefreshLSortingOrder()
	{
		if (m_lSortingOrderList == null)
		{
			return;
		}
		foreach (LSortingOrderFromCanvas lSortingOrder in m_lSortingOrderList)
		{
			lSortingOrder.Refresh();
		}
	}

	public static void SetGamepadConfigMapUpdate(bool isUpdate)
	{
		gamepadConfigMap.isUpdate = isUpdate;
	}

	private void SetCancelActionStateChangeCheck(bool isEnabled)
	{
		InputAction action = InputManager.GetAction("UI/Cancel");
		if (action != null)
		{
			if (isEnabled)
			{
				action.started += OnCancelActionStateChange;
				action.canceled += OnCancelActionStateChange;
			}
			else
			{
				action.started -= OnCancelActionStateChange;
				action.canceled -= OnCancelActionStateChange;
			}
		}
	}

	private void OnCancelActionStateChange(InputAction.CallbackContext context)
	{
		if (InputManager.IsEnableGamePad)
		{
			if (context.started)
			{
				if (context.control is ButtonControl buttonControl)
				{
					m_isEscAlwaysPressed = !buttonControl.wasPressedThisFrame;
				}
			}
			else if (context.canceled)
			{
				m_isEscAlwaysPressed = false;
			}
		}
		else
		{
			m_isEscAlwaysPressed = false;
		}
	}

	public static void RecoverMainCityPage()
	{
		if (GetPage(UIPageName.pageMainCity) is PageMainCity { status: EUIStatus.Showed } pageMainCity && pageMainCity.gameObject.transform.localScale.x == 0f && IsPageInStackTop(UIPageName.pageMainCity))
		{
			pageMainCity.gameObject.transform.localScale = Vector3.one;
		}
	}

	public static Vector2 GetCustomSafeAreaMargin()
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			return Vector2.zero;
		}
		if (!m_initSafeArea)
		{
			MJSDKDeviceInfo deviceInfo = MJSDKManager.GetDeviceInfo();
			if (deviceInfo == null || string.IsNullOrEmpty(deviceInfo.device_model))
			{
				return Vector2.zero;
			}
			m_customSafeAreaMargin = Vector2.zero;
			m_initSafeArea = true;
			string device_model = deviceInfo.device_model;
			foreach (KeyValuePair<int, TDMobileVersionAdaptation> item in TDBaseTable<TDMobileVersionAdaptationTable, TDMobileVersionAdaptation, int>.GetInstance())
			{
				if (item.Value.deviceName == device_model)
				{
					m_customSafeAreaMargin = new Vector2(0f, item.Value.range);
					break;
				}
			}
		}
		return m_customSafeAreaMargin;
	}

	public static void ClearQueue()
	{
		priorityQueueMiddleware.Clear();
	}

	private void OnGameReconnected(EGameConnectStatus status, VarList args)
	{
		ClearQueue();
	}
}
