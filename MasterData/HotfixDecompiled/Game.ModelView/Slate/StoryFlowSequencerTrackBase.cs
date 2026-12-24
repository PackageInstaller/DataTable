namespace Slate
{
	[Icon("PlayIcon")]
	public abstract class StoryFlowSequencerTrackBase : ActionTrack, IStoryFlowDeferredEvaluationSource, IStoryFlowSubmissionKeySource
	{
		private StoryFlowSubmissionOwner _submissionOwnerKey;

		protected readonly StoryFlowTrackSamplingState _samplingState = new StoryFlowTrackSamplingState();

		protected readonly StoryFlowTimelinePreviewInputSubscription _previewInputSubscription = new StoryFlowTimelinePreviewInputSubscription();

		private readonly Dictionary<int, StoryFlowFrameSourceId> _frameSourceIds = new Dictionary<int, StoryFlowFrameSourceId>();

		private Dictionary<RuntimeTypeHandle, object> _clipOrderCaches;

		private float _pendingRootTime;

		private float _pendingPreviousRootTime;

		private bool _hasPendingEvaluation;

		[NonSerialized]
		private StoryFlowCharacterRuntimeComponent _cachedCharacterRuntime;

		[NonSerialized]
		private GameObject _cachedCharacterRuntimeActor;

		public abstract string trackDisplayName { get; }

		public StoryFlowSubmissionOwner submissionOwnerKey
		{
			get
			{
								goto __obf_state_404_default;
				__obf_state_404_2:
					_submissionOwnerKey = new StoryFlowSubmissionOwner(((CutsceneTrack)(this)).root as Cutscene, this);
					goto IL_001a;
				__obf_state_404_default:
					if (_submissionOwnerKey == null)
					{
						goto __obf_state_404_2;
					}
					goto IL_001a;
				__obf_state_404_0:
					{
						return _submissionOwnerKey;
					}
				IL_001a:
					goto __obf_state_404_0;


			}
		}

		protected virtual bool evaluatesOnTrackEnter => (byte)(1) != 0;

		protected virtual bool releaseOwnerFullyOnExit => (byte)(1) != 0;

		protected virtual bool earlyOutWhenNoClipCoverage => (byte)(1) != 0;

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			StoryFlowTrackPresentationUtility.EnsureDisplayName((Slate.ActionTrack)(this), (string)(((StoryFlowSequencerTrackBase)(this)).trackDisplayName));
		}

		protected override bool OnInitialize()
		{
			StoryFlowTrackPresentationUtility.EnsureDisplayName((Slate.ActionTrack)(this), (string)(((StoryFlowSequencerTrackBase)(this)).trackDisplayName));
			((StoryFlowSequencerTrackBase)(this)).RegisterOwningCharacterIdentity();
			return ((StoryFlowSequencerTrackBase)(this)).OnInitializeTrack();
		}

		private void RegisterOwningCharacterIdentity()
		{
			int num = 1;
			StoryFlowActorPolymorphicIdentity storyFlowActorPolymorphicIdentity = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (storyFlowActorPolymorphicIdentity.hasActorIdentity)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((StoryFlowCharacterManager)(StoryFlowCharacterManager.EnsureInstance())).RegisterCharacterIdentity((GameObject)(((CutsceneTrack)(this)).actor), (storyFlowActorPolymorphicIdentity.characterId));
					return;
				}
				storyFlowActorPolymorphicIdentity = StoryFlowActorIdentityResolver.Resolve((Transform)(((UnityEngine.Component)(this)).transform));
				if ((UnityEngine.Object)(((CutsceneTrack)(this)).actor) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected virtual bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected void CollectOrderedClips<TClip>(List<TClip> results, Func<TClip, bool> filter = null) where TClip : class, IDirectable
		{
			StoryFlowTimelineClipBlendUtility.OrderClips(((CutsceneTrack)(this)).clips, results, filter, GetClipOrderCache<TClip>());
		}

		protected void CollectBlendedClips<TClip>(List<TClip> results, Func<TClip, bool> filter = null) where TClip : class, IDirectable, IStoryFlowBlendableTimelineClip
		{
			StoryFlowTimelineClipBlendUtility.OrderAndSyncOverlap(((CutsceneTrack)(this)).clips, results, filter, GetClipOrderCache<TClip>());
		}

		private StoryFlowTimelineClipOrderCache<TClip> GetClipOrderCache<TClip>() where TClip : class, IDirectable
		{
			if (_clipOrderCaches == null)
			{
				_clipOrderCaches = new Dictionary<RuntimeTypeHandle, object>();
			}
			RuntimeTypeHandle typeHandle = typeof(TClip).TypeHandle;
			if (!_clipOrderCaches.TryGetValue(typeHandle, out var value))
			{
				value = new StoryFlowTimelineClipOrderCache<TClip>();
				_clipOrderCaches.Add(typeHandle, value);
			}
			return (StoryFlowTimelineClipOrderCache<TClip>)value;
		}

		protected override void OnEnter()
		{
			((StoryFlowSequencerTrackBase)(this)).HandleTrackEnter();
		}

		protected override void OnReverseEnter()
		{
			((StoryFlowSequencerTrackBase)(this)).HandleTrackEnter();
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			((StoryFlowSequencerTrackBase)(this)).RequestTrackEvaluation((((Slate.IDirector)(((CutsceneTrack)(this)).root)).currentTime), (((Slate.IDirector)(((CutsceneTrack)(this)).root)).previousTime));
		}

		protected override void OnRootUpdated(float time, float previousTime)
		{
			((StoryFlowSequencerTrackBase)(this)).RequestTrackEvaluation((time), (previousTime));
		}

		protected override void OnExit()
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseTrackOwner(((((StoryFlowSequencerTrackBase)(this)).releaseOwnerFullyOnExit ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnReverse()
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseTrackOwner(((((StoryFlowSequencerTrackBase)(this)).releaseOwnerFullyOnExit ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnRootDisabled()
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseTrackOwner((((byte)(1))) != 0);
		}

		protected override void OnRootDestroyed()
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseTrackOwner((((byte)(1))) != 0);
		}

		internal void ReleaseOwnerForCutsceneStop()
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseTrackOwner((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		protected virtual void HandleTrackEnter()
		{
						goto __obf_state_405_default;
			__obf_state_405_1:
				((StoryFlowSequencerTrackBase)(this)).SubscribePreviewInput();
				if (((StoryFlowSequencerTrackBase)(this)).evaluatesOnTrackEnter)
				{
					goto __obf_state_405_3;
				}
				return;
			__obf_state_405_3:
				if (((CutsceneTrack)(this)).root != null)
				{
					goto __obf_state_405_0;
				}
				return;
			__obf_state_405_default:
				if (((StoryFlowSequencerTrackBase)(this)).PrepareTrackEnterSubscription())
				{
					goto __obf_state_405_1;
				}
				return;
			__obf_state_405_0:
				((StoryFlowSequencerTrackBase)(this)).RequestTrackEvaluation((((Slate.IDirector)(((CutsceneTrack)(this)).root)).currentTime), (((Slate.IDirector)(((CutsceneTrack)(this)).root)).previousTime));
				return;


		}

		protected virtual bool PrepareTrackEnterSubscription()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		protected void SubscribePreviewInput()
		{
			((StoryFlowTimelinePreviewInputSubscription)(_previewInputSubscription)).Subscribe((Action)(new Action(OnPreviewInputLeftMouseUp)), (Action<Cutscene>)(new Action<Cutscene>(OnPreviewInputLoopAreaWrapped)));
		}

		protected void UnsubscribePreviewInput()
		{
			((StoryFlowTimelinePreviewInputSubscription)(_previewInputSubscription)).Unsubscribe();
		}

		private void ReleaseTrackOwner(bool fullRelease)
		{
			int num = 2;
			Dictionary<RuntimeTypeHandle, object> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((StoryFlowSequencerTrackBase)(this)).earlyOutWhenNoClipCoverage)
					{
						goto IL_0073;
					}
					goto IL_009d;
				case 3:
					dictionary.Clear();
					goto case 1;
				case 1:
					if (!fullRelease)
					{
						num = 5;
						continue;
					}
					goto IL_0073;
				case 0:
					StoryFlowTransitionIntentCenter.ReleaseTrack((Slate.IDirector)(((CutsceneTrack)(this)).root), (((UnityEngine.Object)(this)).GetInstanceID()));
					goto IL_009d;
				case 4:
					{
						((StoryFlowSequencerTrackBase)(this)).OnReleaseTrackOwner(((fullRelease ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0073:
					num = 0;
					continue;
					IL_009d:
					num = 4;
					continue;
				}
				((StoryFlowSequencerTrackBase)(this)).UnsubscribePreviewInput();
				((StoryFlowSequencerTrackBase)(this)).CancelPendingTrackEvaluation();
				Dictionary<RuntimeTypeHandle, object> clipOrderCaches = _clipOrderCaches;
				if (clipOrderCaches == null)
				{
					dictionary = clipOrderCaches;
					num = 1;
				}
				else
				{
					dictionary = clipOrderCaches;
					num = 3;
				}
			}
		}

		protected StoryFlowFrameSourceId GetFrameSourceId(int sourceIndex = 0)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
					num4 = 0;
					goto IL_0111;
				case 2:
					num4 = ((UnityEngine.Object)(((Slate.IDirector)(((CutsceneTrack)(this)).root)).context)).GetInstanceID();
					goto IL_0111;
				default:
				{
					if (!_frameSourceIds.TryGetValue(sourceIndex, out var storyFlowFrameSourceId))
					{
						num = 1;
						break;
					}
					return storyFlowFrameSourceId;
				}
				case 1:
					if (((CutsceneTrack)(this)).root != null)
					{
						num = 3;
						break;
					}
					goto IL_003e;
				case 6:
					num2 = num3;
					num = ((num2 != 0) ? 7 : 5);
					break;
				case 3:
					if ((UnityEngine.Object)(((Slate.IDirector)(((CutsceneTrack)(this)).root)).context) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_003e;
				case 5:
					return new StoryFlowFrameSourceId(0, ((UnityEngine.Object)(this)).GetInstanceID(), sourceIndex);
				case 7:
					{
						StoryFlowFrameSourceId storyFlowFrameSourceId = new StoryFlowFrameSourceId(num2, ((UnityEngine.Object)(this)).GetInstanceID(), sourceIndex);
						_frameSourceIds[sourceIndex] = storyFlowFrameSourceId;
						return storyFlowFrameSourceId;
					}
					IL_0111:
					num3 = num4;
					num = 6;
					break;
					IL_003e:
					num = 4;
					break;
				}
			}
		}

		protected void RequestTrackEvaluation(float rootTime, float previousTime)
		{
			_pendingRootTime = rootTime;
			_pendingPreviousRootTime = previousTime;
			_hasPendingEvaluation = (byte)(1) != 0;
			StoryFlowRuntimeRefreshManager.RequestTrackEvaluation((IStoryFlowDeferredEvaluationSource)(this));
		}

		private void CancelPendingTrackEvaluation()
		{
			_hasPendingEvaluation = (byte)(0) != 0;
			StoryFlowDeferredEvaluationDispatcher.CancelEvaluation((IStoryFlowDeferredEvaluationSource)(this));
		}

		public void FlushDeferredEvaluation()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_hasPendingEvaluation)
					{
						return;
					}
					break;
				case 0:
					_hasPendingEvaluation = (byte)(0) != 0;
					((StoryFlowSequencerTrackBase)(this)).EvaluateTrackAtRootTime((_pendingRootTime), (_pendingPreviousRootTime));
					return;
				}
				num = 0;
			}
		}

		private void EvaluateTrackAtRootTime(float rootTime, float previousTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!((StoryFlowSequencerTrackBase)(this)).HasAnyActiveClipAt((rootTime)))
					{
						return;
					}
					goto IL_002e;
				default:
					if (!((StoryFlowSequencerTrackBase)(this)).TryBeginTrackEvaluation())
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (((StoryFlowSequencerTrackBase)(this)).earlyOutWhenNoClipCoverage)
					{
						num = 3;
						break;
					}
					goto IL_002e;
				case 2:
					{
						((StoryFlowSequencerTrackBase)(this)).SubscribePreviewInput();
						try
						{
							switch (0)
							{
							}
							((StoryFlowSequencerTrackBase)(this)).OnEvaluateTrack((rootTime), (previousTime));
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((StoryFlowTrackSamplingState)(_samplingState)).MarkSampled((rootTime));
								break;
							}
						}
					}
					IL_002e:
					num = 2;
					break;
				}
			}
		}

		protected virtual bool HasAnyActiveClipAt(float rootTime)
		{
			int num = 4;
			ActionClip actionClip = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					actionClip = ((CutsceneTrack)(this)).clips[num2];
					if ((UnityEngine.Object)(actionClip) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_00d8;
				case 0:
					num2 += 1;
					goto IL_0074;
				default:
					if (((CutsceneTrack)(this)).clips != null)
					{
						num = 10;
						break;
					}
					goto IL_00a1;
				case 6:
					return (byte)(1) != 0;
				case 10:
					if (((CutsceneTrack)(this)).clips.Count == 0)
					{
						goto IL_00a1;
					}
					num = 5;
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					if (rootTime < ((Slate.ActionClip)(actionClip)).endTime)
					{
						num = 6;
						break;
					}
					goto IL_00d8;
				case 7:
					if (rootTime >= ((Slate.ActionClip)(actionClip)).startTime)
					{
						num = 1;
						break;
					}
					goto IL_00d8;
				case 5:
					num2 = 0;
					goto IL_0074;
				case 3:
					num = ((num2 < ((CutsceneTrack)(this)).clips.Count) ? 9 : 8);
					break;
				case 8:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00d8:
					num = 0;
					break;
					IL_00a1:
					num = 2;
					break;
					IL_0074:
					num = 3;
					break;
				}
			}
		}

		protected virtual bool TryBeginTrackEvaluation()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected abstract void OnEvaluateTrack(float rootTime, float previousTime);

		protected abstract void OnReleaseTrackOwner(bool fullRelease);

		protected void ReleaseCharacterRuntimeOwnerAndBuffers(bool fullRelease)
		{
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
						goto __obf_state_406_default;
			__obf_state_406_1:
				((StoryFlowSequencerTrackBase)(this)).ClearTrackCrossFrameBaselines();
				((StoryFlowTrackSamplingState)(_samplingState)).Reset();
				return;
			__obf_state_406_default:
				storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetExistingCharacterRuntime();
				if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_406_3;
				}
				goto IL_0075;
			__obf_state_406_3:
				((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).ReleaseOwner((this));
				goto IL_0075;
			__obf_state_406_0:
				{
					((StoryFlowSequencerTrackBase)(this)).ClearTrackFrameBuffers();
					if (fullRelease)
					{
						goto __obf_state_406_1;
					}
					return;
				}
			IL_0075:
				goto __obf_state_406_0;


		}

		protected virtual void ClearTrackFrameBuffers()
		{
		}

		protected unsafe StoryFlowCharacterRuntimeComponent GetOrAddCharacterRuntime()
		{
			int num = 1;
			StoryFlowCharacterRuntimeComponent result = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((StoryFlowSequencerTrackBase)(this)).TryGetCachedCharacterRuntime(out *(StoryFlowCharacterRuntimeComponent*)((UIntPtr)(&result))))
					{
						return result;
					}
					break;
				case 0:
				{
					StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = StoryFlowCharacterRuntimeComponent.GetOrAdd((GameObject)(((CutsceneTrack)(this)).actor));
					((StoryFlowSequencerTrackBase)(this)).CacheCharacterRuntime((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent));
					return storyFlowCharacterRuntimeComponent;
				}
				}
				num = 0;
			}
		}

		protected unsafe StoryFlowCharacterRuntimeComponent GetExistingCharacterRuntime()
		{
			int num = 1;
			StoryFlowCharacterRuntimeComponent result = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					if (!((StoryFlowSequencerTrackBase)(this)).TryGetCachedCharacterRuntime(out *(StoryFlowCharacterRuntimeComponent*)((UIntPtr)(&result))))
					{
						num = 3;
						continue;
					}
					return result;
				case 0:
					storyFlowCharacterRuntimeComponent = (StoryFlowCharacterRuntimeComponent)obj2;
					if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if ((UnityEngine.Object)(((CutsceneTrack)(this)).actor) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					obj = null;
					goto IL_00a9;
				case 2:
					obj = ((GameObject)(((CutsceneTrack)(this)).actor)).GetComponent<StoryFlowCharacterRuntimeComponent>();
					goto IL_00a9;
				case 4:
					{
						((StoryFlowSequencerTrackBase)(this)).CacheCharacterRuntime((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent));
						break;
					}
					IL_00a9:
					obj2 = obj;
					num = 0;
					continue;
				}
				break;
			}
			return storyFlowCharacterRuntimeComponent;
		}

		private bool TryGetCachedCharacterRuntime(out StoryFlowCharacterRuntimeComponent runtime)
		{
						goto __obf_state_407_default;
			__obf_state_407_2:
				if (!(UnityEngine.Object)(_cachedCharacterRuntimeActor) != (UnityEngine.Object)(((CutsceneTrack)(this)).actor))
				{
					goto __obf_state_407_4;
				}
				goto IL_0022;
			__obf_state_407_4:
				if (!(UnityEngine.Object)(_cachedCharacterRuntime) == (UnityEngine.Object)(null))
				{
					goto __obf_state_407_0;
				}
				goto IL_0022;
			__obf_state_407_3:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_407_default:
				runtime = null;
				if (!(UnityEngine.Object)(((CutsceneTrack)(this)).actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_407_2;
				}
				goto IL_0022;
			__obf_state_407_0:
				{
					runtime = _cachedCharacterRuntime;
					return (byte)(1) != 0;
				}
			IL_0022:
				goto __obf_state_407_3;


		}

		private void CacheCharacterRuntime(StoryFlowCharacterRuntimeComponent runtime)
		{
			int num = 0;
			StoryFlowSequencerTrackBase storyFlowSequencerTrackBase3 = default;
			StoryFlowSequencerTrackBase storyFlowSequencerTrackBase = default;
			object cachedCharacterRuntimeActor = default;
			while (true)
			{
				StoryFlowSequencerTrackBase storyFlowSequencerTrackBase2;
				object obj;
				switch (num)
				{
				case 3:
					storyFlowSequencerTrackBase2 = storyFlowSequencerTrackBase3;
					obj = ((CutsceneTrack)(this)).actor;
					goto IL_0062;
				case 2:
					storyFlowSequencerTrackBase2 = storyFlowSequencerTrackBase3;
					obj = null;
					goto IL_0062;
				case 1:
					{
						storyFlowSequencerTrackBase._cachedCharacterRuntimeActor = (GameObject)cachedCharacterRuntimeActor;
						return;
					}
					IL_0062:
					cachedCharacterRuntimeActor = obj;
					storyFlowSequencerTrackBase = storyFlowSequencerTrackBase2;
					num = 1;
					continue;
				}
				_cachedCharacterRuntime = runtime;
				if (!(UnityEngine.Object)(runtime) != (UnityEngine.Object)(null))
				{
					storyFlowSequencerTrackBase3 = this;
					num = 2;
				}
				else
				{
					storyFlowSequencerTrackBase3 = this;
					num = 3;
				}
			}
		}

		protected virtual void ClearTrackCrossFrameBaselines()
		{
		}

		protected virtual void OnPreviewInputLeftMouseUp()
		{
		}

		protected virtual void OnPreviewInputLoopAreaWrapped(Cutscene cutscene)
		{
		}

		protected virtual string GetIconResourceName()
		{
			return null;
		}
	}
}
