namespace StoryFlowSequencer
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public sealed class StoryFlowCameraManager : StoryFlowSingletonManagerBase<StoryFlowCameraManager>
	{
		private const string ManagerObjectName = "StoryFlowCameraManager";

		public static Func<CinemachineBrain> externalBrainResolver;

		public static Func<Camera> externalMainCameraResolver;

		[UnityEngine.Header("全局镜头 Brain")]
		[InspectorName("全局镜头 Brain")]
		[Tooltip("StoryFlow 镜头层轨道驱动的全局 CinemachineBrain。手动指定时优先使用；为空时通过外部解析器、全局主相机、Camera.main 或场景已有 Brain 解析。")]
		public CinemachineBrain cinemachineBrain;

		[InspectorName("全局主相机")]
		[Tooltip("StoryFlow 镜头层轨道使用的全局主相机。手动指定时会优先在该相机上查找 Brain；为空时通过外部解析器或 Camera.main 兜底解析。")]
		public Camera mainCamera;

		[InspectorName("允许自动挂载 Brain")]
		[Tooltip("提交有效镜头状态时，如果已解析到全局主相机但没有 CinemachineBrain，是否自动挂载 Brain。Editor 校验和单例激活阶段不会自动挂载。")]
		public bool createBrainOnResolvedMainCamera = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private StoryFlowCameraContext _context;

		private StoryFlowCameraTransitionRuntime _transitionRuntime;

		private StoryFlowCameraShakeState _shakeState;

		public float CamShakeAmpli => ((StoryFlowCameraShakeState)(((StoryFlowCameraManager)(this)).EnsureShakeState())).CamShakeAmpli;

		public static StoryFlowCameraManager EnsureInstance()
		{
			return StoryFlowSingletonManagerBase<StoryFlowCameraManager>.EnsureManagerInstance((string)("StoryFlowCameraManager"));
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void RegisterCharacterSceneQueries()
		{
			StoryFlowCharacterSceneQueries.resolveLookAtCameraTransform = ResolveLookAtCameraTransform;
		}

		private static Transform ResolveLookAtCameraTransform()
		{
			int num = 6;
			CinemachineBrain cinemachineBrain = default;
			object obj = default;
			StoryFlowCameraManager storyFlowCameraManager = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cinemachineBrain = (CinemachineBrain)obj;
					num = ((!(UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null)) ? 3 : 4);
					break;
				default:
					storyFlowCameraManager = StoryFlowSingletonManagerBase<StoryFlowCameraManager>.current;
					if ((UnityEngine.Object)(storyFlowCameraManager) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00fb;
				case 3:
					if ((UnityEngine.Object)(Camera.main) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return null;
				case 1:
					return ((UnityEngine.Component)(Camera.main)).transform;
				case 5:
					if ((UnityEngine.Object)(storyFlowCameraManager.cinemachineBrain) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00fb;
				case 0:
					return ((UnityEngine.Component)(storyFlowCameraManager.cinemachineBrain)).transform;
				case 4:
					{
						return ((UnityEngine.Component)(cinemachineBrain)).transform;
					}
					IL_00fb:
					obj = ((externalBrainResolver == null) ? null : externalBrainResolver());
					num = 2;
					break;
				}
			}
		}

		public unsafe void SubmitCameraStates(object owner, in StoryFlowCameraSubmission submission)
		{
			((StoryFlowCameraContext)(((StoryFlowCameraManager)(this)).EnsureContext())).SubmitCameraStates((owner), in *(StoryFlowCameraSubmission*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref submission)));
		}

		public void ReleaseOwner(object owner)
		{
			((StoryFlowCameraContext)(((StoryFlowCameraManager)(this)).EnsureContext())).EnqueueOwnerRelease((owner));
		}

		public StoryFlowCameraDebugSnapshot GetDebugSnapshot()
		{
			return ((StoryFlowCameraContext)(((StoryFlowCameraManager)(this)).EnsureContext())).GetDebugSnapshot();
		}

		public void SetGlobalCameraShake(NoiseSettings noise, float ampli = 0.1f, float freq = 1f, int priority = 0)
		{
			((StoryFlowCameraShakeState)(((StoryFlowCameraManager)(this)).EnsureShakeState())).SetGlobalCameraShake((NoiseSettings)(noise), (ampli), (freq), (priority));
		}

		private StoryFlowCameraShakeState EnsureShakeState()
		{
						goto __obf_state_134_default;
			__obf_state_134_2:
				_shakeState = new StoryFlowCameraShakeState(this);
				goto IL_0030;
			__obf_state_134_default:
				if (_shakeState == null)
				{
					goto __obf_state_134_2;
				}
				goto IL_0030;
			__obf_state_134_1:
				{
					return _shakeState;
				}
			IL_0030:
				goto __obf_state_134_1;


		}

		protected override void OnSingletonActivated()
		{
			((StoryFlowCameraContext)(((StoryFlowCameraManager)(this)).EnsureContext())).HandleSingletonActivated();
			((StoryFlowCameraManager)(this)).EnsureTransitionRuntime();
		}

		protected override void OnSingletonDestroyed()
		{
			((StoryFlowCameraContext)(((StoryFlowCameraManager)(this)).EnsureContext())).HandleSingletonDestroyed();
		}

		internal void RefreshCameraTransitions()
		{
			((StoryFlowCameraContext)(((StoryFlowCameraManager)(this)).EnsureContext())).RefreshCameraTransitions();
		}

		private StoryFlowCameraContext EnsureContext()
		{
						goto __obf_state_135_default;
			__obf_state_135_default:
				if (_context == null)
				{
					goto __obf_state_135_1;
				}
				goto IL_004a;
			__obf_state_135_1:
				{
					StoryFlowCinemachineCameraBackend backend = new StoryFlowCinemachineCameraBackend(this);
					_context = new StoryFlowCameraContext(this, backend);
					goto IL_004a;
				}
			__obf_state_135_0:
				{
					return _context;
				}
			IL_004a:
				goto __obf_state_135_0;


		}

		internal void EnsureTransitionRuntime()
		{
						goto __obf_state_136_default;
			__obf_state_136_default:
				if ((UnityEngine.Object)(_transitionRuntime) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_136_1;
			__obf_state_136_0:
				_transitionRuntime = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<StoryFlowCameraTransitionRuntime>();
				goto IL_003b;
			__obf_state_136_1:
				_transitionRuntime = ((UnityEngine.Component)(this)).GetComponent<StoryFlowCameraTransitionRuntime>();
				if ((UnityEngine.Object)(_transitionRuntime) == (UnityEngine.Object)(null))
				{
					goto __obf_state_136_0;
				}
				goto IL_003b;
			__obf_state_136_3:
				{
					StoryFlowRuntimeRefreshManager.RegisterRuntime((StoryFlowRuntimeBehaviourBase)(_transitionRuntime));
					StoryFlowRuntimeRefreshManager.RequestRefresh();
					return;
				}
			IL_003b:
				goto __obf_state_136_3;


		}
	}
}
