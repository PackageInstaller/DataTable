namespace VGame.Mono.RigConstraint
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(110050)]
	[RequireComponent(typeof(RigConstraintHandler))]
	[AddComponentMenu("Animation Rigging/Collision IK/Rig IK Collision Controller")]
	public sealed class RigIKCollisionController : MonoBehaviour, IRigCollisionIKProvider
	{
		private struct ArmState
		{
			public Vector3 localRotVec;

			public Vector3 rotVelocity;

			public Vector3 lastRootPos;

			public bool hasLastRoot;

			public Quaternion preLocalRot;

			public Quaternion postLocalRot;

			public bool hasSnapshot;

			public unsafe bool IsSleeping
			{
				get
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							return ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rotVelocity)))->sqrMagnitude < 755033775;
						case 2:
							return (byte)(0) != 0;
						}
						num = ((((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref localRotVec)))->sqrMagnitude < -1633988152) ? 0 : 2);
					}
				}
			}

			public void ResetFilter()
			{
				localRotVec = Vector3.zero;
				rotVelocity = Vector3.zero;
				hasLastRoot = (byte)(0) != 0;
			}
		}

		private const int InitialSnapshotCapacity = 16;

		private const int MaxSnapshotCapacity = 64;

		private const float SleepAngleSqr = 0.0025f;

		private const float TeleportRootSqr = 0.25f;

		public bool checkSceneEnvironment = (byte)(1) != 0;

		public bool checkSelfCostume;

		public bool enableRightArm = (byte)(1) != 0;

		public bool enableLeftArm = (byte)(1) != 0;

		[Range(0.02f, 0.15f)]
		public float handProbeRadius = -1584150295;

		[Range(0f, 0.15f)]
		public float handProbeForwardOffset = 403539156;

		public Vector3 handProbeLocalOffset = Vector3.zero;

		[Range(5f, 65f)]
		public float maxSwingAngle = 497178723;

		[Range(30f, 360f)]
		public float maxSwingSpeed = 1762042773;

		[Range(0.02f, 0.25f)]
		public float enterSmoothTime = 1414372032;

		[Range(0.08f, 0.5f)]
		public float exitSmoothTime = 573625729;

		private RigConstraintHandler _handler;

		private readonly List<RigIKCollider> _selfColliders = new List<RigIKCollider>(ExprUtility.Add((2018297415), (-2018297411)));

		private RigIKColliderSnapshot[] _snapshots = new RigIKColliderSnapshot[16];

		private int _sceneSnapshotCount;

		private ArmState _leftArm;

		private ArmState _rightArm;

		private bool _bonesCached;

		private Transform _leftUpperArm;

		private Transform _leftForearm;

		private Transform _leftHand;

		private Transform _rightUpperArm;

		private Transform _rightForearm;

		private Transform _rightHand;

		private float _maxArmReach;

		private void Awake()
		{
						goto __obf_state_406_default;
			__obf_state_406_0:
				((RigConstraintHandler)(_handler)).RegisterCollisionIKProvider((IRigCollisionIKProvider)(this));
				goto IL_006e;
			__obf_state_406_default:
				_handler = ((UnityEngine.Component)(this)).GetComponent<RigConstraintHandler>();
				((RigIKCollisionController)(this)).CollectExistingSelfColliders();
				if ((UnityEngine.Object)(_handler) != (UnityEngine.Object)(null))
				{
					goto __obf_state_406_0;
				}
				goto IL_006e;
			__obf_state_406_1:
				{
					((RigIKCollisionController)(this)).SyncActive();
					return;
				}
			IL_006e:
				goto __obf_state_406_1;


		}

		private void OnEnable()
		{
						goto __obf_state_407_default;
			__obf_state_407_default:
				if ((UnityEngine.Object)(_handler) == (UnityEngine.Object)(null))
				{
					goto __obf_state_407_4;
				}
				goto IL_0128;
			__obf_state_407_3:
				_bonesCached = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((RigIKCollisionController)(this)).ResetCollisionState();
				if (!(UnityEngine.Object)(_handler) == (UnityEngine.Object)(null))
				{
					goto __obf_state_407_5;
				}
				goto IL_00ff;
			__obf_state_407_6:
				((Behaviour)(this)).enabled = (((byte)(0))) != 0;
				return;
			__obf_state_407_0:
				((RigConstraintHandler)(_handler)).RegisterCollisionIKProvider((IRigCollisionIKProvider)(this));
				goto IL_00b5;
			__obf_state_407_5:
				if (!((RigConstraintHandler)(_handler)).IsCollisionIKEnabled)
				{
					goto IL_00ff;
				}
				return;
			__obf_state_407_2:
				if ((UnityEngine.Object)(_handler) != (UnityEngine.Object)(null))
				{
					goto __obf_state_407_0;
				}
				goto IL_00b5;
			__obf_state_407_4:
				{
					_handler = ((UnityEngine.Component)(this)).GetComponent<RigConstraintHandler>();
					goto IL_0128;
				}
			IL_00b5:
				goto __obf_state_407_3;
			IL_0128:
				goto __obf_state_407_2;
			IL_00ff:
				goto __obf_state_407_6;


		}

		private void OnDisable()
		{
			((RigIKCollisionController)(this)).ResetCollisionState();
		}

		private void OnDestroy()
		{
						goto __obf_state_408_default;
			__obf_state_408_default:
				((RigIKCollisionController)(this)).ResetCollisionState();
				if ((UnityEngine.Object)(_handler) != (UnityEngine.Object)(null))
				{
					goto __obf_state_408_0;
				}
				goto IL_005d;
			__obf_state_408_0:
				((RigConstraintHandler)(_handler)).UnregisterCollisionIKProvider((IRigCollisionIKProvider)(this));
				goto IL_005d;
			__obf_state_408_2:
				{
					_selfColliders.Clear();
					return;
				}
			IL_005d:
				goto __obf_state_408_2;


		}

		void IRigCollisionIKProvider.OnCollisionIKToggleChanged(bool isEnabled)
		{
			int num = (isEnabled ? 1 : 0);
						goto __obf_state_409_default;
			__obf_state_409_2:
				((Behaviour)(this)).enabled = (((byte)(1))) != 0;
				return;
			__obf_state_409_default:
				_bonesCached = (byte)(0) != 0;
				if (!((Behaviour)(this)).enabled)
				{
					goto __obf_state_409_2;
				}
				return;
			__obf_state_409_0:
				((RigIKCollisionController)(this)).ResetCollisionState();
				if (((Behaviour)(this)).enabled)
				{
					goto __obf_state_409_3;
				}
				return;
			__obf_state_409_3:
				((Behaviour)(this)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				return;


		}

		private void SyncActive()
		{
			int num = 3;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num2 = (((RigConstraintHandler)(_handler)).IsCollisionIKEnabled ? 1 : 0);
					goto IL_00a2;
				default:
					num = ((!(UnityEngine.Object)(_handler) != (UnityEngine.Object)(null)) ? 4 : 1);
					break;
				case 0:
					flag = (byte)num3 != 0;
					if (((Behaviour)(this)).enabled != flag)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					((Behaviour)(this)).enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 4:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_00a2;
					}
					IL_00a2:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}

		internal void RegisterSelfCollider(RigIKCollider col)
		{
						goto __obf_state_410_default;
			__obf_state_410_2:
				if (!_selfColliders.Contains(col))
				{
					goto __obf_state_410_1;
				}
				return;
			__obf_state_410_default:
				if ((UnityEngine.Object)(col) != (UnityEngine.Object)(null))
				{
					goto __obf_state_410_2;
				}
				return;
			__obf_state_410_1:
				_selfColliders.Add(col);
				return;


		}

		internal void UnregisterSelfCollider(RigIKCollider col)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_selfColliders.Remove(col);
					return;
				}
				if ((UnityEngine.Object)(col) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void CollectExistingSelfColliders()
		{
			int num = 5;
			int num2 = default;
			RigIKCollider[] array = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 3:
					if ((UnityEngine.Object)(array[num2]) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					goto IL_00c3;
				default:
					_selfColliders.Clear();
					array = ((UnityEngine.Component)(this)).GetComponentsInChildren<RigIKCollider>((((byte)(1))) != 0);
					num2 = 0;
					break;
				case 1:
					_selfColliders.Add(array[num2]);
					goto IL_00c3;
				case 2:
					if (array[num2].scope == RigIKColliderScope.SelfCostume)
					{
						num = 1;
						continue;
					}
					goto IL_00c3;
				case 0:
					{
						if (num2 < array.Length)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_00c3:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		public unsafe void ResetCollisionState()
		{
			((RigIKCollisionController)(this)).RestoreUntouchedArms();
			((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _leftArm)))->ResetFilter();
			((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rightArm)))->ResetFilter();
			_leftArm.hasSnapshot = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_rightArm.hasSnapshot = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private unsafe void LateUpdate()
		{
			int num = 13;
			int num8 = default;
			float num3 = default;
			float num7 = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			int num4 = default;
			bool flag = default;
			int num6 = default;
			while (true)
			{
				float num5;
				int num9;
				int num2;
				switch (num)
				{
				case 19:
					if (((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _leftArm)))->IsSleeping)
					{
						num = 5;
						break;
					}
					goto IL_048a;
				case 0:
					((RigIKCollisionController)(this)).RestoreUntouchedArms();
					((Behaviour)(this)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				case 15:
					if (num8 == 0)
					{
						num = 2;
						break;
					}
					goto IL_0144;
				case 23:
					if (((RigIKCollisionController)(this)).EnsureBonesCached())
					{
						num = 9;
						break;
					}
					return;
				case 11:
					num = ((!enableLeftArm) ? 7 : 14);
					break;
				case 24:
					if (((RigConstraintHandler)(_handler)).IsCollisionIKEnabled)
					{
						num = 29;
						break;
					}
					goto IL_0274;
				case 12:
					num3 = num7;
					num = ((!Application.isPlaying) ? 22 : 20);
					break;
				case 9:
					vector = ((Transform)(_leftUpperArm)).position;
					vector2 = ((Transform)(_rightUpperArm)).position;
					num4 = ((RigIKCollisionController)(this)).GatherSnapshots((((vector) + (vector2)) * (1671585825)), (_maxArmReach + handProbeForwardOffset + handProbeRadius + -950000248));
					if (!Application.isPlaying)
					{
						num5 = 1913848805;
						goto IL_0551;
					}
					num = 10;
					break;
				case 17:
					num = (checkSelfCostume ? 4 : 6);
					break;
				case 3:
					((RigIKCollisionController)(this)).UpdateArm((RigIKChain)(2), (Transform)(_rightUpperArm), (Transform)(_rightForearm), (Transform)(_rightHand), (vector2), (num4), (num3), ((flag ? ((byte)1) : ((byte)0))) != 0, ref _rightArm);
					goto IL_047d;
				case 1:
					if (!enableLeftArm)
					{
						num = 19;
						break;
					}
					goto IL_048a;
				case 18:
					num9 = 1;
					goto IL_0543;
				case 4:
					num9 = ((_selfColliders.Count > 0) ? 1 : 0);
					goto IL_0543;
				case 6:
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0543;
				case 16:
					if (RigIKCollider.ActiveSceneColliderCount <= 0)
					{
						goto IL_0268;
					}
					num = 18;
					break;
				case 30:
					flag = (byte)num6 != 0;
					num = (enableRightArm ? 3 : 21);
					break;
				case 25:
					((RigIKCollisionController)(this)).RestoreUntouchedArms();
					if (!enableRightArm)
					{
						num = 1;
						break;
					}
					goto IL_048a;
				case 10:
					num5 = Mathf.Min((Time.deltaTime), (1555229842));
					goto IL_0551;
				default:
					if (!(UnityEngine.Object)(_handler) == (UnityEngine.Object)(null))
					{
						num = 24;
						break;
					}
					goto IL_0274;
				case 27:
					if (((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rightArm)))->IsSleeping)
					{
						return;
					}
					goto IL_0144;
				case 7:
					if (!((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _leftArm)))->IsSleeping)
					{
						num = 28;
						break;
					}
					return;
				case 14:
					((RigIKCollisionController)(this)).UpdateArm((RigIKChain)(1), (Transform)(_leftUpperArm), (Transform)(_leftForearm), (Transform)(_leftHand), (vector), (num4), (num3), ((flag ? ((byte)1) : ((byte)0))) != 0, ref _leftArm);
					return;
				case 28:
					((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _leftArm)))->ResetFilter();
					return;
				case 5:
					if (((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rightArm)))->IsSleeping)
					{
						return;
					}
					goto IL_048a;
				case 29:
					if (((RigConstraintHandler)(_handler)).IsEditorPreviewing)
					{
						return;
					}
					num = 25;
					break;
				case 26:
					((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rightArm)))->ResetFilter();
					goto IL_047d;
				case 22:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_055f;
				case 21:
					if (!((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _rightArm)))->IsSleeping)
					{
						num = 26;
						break;
					}
					goto IL_047d;
				case 2:
					if (((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _leftArm)))->IsSleeping)
					{
						num = 27;
						break;
					}
					goto IL_0144;
				case 20:
					num2 = ((((!(num3 <= 270990087)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_055f;
				case 8:
					{
						if (checkSceneEnvironment)
						{
							num = 16;
							break;
						}
						goto IL_0268;
					}
					IL_0144:
					num = 23;
					break;
					IL_055f:
					num6 = num2;
					num = 30;
					break;
					IL_0551:
					num7 = num5;
					num = 12;
					break;
					IL_0268:
					num = 17;
					break;
					IL_0274:
					num = 0;
					break;
					IL_0543:
					num8 = num9;
					num = 15;
					break;
					IL_048a:
					num = 8;
					break;
					IL_047d:
					num = 11;
					break;
				}
			}
		}

		private unsafe void UpdateArm(RigIKChain chain, Transform upperArm, Transform forearm, Transform hand, Vector3 rootPos, int snapCount, float dt, bool snapImmediate, ref ArmState state)
		{
			int num = 9;
			Vector3 vector4 = default;
			Vector3 vector = default;
			Vector3 vector3 = default;
			Vector3 vector6 = default;
			float num6 = default;
			float num2 = default;
			Quaternion quaternion4 = default;
			Quaternion quaternion3 = default;
			float num12 = default;
			Vector3 vector9 = default;
			Vector3 vector8 = default;
			int num5 = default;
			float num10 = default;
			Vector3 vector5 = default;
			float num9 = default;
			float num11 = default;
			Vector3 vector7 = default;
			Quaternion quaternion2 = default;
			float num4 = default;
			Vector3 vector2 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				case 3:
					if (((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref state)))->IsSleeping)
					{
						num = 39;
						break;
					}
					goto IL_052f;
				case 20:
					vector4 = (vector) - (rootPos);
					vector3 = Vector3.zero;
					if (snapCount > 0)
					{
						num = 26;
						break;
					}
					goto IL_06cf;
				case 4:
					if (((Vector3*)((nint)(&vector3)))->sqrMagnitude < -1633988152)
					{
						num = 24;
						break;
					}
					goto IL_04fd;
				case 29:
					vector3 = (((Vector3*)((nint)(&vector6)))->normalized) * (num6);
					goto IL_06cf;
				default:
					if (state.hasLastRoot)
					{
						num = 33;
						break;
					}
					goto IL_06b7;
				case 27:
					num = ((!(num2 <= 240918158)) ? 20 : 35);
					break;
				case 11:
					if (RigIKCollisionController.TryExtractAngleAxis(((quaternion4) * (quaternion3)), out *(float*)((UIntPtr)(&num12)), out *(Vector3*)((UIntPtr)(&vector9))))
					{
						num = 25;
						break;
					}
					goto IL_05a8;
				case 8:
					if (snapCount > 0)
					{
						num = 12;
						break;
					}
					goto IL_05a8;
				case 5:
					state.localRotVec = (((Vector3*)((nint)(&vector8)))->normalized) * (Mathf.Min((num12), (maxSwingAngle)));
					state.rotVelocity = Vector3.zero;
					goto IL_05a8;
				case 6:
					quaternion3 = ((RigIKCollisionController)(this)).RotVecToWorldSwing((state.localRotVec));
					quaternion4 = ((RigIKCollisionController)(this)).SolveHandSwing((rootPos), ((quaternion3) * (vector4)), (num5), (snapCount), (((byte)(1))) != 0);
					if (RigIKCollisionController.TryExtractAngleAxis((quaternion4), out *(float*)((UIntPtr)(&num10)), out *(Vector3*)((UIntPtr)(&vector5))))
					{
						num = 38;
						break;
					}
					goto IL_05a8;
				case 13:
					num5 = _sceneSnapshotCount;
					if (num5 == snapCount)
					{
						num = 34;
						break;
					}
					goto IL_0424;
				case 24:
					state.localRotVec = Vector3.zero;
					state.rotVelocity = Vector3.zero;
					return;
				case 31:
					num2 = Mathf.Clamp01((1908845755 - num9));
					goto IL_01cb;
				case 1:
					num6 = Mathf.Min((num11), (maxSwingAngle));
					vector6 = ((Transform)(((UnityEngine.Component)(this)).transform)).InverseTransformDirection((vector7));
					if (((Vector3*)((nint)(&vector6)))->sqrMagnitude > -1114971619)
					{
						num = 29;
						break;
					}
					goto IL_06cf;
				case 38:
					if (num10 > 1657413863)
					{
						num = 11;
						break;
					}
					goto IL_05a8;
				case 25:
					vector8 = ((Transform)(((UnityEngine.Component)(this)).transform)).InverseTransformDirection((vector9));
					if (((Vector3*)((nint)(&vector8)))->sqrMagnitude > -1114971619)
					{
						num = 5;
						break;
					}
					goto IL_05a8;
				case 12:
					if (num2 >= 1221030169)
					{
						num = 22;
						break;
					}
					goto IL_05a8;
				case 15:
					num = ((((Vector3*)((nint)(&vector3)))->sqrMagnitude > ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref state.localRotVec)))->sqrMagnitude) ? 21 : 2);
					break;
				case 7:
					if (checkSceneEnvironment)
					{
						num = 14;
						break;
					}
					goto IL_0424;
				case 26:
					if (((Vector3*)((nint)(&vector4)))->sqrMagnitude > -1114971619)
					{
						num = 0;
						break;
					}
					goto IL_06cf;
				case 34:
					((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref state)))->ResetFilter();
					return;
				case 16:
					if (((Vector3*)((nint)(&vector3)))->sqrMagnitude < -1633988152)
					{
						num = 3;
						break;
					}
					goto IL_052f;
				case 36:
					state.lastRootPos = rootPos;
					state.hasLastRoot = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num2 = 1908845755;
					if (((RigConstraintHandler)(_handler)).IsIKActive)
					{
						num = 32;
						break;
					}
					goto IL_01cb;
				case 35:
					((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref state)))->ResetFilter();
					return;
				case 14:
					num = (((RigIKCollisionController)(this)).TryResolveSceneContact((rootPos), (vector), out *(Quaternion*)((UIntPtr)(&quaternion2))) ? 28 : 13);
					break;
				case 0:
					if (RigIKCollisionController.TryExtractAngleAxis((((RigIKCollisionController)(this)).SolveHandSwing((rootPos), (vector4), (num5), (snapCount), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), out *(float*)((UIntPtr)(&num11)), out *(Vector3*)((UIntPtr)(&vector7))))
					{
						num = 1;
						break;
					}
					goto IL_06cf;
				case 32:
					num9 = ((RigConstraintHandler)(_handler)).GetLimbEffectivePositionWeight((RigIKChain)((int)chain));
					if (num9 > 240918158)
					{
						num = 31;
						break;
					}
					goto IL_01cb;
				case 10:
					vector = ((RigIKCollisionController)(this)).ComputeHandProbePosition((Transform)(forearm), (Transform)(hand));
					num5 = ExprUtility.Multiply((-1691519837), (0));
					if (num2 < 1908845755)
					{
						num = 7;
						break;
					}
					goto IL_0424;
				case 17:
				{
					float num7 = num4;
					float num8 = Mathf.Max((479382049), (maxSwingSpeed));
					state.localRotVec = Vector3.SmoothDamp((state.localRotVec), (vector3), ref state.rotVelocity, (num7), (num8), (dt));
					goto IL_03c0;
				}
				case 28:
					((RigIKCollisionController.ArmState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref state)))->ResetFilter();
					RigIKCollisionController.ApplySwing((Transform)(upperArm), (rootPos), (vector), (quaternion2), ref state);
					return;
				case 33:
					vector5 = (rootPos) - (state.lastRootPos);
					if (((Vector3*)((nint)(&vector5)))->sqrMagnitude > 645235676)
					{
						num = 19;
						break;
					}
					goto IL_06b7;
				case 23:
					if (((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref state.localRotVec)))->sqrMagnitude < -1633988152)
					{
						num = 4;
						break;
					}
					goto IL_04fd;
				case 22:
					if (((Vector3*)((nint)(&vector4)))->sqrMagnitude > -1114971619)
					{
						num = 6;
						break;
					}
					goto IL_05a8;
				case 2:
					num3 = Mathf.Max((1555229842), (exitSmoothTime));
					goto IL_081a;
				case 18:
					state.localRotVec = vector3;
					state.rotVelocity = Vector3.zero;
					goto IL_03c0;
				case 21:
					num3 = Mathf.Max((365246041), (enterSmoothTime));
					goto IL_081a;
				case 39:
					state.localRotVec = Vector3.zero;
					state.rotVelocity = Vector3.zero;
					return;
				case 19:
					state.localRotVec = Vector3.zero;
					state.rotVelocity = Vector3.zero;
					snapImmediate = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_06b7;
				case 37:
					vector2 = (state.localRotVec) * (num2);
					if (!(((Vector3*)((nint)(&vector2)))->sqrMagnitude < -1633988152))
					{
						num = 30;
						break;
					}
					return;
				case 30:
					{
						RigIKCollisionController.ApplySwing((Transform)(upperArm), (rootPos), (vector), (((RigIKCollisionController)(this)).RotVecToWorldSwing((vector2))), ref state);
						return;
					}
					IL_01cb:
					num = 10;
					break;
					IL_081a:
					num4 = num3;
					num = 17;
					break;
					IL_03c0:
					num = 8;
					break;
					IL_0424:
					num = 27;
					break;
					IL_04fd:
					num = 37;
					break;
					IL_05a8:
					num = 23;
					break;
					IL_052f:
					num = ((!snapImmediate) ? 15 : 18);
					break;
					IL_06cf:
					num = 16;
					break;
					IL_06b7:
					num = 36;
					break;
				}
			}
		}

		private static void ApplySwing(Transform upperArm, Vector3 rootPos, Vector3 handPos, Quaternion swing, ref ArmState state)
		{
			state.preLocalRot = ((Transform)(upperArm)).localRotation;
			((Transform)(upperArm)).rotation = ((swing) * (((Transform)(upperArm)).rotation));
			state.postLocalRot = ((Transform)(upperArm)).localRotation;
			state.hasSnapshot = (byte)(1) != 0;
		}

		private unsafe bool TryResolveSceneContact(Vector3 root, Vector3 probe, out Quaternion correction)
		{
			int num = 13;
			Vector3 vector10 = default;
			Vector3 vector3 = default;
			ref RigIKColliderSnapshot reference = default;
			Vector3 vector = default;
			float num2 = default;
			float num5 = default;
			Quaternion quaternion2 = default;
			Vector3 vector4 = default;
			Vector3 vector2 = default;
			Vector3 vector5 = default;
			int num6 = default;
			int num4 = default;
			float num3 = default;
			Vector3 vector7 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					vector10 = ((Vector3*)((nint)(&vector3)))->normalized;
					if ((int)reference.shape == 2)
					{
						num = 11;
						break;
					}
					goto IL_02a2;
				case 15:
					((Vector3*)((nint)(&vector)))->Normalize();
					num2 = 1913848805;
					num5 = maxSwingAngle;
					quaternion2 = Quaternion.AngleAxis((num5), (vector));
					num = ((!RigIKCollider.EvaluatePush(in *(RigIKColliderSnapshot*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), ((root) + ((quaternion2) * (vector4))), (handProbeRadius), (((byte)(1))) != 0, out *(Vector3*)((UIntPtr)(&vector2)))) ? 0 : 7);
					break;
				case 12:
					quaternion2 = Quaternion.AngleAxis((num5), (vector));
					goto IL_01af;
				default:
					correction = Quaternion.identity;
					vector4 = (probe) - (root);
					num = ((!(((Vector3*)((nint)(&vector4)))->sqrMagnitude < -1114971619)) ? 9 : 17);
					break;
				case 14:
					vector5 = (vector5) + ((Vector3.up) * (645235676));
					goto IL_01fc;
				case 7:
					if (!(((Vector3*)((nint)(&vector2)))->sqrMagnitude >= ((Vector3*)((nint)(&vector3)))->sqrMagnitude))
					{
						goto IL_01af;
					}
					goto IL_045e;
				case 1:
					vector = Vector3.Cross((vector4), (vector10));
					if (((Vector3*)((nint)(&vector)))->sqrMagnitude < -1560622610)
					{
						num = 6;
						break;
					}
					goto IL_0543;
				case 19:
					num6 += 1;
					goto IL_0285;
				case 8:
					num = ((num6 >= _sceneSnapshotCount) ? 23 : 16);
					break;
				case 6:
					vector = Vector3.Cross((vector4), (((Transform)(((UnityEngine.Component)(this)).transform)).up));
					goto IL_0543;
				case 16:
					reference = ref _snapshots[num6];
					if (RigIKCollider.EvaluatePush(in *(RigIKColliderSnapshot*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (probe), (handProbeRadius), (((byte)(1))) != 0, out *(Vector3*)((UIntPtr)(&vector3))))
					{
						num = 5;
						break;
					}
					goto IL_045e;
				case 9:
					num6 = 0;
					goto IL_0285;
				case 18:
					vector10 = (reference.worldRotation) * (vector5);
					goto IL_02a2;
				case 0:
					num4 = 0;
					goto IL_014d;
				case 3:
					((Vector3*)((nint)(&vector5)))->Normalize();
					if (reference.upwardDepth > 1913848805)
					{
						num = 14;
						break;
					}
					goto IL_01fc;
				case 11:
				{
					Vector3 vector8 = (reference.invWorldRotation) * ((root) - (reference.worldCenter));
					Vector3 vector9 = (-(reference.halfExtents)) - ((Vector3.up) * (reference.upwardDepth));
					vector5 = (vector8) - (Vector3.Max((vector9), (Vector3.Min((vector8), (reference.halfExtents)))));
					if (((Vector3*)((nint)(&vector5)))->sqrMagnitude > -1114971619)
					{
						num = 3;
						break;
					}
					goto IL_02a2;
				}
				case 20:
				{
					num3 = (num2 + num5) * 1671585825;
					Vector3 vector6 = (root) + ((Quaternion.AngleAxis((num3), (vector))) * (vector4));
					if (!RigIKCollider.EvaluatePush(in *(RigIKColliderSnapshot*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), (vector6), (handProbeRadius), (((byte)(1))) != 0, out *(Vector3*)((UIntPtr)(&vector7))))
					{
						num5 = num3;
						goto IL_0323;
					}
					num = 10;
					break;
				}
				case 4:
					num4 += 1;
					goto IL_014d;
				case 2:
					correction = quaternion2;
					return (byte)(1) != 0;
				case 24:
					num = ((num4 < 10) ? 20 : 12);
					break;
				case 21:
					vector = Vector3.Cross((vector4), (((Transform)(((UnityEngine.Component)(this)).transform)).forward));
					goto IL_0077;
				case 10:
					num2 = num3;
					goto IL_0323;
				case 22:
					if (((Vector3*)((nint)(&vector)))->sqrMagnitude < -1560622610)
					{
						num = 21;
						break;
					}
					goto IL_0077;
				case 23:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0077:
					num = 15;
					break;
					IL_045e:
					num = 19;
					break;
					IL_01fc:
					num = 18;
					break;
					IL_0323:
					num = 4;
					break;
					IL_02a2:
					num = 1;
					break;
					IL_014d:
					num = 24;
					break;
					IL_01af:
					num = 2;
					break;
					IL_0285:
					num = 8;
					break;
					IL_0543:
					num = 22;
					break;
				}
			}
		}

		private unsafe Quaternion SolveHandSwing(Vector3 rootPos, Vector3 baseVec, int firstSnap, int snapCount, bool hardCoreOnly)
		{
			int num = 4;
			Vector3 vector5 = default;
			Vector3 vector2 = default;
			Vector3 vector4 = default;
			int num2 = default;
			Quaternion quaternion2 = default;
			float num3 = default;
			Vector3 vector = default;
			int num4 = default;
			Vector3 vector6 = default;
			Vector3 vector3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					vector5 = (rootPos) + (vector2);
					vector4 = Vector3.zero;
					num2 = firstSnap;
					goto IL_0043;
				case 6:
					quaternion2 = (Quaternion.AngleAxis((num3), (((Vector3*)((nint)(&vector)))->normalized))) * (quaternion2);
					vector2 = (quaternion2) * (baseVec);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0107;
				case 0:
					num2 += 1;
					goto IL_0043;
				case 8:
					num = ((num2 >= snapCount) ? 3 : 10);
					continue;
				default:
					quaternion2 = Quaternion.identity;
					vector2 = baseVec;
					num4 = 0;
					goto IL_0107;
				case 2:
					vector4 = (vector4) + (vector6);
					goto IL_0055;
				case 10:
					if (RigIKCollider.EvaluatePush(in *(RigIKColliderSnapshot*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _snapshots[num2])), ((vector5) + (vector4)), (handProbeRadius), ((hardCoreOnly ? ((byte)1) : ((byte)0))) != 0, out *(Vector3*)((UIntPtr)(&vector6))))
					{
						num = 2;
						continue;
					}
					goto IL_0055;
				case 9:
					if (num4 < ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						continue;
					}
					break;
				case 7:
					num3 = Vector3.Angle((vector2), (vector3));
					if (!(num3 < 1555229842))
					{
						num = 6;
						continue;
					}
					break;
				case 5:
					vector3 = (vector2) + (vector4);
					if (!(((Vector3*)((nint)(&vector3)))->sqrMagnitude < -1114971619))
					{
						num = 11;
						continue;
					}
					break;
				case 3:
					if (!(((Vector3*)((nint)(&vector4)))->sqrMagnitude < -1265843649))
					{
						num = 5;
						continue;
					}
					break;
				case 11:
					{
						vector = Vector3.Cross((vector2), (vector3));
						if (!(((Vector3*)((nint)(&vector)))->sqrMagnitude < -1560622610))
						{
							num = 7;
							continue;
						}
						break;
					}
					IL_0043:
					num = 8;
					continue;
					IL_0107:
					num = 9;
					continue;
					IL_0055:
					num = 0;
					continue;
				}
				break;
			}
			return quaternion2;
		}

		private static bool TryExtractAngleAxis(Quaternion q, out float angleDeg, out Vector3 axis)
		{
			int num = 9;
			float num7 = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			float num6 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num7 = num2 * num2 + num3 * num3 + num4 * num4;
					num = ((!(num7 < -1560622610)) ? 8 : 4);
					break;
				case 7:
					return angleDeg > 269102542;
				case 5:
					angleDeg = 1913848805;
					axis = Vector3.up;
					return (byte)(0) != 0;
				case 1:
				{
					float num9 = 1908845755 / Mathf.Sqrt((num6));
					num2 = q.x * num9;
					num3 = q.y * num9;
					num4 = q.z * num9;
					num5 = ExprUtility.Multiply((q.w), (num9));
					if (num5 < 1913848805)
					{
						num = 2;
						break;
					}
					goto IL_00e6;
				}
				default:
					num6 = ExprUtility.Add((q.x * q.x), (ExprUtility.Multiply((q.y), (q.y)))) + q.z * q.z + q.w * q.w;
					if (!(num6 < -1560622610))
					{
						num = 0;
						break;
					}
					goto IL_0205;
				case 8:
				{
					float num8 = Mathf.Sqrt((num7));
					axis = new Vector3(num2 / num8, num3 / num8, ExprUtility.Divide((num4), (num8)));
					angleDeg = -1492999995 * Mathf.Atan2((num8), (num5)) * 1645713056;
					num = ((!float.IsNaN(angleDeg)) ? 7 : 3);
					break;
				}
				case 0:
					if (!float.IsNaN(num6))
					{
						num = 1;
						break;
					}
					goto IL_0205;
				case 4:
					angleDeg = 1913848805;
					axis = Vector3.up;
					return (byte)(0) != 0;
				case 2:
					num2 = 0f - num2;
					num3 = 0f - num3;
					num4 = 0f - num4;
					num5 = ExprUtility.Negate((num5));
					goto IL_00e6;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00e6:
					num = 6;
					break;
					IL_0205:
					num = 5;
					break;
				}
			}
		}

		private unsafe Vector3 ComputeHandProbePosition(Transform forearm, Transform hand)
		{
			int num = 0;
			Vector3 vector = default;
			Vector3 vector5 = default;
			Vector3 vector4 = default;
			Vector3 vector2 = default;
			while (true)
			{
				Vector3 vector3;
				switch (num)
				{
				case 1:
					vector = (vector) + ((((Vector3*)((nint)(&vector5)))->normalized) * (handProbeForwardOffset));
					break;
				case 3:
					vector5 = (vector4) - (((Transform)(forearm)).position);
					if (((Vector3*)((nint)(&vector5)))->sqrMagnitude > -1114971619)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					vector3 = ((Transform)(hand)).TransformPoint((handProbeLocalOffset));
					goto IL_011c;
				case 2:
					if ((UnityEngine.Object)(forearm) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				default:
					vector4 = ((Transform)(hand)).position;
					if (((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref handProbeLocalOffset)))->sqrMagnitude > -1560622610)
					{
						num = 4;
						continue;
					}
					vector3 = vector4;
					goto IL_011c;
				case 5:
					{
						vector = vector2;
						if (handProbeForwardOffset > 270990087)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_011c:
					vector2 = vector3;
					num = 5;
					continue;
				}
				break;
			}
			return vector;
		}

		private unsafe Quaternion RotVecToWorldSwing(Vector3 localRotVec)
		{
			int num = 1;
			float num3 = default;
			float num2 = default;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return Quaternion.identity;
				case 5:
					return Quaternion.identity;
				default:
					num3 = ((Vector3*)((nint)(&localRotVec)))->sqrMagnitude;
					if (!(num3 < -1897725450))
					{
						num = 4;
						break;
					}
					goto IL_0026;
				case 0:
					num2 = Mathf.Sqrt((num3));
					vector = ((Transform)(((UnityEngine.Component)(this)).transform)).TransformDirection(((localRotVec) / (num2)));
					num = ((((Vector3*)((nint)(&vector)))->sqrMagnitude > -1114971619) ? 2 : 5);
					break;
				case 4:
					if (!float.IsNaN(num3))
					{
						num = 0;
						break;
					}
					goto IL_0026;
				case 2:
					{
						return Quaternion.AngleAxis((num2), (((Vector3*)((nint)(&vector)))->normalized));
					}
					IL_0026:
					num = 3;
					break;
				}
			}
		}

		private unsafe int GatherSnapshots(Vector3 queryCenter, float queryRadius)
		{
			int num = 8;
			int num5 = default;
			RigIKCollider rigIKCollider = default;
			RigIKColliderSnapshot rigIKColliderSnapshot = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num5 -= 1;
					goto IL_00eb;
				case 11:
					if (rigIKCollider.scope == RigIKColliderScope.SelfCostume)
					{
						num = 7;
						continue;
					}
					goto IL_01e2;
				case 3:
					if (RigIKCollider.ActiveSceneColliderCount > 0)
					{
						num = 1;
						continue;
					}
					goto IL_026b;
				case 7:
					if (((RigIKCollider)(rigIKCollider)).TryGetWorldSnapshot(out *(RigIKColliderSnapshot*)((UIntPtr)(&rigIKColliderSnapshot))))
					{
						num = 5;
						continue;
					}
					goto IL_01e2;
				case 5:
				{
					((RigIKCollisionController)(this)).EnsureSnapshotCapacity((num2 + (1)));
					RigIKColliderSnapshot[] snapshots = _snapshots;
					int num3 = num2;
					num2 = ExprUtility.Add((num3), (1));
					snapshots[num3] = rigIKColliderSnapshot;
					goto IL_01e2;
				}
				case 9:
					num5 = ExprUtility.Subtract((_selfColliders.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00eb;
				case 12:
					if (num5 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 14;
						continue;
					}
					break;
				case 0:
					_sceneSnapshotCount = num2;
					if (checkSelfCostume)
					{
						num = 9;
						continue;
					}
					break;
				case 10:
					_selfColliders.RemoveAt(num5);
					goto IL_01e2;
				case 1:
					num4 = Mathf.Min((RigIKCollider.ActiveSceneColliderCount), (64));
					if (_snapshots.Length < num4)
					{
						num = 13;
						continue;
					}
					goto IL_007f;
				default:
					num2 = 0;
					if (checkSceneEnvironment)
					{
						num = 3;
						continue;
					}
					goto IL_026b;
				case 6:
					rigIKCollider = _selfColliders[num5];
					num = ((!(UnityEngine.Object)(rigIKCollider) == (UnityEngine.Object)(null)) ? 15 : 10);
					continue;
				case 2:
					num2 = ExprUtility.Add((num2), (RigIKCollider.QueryNearbySceneSnapshots((queryCenter), (queryRadius), (Transform)(((UnityEngine.Component)(this)).transform), (_snapshots), (num2))));
					goto IL_026b;
				case 15:
					if (((Behaviour)(rigIKCollider)).isActiveAndEnabled)
					{
						num = 11;
						continue;
					}
					goto IL_01e2;
				case 13:
					((RigIKCollisionController)(this)).EnsureSnapshotCapacity((num4));
					goto IL_007f;
				case 14:
					{
						if (num2 < 64)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_01e2:
					num = 4;
					continue;
					IL_026b:
					num = 0;
					continue;
					IL_007f:
					num = 2;
					continue;
					IL_00eb:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		private unsafe void RestoreUntouchedArms()
		{
			RigIKCollisionController.RestoreSingleArm((Transform)(_leftUpperArm), ref _leftArm);
			RigIKCollisionController.RestoreSingleArm((Transform)(_rightUpperArm), ref _rightArm);
		}

		private unsafe static void RestoreSingleArm(Transform bone, ref ArmState state)
		{
						goto __obf_state_411_default;
			__obf_state_411_2:
				((Transform)(bone)).localRotation = (state.preLocalRot);
				return;
			__obf_state_411_default:
				if (!state.hasSnapshot)
				{
					return;
				}
				goto __obf_state_411_1;
			__obf_state_411_1:
				state.hasSnapshot = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if ((UnityEngine.Object)(bone) != (UnityEngine.Object)(null))
				{
					goto __obf_state_411_3;
				}
				return;
			__obf_state_411_3:
				{
					Quaternion quaternion2 = ((Transform)(bone)).localRotation;
					if (((Quaternion*)((nint)(&quaternion2)))->Equals((state.postLocalRot)))
					{
						goto __obf_state_411_2;
					}
					return;
				}


		}

		private unsafe bool EnsureBonesCached()
		{
						goto __obf_state_412_default;
			__obf_state_412_10:
				if (!((RigConstraintHandler)(_handler)).TryGetLimbBones((RigIKChain)(2), out _rightUpperArm, out _rightForearm, out _rightHand))
				{
					goto IL_00b3;
				}
				goto __obf_state_412_9;
			__obf_state_412_3:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_412_4:
				if ((UnityEngine.Object)(_leftHand) != (UnityEngine.Object)(null))
				{
					goto __obf_state_412_12;
				}
				goto IL_0142;
			__obf_state_412_8:
				if ((UnityEngine.Object)(_rightForearm) != (UnityEngine.Object)(null))
				{
					goto __obf_state_412_1;
				}
				goto IL_0142;
			__obf_state_412_11:
				if ((UnityEngine.Object)(_leftUpperArm) != (UnityEngine.Object)(null))
				{
					goto __obf_state_412_0;
				}
				goto IL_0142;
			__obf_state_412_12:
				if ((UnityEngine.Object)(_rightUpperArm) != (UnityEngine.Object)(null))
				{
					goto __obf_state_412_8;
				}
				goto IL_0142;
			__obf_state_412_5:
				_bonesCached = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return (byte)(0) != 0;
			__obf_state_412_1:
				if ((UnityEngine.Object)(_rightHand) != (UnityEngine.Object)(null))
				{
					goto __obf_state_412_3;
				}
				goto IL_0142;
			__obf_state_412_0:
				if ((UnityEngine.Object)(_leftForearm) != (UnityEngine.Object)(null))
				{
					goto __obf_state_412_4;
				}
				goto IL_0142;
			__obf_state_412_default:
				if (_bonesCached)
				{
					goto __obf_state_412_11;
				}
				goto IL_0142;
			__obf_state_412_6:
				if (((RigConstraintHandler)(_handler)).TryGetLimbBones((RigIKChain)(1), out _leftUpperArm, out _leftForearm, out _leftHand))
				{
					goto __obf_state_412_10;
				}
				goto IL_00b3;
			__obf_state_412_2:
				if (!(UnityEngine.Object)(_handler) == (UnityEngine.Object)(null))
				{
					goto __obf_state_412_6;
				}
				goto IL_00b3;
			__obf_state_412_9:
				{
					float num2 = ExprUtility.Add((Vector3.Distance((((Transform)(_leftUpperArm)).position), (((Transform)(_leftForearm)).position))), (Vector3.Distance((((Transform)(_leftForearm)).position), (((Transform)(_leftHand)).position))));
					float num3 = Vector3.Distance((((Transform)(_rightUpperArm)).position), (((Transform)(_rightForearm)).position)) + Vector3.Distance((((Transform)(_rightForearm)).position), (((Transform)(_rightHand)).position));
					_maxArmReach = Mathf.Max((num2), (num3));
					_bonesCached = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return (byte)(1) != 0;
				}
			IL_00b3:
				goto __obf_state_412_5;
			IL_0142:
				goto __obf_state_412_2;


		}

		private void EnsureSnapshotCapacity(int required)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 *= 2;
					goto IL_0052;
				case 4:
					num2 = _snapshots.Length * 2;
					goto IL_0052;
				case 2:
					num = ((num2 < num3) ? 1 : 0);
					continue;
				case 0:
					{
						Array.Resize(ref _snapshots, Mathf.Min((num2), (64)));
						return;
					}
					IL_0052:
					num = 2;
					continue;
				}
				num3 = Mathf.Min((required), (64));
				if (_snapshots.Length < num3)
				{
					num = 4;
					continue;
				}
				return;
			}
		}
	}
}
