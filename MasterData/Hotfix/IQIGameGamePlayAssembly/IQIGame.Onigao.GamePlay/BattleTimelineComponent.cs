using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CriWare;
using CriWare.CriTimeline.Mana;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using IQIGame.Rendering;
using LFloatMath.Math;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public class BattleTimelineComponent : TComponent
{
	public enum ETimelineState
	{
		Idle,
		Loading,
		Loaded,
		Playing,
		Loop
	}

	public class TimelineInfo
	{
		public TimelineAssetInfo asset;

		public double closeUpEnd;

		public List<ExSignalEmitterData> effectSignals = new List<ExSignalEmitterData>();

		public bool firstFrameWithCameraTrack;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetTimelineAsset_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TimelineInfo> _003C_003Et__builder;

		public BattleTimelineComponent _003C_003E4__this;

		public string path;

		public int loadVersion;

		private TimelineInfo _003CrInfo_003E5__2;

		private int _003CnVersion_003E5__3;

		private TimelineAssetInfo _003CrAsset_003E5__4;

		private List<PlayableBinding> _003CrBindingOutputs_003E5__5;

		private UniTask<TimelineAssetInfo>.Awaiter _003C_003Eu__1;

		private int _003Ci_003E5__6;

		private UnityEngine.Object _003CrTrackObj_003E5__7;

		private UniTask<VideoPlayerForUI>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleTimelineComponent battleTimelineComponent = _003C_003E4__this;
			TimelineInfo result;
			try
			{
				UniTask<TimelineAssetInfo>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				UniTask<VideoPlayerForUI>.Awaiter awaiter2;
				if (num == 1)
				{
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0556;
				}
				if (!battleTimelineComponent._timelineCache.TryGetValue(path, out _003CrInfo_003E5__2))
				{
					_003CnVersion_003E5__3 = loadVersion;
					_003CrAsset_003E5__4 = null;
					awaiter = ManagerCenter.Timeline.Get(path).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00c9;
				}
				battleTimelineComponent._closeUpEnd = _003CrInfo_003E5__2.closeUpEnd;
				result = _003CrInfo_003E5__2;
				goto end_IL_000e;
				IL_073b:
				TimelineAssetInfoHandler timelineAssetInfoHandler;
				if (_003Ci_003E5__6 < _003CrBindingOutputs_003E5__5.Count)
				{
					_003CrTrackObj_003E5__7 = _003CrBindingOutputs_003E5__5.get_Item(_003Ci_003E5__6).sourceObject;
					if (!(_003CrTrackObj_003E5__7 == null))
					{
						if (!(_003CrTrackObj_003E5__7 is AnimationTrack key))
						{
							if (!(_003CrTrackObj_003E5__7 is ExSignalBindingTrack exSignalBindingTrack))
							{
								if (_003CrTrackObj_003E5__7 is UnitEffectTrack)
								{
									if (battleTimelineComponent.playableDirector.GetGenericBinding(_003CrTrackObj_003E5__7) == null)
									{
										battleTimelineComponent.playableDirector.SetGenericBinding(_003CrTrackObj_003E5__7, battleTimelineComponent.driver);
									}
									UnityEngine.Object referenceValue = battleTimelineComponent.playableDirector.GetReferenceValue(1, out var idValid);
									if (idValid)
									{
										timelineAssetInfoHandler = referenceValue as TimelineAssetInfoHandler;
										if ((object)timelineAssetInfoHandler != null)
										{
											goto IL_048e;
										}
									}
									timelineAssetInfoHandler = ScriptableObject.CreateInstance<TimelineAssetInfoHandler>();
									battleTimelineComponent.playableDirector.SetReferenceValue(1, timelineAssetInfoHandler);
									goto IL_048e;
								}
								if (!(_003CrTrackObj_003E5__7 is DummyHideTrack) && !(_003CrTrackObj_003E5__7 is BattleHideTrack) && !(_003CrTrackObj_003E5__7 is BattlePosTrack) && !(_003CrTrackObj_003E5__7 is BattleCameraMoveToTargetTrack))
								{
									if (!(_003CrTrackObj_003E5__7 is CriManaTrack))
									{
										if (!(_003CrTrackObj_003E5__7 is CriwareAudioTrack))
										{
											if (!(_003CrTrackObj_003E5__7 is UnitCameraTrack unitCameraTrack))
											{
												if (!(_003CrTrackObj_003E5__7 is CelLightTrack))
												{
													if (_003CrTrackObj_003E5__7 is UIEffectTrack)
													{
														RectTransform padEffectParent = Singleton<BattleManager>.Instance.ctrl.orderCtrl.padEffectParent;
														if (battleTimelineComponent.playableDirector.GetGenericBinding(_003CrTrackObj_003E5__7) == null)
														{
															battleTimelineComponent.playableDirector.SetGenericBinding(_003CrTrackObj_003E5__7, padEffectParent);
														}
													}
												}
												else
												{
													CelLight timelineLight = Singleton<BattleManager>.Instance.ctrl.sceneCtrl.timelineLight;
													if (battleTimelineComponent.playableDirector.GetGenericBinding(_003CrTrackObj_003E5__7) == null)
													{
														battleTimelineComponent.playableDirector.SetGenericBinding(_003CrTrackObj_003E5__7, timelineLight);
													}
												}
											}
											else
											{
												if (battleTimelineComponent.playableDirector.GetGenericBinding(_003CrTrackObj_003E5__7) == null)
												{
													battleTimelineComponent.playableDirector.SetGenericBinding(_003CrTrackObj_003E5__7, battleTimelineComponent.driver);
												}
												_003CrInfo_003E5__2.firstFrameWithCameraTrack = unitCameraTrack.start == 0.0;
											}
										}
										else if (battleTimelineComponent.playableDirector.GetGenericBinding(_003CrTrackObj_003E5__7) == null)
										{
											CriAtomSource criAtomSource = null;
											criAtomSource = ManagerCenter.Audio.GetAudioSource(AudioSourceType.SfxSource).Source;
											battleTimelineComponent.playableDirector.SetGenericBinding(_003CrTrackObj_003E5__7, criAtomSource);
										}
									}
									else if (battleTimelineComponent.playableDirector.GetGenericBinding(_003CrTrackObj_003E5__7) == null)
									{
										CriManaMovieMaterial criManaMovieMaterial = null;
										awaiter2 = Singleton<CommonVideoPlayManager>.Instance.GetOrCreatePlayer().GetAwaiter();
										if (!awaiter2.IsCompleted)
										{
											num = (_003C_003E1__state = 1);
											_003C_003Eu__2 = awaiter2;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
											return;
										}
										goto IL_0556;
									}
								}
								else if (battleTimelineComponent.playableDirector.GetGenericBinding(_003CrTrackObj_003E5__7) == null)
								{
									battleTimelineComponent.playableDirector.SetGenericBinding(_003CrTrackObj_003E5__7, battleTimelineComponent.driver);
								}
							}
							else
							{
								if (exSignalBindingTrack.muted)
								{
									goto IL_0729;
								}
								if (battleTimelineComponent.playableDirector.GetGenericBinding(exSignalBindingTrack) == null)
								{
									battleTimelineComponent.playableDirector.SetGenericBinding(exSignalBindingTrack, battleTimelineComponent.signalReceiver);
								}
								IEnumerator<IMarker> enumerator = exSignalBindingTrack.GetMarkers().GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										IMarker current = enumerator.Current;
										if (!(current is ExtendExSignalEmitter extendExSignalEmitter))
										{
											continue;
										}
										for (int i = 0; i < extendExSignalEmitter.signals.Count; i++)
										{
											ExSignalEmitterData exSignalEmitterData = extendExSignalEmitter.signals.get_Item(i);
											switch (exSignalEmitterData.type)
											{
											case EExSignalType.CloseUp:
												if (exSignalEmitterData.paramStr == null || exSignalEmitterData.paramStr.Length == 0 || string.IsNullOrEmpty(exSignalEmitterData.paramStr[0]))
												{
													_003CrInfo_003E5__2.closeUpEnd = current.time;
												}
												else if (_003CrInfo_003E5__2.closeUpEnd == 0.0)
												{
													_003CrInfo_003E5__2.closeUpEnd = current.time;
												}
												break;
											case EExSignalType.SkillEffect:
												_003CrInfo_003E5__2.effectSignals.Add(exSignalEmitterData);
												break;
											}
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										enumerator?.Dispose();
									}
								}
							}
						}
						else if (battleTimelineComponent.playableDirector.GetGenericBinding(key) == null)
						{
							BattleAnimationComponent component = battleTimelineComponent.unit.GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent);
							battleTimelineComponent.playableDirector.SetGenericBinding(key, component.animator);
						}
						goto IL_0722;
					}
					goto IL_0729;
				}
				ListPool<PlayableBinding>.Put(_003CrBindingOutputs_003E5__5);
				battleTimelineComponent._closeUpEnd = _003CrInfo_003E5__2.closeUpEnd;
				battleTimelineComponent._timelineCache.TryAdd(path, _003CrInfo_003E5__2);
				result = _003CrInfo_003E5__2;
				goto end_IL_000e;
				IL_048e:
				timelineAssetInfoHandler.assetInfo = _003CrAsset_003E5__4;
				goto IL_0722;
				IL_0556:
				VideoPlayerForUI result2 = awaiter2.GetResult();
				if (result2 != null && battleTimelineComponent.CheckTimelineAsset(_003CnVersion_003E5__3, _003CrAsset_003E5__4))
				{
					CriManaMovieMaterial criManaMovieMaterial = result2.rawVideoPlayer;
					battleTimelineComponent.playableDirector.SetGenericBinding(_003CrTrackObj_003E5__7, criManaMovieMaterial);
					goto IL_0722;
				}
				if (_003CnVersion_003E5__3 == battleTimelineComponent._timelineVersion && battleTimelineComponent.unit != null && Singleton<BattleManager>.Instance.ctrl != null)
				{
					LogGame.LogError($"单位[{battleTimelineComponent.unit.configID}]加载Timeline[{path}]失败：视频播放器获取失败或Timeline资源已失效");
				}
				ListPool<PlayableBinding>.Put(_003CrBindingOutputs_003E5__5);
				ManagerCenter.Timeline.HideAsset(_003CrAsset_003E5__4);
				result = null;
				goto end_IL_000e;
				IL_0729:
				_003Ci_003E5__6++;
				goto IL_073b;
				IL_0722:
				_003CrTrackObj_003E5__7 = null;
				goto IL_0729;
				IL_00c9:
				TimelineAssetInfo result3 = awaiter.GetResult();
				_003CrAsset_003E5__4 = result3;
				if (battleTimelineComponent.CheckTimelineAsset(_003CnVersion_003E5__3, _003CrAsset_003E5__4))
				{
					_003CrInfo_003E5__2 = new TimelineInfo
					{
						asset = _003CrAsset_003E5__4
					};
					_003CrBindingOutputs_003E5__5 = ListPool<PlayableBinding>.Get();
					_003CrAsset_003E5__4.asset.GetOutputs(includeMarkerTrack: false, _003CrBindingOutputs_003E5__5);
					_003Ci_003E5__6 = 0;
					goto IL_073b;
				}
				if (_003CnVersion_003E5__3 == battleTimelineComponent._timelineVersion && battleTimelineComponent.unit != null && (BattleClientUtil.IsEditorMode || Singleton<BattleManager>.Instance.ctrl != null))
				{
					LogGame.LogError($"单位[{battleTimelineComponent.unit.configID}]加载Timeline[{path}]失败");
				}
				if (_003CrAsset_003E5__4 != null && !BattleClientUtil.IsEditorMode)
				{
					ManagerCenter.Timeline.HideAsset(_003CrAsset_003E5__4);
				}
				result = null;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrInfo_003E5__2 = null;
				_003CrAsset_003E5__4 = null;
				_003CrBindingOutputs_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrInfo_003E5__2 = null;
			_003CrAsset_003E5__4 = null;
			_003CrBindingOutputs_003E5__5 = null;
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
	private struct _003CPrepareTimelineWithCommand_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TimelineInfo> _003C_003Et__builder;

		public BattleTimelineComponent _003C_003E4__this;

		public BattleCommand_StartPart command;

		public string key;

		private int _003CnVersion_003E5__2;

		private UniTask<TimelineInfo>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleTimelineComponent battleTimelineComponent = _003C_003E4__this;
			TimelineInfo result2;
			try
			{
				if (num != 0)
				{
					_003CnVersion_003E5__2 = ++battleTimelineComponent._timelineVersion;
				}
				try
				{
					UniTask<TimelineInfo>.Awaiter awaiter;
					if (num != 0)
					{
						battleTimelineComponent.curTimelinePart = command?.partGuid ?? 0;
						battleTimelineComponent.curEffectiveDelay = 0;
						battleTimelineComponent.curState = ETimelineState.Loading;
						battleTimelineComponent.curTimelineSignaleTrigger = -1;
						string timelineLoadPath = battleTimelineComponent.GetTimelineLoadPath(key);
						awaiter = battleTimelineComponent.GetTimelineAsset(timelineLoadPath, _003CnVersion_003E5__2).GetAwaiter();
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
					TimelineInfo result = awaiter.GetResult();
					if (_003CnVersion_003E5__2 != battleTimelineComponent._timelineVersion || battleTimelineComponent.curState != ETimelineState.Loading)
					{
						result2 = null;
					}
					else if (result == null || result.asset == null)
					{
						battleTimelineComponent.curState = ETimelineState.Idle;
						result2 = null;
					}
					else
					{
						battleTimelineComponent._closeUpEnd = result.closeUpEnd;
						battleTimelineComponent.curState = ETimelineState.Loaded;
						result2 = result;
					}
				}
				catch (OperationCanceledException)
				{
					if (_003CnVersion_003E5__2 == battleTimelineComponent._timelineVersion)
					{
						if (battleTimelineComponent.curState == ETimelineState.Loading)
						{
							battleTimelineComponent.curState = ETimelineState.Idle;
						}
						throw;
					}
					result2 = null;
				}
				catch (Exception e)
				{
					if (_003CnVersion_003E5__2 != battleTimelineComponent._timelineVersion)
					{
						result2 = null;
					}
					else
					{
						battleTimelineComponent.curState = ETimelineState.Idle;
						LogGame.LogError($"单位[{battleTimelineComponent.unit?.configID}]在技能[{command?.skillID}]准备Timeline[{key}]时发生异常");
						LogGame.LogException(e);
						result2 = null;
					}
				}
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

	private readonly Dictionary<string, TimelineInfo> _timelineCache = new Dictionary<string, TimelineInfo>();

	private double _closeUpEnd;

	public int curEffectiveIndex;

	public int curEffectiveDelay;

	public List<int>[] curPartTargetList;

	public LVector2 curPartTargetPos;

	private Action onPlayStoped;

	private Action<UnitView, ExSignalEmitterData> onTimelineSignalEvent;

	public UnitView unit;

	private UnitViewComponent viewComp;

	private readonly Dictionary<string, List<int>> _timelineSignalCallback = new Dictionary<string, List<int>>();

	private int _timelineVersion;

	private long _dragCameraLockKey;

	private double time;

	private bool unscaleTime;

	private bool startWithCurrent;

	private CancellationTokenSource cancellation;

	private uint _timelineTimeoutTimer;

	private bool playBack;

	public long curTimelinePart { get; private set; }

	public int curTimelineSignaleTrigger { get; private set; }

	private ResLoader loader => viewComp.resLoader;

	private BattleCommand_StartPart partCommand { get; set; }

	public TimelineInfo curTimeline { get; private set; }

	public ETimelineState curState { get; private set; }

	public bool isPause { get; private set; }

	private PlayableDirector playableDirector => viewComp.playableDirector;

	private BehaviorFeatureComp behaviorFeatureComp => viewComp.behaviorFeatureComp;

	private ExSignalReceiverBinding signalReceiver => viewComp.signalReceiver;

	private EntityDriver driver => viewComp.driver;

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
	}

	public void Initialize()
	{
		viewComp = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		curState = ETimelineState.Idle;
		curEffectiveDelay = 0;
		isPause = Singleton<BattleManager>.Instance.ctrl?.pause ?? false;
	}

	protected override void OnDispose()
	{
		Stop();
		unit = null;
		foreach (KeyValuePair<string, TimelineInfo> item in _timelineCache)
		{
			ManagerCenter.Timeline.HideAsset(item.Value.asset);
		}
		_timelineCache.Clear();
	}

	private void OnStop(Action<UnitView, ExSignalEmitterData> onEffectiveCallback)
	{
		playableDirector.Stop();
		if (unit != null)
		{
			unit.GetComponent<BattleAnimationComponent>(ETComponentType.BattleAnimationComponent).Enable();
		}
		if (onEffectiveCallback != null)
		{
			UnRegisterTimelineEvent(onEffectiveCallback);
		}
		curState = ETimelineState.Idle;
		ReleaseDragCameraLock();
	}

	private void ReleaseDragCameraLock()
	{
		if (_dragCameraLockKey != 0L)
		{
			Singleton<BattleManager>.Instance.ctrl?.cameraCtrl.ReleaseDragCameraLock(_dragCameraLockKey);
			_dragCameraLockKey = 0L;
		}
	}

	private void JumpTimeline(double time)
	{
		if ((curState == ETimelineState.Playing || curState == ETimelineState.Loop) && !(curTimeline?.asset?.asset == null))
		{
			this.time = time;
			if ((bool)behaviorFeatureComp)
			{
				behaviorFeatureComp.SetTime(curTimeline.asset.asset, this.time);
			}
			else
			{
				playableDirector.time = this.time;
				playableDirector.Evaluate();
			}
			StopTimelineTimeoutTimer();
			if (curState == ETimelineState.Playing && !isPause)
			{
				float num = (float)(playableDirector.duration - playableDirector.time) + 0.1f;
				StartTimelineTimeout(num);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CGetTimelineAsset_003Ed__60))]
	private UniTask<TimelineInfo> GetTimelineAsset(string path, int loadVersion)
	{
		_003CGetTimelineAsset_003Ed__60 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<TimelineInfo>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine.loadVersion = loadVersion;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private bool CheckTimelineAsset(int version, TimelineAssetInfo assetInfo)
	{
		if (unit == null || assetInfo == null || assetInfo.asset == null || _timelineVersion != version || Singleton<BattleManager>.Instance.ctrl == null)
		{
			return false;
		}
		return true;
	}

	private string GetTimelineLoadPath(string timelineName)
	{
		string resName = viewComp.curRes.resName;
		if (viewComp.curRes.entityType == 0)
		{
			return PathConstant.GetHeroTimelinePath(resName, timelineName);
		}
		return PathConstant.GetMonsterTimelinePath(resName, timelineName);
	}

	public List<int> GetCurTarget(int effectiveIndex)
	{
		List<int> list = null;
		if (curPartTargetList != null)
		{
			if (effectiveIndex >= 0)
			{
				effectiveIndex--;
				int num = curTimelineSignaleTrigger + 1;
				if (effectiveIndex >= 0)
				{
					num = effectiveIndex;
				}
				list = ((num < curPartTargetList.Length) ? curPartTargetList?.Get(num) : curPartTargetList?.Get(curTimelineSignaleTrigger));
			}
			else
			{
				list = new List<int>();
				for (int i = 0; i < curPartTargetList.Length; i++)
				{
					list.AddRange(curPartTargetList[i]);
				}
			}
		}
		return list;
	}

	public Vector3 GetCurTargetPos(int effectiveIndex)
	{
		List<int> curTarget = GetCurTarget(effectiveIndex);
		if (curTarget != null && curTarget.Count > 0)
		{
			UnitView unitView = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(curTarget.get_Item(0));
			if (unitView != null)
			{
				return unitView.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).position;
			}
		}
		return unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).position;
	}

	private void RegisterTimelineEvent(Action<UnitView, ExSignalEmitterData> onEvent)
	{
		signalReceiver.RegisterAction(string.Empty, OnEffectCallBack);
		onTimelineSignalEvent = (Action<UnitView, ExSignalEmitterData>)Delegate.Combine(onTimelineSignalEvent, onEvent);
	}

	private void UnRegisterTimelineEvent(Action<UnitView, ExSignalEmitterData> onEvent)
	{
		signalReceiver.UnRegisterAction(string.Empty, OnEffectCallBack);
		if (onEvent == null)
		{
			onTimelineSignalEvent = null;
		}
		else
		{
			onTimelineSignalEvent = (Action<UnitView, ExSignalEmitterData>)Delegate.Remove(onTimelineSignalEvent, onEvent);
		}
	}

	private void OnEffectCallBack(ExSignalReceiverBinding binding, ExSignalEmitter signal)
	{
		if (!(binding != signalReceiver) && signal is ExtendExSignalEmitter extendExSignalEmitter)
		{
			for (int i = 0; i < extendExSignalEmitter.signals.Count; i++)
			{
				onTimelineSignalEvent?.Invoke(unit, extendExSignalEmitter.signals.get_Item(i));
			}
		}
	}

	public async UniTask PlayTimeline(string key, Action<UnitView, ExSignalEmitterData> onEffectiveCallback = null)
	{
		if (curState != ETimelineState.Idle)
		{
			LogGame.LogWarning($"单位[{unit?.configID}]当前timeline状态[{curState}]，忽略重复播放[{key}]");
			return;
		}
		TimelineInfo info = await PrepareTimelineWithCommand(key, null);
		if (Singleton<BattleManager>.Instance.ctrl != null)
		{
			await PlayTimelineWithTimelineInfo(info, null, onEffectiveCallback);
		}
	}

	[AsyncStateMachine(typeof(_003CPrepareTimelineWithCommand_003Ed__70))]
	public UniTask<TimelineInfo> PrepareTimelineWithCommand(string key, BattleCommand_StartPart command)
	{
		_003CPrepareTimelineWithCommand_003Ed__70 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<TimelineInfo>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.key = key;
		stateMachine.command = command;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public async UniTask PlayTimelineWithTimelineInfo(TimelineInfo info, BattleCommand_StartPart command, Action<UnitView, ExSignalEmitterData> onEffectiveCallback = null)
	{
		if (curState != ETimelineState.Loaded || info == null)
		{
			return;
		}
		if (onEffectiveCallback == null)
		{
			onEffectiveCallback = TriggerTimelineSignal;
		}
		cancellation?.Cancel();
		cancellation?.Dispose();
		cancellation = new CancellationTokenSource();
		if (!BattleClientUtil.IsEditorMode)
		{
			ReleaseDragCameraLock();
			_dragCameraLockKey = Singleton<BattleManager>.Instance.ctrl.cameraCtrl.AcquireDragCameraLock();
			if (!info.firstFrameWithCameraTrack)
			{
				Singleton<BattleManager>.Instance.ctrl.cameraCtrl.ResetCamera();
			}
		}
		UnRegisterTimelineEvent(onEffectiveCallback);
		curTimeline = info;
		RegisterTimelineEvent(onEffectiveCallback);
		playableDirector.playableAsset = info.asset.asset;
		partCommand = command;
		double duration = playableDirector.duration;
		double initialTime = (playBack ? duration : 0.0);
		playableDirector.initialTime = initialTime;
		if (!startWithCurrent)
		{
			time = initialTime;
		}
		curState = ETimelineState.Playing;
		try
		{
			if ((bool)behaviorFeatureComp)
			{
				behaviorFeatureComp.AddTimelineAsset(info.asset.asset);
			}
			if (!playBack)
			{
				UniTask uniTask = PlayTimelineInternal(info.asset.asset, cancellation);
				if (isPause)
				{
					PauseInner();
				}
				await uniTask;
			}
			else
			{
				UniTask uniTask2 = PlayTimelineFrame(duration, cancellation);
				if (isPause)
				{
					PauseInner();
				}
				await uniTask2;
			}
		}
		finally
		{
			if ((bool)behaviorFeatureComp)
			{
				behaviorFeatureComp.RemoveTimelineAsset(info.asset.asset);
			}
			onPlayStoped?.Invoke();
			OnStop(onEffectiveCallback);
			curState = ETimelineState.Idle;
			curTimeline = null;
			partCommand = null;
			cancellation?.Dispose();
			cancellation = null;
		}
	}

	private async UniTask PlayTimelineInternal(TimelineAsset asset, CancellationTokenSource cancel)
	{
		AutoResetUniTaskCompletionSource tcs = AutoResetUniTaskCompletionSource.Create();
		playableDirector.time = 0.0;
		Action<PlayableDirector> onStopped = (PlayableDirector pd) =>
		{
			if (tcs != null)
			{
				AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = tcs;
				tcs = null;
				autoResetUniTaskCompletionSource.TrySetResult();
			}
			StopTimelineTimeoutTimer();
		};
		playableDirector.stopped += onStopped;
		if ((bool)behaviorFeatureComp)
		{
			behaviorFeatureComp.PlayTimelineAsset(asset);
		}
		else
		{
			playableDirector.playableAsset = asset;
			playableDirector.Play();
		}
		cancel?.Token.Register(() =>
		{
			if (tcs != null)
			{
				AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = tcs;
				tcs = null;
				autoResetUniTaskCompletionSource.TrySetCanceled();
			}
			StopTimelineTimeoutTimer();
		});
		float num = (float)playableDirector.duration + 0.1f;
		StartTimelineTimeout(num);
		try
		{
			await tcs.Task;
		}
		finally
		{
			playableDirector.stopped -= onStopped;
		}
	}

	private async UniTask PlayTimelineFrame(double duration, CancellationTokenSource cancel)
	{
		playableDirector.time = time;
		playableDirector.Evaluate();
		int nBack = ((!playBack) ? 1 : (-1));
		await UniTask.Yield();
		if (cancel.Token.IsCancellationRequested)
		{
			throw new OperationCanceledException(cancel.Token);
		}
		while (time <= duration && time >= 0.0)
		{
			if (!isPause)
			{
				float num = (unscaleTime ? Time.unscaledDeltaTime : Time.deltaTime);
				time += num * (float)nBack;
				if (time > duration)
				{
					time = duration;
					playableDirector.time = time;
					playableDirector.Evaluate();
					break;
				}
				if (time < 0.0)
				{
					time = 0.0;
					playableDirector.time = time;
					playableDirector.Evaluate();
					break;
				}
				playableDirector.time = time;
				playableDirector.Evaluate();
			}
			await UniTask.Yield();
			if (cancel.IsCancellationRequested)
			{
				cancel.Throw();
				break;
			}
		}
	}

	private void StartTimelineTimeout(float time)
	{
		StopTimelineTimeoutTimer();
		_timelineTimeoutTimer = Singleton<TimerManager>.Instance.StartTimer(() =>
		{
			if ((bool)playableDirector)
			{
				playableDirector.Stop();
			}
			if ((bool)behaviorFeatureComp)
			{
				behaviorFeatureComp.StopAndRestore();
			}
		}, time);
	}

	public void Stop()
	{
		_timelineVersion++;
		curEffectiveDelay = 0;
		if (curState == ETimelineState.Loading)
		{
			curState = ETimelineState.Idle;
			curTimeline = null;
			StopTimelineTimeoutTimer();
			return;
		}
		cancellation?.Cancel();
		StopTimelineTimeoutTimer();
		if (curState != ETimelineState.Idle)
		{
			OnStop(null);
		}
		partCommand = null;
		curTimeline = null;
		curState = ETimelineState.Idle;
	}

	public void Pause()
	{
		isPause = true;
		if (curState == ETimelineState.Playing || curState == ETimelineState.Loop)
		{
			PauseInner();
		}
	}

	private void PauseInner()
	{
		if (!isPause || (curState != ETimelineState.Playing && curState != ETimelineState.Loop))
		{
			return;
		}
		if (curTimeline?.asset?.asset == null)
		{
			LogGame.LogError($"单位[{unit?.configID}]播放timeline状态[{curState}]与资源不一致");
			Stop();
			return;
		}
		time = playableDirector.time;
		StopTimelineTimeoutTimer();
		if ((bool)behaviorFeatureComp)
		{
			behaviorFeatureComp.Pause();
		}
		else
		{
			playableDirector.Pause();
		}
	}

	public void Resume()
	{
		if (!isPause)
		{
			return;
		}
		isPause = false;
		if (curState != ETimelineState.Playing && curState != ETimelineState.Loop)
		{
			return;
		}
		if (curTimeline?.asset?.asset == null)
		{
			LogGame.LogError($"单位[{unit?.configID}]播放timeline状态[{curState}]与资源不一致");
			Stop();
			return;
		}
		if ((bool)behaviorFeatureComp)
		{
			behaviorFeatureComp.SetTime(curTimeline.asset.asset, time);
			behaviorFeatureComp.PlayContinue();
		}
		else
		{
			playableDirector.time = time;
			playableDirector.Play();
		}
		StopTimelineTimeoutTimer();
		if (curState == ETimelineState.Playing)
		{
			float num = (float)(playableDirector.duration - playableDirector.time) + 0.1f;
			StartTimelineTimeout(num);
		}
	}

	public void Loop()
	{
		if (curState == ETimelineState.Playing)
		{
			curState = ETimelineState.Loop;
			StopTimelineTimeoutTimer();
		}
	}

	public void ExitLoop()
	{
		if (curState == ETimelineState.Loop)
		{
			curState = ETimelineState.Playing;
			if (!isPause)
			{
				float num = (float)(playableDirector.duration - playableDirector.time) + 0.1f;
				StartTimelineTimeout(num);
			}
		}
	}

	public void JumpCloseUpEnd()
	{
		if (_closeUpEnd != 0.0)
		{
			JumpTimeline(_closeUpEnd);
		}
	}

	public void AddWaitingQueue(string key, int responseGUID)
	{
		Singleton<BattleManager>.Instance.ctrl.queueCtrl.RegisterWaitingQueue(responseGUID);
		if (!_timelineSignalCallback.TryGetValue(key, out var value))
		{
			value = new List<int>();
			_timelineSignalCallback.Add(key, value);
		}
		value.Add(responseGUID);
	}

	private void TriggerSignalCallback(string key)
	{
		if (_timelineSignalCallback.TryGetValue(key, out var value))
		{
			BattleRenderQueueController queueCtrl = Singleton<BattleManager>.Instance.ctrl.queueCtrl;
			for (int i = 0; i < value.Count; i++)
			{
				queueCtrl.OnWaitComplete(value.get_Item(i));
			}
			value.Clear();
		}
	}

	private void TriggerTimelineSignal(UnitView unit, ExSignalEmitterData signalData)
	{
		switch (signalData.type)
		{
		case EExSignalType.SkillEffect:
			curTimelineSignaleTrigger++;
			break;
		case EExSignalType.CloseUp:
			if (!signalData.paramBool[0])
			{
				CloseUpParam param = new CloseUpParam
				{
					unit = unit
				};
				Singleton<BattleManager>.Instance.ctrl.closeUpCtrl.OnCloseUp(param).Forget();
			}
			else
			{
				Singleton<BattleManager>.Instance.ctrl.closeUpCtrl.CloseUpEnd();
			}
			break;
		case EExSignalType.Callback:
			unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).TriggerSignalCallback(signalData.paramStr.Get(0));
			break;
		case EExSignalType.FakeHit:
		{
			EffectComponent component = unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent);
			int num = signalData.paramInt.Get(0);
			int effectiveIndex = signalData.paramInt.Get(1);
			string hitEffectBySkill = component.GetHitEffectBySkill((EDamageType)(1 << num), partCommand?.skillID ?? 0);
			if (string.IsNullOrEmpty(hitEffectBySkill))
			{
				break;
			}
			List<int> curTarget = GetCurTarget(effectiveIndex);
			for (int i = 0; i < curTarget.Count; i++)
			{
				UnitView unitView = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(curTarget.get_Item(i));
				if (unitView != null)
				{
					unitView.GetComponent<EffectComponent>(ETComponentType.EffectComponent).AddHitEffect(hitEffectBySkill);
					unitView.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).OnHit();
				}
			}
			break;
		}
		}
	}

	private void StopTimelineTimeoutTimer()
	{
		if (_timelineTimeoutTimer != 0)
		{
			uint timelineTimeoutTimer = _timelineTimeoutTimer;
			_timelineTimeoutTimer = 0u;
			Singleton<TimerManager>.Instance.StopTimer(timelineTimeoutTimer);
		}
	}
}
