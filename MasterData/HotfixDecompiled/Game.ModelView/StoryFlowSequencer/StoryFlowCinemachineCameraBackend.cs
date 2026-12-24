namespace StoryFlowSequencer
{
	internal sealed class StoryFlowCinemachineCameraBackend : IStoryFlowCameraBackend
	{
		private sealed class CinemachineBridge
		{
			private int _overrideId = -1;

			private object _owner;

			private CinemachineBrain _brain;

			public bool hasActiveOverride => ((_overrideId < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));

			public object currentOwner => _owner;

			public CinemachineBrain currentBrain => _brain;

			public void Apply(CinemachineBrain brain, object owner, ICinemachineCamera camA, ICinemachineCamera camB, float weightB)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						((StoryFlowCinemachineCameraBackend.CinemachineBridge)(this)).ReleaseIfOwned((owner));
						return;
					default:
						num = ((!(UnityEngine.Object)(brain) == (UnityEngine.Object)(null) && camA != null && camB != null) ? 2 : 0);
						break;
					case 2:
					{
						((StoryFlowCinemachineCameraBackend.CinemachineBridge)(this)).ReleaseIfDifferentOwnerOrBrain((owner), (CinemachineBrain)(brain));
						float num2 = StoryFlowCinemachineCameraBackend.CinemachineBridge.ResolveDeltaTime();
						_overrideId = ((CinemachineBrain)(brain)).SetCameraOverride((_overrideId), (ICinemachineCamera)(camA), (ICinemachineCamera)(camB), (Mathf.Clamp01((weightB))), (num2));
						_owner = owner;
						_brain = brain;
						StoryFlowCinemachineCameraBackend.CinemachineBridge.RefreshBrain((CinemachineBrain)(brain));
						return;
					}
					}
				}
			}

			public void ReleaseIfOwned(object owner)
			{
								goto __obf_state_154_default;
				__obf_state_154_default:
					if (_overrideId >= 0)
					{
						goto __obf_state_154_0;
					}
					return;
				__obf_state_154_0:
					if (object.Equals(_owner, owner))
					{
						goto __obf_state_154_1;
					}
					return;
				__obf_state_154_1:
					((StoryFlowCinemachineCameraBackend.CinemachineBridge)(this)).Release();
					return;


			}

			public void ReleaseIfDifferentOwnerOrBrain(object owner, CinemachineBrain brain)
			{
								goto __obf_state_155_default;
				__obf_state_155_default:
					if (_overrideId >= 0)
					{
						goto __obf_state_155_2;
					}
					return;
				__obf_state_155_1:
					if ((UnityEngine.Object)(_brain) != (UnityEngine.Object)(brain))
					{
						goto IL_007d;
					}
					return;
				__obf_state_155_2:
					if (object.Equals(_owner, owner))
					{
						goto __obf_state_155_1;
					}
					goto IL_007d;
				__obf_state_155_3:
					{
						((StoryFlowCinemachineCameraBackend.CinemachineBridge)(this)).Release();
						return;
					}
				IL_007d:
					goto __obf_state_155_3;


			}

			public void Release()
			{
								goto __obf_state_156_default;
				__obf_state_156_default:
					if (_overrideId >= 0)
					{
						goto __obf_state_156_3;
					}
					goto IL_003b;
				__obf_state_156_3:
					if ((UnityEngine.Object)(_brain) != (UnityEngine.Object)(null))
					{
						goto __obf_state_156_1;
					}
					goto IL_003b;
				__obf_state_156_1:
					((CinemachineBrain)(_brain)).ReleaseCameraOverride((_overrideId));
					StoryFlowCinemachineCameraBackend.CinemachineBridge.RefreshBrain((CinemachineBrain)(_brain));
					goto IL_003b;
				__obf_state_156_0:
					{
						_overrideId = -1;
						_owner = null;
						_brain = null;
						return;
					}
				IL_003b:
					goto __obf_state_156_0;


			}

			public static CameraState CreateBlendState(ICinemachineCamera camA, ICinemachineCamera camB, float weightB)
			{
				return ((CinemachineBlend)(new CinemachineBlend(camA, camB, AnimationCurve.Linear((1913848805), (1913848805), (1908845755), (1908845755)), 1908845755, Mathf.Clamp01((weightB))))).State;
			}

			public static float ResolveDeltaTime()
			{
				return StoryFlowRuntimeClock.deltaTime;
			}

			public static void RefreshBrain(CinemachineBrain brain)
			{
								goto __obf_state_157_default;
				__obf_state_157_default:
					if (!(UnityEngine.Object)(brain) == (UnityEngine.Object)(null))
					{
						goto __obf_state_157_2;
					}
					return;
				__obf_state_157_1:
					((CinemachineBrain)(brain)).ManualUpdate();
					return;
				__obf_state_157_2:
					if (brain.m_UpdateMethod == (CinemachineBrain.UpdateMethod)3)
					{
						goto __obf_state_157_1;
					}
					return;


			}
		}

		internal sealed class CameraHandle : IStoryFlowCameraHandle
		{
			public readonly ICinemachineCamera source;

			public CameraHandle(ICinemachineCamera source)
			{
				this.source = source;
			}
		}

		internal sealed class BrainHandle : IStoryFlowCameraBrain
		{
			public readonly CinemachineBrain brain;

			public BrainHandle(CinemachineBrain brain)
			{
				this.brain = brain;
			}
		}

		internal sealed class BlendTargetHandle : IStoryFlowCameraHandle
		{
			public readonly CameraStateSource source;

			public BlendTargetHandle(CameraStateSource source)
			{
				this.source = source;
			}
		}

		internal sealed class CameraStateSource : ICinemachineCamera
		{
			public string Name { get; private set; }

			public string Description => ((StoryFlowCinemachineCameraBackend.CameraStateSource)(this)).Name;

			public int Priority { get; set; }

			public Transform LookAt { get; set; }

			public Transform Follow { get; set; }

			public CameraState State { get; private set; }

			public GameObject VirtualCameraGameObject => null;

			public bool IsValid => (byte)(1) != 0;

			public ICinemachineCamera ParentCamera => null;

			public CameraStateSource(string name)
			{
				((StoryFlowCinemachineCameraBackend.CameraStateSource)(this)).Name = (string)(name);
				((StoryFlowCinemachineCameraBackend.CameraStateSource)(this)).State = (CameraState.Default);
			}

			public void SetState(CameraState state)
			{
				((StoryFlowCinemachineCameraBackend.CameraStateSource)(this)).State = (state);
			}

			public bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = false)
			{
				return (byte)(0) != 0;
			}

			public void UpdateCameraState(Vector3 worldUp, float deltaTime)
			{
			}

			public void InternalUpdateCameraState(Vector3 worldUp, float deltaTime)
			{
			}

			public void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime)
			{
			}

			public void OnTargetObjectWarped(Transform target, Vector3 positionDelta)
			{
			}
		}

		private readonly StoryFlowCameraManager _manager;

		private readonly StoryFlowManagedVirtualCameraRegistry _cameraRegistry;

		private readonly StoryFlowCameraBrainResolver _brainResolver;

		private readonly CinemachineBridge _bridge;

		private readonly CameraStateSource _jumpFromCameraSource = new CameraStateSource("StoryFlow Camera Jump From");

		private readonly CameraStateSource _jumpTargetCameraSource = new CameraStateSource("StoryFlow Camera Jump Target");

		private readonly CameraStateSource _moveBlendTargetSource = new CameraStateSource("StoryFlow Camera Move Blend");

		public string lastResolvedBrainSource => ((StoryFlowCameraBrainResolver)(_brainResolver)).lastResolvedSource;

		public int managedCameraCount => ((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).managedCameraCount;

		public int activeCameraCount => ((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).activeCameraCount;

		public bool hasActiveOverride => ((StoryFlowCinemachineCameraBackend.CinemachineBridge)(_bridge)).hasActiveOverride;

		public StoryFlowCinemachineCameraBackend(StoryFlowCameraManager manager)
		{
			_manager = manager;
			_cameraRegistry = new StoryFlowManagedVirtualCameraRegistry();
			_brainResolver = new StoryFlowCameraBrainResolver(manager);
			_bridge = new CinemachineBridge();
		}

		public IStoryFlowCameraBrain EnsureBrain(IList<StoryFlowCameraClipState> states)
		{
			int num = ((states != null) ? 0 : 3);
			CinemachineBrain cinemachineBrain = default;
			while (true)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009d;
				case 1:
					cinemachineBrain = ((StoryFlowCameraBrainResolver)(_brainResolver)).EnsureCameraBrain((IList<StoryFlowCameraClipState>)(states));
					if (!(UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 2;
					break;
				default:
					num2 = ((states.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_009d;
				case 2:
					{
						return new BrainHandle(cinemachineBrain);
					}
					IL_009d:
					num3 = num2;
					num = 1;
					break;
				}
			}
		}

		public IStoryFlowCameraBrain ResolveBrain(bool allowCreate)
		{
			int num = 1;
			CinemachineBrain cinemachineBrain = default;
			while (true)
			{
				switch (num)
				{
				default:
					cinemachineBrain = ((StoryFlowCameraBrainResolver)(_brainResolver)).ResolveCameraBrain(((allowCreate ? ((byte)1) : ((byte)0))) != 0);
					if (!(UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return new BrainHandle(cinemachineBrain);
				}
				num = 0;
			}
		}

		public void ResetBrainBlendSettings()
		{
			StoryFlowCameraBrainResolver.ResetBrainBlendSettings((CinemachineBrain)(((StoryFlowCameraBrainResolver)(_brainResolver)).ResolveCameraBrain((((byte)(0))) != 0)));
		}

		public void SetRoot(Transform root)
		{
			((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).SetRoot((Transform)(root));
		}

		public void ApplyStates(object owner, IList<StoryFlowCameraClipState> states)
		{
			((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).ApplyStates((owner), (IList<StoryFlowCameraClipState>)(states));
		}

		public void DisableOwnerEntries(object owner)
		{
			((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).DisableOwnerEntries((owner));
		}

		public bool HasActiveCameras()
		{
			return ((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).HasActiveCameraEntries();
		}

		public void ReleaseOwnerCameras(object owner)
		{
			((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).ReleaseOwner((owner));
		}

		public void PurgeUntrackedCameras()
		{
			((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).PurgeUntrackedCameraChildren();
		}

		public void DestroyAllCameras()
		{
			((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).DestroyAll();
		}

		public unsafe bool TryGetCameraHandle(StoryFlowClipIdentity key, out IStoryFlowCameraHandle handle)
		{
			int num = 1;
			StoryFlowManagedCameraEntry storyFlowManagedCameraEntry = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).TryGetEntry((key), out *(StoryFlowManagedCameraEntry*)((UIntPtr)(&storyFlowManagedCameraEntry)))) ? 0 : 2);
					break;
				case 2:
					handle = new CameraHandle(storyFlowManagedCameraEntry.virtualCamera);
					return (byte)(1) != 0;
				case 0:
					handle = null;
					return (byte)(0) != 0;
				}
			}
		}

		public bool IsSameCamera(IStoryFlowCameraHandle left, IStoryFlowCameraHandle right)
		{
			return StoryFlowCinemachineCameraBackend.ResolveCinemachineCamera((IStoryFlowCameraHandle)(left)) == StoryFlowCinemachineCameraBackend.ResolveCinemachineCamera((IStoryFlowCameraHandle)(right));
		}

		public unsafe bool TryGetMoveBaseCameraHandle(StoryFlowClipIdentity key, out IStoryFlowCameraHandle handle)
		{
			int num = 1;
			CinemachineVirtualCamera source = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (handle = new CameraHandle(source)) != null;
				case 0:
					return (byte)(0) != 0;
				}
				handle = null;
				num = ((!((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).TryGetMoveBaseVirtualCamera((key), out *(CinemachineVirtualCamera*)((UIntPtr)(&source)))) ? 0 : 2);
			}
		}

		public IStoryFlowCameraHandle CreateMoveBlendTargetHandle()
		{
			return new BlendTargetHandle(_moveBlendTargetSource);
		}

		public string GetHandleDisplayName(IStoryFlowCameraHandle handle)
		{
			if (handle == null)
			{
				return "<空句柄>";
			}
			int num = 6;
			CameraHandle cameraHandle = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((ICinemachineCamera)(cameraHandle.source)).Name;
				case 2:
					if (cameraHandle.source == _jumpFromCameraSource)
					{
						return "<跳转过渡快照>";
					}
					num = 0;
					break;
				case 5:
					cameraHandle = handle as CameraHandle;
					num = ((cameraHandle == null) ? 4 : 2);
					break;
				case 1:
					if (cameraHandle.source == null)
					{
						return "<空句柄>";
					}
					return "<已销毁机位>";
				default:
					if (handle is BlendTargetHandle)
					{
						return "<跳转过渡目标>";
					}
					num = 5;
					break;
				case 0:
					num = ((UnityEngine.Object)(cameraHandle.source as UnityEngine.Object) == (UnityEngine.Object)(null) ? 1 : 3);
					break;
				case 4:
					return handle.GetType().Name;
				}
			}
		}

		public void GetManagedCameraDebugSnapshots(List<StoryFlowManagedCameraDebugSnapshot> results)
		{
			((StoryFlowManagedVirtualCameraRegistry)(_cameraRegistry)).CreateDebugEntrySnapshots((List<StoryFlowManagedCameraDebugSnapshot>)(results));
		}

		public void SetOverride(IStoryFlowCameraBrain brain, object owner, IStoryFlowCameraHandle camA, IStoryFlowCameraHandle camB, float weightB)
		{
			int num;
			if (brain != null)
			{
				num = 1;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0035;
			IL_0008:
			object obj2 = default;
			switch (num)
			{
			case 0:
			{
				CinemachineBrain cinemachineBrain = (CinemachineBrain)obj2;
				ICinemachineCamera cinemachineCamera = StoryFlowCinemachineCameraBackend.ResolveCinemachineCamera((IStoryFlowCameraHandle)(camA));
				ICinemachineCamera cinemachineCamera2 = StoryFlowCinemachineCameraBackend.ResolveCinemachineCamera((IStoryFlowCameraHandle)(camB));
				((StoryFlowCinemachineCameraBackend.CinemachineBridge)(_bridge)).Apply((CinemachineBrain)(cinemachineBrain), (owner), (ICinemachineCamera)(cinemachineCamera), (ICinemachineCamera)(cinemachineCamera2), (weightB));
				return;
			}
			}
			obj = ((BrainHandle)brain).brain;
			goto IL_0035;
			IL_0035:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}

		private static ICinemachineCamera ResolveCinemachineCamera(IStoryFlowCameraHandle handle)
		{
			if (handle == null)
			{
				return null;
			}
			int num = 1;
			BlendTargetHandle blendTargetHandle = default;
			CameraHandle cameraHandle = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					blendTargetHandle = handle as BlendTargetHandle;
					if (blendTargetHandle != null)
					{
						num = 3;
						break;
					}
					return null;
				default:
					cameraHandle = handle as CameraHandle;
					num = ((cameraHandle == null) ? 2 : 0);
					break;
				case 0:
					return cameraHandle.source;
				case 3:
					return blendTargetHandle.source;
				}
			}
		}

		public void ReleaseOverride(object owner)
		{
			((StoryFlowCinemachineCameraBackend.CinemachineBridge)(_bridge)).ReleaseIfOwned((owner));
		}

		public void ReleaseOverrideIfDifferentOwnerOrBrain(object owner, IStoryFlowCameraBrain brain)
		{
			object obj;
			if (brain == null)
			{
				obj = null;
				goto IL_0035;
			}
			int num = 0;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			switch (num)
			{
			case 1:
			{
				CinemachineBrain cinemachineBrain = (CinemachineBrain)obj2;
				((StoryFlowCinemachineCameraBackend.CinemachineBridge)(_bridge)).ReleaseIfDifferentOwnerOrBrain((owner), (CinemachineBrain)(cinemachineBrain));
				return;
			}
			}
			obj = ((BrainHandle)brain).brain;
			goto IL_0035;
			IL_0035:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		public void ReleaseAllOverride()
		{
			((StoryFlowCinemachineCameraBackend.CinemachineBridge)(_bridge)).Release();
		}

		public IStoryFlowCameraHandle CaptureBrainSnapshot(IStoryFlowCameraBrain brain)
		{
			int num;
			if (brain != null)
			{
				num = 3;
				goto IL_0008;
			}
			object obj = null;
			goto IL_007c;
			IL_0008:
			CinemachineBrain cinemachineBrain = default;
			object obj2 = default;
			CameraState cameraState2 = default;
			while (true)
			{
				CameraState cameraState3;
				switch (num)
				{
				case 2:
					cameraState3 = CameraState.Default;
					goto IL_0085;
				case 0:
					cameraState3 = ((CinemachineBrain)(cinemachineBrain)).CurrentCameraState;
					goto IL_0085;
				case 4:
					cinemachineBrain = (CinemachineBrain)obj2;
					num = ((!(UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null)) ? 2 : 0);
					continue;
				case 1:
					{
						CameraState cameraState = cameraState2;
						((StoryFlowCinemachineCameraBackend.CameraStateSource)(_jumpFromCameraSource)).SetState((cameraState));
						return new CameraHandle(_jumpFromCameraSource);
					}
					IL_0085:
					cameraState2 = cameraState3;
					num = 1;
					continue;
				}
				break;
			}
			obj = ((BrainHandle)brain).brain;
			goto IL_007c;
			IL_007c:
			obj2 = obj;
			num = 4;
			goto IL_0008;
		}

		public IStoryFlowCameraHandle CreateBlendTargetHandle()
		{
			return new BlendTargetHandle(_jumpTargetCameraSource);
		}

		public void UpdateBlendTarget(IStoryFlowCameraHandle target, IStoryFlowCameraHandle camA, IStoryFlowCameraHandle camB, float weightB, IStoryFlowCameraBrain brain)
		{
			int num = 0;
			CinemachineBrain cinemachineBrain = default;
			object obj2 = default;
			BlendTargetHandle blendTargetHandle = default;
			ICinemachineCamera cinemachineCamera = default;
			ICinemachineCamera cinemachineCamera2 = default;
			Vector3 vector2 = default;
			while (true)
			{
				object obj;
				Vector3 vector3;
				switch (num)
				{
				case 6:
					obj = ((BrainHandle)brain).brain;
					goto IL_00de;
				case 2:
					vector3 = ((CinemachineBrain)(cinemachineBrain)).DefaultWorldUp;
					goto IL_00ec;
				case 1:
					cinemachineBrain = (CinemachineBrain)obj2;
					num = ((UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null) ? 2 : 3);
					break;
				default:
					blendTargetHandle = target as BlendTargetHandle;
					if (blendTargetHandle == null)
					{
						return;
					}
					num = 5;
					break;
				case 3:
					vector3 = Vector3.up;
					goto IL_00ec;
				case 5:
					cinemachineCamera = StoryFlowCinemachineCameraBackend.ResolveCinemachineCamera((IStoryFlowCameraHandle)(camA));
					cinemachineCamera2 = StoryFlowCinemachineCameraBackend.ResolveCinemachineCamera((IStoryFlowCameraHandle)(camB));
					if (cinemachineCamera != null && cinemachineCamera2 != null)
					{
						if (brain == null)
						{
							obj = null;
							goto IL_00de;
						}
						num = 6;
						break;
					}
					return;
				case 4:
					{
						Vector3 vector = vector2;
						float num2 = StoryFlowCinemachineCameraBackend.CinemachineBridge.ResolveDeltaTime();
						((ICinemachineCamera)(cinemachineCamera)).UpdateCameraState((vector), (num2));
						((ICinemachineCamera)(cinemachineCamera2)).UpdateCameraState((vector), (num2));
						((StoryFlowCinemachineCameraBackend.CameraStateSource)(blendTargetHandle.source)).SetState((StoryFlowCinemachineCameraBackend.CinemachineBridge.CreateBlendState((ICinemachineCamera)(cinemachineCamera), (ICinemachineCamera)(cinemachineCamera2), (weightB))));
						return;
					}
					IL_00de:
					obj2 = obj;
					num = 1;
					break;
					IL_00ec:
					vector2 = vector3;
					num = 4;
					break;
				}
			}
		}

		public void RefreshBrainAfterOverride(IStoryFlowCameraBrain brain)
		{
			object obj;
			if (brain == null)
			{
				obj = null;
				goto IL_0035;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			switch (num)
			{
			case 0:
				StoryFlowCinemachineCameraBackend.CinemachineBridge.RefreshBrain((CinemachineBrain)(obj2));
				return;
			}
			obj = ((BrainHandle)brain).brain;
			goto IL_0035;
			IL_0035:
			obj2 = obj;
			num = 0;
			goto IL_0008;
		}
	}
}
