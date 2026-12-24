namespace Slate
{
	public abstract class StoryFlowAnimatorBlendTrackBase : StoryFlowTransitionDrivenTrackBase
	{
		private readonly struct AnimationSamplingFrame
		{
			private readonly bool _hasClipCoverage;

			private readonly IList<StoryFlowAnimationClipState> _poseStates;

			public bool HasClipCoverage => _hasClipCoverage;

			public IList<StoryFlowAnimationClipState> PoseStates => _poseStates;

			public AnimationSamplingFrame(bool hasClipCoverage, IList<StoryFlowAnimationClipState> poseStates)
			{
				_hasClipCoverage = hasClipCoverage;
				_poseStates = poseStates;
			}
		}

		private readonly struct AnimationPlaybackFrame
		{
			private readonly float _effectivePreviousTime;

			private readonly bool _interactiveLayerMuteActive;

			private readonly StoryFlowTransitionMode _transitionMode;

			private readonly float _transitionDuration;

			public float EffectivePreviousTime => _effectivePreviousTime;

			public bool InteractiveLayerMuteActive => _interactiveLayerMuteActive;

			public StoryFlowTransitionMode TransitionMode => _transitionMode;

			public float TransitionDuration => _transitionDuration;

			public AnimationPlaybackFrame(float effectivePreviousTime, bool interactiveLayerMuteActive, StoryFlowTransitionMode transitionMode, float transitionDuration)
			{
				_effectivePreviousTime = effectivePreviousTime;
				_interactiveLayerMuteActive = interactiveLayerMuteActive;
				_transitionDuration = transitionDuration;
				_transitionMode = transitionMode;
			}
		}

		[UnityEngine.Header("轨道混合")]
		[InspectorName("轨道权重")]
		[Range(0f, 1f)]
		public float weight = 1908845755;

		[InspectorName("归一化重叠 Clip 权重")]
		public bool normalizeOverlappedClipWeights = (byte)(1) != 0;

		private const float DefaultAnimationJumpTransitionDuration = 1f;

		private StoryFlowCharacterRuntimeComponent _characterRuntime;

		private StoryFlowCharacterRuntimeComponent _evaluationRuntime;

		private readonly List<StoryFlowAnimationClipState> _currentPoseStates = new List<StoryFlowAnimationClipState>();

		private readonly List<StoryFlowAnimationClipState> _lastPoseStates = new List<StoryFlowAnimationClipState>();

		private readonly List<StoryFlowAnimationPlayableClipBinding> _clipBindings = new List<StoryFlowAnimationPlayableClipBinding>();

		private readonly StoryFlowAnimationGraphSettingsBuilder _graphSettingsBuilder = new StoryFlowAnimationGraphSettingsBuilder();

		private readonly List<StoryFlowBlendableAnimationClip> _blendableAnimationClips = new List<StoryFlowBlendableAnimationClip>();

		private StoryFlowTransitionResolution _lastTrackTransitionResolution;

		protected override float defaultJumpTransitionDuration => 1908845755;

		public override string info
		{
			get
			{
				int num = 2;
				List<StoryFlowBlendableAnimationClip> list = default;
				int num2 = default;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					default:
						list = ((StoryFlowAnimatorBlendTrackBase)(this)).RefreshBlendableAnimationClipBuffer();
						num2 = 0;
						num3 = 0;
						goto IL_00ee;
					case 1:
						if ((UnityEngine.Object)(((StoryFlowBlendableAnimationClip)(list[num3])).playableAnimationClip) != (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_002a;
					case 4:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_002a;
					case 5:
						if ((UnityEngine.Object)(list[num3]) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_002a;
					case 0:
						num3 += 1;
						goto IL_00ee;
					case 6:
						num = ((num3 >= list.Count) ? 3 : 5);
						break;
					case 3:
						{
							return StoryFlowSequencer.StoryFlowStringUtility.Format((string)("{0}: {1} | 权重: {2:0.##}"), (string)(((StoryFlowAnimatorBlendTrackBase)(this)).animationTrackProfile.infoClipLabel), (num2), (weight));
						}
						IL_00ee:
						num = 6;
						break;
						IL_002a:
						num = 0;
						break;
					}
				}
			}
		}

		protected abstract StoryFlowAnimationTrackProfile animationTrackProfile { get; }

		public override string trackDisplayName => ((StoryFlowAnimatorBlendTrackBase)(this)).animationTrackProfile.defaultTrackName;

		protected override bool evaluatesOnTrackEnter => (byte)(0) != 0;

		protected StoryFlowTransitionResolution LastTrackTransitionResolution => _lastTrackTransitionResolution;

		private List<StoryFlowBlendableAnimationClip> RefreshBlendableAnimationClipBuffer()
		{
			_blendableAnimationClips.Clear();
			((StoryFlowAnimatorBlendTrackBase)(this)).CollectBlendableAnimationClips((List<StoryFlowBlendableAnimationClip>)(_blendableAnimationClips));
			return _blendableAnimationClips;
		}

		protected abstract void CollectBlendableAnimationClips(List<StoryFlowBlendableAnimationClip> results);

		protected override bool OnInitializeTrack()
		{
			return (byte)(1) != 0;
		}

		private StoryFlowAnimationPlayableGraphSettings CreatePlayableGraphSettings()
		{
			((StoryFlowAnimationGraphSettingsBuilder)(_graphSettingsBuilder)).Begin((((StoryFlowAnimatorBlendTrackBase)(this)).CreateGlobalSettings()));
			((StoryFlowAnimationGraphSettingsBuilder)(_graphSettingsBuilder)).SetLayerSettings((((StoryFlowAnimatorBlendTrackBase)(this)).CreateLayerSettings()));
			return ((StoryFlowAnimationGraphSettingsBuilder)(_graphSettingsBuilder)).Build();
		}

		protected virtual StoryFlowAnimationGraphGlobalSettings CreateGlobalSettings()
		{
			return default;
		}

		protected virtual StoryFlowAnimationLayerSettings CreateLayerSettings()
		{
			return new StoryFlowAnimationLayerSettings
			{
				layerType = ((StoryFlowAnimatorBlendTrackBase)(this)).animationTrackProfile.layerType,
				priority = ((StoryFlowAnimatorBlendTrackBase)(this)).animationTrackProfile.layerPriority,
				weight = Mathf.Clamp01((ExprUtility.Multiply((weight), (((CutsceneTrack)(this)).GetTrackWeight())))),
				blendMode = ((StoryFlowAnimatorBlendTrackBase)(this)).animationTrackProfile.defaultBlendMode,
				normalizeOverlappedClipWeights = normalizeOverlappedClipWeights
			};
		}

		protected virtual bool ShouldDisableAnimatorRootMotion()
		{
			return (byte)(0) != 0;
		}

		protected override bool PrepareTrackEnterSubscription()
		{
			int num = 2;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).GetOrCreateContext((this)) != null;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				storyFlowCharacterRuntimeComponent = ((StoryFlowAnimatorBlendTrackBase)(this)).GetCharacterRuntime();
				num = ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) != (UnityEngine.Object)(null) ? 0 : 1);
			}
		}

		protected override string GetIconResourceName()
		{
			return "PlayIcon";
		}

		protected unsafe override bool TryBeginTrackEvaluation()
		{
			return ((StoryFlowAnimatorBlendTrackBase)(this)).TryPrepareAnimationUpdate(out _evaluationRuntime);
		}

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			((StoryFlowAnimatorBlendTrackBase)(this)).ReleaseCharacterRuntimeOwner();
		}

		public void NotifyClipCoverageChanged()
		{
			((StoryFlowSequencerTrackBase)(this)).RequestTrackEvaluation((((Slate.IDirector)(((CutsceneTrack)(this)).root)).currentTime), (((Slate.IDirector)(((CutsceneTrack)(this)).root)).previousTime));
		}

		protected override void OnEvaluateTrack(float rootTime, float previousRootTime)
		{
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTrackEvaluationSignals((rootTime), (previousRootTime));
			AnimationSamplingFrame animationSamplingFrame = ((StoryFlowAnimatorBlendTrackBase)(this)).SampleAnimationFrame((rootTime));
			AnimationPlaybackFrame animationPlaybackFrame = ((StoryFlowAnimatorBlendTrackBase)(this)).EvaluatePlaybackFrame((rootTime), (storyFlowTrackEvaluationSignals), (animationSamplingFrame));
			((StoryFlowAnimatorBlendTrackBase)(this)).RememberLastPoseIfNeeded((animationSamplingFrame));
			StoryFlowAnimationSubmission storyFlowAnimationSubmission = ((StoryFlowAnimatorBlendTrackBase)(this)).CreateAnimationSubmission((rootTime), (animationSamplingFrame), (animationPlaybackFrame));
			((StoryFlowCharacterRuntimeComponent)(_evaluationRuntime)).SubmitAnimation((storyFlowAnimationSubmission), (this));
		}

		private bool TryPrepareAnimationUpdate(out StoryFlowCharacterRuntimeComponent runtime)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					runtime = null;
					num = ((((CutsceneTrack)(this)).root == null) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					runtime = ((StoryFlowAnimatorBlendTrackBase)(this)).PrepareCharacterRuntimeOwner();
					return (UnityEngine.Object)(runtime) != (UnityEngine.Object)(null);
				}
			}
		}

		private AnimationSamplingFrame SampleAnimationFrame(float rootTime)
		{
			int num = 4;
			int num4 = default;
			int num2 = default;
			List<StoryFlowAnimationClipState> list = default;
			while (true)
			{
				int num5;
				List<StoryFlowAnimationClipState> list2;
				int num3;
				switch (num)
				{
				case 0:
					num5 = num4;
					list2 = _lastPoseStates;
					goto IL_0083;
				case 1:
					num5 = num4;
					list2 = _currentPoseStates;
					goto IL_0083;
				default:
					num3 = (((StoryFlowAnimatorBlendTrackBase)(this)).CollectPoseStates((rootTime), (List<StoryFlowAnimationClipState>)(_currentPoseStates)) ? 1 : 0);
					if (num3 == 0)
					{
						num4 = num3;
						num = 2;
						break;
					}
					goto IL_007a;
				case 2:
					num3 = num4;
					if (((StoryFlowAnimatorBlendTrackBase)(this)).animationTrackProfile.keepLastPoseWhenNoClipCoverage)
					{
						num4 = num3;
						num = 0;
						break;
					}
					goto IL_007a;
				case 3:
					{
						int hasClipCoverage = num2;
						List<StoryFlowAnimationClipState> poseStates = list;
						return new AnimationSamplingFrame((byte)hasClipCoverage != 0, poseStates);
					}
					IL_0083:
					list = list2;
					num2 = num5;
					num = 3;
					break;
					IL_007a:
					num4 = num3;
					num = 1;
					break;
				}
			}
		}

		private unsafe AnimationPlaybackFrame EvaluatePlaybackFrame(float rootTime, StoryFlowTrackEvaluationSignals signals, AnimationSamplingFrame samplingFrame)
		{
			int num = 3;
			StoryFlowAnimatorBlendTrackBase storyFlowAnimatorBlendTrackBase3 = default;
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals3 = default;
			float num6 = default;
			int num8 = default;
			StoryFlowAnimatorBlendTrackBase storyFlowAnimatorBlendTrackBase = default;
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = default;
			float num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				StoryFlowAnimatorBlendTrackBase storyFlowAnimatorBlendTrackBase2;
				StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals2;
				float num5;
				int num7;
				int num9;
				switch (num)
				{
				case 2:
					storyFlowAnimatorBlendTrackBase2 = storyFlowAnimatorBlendTrackBase3;
					storyFlowTrackEvaluationSignals2 = storyFlowTrackEvaluationSignals3;
					num5 = num6;
					num7 = num8;
					num9 = 1;
					goto IL_00ad;
				case 1:
					storyFlowAnimatorBlendTrackBase2 = storyFlowAnimatorBlendTrackBase3;
					storyFlowTrackEvaluationSignals2 = storyFlowTrackEvaluationSignals3;
					num5 = num6;
					num7 = num8;
					num9 = (((((StoryFlowSequencerTrackBase)(this)).earlyOutWhenNoClipCoverage ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00ad;
				case 0:
					{
						StoryFlowTransitionResolution storyFlowTransitionResolution = (_lastTrackTransitionResolution = ((StoryFlowTransitionDrivenTrackBase)(storyFlowAnimatorBlendTrackBase)).ResolveTransition((storyFlowTrackEvaluationSignals), (num2), (((byte)num3)) != 0, (((byte)num4)) != 0));
						StoryFlowAnimationTimelineInteractionKind storyFlowAnimationTimelineInteractionKind = StoryFlowAnimationPlaybackPolicy.ResolveInteractionKind((StoryFlowTimelineGuiInteractionKind)((int)signals.guiInteractionKind), (storyFlowTransitionResolution));
						StoryFlowAnimationLayerDescriptor storyFlowAnimationLayerDescriptor = StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)((int)((StoryFlowAnimatorBlendTrackBase)(this)).animationTrackProfile.layerType));
						bool interactiveLayerMuteActive = StoryFlowAnimationPlaybackPolicy.ShouldMuteLayerForInteraction((StoryFlowAnimationTimelineInteractionKind)((int)storyFlowAnimationTimelineInteractionKind), (storyFlowAnimationLayerDescriptor));
						return new AnimationPlaybackFrame(signals.effectivePreviousTime, interactiveLayerMuteActive, storyFlowTransitionResolution.mode, storyFlowTransitionResolution.transitionDuration);
					}
					IL_00ad:
					num4 = num9;
					num3 = num7;
					num2 = num5;
					storyFlowTrackEvaluationSignals = storyFlowTrackEvaluationSignals2;
					storyFlowAnimatorBlendTrackBase = storyFlowAnimatorBlendTrackBase2;
					num = 0;
					continue;
				}
				StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals4 = signals;
				bool flag = ((StoryFlowAnimatorBlendTrackBase)(this)).HasSharedIdentityWithLastFrame(((((StoryFlowAnimatorBlendTrackBase.AnimationSamplingFrame*)((nint)(&samplingFrame)))->HasClipCoverage ? ((byte)1) : ((byte)0))) != 0);
				if (!((StoryFlowAnimatorBlendTrackBase.AnimationSamplingFrame*)((nint)(&samplingFrame)))->HasClipCoverage)
				{
					num8 = (flag ? 1 : 0);
					num6 = rootTime;
					storyFlowTrackEvaluationSignals3 = storyFlowTrackEvaluationSignals4;
					storyFlowAnimatorBlendTrackBase3 = this;
					num = 1;
				}
				else
				{
					num8 = (flag ? 1 : 0);
					num6 = rootTime;
					storyFlowTrackEvaluationSignals3 = storyFlowTrackEvaluationSignals4;
					storyFlowAnimatorBlendTrackBase3 = this;
					num = 2;
				}
			}
		}

		private bool HasSharedIdentityWithLastFrame(bool hasClipCoverage)
		{
			int num;
			if (hasClipCoverage)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					return StoryFlowTimelineStateKeyUtility.HasSharedClipIdentity((IList<StoryFlowAnimationClipState>)(_lastPoseStates), (IList<StoryFlowAnimationClipState>)(_currentPoseStates));
				}
				if (_lastPoseStates.Count == 0)
				{
					break;
				}
				num = 2;
			}
			goto IL_0028;
		}

		private unsafe void RememberLastPoseIfNeeded(AnimationSamplingFrame samplingFrame)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((StoryFlowAnimatorBlendTrackBase.AnimationSamplingFrame*)((nint)(&samplingFrame)))->HasClipCoverage)
					{
						break;
					}
					return;
				case 0:
					StoryFlowAnimationStateUtility.CopyStates((IList<StoryFlowAnimationClipState>)(_currentPoseStates), (List<StoryFlowAnimationClipState>)(_lastPoseStates));
					return;
				}
				num = 0;
			}
		}

		private unsafe StoryFlowAnimationSubmission CreateAnimationSubmission(float rootTime, AnimationSamplingFrame samplingFrame, AnimationPlaybackFrame playbackFrame)
		{
			StoryFlowAnimationTrackProfile storyFlowAnimationTrackProfile = ((StoryFlowAnimatorBlendTrackBase)(this)).animationTrackProfile;
			return new StoryFlowAnimationSubmission(((CutsceneTrack)(this)).name, ((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0)), storyFlowAnimationTrackProfile.stateKind, storyFlowAnimationTrackProfile.layerType, storyFlowAnimationTrackProfile.layerPriority, rootTime, ((StoryFlowAnimatorBlendTrackBase.AnimationPlaybackFrame*)((nint)(&playbackFrame)))->EffectivePreviousTime, _clipBindings, ((StoryFlowAnimatorBlendTrackBase.AnimationSamplingFrame*)((nint)(&samplingFrame)))->PoseStates, ((StoryFlowAnimatorBlendTrackBase)(this)).CreatePlayableGraphSettings(), ((StoryFlowAnimatorBlendTrackBase)(this)).ShouldDisableAnimatorRootMotion(), ((StoryFlowAnimatorBlendTrackBase.AnimationPlaybackFrame*)((nint)(&playbackFrame)))->InteractiveLayerMuteActive, ((StoryFlowAnimatorBlendTrackBase.AnimationPlaybackFrame*)((nint)(&playbackFrame)))->TransitionDuration, ((StoryFlowTransitionDrivenTrackBase)(this)).jumpTransitionCurve, ((StoryFlowAnimatorBlendTrackBase.AnimationPlaybackFrame*)((nint)(&playbackFrame)))->TransitionMode);
		}

		private unsafe bool CollectPoseStates(float rootTime, List<StoryFlowAnimationClipState> results)
		{
			int num = 7;
			AnimationClip animationClip = default;
			object obj = default;
			int num7 = default;
			List<StoryFlowBlendableAnimationClip> list = default;
			StoryFlowAnimationLayerType layerType = default;
			StoryFlowAnimationSampleClock sampleClock = default;
			StoryFlowBlendableAnimationClip storyFlowBlendableAnimationClip = default;
			StoryFlowClipIdentity key = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			float num6 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 10:
					animationClip = (AnimationClip)obj;
					if (!(UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_01fb;
				case 4:
					num = ((num7 >= list.Count) ? 11 : 12);
					break;
				default:
					results.Clear();
					_clipBindings.Clear();
					layerType = ((StoryFlowAnimatorBlendTrackBase)(this)).animationTrackProfile.layerType;
					sampleClock = ((StoryFlowAnimatorBlendTrackBase)(this)).animationTrackProfile.sampleClock;
					list = ((StoryFlowAnimatorBlendTrackBase)(this)).RefreshBlendableAnimationClipBuffer();
					num7 = 0;
					goto IL_0207;
				case 12:
					storyFlowBlendableAnimationClip = list[num7];
					if (!(UnityEngine.Object)(storyFlowBlendableAnimationClip) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_030c;
					}
					num = 0;
					break;
				case 1:
					if (!(rootTime >= ((Slate.ActionClip)(storyFlowBlendableAnimationClip)).endTime))
					{
						num = 9;
						break;
					}
					goto IL_01fb;
				case 3:
					num = ((sampleClock == (StoryFlowAnimationSampleClock)(1)) ? 6 : 2);
					break;
				case 8:
					key = StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(this)).root), (Slate.IDirectable)(this), (Slate.IDirectable)(storyFlowBlendableAnimationClip));
					_clipBindings.Add(new StoryFlowAnimationPlayableClipBinding(key, animationClip));
					if (!(rootTime < ((Slate.ActionClip)(storyFlowBlendableAnimationClip)).startTime))
					{
						num = 1;
						break;
					}
					goto IL_01fb;
				case 5:
					num7 += 1;
					goto IL_0207;
				case 0:
					obj2 = ((StoryFlowBlendableAnimationClip)(storyFlowBlendableAnimationClip)).playableAnimationClip;
					goto IL_030c;
				case 9:
					num2 = Mathf.Clamp((rootTime - ((Slate.ActionClip)(storyFlowBlendableAnimationClip)).startTime), (1913848805), (((Slate.ActionClip)(storyFlowBlendableAnimationClip)).length));
					num3 = ((StoryFlowActorActionClipBase)(storyFlowBlendableAnimationClip)).EvaluateFadeWeight((num2));
					if (!(num3 <= 1913848805))
					{
						num = 3;
						break;
					}
					goto IL_01fb;
				case 6:
					((StoryFlowBlendableAnimationClip)(storyFlowBlendableAnimationClip)).ResolveRealtimeLoopRange(out *(float*)((UIntPtr)(&num4)), out *(float*)((UIntPtr)(&num5)), out *(float*)((UIntPtr)(&num6)));
					results.Add(new StoryFlowAnimationClipState(key, animationClip, num4, num3, sampleClock, StoryFlowRuntimeClock.time, num4, num4, num5, num6, new StoryFlowRealtimeLoopContinuityKey(layerType, animationClip, num4, num5, num6), ((StoryFlowBlendableAnimationClip)(storyFlowBlendableAnimationClip)).mirrorAnimation, ((StoryFlowBlendableAnimationClip)(storyFlowBlendableAnimationClip)).useBodyBoneMask, ((StoryFlowBlendableAnimationClip)(storyFlowBlendableAnimationClip)).requestsSwitchBlink));
					goto IL_01fb;
				case 2:
				{
					float time = ((StoryFlowSourceSampledActorActionClip)(storyFlowBlendableAnimationClip)).GetSampleTime((num2));
					StoryFlowAnimationClipState storyFlowAnimationClipState = new StoryFlowAnimationClipState(key, animationClip, time, num3);
					results.Add(((StoryFlowAnimationClipState*)((nint)(&storyFlowAnimationClipState)))->WithClipOptions(((((StoryFlowBlendableAnimationClip)(storyFlowBlendableAnimationClip)).mirrorAnimation ? ((byte)1) : ((byte)0))) != 0, ((((StoryFlowBlendableAnimationClip)(storyFlowBlendableAnimationClip)).useBodyBoneMask ? ((byte)1) : ((byte)0))) != 0, ((((StoryFlowBlendableAnimationClip)(storyFlowBlendableAnimationClip)).requestsSwitchBlink ? ((byte)1) : ((byte)0))) != 0));
					goto IL_01fb;
				}
				case 11:
					{
						return results.Count > 0;
					}
					IL_030c:
					obj = obj2;
					num = 10;
					break;
					IL_01fb:
					num = 5;
					break;
					IL_0207:
					num = 4;
					break;
				}
			}
		}

		private StoryFlowCharacterRuntimeComponent PrepareCharacterRuntimeOwner()
		{
			int num = 1;
			object obj2 = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					if (obj2 != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					obj = ((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).GetOrCreateContext((this));
					goto IL_0075;
				case 0:
					((StoryFlowSequencerTrackBase)(this)).SubscribePreviewInput();
					break;
				default:
					{
						storyFlowCharacterRuntimeComponent = ((StoryFlowAnimatorBlendTrackBase)(this)).GetCharacterRuntime();
						if (!(UnityEngine.Object)(storyFlowCharacterRuntimeComponent) != (UnityEngine.Object)(null))
						{
							obj = null;
							goto IL_0075;
						}
						num = 2;
						continue;
					}
					IL_0075:
					obj2 = obj;
					num = 3;
					continue;
				}
				break;
			}
			return storyFlowCharacterRuntimeComponent;
		}

		private void ReleaseCharacterRuntimeOwner()
		{
						goto __obf_state_384_default;
			__obf_state_384_2:
				((StoryFlowCharacterRuntimeComponent)(_characterRuntime)).ReleaseOwner((this));
				goto IL_001a;
			__obf_state_384_default:
				((StoryFlowSequencerTrackBase)(this)).UnsubscribePreviewInput();
				if ((UnityEngine.Object)(_characterRuntime) != (UnityEngine.Object)(null))
				{
					goto __obf_state_384_2;
				}
				goto IL_001a;
			__obf_state_384_0:
				{
					_characterRuntime = null;
					_currentPoseStates.Clear();
					_lastPoseStates.Clear();
					_clipBindings.Clear();
					_blendableAnimationClips.Clear();
					((StoryFlowAnimationGraphSettingsBuilder)(_graphSettingsBuilder)).Clear();
					((StoryFlowTrackSamplingState)(_samplingState)).Reset();
					return;
				}
			IL_001a:
				goto __obf_state_384_0;


		}

		private StoryFlowCharacterRuntimeComponent GetCharacterRuntime()
		{
						goto __obf_state_385_default;
			__obf_state_385_3:
				_characterRuntime = ((StoryFlowCharacterManager)(StoryFlowCharacterManager.EnsureInstance())).RegisterActor((GameObject)(((CutsceneTrack)(this)).actor), (ExprUtility.Multiply((-1691519837), (0))), (0), (null));
				goto IL_0085;
			__obf_state_385_default:
				if (!(UnityEngine.Object)(_characterRuntime) == (UnityEngine.Object)(null))
				{
					goto __obf_state_385_2;
				}
				goto IL_007d;
			__obf_state_385_2:
				if ((UnityEngine.Object)(((UnityEngine.Component)(_characterRuntime)).gameObject) != (UnityEngine.Object)(((CutsceneTrack)(this)).actor))
				{
					goto IL_007d;
				}
				goto IL_0085;
			__obf_state_385_1:
				{
					return _characterRuntime;
				}
			IL_0085:
				goto __obf_state_385_1;
			IL_007d:
				goto __obf_state_385_3;


		}
	}
}
