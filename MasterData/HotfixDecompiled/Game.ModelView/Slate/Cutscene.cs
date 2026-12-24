namespace Slate
{
	[DisallowMultipleComponent]
	[FriendOf(typeof(StoryComponent))]
	public class Cutscene : MonoBehaviour, IDirector
	{
		public enum WrapMode
		{
			Once,
			Loop,
			PingPong
		}

		public enum StopMode
		{
			Skip,
			Rewind,
			Hold,
			SkipRewindNoUndo
		}

		public enum UpdateMode
		{
			Normal,
			AnimatePhysics,
			UnscaledTime,
			Manual,
			Frame
		}

		public enum PlayingDirection
		{
			Forwards,
			Backwards
		}

		public struct SubCutscenePooledActor
		{
			public DialogueActorGroup Group;

			public int CharacterId;

			public GameObject Actor;
		}

		[Serializable]
		public class FrameTag
		{
			public float TagTime;

			public string TagName;
		}

		private struct PausePoint
		{
			public float time;

			public float clampOffset;

			public Func<bool> onReach;
		}

		[CompilerGenerated]
		private sealed class <EnumerateGroupsIncludingSubCutscenes>d__323 : IEnumerable<CutsceneGroup>, IEnumerable, IEnumerator<CutsceneGroup>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CutsceneGroup <>2__current;

			private int <>l__initialThreadId;

			public Cutscene <>4__this;

			private List<CutsceneGroup>.Enumerator <>7__wrap1;

			private List<IDirectable>.Enumerator <>7__wrap2;

			CutsceneGroup IEnumerator<CutsceneGroup>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <EnumerateGroupsIncludingSubCutscenes>d__323(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				switch (num)
				{
				case -3:
				case 1:
					try
					{
						break;
					}
					finally
					{
						((Cutscene.<EnumerateGroupsIncludingSubCutscenes>d__323)(this)).<>m__Finally1();
					}
				case -5:
				case -4:
				case 2:
					try
					{
						if (num != -5 && num != 2)
						{
							break;
						}
						try
						{
							break;
						}
						finally
						{
							((Cutscene.<EnumerateGroupsIncludingSubCutscenes>d__323)(this)).<>m__Finally3();
						}
					}
					finally
					{
						((Cutscene.<EnumerateGroupsIncludingSubCutscenes>d__323)(this)).<>m__Finally2();
					}
				case -2:
				case -1:
				case 0:
					break;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					Cutscene cutscene = <>4__this;
					SubCutscene subCutscene;
					switch (num)
					{
					default:
						return false;
					case 0:
						<>1__state = -1;
						<>7__wrap1 = cutscene.groups.GetEnumerator();
						<>1__state = -3;
						goto IL_0072;
					case 1:
						<>1__state = -3;
						goto IL_0072;
					case 2:
						{
							<>1__state = -5;
							goto IL_0139;
						}
						IL_0072:
						if (<>7__wrap1.MoveNext())
						{
							CutsceneGroup current = <>7__wrap1.Current;
							<>2__current = current;
							<>1__state = 1;
							return true;
						}
						((Cutscene.<EnumerateGroupsIncludingSubCutscenes>d__323)(this)).<>m__Finally1();
						<>7__wrap1 = default;
						<>7__wrap2 = ((Cutscene)(cutscene)).directables.GetEnumerator();
						<>1__state = -4;
						goto IL_015d;
						IL_0139:
						if (<>7__wrap1.MoveNext())
						{
							CutsceneGroup current2 = <>7__wrap1.Current;
							<>2__current = current2;
							<>1__state = 2;
							return true;
						}
						((Cutscene.<EnumerateGroupsIncludingSubCutscenes>d__323)(this)).<>m__Finally3();
						<>7__wrap1 = default;
						goto IL_015d;
						IL_015d:
						do
						{
							if (<>7__wrap2.MoveNext())
							{
								subCutscene = <>7__wrap2.Current as SubCutscene;
								continue;
							}
							((Cutscene.<EnumerateGroupsIncludingSubCutscenes>d__323)(this)).<>m__Finally2();
							<>7__wrap2 = default;
							return false;
						}
						while ((object)subCutscene == null || !(UnityEngine.Object)(((SubCutscene)(subCutscene)).SubCutsceneInst) != (UnityEngine.Object)(null));
						<>7__wrap1 = ((SubCutscene)(subCutscene)).SubCutsceneInst.groups.GetEnumerator();
						<>1__state = -5;
						goto IL_0139;
					}
				}
				catch
				{
					//try-fault
					((IDisposable)(this)).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally2()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally3()
			{
				<>1__state = -4;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CutsceneGroup> IEnumerable<CutsceneGroup>.GetEnumerator()
			{
				<EnumerateGroupsIncludingSubCutscenes>d__323 result;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					result = this;
				}
				else
				{
					result = new <EnumerateGroupsIncludingSubCutscenes>d__323(0)
					{
						<>4__this = <>4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CutsceneGroup>)(this)).GetEnumerator();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAsync>d__281 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Cutscene <>4__this;

			public float startTime;

			public Action<StopMode> callback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				Cutscene cutscene = <>4__this;
				bool flag;
				try
				{
					ETTask<bool> eTTask;
					if (num != 0)
					{
						eTTask = ((ETTask<bool>)(CutsceneResourceScope.EnsureReadyForTimeAsync((Cutscene)(cutscene), (startTime)))).GetAwaiter();
						if (!((ETTask<bool>)(eTTask)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						}
					}
					else
					{
						eTTask = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					if (!((ETTask<bool>)(eTTask)).GetResult() || (UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						flag = false;
					}
					else
					{
						((Cutscene)(cutscene)).Play((startTime), (Action<Cutscene.StopMode>)(callback));
						flag = ((Cutscene)(cutscene)).isActive;
					}
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__155 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Cutscene <>4__this;

			public bool sample;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				Cutscene cutscene = <>4__this;
				try
				{
					ETTask eTTask;
					if (num == 0)
					{
						eTTask = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00cf;
					}
					if (!cutscene.Prepared)
					{
						if (!((GameObject)(((UnityEngine.Component)(cutscene)).gameObject)).activeSelf)
						{
							((GameObject)(((UnityEngine.Component)(cutscene)).gameObject)).SetActive(((1)) != 0);
						}
						((Cutscene)(cutscene)).OnCutsceneStartedFunc();
						cutscene.Prepared = true;
						if (sample)
						{
							eTTask = ((ETTask)(((Cutscene)(cutscene)).PrepareSample())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							goto IL_00cf;
						}
						goto IL_00da;
					}
					goto end_IL_000e;
					IL_00cf:
					((ETTask)(eTTask)).GetResult();
					goto IL_00da;
					IL_00da:
					((StoryFlowAnimCore)(StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.instance)).Speed = (0f);
					if (DialogueUtil.GetHasPreExecution())
					{
						Log.LogInfo((string)($"cutscene play {((UnityEngine.Object)(((UnityEngine.Component)(cutscene)).gameObject)).name} play"));
						DialogueUtil.TryCallPreExecution((ICutsceneNode)(cutscene.fromNode), ((0)) != 0);
					}
					end_IL_000e:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrepareSample>d__191 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Cutscene <>4__this;

			private List<IDirectableTimePointer>.Enumerator <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				Cutscene cutscene = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0054;
					}
					if (cutscene.timePointers == null)
					{
						((Cutscene)(cutscene)).PreInitialize();
					}
					if (!cutscene._loopRewinding)
					{
						((Cutscene)(cutscene)).OnSampleStarted();
					}
					if (cutscene.timePointers != null)
					{
						<>7__wrap1 = cutscene.timePointers.GetEnumerator();
						goto IL_0054;
					}
					goto end_IL_000e;
					IL_0054:
					try
					{
						if (num != 0)
						{
							goto IL_0151;
						}
						ETTask eTTask = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0145;
						IL_0145:
						((ETTask)(eTTask)).GetResult();
						goto IL_0151;
						IL_0151:
						while (<>7__wrap1.MoveNext())
						{
							IDirectableTimePointer current = <>7__wrap1.Current;
							if (!(current is StartTimePointer) || !(((Slate.IDirectableTimePointer)(current)).target is IPrepareAbleClip prepareAbleClip) || !Mathf.Approximately((((Slate.IDirectable)(((Slate.IDirectableTimePointer)(current)).target)).startTime), (0f)) || (((Slate.IDirectableTimePointer)(current)).target is MonoBehaviour monoBehaviour && !((Behaviour)(monoBehaviour)).enabled))
							{
								continue;
							}
							eTTask = ((ETTask)(((IPrepareAbleClip)(prepareAbleClip)).Prepare())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							goto IL_0145;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
						}
					}
					<>7__wrap1 = default;
					end_IL_000e:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ResumeAndSeekAsync>d__282 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Cutscene <>4__this;

			public float targetTime;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				Cutscene cutscene = <>4__this;
				try
				{
					ETTask<bool> eTTask;
					if (num != 0)
					{
						eTTask = ((ETTask<bool>)(CutsceneResourceScope.EnsureReadyForTimeAsync((Cutscene)(cutscene), (targetTime)))).GetAwaiter();
						if (!((ETTask<bool>)(eTTask)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						}
					}
					else
					{
						eTTask = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					if (((ETTask<bool>)(eTTask)).GetResult() && !(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						if (((Cutscene)(cutscene)).isPaused)
						{
							((Cutscene)(cutscene)).Resume();
						}
						((Cutscene)(cutscene)).SeekTo((targetTime));
					}
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SeekToAsync>d__283 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Cutscene <>4__this;

			public float targetTime;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				Cutscene cutscene = <>4__this;
				try
				{
					ETTask<bool> eTTask;
					if (num != 0)
					{
						eTTask = ((ETTask<bool>)(CutsceneResourceScope.EnsureReadyForTimeAsync((Cutscene)(cutscene), (targetTime)))).GetAwaiter();
						if (!((ETTask<bool>)(eTTask)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						}
					}
					else
					{
						eTTask = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					if (((ETTask<bool>)(eTTask)).GetResult() && (UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						((Cutscene)(cutscene)).SeekTo((targetTime));
					}
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public const float VERSION_NUMBER = 2.2f;

		public const int CUTSCENE_FRAME_RATE = 60;

		public int id;

		public CutsceneBlackboard Blackboard = new CutsceneBlackboard();

		public Graph sourceGraph;

		public ICutsceneNode fromNode;

		[NonSerialized]
		public int OwnerStoryId;

		[SerializeField]
		[Tooltip("When is the cutscene updated.")]
		private UpdateMode _updateMode;

		[SerializeField]
		[Tooltip("How the cutscene wraps (relevant to runtime only)")]
		private WrapMode _defaultWrapMode;

		[SerializeField]
		[Tooltip("循环时跳过 RootEnabled/RootDisabled")]
		private bool _skipRootEnabledAndDisabledOnLoop;

		[SerializeField]
		[Tooltip("What will happen when the cutscene is stopped.")]
		private StopMode _defaultStopMode;

		[SerializeField]
		[Tooltip("The speed at which the cutscene is playing. Can be both positive or negative.")]
		private float _playbackSpeed = 1f;

		[SerializeField]
		[Tooltip("If enabled, the cutscene will start playing when enter play.")]
		private bool _playOnStart;

		[SerializeField]
		[Tooltip("If enabled, you can set only some layers to be active for the duration of this cutscene.")]
		private bool _explicitActiveLayers;

		[SerializeField]
		[Tooltip("The layers to enable, all other layers will be disabled. Only affects gameobjects in the scene root.")]
		private LayerMask _activeLayers = (LayerMask)(-1);

		[SerializeField]
		[HideInInspector]
		public List<CutsceneGroup> groups = new List<CutsceneGroup>();

		[SerializeField]
		[HideInInspector]
		private float _length = 20f;

		[SerializeField]
		[HideInInspector]
		private float _viewTimeMin;

		[SerializeField]
		[HideInInspector]
		private float _viewTimeMax = 21f;

		[SerializeField]
		[ReadOnly]
		public EStorytype _storytype;

		[NonSerialized]
		private float _currentTime;

		[NonSerialized]
		private float _playTimeMin;

		[NonSerialized]
		private float _playTimeMax;

		[NonSerialized]
		private Transform _groupsRoot;

		[NonSerialized]
		private List<IDirectableTimePointer> timePointers;

		[NonSerialized]
		private List<IDirectableTimePointer> unsortedStartTimePointers;

		[NonSerialized]
		private Dictionary<GameObject, bool> affectedLayerGOStates;

		[NonSerialized]
		private static Dictionary<string, Cutscene> allSceneCutscenes = new Dictionary<string, Cutscene>();

		[NonSerialized]
		private bool preInitialized;

		[NonSerialized]
		private bool _isReSampleFrame;

		[NonSerialized]
		private bool _loopRewinding;

		[NonSerialized]
		public string BranchId;

		[NonSerialized]
		public bool Prepared;

		[NonSerialized]
		public bool IsDestroying;

		[NonSerialized]
		private bool _zeroFrameSampled;

		private int _frameRate = 60;

		private bool isBornCamera;

		private Camera _camera;

		private int curFrame;

		public readonly CutsceneCultivationDataCache CultivationDataCache = new CutsceneCultivationDataCache();

		private bool hasLocalMomentOverride;

		private EScheduleMomentType localMomentOverride;

		private bool hasCapturedCultivationData;

		public int StorySceneID = -1;

		public int StorySceneStateID;

		[NonSerialized]
		public EStoryCutsceneType StoryCutsceneType;

		[NonSerialized]
		public ESubCutsceneType SubCutsceneType;

		[NonSerialized]
		private List<WwiseClipInfo> storyMusicClips;

		[NonSerialized]
		private List<SignalClip> storySignalClips;

		[NonSerialized]
		public readonly List<SubCutscenePooledActor> SubCutscenePooledActors = new List<SubCutscenePooledActor>();

		[NonSerialized]
		public GameObject StoryScene;

		[NonSerialized]
		public List<GameObject> AdditiveScenes = new List<GameObject>();

		[NonSerialized]
		public EBodyType CurSelectBodyType;

		public List<string> MultiTrackNameLs = new List<string>();

		[NonSerialized]
		public Dictionary<GameObject, ActorStateInfo> ChangedCharacterDict;

		[NonSerialized]
		public bool KeepLastFrame;

		[NonSerialized]
		public bool SkipDialogueSetCharacterSlots;

		[SerializeField]
		private List<FrameTag> mFrameTagLs = new List<FrameTag>();

		private bool _preloaded;

		public const int NodeCharacterLightSourceID = int.MinValue;

		public Dictionary<int, Dictionary<int, GameObject>> RuntimeCharacterCache = new Dictionary<int, Dictionary<int, GameObject>>();

		public Dictionary<int, Dictionary<int, int>> RuntimeCharacterCacheUseTime = new Dictionary<int, Dictionary<int, int>>();

		private int _pauseCount;

		[NonSerialized]
		private List<PausePoint> _pausePoints = new List<PausePoint>();

		private bool PauseByApp;

		public float cutsceneDeltaTime => 1f / (float)((Cutscene)(this)).frameRate;

		public int frameRate
		{
			get
			{
				return _frameRate;
			}
			set
			{
				_frameRate = value;
			}
		}

		public Camera camera
		{
			get
			{
				if ((UnityEngine.Object)(_camera) != (UnityEngine.Object)(null))
				{
					return _camera;
				}
				((Cutscene)(this)).InitCamera();
				if ((UnityEngine.Object)(_camera) == (UnityEngine.Object)(null))
				{
					return Camera.main;
				}
				return _camera;
			}
		}

		public Transform groupsRoot
		{
			get
			{
				if ((UnityEngine.Object)(_groupsRoot) == (UnityEngine.Object)(null))
				{
					_groupsRoot = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("__GroupsRoot__"));
					if ((UnityEngine.Object)(_groupsRoot) == (UnityEngine.Object)(null))
					{
						_groupsRoot = ((GameObject)(new GameObject("__GroupsRoot__"))).transform;
						((Transform)(_groupsRoot)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					}
					((GameObject)(((UnityEngine.Component)(_groupsRoot)).gameObject)).SetActive(((0)) != 0);
				}
				return _groupsRoot;
			}
		}

		public UpdateMode updateMode
		{
			get
			{
				return _updateMode;
			}
			set
			{
				_updateMode = value;
			}
		}

		public WrapMode defaultWrapMode
		{
			get
			{
				return _defaultWrapMode;
			}
			set
			{
				_defaultWrapMode = value;
			}
		}

		public bool skipRootEnabledAndDisabledOnLoop
		{
			get
			{
				return _skipRootEnabledAndDisabledOnLoop;
			}
			set
			{
				_skipRootEnabledAndDisabledOnLoop = value;
			}
		}

		public StopMode defaultStopMode
		{
			get
			{
				return _defaultStopMode;
			}
			set
			{
				_defaultStopMode = value;
			}
		}

		public bool playOnStart
		{
			get
			{
				return _playOnStart;
			}
			set
			{
				_playOnStart = value;
			}
		}

		public bool explicitActiveLayers
		{
			get
			{
				return _explicitActiveLayers;
			}
			set
			{
				_explicitActiveLayers = value;
			}
		}

		public LayerMask activeLayers
		{
			get
			{
				return _activeLayers;
			}
			set
			{
				_activeLayers = value;
			}
		}

		public DirectorGroup directorGroup
		{
			get
			{
				if (groups.Count > 0 && groups[0] is DirectorGroup)
				{
					return (DirectorGroup)groups[0];
				}
				return groups.Find((CutsceneGroup g) => g is DirectorGroup) as DirectorGroup;
			}
		}

		public CameraTrack cameraTrack => ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).tracks.Find((CutsceneTrack t) => t is CameraTrack) as CameraTrack;

		public float currentTime
		{
			get
			{
				return _currentTime;
			}
			set
			{
				_currentTime = Mathf.Clamp((value), (0f), (((Cutscene)(this)).length));
			}
		}

		public float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = Mathf.Max((value), (0.1f));
			}
		}

		public float viewTimeMin
		{
			get
			{
				return _viewTimeMin;
			}
			set
			{
				if (((Cutscene)(this)).viewTimeMax > 0f)
				{
					_viewTimeMin = Mathf.Min((value), (((Cutscene)(this)).viewTimeMax - 0.25f));
				}
			}
		}

		public float viewTimeMax
		{
			get
			{
				return _viewTimeMax;
			}
			set
			{
				_viewTimeMax = Mathf.Max((new float[3]
				{
					value,
					((Cutscene)(this)).viewTimeMin + 0.25f,
					0f
				}));
			}
		}

		public float playTimeMin
		{
			get
			{
				return _playTimeMin;
			}
			set
			{
				_playTimeMin = Mathf.Clamp((value), (0f), (((Cutscene)(this)).playTimeMax));
			}
		}

		public float playTimeMax
		{
			get
			{
				return _playTimeMax;
			}
			set
			{
				_playTimeMax = Mathf.Clamp((value), (((Cutscene)(this)).playTimeMin), (((Cutscene)(this)).length));
			}
		}

		public float playbackSpeed
		{
			get
			{
				return _playbackSpeed;
			}
			set
			{
				_playbackSpeed = value;
			}
		}

		public PlayingDirection playingDirection { get; set; }

		public WrapMode playingWrapMode { get; set; }

		public List<IDirectable> directables { get; private set; }

		public bool isActive { get; private set; }

		public bool isPaused { get; private set; }

		public float previousTime { get; set; } = -1f;

		bool IDirector.isReSampleFrame => _isReSampleFrame;

		GameObject IDirector.context
		{
			get
			{
				if (!(UnityEngine.Object)(this) != (UnityEngine.Object)(null))
				{
					return null;
				}
				return ((UnityEngine.Component)(this)).gameObject;
			}
		}

		IEnumerable<IDirectable> IDirector.children => ((IEnumerable)(groups)).Cast<Slate.IDirectable>();

		public float remainingTime
		{
			get
			{
				if (((Cutscene)(this)).playingDirection == PlayingDirection.Forwards)
				{
					return ((Cutscene)(this)).playTimeMax - ((Cutscene)(this)).currentTime;
				}
				if (((Cutscene)(this)).playingDirection == PlayingDirection.Backwards)
				{
					return ((Cutscene)(this)).currentTime - ((Cutscene)(this)).playTimeMin;
				}
				return 0f;
			}
		}

		public bool HasLocalMomentOverride => hasLocalMomentOverride;

		public EScheduleMomentType LocalMomentOverride => localMomentOverride;

		public bool HasCapturedCultivationData => hasCapturedCultivationData;

		public List<FrameTag> FrameTagLs
		{
			get
			{
				return mFrameTagLs;
			}
			set
			{
				mFrameTagLs = value;
			}
		}

		public List<int> StoryAllowDynamicOptionIds
		{
			get
			{
				Graph graph = sourceGraph;
				if (graph == null)
				{
					return null;
				}
				Story story = ((Graph)(graph)).Agent<Story>();
				if (story == null)
				{
					return null;
				}
				return ((Story)(story)).AllowDynamicOptionIds;
			}
		}

		public static event Action<Cutscene> OnCutsceneStarted;

		public static event Action<Cutscene> OnCutsceneStopped;

		public event Action<Section> OnSectionReached;

		public event Action<string, object> OnGlobalMessageSend;

		public event Action<StopMode> OnStop;

		protected void Awake()
		{
			((Cutscene)(this)).Validate();
			allSceneCutscenes[((UnityEngine.Object)(this)).name] = this;
			if ((UnityEngine.Object)(((Cutscene)(this)).directorGroup) != (UnityEngine.Object)(null))
			{
				((CutsceneGroup)(((Cutscene)(this)).directorGroup)).OnSectionReached += (Action<Section>)(new Action<Section>(DirectorSectionReached));
			}
		}

		protected void Start()
		{
			if (((Cutscene)(this)).playOnStart)
			{
				((Cutscene)(this)).Play();
			}
		}

		protected void OnDestroy()
		{
			IsDestroying = true;
			if (((Cutscene)(this)).isActive)
			{
				((Cutscene)(this)).Stop((Cutscene.StopMode)(1));
			}
			CutsceneResourceScope.Unbind((Cutscene)(this));
			((MonoBehaviour)(this)).StopAllCoroutines();
			((Cutscene)(this)).isActive = ((0)) != 0;
			allSceneCutscenes.Remove(((UnityEngine.Object)(this)).name);
			if (((Cutscene)(this)).directables == null)
			{
				return;
			}
			for (int i = 0; i < ((Cutscene)(this)).directables.Count; i++)
			{
				if (((Cutscene)(this)).directables[i] != null)
				{
					((Slate.IDirectable)(((Cutscene)(this)).directables[i])).RootDestroyed();
				}
			}
		}

		protected void OnEnable()
		{
			if (((Cutscene)(this)).directables == null)
			{
				return;
			}
			for (int i = 0; i < ((Cutscene)(this)).directables.Count; i++)
			{
				if (((Cutscene)(this)).directables[i] is SubCutscene subCutscene && (UnityEngine.Object)(((SubCutscene)(subCutscene)).SubCutsceneInst) != (UnityEngine.Object)(null))
				{
					((GameObject)(((UnityEngine.Component)(((SubCutscene)(subCutscene)).SubCutsceneInst)).gameObject)).SetActive(((1)) != 0);
				}
			}
		}

		protected void OnDisable()
		{
			if (((Cutscene)(this)).directables == null)
			{
				return;
			}
			for (int i = 0; i < ((Cutscene)(this)).directables.Count; i++)
			{
				if (((Cutscene)(this)).directables[i] is SubCutscene subCutscene && (UnityEngine.Object)(((SubCutscene)(subCutscene)).SubCutsceneInst) != (UnityEngine.Object)(null))
				{
					((GameObject)(((UnityEngine.Component)(((SubCutscene)(subCutscene)).SubCutsceneInst)).gameObject)).SetActive(((0)) != 0);
				}
			}
		}

		protected void LateUpdate()
		{
			if (((Cutscene)(this)).isPaused)
			{
				((Cutscene)(this)).Sample();
			}
			else if (((Cutscene)(this)).isActive && (((Cutscene)(this)).updateMode == UpdateMode.Normal || ((Cutscene)(this)).updateMode == UpdateMode.UnscaledTime))
			{
				float num = ((((Cutscene)(this)).updateMode == UpdateMode.Normal) ? Time.deltaTime : Time.unscaledDeltaTime);
				((Cutscene)(this)).UpdateCutscene((num));
			}
			else if (((Cutscene)(this)).isActive && ((Cutscene)(this)).updateMode == UpdateMode.Frame && curFrame != Time.frameCount)
			{
				curFrame = Time.frameCount;
				((Cutscene)(this)).UpdateCutscene((((Cutscene)(this)).cutsceneDeltaTime));
			}
		}

		protected void FixedUpdate()
		{
			if (((Cutscene)(this)).isActive && ((Cutscene)(this)).updateMode == UpdateMode.AnimatePhysics)
			{
				if (((Cutscene)(this)).isPaused)
				{
					((Cutscene)(this)).Sample();
				}
				else if (curFrame != Time.frameCount)
				{
					curFrame = Time.frameCount;
					((Cutscene)(this)).UpdateCutscene((((Cutscene)(this)).cutsceneDeltaTime));
				}
			}
		}

		private void DirectorSectionReached(Section section)
		{
			if (!((Cutscene)(this)).isActive)
			{
				return;
			}
			Section section2 = ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).GetSectionBefore((((Section)(section)).time));
			if (section2 != null && ((Section)(section2)).exitMode == Section.ExitMode.Loop && ((Section)(section2)).TryUpdateLoop())
			{
				((Cutscene)(this)).Sample((((Section)(section2)).time));
				return;
			}
			((Cutscene)(this)).SendGlobalMessage((string)("OnSectionReached"), (section));
			if (OnSectionReached != null)
			{
				OnSectionReached(section);
			}
		}

		public IEnumerable<GameObject> GetAffectedActors()
		{
			return ((IEnumerable<Slate.ActorGroup>)(((IEnumerable)(groups)).OfType<Slate.ActorGroup>())).Select((Func<Slate.ActorGroup, GameObject>)((Func<ActorGroup, GameObject>)((ActorGroup g) => ((CutsceneGroup)(g)).actor)));
		}

		public float[] GetPointerTimes()
		{
			if (timePointers == null)
			{
				((Cutscene)(this)).InitializeTimePointers();
			}
			return ((IEnumerable<float>)(((IEnumerable<Slate.IDirectableTimePointer>)(timePointers)).Select((Func<Slate.IDirectableTimePointer, float>)((Func<IDirectableTimePointer, float>)((IDirectableTimePointer t) => ((Slate.IDirectableTimePointer)(t)).time))))).ToArray();
		}

		[AsyncStateMachine(typeof(<Prepare>d__155))]
		public unsafe ETTask Prepare(bool sample = true)
		{
			<Prepare>d__155 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.sample = sample;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(Cutscene.<Prepare>d__155*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Play()
		{
			((Cutscene)(this)).Play((0f));
		}

		public void Play(Action<StopMode> callback)
		{
			((Cutscene)(this)).Play((0f), (Action<Cutscene.StopMode>)(callback));
		}

		public void Play(float startTime)
		{
			((Cutscene)(this)).Play((startTime), (((Cutscene)(this)).length), (Cutscene.WrapMode)((int)((Cutscene)(this)).defaultWrapMode), (Action<Cutscene.StopMode>)(null), (Cutscene.PlayingDirection)(0));
		}

		public void Play(float startTime, Action<StopMode> callback)
		{
			((Cutscene)(this)).Play((startTime), (((Cutscene)(this)).length), (Cutscene.WrapMode)((int)((Cutscene)(this)).defaultWrapMode), (Action<Cutscene.StopMode>)(callback), (Cutscene.PlayingDirection)(0));
		}

		public void Play(float startTime, float endTime, WrapMode wrapMode = WrapMode.Once, Action<StopMode> callback = null, PlayingDirection playDirection = PlayingDirection.Forwards)
		{
			if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeSelf)
			{
				((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive(((1)) != 0);
			}
			if (startTime > endTime && playDirection != PlayingDirection.Backwards)
			{
				Log.LogError((string)("End Time must be greater than Start Time."), (GameObject)(((UnityEngine.Component)(this)).gameObject));
				return;
			}
			_pauseCount = 0;
			if (((Cutscene)(this)).isPaused)
			{
				((StoryFlowAnimCore)(StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.instance)).Speed = (1f);
				((Cutscene)(this)).playingDirection = (Cutscene.PlayingDirection)((int)playDirection);
				((Cutscene)(this)).Resume(((0)) != 0);
				return;
			}
			if (((Cutscene)(this)).isActive)
			{
				((StoryFlowAnimCore)(StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.instance)).Speed = (1f);
				Log.LogWarning((string)("Cutscene is already Running."), (GameObject)(((UnityEngine.Component)(this)).gameObject));
				return;
			}
			((Cutscene)(this)).playTimeMin = (0f);
			((Cutscene)(this)).playTimeMax = (endTime);
			((Cutscene)(this)).playTimeMin = (startTime);
			((Cutscene)(this)).currentTime = (startTime);
			((Cutscene)(this)).playingWrapMode = (Cutscene.WrapMode)((int)wrapMode);
			((Cutscene)(this)).playingDirection = (Cutscene.PlayingDirection)((int)playDirection);
			_zeroFrameSampled = false;
			if (playDirection == PlayingDirection.Forwards && ((Cutscene)(this)).currentTime >= ((Cutscene)(this)).playTimeMax)
			{
				((Cutscene)(this)).currentTime = (((Cutscene)(this)).playTimeMin);
			}
			if (playDirection == PlayingDirection.Backwards && ((Cutscene)(this)).currentTime <= ((Cutscene)(this)).playTimeMin)
			{
				((Cutscene)(this)).currentTime = (((Cutscene)(this)).playTimeMax);
			}
			if (!Application.isPlaying || !CutsceneResourceScope.DeferPlayUntilReady((Cutscene)(this), (startTime), (endTime), (Cutscene.WrapMode)((int)wrapMode), (Action<Cutscene.StopMode>)(callback), (Cutscene.PlayingDirection)((int)playDirection), (((Cutscene)(this)).currentTime)))
			{
				((Cutscene)(this)).isActive = ((1)) != 0;
				((Cutscene)(this)).isPaused = ((0)) != 0;
				OnStop = ((callback != null) ? callback : OnStop);
				((Cutscene)(this)).Prepare(((0)) != 0);
				CutsceneResourceScope.BeginPlayback((Cutscene)(this), (((Cutscene)(this)).currentTime), ((((playDirection == PlayingDirection.Backwards) ^ (((Cutscene)(this)).playbackSpeed < 0f)) ? ((byte)1) : ((byte)0))) != 0);
				((Cutscene)(this)).ResetTimePointers();
				((Cutscene)(this)).Sample();
				((StoryFlowAnimCore)(StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.instance)).Speed = (1f);
				StoryFlowAnimCore.NotifyPlaybackStarted();
				if (ET.Singleton<ET.EventSystem>.Instance != null)
				{
					((Cutscene)(this)).SendGlobalMessage((string)("OnCutsceneStarted"), (this));
				}
				if (OnCutsceneStarted != null)
				{
					OnCutsceneStarted(this);
				}
				((EventManager)(SingletonBase<EventManager>.Instance)).DispatchEvent((string)("CutsceneStart"), (null));
			}
		}

		public unsafe void InitCamera()
		{
			isBornCamera = false;
			Transform transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("CameraRoot/Camera01"));
			if (Application.isPlaying || !(UnityEngine.Object)(transform) != (UnityEngine.Object)(null) || !(UnityEngine.Object)(_camera) == (UnityEngine.Object)(null))
			{
				return;
			}
			if (((UnityEngine.Component)(transform)).TryGetComponent(out _camera) && (UnityEngine.Object)(_camera) != (UnityEngine.Object)(null))
			{
				isBornCamera = true;
				return;
			}
			_camera = ((UnityEngine.Component)(transform)).GetOrAddComponent<Camera>();
			CinemachineBrain cinemachineBrain = default;
			if (!((UnityEngine.Component)(transform)).TryGetComponent(out *(CinemachineBrain*)((UIntPtr)(&cinemachineBrain))))
			{
				((GameObject)(((UnityEngine.Component)(transform)).gameObject)).AddComponent<CinemachineBrain>();
			}
			((Camera)(_camera)).clearFlags = (CameraClearFlags)(1);
			((Camera)(_camera)).cullingMask = (-1);
			((Camera)(_camera)).nearClipPlane = (0.3f);
			((Camera)(_camera)).farClipPlane = (1000f);
			((Camera)(_camera)).EnablePostprocessing(((1)) != 0);
		}

		public void ClearOnStopEvent()
		{
			OnStop = null;
		}

		public void Stop()
		{
			((Cutscene)(this)).Stop((Cutscene.StopMode)((int)((Cutscene)(this)).defaultStopMode));
		}

		public void Stop(StopMode stopMode)
		{
			if (((Cutscene)(this)).isActive && (!Application.isPlaying || (stopMode != StopMode.Skip && stopMode != StopMode.SkipRewindNoUndo) || !CutsceneResourceScope.DeferStopUntilEndReady((Cutscene)(this), (Cutscene.StopMode)((int)stopMode))))
			{
				((Cutscene)(this)).isActive = ((0)) != 0;
				((Cutscene)(this)).isPaused = ((0)) != 0;
				if (stopMode == StopMode.Skip)
				{
					((Cutscene)(this)).Sample((((Cutscene)(this)).playTimeMax));
				}
				if (stopMode == StopMode.Rewind)
				{
					((Cutscene)(this)).Sample((((Cutscene)(this)).playTimeMin));
				}
				if (stopMode == StopMode.Hold)
				{
					((Cutscene)(this)).Sample();
				}
				if (stopMode == StopMode.SkipRewindNoUndo)
				{
					((Cutscene)(this)).Sample((((Cutscene)(this)).playTimeMax));
					((Cutscene)(this)).RewindNoUndo();
				}
				CutsceneResourceScope.EndPlayback((Cutscene)(this));
				((Cutscene)(this)).SendGlobalMessage((string)("OnCutsceneStopped"), (this));
				if (OnCutsceneStopped != null)
				{
					OnCutsceneStopped(this);
				}
				((Cutscene)(this)).OnCutsceneStoppedFunc();
				if (OnStop != null)
				{
					OnStop(stopMode);
					OnStop = null;
				}
				((Cutscene)(this)).currentTime = (0f);
				((Cutscene)(this)).previousTime = (0f);
				_zeroFrameSampled = false;
				Prepared = false;
				_pauseCount = 0;
				((EventManager)(SingletonBase<EventManager>.Instance)).DispatchEvent((string)("CutsceneEnd"), (null));
			}
		}

		private void ResetTimePointers()
		{
			if (timePointers == null)
			{
				return;
			}
			for (int i = 0; i < timePointers.Count; i++)
			{
				try
				{
					((Slate.IDirectableTimePointer)(timePointers[i])).Reset();
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogException((Exception)(ex));
				}
			}
		}

		public void PlayReverse()
		{
			((Cutscene)(this)).PlayReverse((0f), (((Cutscene)(this)).length));
		}

		public void PlayReverse(float startTime, float endTime)
		{
			((Cutscene)(this)).Play((startTime), (endTime), (Cutscene.WrapMode)(0), (Action<Cutscene.StopMode>)(null), (Cutscene.PlayingDirection)(1));
		}

		public void Pause()
		{
			_pauseCount++;
			((Cutscene)(this)).isPaused = ((1)) != 0;
			((Cutscene)(this)).ForEachClipAtCurrentTime((Action<Slate.ActionClip>)((Action<ActionClip>)((ActionClip clip) =>
			{
				((Slate.ActionClip)(clip)).OnPause();
			})));
		}

		private unsafe void ForEachClipAtCurrentTime(Action<ActionClip> notify)
		{
			<>c__DisplayClass169_0 obj = default;
			obj.<>4__this = this;
			obj.notify = notify;
			VisitClips((Cutscene)(this), ref *(Cutscene.<>c__DisplayClass169_0*)((UIntPtr)(&obj)));
			foreach (IDirectable item in ((Cutscene)(this)).directables)
			{
				if (item is SubCutscene subCutscene && (UnityEngine.Object)(((SubCutscene)(subCutscene)).SubCutsceneInst) != (UnityEngine.Object)(null))
				{
					VisitClips((Cutscene)(((SubCutscene)(subCutscene)).SubCutsceneInst), ref *(Cutscene.<>c__DisplayClass169_0*)((UIntPtr)(&obj)));
				}
			}
		}

		internal void PauseForStreaming()
		{
			_pauseCount++;
			((Cutscene)(this)).isPaused = ((1)) != 0;
		}

		internal void ResumeFromStreaming()
		{
			if (--_pauseCount <= 0)
			{
				_pauseCount = 0;
				((Cutscene)(this)).isPaused = ((0)) != 0;
			}
		}

		public void Resume()
		{
			((Cutscene)(this)).Resume(((1)) != 0);
		}

		public void Resume(bool considerPauseCount)
		{
			if (!((--_pauseCount > 0) & considerPauseCount))
			{
				_pauseCount = 0;
				((Cutscene)(this)).isPaused = ((0)) != 0;
				((Cutscene)(this)).ForEachClipAtCurrentTime((Action<Slate.ActionClip>)((Action<ActionClip>)((ActionClip clip) =>
				{
					((Slate.ActionClip)(clip)).OnResume();
				})));
			}
		}

		public void SkipAll()
		{
			if (((Cutscene)(this)).isActive)
			{
				((Cutscene)(this)).Stop((Cutscene.StopMode)(0));
			}
			else if (!Application.isPlaying || !CutsceneResourceScope.DeferSkipAllUntilReady((Cutscene)(this)))
			{
				((Cutscene)(this)).Sample((((Cutscene)(this)).length));
			}
		}

		public void Rewind()
		{
			if (((Cutscene)(this)).isActive)
			{
				((Cutscene)(this)).Stop((Cutscene.StopMode)(1));
			}
			else
			{
				((Cutscene)(this)).Sample((0f));
			}
		}

		public void RewindNoUndo()
		{
			if (((Cutscene)(this)).isActive)
			{
				((Cutscene)(this)).Stop((Cutscene.StopMode)(2));
			}
			((Cutscene)(this)).currentTime = (0f);
			((Cutscene)(this)).previousTime = (((Cutscene)(this)).currentTime);
			((Cutscene)(this)).Sample();
		}

		public void BreakCutsceneLoop()
		{
			((Cutscene)(this)).playingWrapMode = (Cutscene.WrapMode)(0);
		}

		public void BreakSectionLoop(bool alsoSkip = false)
		{
			Section section = ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).GetSectionBefore((((Cutscene)(this)).currentTime));
			if (section != null)
			{
				((Section)(section)).BreakLoop();
				if (alsoSkip)
				{
					((Cutscene)(this)).SkipCurrentSection();
				}
			}
		}

		[Obsolete("Use 'SkipCurrentSection' instead")]
		public void Skip()
		{
			((Cutscene)(this)).SkipCurrentSection();
		}

		public void SkipCurrentSection()
		{
			bool flag = ((Cutscene)(this)).playingDirection == PlayingDirection.Forwards;
			Section section = (flag ? ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).GetSectionAfter((((Cutscene)(this)).currentTime)) : ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).GetSectionBefore((((Cutscene)(this)).currentTime)));
			float num;
			if (section != null)
			{
				num = ((Section)(section)).time;
			}
			else
			{
				num = (flag ? ((Cutscene)(this)).length : 0f);
			}
			((Cutscene)(this)).SeekTo((num));
		}

		public bool JumpToSection(string name)
		{
			return ((Cutscene)(this)).JumpToSection((Section)(((Cutscene)(this)).GetSectionByName((string)(name))));
		}

		public bool JumpToSection(Section section)
		{
			if (section == null)
			{
				Log.LogError((string)("Null Section Provided"), (GameObject)(((UnityEngine.Component)(this)).gameObject));
				return false;
			}
			((Cutscene)(this)).SeekTo((((Section)(section)).time));
			return true;
		}

		public bool PlayFromSection(string name)
		{
			return ((Cutscene)(this)).PlayFromSection((string)(name), (Cutscene.WrapMode)((int)((Cutscene)(this)).defaultWrapMode), (Action<Cutscene.StopMode>)(null));
		}

		public bool PlayFromSection(string name, WrapMode wrap, Action<StopMode> callback = null)
		{
			return ((Cutscene)(this)).PlayFromSection((Section)(((Cutscene)(this)).GetSectionByName((string)(name))), (Cutscene.WrapMode)((int)wrap), (Action<Cutscene.StopMode>)(callback));
		}

		public bool PlayFromSection(Section section)
		{
			return ((Cutscene)(this)).PlayFromSection((Section)(section), (Cutscene.WrapMode)((int)((Cutscene)(this)).defaultWrapMode), (Action<Cutscene.StopMode>)(null));
		}

		public bool PlayFromSection(Section section, WrapMode wrap, Action<StopMode> callback = null)
		{
			if (section == null)
			{
				Log.LogError((string)("Null Section Provided"), (GameObject)(((UnityEngine.Component)(this)).gameObject));
				return false;
			}
			((Cutscene)(this)).Play((((Section)(section)).time), (((Cutscene)(this)).length), (Cutscene.WrapMode)((int)wrap), (Action<Cutscene.StopMode>)(callback), (Cutscene.PlayingDirection)(0));
			return true;
		}

		public bool PlaySection(string name)
		{
			return ((Cutscene)(this)).PlaySection((Section)(((Cutscene)(this)).GetSectionByName((string)(name))), (Cutscene.WrapMode)((int)((Cutscene)(this)).defaultWrapMode), (Action<Cutscene.StopMode>)(null));
		}

		public bool PlaySection(string name, WrapMode wrap, Action<StopMode> callback = null)
		{
			return ((Cutscene)(this)).PlaySection((Section)(((Cutscene)(this)).GetSectionByName((string)(name))), (Cutscene.WrapMode)((int)wrap), (Action<Cutscene.StopMode>)(callback));
		}

		public bool PlaySection(Section section)
		{
			return ((Cutscene)(this)).PlaySection((Section)(section), (Cutscene.WrapMode)((int)((Cutscene)(this)).defaultWrapMode), (Action<Cutscene.StopMode>)(null));
		}

		public bool PlaySection(Section section, WrapMode wrap, Action<StopMode> callback = null)
		{
			if (section == null)
			{
				Log.LogError((string)("Null Section Provided"), (GameObject)(((UnityEngine.Component)(this)).gameObject));
				return false;
			}
			Section section2 = ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).GetSectionAfter((((Section)(section)).time));
			float num = ((section2 != null) ? ((Section)(section2)).time : ((Cutscene)(this)).length);
			((Cutscene)(this)).Play((((Section)(section)).time), (num), (Cutscene.WrapMode)((int)wrap), (Action<Cutscene.StopMode>)(callback), (Cutscene.PlayingDirection)(0));
			return true;
		}

		[AsyncStateMachine(typeof(<PrepareSample>d__191))]
		public unsafe ETTask PrepareSample()
		{
			<PrepareSample>d__191 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(Cutscene.<PrepareSample>d__191*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Sample()
		{
			((Cutscene)(this)).Sample((((Cutscene)(this)).currentTime));
		}

		public void Sample(float time)
		{
			((Cutscene)(this)).currentTime = (time);
			bool flag = Mathf.Approximately((((Cutscene)(this)).currentTime), (0f)) && !_zeroFrameSampled && ((Cutscene)(this)).previousTime <= 0f;
			if (flag || (((Cutscene)(this)).currentTime != 0f && !Mathf.Approximately((((Cutscene)(this)).currentTime), (((Cutscene)(this)).length))) || !Mathf.Approximately((((Cutscene)(this)).previousTime), (((Cutscene)(this)).currentTime)))
			{
				if (!preInitialized && timePointers == null && (flag || (((Cutscene)(this)).currentTime > 0f && Mathf.Approximately((((Cutscene)(this)).previousTime), (-1f)))))
				{
					((Cutscene)(this)).InitializeTimePointers();
				}
				if (!_loopRewinding && !_zeroFrameSampled && (flag || (((Cutscene)(this)).currentTime > 0f && ((Cutscene)(this)).currentTime < ((Cutscene)(this)).length && (Mathf.Approximately((((Cutscene)(this)).previousTime), (-1f)) || Mathf.Approximately((((Cutscene)(this)).previousTime), (0f)) || Mathf.Approximately((((Cutscene)(this)).previousTime), (((Cutscene)(this)).length))))))
				{
					((Cutscene)(this)).OnSampleStarted();
				}
				if (timePointers != null && (flag || !Mathf.Approximately((((Cutscene)(this)).previousTime), (((Cutscene)(this)).currentTime))))
				{
					float num = (flag ? (-1f) : ((Cutscene)(this)).previousTime);
					((Cutscene)(this)).Internal_SamplePointers((((Cutscene)(this)).currentTime), (num));
					((Cutscene)(this)).CheckStoryClipTriggers((((Cutscene)(this)).currentTime), (((Cutscene)(this)).previousTime));
				}
				if (!_loopRewinding && (Mathf.Approximately((((Cutscene)(this)).currentTime), (0f)) || Mathf.Approximately((((Cutscene)(this)).currentTime), (((Cutscene)(this)).length))) && ((Cutscene)(this)).previousTime > 0f && ((Cutscene)(this)).previousTime < ((Cutscene)(this)).length)
				{
					((Cutscene)(this)).OnSampleEnded();
				}
				((Cutscene)(this)).previousTime = (((Cutscene)(this)).currentTime);
				((Cutscene)(this)).NotifyStreamingSampleCompleted((((Cutscene)(this)).currentTime));
				_zeroFrameSampled = flag;
			}
		}

		private void NotifyStreamingSampleCompleted(float sampledTime)
		{
			if (Application.isPlaying)
			{
				CutsceneResourceScope.NotifySampleCompleted((Cutscene)(this), (sampledTime), ((((((Cutscene)(this)).playingDirection == PlayingDirection.Backwards) ^ (((Cutscene)(this)).playbackSpeed < 0f)) ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		private void Internal_SamplePointers(float currentTime, float previousTime)
		{
			if ((!Application.isPlaying || currentTime > previousTime) && ((Cutscene)(this)).isActive)
			{
				for (int i = 0; i < timePointers.Count; i++)
				{
					IDirectableTimePointer directableTimePointer = timePointers[i];
					if (currentTime >= ((Slate.IDirectable)(((Slate.IDirectableTimePointer)(directableTimePointer)).target)).endTime && ((Slate.IDirectable)(((Slate.IDirectableTimePointer)(directableTimePointer)).target)).loop)
					{
						((Cutscene)(this)).currentTime = (((Slate.IDirectable)(((Slate.IDirectableTimePointer)(directableTimePointer)).target)).startTime);
						currentTime = ((Cutscene)(this)).currentTime + 0.05f;
						break;
					}
				}
			}
			if (!Application.isPlaying || currentTime > previousTime)
			{
				for (int j = 0; j < timePointers.Count; j++)
				{
					try
					{
						((Slate.IDirectableTimePointer)(timePointers[j])).TriggerForward((currentTime), (previousTime));
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogException((Exception)(ex));
					}
				}
			}
			if (!Application.isPlaying || currentTime < previousTime)
			{
				for (int num = timePointers.Count - 1; num >= 0; num--)
				{
					try
					{
						((Slate.IDirectableTimePointer)(timePointers[num])).TriggerBackward((currentTime), (previousTime));
					}
					catch (Exception ex2)
					{
						UnityEngine.Debug.LogException((Exception)(ex2));
					}
				}
			}
			if (unsortedStartTimePointers == null)
			{
				return;
			}
			for (int k = 0; k < unsortedStartTimePointers.Count; k++)
			{
				try
				{
					((Slate.IDirectableTimePointer)(unsortedStartTimePointers[k])).Update((currentTime), (previousTime));
				}
				catch (Exception ex3)
				{
					UnityEngine.Debug.LogException((Exception)(ex3));
				}
			}
		}

		public void ReSample()
		{
			if (!Application.isPlaying && ((Cutscene)(this)).currentTime > 0f && ((Cutscene)(this)).currentTime < ((Cutscene)(this)).length && timePointers != null)
			{
				_isReSampleFrame = true;
				((Cutscene)(this)).Internal_SamplePointers((0f), (((Cutscene)(this)).currentTime));
				((Cutscene)(this)).Internal_SamplePointers((((Cutscene)(this)).currentTime), (0f));
				_isReSampleFrame = false;
			}
		}

		public void Validate()
		{
			((Cutscene)(this)).Validate((Slate.IDirector)(this));
		}

		public void Validate(IDirector root)
		{
			if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(((Cutscene)(this)).groupsRoot)).transform)).parent) != (UnityEngine.Object)(((UnityEngine.Component)(this)).transform))
			{
				((Transform)(((UnityEngine.Component)(((Cutscene)(this)).groupsRoot)).transform)).parent = (Transform)(((UnityEngine.Component)(this)).transform);
			}
			((Cutscene)(this)).directables = (List<Slate.IDirectable>)(new List<IDirectable>());
			foreach (CutsceneGroup item in ((IEnumerable<CutsceneGroup>)(((IEnumerable<CutsceneGroup>)(groups)).AsEnumerable())).Reverse())
			{
				((Cutscene)(this)).directables.Add(item);
				try
				{
					((Slate.IDirectable)(item)).Validate((Slate.IDirector)(root), (Slate.IDirectable)(null), (Slate.IDirector)(this));
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogException((Exception)(ex));
				}
				foreach (IDirectable item2 in ((IEnumerable<Slate.IDirectable>)(((Slate.IDirectable)(item)).children)).Reverse())
				{
					((Cutscene)(this)).directables.Add(item2);
					try
					{
						((Slate.IDirectable)(item2)).Validate((Slate.IDirector)(root), (Slate.IDirectable)(item), (Slate.IDirector)(this));
					}
					catch (Exception ex2)
					{
						UnityEngine.Debug.LogException((Exception)(ex2));
					}
					foreach (IDirectable item3 in ((Slate.IDirectable)(item2)).children)
					{
						((Cutscene)(this)).directables.Add(item3);
						try
						{
							((Slate.IDirectable)(item3)).Validate((Slate.IDirector)(root), (Slate.IDirectable)(item2), (Slate.IDirector)(this));
						}
						catch (Exception ex3)
						{
							UnityEngine.Debug.LogException((Exception)(ex3));
						}
					}
				}
			}
		}

		private void InitializeTimePointers()
		{
			timePointers = new List<IDirectableTimePointer>();
			unsortedStartTimePointers = new List<IDirectableTimePointer>();
			((Cutscene)(this)).CaptureCultivationData();
			foreach (CutsceneGroup item in ((IEnumerable<CutsceneGroup>)(((IEnumerable<CutsceneGroup>)(groups)).AsEnumerable())).Reverse())
			{
				if (!((Slate.IDirectable)(item)).isActive || !((Slate.IDirectable)(item)).Initialize())
				{
					continue;
				}
				StartTimePointer startTimePointer = new StartTimePointer(item);
				timePointers.Add(startTimePointer);
				foreach (IDirectable item2 in ((IEnumerable<Slate.IDirectable>)(((Slate.IDirectable)(item)).children)).Reverse())
				{
					if (!((Slate.IDirectable)(item2)).isActive || !((Slate.IDirectable)(item2)).Initialize())
					{
						continue;
					}
					StartTimePointer startTimePointer2 = new StartTimePointer(item2);
					timePointers.Add(startTimePointer2);
					foreach (IDirectable item3 in ((Slate.IDirectable)(item2)).children)
					{
						if (((Slate.IDirectable)(item3)).isActive && ((Slate.IDirectable)(item3)).Initialize())
						{
							StartTimePointer startTimePointer3 = new StartTimePointer(item3);
							timePointers.Add(startTimePointer3);
							unsortedStartTimePointers.Add(startTimePointer3);
							timePointers.Add(new EndTimePointer(item3));
						}
					}
					unsortedStartTimePointers.Add(startTimePointer2);
					timePointers.Add(new EndTimePointer(item2));
				}
				unsortedStartTimePointers.Add(startTimePointer);
				timePointers.Add(new EndTimePointer(item));
			}
			timePointers = ((IEnumerable<Slate.IDirectableTimePointer>)(((IEnumerable<Slate.IDirectableTimePointer>)(timePointers)).OrderBy((Func<Slate.IDirectableTimePointer, float>)((Func<IDirectableTimePointer, float>)((IDirectableTimePointer p) => ((Slate.IDirectableTimePointer)(p)).time))))).ToList();
		}

		private void OnSampleStarted()
		{
			((Cutscene)(this)).SetLayersActive();
			if ((UnityEngine.Object)(DirectorCamera.current) == (UnityEngine.Object)(null))
			{
				Log.LogWarning((string)("Director Camera is null. Have you disabled the AutoCreateDirectorCamera in Preferences?"));
			}
			if (((Cutscene)(this)).directables == null)
			{
				return;
			}
			for (int i = 0; i < ((Cutscene)(this)).directables.Count; i++)
			{
				try
				{
					((Slate.IDirectable)(((Cutscene)(this)).directables[i])).RootEnabled();
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogException((Exception)(ex), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
				}
				finally
				{
				}
			}
		}

		public void OnSampleEnded()
		{
			((Cutscene)(this)).RestoreLayersActive();
			for (int i = 0; i < ((Cutscene)(this)).directables.Count; i++)
			{
				try
				{
					((Slate.IDirectable)(((Cutscene)(this)).directables[i])).RootDisabled();
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogException((Exception)(ex), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
				}
			}
		}

		private unsafe void SetLayersActive()
		{
			if (((Cutscene)(this)).explicitActiveLayers)
			{
				UnityEngine.SceneManagement.Scene scene = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).scene;
				GameObject[] array = ((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->GetRootGameObjects();
				affectedLayerGOStates = new Dictionary<GameObject, bool>();
				foreach (GameObject gameObject in array)
				{
					affectedLayerGOStates[gameObject] = ((GameObject)(gameObject)).activeInHierarchy;
					LayerMask layerMask = ((Cutscene)(this)).activeLayers;
					((GameObject)(gameObject)).SetActive(((((((LayerMask*)((nint)(&layerMask)))->value & (1 << ((GameObject)(gameObject)).layer)) > 0) ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		private void RestoreLayersActive()
		{
			if (affectedLayerGOStates == null)
			{
				return;
			}
			foreach (KeyValuePair<GameObject, bool> affectedLayerGOState in affectedLayerGOStates)
			{
				if ((UnityEngine.Object)(affectedLayerGOState.Key) != (UnityEngine.Object)(null))
				{
					((GameObject)(affectedLayerGOState.Key)).SetActive(((affectedLayerGOState.Value ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		private void SetLoopRewinding(bool value)
		{
			_loopRewinding = value;
			if (((Cutscene)(this)).directables == null)
			{
				return;
			}
			for (int i = 0; i < ((Cutscene)(this)).directables.Count; i++)
			{
				if (((Cutscene)(this)).directables[i] is SubCutscene subCutscene && (UnityEngine.Object)(((SubCutscene)(subCutscene)).SubCutsceneInst) != (UnityEngine.Object)(null))
				{
					((Cutscene)(((SubCutscene)(subCutscene)).SubCutsceneInst)).SetLoopRewinding(((value ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		private void UpdateCutscene(float delta)
		{
			delta *= ((Cutscene)(this)).playbackSpeed;
			float num = ((Cutscene)(this)).currentTime;
			((Cutscene)(this)).currentTime = (((Cutscene)(this)).currentTime + ((((Cutscene)(this)).playingDirection == PlayingDirection.Forwards) ? delta : (0f - delta)));
			if (Application.isPlaying && !CutsceneResourceScope.IsRangeReady((Cutscene)(this), (num), (((Cutscene)(this)).currentTime)))
			{
				float num2 = ((Cutscene)(this)).currentTime;
				((Cutscene)(this)).currentTime = (num);
				CutsceneResourceScope.WaitForPlaybackTime((Cutscene)(this), (num2));
				return;
			}
			CutsceneResourceScope.NotifyPlaybackProgress((Cutscene)(this), (((Cutscene)(this)).currentTime), ((((((Cutscene)(this)).playingDirection == PlayingDirection.Backwards) ^ (((Cutscene)(this)).playbackSpeed < 0f)) ? ((byte)1) : ((byte)0))) != 0);
			if (((Cutscene)(this)).TryConsumePausePoint((num), (((Cutscene)(this)).currentTime)))
			{
				((Cutscene)(this)).Sample();
				((Cutscene)(this)).Pause();
				return;
			}
			if (KeepLastFrame && ((Cutscene)(this)).currentTime >= ((Cutscene)(this)).playTimeMax - ((Cutscene)(this)).cutsceneDeltaTime)
			{
				((Cutscene)(this)).currentTime = (((Cutscene)(this)).playTimeMax - ((Cutscene)(this)).cutsceneDeltaTime);
				((Cutscene)(this)).Sample();
				((Cutscene)(this)).Pause();
				((Cutscene)(this)).OnKeepLastFrame();
				if (OnStop != null)
				{
					OnStop(StopMode.Hold);
					OnStop = null;
				}
			}
			switch (((Cutscene)(this)).playingWrapMode)
			{
			case WrapMode.Once:
				if (((Cutscene)(this)).currentTime >= ((Cutscene)(this)).playTimeMax && ((Cutscene)(this)).playingDirection == PlayingDirection.Forwards)
				{
					((Cutscene)(this)).Stop();
					return;
				}
				if (((Cutscene)(this)).currentTime <= ((Cutscene)(this)).playTimeMin && ((Cutscene)(this)).playingDirection == PlayingDirection.Backwards)
				{
					((Cutscene)(this)).Stop();
					return;
				}
				break;
			case WrapMode.Loop:
				if (((Cutscene)(this)).currentTime >= ((Cutscene)(this)).playTimeMax)
				{
					if (_skipRootEnabledAndDisabledOnLoop)
					{
						((Cutscene)(this)).SetLoopRewinding(((1)) != 0);
					}
					((Cutscene)(this)).Sample((((Cutscene)(this)).playTimeMin));
					((Cutscene)(this)).currentTime = (((Cutscene)(this)).playTimeMin + delta);
				}
				if (((Cutscene)(this)).currentTime <= ((Cutscene)(this)).playTimeMin)
				{
					((Cutscene)(this)).Sample((((Cutscene)(this)).playTimeMax));
					((Cutscene)(this)).currentTime = (((Cutscene)(this)).playTimeMax - delta);
				}
				break;
			case WrapMode.PingPong:
				if (((Cutscene)(this)).currentTime >= ((Cutscene)(this)).playTimeMax)
				{
					((Cutscene)(this)).Sample((((Cutscene)(this)).playTimeMax));
					((Cutscene)(this)).currentTime = (((Cutscene)(this)).playTimeMax - delta);
					((Cutscene)(this)).playingDirection = (Cutscene.PlayingDirection)((((Cutscene)(this)).playbackSpeed >= 0f) ? 1 : 0);
				}
				if (((Cutscene)(this)).currentTime <= ((Cutscene)(this)).playTimeMin)
				{
					((Cutscene)(this)).Sample((((Cutscene)(this)).playTimeMin));
					((Cutscene)(this)).currentTime = (((Cutscene)(this)).playTimeMin + delta);
					((Cutscene)(this)).playingDirection = (Cutscene.PlayingDirection)((!(((Cutscene)(this)).playbackSpeed >= 0f)) ? 1 : 0);
				}
				break;
			}
			try
			{
				((Cutscene)(this)).Sample();
			}
			finally
			{
				if (_loopRewinding)
				{
					((Cutscene)(this)).SetLoopRewinding(((0)) != 0);
				}
			}
		}

		private bool GetLastFrameRecorded()
		{
			return true;
		}

		public static Cutscene Play(string name)
		{
			return Cutscene.Play((string)(name), (Action<Cutscene.StopMode>)(null));
		}

		public static Cutscene Play(string name, Action<StopMode> callback)
		{
			Cutscene cutscene = Cutscene.FindFromResources((string)(name));
			if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
			{
				Cutscene instance = UnityEngine.Object.Instantiate((Cutscene)(cutscene));
				Log.LogInfo((string)("Instantiating cutscene from Resources"));
				((Cutscene)(instance)).Play((Action<Cutscene.StopMode>)((Action<StopMode>)((StopMode stopMode) =>
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(instance)).gameObject));
					Log.LogInfo((string)("Instantiated Cutscene Destroyed"));
					if (callback != null)
					{
						callback(stopMode);
					}
				})));
				return cutscene;
			}
			cutscene = Cutscene.Find((string)(name));
			if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
			{
				((Cutscene)(cutscene)).Play((Action<Cutscene.StopMode>)(callback));
				return cutscene;
			}
			return null;
		}

		public static Cutscene FindFromResources(string name)
		{
			GameObject gameObject = Resources.Load((string)(name), (System.Type)(typeof(GameObject))) as GameObject;
			if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
			{
				Cutscene cutscene = ((GameObject)(gameObject)).GetComponent<Cutscene>();
				if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
				{
					return cutscene;
				}
			}
			Log.LogWarning((string)($"Cutscene of name '{name}' does not exists in the Resources folder"));
			return null;
		}

		public static Cutscene Find(string name)
		{
			Cutscene value = null;
			if (allSceneCutscenes.TryGetValue(name, out value))
			{
				return value;
			}
			Log.LogError((string)($"Cutscene of name '{name}' does not exists in the scene"));
			return null;
		}

		public static void StopAllCutscenes()
		{
			Cutscene[] array = UnityEngine.Object.FindObjectsOfType<Cutscene>();
			foreach (Cutscene cutscene in array)
			{
				if (((Cutscene)(cutscene)).isActive)
				{
					((Cutscene)(cutscene)).Stop();
				}
			}
		}

		public void SendGlobalMessage(string message, object value = null)
		{
			((GameObject)(((UnityEngine.Component)(this)).gameObject)).SendMessage((string)(message), (value), (SendMessageOptions)(1));
			foreach (GameObject item in ((Cutscene)(this)).GetAffectedActors())
			{
				if ((UnityEngine.Object)(item) != (UnityEngine.Object)(null))
				{
					((GameObject)(item)).SendMessage((string)(message), (value), (SendMessageOptions)(1));
				}
			}
			if (OnGlobalMessageSend != null)
			{
				OnGlobalMessageSend(message, value);
			}
		}

		public void SetGroupActorOfName(string groupName, GameObject newActor)
		{
			if (((Cutscene)(this)).currentTime > 0f)
			{
				Log.LogError((string)("Setting a Group Actor is only allowed when the Cutscene is not active and is rewinded"), (GameObject)(((UnityEngine.Component)(this)).gameObject));
				return;
			}
			ActorGroup actorGroup = ((IEnumerable<Slate.ActorGroup>)(((IEnumerable)(groups)).OfType<Slate.ActorGroup>())).FirstOrDefault((Func<Slate.ActorGroup, bool>)((Func<ActorGroup, bool>)((ActorGroup g) => ((CutsceneGroup)(g)).name.ToLower() == groupName.ToLower())));
			if ((UnityEngine.Object)(actorGroup) == (UnityEngine.Object)(null))
			{
				Log.LogError((string)($"Actor Group with name '{groupName}' doesn't exist in cutscene"), (GameObject)(((UnityEngine.Component)(this)).gameObject));
			}
			else
			{
				((CutsceneGroup)(actorGroup)).actor = (GameObject)(newActor);
			}
		}

		public T FindElement<T>(string path) where T : IDirectable
		{
			return (T)((Cutscene)(this)).FindElement((string)(path));
		}

		public IDirectable FindElement(string path)
		{
			string[] split = path.Split('/');
			IDirectable directable = ((IEnumerable<CutsceneGroup>)(groups)).FirstOrDefault((Func<CutsceneGroup, bool>)((Func<CutsceneGroup, bool>)((CutsceneGroup g) => ((CutsceneGroup)(g)).name.ToLower() == split[0].ToLower())));
			if (directable != null)
			{
				for (int num = 1; num < split.Length; num++)
				{
					directable = ((Slate.IDirectable)(directable)).FindChild((string)(split[num]));
					if (directable == null)
					{
						break;
					}
				}
			}
			if (directable == null)
			{
				Log.LogWarning((string)($"Cutscene element path to '{path}', was not found"));
			}
			return directable;
		}

		public override string ToString()
		{
			return $"'{((UnityEngine.Object)(this)).name}' Cutscene";
		}

		public Section GetSectionByName(string name)
		{
			return ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).GetSectionByName((string)(name));
		}

		public Section GetSectionByUID(string UID)
		{
			return ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).GetSectionByUID((string)(UID));
		}

		public Section[] GetSections()
		{
			return ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).sections.ToArray();
		}

		public float GetSectionLength(string name)
		{
			Section section = ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).GetSectionByName((string)(name));
			if (section != null)
			{
				Section section2 = ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).GetSectionAfter((((Section)(section)).time));
				if (section2 == null)
				{
					return ((Cutscene)(this)).length - ((Section)(section)).time;
				}
				return ((Section)(section2)).time - ((Section)(section)).time;
			}
			return -1f;
		}

		public string[] GetSectionNames()
		{
			return ((IEnumerable<string>)(((IEnumerable<Section>)(((CutsceneGroup)(((Cutscene)(this)).directorGroup)).sections)).Select((Func<Section, string>)((Func<Section, string>)((Section s) => ((Section)(s)).name))))).ToArray();
		}

		public string[] GetDefinedEventNames()
		{
			return ((IEnumerable<string>)(((IEnumerable<Slate.IEvent>)(((IEnumerable)(((Cutscene)(this)).directables)).OfType<Slate.IEvent>())).Select((Func<Slate.IEvent, string>)((Func<IEvent, string>)((IEvent d) => ((Slate.IEvent)(d)).name))))).ToArray();
		}

		public void PreInitialize()
		{
			if (!preInitialized)
			{
				((Cutscene)(this)).InitializeTimePointers();
				preInitialized = true;
			}
		}

		public void RenderCutscene(int width, int height, int frameRate, Action<Texture2D[]> callback)
		{
			if (!Application.isPlaying)
			{
				Log.LogError((string)("Rendering Cutscene with RenderCutscene function is only meant for runtime"), (Cutscene)(this));
				return;
			}
			if (((Cutscene)(this)).isActive)
			{
				Log.LogWarning((string)("You called RenderCutscene to an actively playing Cutscene. The cutscene will now Stop."), (Cutscene)(this));
				((Cutscene)(this)).Stop();
			}
			((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((Cutscene)(this)).Internal_RenderCutscene((width), (height), (frameRate), (Action<Texture2D[]>)(callback))));
		}

		private IEnumerator Internal_RenderCutscene(int width, int height, int frameRate, Action<Texture2D[]> callback)
		{
			List<Texture2D> renderSequence = new List<Texture2D>();
			float sampleRate = 1f / (float)frameRate;
			for (float i = sampleRate; i <= ((Cutscene)(this)).length; i += sampleRate)
			{
				((Cutscene)(this)).Sample((i));
				yield return new WaitForEndOfFrame();
				Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGB24, mipChain: false);
				((Texture2D)(texture2D)).ReadPixels((new Rect(0f, 0f, width, height)), (0), (0));
				((Texture2D)(texture2D)).Apply();
				renderSequence.Add(texture2D);
			}
			callback(renderSequence.ToArray());
		}

		public T AddGroup<T>(GameObject targetActor = null) where T : CutsceneGroup
		{
			return (T)((Cutscene)(this)).AddGroup((System.Type)(typeof(T)), (GameObject)(targetActor));
		}

		public CutsceneGroup AddGroup(System.Type type, GameObject targetActor = null)
		{
			if (!type.IsSubclassOf(typeof(CutsceneGroup)) || type.IsAbstract)
			{
				return null;
			}
			if (type == typeof(DirectorGroup) && (UnityEngine.Object)(((Cutscene)(this)).directorGroup) != (UnityEngine.Object)(null))
			{
				return ((Cutscene)(this)).directorGroup;
			}
			CutsceneGroup cutsceneGroup = ((GameObject)(new GameObject(type.Name))).AddComponent((System.Type)(type)) as CutsceneGroup;
			((Transform)(((UnityEngine.Component)(cutsceneGroup)).transform)).SetParent((Transform)(((Cutscene)(this)).groupsRoot));
			((Transform)(((UnityEngine.Component)(cutsceneGroup)).transform)).localPosition = (Vector3.zero);
			((CutsceneGroup)(cutsceneGroup)).actor = (GameObject)(targetActor);
			groups.Add(cutsceneGroup);
			((Cutscene)(this)).Validate();
			return cutsceneGroup;
		}

		public void DeleteGroup(CutsceneGroup group)
		{
			if (!(group is DirectorGroup))
			{
				groups.Remove(group);
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(group)).gameObject));
				((Cutscene)(this)).Validate();
			}
		}

		public void CaptureCultivationData()
		{
			if (hasLocalMomentOverride)
			{
				((Cutscene)(this)).ApplyLocalMomentToCache();
				return;
			}
			CultivationDataCache.LocalMomentOnly = false;
			if (!Threader.applicationIsPlaying)
			{
				return;
			}
			ET.Scene scene = SceneUtil.FirstClientScene();
			if (scene != null)
			{
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				if (eventSystem != null)
				{
					Evt_CutsceneCaptureCultivationInfo evt_CutsceneCaptureCultivationInfo = new Evt_CutsceneCaptureCultivationInfo
					{
						Data = CultivationDataCache
					};
					TraceRt.ViewEnter((179280137));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(scene), (evt_CutsceneCaptureCultivationInfo));
					TraceRt.ViewExit();
					hasCapturedCultivationData = true;
				}
			}
		}

		public void SetLocalMomentOverride(EScheduleMomentType moment)
		{
			hasLocalMomentOverride = true;
			localMomentOverride = moment;
			((Cutscene)(this)).ApplyLocalMomentToCache();
		}

		private void ApplyLocalMomentToCache()
		{
			CultivationDataCache.WeatherType = (EWeatherType)0;
			CultivationDataCache.ScheduleMomentType = localMomentOverride;
			CultivationDataCache.LocalMomentOnly = true;
			hasCapturedCultivationData = true;
		}

		public void SetStoryMusicClips(List<WwiseClipInfo> clips)
		{
			storyMusicClips = clips?.FindAll((WwiseClipInfo c) => c != null && ((WwiseClipInfo)(c)).AudioList != null && ((WwiseClipInfo)(c)).AudioList.Count > 0);
		}

		public void SetStorySignalClips(List<SignalClip> clips)
		{
			storySignalClips = clips?.FindAll((SignalClip c) => c != null && ((SignalClip)(c)).SignalList != null && ((SignalClip)(c)).SignalList.Count > 0);
		}

		private void CheckStoryClipTriggers(float time, float prevTime)
		{
			((Cutscene)(this)).CheckStoryMusicClipTrigger((time), (prevTime));
			((Cutscene)(this)).CheckStorySignalClipTrigger((time), (prevTime));
		}

		private void CheckStoryMusicClipTrigger(float time, float prevTime)
		{
			if (storyMusicClips == null || storyMusicClips.Count == 0)
			{
				return;
			}
			foreach (WwiseClipInfo storyMusicClip in storyMusicClips)
			{
				float num = (float)((WwiseClipInfo)(storyMusicClip)).TimelineFrame / 60f;
				if (prevTime < num && num <= time)
				{
					((Cutscene)(this)).TriggerStoryMusicClip((WwiseClipInfo)(storyMusicClip));
				}
			}
		}

		private void TriggerStoryMusicClip(WwiseClipInfo clip)
		{
			VGameAudioManager vGameAudioManager = VGameAudioManager.Instance;
			if (vGameAudioManager != null)
			{
				((VGameAudioManager)(vGameAudioManager)).PlayBGMList((List<AudioPlayInfo>)(((WwiseClipInfo)(clip)).AudioList), (HashSet<ulong>)(null));
			}
		}

		private void CheckStorySignalClipTrigger(float time, float prevTime)
		{
			if (storySignalClips == null || storySignalClips.Count == 0)
			{
				return;
			}
			foreach (SignalClip storySignalClip in storySignalClips)
			{
				float num = (float)((SignalClip)(storySignalClip)).TimelineFrame / 60f;
				if (prevTime < num && num <= time)
				{
					((Cutscene)(this)).TriggerStorySignalClip((SignalClip)(storySignalClip));
				}
			}
		}

		private void TriggerStorySignalClip(SignalClip clip)
		{
			if (ET.Singleton<ET.EventSystem>.Instance == null || YIUIComponent.ClientScene == null)
			{
				return;
			}
			foreach (AudioSignal item in ((SignalClip)(clip)).SignalList)
			{
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				ET.Scene clientScene = YIUIComponent.ClientScene;
				Evt_TriggerCultivationSignal evt_TriggerCultivationSignal = new Evt_TriggerCultivationSignal
				{
					signal = item
				};
				TraceRt.ViewEnter((530735954));
				((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_TriggerCultivationSignal));
				TraceRt.ViewExit();
			}
		}

		public void OnCutsceneStartedFunc()
		{
			if (((Cutscene)(this)).CheckIsCompiling())
			{
				return;
			}
			Log.LogInfo((string)("OnCutsceneStartedFunc {0}"), (string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name));
			if (((Cutscene)(this)).isActive)
			{
				StoryFlowDialogueBootstrap.BeginCutscenePerformance((this));
			}
			if (((Cutscene)(this)).IsDialogueCutscene() && !SkipDialogueSetCharacterSlots)
			{
				if (((Cutscene)(this)).UsesStoryFlowSequencerRuntime())
				{
					((Cutscene)(this)).StartStoryFlowDialogueActors();
				}
				else
				{
					StorySceneManager storySceneManager = StationTemplateManager.instance;
					if ((UnityEngine.Object)(storySceneManager))
					{
						int num = ((Cutscene)(this)).GetStationTemplateID();
						if (num < 0)
						{
							Log.LogWarning((string)("stationTemplateID < 0， CCameraTransTrack not found"));
							return;
						}
						Log.LogInfo((string)("Station Template Init"));
						CCameraTransTrack cCameraTransTrack = ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).FindTrack<CCameraTransTrack>();
						bool flag = ((Cutscene)(this)).HasActiveCameraTransTrackWithClips();
						if (flag)
						{
							Log.LogInfo((string)("OnCutsceneStartedFunc isMainCutscene"));
							GameObject gameObject = storySceneManager.stationTemplate?.stationTemplate;
							((StorySceneManager)(storySceneManager)).SetStationTemplateID((num), ((flag ? ((byte)1) : ((byte)0))) != 0, (SwitchStationTemplateMode)(0));
							((StorySceneManager)(storySceneManager)).SetCameraRef((Camera)(((Cutscene)(this)).camera));
							CCameraClipParent cCameraClipParent = ((CutsceneTrack)(cCameraTransTrack)).FindClip<CCameraClipParent>();
							if ((UnityEngine.Object)(cCameraClipParent) != (UnityEngine.Object)(null) && ((Slate.ActionClip)(cCameraClipParent)).startTime == 0f && ((Slate.ActionClip)(cCameraClipParent)).isActive)
							{
								Log.LogInfo((string)(ZString.Concat((string)("OnCutsceneStartedFunc InitStationTemplateOriginalTransform ["), (string)(cCameraClipParent.CamPickerName), (string)("]"))));
								((CCameraTransTrack)(cCameraTransTrack)).InitStationTemplateOriginalTransform((string)(cCameraClipParent.CamPickerName));
							}
							List<ActorSlotSignUpInfo> list = ((Cutscene)(this)).GetDialogueActorSlots();
							CharacterSlotUpdateMode characterSlotUpdateMode = (((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null) && (UnityEngine.Object)(gameObject) == (UnityEngine.Object)(storySceneManager.stationTemplate?.stationTemplate) && storySceneManager.stationTemplate.ID == num && ((Cutscene)(this)).IsSingleCultivationBubbleTakeover((StorySceneManager)(storySceneManager), (List<ActorSlotSignUpInfo>)(list))) ? CharacterSlotUpdateMode.UpdateSpecified : CharacterSlotUpdateMode.ReplaceAll);
							((StorySceneManager)(storySceneManager)).SetCharacterSlots((List<ActorSlotSignUpInfo>)(list), ((0)) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (CharacterSlotUpdateMode)((int)characterSlotUpdateMode));
						}
						else
						{
							Log.LogInfo((string)("OnCutsceneStartedFunc Not isMainCutscene"));
						}
					}
					else
					{
						Log.LogError((string)("Can't find Station Template Manager"));
					}
				}
			}
			((Cutscene)(this)).ApplyNodeCharacterLightTemplates();
			StorySceneManager storySceneManager2 = StationTemplateManager.instance;
			if ((object)storySceneManager2 != null)
			{
				((StorySceneManager)(storySceneManager2)).UnFreezeAllCharacterAnimTrans();
			}
		}

		public void ApplyNodeCharacterLightTemplates()
		{
			if (!(fromNode is DialogueNode { characterSlots: not null } dialogueNode))
			{
				return;
			}
			foreach (CutsceneGroup group in groups)
			{
				if (group is DialogueActorGroup dialogueActorGroup)
				{
					((Cutscene)(this)).ApplyNodeCharacterLightTemplate((DialogueNode)(dialogueNode), (DialogueActorGroup)(dialogueActorGroup));
				}
			}
		}

		public void ApplyNodeCharacterLightTemplate(DialogueActorGroup dialogueActorGroup)
		{
			if (fromNode is DialogueNode { characterSlots: not null } dialogueNode)
			{
				((Cutscene)(this)).ApplyNodeCharacterLightTemplate((DialogueNode)(dialogueNode), (DialogueActorGroup)(dialogueActorGroup));
			}
		}

		private void ApplyNodeCharacterLightTemplate(DialogueNode node, DialogueActorGroup dialogueActorGroup)
		{
			GameObject gameObject = ((CutsceneGroup)(dialogueActorGroup)).actor;
			if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) || (UnityEngine.Object)(((GameObject)(gameObject)).GetComponent<Cutscene>()) != (UnityEngine.Object)(null))
			{
				return;
			}
			CharMaterialController charMaterialController = CharMaterialController.FindBodyController((GameObject)(gameObject));
			if ((UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null))
			{
				return;
			}
			int num = ((DialogueNode)(node)).GetSlotLightTemplateID((dialogueActorGroup.SlotID));
			if (num > 0)
			{
				CharacterLightData characterLightData = ChangeCharLightTemplateClip.ResolveLightData((num));
				if ((UnityEngine.Object)(characterLightData) != (UnityEngine.Object)(null))
				{
					((CharMaterialController)(charMaterialController)).SetCutsceneLightLayer((int.MinValue), (CharacterLightData)(characterLightData));
					return;
				}
				TraceRt.ViewEnter((532331003));
				string text = ((Node)(node)).name;
				TraceRt.ViewExit();
				Log.LogWarning((string)("[Story] 节点角色光照模板无效 node={0} slot={1} templateID={2}"), (string)(text), (dialogueActorGroup.SlotID), (num));
			}
			((CharMaterialController)(charMaterialController)).ClearCutsceneLightLayer((int.MinValue));
		}

		public void OnCutsceneStoppedFunc()
		{
			if (((Cutscene)(this)).CheckIsCompiling())
			{
				return;
			}
			foreach (CutsceneGroup group in groups)
			{
				foreach (CutsceneTrack item in ((CutsceneGroup)(group)).tracks)
				{
					foreach (ActionClip item2 in ((CutsceneTrack)(item)).clips)
					{
						((Slate.ActionClip)(item2)).OnCutsceneStopped();
					}
				}
			}
			Log.LogInfo((string)("OnCutsceneStoppedFunc {0}"), (string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name));
			if (((Cutscene)(this)).IsDialogueCutscene())
			{
				if (((Cutscene)(this)).UsesStoryFlowSequencerRuntime())
				{
					((Cutscene)(this)).StopStoryFlowDialogueActors();
				}
				else
				{
					((CutsceneGroup)(((Cutscene)(this)).directorGroup)).FindTrack<CCameraTransTrack>();
				}
			}
			StoryFlowDialogueBootstrap.EndCutscenePerformance((this));
		}

		public void OnKeepLastFrame()
		{
			for (int i = 0; i < ((Cutscene)(this)).directables.Count; i++)
			{
				if (((Cutscene)(this)).directables[i] is IKeepLastFrameHandler keepLastFrameHandler)
				{
					try
					{
						((IKeepLastFrameHandler)(keepLastFrameHandler)).OnKeepLastFrame();
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogException((Exception)(ex), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					}
				}
			}
		}

		public void OnPreDisabled()
		{
			for (int i = 0; i < ((Cutscene)(this)).directables.Count; i++)
			{
				try
				{
					((Slate.IDirectable)(((Cutscene)(this)).directables[i])).RootPreDisabled();
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogException((Exception)(ex), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
				}
			}
		}

		public void SeekTo(float targetTime)
		{
			if (!Application.isPlaying || !CutsceneResourceScope.DeferSeekUntilReady((Cutscene)(this), (targetTime)))
			{
				StoryFlowTransitionIntentCenter.NotifyRuntimeTimelineJump((this));
				StoryFlowLoopAreaJumpExemption.MarkJumpFrame((Slate.IDirector)(this), (targetTime));
				((Cutscene)(this)).currentTime = (targetTime);
			}
		}

		[AsyncStateMachine(typeof(<PlayAsync>d__281))]
		public unsafe ETTask<bool> PlayAsync(float startTime, Action<StopMode> callback)
		{
			<PlayAsync>d__281 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.startTime = startTime;
			obj.callback = callback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(Cutscene.<PlayAsync>d__281*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ResumeAndSeekAsync>d__282))]
		public unsafe ETTask ResumeAndSeekAsync(float targetTime)
		{
			<ResumeAndSeekAsync>d__282 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.targetTime = targetTime;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(Cutscene.<ResumeAndSeekAsync>d__282*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SeekToAsync>d__283))]
		public unsafe ETTask SeekToAsync(float targetTime)
		{
			<SeekToAsync>d__283 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.targetTime = targetTime;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(Cutscene.<SeekToAsync>d__283*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool CheckIsCompiling()
		{
			return false;
		}

		public void RecycleRefObjects()
		{
			if ((UnityEngine.Object)(StoryScene) != (UnityEngine.Object)(null))
			{
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(StoryScene));
				StoryScene = null;
			}
			foreach (GameObject additiveScene in AdditiveScenes)
			{
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(additiveScene));
			}
			AdditiveScenes.Clear();
			foreach (CutsceneGroup group in groups)
			{
				DialogueActorGroup dialogueActorGroup = group as DialogueActorGroup;
				if ((UnityEngine.Object)(dialogueActorGroup) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((CutsceneGroup)(dialogueActorGroup)).actor) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((CutsceneGroup)(dialogueActorGroup)).actor) != (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject))
				{
					if (Application.isPlaying)
					{
						DialogueUtil.ReturnObjectToPool((dialogueActorGroup.CharacterID), (GameObject)(((CutsceneGroup)(dialogueActorGroup)).actor), ((1)) != 0);
					}
					else
					{
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((CutsceneGroup)(dialogueActorGroup)).actor));
					}
					((CutsceneGroup)(dialogueActorGroup)).actor = (GameObject)(null);
				}
			}
		}

		public void SetBodyType(int pCharacterId, EBodyType pBodyType)
		{
			foreach (CutsceneTrack item in ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).tracks)
			{
				foreach (ActionClip item2 in ((CutsceneTrack)(item)).clips)
				{
					if (item2 is SubCutscene subCutscene)
					{
						Cutscene cutscene = ((SubCutscene)(subCutscene)).SubCutsceneInst;
						if ((object)cutscene != null)
						{
							((Cutscene)(cutscene)).SetBodyType((pCharacterId), (EBodyType)((int)pBodyType));
						}
					}
				}
			}
			foreach (CutsceneGroup group in groups)
			{
				if (group is DirectorGroup)
				{
					continue;
				}
				if (group is CharacterActorGroup characterActorGroup)
				{
					if (characterActorGroup.BodyType == pBodyType && pCharacterId != 0)
					{
						characterActorGroup.CharacterID = pCharacterId;
					}
					if (characterActorGroup.HasOverrideBodyType)
					{
						((CutsceneGroup)(group)).isActive = (((characterActorGroup.OverrideBodyType == EBodyType.None || characterActorGroup.OverrideBodyType == pBodyType) ? ((byte)1) : ((byte)0))) != 0;
					}
					else
					{
						((CutsceneGroup)(group)).isActive = (((characterActorGroup.BodyType == EBodyType.None || characterActorGroup.BodyType == pBodyType) ? ((byte)1) : ((byte)0))) != 0;
					}
				}
				else if (group is ActorGroup { HasOverrideBodyType: not false } actorGroup)
				{
					((CutsceneGroup)(group)).isActive = (((actorGroup.OverrideBodyType == EBodyType.None || actorGroup.OverrideBodyType == pBodyType) ? ((byte)1) : ((byte)0))) != 0;
				}
				else if (string.IsNullOrEmpty(((CutsceneGroup)(group)).name))
				{
					((CutsceneGroup)(group)).isActive = ((0)) != 0;
				}
				else if (((CutsceneGroup)(group)).name.EndsWith("Default") || ((CutsceneGroup)(group)).name.EndsWith(pBodyType.ToString()))
				{
					((CutsceneGroup)(group)).isActive = ((1)) != 0;
				}
				else
				{
					((CutsceneGroup)(group)).isActive = ((0)) != 0;
				}
			}
		}

		public bool IsDialogueCutscene()
		{
			foreach (CutsceneGroup group in groups)
			{
				if (group is DialogueActorGroup)
				{
					return true;
				}
			}
			if (StoryCutsceneType != EStoryCutsceneType.Movie)
			{
				return ((Cutscene)(this)).HasActiveCameraTransTrackWithClips();
			}
			return false;
		}

		public bool HasActiveCameraTransTrackWithClips()
		{
			if ((UnityEngine.Object)(((Cutscene)(this)).directorGroup) == (UnityEngine.Object)(null) || !((CutsceneGroup)(((Cutscene)(this)).directorGroup)).isActive)
			{
				return false;
			}
			CCameraTransTrack cCameraTransTrack = ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).FindTrack<CCameraTransTrack>();
			if ((UnityEngine.Object)(cCameraTransTrack) != (UnityEngine.Object)(null) && ((CutsceneTrack)(cCameraTransTrack)).isTrackActive)
			{
				return ((CutsceneTrack)(cCameraTransTrack)).clips.Count > 0;
			}
			return false;
		}

		private bool IsSingleCultivationBubbleTakeover(StorySceneManager manager, List<ActorSlotSignUpInfo> actors)
		{
			if (actors.Count != 1 || actors[0].isSignBoard || !(fromNode is DialogueNode))
			{
				return false;
			}
			Graph graph = sourceGraph;
			Story story = ((graph != null) ? ((Graph)(graph)).Agent<Story>() : null);
			if (story == null || ((Entity)(story)).IsDisposed || ((Story)(story)).IsDisposing || ((Story)(story)).IsReviewing)
			{
				return false;
			}
			if ((((Story)(story)).SystemType != ESystemType.Unknown || ((Story)(story)).LogicID != 0) && ((Story)(story)).SystemType != ESystemType.Cultivate)
			{
				return false;
			}
			StoryComponent storyComponent = ((Entity)(story)).GetParent<StoryComponent>();
			int num = storyComponent?.TakenOverCharacterPosition ?? (-1);
			if (num < 0 || num >= manager.actorSlots.Count || actors[0].slotIndex != num)
			{
				return false;
			}
			ActorSlotInfo actorSlotInfo = manager.actorSlots[num];
			if ((UnityEngine.Object)(actorSlotInfo?.actor) == (UnityEngine.Object)(null) || (UnityEngine.Object)(actorSlotInfo.actor) != (UnityEngine.Object)(actors[0].go) || actorSlotInfo.characterID != actors[0].CharacterID)
			{
				return false;
			}
			bool flag = false;
			foreach (CutsceneGroup group in groups)
			{
				if (group is DialogueActorGroup dialogueActorGroup)
				{
					if (flag || !dialogueActorGroup.UseCultivationPosition || dialogueActorGroup.CultivationPosition != num)
					{
						return false;
					}
					flag = true;
				}
			}
			int num2 = ((TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).StandbyStoryID;
			if (num2 <= 0 || ((Story)(story)).LogicID == num2)
			{
				return false;
			}
			foreach (Story story2 in storyComponent.StoryList)
			{
				if (story2 != null && !((Entity)(story2)).IsDisposed && !((Story)(story2)).IsDisposing && ((Story)(story2)).LogicID == num2)
				{
					return true;
				}
			}
			return false;
		}

		public List<ActorSlotSignUpInfo> GetDialogueActorSlots()
		{
			List<ActorSlotSignUpInfo> list = new List<ActorSlotSignUpInfo>();
			foreach (CutsceneGroup group in groups)
			{
				if (group is DialogueActorGroup { SlotID: >0 } dialogueActorGroup && !(UnityEngine.Object)(((CutsceneGroup)(dialogueActorGroup)).actor) == (UnityEngine.Object)(null) && !(UnityEngine.Object)(((GameObject)(((CutsceneGroup)(dialogueActorGroup)).actor)).GetComponent<Cutscene>()) != (UnityEngine.Object)(null))
				{
					int num = dialogueActorGroup.SlotID;
					if (dialogueActorGroup.UseCultivationPosition)
					{
						num = dialogueActorGroup.CultivationPosition + 1;
					}
					num = ((num >= 5) ? (num - 9) : (num - 1));
					list.Add(new ActorSlotSignUpInfo
					{
						go = ((CutsceneGroup)(dialogueActorGroup)).actor,
						CharacterID = dialogueActorGroup.CharacterID,
						slotIndex = num,
						isSignBoard = (dialogueActorGroup.ShowSignBoardCharId > 0)
					});
				}
			}
			return list;
		}

		private unsafe void StartStoryFlowDialogueActors()
		{
			StoryFlowDialogueBootstrap.SetMainCamera((Camera)(((Cutscene)(this)).camera));
			bool flag = StoryFlowDialogueBootstrap.ReportActorStartupResetState((this));
			GameObject gameObject = default;
			int num = default;
			int num2 = default;
			bool flag2 = default;
			foreach (CutsceneGroup group in groups)
			{
				if (group is DialogueActorGroup dialogueActorGroup && Cutscene.TryGetStoryFlowDialogueActorInfo((DialogueActorGroup)(dialogueActorGroup), out *(GameObject*)((UIntPtr)(&gameObject)), out *(int*)((UIntPtr)(&num)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag2))))
				{
					StoryFlowDialogueBootstrap.BeginActorPerformance((GameObject)(gameObject), (num), (num2), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (this), ((flag ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		private unsafe void StopStoryFlowDialogueActors()
		{
			GameObject gameObject = default;
			int num = default;
			int num2 = default;
			bool flag = default;
			foreach (CutsceneGroup group in groups)
			{
				if (group is DialogueActorGroup dialogueActorGroup && Cutscene.TryGetStoryFlowDialogueActorInfo((DialogueActorGroup)(dialogueActorGroup), out *(GameObject*)((UIntPtr)(&gameObject)), out *(int*)((UIntPtr)(&num)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag))))
				{
					StoryFlowDialogueBootstrap.EndActorPerformance((GameObject)(gameObject), ((flag ? ((byte)1) : ((byte)0))) != 0, (this), ((0)) != 0);
				}
			}
		}

		public bool UsesStoryFlowSequencerRuntime()
		{
			return StoryFlowDialogueActorResolver.ContainsStoryFlowSequencerTrack((IEnumerable<CutsceneGroup>)(groups));
		}

		private unsafe static bool TryGetStoryFlowDialogueActorInfo(DialogueActorGroup dialogueActorGroup, out GameObject actor, out int characterId, out int slotId, out bool isSignBoard)
		{
			actor = null;
			characterId = 0;
			slotId = 0;
			isSignBoard = false;
			StoryFlowDialogueActorResolver.ActorInfo actorInfo = default;
			if (!StoryFlowDialogueActorResolver.TryResolveActorInfo((DialogueActorGroup)(dialogueActorGroup), ((1)) != 0, out *(StoryFlowDialogueActorResolver.ActorInfo*)((UIntPtr)(&actorInfo))))
			{
				return false;
			}
			actor = actorInfo.actor;
			characterId = actorInfo.characterId;
			slotId = actorInfo.slotId;
			isSignBoard = actorInfo.isSignBoard;
			return true;
		}

		public int GetStationTemplateID()
		{
			foreach (CutsceneTrack item in ((CutsceneGroup)(((Cutscene)(this)).directorGroup)).tracks)
			{
				if (item is CCameraTransTrack cCameraTransTrack)
				{
					return CamTemplateGroupUtility.ResolveGroupID((cCameraTransTrack.CamTemplateID));
				}
			}
			return -1;
		}

		public void AddRuntimeActorCache(int pCharacterId, GameObject pActor, int sharedIndex = 0)
		{
			if (!RuntimeCharacterCache.TryGetValue(sharedIndex, out var value))
			{
				value = new Dictionary<int, GameObject>();
				RuntimeCharacterCache[sharedIndex] = value;
			}
			if (!value.ContainsKey(pCharacterId))
			{
				value.Add(pCharacterId, pActor);
				if (!RuntimeCharacterCacheUseTime.TryGetValue(sharedIndex, out var value2))
				{
					value2 = new Dictionary<int, int>();
					RuntimeCharacterCacheUseTime[sharedIndex] = value2;
				}
				value2.Add(pCharacterId, 1);
			}
		}

		public bool TryGetRuntimeActorCache(int pCharacterId, out GameObject actor, int sharedIndex = 0, bool autoActive = false)
		{
			actor = null;
			if (RuntimeCharacterCache.TryGetValue(sharedIndex, out var value) && value.TryGetValue(pCharacterId, out actor))
			{
				if ((UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
				{
					if (RuntimeCharacterCacheUseTime.TryGetValue(sharedIndex, out var value2) && value2.ContainsKey(pCharacterId))
					{
						value2[pCharacterId]++;
					}
					else
					{
						if (value2 == null)
						{
							value2 = new Dictionary<int, int>();
							RuntimeCharacterCacheUseTime[sharedIndex] = value2;
						}
						value2[pCharacterId] = 1;
					}
					return true;
				}
				value.Remove(pCharacterId);
				if (RuntimeCharacterCacheUseTime.TryGetValue(sharedIndex, out var value3))
				{
					value3.Remove(pCharacterId);
				}
			}
			if (Application.isPlaying)
			{
				if (!((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).DataMap.TryGetValue(pCharacterId, out var value4))
				{
					return false;
				}
				actor = GameObjectPoolHelper.GetObjectFromPool((string)(((CUnit)(value4)).Prefab), ((autoActive ? ((byte)1) : ((byte)0))) != 0, (1));
				((UnityEngine.Object)(actor)).hideFlags = (HideFlags)(52);
				if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
				{
					return false;
				}
				CharacterMainManager characterMainManager = GameObjectExt.GetOrAddComponent<CharacterMainManager>((GameObject)(actor));
				if ((UnityEngine.Object)(characterMainManager) != (UnityEngine.Object)(null))
				{
					((CharacterMainManager)(characterMainManager)).Initialize((pCharacterId));
				}
				((Cutscene)(this)).AddRuntimeActorCache((pCharacterId), (GameObject)(actor), (sharedIndex));
				return true;
			}
			return false;
		}

		public unsafe void ReleaseRuntimeActorCache(int pCharacterId, bool force = false, bool autoInactive = true, int sharedIndex = 0)
		{
			if (!RuntimeCharacterCacheUseTime.TryGetValue(sharedIndex, out var value) || !value.ContainsKey(pCharacterId))
			{
				return;
			}
			value[pCharacterId]--;
			if (!((value[pCharacterId] <= 0) | force))
			{
				return;
			}
			if (RuntimeCharacterCache.TryGetValue(sharedIndex, out var value2) && value2.TryGetValue(pCharacterId, out var value3))
			{
				if ((UnityEngine.Object)(value3) != (UnityEngine.Object)(null))
				{
					if (Application.isPlaying)
					{
						MagClothHandler magClothHandler = default;
						if (((GameObject)(value3)).TryGetComponent(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
						{
							((MagClothHandler)(magClothHandler)).ResetForPoolReturn();
						}
						GameObjectPoolHelper.ReturnObjectToPool((GameObject)(value3), ((autoInactive ? ((byte)1) : ((byte)0))) != 0);
					}
					else if (Application.isPlaying)
					{
						UnityEngine.Object.Destroy((UnityEngine.Object)(value3));
					}
					else
					{
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(value3));
					}
				}
				value2.Remove(pCharacterId);
			}
			value.Remove(pCharacterId);
		}

		public CutsceneResourceManifest GetResourceManifest(List<string> lstRes, List<Func<ETTask>> lstTask = null)
		{
			CutsceneResourceManifest cutsceneResourceManifest = new CutsceneResourceManifest();
			HashSet<Cutscene> hashSet = new HashSet<Cutscene>();
			Cutscene.CollectResourceManifest((Cutscene)(this), (List<string>)(lstRes), (List<Func<ETTask>>)(lstTask), (CutsceneResourceManifest)(cutsceneResourceManifest), (HashSet<Cutscene>)(hashSet), (0f), (1f), (0f), (((Cutscene)(this)).length));
			return cutsceneResourceManifest;
		}

		public void GetManifestConfigDependencies(List<string> configs)
		{
			if (configs != null)
			{
				Cutscene.CollectManifestConfigDependencies((Cutscene)(this), (List<string>)(configs), (HashSet<Cutscene>)(new HashSet<Cutscene>()));
			}
		}

		public void CollectPooledCharacterIds(HashSet<int> output)
		{
			Cutscene.CollectPooledCharacterIds((Cutscene)(this), (HashSet<int>)(output), (HashSet<Cutscene>)(new HashSet<Cutscene>()));
		}

		private static void CollectPooledCharacterIds(Cutscene source, HashSet<int> output, HashSet<Cutscene> visited)
		{
			if ((UnityEngine.Object)(source) == (UnityEngine.Object)(null) || source.groups == null || !((HashSet<Cutscene>)(visited)).Add((Cutscene)(source)))
			{
				return;
			}
			foreach (CutsceneGroup group in source.groups)
			{
				if ((UnityEngine.Object)(group) == (UnityEngine.Object)(null) || !((CutsceneGroup)(group)).isActive)
				{
					continue;
				}
				if (group is CharacterActorGroup characterActorGroup && !((CharacterActorGroup)(characterActorGroup)).IsSceneProp)
				{
					((HashSet<int>)(output)).Add((characterActorGroup.CharacterID));
				}
				if (((CutsceneGroup)(group)).tracks == null)
				{
					continue;
				}
				foreach (CutsceneTrack item in ((CutsceneGroup)(group)).tracks)
				{
					if ((UnityEngine.Object)(item) == (UnityEngine.Object)(null) || !((CutsceneTrack)(item)).isTrackActive || ((CutsceneTrack)(item)).clips == null)
					{
						continue;
					}
					foreach (ActionClip item2 in ((CutsceneTrack)(item)).clips)
					{
						if (item2 is SubCutscene subCutscene && ((Behaviour)(subCutscene)).enabled)
						{
							Cutscene.CollectPooledCharacterIds((Cutscene)(subCutscene.subCutscene), (HashSet<int>)(output), (HashSet<Cutscene>)(visited));
						}
					}
				}
			}
		}

		private static void CollectManifestConfigDependencies(Cutscene source, List<string> configs, HashSet<Cutscene> recursionStack)
		{
			if ((UnityEngine.Object)(source) == (UnityEngine.Object)(null) || !((HashSet<Cutscene>)(recursionStack)).Add((Cutscene)(source)))
			{
				return;
			}
			try
			{
				if (source.groups == null)
				{
					return;
				}
				foreach (CutsceneGroup group in source.groups)
				{
					if ((UnityEngine.Object)(group) == (UnityEngine.Object)(null) || !((CutsceneGroup)(group)).isActive || ((CutsceneGroup)(group)).tracks == null)
					{
						continue;
					}
					foreach (CutsceneTrack item in ((CutsceneGroup)(group)).tracks)
					{
						if ((UnityEngine.Object)(item) == (UnityEngine.Object)(null) || !((CutsceneTrack)(item)).isTrackActive || ((CutsceneTrack)(item)).clips == null)
						{
							continue;
						}
						foreach (ActionClip item2 in ((CutsceneTrack)(item)).clips)
						{
							if ((UnityEngine.Object)(item2) == (UnityEngine.Object)(null) || !((Behaviour)(item2)).enabled)
							{
								continue;
							}
							if (item2 is CutsceneEffectClip cutsceneEffectClip)
							{
								string text = PathUtil.GetCutsceneEffectJSONPath((string)(((CutsceneEffectClip)(cutsceneEffectClip)).dataPath));
								if (!string.IsNullOrEmpty(((CutsceneEffectClip)(cutsceneEffectClip)).dataPath) && !string.IsNullOrEmpty(text) && !configs.Contains(text))
								{
									configs.Add(text);
								}
							}
							if (item2 is SubCutscene subCutscene)
							{
								Cutscene.CollectManifestConfigDependencies((Cutscene)(subCutscene.subCutscene), (List<string>)(configs), (HashSet<Cutscene>)(recursionStack));
							}
						}
					}
				}
			}
			finally
			{
				((HashSet<Cutscene>)(recursionStack)).Remove((Cutscene)(source));
			}
		}

		private static void CollectResourceManifest(Cutscene source, List<string> lstRes, List<Func<ETTask>> lstTask, CutsceneResourceManifest manifest, HashSet<Cutscene> recursionStack, float baseTime, float timeScale, float activationTime, float deactivationTime)
		{
			if ((UnityEngine.Object)(source) == (UnityEngine.Object)(null) || !((HashSet<Cutscene>)(recursionStack)).Add((Cutscene)(source)))
			{
				return;
			}
			StationTemplateManager.EnsureConfigDelegates();
			((Cutscene)(source)).CaptureCultivationData();
			try
			{
				float num = Mathf.Max((0.0001f), (Mathf.Abs((timeScale))));
				int num2 = ((Cutscene)(source)).GetStationTemplateID();
				if (num2 > 0 && ((Cutscene)(source)).HasActiveCameraTransTrackWithClips())
				{
					string text = StoryFlowConfigManager.GetStationTemplateFileNameByID((num2));
					Cutscene.AddResourceDependency((List<string>)(lstRes), (CutsceneResourceManifest)(manifest), (string)(text), (activationTime), (deactivationTime), (((activationTime <= 0f) ? ((byte)1) : ((byte)0))) != 0);
				}
				if (source.groups == null)
				{
					return;
				}
				foreach (CutsceneGroup group in source.groups)
				{
					if ((UnityEngine.Object)(group) == (UnityEngine.Object)(null) || !((CutsceneGroup)(group)).isActive)
					{
						continue;
					}
					if (group is ICutscenePreload cutscenePreload)
					{
						Cutscene.CollectPreloadDependencies((ICutscenePreload)(cutscenePreload), (List<string>)(lstRes), (CutsceneResourceManifest)(manifest), (activationTime), (deactivationTime), (((activationTime <= 0f) ? ((byte)1) : ((byte)0))) != 0);
					}
					if (group is CharacterActorGroup characterActorGroup && !((CharacterActorGroup)(characterActorGroup)).IsSceneProp && CutsceneResourceManifest.GetSegmentIndex((activationTime)) == 0)
					{
						((CutsceneResourceManifest)(manifest)).AddPooledCharacterId((characterActorGroup.CharacterID));
					}
					if (((CutsceneGroup)(group)).tracks == null)
					{
						continue;
					}
					foreach (CutsceneTrack item in ((CutsceneGroup)(group)).tracks)
					{
						if ((UnityEngine.Object)(item) == (UnityEngine.Object)(null) || !((CutsceneTrack)(item)).isTrackActive || ((CutsceneTrack)(item)).clips == null)
						{
							continue;
						}
						foreach (ActionClip item2 in ((CutsceneTrack)(item)).clips)
						{
							if (!(UnityEngine.Object)(item2) == (UnityEngine.Object)(null) && ((Behaviour)(item2)).enabled)
							{
								float num3 = baseTime + ((Slate.ActionClip)(item2)).startTime / num;
								if (Mathf.Approximately((((Slate.ActionClip)(item2)).startTime), (0f)))
								{
									num3 = Mathf.Min((num3), (activationTime));
								}
								num3 = Mathf.Max((0f), (num3));
								float num4 = ((item2 is ICutscenePreloadLength cutscenePreloadLength) ? ((ICutscenePreloadLength)(cutscenePreloadLength)).PreloadLength : ((Slate.ActionClip)(item2)).length);
								float num5 = ((num4 > 0f) ? Mathf.Max((num3), (baseTime + (((Slate.ActionClip)(item2)).startTime + num4) / num)) : Mathf.Max((num3), (deactivationTime)));
								if (item2 is CutsceneEffectClip cutsceneEffectClip)
								{
									List<string> list = new List<string>();
									((CutsceneEffectClip)(cutsceneEffectClip)).CollectTimedDependencies((List<string>)(list), (CutsceneResourceManifest)(manifest), (num3), (num5), (num));
									Cutscene.AppendUnique((List<string>)(lstRes), (List<string>)(list));
								}
								else if (item2 is ICutscenePreload cutscenePreload2)
								{
									Cutscene.CollectPreloadDependencies((ICutscenePreload)(cutscenePreload2), (List<string>)(lstRes), (CutsceneResourceManifest)(manifest), (num3), (num5), ((0)) != 0);
								}
								if (lstTask != null && item2 is IStoryAwakePreload storyAwakePreload && ((IStoryAwakePreload)(storyAwakePreload)).NeedStoryAwakePreLoad)
								{
									lstTask.Add(storyAwakePreload.StoryAwakePreLoad);
								}
								if (item2 is SubCutscene subCutscene && (UnityEngine.Object)(subCutscene.subCutscene) != (UnityEngine.Object)(null))
								{
									float num6 = num3 + subCutscene.subCutsceneTimeOffset / num;
									float num7 = num * Mathf.Max((0.0001f), (Mathf.Abs((((Cutscene)(subCutscene.subCutscene)).playbackSpeed))));
									Cutscene.CollectResourceManifest((Cutscene)(subCutscene.subCutscene), (List<string>)(lstRes), (List<Func<ETTask>>)(lstTask), (CutsceneResourceManifest)(manifest), (HashSet<Cutscene>)(recursionStack), (num6), (num7), (num3), (num5));
								}
							}
						}
					}
				}
			}
			finally
			{
				((HashSet<Cutscene>)(recursionStack)).Remove((Cutscene)(source));
			}
		}

		private static void CollectPreloadDependencies(ICutscenePreload preload, List<string> lstRes, CutsceneResourceManifest manifest, float startTime, float endTime, bool baseline)
		{
			List<string> list = new List<string>();
			((ICutscenePreload)(preload)).GetDependencies((List<string>)(list));
			Cutscene.AppendUnique((List<string>)(lstRes), (List<string>)(list));
			if (baseline)
			{
				((CutsceneResourceManifest)(manifest)).AddBaseline((IList<string>)(list));
			}
			else
			{
				((CutsceneResourceManifest)(manifest)).AddRange((startTime), (endTime), (IList<string>)(list));
			}
		}

		private static void AddResourceDependency(List<string> lstRes, CutsceneResourceManifest manifest, string path, float startTime, float endTime, bool baseline)
		{
			if (!string.IsNullOrEmpty(path))
			{
				if (!lstRes.Contains(path))
				{
					lstRes.Add(path);
				}
				if (baseline)
				{
					((CutsceneResourceManifest)(manifest)).AddBaselineResource((string)(path));
				}
				else
				{
					((CutsceneResourceManifest)(manifest)).AddResourceRange((startTime), (endTime), (string)(path));
				}
			}
		}

		private static void AppendUnique(List<string> target, List<string> source)
		{
			if (target == null || source == null)
			{
				return;
			}
			for (int i = 0; i < source.Count; i++)
			{
				string text = source[i];
				if (!string.IsNullOrEmpty(text) && !target.Contains(text))
				{
					target.Add(text);
				}
			}
		}

		public void GetDependencies(List<string> lstRes, List<Func<ETTask>> lstTask = null)
		{
			StationTemplateManager.EnsureConfigDelegates();
			((Cutscene)(this)).CaptureCultivationData();
			int num = ((Cutscene)(this)).GetStationTemplateID();
			if (num > 0 && ((Cutscene)(this)).HasActiveCameraTransTrackWithClips())
			{
				string text = StoryFlowConfigManager.GetStationTemplateFileNameByID((num));
				if (!string.IsNullOrEmpty(text) && !lstRes.Contains(text))
				{
					lstRes.Add(text);
				}
			}
			((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
			if (groups == null || groups.Count <= 0)
			{
				return;
			}
			foreach (CutsceneGroup group in groups)
			{
				if ((UnityEngine.Object)(group) == (UnityEngine.Object)(null) || !((CutsceneGroup)(group)).isActive)
				{
					continue;
				}
				if (group is ICutscenePreload cutscenePreload)
				{
					((ICutscenePreload)(cutscenePreload)).GetDependencies((List<string>)(lstRes));
				}
				if (((CutsceneGroup)(group)).tracks == null || ((CutsceneGroup)(group)).tracks.Count == 0)
				{
					continue;
				}
				foreach (CutsceneTrack item in ((CutsceneGroup)(group)).tracks)
				{
					if ((UnityEngine.Object)(item) == (UnityEngine.Object)(null) || !((CutsceneTrack)(item)).isTrackActive || ((CutsceneTrack)(item)).clips == null || ((CutsceneTrack)(item)).clips.Count == 0)
					{
						continue;
					}
					foreach (ActionClip item2 in ((CutsceneTrack)(item)).clips)
					{
						if (!(UnityEngine.Object)(item2) == (UnityEngine.Object)(null) && ((Behaviour)(item2)).enabled)
						{
							if (item2 is ICutscenePreload cutscenePreload2)
							{
								((ICutscenePreload)(cutscenePreload2)).GetDependencies((List<string>)(lstRes));
							}
							if (lstTask != null && item2 is IStoryAwakePreload storyAwakePreload && ((IStoryAwakePreload)(storyAwakePreload)).NeedStoryAwakePreLoad)
							{
								lstTask.Add(storyAwakePreload.StoryAwakePreLoad);
							}
							if (item2 is SubCutscene subCutscene)
							{
								((Cutscene)(this)).GetSubCutsceneDependencies((Cutscene)(subCutscene.subCutscene), (List<string>)(lstRes), (List<Func<ETTask>>)(lstTask));
							}
						}
					}
				}
			}
		}

		public void GetSubCutsceneDependencies(Cutscene subCutscene, List<string> lstRes, List<Func<ETTask>> lstTask = null)
		{
			if ((UnityEngine.Object)(subCutscene) == (UnityEngine.Object)(null))
			{
				return;
			}
			((Cutscene)(subCutscene)).CaptureCultivationData();
			if (subCutscene.groups == null || subCutscene.groups.Count <= 0)
			{
				return;
			}
			foreach (CutsceneGroup group in subCutscene.groups)
			{
				if ((UnityEngine.Object)(group) == (UnityEngine.Object)(null) || ((CutsceneGroup)(group)).tracks == null || ((CutsceneGroup)(group)).tracks.Count == 0)
				{
					continue;
				}
				if (group is ICutscenePreload cutscenePreload)
				{
					((ICutscenePreload)(cutscenePreload)).GetDependencies((List<string>)(lstRes));
				}
				foreach (CutsceneTrack item in ((CutsceneGroup)(group)).tracks)
				{
					if ((UnityEngine.Object)(item) == (UnityEngine.Object)(null) || ((CutsceneTrack)(item)).clips == null || ((CutsceneTrack)(item)).clips.Count == 0)
					{
						continue;
					}
					foreach (ActionClip item2 in ((CutsceneTrack)(item)).clips)
					{
						if (!(UnityEngine.Object)(item2) == (UnityEngine.Object)(null))
						{
							if (item2 is ICutscenePreload cutscenePreload2)
							{
								((ICutscenePreload)(cutscenePreload2)).GetDependencies((List<string>)(lstRes));
							}
							if (lstTask != null && item2 is IStoryAwakePreload storyAwakePreload && ((IStoryAwakePreload)(storyAwakePreload)).NeedStoryAwakePreLoad)
							{
								lstTask.Add(storyAwakePreload.StoryAwakePreLoad);
							}
						}
					}
				}
			}
		}

		public virtual void GetExtraResources(List<Func<ETTask>> lstTask)
		{
			if (groups == null || groups.Count <= 0)
			{
				return;
			}
			foreach (CutsceneGroup group in groups)
			{
				if ((UnityEngine.Object)(group) == (UnityEngine.Object)(null) || !((CutsceneGroup)(group)).isActive || ((CutsceneGroup)(group)).tracks == null || ((CutsceneGroup)(group)).tracks.Count == 0)
				{
					continue;
				}
				foreach (CutsceneTrack item in ((CutsceneGroup)(group)).tracks)
				{
					if ((UnityEngine.Object)(item) == (UnityEngine.Object)(null) || !((CutsceneTrack)(item)).isTrackActive || ((CutsceneTrack)(item)).clips == null || ((CutsceneTrack)(item)).clips.Count == 0)
					{
						continue;
					}
					foreach (ActionClip item2 in ((CutsceneTrack)(item)).clips)
					{
						if (!(UnityEngine.Object)(item2) == (UnityEngine.Object)(null) && ((Behaviour)(item2)).enabled && item2 is IStoryAwakePreload storyAwakePreload && ((IStoryAwakePreload)(storyAwakePreload)).NeedStoryAwakePreLoad)
						{
							lstTask.Add(storyAwakePreload.StoryAwakePreLoad);
						}
					}
				}
			}
		}

		public void AddPausePoint(float time, float clampOffset, Func<bool> onReach)
		{
			if (!(time <= 0f))
			{
				if (time > ((Cutscene)(this)).length)
				{
					time = ((Cutscene)(this)).length;
				}
				_pausePoints.Add(new PausePoint
				{
					time = time,
					clampOffset = clampOffset,
					onReach = onReach
				});
			}
		}

		public void AddPausePoint(float time, float clampOffset)
		{
			((Cutscene)(this)).AddPausePoint((time), (clampOffset), (Func<bool>)(null));
		}

		public void AddPausePoint(float time, Func<bool> onReach)
		{
			((Cutscene)(this)).AddPausePoint((time), (((Cutscene)(this)).cutsceneDeltaTime), (Func<bool>)(onReach));
		}

		public void AddPausePoint(float time)
		{
			((Cutscene)(this)).AddPausePoint((time), (((Cutscene)(this)).cutsceneDeltaTime), (Func<bool>)(null));
		}

		public void RemovePausePoint(float time)
		{
			for (int i = 0; i < _pausePoints.Count; i++)
			{
				if (Mathf.Approximately((_pausePoints[i].time), (time)))
				{
					_pausePoints.RemoveAt(i);
					break;
				}
			}
		}

		public void ClearPausePoints()
		{
			_pausePoints.Clear();
		}

		private bool TryConsumePausePoint(float prevTime, float curTime)
		{
			if (((Cutscene)(this)).playingDirection != PlayingDirection.Forwards)
			{
				return false;
			}
			int count = _pausePoints.Count;
			for (int i = 0; i < count; i++)
			{
				float num = float.PositiveInfinity;
				int num2 = -1;
				for (int j = 0; j < _pausePoints.Count; j++)
				{
					float time = _pausePoints[j].time;
					if (time > prevTime && time <= curTime && time < num)
					{
						num = time;
						num2 = j;
					}
				}
				if (num2 < 0)
				{
					return false;
				}
				PausePoint pausePoint = _pausePoints[num2];
				_pausePoints.RemoveAt(num2);
				if (pausePoint.onReach == null || pausePoint.onReach())
				{
					((Cutscene)(this)).currentTime = (Mathf.Max((prevTime), (pausePoint.time - pausePoint.clampOffset)));
					return true;
				}
			}
			return false;
		}

		[IteratorStateMachine(typeof(<EnumerateGroupsIncludingSubCutscenes>d__323))]
		public IEnumerable<CutsceneGroup> EnumerateGroupsIncludingSubCutscenes()
		{
			// ILSpy could not decompile this member: Error decompiling @0600111D Slate.Cutscene.EnumerateGroupsIncludingSubCutscenes: An item with the same key has already been added. Key: 0600410A <Obfuz ProxyCall 11150_4780505$5>
			// Please report the exception below,
			// along with the assembly it came from, at https://github.com/icsharpcode/ILSpy/issues/new
			// Error decompiling @0600111D Slate.Cutscene.EnumerateGroupsIncludingSubCutscenes
			// in assembly "/home/rikka/Games/虚环/MasterData/HotfixDLLs/Game.ModelView.dll"
			//  ---> System.ArgumentException: An item with the same key has already been added. Key: 0600410A <Obfuz ProxyCall 11150_4780505$5>
			//    at System.ThrowHelper.ThrowAddingDuplicateWithKeyArgumentException[T](T key) in offset 0
			//    at System.Collections.Generic.Dictionary`2.TryInsert(TKey key, TValue value, InsertionBehavior behavior) in offset 308
			//    at System.Collections.Generic.Dictionary`2.Add(TKey key, TValue value) in offset 0
			//    at ICSharpCode.Decompiler.IL.ControlFlow.StateRangeAnalysis.AssignStateRanges(ILInstruction inst, LongSet stateRange) in StateRangeAnalysis.cs:line 209
			//    at ICSharpCode.Decompiler.IL.ControlFlow.StateRangeAnalysis.AssignStateRanges(ILInstruction inst, LongSet stateRange) in StateRangeAnalysis.cs:line 140
			//    at ICSharpCode.Decompiler.IL.ControlFlow.StateRangeAnalysis.AssignStateRanges(ILInstruction inst, LongSet stateRange) in StateRangeAnalysis.cs:line 128
			//    at ICSharpCode.Decompiler.IL.ControlFlow.StateRangeAnalysis.AssignStateRanges(ILInstruction inst, LongSet stateRange) in StateRangeAnalysis.cs:line 152
			//    at ICSharpCode.Decompiler.IL.ControlFlow.StateRangeAnalysis.AssignStateRanges(ILInstruction inst, LongSet stateRange) in StateRangeAnalysis.cs:line 140
			//    at ICSharpCode.Decompiler.IL.ControlFlow.StateRangeAnalysis.AssignStateRanges(ILInstruction inst, LongSet stateRange) in StateRangeAnalysis.cs:line 128
			//    at ICSharpCode.Decompiler.IL.ControlFlow.StateRangeAnalysis.AssignStateRanges(ILInstruction inst, LongSet stateRange) in StateRangeAnalysis.cs:line 148
			//    at ICSharpCode.Decompiler.IL.ControlFlow.StateRangeAnalysis.AssignStateRanges(ILInstruction inst, LongSet stateRange) in StateRangeAnalysis.cs:line 140
			//    at ICSharpCode.Decompiler.IL.ControlFlow.StateRangeAnalysis.AssignStateRanges(ILInstruction inst, LongSet stateRange) in StateRangeAnalysis.cs:line 128
			//    at ICSharpCode.Decompiler.IL.ControlFlow.YieldReturnDecompiler.ConstructExceptionTable() in YieldReturnDecompiler.cs:line 630
			//    at ICSharpCode.Decompiler.IL.ControlFlow.YieldReturnDecompiler.Run(ILFunction function, ILTransformContext context) in YieldReturnDecompiler.cs:line 151
			//    at ICSharpCode.Decompiler.IL.ILFunction.RunTransforms(IEnumerable`1 transforms, ILTransformContext context) in ILFunction.cs:line 421
			//    at ICSharpCode.Decompiler.CSharp.CSharpDecompiler.DecompileBody(IMethod method, EntityDeclaration entityDecl, DecompileRun decompileRun, ITypeResolveContext decompilationContext, ExtensionInfo extensionInfo) in CSharpDecompiler.cs:line 2459
			// -- continuing with outer exception (ICSharpCode.Decompiler.DecompilerException) --
			// 
		}

		public void InitActorGroupCharacter()
		{
			foreach (CutsceneGroup item in ((Cutscene)(this)).EnumerateGroupsIncludingSubCutscenes())
			{
				if (item is CharacterActorGroup characterActorGroup && ((CutsceneGroup)(item)).isActive)
				{
					GameObject gameObject = DialogueUtil.GetObjectFromPool((characterActorGroup.CharacterID), ((1)) != 0, (1), ((0)) != 0);
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						((CharacterActorGroup)(characterActorGroup)).SetLocalActor((GameObject)(gameObject), ((1)) != 0);
						((GameObject)(((CutsceneGroup)(characterActorGroup)).actor)).Active(((1)) != 0);
					}
				}
			}
		}

		public void UnInitActorGroupCharacter()
		{
			foreach (CutsceneGroup item in ((Cutscene)(this)).EnumerateGroupsIncludingSubCutscenes())
			{
				if (item is CharacterActorGroup characterActorGroup && ((CutsceneGroup)(item)).isActive)
				{
					StoryFlowDialogueBootstrap.EndCharacterActorPerformance((GameObject)(((CutsceneGroup)(characterActorGroup)).actor), (characterActorGroup), ((0)) != 0);
					DialogueUtil.ReturnObjectToPool((characterActorGroup.CharacterID), (GameObject)(((CutsceneGroup)(characterActorGroup)).actor), ((0)) != 0);
					((CutsceneGroup)(characterActorGroup)).actor = (GameObject)(null);
				}
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			((Cutscene)(this)).HandleApplicationPause(((pauseStatus ? ((byte)1) : ((byte)0))) != 0);
		}

		private void HandleApplicationPause(bool pauseStatus)
		{
			Log.LogInfo((string)("[Story][Cutscene]HandleApplicationPause"));
			if (!((Cutscene)(this)).isActive)
			{
				return;
			}
			if (pauseStatus)
			{
				if (!((Cutscene)(this)).isPaused)
				{
					Log.LogInfo((string)("[Story][Cutscene]HandleApplicationPause.Pause"));
					((Cutscene)(this)).Pause();
					PauseByApp = true;
				}
			}
			else if (PauseByApp)
			{
				Log.LogInfo((string)("[Story][Cutscene]HandleApplicationPause.Resume"));
				((Cutscene)(this)).Resume(((1)) != 0);
				PauseByApp = false;
			}
		}
	}
}
