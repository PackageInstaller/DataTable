using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using Live2D.Cubism.Rendering;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public abstract class UniAnim : IReusableClassWithFree, IReusableClass
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteTimeline_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UniAnim _003C_003E4__this;

		private UniTaskCompletionSource<bool> _003Csource_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UniAnim uniAnim = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0061;
				}
				_003Csource_003E5__2 = uniAnim._timelineTaskSource;
				CancellationToken cancellation = uniAnim._timelineCancel?.Token ?? default(CancellationToken);
				string timelinePath = uniAnim._timelinePath;
				uniAnim._timelinePath = null;
				if (_003Csource_003E5__2 != null && !string.IsNullOrEmpty(timelinePath))
				{
					goto IL_0061;
				}
				result = false;
				goto end_IL_000e;
				IL_0061:
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = uniAnim.PlayTimelineInner(timelinePath, cancellation).GetAwaiter();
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
					result = awaiter.GetResult() && uniAnim.IsTimelinePlaybackCurrent(_003Csource_003E5__2) && !uniAnim.IsPaused;
				}
				catch (OperationCanceledException)
				{
					result = false;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csource_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csource_003E5__2 = null;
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
	private struct _003C_003Ec__DisplayClass30_0
	{
		public UniAnim _003C_003E4__this;

		public int nGuid;

		public int nVersion;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTimelineInner_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UniAnim _003C_003E4__this;

		public CancellationToken cancellation;

		public string timelinePath;

		private _003C_003Ec__DisplayClass30_0 _003C_003E8__1;

		private string _003CrPath_003E5__2;

		private PlayableDirector _003CrDirector_003E5__3;

		private TimelineAssetInfo _003CrAsset_003E5__4;

		private UniTask<TimelineAssetInfo>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UniAnim uniAnim = _003C_003E4__this;
			bool result;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_0104;
				}
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				cancellation.ThrowIfCancellationRequested();
				if (uniAnim._isResetting || uniAnim.IsPaused || string.IsNullOrEmpty(timelinePath))
				{
					result = false;
				}
				else
				{
					_003C_003E8__1.nGuid = uniAnim.guid;
					_003C_003E8__1.nVersion = ++uniAnim._timelineVersion;
					_003CrPath_003E5__2 = uniAnim.GetTimelineAssetPath(timelinePath);
					_003CrDirector_003E5__3 = uniAnim.GetTimelineDirector();
					if ((bool)_003CrDirector_003E5__3)
					{
						_003CrAsset_003E5__4 = null;
						goto IL_0104;
					}
					LogGame.LogWarning($"UniAnim Timeline director is missing or unsupported, path={_003CrPath_003E5__2}, cid={uniAnim.cid}, skinId={uniAnim.skinId}, formId={uniAnim.formId}");
					result = false;
				}
				goto end_IL_000e;
				IL_0104:
				try
				{
					UniTask<TimelineAssetInfo>.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01bd;
					}
					UniTask.Awaiter awaiter2;
					if (num == 1)
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0356;
					}
					_003CrDirector_003E5__3.Stop();
					cancellation.ThrowIfCancellationRequested();
					if (uniAnim._003CPlayTimelineInner_003Eg__IsCurrent_007C30_0(ref _003C_003E8__1) && !uniAnim._isResetting && !uniAnim.IsPaused)
					{
						_003CrDirector_003E5__3.playableAsset = null;
						awaiter = ManagerCenter.Timeline.Get(_003CrPath_003E5__2).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01bd;
					}
					result = false;
					goto end_IL_0104;
					IL_01bd:
					TimelineAssetInfo result2 = awaiter.GetResult();
					_003CrAsset_003E5__4 = result2;
					cancellation.ThrowIfCancellationRequested();
					if (!uniAnim._003CPlayTimelineInner_003Eg__IsCurrent_007C30_0(ref _003C_003E8__1) || uniAnim._isResetting || uniAnim.IsPaused)
					{
						result = false;
					}
					else if (_003CrAsset_003E5__4 == null || _003CrAsset_003E5__4.asset == null)
					{
						LogGame.LogError($"UniAnim Timeline load failed, path={_003CrPath_003E5__2}, cid={uniAnim.cid}, skinId={uniAnim.skinId}, formId={uniAnim.formId}");
						result = false;
					}
					else if (!_003CrDirector_003E5__3)
					{
						result = false;
					}
					else
					{
						_003CrDirector_003E5__3.playOnAwake = false;
						_003CrDirector_003E5__3.extrapolationMode = DirectorWrapMode.None;
						_003CrDirector_003E5__3.playableAsset = _003CrAsset_003E5__4.asset;
						uniAnim.BindTimelineTracks(_003CrDirector_003E5__3, _003CrAsset_003E5__4);
						cancellation.ThrowIfCancellationRequested();
						if (uniAnim._003CPlayTimelineInner_003Eg__IsCurrent_007C30_0(ref _003C_003E8__1) && !uniAnim._isResetting && !uniAnim.IsPaused)
						{
							awaiter2 = _003CrDirector_003E5__3.PlayAsync(null, unscaleTime: false, startWithCurrent: false, cancellation).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0356;
						}
						result = false;
					}
					goto end_IL_0104;
					IL_0356:
					awaiter2.GetResult();
					cancellation.ThrowIfCancellationRequested();
					result = uniAnim._003CPlayTimelineInner_003Eg__IsCurrent_007C30_0(ref _003C_003E8__1) && !uniAnim._isResetting && !uniAnim.IsPaused;
					end_IL_0104:;
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					LogGame.LogError($"UniAnim Timeline playback failed, path={_003CrPath_003E5__2}, cid={uniAnim.cid}, skinId={uniAnim.skinId}, formId={uniAnim.formId}: {ex2}");
					result = false;
				}
				finally
				{
					if (num < 0)
					{
						try
						{
							if (uniAnim._003CPlayTimelineInner_003Eg__IsCurrent_007C30_0(ref _003C_003E8__1) && (bool)_003CrDirector_003E5__3)
							{
								_003CrDirector_003E5__3.Stop();
								if (uniAnim._003CPlayTimelineInner_003Eg__IsCurrent_007C30_0(ref _003C_003E8__1) && (bool)_003CrDirector_003E5__3 && _003CrAsset_003E5__4 != null && _003CrDirector_003E5__3.playableAsset == _003CrAsset_003E5__4.asset)
								{
									_003CrDirector_003E5__3.playableAsset = null;
									if (uniAnim._003CPlayTimelineInner_003Eg__IsCurrent_007C30_0(ref _003C_003E8__1))
									{
										UnityEngine.Object referenceValue = _003CrDirector_003E5__3.GetReferenceValue(1, out var idValid);
										if (idValid && referenceValue is TimelineAssetInfoHandler timelineAssetInfoHandler && timelineAssetInfoHandler.assetInfo == _003CrAsset_003E5__4)
										{
											timelineAssetInfoHandler.assetInfo = null;
										}
									}
								}
							}
						}
						finally
						{
							if (num < 0 && _003CrAsset_003E5__4 != null)
							{
								ManagerCenter.Timeline.HideAsset(_003CrAsset_003E5__4);
							}
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = default;
				_003CrPath_003E5__2 = null;
				_003CrDirector_003E5__3 = null;
				_003CrAsset_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = default;
			_003CrPath_003E5__2 = null;
			_003CrDirector_003E5__3 = null;
			_003CrAsset_003E5__4 = null;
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
	private struct _003C_003Ec__DisplayClass126_0
	{
		public ulong version;

		public UniAnim _003C_003E4__this;

		public int nGuid;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteFormSwitch_003Ed__126 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UniAnim _003C_003E4__this;

		private _003C_003Ec__DisplayClass126_0 _003C_003E8__1;

		private int _003CnNewFormId_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UniAnim uniAnim = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0071;
				}
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				CfgUniAnimForm formConfig = default;
				if (!uniAnim.IsPaused)
				{
					_003C_003E8__1.version = uniAnim._formSwitchVersion;
					_003C_003E8__1.nGuid = uniAnim.guid;
					_003CnNewFormId_003E5__2 = uniAnim._targetFormId;
					formConfig = TableCenter.uniAnimForm.Get(_003CnNewFormId_003E5__2);
					goto IL_0071;
				}
				result = false;
				goto end_IL_000e;
				IL_0071:
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ad;
					}
					bool flag;
					if (!uniAnim.TryResolveFormResourceName(formConfig, out var resourceName))
					{
						result = false;
					}
					else
					{
						flag = !string.Equals(uniAnim.resourceName, resourceName, StringComparison.Ordinal);
						uniAnim.CancelAllActions();
						if (!uniAnim._003CExecuteFormSwitch_003Eg__IsCurrent_007C126_0(ref _003C_003E8__1))
						{
							result = false;
						}
						else
						{
							uniAnim.HideEffect();
							if (!uniAnim._003CExecuteFormSwitch_003Eg__IsCurrent_007C126_0(ref _003C_003E8__1))
							{
								result = false;
							}
							else
							{
								uniAnim.OnBeforeFormSwitch();
								uniAnim.ResetDragScaleForFormSwitch();
								if (!uniAnim._003CExecuteFormSwitch_003Eg__IsCurrent_007C126_0(ref _003C_003E8__1))
								{
									result = false;
								}
								else
								{
									if (!flag)
									{
										goto IL_0112;
									}
									uniAnim.UnloadCurrentResource();
									if (uniAnim._003CExecuteFormSwitch_003Eg__IsCurrent_007C126_0(ref _003C_003E8__1))
									{
										goto IL_0112;
									}
									result = false;
								}
							}
						}
					}
					goto end_IL_0071;
					IL_0112:
					uniAnim.formId = _003CnNewFormId_003E5__2;
					uniAnim.formConfig = formConfig;
					uniAnim.SetCurrentResourceName(resourceName);
					if (flag)
					{
						string prefabPath = uniAnim.GetPrefabPath(resourceName);
						awaiter = uniAnim.Load(prefabPath, uniAnim._cachedParent, uniAnim._cachedLayerName, uniAnim._cachedOrderLayer).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01ad;
					}
					goto IL_01da;
					IL_01ad:
					if (!awaiter.GetResult())
					{
						result = false;
					}
					else
					{
						if (uniAnim._003CExecuteFormSwitch_003Eg__IsCurrent_007C126_0(ref _003C_003E8__1) && !uniAnim.IsPaused)
						{
							goto IL_01da;
						}
						result = false;
					}
					goto end_IL_0071;
					IL_01da:
					if (!uniAnim._003CExecuteFormSwitch_003Eg__IsCurrent_007C126_0(ref _003C_003E8__1) || uniAnim.formId != _003CnNewFormId_003E5__2)
					{
						result = false;
					}
					else
					{
						if (uniAnim.isInteractive)
						{
							uniAnim._actionMap = Singleton<UniAnimModule>.Instance.GetActionMap(uniAnim.skinId, uniAnim.formId);
						}
						uniAnim.FormSwitchCompleted?.Invoke(uniAnim);
						result = uniAnim._003CExecuteFormSwitch_003Eg__IsCurrent_007C126_0(ref _003C_003E8__1);
					}
					end_IL_0071:;
				}
				catch (Exception arg)
				{
					LogGame.LogError($"形态切换失败: {arg}");
					result = false;
				}
				finally
				{
					if (num < 0 && uniAnim._003CExecuteFormSwitch_003Eg__IsCurrent_007C126_0(ref _003C_003E8__1))
					{
						uniAnim.questionAction = 0;
						uniAnim._targetFormId = 0;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = default;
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

	private bool _textBGSwitch = true;

	private Dictionary<int, List<(int, int)>> _actionMap;

	private AudioPlayback _audio;

	[ClassPoolCheckIgnore]
	private ulong _audioVersion;

	private string _timelinePath;

	private UniTaskCompletionSource<bool> _timelineTaskSource;

	private CancellationTokenSource _timelineCancel;

	private int _timelineVersion;

	protected CancellationTokenSource actionCancel;

	[ClassPoolCheckIgnore]
	protected ulong actionVersion;

	private string _curEffectPath;

	[ClassPoolCheckIgnore]
	private ulong _effectVersion;

	private UIEffectEntityView _effect;

	private Dictionary<string, UIEffectEntityView> _dummyEffectMap = new Dictionary<string, UIEffectEntityView>();

	public int cid;

	public int skinId;

	public int guid;

	public bool isInteractive;

	protected static readonly List<RectTransform> s_emptyTouchRegions = new List<RectTransform>();

	protected List<RectTransform> touchRegions = s_emptyTouchRegions;

	protected GameObject textBG;

	protected ExText text;

	public GameObject gameObject;

	private Dictionary<Renderer, bool> _renderers = new Dictionary<Renderer, bool>();

	protected RectTransform bgTrans;

	private bool _isDragScaleEnabled;

	private bool _dragScaleDirty;

	protected UniAnimBehaviorController _controller;

	protected bool _isResetting;

	public int formId;

	public CfgUniAnimForm formConfig;

	private int _targetFormId;

	[ClassPoolCheckIgnore]
	private ulong _formSwitchVersion;

	protected Transform _cachedParent;

	protected string _cachedLayerName;

	protected int _cachedOrderLayer;

	protected Vector2 _cachedAnchoredPos;

	public FSMSystem<EUniAnimActionState, EUniAnimActionEvent> fsm;

	private UniAnimTimerRequest _timerRequest;

	public const int NewMsg_Friend = 1;

	public const int NewMsg_Mall = 2;

	public const int NewMsg_Story = 3;

	public const int NewMsg_FavorUp = 4;

	public bool textBGSwitch
	{
		get
		{
			return _textBGSwitch;
		}
		set
		{
			if (_textBGSwitch != value)
			{
				_textBGSwitch = value;
				if (!value)
				{
					HideActionText();
				}
			}
		}
	}

	internal UniTaskCompletionSource<bool> timelineTaskSource => _timelineTaskSource;

	public string resourceName { get; private set; }

	public float scale { get; protected set; } = 1f;

	public bool IsDragScaleEnabled => _isDragScaleEnabled;

	protected abstract RectTransform dragTrans { get; }

	public uint MaxStore => 5u;

	internal ulong formSwitchVersion => _formSwitchVersion;

	public bool IsFormSwitching
	{
		get
		{
			if (fsm != null)
			{
				return fsm.currentStateId == EUniAnimActionState.FormSwitch;
			}
			return false;
		}
	}

	public int questionAction { get; private set; }

	public bool IsQuestionAction
	{
		get
		{
			if (fsm != null)
			{
				return fsm.currentStateId == EUniAnimActionState.QuestionAction;
			}
			return false;
		}
	}

	public bool IsTimerRunning
	{
		get
		{
			if (fsm != null)
			{
				return fsm.currentStateId == EUniAnimActionState.Timer;
			}
			return false;
		}
	}

	public bool IsPaused { get; private set; }

	public int timerStartServerTimeSec { get; private set; }

	public int timerElapsedSec => GetTimerElapsedSec();

	public bool isTimerCompleted { get; private set; }

	internal UniAnimTimerRequest timerRequest => _timerRequest;

	public event Action<UniAnim> FormSwitchCompleted;

	public abstract void PlayAnimation(string animationName, bool loop);

	public abstract UniTask PlayAnimationAsync(string animation, CancellationToken cancel = default(CancellationToken));

	public async UniTask PlayAction(int actionID)
	{
		if (_isResetting || IsPaused)
		{
			return;
		}
		int nGuid = guid;
		CancellationTokenSource cancel = null;
		try
		{
			CfgUniAnimAction cfgUniAnimAction = TableCenter.uniAnimAction.Get(actionID);
			if (cfgUniAnimAction != null)
			{
				cancel = BeginActionRequest();
				CancellationToken token = cancel.Token;
				if (string.IsNullOrEmpty(cfgUniAnimAction.Timeline))
				{
					await PlayActionSequence(cfgUniAnimAction, token);
				}
				else
				{
					await PlayTimelineInner(cfgUniAnimAction.Timeline, token);
				}
				token.ThrowIfCancellationRequested();
			}
		}
		catch (OperationCanceledException)
		{
			if (IsPaused)
			{
				return;
			}
			throw;
		}
		if (!_isResetting && nGuid == guid && (cancel == null || cancel == actionCancel))
		{
			HideActionText();
			if (!IsPaused)
			{
				OnActionComplete();
			}
		}
	}

	protected abstract UniTask PlayActionSequence(CfgUniAnimAction actionConfig, CancellationToken token);

	protected virtual void OnActionComplete()
	{
		PlayIdle();
	}

	protected abstract void PlayIdle();

	public async UniTask PlayTimeline(string timelinePath)
	{
		if (_isResetting || IsPaused)
		{
			await UniTask.CompletedTask;
			return;
		}
		if (string.IsNullOrEmpty(timelinePath))
		{
			await UniTask.CompletedTask;
			return;
		}
		if (fsm == null)
		{
			await UniTask.CompletedTask;
			return;
		}
		if (!fsm.isActive || fsm.currentStateId != EUniAnimActionState.Idle)
		{
			await UniTask.CompletedTask;
			return;
		}
		int num = guid;
		FSMSystem<EUniAnimActionState, EUniAnimActionEvent> fSMSystem = fsm;
		CompleteTimelinePlayback(result: false);
		if (guid == num && fsm == fSMSystem && !IsPaused && _timelineTaskSource == null)
		{
			UniTaskCompletionSource<bool> uniTaskCompletionSource = (_timelineTaskSource = new UniTaskCompletionSource<bool>());
			_timelineCancel = new CancellationTokenSource();
			_timelinePath = timelinePath;
			fsm.ChangeState(EUniAnimActionState.EnterTimeline);
			if (fsm != fSMSystem || fSMSystem.currentStateId != EUniAnimActionState.EnterTimeline)
			{
				CompleteTimelinePlayback(result: false, uniTaskCompletionSource);
			}
			await uniTaskCompletionSource.Task;
		}
	}

	internal void CompleteTimelinePlayback(bool result)
	{
		if (_timelineTaskSource == null)
		{
			return;
		}
		UniTaskCompletionSource<bool> uniTaskCompletionSource = _timelineTaskSource;
		_timelineTaskSource = null;
		_timelinePath = null;
		CancellationTokenSource timelineCancel = _timelineCancel;
		_timelineCancel = null;
		try
		{
			timelineCancel?.Cancel();
		}
		finally
		{
			timelineCancel?.Dispose();
			uniTaskCompletionSource.TrySetResult(result);
		}
	}

	internal bool IsTimelinePlaybackCurrent(UniTaskCompletionSource<bool> source)
	{
		if (source != null)
		{
			return _timelineTaskSource == source;
		}
		return false;
	}

	internal void CompleteTimelinePlayback(bool result, UniTaskCompletionSource<bool> source)
	{
		if (IsTimelinePlaybackCurrent(source))
		{
			CompleteTimelinePlayback(result);
		}
	}

	[AsyncStateMachine(typeof(_003CExecuteTimeline_003Ed__29))]
	public UniTask<bool> ExecuteTimeline()
	{
		_003CExecuteTimeline_003Ed__29 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTimelineInner_003Ed__30))]
	private UniTask<bool> PlayTimelineInner(string timelinePath, CancellationToken cancellation)
	{
		_003CPlayTimelineInner_003Ed__30 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.timelinePath = timelinePath;
		stateMachine.cancellation = cancellation;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private string GetTimelineAssetPath(string timelinePath)
	{
		string text = timelinePath.Replace('\\', '/').TrimStart('/');
		if (text.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring("Assets/".Length);
		}
		if (!text.EndsWith(".playable", StringComparison.OrdinalIgnoreCase))
		{
			text += ".playable";
		}
		if (!text.StartsWith("Res/24_Timeline", StringComparison.OrdinalIgnoreCase))
		{
			text = "Res/24_Timeline/" + text;
		}
		return text;
	}

	private void BindTimelineTracks(PlayableDirector director, TimelineAssetInfo assetInfo)
	{
		_ = assetInfo.asset;
		List<PlayableBinding> list = ListPool<PlayableBinding>.Get();
		try
		{
			assetInfo.asset.GetOutputs(includeMarkerTrack: false, list);
			for (int i = 0; i < list.Count; i++)
			{
				UnityEngine.Object sourceObject = list.get_Item(i).sourceObject;
				if (sourceObject == null)
				{
					continue;
				}
				if (sourceObject is UIEffectTrack)
				{
					SetTimelineAssetInfo(director, assetInfo);
				}
				if (director.GetGenericBinding(sourceObject) != null)
				{
					continue;
				}
				if (!(sourceObject is Live2DAnimationTrack))
				{
					if (!(sourceObject is UITransformTrack))
					{
						if (!(sourceObject is UIEffectTrack))
						{
							if (!(sourceObject is UniAnimAlphaTrack))
							{
								if (sourceObject is CriwareAudioTrack)
								{
									CriAudioSource audioSource = ManagerCenter.Audio.GetAudioSource(AudioSourceType.SfxSource);
									director.SetGenericBinding(sourceObject, audioSource.Source);
								}
							}
							else
							{
								UniAnimBehaviorController timelineController = GetTimelineController();
								if ((bool)timelineController)
								{
									director.SetGenericBinding(sourceObject, timelineController);
								}
							}
						}
						else
						{
							director.SetGenericBinding(sourceObject, GetTimelineRectTransform(director));
						}
					}
					else
					{
						UniAnimBehaviorController timelineController2 = GetTimelineController();
						if ((bool)timelineController2)
						{
							director.SetGenericBinding(sourceObject, timelineController2.dragRoot);
						}
					}
				}
				else
				{
					director.SetGenericBinding(sourceObject, GetTimelineAnimator());
				}
			}
		}
		finally
		{
			ListPool<PlayableBinding>.Put(list);
		}
	}

	private void SetTimelineAssetInfo(PlayableDirector director, TimelineAssetInfo assetInfo)
	{
		UnityEngine.Object referenceValue = director.GetReferenceValue(1, out var idValid);
		TimelineAssetInfoHandler timelineAssetInfoHandler;
		if (idValid)
		{
			timelineAssetInfoHandler = referenceValue as TimelineAssetInfoHandler;
			if ((object)timelineAssetInfoHandler != null)
			{
				goto IL_002f;
			}
		}
		timelineAssetInfoHandler = ScriptableObject.CreateInstance<TimelineAssetInfoHandler>();
		director.SetReferenceValue(1, timelineAssetInfoHandler);
		goto IL_002f;
		IL_002f:
		timelineAssetInfoHandler.assetInfo = assetInfo;
	}

	protected virtual PlayableDirector GetTimelineDirector()
	{
		return null;
	}

	protected virtual Animator GetTimelineAnimator()
	{
		return null;
	}

	protected virtual RectTransform GetTimelineRectTransform(PlayableDirector director)
	{
		if (!director)
		{
			return null;
		}
		return director.transform as RectTransform;
	}

	private UniAnimBehaviorController GetTimelineController()
	{
		if ((bool)_controller)
		{
			_controller.SetUniAnim(this);
		}
		return _controller;
	}

	public virtual void SetTimelineAlpha(float alpha)
	{
	}

	public async UniTaskVoid PlayEffect(string effectPath)
	{
		if (_isResetting)
		{
			return;
		}
		int nOldID = guid;
		ulong version = HideCurrentEffect();
		if (_isResetting || nOldID != guid || version != _effectVersion)
		{
			return;
		}
		_curEffectPath = effectPath;
		UIEffectEntityView rEntity = Singleton<UIEffectManager>.Instance.CreateEntity(effectPath);
		int entityId = rEntity.Id;
		bool attached = false;
		try
		{
			if (!_isResetting && nOldID == guid && version == _effectVersion && await Singleton<UIEffectManager>.Instance.LoadEntity(rEntity, gameObject.transform) != EntityLoadState.Error && !_isResetting && nOldID == guid && version == _effectVersion && rEntity.Id == entityId)
			{
				_effect = rEntity;
				attached = true;
			}
		}
		finally
		{
			if (!attached && rEntity.Id == entityId)
			{
				Singleton<UIEffectManager>.Instance.HideEntity(rEntity);
			}
		}
	}

	public void HideEffect()
	{
		HideCurrentEffect();
	}

	private ulong HideCurrentEffect()
	{
		ulong result = ++_effectVersion;
		_curEffectPath = null;
		UIEffectEntityView effect = _effect;
		_effect = null;
		if (effect != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(effect);
		}
		return result;
	}

	public async UniTaskVoid PlayEffectInDummy(string dummy, string effect)
	{
		if (_isResetting || string.IsNullOrEmpty(dummy) || !GetDummy(dummy, out var rDummy))
		{
			return;
		}
		int num = guid;
		HideEffectInDummy(dummy);
		if (_isResetting || num != guid)
		{
			return;
		}
		string uIEffectPath = PathConstant.GetUIEffectPath(effect);
		UIEffectEntityView rEntity = Singleton<UIEffectManager>.Instance.CreateEntity(uIEffectPath);
		int entityId = rEntity.Id;
		if (_isResetting || num != guid)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(rEntity);
			return;
		}
		_dummyEffectMap.set_Item(dummy, rEntity);
		bool attached = false;
		try
		{
			if (await Singleton<UIEffectManager>.Instance.LoadEntity(rEntity, gameObject.transform) != EntityLoadState.Error && _dummyEffectMap.TryGetValue(dummy, out var value) && value == rEntity && rEntity.Id == entityId)
			{
				rEntity.transform.SetParent(rDummy);
				if (_dummyEffectMap.TryGetValue(dummy, out value) && value == rEntity && rEntity.Id == entityId)
				{
					rEntity.transform.localPosition = Vector3.zero;
					attached = true;
				}
			}
		}
		finally
		{
			if (!attached && _dummyEffectMap.TryGetValue(dummy, out var value2) && value2 == rEntity && rEntity.Id == entityId)
			{
				_dummyEffectMap.Remove(dummy);
				Singleton<UIEffectManager>.Instance.HideEntity(rEntity);
			}
		}
	}

	public void HideEffectInDummy(string dummy)
	{
		if (!string.IsNullOrEmpty(dummy))
		{
			if (_dummyEffectMap.Remove(dummy, out var value) && value != null)
			{
				Singleton<UIEffectManager>.Instance.HideEntity(value);
			}
			return;
		}
		List<KeyValuePair<int, UIEffectEntityView>> list = ListPool<KeyValuePair<int, UIEffectEntityView>>.Get();
		try
		{
			foreach (UIEffectEntityView value2 in _dummyEffectMap.Values)
			{
				if (value2 != null)
				{
					list.Add(new KeyValuePair<int, UIEffectEntityView>(value2.Id, value2));
				}
			}
			_dummyEffectMap.Clear();
			foreach (KeyValuePair<int, UIEffectEntityView> item in list)
			{
				if (item.Value.Id == item.Key)
				{
					Singleton<UIEffectManager>.Instance.HideEntity(item.Value);
				}
			}
		}
		finally
		{
			ListPool<KeyValuePair<int, UIEffectEntityView>>.Put(list);
		}
	}

	protected virtual bool GetDummy(string dummy, out Transform dummyTrans)
	{
		dummyTrans = null;
		return false;
	}

	public List<(int, int)> GetActionByTag(int tag)
	{
		if (_actionMap != null && _actionMap.TryGetValue(tag, out var value))
		{
			return value;
		}
		return null;
	}

	protected async UniTask PlayAudio(int audioId)
	{
		if (IsPaused)
		{
			return;
		}
		int num = guid;
		ulong version = StopCurrentAudio();
		if (version != _audioVersion || num != guid || IsPaused)
		{
			return;
		}
		AudioPlayback rAudio = (_audio = ManagerCenter.Audio.PlayAudioById(audioId));
		if (IsPaused)
		{
			StopCurrentAudio();
			return;
		}
		await rAudio.ToUniTask();
		if (version == _audioVersion && _audio == rAudio)
		{
			_audio = null;
		}
	}

	private ulong StopCurrentAudio()
	{
		ulong result = ++_audioVersion;
		AudioPlayback audio = _audio;
		_audio = null;
		if (audio != null)
		{
			audio.Stop();
			return result;
		}
		return result;
	}

	private void StopTimelineDirector()
	{
		PlayableDirector timelineDirector = GetTimelineDirector();
		if ((bool)timelineDirector)
		{
			timelineDirector.Stop();
		}
	}

	private void HideActionText()
	{
		if ((bool)textBG)
		{
			textBG.SetActive(value: false);
		}
	}

	protected virtual void CancelAllActions()
	{
	}

	protected ulong CancelActionRequest()
	{
		ulong result = ++actionVersion;
		CancellationTokenSource cancellationTokenSource = actionCancel;
		actionCancel = null;
		try
		{
			cancellationTokenSource?.Cancel();
		}
		finally
		{
			cancellationTokenSource?.Dispose();
		}
		return result;
	}

	protected CancellationTokenSource BeginActionRequest()
	{
		if (CancelActionRequest() != actionVersion || actionCancel != null || IsPaused)
		{
			throw new OperationCanceledException();
		}
		actionCancel = new CancellationTokenSource();
		return actionCancel;
	}

	public abstract UniTask<bool> Load(string path, Transform parent, string layerName, int orderLayer);

	public void Initialize(UniAnimInitParam initParam)
	{
		guid = initParam.guid;
		cid = initParam.cid;
		skinId = initParam.skinId;
		isInteractive = initParam.isInteractive;
		resourceName = initParam.resourceName;
		formId = initParam.formId;
		formConfig = ((formId > 0) ? TableCenter.uniAnimForm.Get(formId) : null);
		if (isInteractive)
		{
			_actionMap = Singleton<UniAnimModule>.Instance.GetActionMap(skinId, formId);
			fsm = new FSMSystem<EUniAnimActionState, EUniAnimActionEvent>();
			fsm.AddState(new UniAnimActionState_Greet(this));
			fsm.AddState(new UniAnimActionState_Idle(this));
			fsm.AddState(new UniAnimActionState_Touch(this));
			fsm.AddState(new UniAnimActionState_Gift(this));
			fsm.AddState(new UniAnimActionState_NewMsg(this));
			fsm.AddState(new UniAnimActionState_FormSwitch(this));
			fsm.AddState(new UniAnimActionState_QuestionAction(this));
			fsm.AddState(new UniAnimActionState_EnterTimeline(this));
			fsm.AddState(new UniAnimActionState_Pause(this));
			fsm.AddState(new UniAnimActionState_Timer(this));
		}
	}

	public void Update(float deltaTime, float unscaledDeltaTime)
	{
		if (!IsPaused)
		{
			fsm?.UpdateFSM(deltaTime);
			OnUpdate(deltaTime, unscaledDeltaTime);
		}
	}

	protected virtual void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
	}

	protected virtual void OnLoadComplete()
	{
		if (IsPaused)
		{
			ApplyPauseToLoadedObject();
		}
		else if (fsm != null && !fsm.isActive)
		{
			fsm.Start(EUniAnimActionState.Idle);
		}
		Singleton<UniAnimModule>.Instance.HoldInteractiveBgInScreen();
	}

	public void SetDragScaleEnabled(bool enabled)
	{
		_isDragScaleEnabled = enabled;
	}

	public bool TryGetDragScaleSnapshot(out int formId, out float scale, out Vector2 pos)
	{
		formId = 0;
		scale = 1f;
		pos = Vector2.zero;
		if (!gameObject)
		{
			return false;
		}
		if (!TryGetDragScaleRoot(out var dragScaleRoot))
		{
			return false;
		}
		formId = this.formId;
		scale = this.scale;
		pos = dragScaleRoot.anchoredPosition;
		return true;
	}

	public bool ApplyDragScaleSnapshot(float scale, Vector2 pos)
	{
		if (!gameObject)
		{
			return false;
		}
		if (!TryGetDragScaleRoot(out var dragScaleRoot))
		{
			return false;
		}
		this.scale = scale;
		dragScaleRoot.anchoredPosition = pos;
		dragScaleRoot.localScale = Vector3.one * this.scale;
		_dragScaleDirty = false;
		HoldInScreenByPos();
		return true;
	}

	public bool TryScale(Vector2 center, float scale)
	{
		if (IsPaused || !_isDragScaleEnabled || !gameObject)
		{
			return false;
		}
		scale = Math.Clamp(scale, 0.5f, 5f);
		if ((bool)bgTrans && ManagerCenter.UI.RootCanvas.transform is RectTransform rectTransform && (bgTrans.rect.width * scale < rectTransform.rect.width || bgTrans.rect.height * scale < rectTransform.rect.height))
		{
			float a = rectTransform.rect.width / bgTrans.rect.width;
			float b = rectTransform.rect.height / bgTrans.rect.height;
			scale = Mathf.Max(a, b);
		}
		if (!Mathf.Approximately(scale, this.scale))
		{
			if (!TryGetDragScaleRoot(out var dragScaleRoot))
			{
				return false;
			}
			RectTransformUtility.ScreenPointToWorldPointInRectangle(dragScaleRoot, center, ManagerCenter.UI.UICamera, out var worldPoint);
			Vector3 vector = worldPoint - dragScaleRoot.position;
			float x = dragScaleRoot.localScale.x;
			float num = scale / x;
			dragScaleRoot.position += vector - vector * num;
			this.scale = scale;
			dragScaleRoot.localScale = Vector3.one * scale;
			_dragScaleDirty = true;
			return true;
		}
		return false;
	}

	public bool TryDrag(Vector2 delta, Vector2 center)
	{
		if (IsPaused || !_isDragScaleEnabled || !gameObject)
		{
			return false;
		}
		if (!IsScreenPointInRootCanvas(center))
		{
			return false;
		}
		if (!TryGetDragScaleRoot(out var dragScaleRoot))
		{
			return false;
		}
		Vector2 vector = dragScaleRoot.anchoredPosition + delta;
		vector = new Vector2(Math.Clamp(vector.x, APIUIUniAnim.MinDragDelta.x * scale, APIUIUniAnim.MaxDragDelta.x * scale), Math.Clamp(vector.y, APIUIUniAnim.MinDragDelta.y * scale, APIUIUniAnim.MaxDragDelta.y * scale));
		if (Vector2.Distance(dragScaleRoot.anchoredPosition, vector) <= 0.01f)
		{
			return false;
		}
		dragScaleRoot.anchoredPosition = vector;
		_dragScaleDirty = true;
		return true;
	}

	private bool TryGetDragScaleRoot(out RectTransform dragScaleRoot)
	{
		dragScaleRoot = dragTrans;
		if ((bool)dragScaleRoot)
		{
			return true;
		}
		LogGame.LogError($"UniAnim拖拽缩放失败: 缺少dragRoot formId={formId}, cid={cid}, skinId={skinId}");
		return false;
	}

	private bool IsScreenPointInRootCanvas(Vector2 screenPoint)
	{
		if (ManagerCenter.UI.RootCanvas == null || !(ManagerCenter.UI.RootCanvas.transform is RectTransform rect))
		{
			return true;
		}
		return RectTransformUtility.RectangleContainsScreenPoint(rect, screenPoint, ManagerCenter.UI.UICamera);
	}

	public void ScaleInScreenByPos()
	{
		if (IsPaused || !bgTrans || !(ManagerCenter.UI.RootCanvas.transform is RectTransform { rect: var rect } rectTransform))
		{
			return;
		}
		Rect bgLocalRect = GetBgLocalRect(bgTrans, rectTransform);
		if (IsBgCoversRootCanvas(bgLocalRect, rect))
		{
			return;
		}
		float width = bgLocalRect.width;
		float height = bgLocalRect.height;
		float width2 = rect.width;
		float height2 = rect.height;
		float a = ((width > 0f && width < width2) ? (width2 / width) : 1f);
		float b = ((height > 0f && height < height2) ? (height2 / height) : 1f);
		float num = Mathf.Max(a, b);
		if (num > 1f)
		{
			float a2 = scale * num;
			if (!Mathf.Approximately(a2, scale))
			{
				scale = a2;
				dragTrans.localScale = Vector3.one * scale;
			}
		}
	}

	public void HoldInScreenByPos()
	{
		if (!IsPaused && (bool)bgTrans && ManagerCenter.UI.RootCanvas.transform is RectTransform { rect: var rect } rectTransform)
		{
			Rect bgLocalRect = GetBgLocalRect(bgTrans, rectTransform);
			if (!IsBgCoversRootCanvas(bgLocalRect, rect))
			{
				ScaleInScreenByPos();
				bgLocalRect = GetBgLocalRect(bgTrans, rectTransform);
				Vector2 vector = CalculateParentOffset(bgLocalRect, rect);
				dragTrans.transform.localPosition += new Vector3(vector.x, vector.y, 0f);
			}
		}
	}

	public void GameObjectToPool()
	{
		Pause();
		if ((bool)gameObject)
		{
			RestoreRendererEnabledStates();
			gameObject.SetActive(value: false);
			gameObject.transform.SetParent(null);
		}
	}

	protected void RecordRendererEnabledStates()
	{
		_renderers.Clear();
		if (!gameObject)
		{
			return;
		}
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer == null) && (!(renderer is MeshRenderer) || !renderer.TryGetComponent<CubismRenderer>(out var _)))
			{
				_renderers.Add(renderer, renderer.enabled);
			}
		}
	}

	private void RestoreRendererEnabledStates()
	{
		foreach (KeyValuePair<Renderer, bool> renderer in _renderers)
		{
			if (renderer.Key != null)
			{
				renderer.Key.enabled = renderer.Value;
			}
		}
	}

	private Rect GetBgLocalRect(RectTransform bgTrans, RectTransform rootTrans)
	{
		Vector3[] array = new Vector3[4];
		bgTrans.GetWorldCorners(array);
		Vector2[] array2 = new Vector2[4];
		for (int i = 0; i < 4; i++)
		{
			array2[i] = rootTrans.InverseTransformPoint(array[i]);
		}
		float num = Mathf.Min(array2[0].x, array2[1].x, array2[2].x, array2[3].x);
		float num2 = Mathf.Min(array2[0].y, array2[1].y, array2[2].y, array2[3].y);
		float num3 = Mathf.Max(array2[0].x, array2[1].x, array2[2].x, array2[3].x);
		float num4 = Mathf.Max(array2[0].y, array2[1].y, array2[2].y, array2[3].y);
		return new Rect(num, num2, num3 - num, num4 - num2);
	}

	private bool IsBgCoversRootCanvas(Rect bgRect, Rect rootCanvasRect)
	{
		if (bgRect.xMin <= rootCanvasRect.xMin && bgRect.yMin <= rootCanvasRect.yMin && bgRect.xMax >= rootCanvasRect.xMax)
		{
			return bgRect.yMax >= rootCanvasRect.yMax;
		}
		return false;
	}

	private Vector2 CalculateParentOffset(Rect bgRect, Rect rootCanvasRect)
	{
		float x = 0f;
		float y = 0f;
		if (bgRect.xMin > rootCanvasRect.xMin)
		{
			x = rootCanvasRect.xMin - bgRect.xMin;
		}
		else if (bgRect.xMax < rootCanvasRect.xMax)
		{
			x = rootCanvasRect.xMax - bgRect.xMax;
		}
		if (bgRect.yMin > rootCanvasRect.yMin)
		{
			y = rootCanvasRect.yMin - bgRect.yMin;
		}
		else if (bgRect.yMax < rootCanvasRect.yMax)
		{
			y = rootCanvasRect.yMax - bgRect.yMax;
		}
		return new Vector2(x, y);
	}

	protected void SetController(UniAnimBehaviorController controller)
	{
		if (!(_controller == controller))
		{
			if (_controller != null)
			{
				_controller.SetUniAnim(null);
			}
			_controller = controller;
			if (_controller != null)
			{
				_controller.SetUniAnim(this);
			}
		}
	}

	protected void UnbindController()
	{
		if (!(_controller == null))
		{
			_controller.ApplyResumeFromUniAnim();
			_controller.SetUniAnim(null);
			_controller = null;
		}
	}

	protected virtual void UnloadCurrentResource()
	{
	}

	protected virtual string GetPrefabPath(string prefabName)
	{
		return null;
	}

	public void SetCurrentResourceName(string resourceName)
	{
		this.resourceName = resourceName;
	}

	public abstract void Free();

	public virtual void OnReset()
	{
		bool isResetting = _isResetting;
		_isResetting = true;
		try
		{
			CancelActionRequest();
			HideEffect();
			HideEffectInDummy(string.Empty);
			AbortFormSwitch();
			CompleteTimelinePlayback(result: false);
			StopTimer();
			StopCurrentAudio();
			UnbindController();
			cid = 0;
			skinId = 0;
			guid = 0;
			_timelineVersion = 0;
			IsPaused = false;
			scale = 1f;
			resourceName = null;
			_isDragScaleEnabled = false;
			_dragScaleDirty = false;
			formId = 0;
			formConfig = null;
			_targetFormId = 0;
			ClearQuestionActionAndFormSwitch();
			ClearTimerData();
			_cachedParent = null;
			_cachedLayerName = null;
			_cachedOrderLayer = 0;
			_cachedAnchoredPos = Vector2.zero;
			touchRegions = s_emptyTouchRegions;
			textBG = null;
			text = null;
			gameObject = null;
			_renderers.Clear();
			_curEffectPath = null;
			bgTrans = null;
			_effect = null;
			_actionMap = null;
			fsm?.Dispose();
			fsm = null;
			FormSwitchCompleted = null;
			isInteractive = false;
			textBGSwitch = true;
		}
		finally
		{
			_isResetting = isResetting;
		}
	}

	protected virtual void OnBeforeFormSwitch()
	{
	}

	public void SwitchForm(int newFormId, int beforeSwitchActionId)
	{
		if (!IsPaused && !IsTimerRunning && !IsFormSwitching)
		{
			_formSwitchVersion++;
			_targetFormId = newFormId;
			questionAction = beforeSwitchActionId;
			fsm?.ChangeState(EUniAnimActionState.FormSwitch);
		}
	}

	[AsyncStateMachine(typeof(_003CExecuteFormSwitch_003Ed__126))]
	public UniTask<bool> ExecuteFormSwitch()
	{
		_003CExecuteFormSwitch_003Ed__126 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void ClearQuestionActionAndFormSwitch()
	{
		_formSwitchVersion++;
		questionAction = 0;
		_targetFormId = 0;
	}

	private void ResetDragScaleForFormSwitch()
	{
		scale = 1f;
		_cachedAnchoredPos = Vector2.zero;
		_dragScaleDirty = false;
		RectTransform rectTransform = dragTrans;
		if ((bool)rectTransform)
		{
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.localScale = Vector3.one;
		}
	}

	private void AbortFormSwitch()
	{
		ClearQuestionActionAndFormSwitch();
	}

	private bool TryResolveFormResourceName(CfgUniAnimForm formConfig, out string resourceName)
	{
		resourceName = null;
		CfgUniAnimResource cfgUniAnimResource = TableCenter.uniAnimResource.Get(cid);
		if (cfgUniAnimResource == null)
		{
			LogGame.LogError($"形态切换失败，UniAnim资源配置不存在 cid={cid}, skinId={skinId}, formId={_targetFormId}");
			return false;
		}
		resourceName = cfgUniAnimResource.Resource;
		if (formConfig != null && !string.IsNullOrEmpty(formConfig.Prefab))
		{
			resourceName = formConfig.Prefab;
		}
		if (string.IsNullOrEmpty(resourceName))
		{
			LogGame.LogError($"形态切换失败，资源名为空 cid={cid}, skinId={skinId}, formId={_targetFormId}");
			return false;
		}
		return true;
	}

	public void PlayGreet()
	{
		if (!IsPaused && fsm != null)
		{
			if (!fsm.isActive)
			{
				fsm.Start(EUniAnimActionState.Idle);
			}
			if (fsm.currentStateId == EUniAnimActionState.Idle)
			{
				fsm.ChangeState(EUniAnimActionState.Greet);
			}
		}
	}

	public bool TryTouch(IReadOnlyList<int> touchTags)
	{
		if (IsPaused || !CanReceiveTouchAction() || touchTags == null || touchTags.Count <= 0)
		{
			return false;
		}
		fsm.ChangeState(EUniAnimActionState.Touch);
		fsm.BroadcastEvent(EUniAnimActionEvent.TouchClick, touchTags);
		return true;
	}

	private bool TryTouch(IReadOnlyList<RaycastResult> results)
	{
		if (IsPaused || !CanReceiveTouchAction())
		{
			return false;
		}
		List<int> list = ListPool<int>.Get();
		try
		{
			if (!TryGetTouchActionTags(results, list))
			{
				return false;
			}
			return TryTouch(list);
		}
		finally
		{
			ListPool<int>.Put(list);
		}
	}

	public void TryTouch(ref RaycastResult result)
	{
		List<RaycastResult> list = ListPool<RaycastResult>.Get();
		try
		{
			list.Add(result);
			TryTouch(list);
		}
		finally
		{
			ListPool<RaycastResult>.Put(list);
		}
	}

	public bool TryResolveTouchStartAction(IReadOnlyList<RaycastResult> results, List<int> actionTags)
	{
		if (IsPaused || !CanReceiveTouchAction())
		{
			return false;
		}
		return TryGetTouchActionTags(results, actionTags);
	}

	public bool TryLongTouchByTouchTags(IReadOnlyList<int> touchTags)
	{
		if (IsPaused || !CanReceiveTouchAction() || touchTags == null || touchTags.Count <= 0)
		{
			return false;
		}
		List<int> list = ListPool<int>.Get();
		try
		{
			for (int i = 0; i < touchTags.Count; i++)
			{
				list.Add((int)GetLongPressTagByTouch((UniAnimActionTag)touchTags.get_Item(i)));
			}
			fsm.ChangeState(EUniAnimActionState.Touch);
			fsm.BroadcastEvent(EUniAnimActionEvent.TouchLongPress, list);
			return true;
		}
		finally
		{
			ListPool<int>.Put(list);
		}
	}

	private bool CanReceiveTouchAction()
	{
		if (fsm != null && fsm.isActive && fsm.currentStateId == EUniAnimActionState.Idle)
		{
			return !IsDragScaleEnabled;
		}
		return false;
	}

	private bool TryGetTouchActionTags(IReadOnlyList<RaycastResult> results, List<int> actionTags)
	{
		actionTags.Clear();
		if (results == null)
		{
			return false;
		}
		for (int i = 0; i < results.Count; i++)
		{
			RaycastResult raycastResult = results.get_Item(i);
			if (raycastResult.gameObject == null)
			{
				continue;
			}
			if (!(raycastResult.gameObject.transform is RectTransform rectTransform) || !touchRegions.Contains(rectTransform))
			{
				break;
			}
			if (TryGetTouchTagByRectTransform(rectTransform, out var tag))
			{
				if (!IsTouchActionTag((int)tag))
				{
					LogGame.LogError($"触碰区域节点名[{rectTransform.name}]不是 Touch 区间 UniAnimActionTag, cid={cid}, skinId={skinId}, formId={formId}");
				}
				else
				{
					actionTags.Add((int)tag);
				}
			}
		}
		return actionTags.Count > 0;
	}

	private UniAnimActionTag GetLongPressTagByTouch(UniAnimActionTag touchTag)
	{
		int num = 400;
		return touchTag + num;
	}

	private bool IsTouchActionTag(int tag)
	{
		if (tag > 300)
		{
			return tag < 399;
		}
		return false;
	}

	private bool TryGetTouchTagByRectTransform(RectTransform touchRect, out UniAnimActionTag tag)
	{
		tag = UniAnimActionTag.None;
		if (touchRect == null || string.IsNullOrEmpty(touchRect.name))
		{
			return false;
		}
		if (!Enum.TryParse<UniAnimActionTag>(touchRect.name, ignoreCase: false, out tag) || Enum.GetName(typeof(UniAnimActionTag), tag) != touchRect.name)
		{
			LogGame.LogError("触碰区域节点名[" + touchRect.name + "]无法匹配 UniAnimActionTag 枚举");
			tag = UniAnimActionTag.None;
			return false;
		}
		return true;
	}

	public void OnGiveGift(int giftId)
	{
		if (!IsPaused && !IsFormSwitching && !IsQuestionAction && !IsTimerRunning && fsm != null)
		{
			fsm.ChangeState(EUniAnimActionState.Gift);
			fsm.BroadcastEvent(EUniAnimActionEvent.GiveGift, giftId);
		}
	}

	public void OnNewMsg(int msgType)
	{
		if (!IsPaused && !IsFormSwitching && !IsQuestionAction && !IsTimerRunning && fsm != null)
		{
			fsm.ChangeState(EUniAnimActionState.NewMsg);
			fsm.BroadcastEvent(EUniAnimActionEvent.NewMsg, msgType);
		}
	}

	public void PlayQuestionAction(int action)
	{
		if (!IsPaused && !IsTimerRunning)
		{
			questionAction = action;
			fsm?.ChangeState(EUniAnimActionState.QuestionAction);
		}
	}

	public bool CanStartTimer()
	{
		if (!IsPaused && fsm != null)
		{
			return HasValidTimerConfig();
		}
		return false;
	}

	public bool TryStartTimer()
	{
		if (IsPaused || fsm == null || !HasValidTimerConfig())
		{
			return false;
		}
		if (!fsm.isActive)
		{
			fsm.Start(EUniAnimActionState.Idle);
		}
		if (fsm.currentStateId != EUniAnimActionState.Idle)
		{
			return false;
		}
		int serverTimestampSec = Singleton<GameServerModule>.Instance.ServerTimestampSec;
		_timerRequest = new UniAnimTimerRequest
		{
			formId = formId,
			actionIds = formConfig.TimerCv,
			startServerTimeSec = serverTimestampSec
		};
		timerStartServerTimeSec = serverTimestampSec;
		isTimerCompleted = false;
		fsm.ChangeState(EUniAnimActionState.Timer);
		return fsm.currentStateId == EUniAnimActionState.Timer;
	}

	public void StopTimer()
	{
		if (IsTimerRunning)
		{
			fsm.BroadcastEvent(EUniAnimActionEvent.TimerExit);
		}
	}

	public void SetTimerCompleted()
	{
		isTimerCompleted = true;
	}

	private void ClearTimerData()
	{
		_timerRequest = default;
		timerStartServerTimeSec = 0;
		isTimerCompleted = false;
	}

	private bool HasValidTimerConfig()
	{
		if (formConfig?.TimerCv == null)
		{
			return false;
		}
		for (int i = 0; i < formConfig.TimerCv.Count; i++)
		{
			if (formConfig.TimerCv.get_Item(i) > 0)
			{
				return true;
			}
		}
		return false;
	}

	private int GetTimerElapsedSec()
	{
		if (!IsTimerRunning)
		{
			if (!isTimerCompleted)
			{
				return 0;
			}
			return 1800;
		}
		int num = Singleton<GameServerModule>.Instance.ServerTimestampSec - timerStartServerTimeSec;
		if (num < 0)
		{
			return 0;
		}
		if (num > 1800)
		{
			return 1800;
		}
		return num;
	}

	public void Pause()
	{
		if (IsPaused)
		{
			return;
		}
		IsPaused = true;
		StopCurrentAudio();
		CancelAllActions();
		CompleteTimelinePlayback(result: false);
		StopTimelineDirector();
		_timelinePath = null;
		HideActionText();
		if (fsm != null)
		{
			if (!fsm.isActive)
			{
				fsm.Start(EUniAnimActionState.Pause);
			}
			else
			{
				fsm.ChangeState(EUniAnimActionState.Pause);
			}
		}
		ApplyPauseToLoadedObject();
	}

	public void Resume()
	{
		if (!IsPaused)
		{
			return;
		}
		IsPaused = false;
		if (fsm != null)
		{
			if (!fsm.isActive)
			{
				fsm.Start(EUniAnimActionState.Idle);
			}
			else
			{
				fsm.ChangeState(EUniAnimActionState.Idle);
			}
		}
		if (!(_controller == null))
		{
			_controller.ApplyResumeFromUniAnim();
			PlayIdle();
			HoldInScreenByPos();
		}
	}

	private void ApplyPauseToLoadedObject()
	{
		if (!(_controller == null))
		{
			PlayIdle();
			_controller.ApplyPauseFromUniAnim();
		}
	}

	[CompilerGenerated]
	private bool _003CPlayTimelineInner_003Eg__IsCurrent_007C30_0(ref _003C_003Ec__DisplayClass30_0 P_0)
	{
		if (guid == P_0.nGuid)
		{
			return _timelineVersion == P_0.nVersion;
		}
		return false;
	}

	[CompilerGenerated]
	private bool _003CExecuteFormSwitch_003Eg__IsCurrent_007C126_0(ref _003C_003Ec__DisplayClass126_0 P_0)
	{
		if (P_0.version == _formSwitchVersion)
		{
			return P_0.nGuid == guid;
		}
		return false;
	}
}
