namespace StoryFlowSequencer
{
	[DisallowMultipleComponent]
	public class StoryFlowCharacterRuntimeComponent : StoryFlowRuntimeBehaviourBase, IStoryFlowPerformanceRuntime
	{
		private StoryFlowCharacterRuntimeContext _context;

		private readonly HashSet<object> _performanceSessionOwners = new HashSet<object>();

		public bool hasAnimationGraph
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((StoryFlowCharacterRuntimeContext)(_context)).hasAnimationGraph;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((_context == null) ? 1 : 2);
				}
			}
		}

		public bool hasLookAt
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((StoryFlowCharacterRuntimeContext)(_context)).hasLookAt;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((_context == null) ? 2 : 1);
				}
			}
		}

		public bool hasFaceDetail
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((StoryFlowCharacterRuntimeContext)(_context)).hasFaceDetail;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((_context != null) ? 1 : 2);
				}
			}
		}

		public bool hasIK
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((StoryFlowCharacterRuntimeContext)(_context)).hasIK;
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((_context == null) ? 1 : 2);
				}
			}
		}

		public int activePerformanceSessionCount => ((HashSet<object>)(_performanceSessionOwners)).Count;

		public bool hasActivePerformanceSession => ((HashSet<object>)(_performanceSessionOwners)).Count > 0;

		public static StoryFlowCharacterRuntimeComponent GetOrAdd(GameObject actor)
		{
			int num = 2;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent;
			while (true)
			{
				switch (num)
				{
				case 0:
					storyFlowCharacterRuntimeComponent = ((GameObject)(actor)).GetComponent<StoryFlowCharacterRuntimeComponent>();
					if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					storyFlowCharacterRuntimeComponent = ((GameObject)(actor)).AddComponent<StoryFlowCharacterRuntimeComponent>();
					break;
				default:
					if (StoryFlowCharacterRuntimeComponent.CanAttachToActor((GameObject)(actor), (((byte)(1))) != 0))
					{
						num = 0;
						continue;
					}
					return null;
				}
				break;
			}
			return storyFlowCharacterRuntimeComponent;
		}

		public static bool CanAttachToActor(GameObject actor, bool logError)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				}
				num = ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null) ? 1 : 2);
			}
		}

		protected override void OnEnable()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!StoryFlowCharacterRuntimeComponent.CanAttachToActor((GameObject)(((UnityEngine.Component)(this)).gameObject), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)) ? 0 : 1);
					break;
				case 0:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(this));
					return;
				case 1:
					((StoryFlowRuntimeBehaviourBase)(this)).OnEnable();
					return;
				}
			}
		}

		public StoryFlowCharacterRuntimeDebugSnapshot GetDebugSnapshot()
		{
			return StoryFlowCharacterRuntimeDebugSnapshot.Create((GameObject)(((UnityEngine.Component)(this)).gameObject), ((((StoryFlowCharacterRuntimeComponent)(this)).hasAnimationGraph ? ((byte)1) : ((byte)0))) != 0, ((((StoryFlowCharacterRuntimeComponent)(this)).hasActivePerformanceSession ? ((byte)1) : ((byte)0))) != 0, (((StoryFlowCharacterRuntimeComponent)(this)).activePerformanceSessionCount), (StoryFlowCharacterRuntimeContext)(_context));
		}

		public StoryFlowTransformRuntimeDebugSnapshot GetTransformDebugSnapshot()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return default;
				case 1:
					return ((StoryFlowCharacterRuntimeContext)(_context)).GetTransformDebugSnapshot();
				}
				num = ((_context == null) ? 0 : 1);
			}
		}

		public StoryFlowPlacementMotionWarpDebugSnapshot GetPlacementMotionWarpDebugSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return default;
				case 0:
					return ((StoryFlowCharacterRuntimeContext)(_context)).GetPlacementMotionWarpDebugSnapshot();
				}
				num = ((_context == null) ? 2 : 0);
			}
		}

		public StoryFlowLookAtDebugSnapshot GetLookAtDebugSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return default;
				case 0:
					return ((StoryFlowCharacterRuntimeContext)(_context)).GetLookAtDebugSnapshot();
				}
				num = ((_context == null) ? 2 : 0);
			}
		}

		public StoryFlowFaceDetailDebugSnapshot GetFaceDetailDebugSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return default;
				case 0:
					return ((StoryFlowCharacterRuntimeContext)(_context)).GetFaceDetailDebugSnapshot();
				}
				num = ((_context != null) ? 0 : 2);
			}
		}

		public unsafe bool TryGetCurrentTransformState(out StoryFlowTransformState state)
		{
						goto __obf_state_78_default;
			__obf_state_78_1:
				return (byte)(1) != 0;
			__obf_state_78_default:
				if (_context != null)
				{
					goto __obf_state_78_2;
				}
				goto IL_0032;
			__obf_state_78_2:
				if (((StoryFlowCharacterRuntimeContext)(_context)).TryGetCurrentTransformState(out state))
				{
					goto __obf_state_78_1;
				}
				goto IL_0032;
			__obf_state_78_0:
				{
					state = StoryFlowTransformState.Invalid;
					return (byte)(0) != 0;
				}
			IL_0032:
				goto __obf_state_78_0;


		}

		public unsafe bool TryGetTransformContinuationState(out StoryFlowTransformContinuationState continuationState)
		{
						goto __obf_state_79_default;
			__obf_state_79_2:
				if (((StoryFlowCharacterRuntimeContext)(_context)).TryGetTransformContinuationState(out continuationState))
				{
					goto __obf_state_79_1;
				}
				goto IL_0033;
			__obf_state_79_default:
				if (_context != null)
				{
					goto __obf_state_79_2;
				}
				goto IL_0033;
			__obf_state_79_1:
				return (byte)(1) != 0;
			__obf_state_79_0:
				{
					continuationState = StoryFlowTransformContinuationState.Invalid;
					return (byte)(0) != 0;
				}
			IL_0033:
				goto __obf_state_79_0;


		}

		public void GetDebugLayerSnapshots(List<StoryFlowAnimationGraphLayerDebugSnapshot> results)
		{
			if (results == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_context != null) ? 1 : 2);
					break;
				case 2:
					results.Clear();
					return;
				case 1:
					((StoryFlowCharacterRuntimeContext)(_context)).GetDebugLayerSnapshots((List<StoryFlowAnimationGraphLayerDebugSnapshot>)(results));
					return;
				}
			}
		}

		public void GetDebugLayerTransitionEntries(List<StoryFlowAnimationLayerTransitionDebugEntry> results)
		{
			if (results == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					results.Clear();
					return;
				default:
					num = ((_context == null) ? 1 : 2);
					break;
				case 2:
					((StoryFlowCharacterRuntimeContext)(_context)).GetDebugLayerTransitionEntries((List<StoryFlowAnimationLayerTransitionDebugEntry>)(results));
					return;
				}
			}
		}

		public Animator BindActor(GameObject targetActor = null)
		{
			int num = 0;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext2 = default;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext5 = default;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			GameObject gameObject = default;
			while (true)
			{
				StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext3;
				GameObject gameObject2;
				switch (num)
				{
				case 3:
				{
					StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext4 = storyFlowCharacterRuntimeContext2;
					if (!(UnityEngine.Object)(targetActor) != (UnityEngine.Object)(null))
					{
						storyFlowCharacterRuntimeContext5 = storyFlowCharacterRuntimeContext4;
						num = 2;
					}
					else
					{
						storyFlowCharacterRuntimeContext5 = storyFlowCharacterRuntimeContext4;
						num = 4;
					}
					break;
				}
				case 4:
					storyFlowCharacterRuntimeContext3 = storyFlowCharacterRuntimeContext5;
					gameObject2 = targetActor;
					goto IL_007a;
				case 2:
					storyFlowCharacterRuntimeContext3 = storyFlowCharacterRuntimeContext5;
					gameObject2 = ((UnityEngine.Component)(this)).gameObject;
					goto IL_007a;
				default:
					storyFlowCharacterRuntimeContext2 = ((StoryFlowCharacterRuntimeComponent)(this)).EnsureContext();
					if (storyFlowCharacterRuntimeContext2 == null)
					{
						return null;
					}
					num = 3;
					break;
				case 1:
					{
						return ((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).BindActor((GameObject)(gameObject));
					}
					IL_007a:
					gameObject = gameObject2;
					storyFlowCharacterRuntimeContext = storyFlowCharacterRuntimeContext3;
					num = 1;
					break;
				}
			}
		}

		public void BeginPerformanceSession(object sessionOwner, bool resetState = false)
		{
			int num;
			if (resetState)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006f;
			IL_006f:
			num = 2;
			goto IL_0008;
			IL_0008:
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((HashSet<object>)(_performanceSessionOwners)).Add((sessionOwner));
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).RegisterOwner((sessionOwner));
					return;
				case 2:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).EnsureContext();
					if (sessionOwner != null)
					{
						goto IL_005a;
					}
					return;
				}
				break;
				IL_005a:
				num = 0;
			}
			((StoryFlowCharacterRuntimeComponent)(this)).ClearPerformanceState();
			goto IL_006f;
		}

		public void EndPerformanceSession(object sessionOwner, bool clearState = false)
		{
			int num;
			if (sessionOwner != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003d;
			IL_003d:
			if (clearState)
			{
				num = 0;
				goto IL_0008;
			}
			return;
			IL_0008:
			switch (num)
			{
			case 0:
				((StoryFlowCharacterRuntimeComponent)(this)).ClearPerformanceState();
				return;
			}
			((HashSet<object>)(_performanceSessionOwners)).Remove((sessionOwner));
			((StoryFlowCharacterRuntimeComponent)(this)).ReleaseOwner((sessionOwner));
			goto IL_003d;
		}

		public StoryFlowCharacterRuntimeContext GetOrCreateContext(object owner)
		{
			int num = 1;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).EnsureContext();
					if (storyFlowCharacterRuntimeContext == null)
					{
						return null;
					}
					break;
				case 0:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).RegisterOwner((owner));
					return storyFlowCharacterRuntimeContext;
				}
				num = 0;
			}
		}

		public void SubmitAnimation(StoryFlowAnimationSubmission submission, object owner)
		{
			int num = 1;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 0:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitAnimation((submission), (owner));
					return;
				}
				num = 0;
			}
		}

		public void SubmitMotion(StoryFlowMotionSubmission submission, object owner)
		{
			int num = 0;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitMotion((submission), (owner));
					return;
				}
				num = 1;
			}
		}

		public void SubmitPlacement(StoryFlowPlacementSubmission submission, object owner)
		{
			int num = 1;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 0:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitPlacement((submission), (owner));
					return;
				}
				num = 0;
			}
		}

		public void SubmitRootMotionStartPlacement(StoryFlowRootMotionStartPlacement claim, object owner)
		{
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
						goto __obf_state_80_default;
			__obf_state_80_default:
				if (!StoryFlowSubmissionSourceRegistry.IsSubmissionAllowed((owner)))
				{
					return;
				}
				goto __obf_state_80_2;
			__obf_state_80_2:
				storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
				if (storyFlowCharacterRuntimeContext == null)
				{
					return;
				}
				goto __obf_state_80_1;
			__obf_state_80_1:
				((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitRootMotionStartPlacement((claim), (owner));
				return;


		}

		public void ClearRootMotionStartPlacement(object owner)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_context == null)
					{
						return;
					}
					break;
				case 0:
					((StoryFlowCharacterRuntimeContext)(_context)).ClearRootMotionStartPlacement((owner));
					return;
				}
				num = 0;
			}
		}

		public void InitLookAt(StoryFlowLookAtSetting setting, Animator animator)
		{
			int num = 0;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((null));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).InitLookAt((StoryFlowLookAtSetting)(setting), (Animator)(animator));
					return;
				}
				num = 1;
			}
		}

		public void SubmitLookAt(StoryFlowLookAtSubmission submission, object owner)
		{
			int num = 0;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitLookAt((submission), (owner));
					return;
				}
				num = 1;
			}
		}

		public void InitIK()
		{
			int num = 0;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((null));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).InitIK();
					return;
				}
				num = 1;
			}
		}

		public void SubmitIK(StoryFlowIKSubmission submission, object owner)
		{
			int num = 0;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitIK((submission), (owner));
					return;
				}
				num = 1;
			}
		}

		public StoryFlowIKDebugSnapshot GetIKDebugSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return new StoryFlowIKDebugSnapshot((byte)(0) != 0, (byte)(0) != 0, 1913848805, 1913848805, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 1913848805, (StoryFlowHandIKControlType)ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, 1913848805, (StoryFlowFullBodyIKMode)ExprUtility.Multiply((-1691519837), (0)), (byte)(0) != 0, 1913848805, 1913848805, ExprUtility.Multiply((-1691519837), (0)));
				case 2:
					return ((StoryFlowCharacterRuntimeContext)(_context)).GetIKDebugSnapshot();
				}
				num = ((_context == null) ? 0 : 2);
			}
		}

		public void SubmitBlink(StoryFlowBlinkSubmission submission, object owner)
		{
			int num = 0;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitBlink((submission), (owner));
					return;
				}
				num = 1;
			}
		}

		public void SubmitClose(StoryFlowCloseSubmission submission, object owner)
		{
			int num = 0;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitClose((submission), (owner));
					return;
				}
				num = 1;
			}
		}

		public void SubmitProceduralBlink(StoryFlowProceduralBlinkSubmission submission, object owner)
		{
			int num = 0;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitProceduralBlink((submission), (owner));
					return;
				}
				num = 1;
			}
		}

		public void InitFaceDetail(Animator animator)
		{
			int num = 1;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((null));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 0:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).InitFaceDetail((Animator)(animator));
					return;
				}
				num = 0;
			}
		}

		public void SubmitFaceDetail(StoryFlowFaceDetailSubmission submission, object owner)
		{
			int num = 1;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 0:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitFaceDetail((submission), (owner));
					return;
				}
				num = 0;
			}
		}

		public void SubmitHandOverride(StoryFlowHandOverrideSubmission submission, object owner)
		{
			int num = 1;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 0:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitHandOverride((submission), (owner));
					return;
				}
				num = 0;
			}
		}

		public void SubmitHandheld(StoryFlowHandheldSubmission submission, object owner)
		{
			int num = 0;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitHandheld((submission), (owner));
					return;
				}
				num = 1;
			}
		}

		public StoryFlowHandheldDebugSnapshot GetHandheldDebugSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return default;
				case 0:
					return ((StoryFlowCharacterRuntimeContext)(_context)).GetHandheldDebugSnapshot();
				}
				num = ((_context == null) ? 2 : 0);
			}
		}

		public StoryFlowHandOverrideDebugSnapshot GetHandOverrideDebugSnapshot()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return default;
				case 0:
					return ((StoryFlowCharacterRuntimeContext)(_context)).GetHandOverrideDebugSnapshot();
				}
				num = ((_context == null) ? 2 : 0);
			}
		}

		public void SubmitProceduralMouth(StoryFlowProceduralMouthSubmission submission, object owner)
		{
			int num = 0;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowCharacterRuntimeContext = ((StoryFlowCharacterRuntimeComponent)(this)).GetOrCreateContext((owner));
					if (storyFlowCharacterRuntimeContext == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).SubmitProceduralMouth((submission), (owner));
					return;
				}
				num = 1;
			}
		}

		public StoryFlowProceduralEyesDebugSnapshot GetProceduralEyesDebugSnapshot()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return default;
				case 1:
					return ((StoryFlowProceduralEyesContext)(((StoryFlowCharacterRuntimeContext)(_context)).proceduralEyesContext)).GetProceduralEyesDebugSnapshot();
				}
				num = ((_context == null) ? 0 : 1);
			}
		}

		public StoryFlowProceduralMouthDebugSnapshot GetProceduralMouthDebugSnapshot()
		{
			int num = 0;
			StoryFlowProceduralMouthContext storyFlowProceduralMouthContext = default;
			float smoothVolume = default;
			float smoothRatioA = default;
			StoryFlowProceduralMouthTarget storyFlowProceduralMouthTarget = default;
			StoryFlowProceduralMouthVowelConfig storyFlowProceduralMouthVowelConfig = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					storyFlowProceduralMouthContext = ((StoryFlowCharacterRuntimeContext)(_context)).proceduralMouthContext;
					num = ((storyFlowProceduralMouthContext == null) ? 6 : 1);
					break;
				case 3:
					smoothVolume = ((StoryFlowProceduralMouthRuntime)(((StoryFlowProceduralMouthContext)(storyFlowProceduralMouthContext)).runtime)).debugSmoothVolume;
					smoothRatioA = ((StoryFlowProceduralMouthRuntime)(((StoryFlowProceduralMouthContext)(storyFlowProceduralMouthContext)).runtime)).debugSmoothRatioA;
					goto IL_011e;
				case 6:
					return default;
				case 4:
					return default;
				case 1:
					storyFlowProceduralMouthTarget = ((StoryFlowProceduralMouthTransition)(((StoryFlowProceduralMouthContext)(storyFlowProceduralMouthContext)).transition)).currentVisibleOutput;
					storyFlowProceduralMouthVowelConfig = ((StoryFlowProceduralMouthContext)(storyFlowProceduralMouthContext)).config;
					smoothVolume = 1913848805;
					smoothRatioA = 1913848805;
					if ((UnityEngine.Object)(((StoryFlowProceduralMouthContext)(storyFlowProceduralMouthContext)).runtime) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_011e;
				default:
					num = ((_context != null) ? 5 : 4);
					break;
				case 2:
					{
						return new StoryFlowProceduralMouthDebugSnapshot(((StoryFlowDepartmentContextBase<StoryFlowProceduralMouthSubmission, StoryFlowProceduralMouthContext.StoredMouthSubmission>)(storyFlowProceduralMouthContext)).submissionCount, ((StoryFlowProceduralMouthContext)(storyFlowProceduralMouthContext)).isAssemblyReady, storyFlowProceduralMouthTarget.dialogueId, storyFlowProceduralMouthTarget.weight, ((StoryFlowProceduralMouthContext)(storyFlowProceduralMouthContext)).GetEffectiveOverrideWeight(), storyFlowProceduralMouthVowelConfig.closeBsName, storyFlowProceduralMouthVowelConfig.closeMaxWeight, storyFlowProceduralMouthTarget.volume, ((StoryFlowProceduralMouthTransition)(((StoryFlowProceduralMouthContext)(storyFlowProceduralMouthContext)).transition)).isTransitionActive, ((StoryFlowProceduralMouthTransition)(((StoryFlowProceduralMouthContext)(storyFlowProceduralMouthContext)).transition)).transitionNormalizedTimeForDebug, smoothVolume, smoothRatioA);
					}
					IL_011e:
					num = 2;
					break;
				}
			}
		}

		public void ReleaseOwner(object owner)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_context == null)
					{
						return;
					}
					break;
				case 0:
					((StoryFlowCharacterRuntimeContext)(_context)).UnregisterOwner((owner));
					return;
				}
				num = 0;
			}
		}

		public void ClearPerformanceState()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_context == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowCharacterRuntimeContext)(_context)).Destroy();
					_context = null;
					((HashSet<object>)(_performanceSessionOwners)).Clear();
					return;
				}
				num = 1;
			}
		}

		protected override void OnStoryFlowRuntimeRefresh(StoryFlowRuntimeRefreshArgs args)
		{
			int num = 3;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext2 = default;
			StoryFlowCharacterRuntimeContext storyFlowCharacterRuntimeContext = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext2)).RefreshAnimationOutput((args));
					goto case 2;
				case 4:
				{
					StoryFlowCharacterRuntimeContext context2 = _context;
					if (context2 == null)
					{
						storyFlowCharacterRuntimeContext = context2;
						num = 0;
					}
					else
					{
						storyFlowCharacterRuntimeContext = context2;
						num = 5;
					}
					break;
				}
				case 2:
					num = 4;
					break;
				case 0:
					return;
				default:
				{
					StoryFlowCharacterRuntimeContext context = _context;
					if (context == null)
					{
						storyFlowCharacterRuntimeContext2 = context;
						num = 2;
					}
					else
					{
						storyFlowCharacterRuntimeContext2 = context;
						num = 1;
					}
					break;
				}
				case 5:
					((StoryFlowCharacterRuntimeContext)(storyFlowCharacterRuntimeContext)).ReapplyTransformOutput();
					return;
				}
			}
		}

		private StoryFlowCharacterRuntimeContext EnsureContext()
		{
						goto __obf_state_81_default;
			__obf_state_81_1:
				_context = new StoryFlowCharacterRuntimeContext(((UnityEngine.Component)(this)).gameObject);
				goto IL_001a;
			__obf_state_81_default:
				if (_context == null)
				{
					goto __obf_state_81_1;
				}
				goto IL_001a;
			__obf_state_81_2:
				{
					return _context;
				}
			IL_001a:
				goto __obf_state_81_2;


		}

		private void OnDestroy()
		{
			switch (0)
			{
			}
			StoryFlowRuntimeObjectUtility.HostDestructionScope hostDestructionScope = StoryFlowRuntimeObjectUtility.BeginHostDestruction((Transform)(((UnityEngine.Component)(this)).transform));
			try
			{
				switch (0)
				{
				}
				((StoryFlowCharacterRuntimeComponent)(this)).ClearPerformanceState();
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)hostDestructionScope/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}
	}
}
