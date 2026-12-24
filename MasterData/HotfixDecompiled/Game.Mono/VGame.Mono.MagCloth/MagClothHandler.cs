namespace VGame.Mono.MagCloth
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(100100)]
	public class MagClothHandler : MonoBehaviour
	{
		private sealed class RuntimeSlot
		{
			public MagicaCloth cloth;

			public EClothCategoryMask categoryMask;

			public ClothBaselineSnapshot baseline;

			public bool paramDirty;

			public bool colliderDirty;

			public bool pendingReset;

			public bool pendingKeepPose;

			public bool needsSyncOnEnable;

			public bool paramModified;

			public bool colliderModified;

			public bool hasEnvWind;

			public float envWindInfluence;

			public bool hasEnvGravity;

			public float envGravity;

			public float3 envGravityDir;
		}

		private struct OverrideEntry
		{
			public int sourceId;

			public int priority;

			public EClothCategoryMask mask;

			public ClothParamOverride param;
		}

		private sealed class ColliderLease
		{
			public int ownerId;

			public readonly List<(ColliderComponent col, EClothCategoryMask mask)> items = new List<(ColliderComponent, EClothCategoryMask)>(4);
		}

		private const int MaxExternalCollidersPerCloth = 6;

		private const float FakeHiddenZ = -10000f;

		private static readonly Vector3 s_ActorBoundsSize = new Vector3(1908845755, 1908845755, 1908845755);

		[SerializeField]
		private ClothSlotInfo[] clothSlots = Array.Empty<ClothSlotInfo>();

		[Tooltip("仅包含布料骨骼动画的状态机")]
		[SerializeField]
		private RuntimeAnimatorController clothPoseController;

		private static readonly List<int> s_AcceptedSlotIndices = new List<int>(16);

		private static readonly List<(MagicaCloth cloth, string reason)> s_RejectedPreBuildCloths = new List<(MagicaCloth, string)>(ExprUtility.Add((2018297415), (-2018297411)));

		private RuntimeSlot[] _slots = Array.Empty<RuntimeSlot>();

		private int _skippedPreBuildCount;

		private readonly List<OverrideEntry> _overrides = new List<OverrideEntry>(4);

		private readonly List<ColliderLease> _leases = new List<ColliderLease>(ExprUtility.Add((2018297415), (-2018297411)));

		private readonly List<MagColliderHandler> _matchedAutoHandlers = new List<MagColliderHandler>(4);

		private readonly List<(ColliderComponent col, EClothCategoryMask mask)> _autoLeaseItems = new List<(ColliderComponent, EClothCategoryMask)>(8);

		private readonly List<int> _autoSuppressSources = new List<int>(2);

		private Transform _bodyCenterBone;

		private MagPoseColliderDriver[] _poseColliderDrivers;

		private bool _slotsCaptured;

		private bool _clothsBuilt;

		private bool _explicitlyDisabled;

		private bool _registeredInRouter;

		private bool _suspendedByFakeHidden;

		private bool _hasPendingTeleportCheck;

		private Vector3 _teleportPrevPos;

		private Quaternion _teleportPrevRot;

		private bool _isDirty;

		private bool _cutsceneCullingDisabled;

		public EClothLifecycleState LifecycleState { get; private set; }

		public bool IsSimulating => (int)((MagClothHandler)(this)).LifecycleState == 2;

		public bool IsAutoExternalCollidersSuppressed => _autoSuppressSources.Count > 0;

		internal bool IsActiveForAutoRouting
		{
			get
			{
								goto __obf_state_433_default;
				__obf_state_433_3:
					if (((MagClothHandler)(this)).IsActiveLifecycle())
					{
						goto __obf_state_433_2;
					}
					goto IL_005a;
				__obf_state_433_default:
					if (_slots.Length != 0)
					{
						goto __obf_state_433_3;
					}
					goto IL_005a;
				__obf_state_433_2:
					return (((MagClothHandler)(this)).IsFakeHidden() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				__obf_state_433_0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_005a:
					goto __obf_state_433_0;


			}
		}

		public int SlotCount
		{
			get
			{
				int num = 3;
				ClothSlotInfo[] array = default;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!_slotsCaptured) ? 0 : 2);
						break;
					case 4:
						return 0;
					case 0:
					{
						ClothSlotInfo[] array2 = clothSlots;
						if (array2 == null)
						{
							array = array2;
							num = 4;
						}
						else
						{
							array = array2;
							num = 1;
						}
						break;
					}
					case 1:
						return array.Length;
					case 2:
						return _slots.Length;
					}
				}
			}
		}

		public int SkippedPreBuildCount => _skippedPreBuildCount;

		public IReadOnlyList<ClothSlotInfo> ClothSlots
		{
			get
			{
				int num = 0;
				ClothSlotInfo[] result = default;
				while (true)
				{
					ClothSlotInfo[] array;
					switch (num)
					{
					case 1:
						array = Array.Empty<ClothSlotInfo>();
						goto IL_003f;
					default:
						array = clothSlots;
						if (array == null)
						{
							result = array;
							num = 1;
							break;
						}
						goto IL_003f;
					case 2:
						{
							return result;
						}
						IL_003f:
						result = array;
						num = 2;
						break;
					}
				}
			}
		}

		public RuntimeAnimatorController ClothPoseController => clothPoseController;

		public void SetClothSlots(ClothSlotInfo[] slots)
		{
			int num = 0;
			ClothSlotInfo[] array2 = default;
			MagClothHandler magClothHandler2 = default;
			while (true)
			{
				MagClothHandler magClothHandler;
				ClothSlotInfo[] array;
				switch (num)
				{
				case 3:
					_clothsBuilt = (byte)(0) != 0;
					goto IL_009b;
				default:
					magClothHandler = this;
					array = slots;
					if (array == null)
					{
						array2 = array;
						magClothHandler2 = magClothHandler;
						num = 2;
						break;
					}
					goto IL_00c8;
				case 1:
					magClothHandler2.clothSlots = array2;
					_slotsCaptured = (byte)(0) != 0;
					_cutsceneCullingDisabled = (byte)(0) != 0;
					_skippedPreBuildCount = ExprUtility.Multiply((-1691519837), (0));
					if (!Application.isPlaying)
					{
						num = 3;
						break;
					}
					goto IL_009b;
				case 2:
					magClothHandler = magClothHandler2;
					array = Array.Empty<ClothSlotInfo>();
					goto IL_00c8;
				case 4:
					{
						_bodyCenterBone = null;
						return;
					}
					IL_009b:
					num = 4;
					break;
					IL_00c8:
					array2 = array;
					magClothHandler2 = magClothHandler;
					num = 1;
					break;
				}
			}
		}

		private void Awake()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					break;
				case 0:
					VGame.Mono.GameObjectExtensions.FakeActiveChanged -= (Action<GameObject, bool>)(new Action<GameObject, bool>(OnFakeActiveChanged));
					VGame.Mono.GameObjectExtensions.FakeActiveChanged += (Action<GameObject, bool>)(new Action<GameObject, bool>(OnFakeActiveChanged));
					((MagClothHandler)(this)).EnsureSlotsCaptured();
					((MagClothHandler)(this)).PrebuildClothsSilentInTPose();
					return;
				}
				num = 0;
			}
		}

		private void OnEnable()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)(1)));
					_suspendedByFakeHidden = (byte)(0) != 0;
					_isDirty = (byte)(1) != 0;
					goto IL_0126;
				case 6:
					if ((int)((MagClothHandler)(this)).LifecycleState != 2)
					{
						num = 1;
						break;
					}
					goto IL_0126;
				case 8:
					_isDirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((MagClothHandler)(this)).SyncRouterRegistration((((byte)(0))) != 0);
					return;
				case 2:
					num = (((MagClothHandler)(this)).IsFakeHidden() ? 0 : 6);
					break;
				case 0:
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)3));
					_suspendedByFakeHidden = (byte)(1) != 0;
					_isDirty = (byte)(0) != 0;
					goto IL_0126;
				default:
					if (Application.isPlaying)
					{
						num = 7;
						break;
					}
					return;
				case 4:
					if (_explicitlyDisabled)
					{
						goto IL_0187;
					}
					num = 2;
					break;
				case 7:
					((MagClothHandler)(this)).EnsureSlotsCaptured();
					if (_slots.Length != 0)
					{
						num = 4;
						break;
					}
					goto IL_0187;
				case 3:
					{
						((MagClothHandler)(this)).SyncRouterRegistration((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_0187:
					num = 8;
					break;
					IL_0126:
					num = 3;
					break;
				}
			}
		}

		private void OnDisable()
		{
						goto __obf_state_434_default;
			__obf_state_434_1:
				if (_slots.Length != 0)
				{
					goto __obf_state_434_2;
				}
				goto IL_004f;
			__obf_state_434_2:
				((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)3));
				goto IL_004f;
			__obf_state_434_3:
				((MagClothHandler)(this)).UnregisterFromRouterIfNeeded();
				((MagClothHandler)(this)).SetAllComponentEnabled((((byte)(0))) != 0);
				if (!_explicitlyDisabled)
				{
					goto __obf_state_434_1;
				}
				goto IL_004f;
			__obf_state_434_default:
				if (Application.isPlaying)
				{
					goto __obf_state_434_3;
				}
				return;
			__obf_state_434_4:
				{
					_suspendedByFakeHidden = (byte)(0) != 0;
					_hasPendingTeleportCheck = (byte)(0) != 0;
					_isDirty = (byte)(0) != 0;
					return;
				}
			IL_004f:
				goto __obf_state_434_4;


		}

		private void OnDestroy()
		{
			int num2 = default;
						goto __obf_state_435_default;
			__obf_state_435_5:
				if ((UnityEngine.Object)(_poseColliderDrivers[num2]) != (UnityEngine.Object)(null))
				{
					goto __obf_state_435_6;
				}
				goto IL_00bb;
			__obf_state_435_2:
				num2 += 1;
				goto IL_00c6;
			__obf_state_435_3:
				VGame.Mono.GameObjectExtensions.FakeActiveChanged -= (Action<GameObject, bool>)(new Action<GameObject, bool>(OnFakeActiveChanged));
				((MagClothHandler)(this)).UnregisterFromRouterIfNeeded();
				return;
			__obf_state_435_7:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00c6;
			__obf_state_435_default:
				if (_poseColliderDrivers != null)
				{
					goto __obf_state_435_7;
				}
				goto IL_00b0;
			__obf_state_435_6:
				((MagPoseColliderDriver)(_poseColliderDrivers[num2])).SetManagedByHandler((((byte)(0))) != 0);
				goto IL_00bb;
			__obf_state_435_1:
				if (Application.isPlaying)
				{
					goto __obf_state_435_3;
				}
				return;
			__obf_state_435_4:
				{
					if (num2 < _poseColliderDrivers.Length)
					{
						goto __obf_state_435_5;
					}
					goto IL_00b0;
				}
			IL_00c6:
				goto __obf_state_435_4;
			IL_00bb:
				goto __obf_state_435_2;
			IL_00b0:
				goto __obf_state_435_1;


		}

		private void LateUpdate()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MagClothHandler)(this)).EvaluatePoseColliderDrivers((((byte)(0))) != 0);
					return;
				case 7:
					if (!_isDirty)
					{
						num = 8;
						break;
					}
					goto IL_014d;
				case 3:
					if ((int)((MagClothHandler)(this)).LifecycleState == 3)
					{
						num = 0;
						break;
					}
					return;
				case 11:
					if (!((MagClothHandler)(this)).IsFakeHidden())
					{
						num = 6;
						break;
					}
					return;
				case 8:
					num = (((int)((MagClothHandler)(this)).LifecycleState == 2) ? 9 : 3);
					break;
				case 2:
					if (!_explicitlyDisabled)
					{
						num = 10;
						break;
					}
					return;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 7;
					break;
				case 10:
					if (_slots.Length == 0)
					{
						return;
					}
					num = 11;
					break;
				case 9:
					((MagClothHandler)(this)).EvaluatePoseColliderDrivers((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 6:
					_suspendedByFakeHidden = (byte)(0) != 0;
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)(1)));
					((MagClothHandler)(this)).SyncRouterRegistration((((byte)(0))) != 0);
					_isDirty = (byte)(1) != 0;
					goto IL_014d;
				case 4:
					((MagClothHandler)(this)).FlushDirtyFrame();
					if ((int)((MagClothHandler)(this)).LifecycleState == 2)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					{
						if (_suspendedByFakeHidden)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_014d:
					num = 4;
					break;
				}
			}
		}

		private unsafe void EnsureSlotsCaptured()
		{
			int num = 0;
			int num2 = default;
			MagicaCloth cloth2 = default;
			string item = default;
			int count = default;
			MagClothHandler magClothHandler2 = default;
			int num6 = default;
			MagClothHandler magClothHandler3 = default;
			RuntimeSlot[] slots = default;
			int num4 = default;
			int count2 = default;
			MagClothHandler magClothHandler6 = default;
			bool flag4 = default;
			MagClothHandler magClothHandler4 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (clothSlots.Length == 0)
					{
						goto IL_0024;
					}
					goto IL_002d;
				default:
					if (_slotsCaptured)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (clothSlots != null)
					{
						num = 1;
						break;
					}
					goto IL_0024;
				case 2:
					((MagClothHandler)(this)).CaptureRuntimeFallbackSlots();
					goto IL_002d;
				case 4:
					{
						_skippedPreBuildCount = 0;
						bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						bool flag2 = (byte)(1) != 0;
						bool flag3 = Application.isPlaying;
						s_AcceptedSlotIndices.Clear();
						s_RejectedPreBuildCloths.Clear();
						try
						{
							num = 5;
							while (true)
							{
								MagClothHandler magClothHandler5;
								int num7;
								MagClothHandler magClothHandler;
								RuntimeSlot[] array;
								switch (num)
								{
								case 8:
									flag2 = (byte)(0) != 0;
									goto IL_0199;
								case 31:
									num2 += 1;
									goto IL_041b;
								case 28:
									if (((Behaviour)(cloth2)).enabled)
									{
										num = 27;
										break;
									}
									goto IL_0386;
								case 26:
									if (!MagClothHandler.ValidatePreBuildForRuntime((MagicaCloth)(cloth2), out *(string*)((UIntPtr)(&item))))
									{
										num = 30;
										break;
									}
									goto IL_01df;
								case 6:
									((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)2));
									_suspendedByFakeHidden = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									_clothsBuilt = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									goto IL_0392;
								case 32:
									count = s_AcceptedSlotIndices.Count;
									if (count <= 0)
									{
										magClothHandler2 = this;
										num = 29;
									}
									else
									{
										magClothHandler2 = this;
										num = 0;
									}
									break;
								case 11:
									if ((UnityEngine.Object)(_poseColliderDrivers[num2]) != (UnityEngine.Object)(null))
									{
										num = 21;
										break;
									}
									goto IL_0427;
								case 25:
									s_AcceptedSlotIndices.Add(num6);
									if (((GameObject)(((UnityEngine.Component)(cloth2)).gameObject)).activeSelf)
									{
										num = 28;
										break;
									}
									goto IL_0386;
								case 4:
									magClothHandler3._slots = slots;
									num4 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_069d;
								case 19:
									num6 = 0;
									goto IL_05c5;
								case 17:
									_skippedPreBuildCount = count2;
									MagClothHandler.ClearDanglingSyncPartners((_slots), (List<(MagicaCloth cloth, string reason)>)(s_RejectedPreBuildCloths));
									((MagClothHandler)(this)).LogPreBuildRejections((List<(MagicaCloth cloth, string reason)>)(s_RejectedPreBuildCloths));
									goto IL_05f3;
								case 7:
									num6 += 1;
									goto IL_05c5;
								case 30:
									((MagClothHandler)(this)).DisableRejectedCloth((MagicaCloth)(cloth2));
									s_RejectedPreBuildCloths.Add((cloth2, item));
									goto IL_0199;
								case 22:
									((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)(0)));
									_suspendedByFakeHidden = (byte)(0) != 0;
									goto IL_0392;
								case 14:
									count2 = s_RejectedPreBuildCloths.Count;
									if (count2 > 0)
									{
										num = 17;
										break;
									}
									goto IL_05f3;
								case 18:
									magClothHandler5 = magClothHandler6;
									num7 = 1;
									goto IL_0720;
								default:
									if (clothSlots != null)
									{
										num = 19;
										break;
									}
									goto IL_0691;
								case 12:
									flag4 = ((MagClothHandler)(this)).IsFakeHidden();
									if (!flag4)
									{
										magClothHandler6 = this;
										num = 18;
									}
									else
									{
										magClothHandler6 = this;
										num = 1;
									}
									break;
								case 1:
									magClothHandler5 = magClothHandler6;
									num7 = 3;
									goto IL_0720;
								case 15:
									if (num2 < _poseColliderDrivers.Length)
									{
										num = 11;
									}
									else
									{
										num = ((count != 0) ? 13 : 22);
									}
									break;
								case 0:
									magClothHandler = magClothHandler2;
									array = new RuntimeSlot[count];
									goto IL_06f4;
								case 23:
									num = ((num4 < count) ? 16 : 14);
									break;
								case 33:
									if (num6 < clothSlots.Length)
									{
										num = 10;
										break;
									}
									goto IL_0691;
								case 20:
									((MagClothHandler)(this)).ResolveBodyCenterBone();
									_poseColliderDrivers = ((UnityEngine.Component)(this)).GetComponentsInChildren<MagPoseColliderDriver>((((byte)(1))) != 0);
									num2 = 0;
									goto IL_041b;
								case 24:
									if (!MagClothHandler.IsClothBuiltOrBuilding((MagicaCloth)(cloth2)))
									{
										num = 26;
										break;
									}
									goto IL_01df;
								case 10:
									cloth2 = clothSlots[num6].cloth;
									if ((UnityEngine.Object)(cloth2) == (UnityEngine.Object)(null))
									{
										goto IL_0199;
									}
									if (flag3)
									{
										num = 24;
										break;
									}
									goto IL_01df;
								case 3:
									flag2 = (byte)(0) != 0;
									goto IL_0199;
								case 2:
									((MagClothHandler)(magClothHandler4)).LifecycleState = (EClothLifecycleState)(((byte)num5));
									_suspendedByFakeHidden = flag4;
									goto IL_0392;
								case 13:
									num = ((!(flag & flag2)) ? 12 : 6);
									break;
								case 29:
									magClothHandler = magClothHandler2;
									array = Array.Empty<RuntimeSlot>();
									goto IL_06f4;
								case 27:
									flag = (byte)(1) != 0;
									if (!MagClothHandler.IsClothBuiltOrBuilding((MagicaCloth)(cloth2)))
									{
										num = 3;
										break;
									}
									goto IL_0199;
								case 16:
								{
									int num3 = s_AcceptedSlotIndices[num4];
									MagicaCloth cloth = clothSlots[num3].cloth;
									_slots[num4] = new RuntimeSlot
									{
										cloth = cloth,
										categoryMask = ((EClothCategory)(((byte)clothSlots[num3].category))).ToMask(),
										baseline = ClothBaselineSnapshot.Capture((MagicaCloth)(cloth), (((byte)(1))) != 0)
									};
									num4 = ExprUtility.Add((num4), (1));
									goto IL_069d;
								}
								case 21:
									((MagPoseColliderDriver)(_poseColliderDrivers[num2])).SetManagedByHandler((((byte)(1))) != 0);
									goto IL_0427;
								case 9:
									{
										_slotsCaptured = (byte)(1) != 0;
										return;
									}
									IL_05c5:
									num = 33;
									break;
									IL_069d:
									num = 23;
									break;
									IL_0199:
									num = 7;
									break;
									IL_0386:
									num = 8;
									break;
									IL_0427:
									num = 31;
									break;
									IL_06f4:
									slots = array;
									magClothHandler3 = magClothHandler;
									num = 4;
									break;
									IL_0392:
									num = 9;
									break;
									IL_041b:
									num = 15;
									break;
									IL_01df:
									num = 25;
									break;
									IL_0691:
									num = 32;
									break;
									IL_0720:
									num5 = num7;
									magClothHandler4 = magClothHandler5;
									num = 2;
									break;
									IL_05f3:
									num = 20;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								s_AcceptedSlotIndices.Clear();
								s_RejectedPreBuildCloths.Clear();
								break;
							}
						}
					}
					IL_0024:
					num = 2;
					break;
					IL_002d:
					num = 4;
					break;
				}
			}
		}

		private unsafe static bool ValidatePreBuildForRuntime(MagicaCloth cloth, out string reason)
		{
			int num = 25;
			List<RenderSetupData.UniqueSerializationData> list4 = default;
			List<Renderer> sourceRenderers = default;
			ClothSerializeData clothSerializeData = default;
			TransformData.ShareSerializationData shareSerializationData7 = default;
			ExSimpleNativeArray<float3>.SerializationData serializationData7 = default;
			int num6 = default;
			VirtualMesh.UniqueSerializationData uniqueSerializationData = default;
			object obj5 = default;
			VirtualMesh.ShareSerializationData shareSerializationData = default;
			TransformData.ShareSerializationData shareSerializationData18 = default;
			Transform[] array2 = default;
			TransformData.ShareSerializationData shareSerializationData10 = default;
			TransformData.UniqueSerializationData uniqueSerializationData3 = default;
			Transform[] array = default;
			int num14 = default;
			int num17 = default;
			ResultCode resultCode = default;
			int valueOrDefault8 = default;
			int valueOrDefault5 = default;
			TransformData.ShareSerializationData shareSerializationData19 = default;
			int? num29 = default;
			int valueOrDefault7 = default;
			TransformData.ShareSerializationData shareSerializationData29 = default;
			int? num21 = default;
			VirtualMesh.UniqueSerializationData uniqueSerializationData4 = default;
			int num41 = default;
			int valueOrDefault2 = default;
			TransformData.ShareSerializationData shareSerializationData5 = default;
			ClothSerializeData2 clothSerializeData3 = default;
			TransformData.ShareSerializationData shareSerializationData17 = default;
			ExSimpleNativeArray<float3>.SerializationData serializationData6 = default;
			TransformData.ShareSerializationData shareSerializationData25 = default;
			TransformData.ShareSerializationData shareSerializationData27 = default;
			ExSimpleNativeArray<float3>.SerializationData serializationData3 = default;
			TransformData.ShareSerializationData shareSerializationData14 = default;
			int? num35 = default;
			SharePreBuildData sharePreBuildData = default;
			List<VirtualMesh.ShareSerializationData> list2 = default;
			TransformData.ShareSerializationData shareSerializationData9 = default;
			ExSimpleNativeArray<ExBitFlag8>.SerializationData serializationData4 = default;
			TransformData.ShareSerializationData shareSerializationData21 = default;
			int num5 = default;
			byte[] arrayBytes = default;
			int num10 = default;
			object obj3 = default;
			ref string reference3 = default;
			int num15 = default;
			int num16 = default;
			ExSimpleNativeArray<quaternion>.SerializationData serializationData5 = default;
			TransformData.UniqueSerializationData uniqueSerializationData2 = default;
			int num4 = default;
			ExSimpleNativeArray<ExBitFlag8>.SerializationData serializationData = default;
			ExSimpleNativeArray<int>.SerializationData skinBoneTransformIndices = default;
			PreBuildSerializeData preBuildSerializeData = default;
			object obj7 = default;
			int valueOrDefault3 = default;
			TransformData.ShareSerializationData shareSerializationData30 = default;
			int? num45 = default;
			int valueOrDefault6 = default;
			int num37 = default;
			int num39 = default;
			int num34 = default;
			int num38 = default;
			int? num43 = default;
			List<RenderSetupData.ShareSerializationData> list = default;
			int num42 = default;
			ExSimpleNativeArray<quaternion>.SerializationData serializationData2 = default;
			int valueOrDefault4 = default;
			int valueOrDefault = default;
			List<VirtualMesh.UniqueSerializationData> list3 = default;
			int num28 = default;
			UniquePreBuildData uniquePreBuildData = default;
			int num30 = default;
			TransformData.ShareSerializationData shareSerializationData13 = default;
			TransformData.ShareSerializationData shareSerializationData3 = default;
			VirtualMesh.ShareSerializationData shareSerializationData8 = default;
			TransformData.ShareSerializationData shareSerializationData16 = default;
			int? num27 = default;
			TransformData.ShareSerializationData shareSerializationData12 = default;
			int? num26 = default;
			int num23 = default;
			object obj4 = default;
			TransformData.ShareSerializationData shareSerializationData4 = default;
			int? num8 = default;
			ref string reference = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num13;
				TransformData.ShareSerializationData shareSerializationData6;
				int? num18;
				int num44;
				object obj6;
				TransformData.ShareSerializationData shareSerializationData24;
				int? num36;
				int? num19;
				TransformData.ShareSerializationData shareSerializationData23;
				int? num33;
				int? num20;
				int? num46;
				TransformData.ShareSerializationData shareSerializationData22;
				int? num32;
				int? num12;
				int num25;
				ref string reference2;
				object obj2;
				int num9;
				int num11;
				int num40;
				int num31;
				int num24;
				switch (num)
				{
				case 4:
					num13 = list4.Count;
					goto IL_1260;
				case 109:
					sourceRenderers = clothSerializeData.sourceRenderers;
					if (sourceRenderers != null)
					{
						num = 100;
						break;
					}
					goto IL_0b40;
				case 113:
					shareSerializationData6 = shareSerializationData7;
					num18 = null;
					goto IL_117e;
				case 73:
					num44 = serializationData7.count;
					goto IL_1046;
				case 101:
					obj6 = null;
					goto IL_0ed4;
				case 22:
					num6 += 1;
					goto IL_0a84;
				case 98:
					uniqueSerializationData = (VirtualMesh.UniqueSerializationData)obj5;
					num = ((shareSerializationData == null || uniqueSerializationData == null) ? 15 : 115);
					break;
				case 86:
					shareSerializationData24 = shareSerializationData18;
					num36 = null;
					goto IL_0f8e;
				case 61:
					num19 = array2.Length;
					goto IL_101c;
				case 67:
					shareSerializationData23 = shareSerializationData10;
					num33 = null;
					goto IL_0f3e;
				case 38:
				{
					Transform[] transformArray = uniqueSerializationData3.transformArray;
					if (transformArray == null)
					{
						array = transformArray;
						num = 97;
					}
					else
					{
						array = transformArray;
						num = 110;
					}
					break;
				}
				case 71:
					reason = ZString.Format((string)("sourceRenderers[{0}] exceeds renderSetupDataList count ({1})"), (num14), (num17));
					return (byte)(0) != 0;
				case 49:
					num20 = null;
					goto IL_11c6;
				case 34:
					reason = ((ResultCode*)((nint)(&resultCode)))->GetResultString();
					return (byte)(0) != 0;
				case 70:
					if (valueOrDefault8 != valueOrDefault5)
					{
						goto IL_0cdc;
					}
					num = 22;
					break;
				case 15:
					reason = ZString.Format((string)("proxyMesh missing (share:{0}, unique:{1})"), (((shareSerializationData != null) ? ((byte)1) : ((byte)0))) != 0, (((uniqueSerializationData != null) ? ((byte)1) : ((byte)0))) != 0);
					return (byte)(0) != 0;
				case 8:
				{
					TransformData.ShareSerializationData shareSerializationData32 = shareSerializationData19;
					int? num7 = num29;
					valueOrDefault7 = num7.GetValueOrDefault();
					if (shareSerializationData32 == null)
					{
						shareSerializationData29 = shareSerializationData32;
						num = 40;
					}
					else
					{
						shareSerializationData29 = shareSerializationData32;
						num = 7;
					}
					break;
				}
				case 39:
					num46 = null;
					goto IL_0fd6;
				case 63:
				{
					int? num7 = num21;
					valueOrDefault8 = num7.GetValueOrDefault();
					TransformData.UniqueSerializationData transformData4 = uniqueSerializationData4.transformData;
					if (transformData4 == null)
					{
						uniqueSerializationData3 = transformData4;
						num = 47;
					}
					else
					{
						uniqueSerializationData3 = transformData4;
						num = 38;
					}
					break;
				}
				case 21:
					if (num41 >= valueOrDefault2)
					{
						goto IL_05d3;
					}
					num = 10;
					break;
				case 20:
					if (clothSerializeData.clothType == ClothProcess.ClothType.MeshCloth)
					{
						num = 54;
						break;
					}
					goto IL_0b40;
				case 76:
					shareSerializationData22 = shareSerializationData5;
					num32 = null;
					goto IL_112e;
				case 58:
					num44 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_1046;
				case 106:
				{
					ClothSerializeData2 clothSerializeData2 = ((MagicaCloth)(cloth)).GetSerializeData2();
					if (clothSerializeData2 == null)
					{
						clothSerializeData3 = clothSerializeData2;
						num = 101;
					}
					else
					{
						clothSerializeData3 = clothSerializeData2;
						num = 50;
					}
					break;
				}
				case 97:
					num12 = null;
					goto IL_120c;
				case 28:
				{
					TransformData.ShareSerializationData shareSerializationData28 = shareSerializationData18;
					ExSimpleNativeArray<float3>.SerializationData initLocalPositionArray2 = shareSerializationData17.initLocalPositionArray;
					if (initLocalPositionArray2 == null)
					{
						serializationData6 = initLocalPositionArray2;
						shareSerializationData25 = shareSerializationData28;
						num = 83;
					}
					else
					{
						serializationData6 = initLocalPositionArray2;
						shareSerializationData25 = shareSerializationData28;
						num = 99;
					}
					break;
				}
				case 80:
					if (num14 >= sourceRenderers.Count)
					{
						goto IL_0b40;
					}
					num = 85;
					break;
				case 82:
				{
					TransformData.ShareSerializationData shareSerializationData26 = shareSerializationData7;
					ExSimpleNativeArray<float3>.SerializationData initLocalPositionArray = shareSerializationData27.initLocalPositionArray;
					if (initLocalPositionArray == null)
					{
						serializationData3 = initLocalPositionArray;
						shareSerializationData14 = shareSerializationData26;
						num = 88;
					}
					else
					{
						serializationData3 = initLocalPositionArray;
						shareSerializationData14 = shareSerializationData26;
						num = 77;
					}
					break;
				}
				case 99:
					shareSerializationData24 = shareSerializationData25;
					num36 = serializationData6.count;
					goto IL_0f8e;
				case 59:
				{
					int? num7 = num35;
					valueOrDefault2 = num7.GetValueOrDefault();
					if (valueOrDefault2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_0737;
				}
				case 19:
				{
					List<VirtualMesh.ShareSerializationData> renderMeshList = sharePreBuildData.renderMeshList;
					if (renderMeshList == null)
					{
						list2 = renderMeshList;
						num = 31;
					}
					else
					{
						list2 = renderMeshList;
						num = 13;
					}
					break;
				}
				case 36:
				{
					TransformData.ShareSerializationData shareSerializationData20 = shareSerializationData10;
					ExSimpleNativeArray<ExBitFlag8>.SerializationData flagArray2 = shareSerializationData9.flagArray;
					if (flagArray2 == null)
					{
						serializationData4 = flagArray2;
						shareSerializationData21 = shareSerializationData20;
						num = 37;
					}
					else
					{
						serializationData4 = flagArray2;
						shareSerializationData21 = shareSerializationData20;
						num = 65;
					}
					break;
				}
				case 102:
					num25 = 0;
					goto IL_1236;
				case 77:
					shareSerializationData6 = shareSerializationData14;
					num18 = serializationData3.count;
					goto IL_117e;
				case 115:
				{
					TransformData.ShareSerializationData transformData3 = shareSerializationData.transformData;
					if (transformData3 == null)
					{
						shareSerializationData9 = transformData3;
						shareSerializationData10 = transformData3;
						num = 67;
					}
					else
					{
						shareSerializationData9 = transformData3;
						shareSerializationData10 = transformData3;
						num = 36;
					}
					break;
				}
				case 75:
				{
					int num22 = num5;
					if (arrayBytes == null)
					{
						num10 = num22;
						obj3 = "skinBoneTransformIndices bytes invalid (count:{0}, bytes:{1})";
						reference3 = ref reason;
						num = 114;
					}
					else
					{
						num10 = num22;
						obj3 = "skinBoneTransformIndices bytes invalid (count:{0}, bytes:{1})";
						reference3 = ref reason;
						num = 96;
					}
					break;
				}
				case 48:
					num19 = null;
					goto IL_101c;
				case 30:
					num15 = num16;
					num = ((num17 != num15) ? 104 : 109);
					break;
				case 100:
					num14 = 0;
					goto IL_04cd;
				case 81:
					num13 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_1260;
				case 47:
					num12 = null;
					goto IL_120c;
				case 108:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 96:
					reference2 = ref reference3;
					obj2 = obj3;
					num9 = num10;
					num11 = arrayBytes.Length;
					goto IL_1086;
				case 24:
					return (byte)(0) != 0;
				case 91:
					if (valueOrDefault7 == valueOrDefault5)
					{
						num = 70;
						break;
					}
					goto IL_0cdc;
				case 103:
				{
					ExSimpleNativeArray<float3>.SerializationData localPositions = shareSerializationData.localPositions;
					if (localPositions == null)
					{
						serializationData7 = localPositions;
						num = 58;
					}
					else
					{
						serializationData7 = localPositions;
						num = 73;
					}
					break;
				}
				case 72:
					num46 = serializationData5.count;
					goto IL_0fd6;
				case 78:
				{
					Transform[] transformArray2 = uniqueSerializationData2.transformArray;
					if (transformArray2 == null)
					{
						array2 = transformArray2;
						num = 48;
					}
					else
					{
						array2 = transformArray2;
						num = 61;
					}
					break;
				}
				case 56:
					num19 = null;
					goto IL_101c;
				case 92:
					num41 = BitConverter.ToInt32(arrayBytes, num4 * ExprUtility.Add((2018297415), (-2018297411)));
					if (num41 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 21;
						break;
					}
					goto IL_05d3;
				case 117:
					shareSerializationData22 = shareSerializationData5;
					num32 = serializationData.count;
					goto IL_112e;
				case 62:
					arrayBytes = skinBoneTransformIndices.arrayBytes;
					if (arrayBytes != null)
					{
						num = 1;
						break;
					}
					goto IL_05f6;
				default:
					reason = null;
					num = ((!(UnityEngine.Object)(cloth) == (UnityEngine.Object)(null)) ? 106 : 24);
					break;
				case 74:
					reason = ZString.Format((string)("centerTransformIndex out of range (index:{0}, transform:{1})"), (shareSerializationData.centerTransformIndex), (valueOrDefault2));
					return (byte)(0) != 0;
				case 12:
					preBuildSerializeData = (PreBuildSerializeData)obj7;
					if (preBuildSerializeData != null)
					{
						num = 16;
						break;
					}
					goto IL_0971;
				case 110:
					num12 = array.Length;
					goto IL_120c;
				case 50:
					obj6 = clothSerializeData3.preBuildData;
					goto IL_0ed4;
				case 33:
					num4 = 0;
					goto IL_0da0;
				case 9:
					if (valueOrDefault3 == valueOrDefault2)
					{
						num = 35;
						break;
					}
					goto IL_0737;
				case 16:
					if (((PreBuildSerializeData)(preBuildSerializeData)).UsePreBuild())
					{
						num = 11;
						break;
					}
					goto IL_0971;
				case 40:
					num20 = null;
					goto IL_11c6;
				case 65:
					shareSerializationData23 = shareSerializationData21;
					num33 = serializationData4.count;
					goto IL_0f3e;
				case 55:
				{
					TransformData.ShareSerializationData shareSerializationData31 = shareSerializationData30;
					int? num7 = num45;
					valueOrDefault6 = num7.GetValueOrDefault();
					if (shareSerializationData31 == null)
					{
						shareSerializationData27 = shareSerializationData31;
						shareSerializationData7 = shareSerializationData31;
						num = 113;
					}
					else
					{
						shareSerializationData27 = shareSerializationData31;
						shareSerializationData7 = shareSerializationData31;
						num = 82;
					}
					break;
				}
				case 53:
					num46 = null;
					goto IL_0fd6;
				case 79:
					num37 = num39;
					num = ((num34 != num37) ? 45 : 90);
					break;
				case 87:
					skinBoneTransformIndices = shareSerializationData.skinBoneTransformIndices;
					if (skinBoneTransformIndices == null)
					{
						num = 0;
						break;
					}
					num40 = skinBoneTransformIndices.count;
					goto IL_1054;
				case 1:
					if (num5 <= arrayBytes.Length / (4))
					{
						num = 33;
						break;
					}
					goto IL_05f6;
				case 37:
					shareSerializationData23 = shareSerializationData21;
					num33 = null;
					goto IL_0f3e;
				case 69:
					reason = ZString.Format((string)("BoneCloth vertex count exceeds transform count (vertex:{0}, transform:{1})"), (num38), (valueOrDefault2));
					return (byte)(0) != 0;
				case 104:
					reason = ZString.Format((string)("renderSetupDataList count mismatch (prefab:{0}, PreBuild:{1})"), (num15), (num17));
					return (byte)(0) != 0;
				case 41:
				{
					int? num7 = num43;
					valueOrDefault5 = num7.GetValueOrDefault();
					if (valueOrDefault6 == valueOrDefault5)
					{
						num = 91;
						break;
					}
					goto IL_0cdc;
				}
				case 88:
					shareSerializationData6 = shareSerializationData14;
					num18 = null;
					goto IL_117e;
				case 85:
					if ((UnityEngine.Object)(sourceRenderers[num14]) != (UnityEngine.Object)(null))
					{
						num = 23;
						break;
					}
					goto IL_03fa;
				case 54:
				{
					List<RenderSetupData.ShareSerializationData> renderSetupDataList2 = sharePreBuildData.renderSetupDataList;
					if (renderSetupDataList2 == null)
					{
						list = renderSetupDataList2;
						num = 102;
					}
					else
					{
						list = renderSetupDataList2;
						num = 42;
					}
					break;
				}
				case 89:
					num38 = num42;
					if (shareSerializationData.meshType == (VirtualMesh.MeshType)3)
					{
						num = 14;
						break;
					}
					goto IL_0563;
				case 66:
					reason = ZString.Format((string)("renderMesh[{0}] transform count mismatch (prefab:{1}, PreBuild flag:{2} pos:{3} rot:{4})"), (num6), (valueOrDefault5), (valueOrDefault6), (valueOrDefault7), (valueOrDefault8));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
				{
					ExSimpleNativeArray<quaternion>.SerializationData initLocalRotationArray2 = shareSerializationData29.initLocalRotationArray;
					if (initLocalRotationArray2 == null)
					{
						serializationData2 = initLocalRotationArray2;
						num = 49;
					}
					else
					{
						serializationData2 = initLocalRotationArray2;
						num = 107;
					}
					break;
				}
				case 64:
					clothSerializeData = ((MagicaCloth)(cloth)).SerializeData;
					if (clothSerializeData != null)
					{
						num = 20;
						break;
					}
					goto IL_0b40;
				case 114:
					reference2 = ref reference3;
					obj2 = obj3;
					num9 = num10;
					num11 = 0;
					goto IL_1086;
				case 18:
					reason = ZString.Format((string)("skinBoneTransformIndices[{0}]={1} out of range (transform:{2})"), (num4), (num41), (valueOrDefault2));
					return (byte)(0) != 0;
				case 23:
					if (num14 >= num17)
					{
						num = 71;
						break;
					}
					goto IL_03fa;
				case 83:
					shareSerializationData24 = shareSerializationData25;
					num36 = null;
					goto IL_0f8e;
				case 0:
					num40 = 0;
					goto IL_1054;
				case 94:
					reason = ZString.Format((string)("proxyMesh transform count mismatch (prefab:{0}, PreBuild flag:{1} pos:{2} rot:{3})"), (valueOrDefault2), (valueOrDefault4), (valueOrDefault3), (valueOrDefault));
					return (byte)(0) != 0;
				case 26:
					num31 = list3.Count;
					goto IL_10e0;
				case 5:
					num = ((num6 < num34) ? 68 : 64);
					break;
				case 35:
					if (valueOrDefault == valueOrDefault2)
					{
						num = 103;
						break;
					}
					goto IL_0737;
				case 14:
					if (num38 > valueOrDefault2)
					{
						num = 69;
						break;
					}
					goto IL_0563;
				case 45:
					reason = ZString.Format((string)("renderMesh count mismatch (prefab:{0}, PreBuild:{1})"), (num37), (num34));
					return (byte)(0) != 0;
				case 17:
				{
					num17 = num28;
					List<RenderSetupData.UniqueSerializationData> renderSetupDataList = uniquePreBuildData.renderSetupDataList;
					if (renderSetupDataList == null)
					{
						list4 = renderSetupDataList;
						num = 81;
					}
					else
					{
						list4 = renderSetupDataList;
						num = 4;
					}
					break;
				}
				case 43:
				{
					num34 = num30;
					List<VirtualMesh.UniqueSerializationData> renderMeshList2 = uniquePreBuildData.renderMeshList;
					if (renderMeshList2 == null)
					{
						list3 = renderMeshList2;
						num = 84;
					}
					else
					{
						list3 = renderMeshList2;
						num = 26;
					}
					break;
				}
				case 51:
				{
					ExSimpleNativeArray<quaternion>.SerializationData initLocalRotationArray = shareSerializationData13.initLocalRotationArray;
					if (initLocalRotationArray == null)
					{
						serializationData5 = initLocalRotationArray;
						num = 53;
					}
					else
					{
						serializationData5 = initLocalRotationArray;
						num = 72;
					}
					break;
				}
				case 105:
					shareSerializationData22 = shareSerializationData3;
					num32 = null;
					goto IL_112e;
				case 84:
					num31 = 0;
					goto IL_10e0;
				case 13:
					num24 = list2.Count;
					goto IL_10b6;
				case 46:
					num14 = ExprUtility.Add((num14), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_04cd;
				case 2:
					if (valueOrDefault4 == valueOrDefault2)
					{
						num = 9;
						break;
					}
					goto IL_0737;
				case 68:
					shareSerializationData8 = sharePreBuildData.renderMeshList[num6];
					uniqueSerializationData4 = uniquePreBuildData.renderMeshList[num6];
					num = ((shareSerializationData8 != null && uniqueSerializationData4 != null) ? 116 : 60);
					break;
				case 27:
				{
					TransformData.ShareSerializationData shareSerializationData15 = shareSerializationData16;
					int? num7 = num27;
					valueOrDefault4 = num7.GetValueOrDefault();
					if (shareSerializationData15 == null)
					{
						shareSerializationData17 = shareSerializationData15;
						shareSerializationData18 = shareSerializationData15;
						num = 86;
					}
					else
					{
						shareSerializationData17 = shareSerializationData15;
						shareSerializationData18 = shareSerializationData15;
						num = 28;
					}
					break;
				}
				case 29:
				{
					TransformData.ShareSerializationData shareSerializationData11 = shareSerializationData12;
					int? num7 = num26;
					valueOrDefault3 = num7.GetValueOrDefault();
					if (shareSerializationData11 == null)
					{
						shareSerializationData13 = shareSerializationData11;
						num = 39;
					}
					else
					{
						shareSerializationData13 = shareSerializationData11;
						num = 51;
					}
					break;
				}
				case 10:
					num4 += 1;
					goto IL_0da0;
				case 42:
					num25 = list.Count;
					goto IL_1236;
				case 107:
					num20 = serializationData2.count;
					goto IL_11c6;
				case 31:
					num24 = 0;
					goto IL_10b6;
				case 95:
					if (shareSerializationData.centerTransformIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 111;
						break;
					}
					goto IL_0d2d;
				case 3:
					num5 = num23;
					if (num5 > 0)
					{
						num = 62;
						break;
					}
					goto IL_02ba;
				case 32:
					sharePreBuildData = ((PreBuildSerializeData)(preBuildSerializeData)).GetSharePreBuildData();
					uniquePreBuildData = preBuildSerializeData.uniquePreBuildData;
					obj4 = sharePreBuildData?.proxyMesh;
					num = 44;
					break;
				case 60:
					reason = ZString.Format((string)("renderMesh[{0}] missing"), (num6));
					return (byte)(0) != 0;
				case 116:
				{
					TransformData.ShareSerializationData transformData2 = shareSerializationData8.transformData;
					if (transformData2 == null)
					{
						shareSerializationData4 = transformData2;
						shareSerializationData3 = transformData2;
						num = 105;
					}
					else
					{
						shareSerializationData4 = transformData2;
						shareSerializationData3 = transformData2;
						num = 93;
					}
					break;
				}
				case 93:
				{
					TransformData.ShareSerializationData shareSerializationData2 = shareSerializationData3;
					ExSimpleNativeArray<ExBitFlag8>.SerializationData flagArray = shareSerializationData4.flagArray;
					if (flagArray == null)
					{
						serializationData = flagArray;
						shareSerializationData5 = shareSerializationData2;
						num = 76;
					}
					else
					{
						serializationData = flagArray;
						shareSerializationData5 = shareSerializationData2;
						num = 117;
					}
					break;
				}
				case 11:
					resultCode = ((PreBuildSerializeData)(preBuildSerializeData)).DataValidate();
					num = ((!((ResultCode*)((nint)(&resultCode)))->IsFaild()) ? 32 : 34);
					break;
				case 44:
					shareSerializationData = (VirtualMesh.ShareSerializationData)obj4;
					obj5 = uniquePreBuildData?.proxyMesh;
					num = 98;
					break;
				case 111:
					if (shareSerializationData.centerTransformIndex < valueOrDefault2)
					{
						num = 87;
						break;
					}
					goto IL_0d2d;
				case 112:
				{
					int? num7 = num8;
					valueOrDefault = num7.GetValueOrDefault();
					TransformData.UniqueSerializationData transformData = uniqueSerializationData.transformData;
					if (transformData == null)
					{
						uniqueSerializationData2 = transformData;
						num = 56;
					}
					else
					{
						uniqueSerializationData2 = transformData;
						num = 78;
					}
					break;
				}
				case 90:
					num6 = 0;
					goto IL_0a84;
				case 6:
					if (num4 < num5)
					{
						num = 92;
						break;
					}
					goto IL_02ba;
				case 57:
					reference = ZString.Format((string)(obj), (num2), (num3));
					return (byte)(0) != 0;
				case 52:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0cdc:
					num = 66;
					break;
					IL_1086:
					num3 = num11;
					num2 = num9;
					obj = obj2;
					reference = ref reference2;
					num = 57;
					break;
					IL_04cd:
					num = 80;
					break;
					IL_11c6:
					num21 = num20;
					num = 63;
					break;
					IL_02ba:
					num = 19;
					break;
					IL_0d2d:
					num = 74;
					break;
					IL_1236:
					num28 = num25;
					num = 17;
					break;
					IL_117e:
					num29 = num18;
					shareSerializationData19 = shareSerializationData6;
					num = 8;
					break;
					IL_10b6:
					num30 = num24;
					num = 43;
					break;
					IL_0f3e:
					num27 = num33;
					shareSerializationData16 = shareSerializationData23;
					num = 27;
					break;
					IL_0737:
					num = 94;
					break;
					IL_101c:
					num35 = num19;
					num = 59;
					break;
					IL_10e0:
					num39 = num31;
					num = 79;
					break;
					IL_0f8e:
					num26 = num36;
					shareSerializationData12 = shareSerializationData24;
					num = 29;
					break;
					IL_0b40:
					num = 52;
					break;
					IL_0563:
					num = 95;
					break;
					IL_120c:
					num43 = num12;
					num = 41;
					break;
					IL_03fa:
					num = 46;
					break;
					IL_1260:
					num16 = num13;
					num = 30;
					break;
					IL_112e:
					num45 = num32;
					shareSerializationData30 = shareSerializationData22;
					num = 55;
					break;
					IL_1054:
					num23 = num40;
					num = 3;
					break;
					IL_05d3:
					num = 18;
					break;
					IL_0a84:
					num = 5;
					break;
					IL_0da0:
					num = 6;
					break;
					IL_0971:
					num = 108;
					break;
					IL_0ed4:
					obj7 = obj6;
					num = 12;
					break;
					IL_0fd6:
					num8 = num46;
					num = 112;
					break;
					IL_05f6:
					num = 75;
					break;
					IL_1046:
					num42 = num44;
					num = 89;
					break;
				}
			}
		}

		private void DisableRejectedCloth(MagicaCloth cloth)
		{
			int num = 0;
			PreBuildSerializeData preBuildSerializeData = default;
			object obj4 = default;
			ClothSerializeData clothSerializeData3 = default;
			SelfCollisionConstraint.SerializeData serializeData = default;
			object obj2 = default;
			ClothSerializeData2 clothSerializeData2 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(cloth) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 10:
					preBuildSerializeData = (PreBuildSerializeData)obj4;
					if (preBuildSerializeData != null)
					{
						num = 9;
						break;
					}
					goto IL_00af;
				case 3:
					if (((Behaviour)(cloth)).enabled)
					{
						num = 11;
						break;
					}
					goto IL_0158;
				case 14:
					obj = clothSerializeData3.selfCollisionConstraint;
					goto IL_02b5;
				case 5:
					obj = null;
					goto IL_02b5;
				case 13:
					serializeData = (SelfCollisionConstraint.SerializeData)obj2;
					if (serializeData != null)
					{
						num = 17;
						break;
					}
					goto IL_005e;
				case 17:
					serializeData.syncPartner = null;
					serializeData.syncMode = (SelfCollisionConstraint.SelfCollisionMode)ExprUtility.Multiply((-1691519837), (0));
					goto IL_005e;
				case 16:
					((GameObject)(((UnityEngine.Component)(cloth)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 4:
					obj3 = null;
					goto IL_028e;
				case 12:
					if (((Transform)(((UnityEngine.Component)(cloth)).transform)).childCount == 0)
					{
						num = 8;
						break;
					}
					return;
				case 6:
					obj3 = clothSerializeData2.preBuildData;
					goto IL_028e;
				case 8:
					if (((GameObject)(((UnityEngine.Component)(cloth)).gameObject)).activeSelf)
					{
						num = 16;
						break;
					}
					return;
				case 9:
					preBuildSerializeData.preBuildScriptableObject = null;
					goto IL_00af;
				case 2:
				{
					ClothSerializeData clothSerializeData4 = ((MagicaCloth)(cloth)).SerializeData;
					if (clothSerializeData4 == null)
					{
						clothSerializeData3 = clothSerializeData4;
						num = 5;
					}
					else
					{
						clothSerializeData3 = clothSerializeData4;
						num = 14;
					}
					break;
				}
				case 11:
					((Behaviour)(cloth)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					goto IL_0158;
				case 1:
					if ((UnityEngine.Object)(((UnityEngine.Component)(cloth)).gameObject) != (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject))
					{
						num = 12;
						break;
					}
					return;
				case 7:
					((MagicaCloth)(cloth)).DisableAutoBuild();
					if (!((ClothProcess)(((MagicaCloth)(cloth)).Process)).IsState((4)))
					{
						num = 15;
						break;
					}
					goto IL_00af;
				case 15:
					{
						ClothSerializeData2 clothSerializeData = ((MagicaCloth)(cloth)).GetSerializeData2();
						if (clothSerializeData == null)
						{
							clothSerializeData2 = clothSerializeData;
							num = 4;
						}
						else
						{
							clothSerializeData2 = clothSerializeData;
							num = 6;
						}
						break;
					}
					IL_005e:
					num = 3;
					break;
					IL_02b5:
					obj2 = obj;
					num = 13;
					break;
					IL_00af:
					num = 2;
					break;
					IL_0158:
					num = 1;
					break;
					IL_028e:
					obj4 = obj3;
					num = 10;
					break;
				}
			}
		}

		private static void ClearDanglingSyncPartners(RuntimeSlot[] acceptedSlots, List<(MagicaCloth cloth, string reason)> rejected)
		{
			int num = 13;
			ClothSerializeData clothSerializeData = default;
			SelfCollisionConstraint.SerializeData serializeData = default;
			int num2 = default;
			int num3 = default;
			object obj2 = default;
			MagicaCloth magicaCloth = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = clothSerializeData.selfCollisionConstraint;
					break;
				case 12:
					num = ((!(UnityEngine.Object)(serializeData.syncPartner) == (UnityEngine.Object)(rejected[num2].cloth)) ? 0 : 14);
					continue;
				case 2:
					num3 += 1;
					goto IL_0152;
				case 9:
					if (!(UnityEngine.Object)(serializeData.syncPartner) == (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					goto IL_011d;
				case 8:
					num2 = 0;
					goto IL_016a;
				default:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0152;
				case 3:
					obj = null;
					break;
				case 1:
					obj = null;
					break;
				case 7:
					serializeData = (SelfCollisionConstraint.SerializeData)obj2;
					if (serializeData != null)
					{
						num = 9;
						continue;
					}
					goto IL_011d;
				case 6:
				{
					ClothSerializeData clothSerializeData2 = ((MagicaCloth)(magicaCloth)).SerializeData;
					if (clothSerializeData2 == null)
					{
						clothSerializeData = clothSerializeData2;
						num = 3;
					}
					else
					{
						clothSerializeData = clothSerializeData2;
						num = 4;
					}
					continue;
				}
				case 11:
				{
					MagicaCloth cloth = acceptedSlots[num3].cloth;
					if ((object)cloth == null)
					{
						magicaCloth = cloth;
						num = 1;
					}
					else
					{
						magicaCloth = cloth;
						num = 6;
					}
					continue;
				}
				case 5:
					if (num3 < acceptedSlots.Length)
					{
						num = 11;
						continue;
					}
					return;
				case 10:
					if (num2 < rejected.Count)
					{
						num = 12;
						continue;
					}
					goto IL_011d;
				case 0:
					num2 += 1;
					goto IL_016a;
				case 14:
					{
						serializeData.syncPartner = null;
						serializeData.syncMode = (SelfCollisionConstraint.SelfCollisionMode)(0);
						goto IL_011d;
					}
					IL_016a:
					num = 10;
					continue;
					IL_011d:
					num = 2;
					continue;
					IL_0152:
					num = 5;
					continue;
				}
				obj2 = obj;
				num = 7;
			}
		}

		private unsafe void LogPreBuildRejections(List<(MagicaCloth cloth, string reason)> rejected)
		{
			switch (0)
			{
			default:
			{
				Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
				try
				{
					int num = 6;
					int num2 = default;
					ref Utf16ValueStringBuilder reference3 = default;
					object obj = default;
					string text2 = default;
					MagicaCloth magicaCloth = default;
					ref Utf16ValueStringBuilder reference2 = default;
					while (true)
					{
						ref Utf16ValueStringBuilder reference;
						string text;
						switch (num)
						{
						case 8:
							if (num2 > 0)
							{
								num = 4;
								break;
							}
							goto IL_00e8;
						case 0:
							((Utf16ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3)))->Append((string)(obj));
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("] "));
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(text2));
							num2 = ExprUtility.Add((num2), (1));
							goto IL_01a9;
						case 4:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("; "));
							goto IL_00e8;
						default:
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("[MagClothHandler] "));
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(((UnityEngine.Object)(this)).name));
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" skipped "));
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((rejected.Count));
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(" cloth(s) due to invalid PreBuild data: "));
							num2 = 0;
							goto IL_01a9;
						case 7:
							num = ((num2 >= rejected.Count) ? 5 : 8);
							break;
						case 1:
							(magicaCloth, text2) = rejected[num2];
							((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(91))));
							if (!(UnityEngine.Object)(magicaCloth) != (UnityEngine.Object)(null))
							{
								reference2 = ref utf16ValueStringBuilder;
								num = 3;
							}
							else
							{
								reference2 = ref utf16ValueStringBuilder;
								num = 2;
							}
							break;
						case 2:
							reference = ref reference2;
							text = ((UnityEngine.Object)(magicaCloth)).name;
							goto IL_01f5;
						case 3:
							reference = ref reference2;
							text = "null";
							goto IL_01f5;
						case 5:
							{
								UnityEngine.Debug.LogWarning((utf16ValueStringBuilder.ToString()), (UnityEngine.Object)(this));
								return;
							}
							IL_01f5:
							obj = text;
							reference3 = ref reference;
							num = 0;
							break;
							IL_01a9:
							num = 7;
							break;
							IL_00e8:
							num = 1;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void CaptureRuntimeFallbackSlots()
		{
			int num = 1;
			MagicaCloth magicaCloth = default;
			MagicaCloth[] array2 = default;
			int num5 = default;
			int num6 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					magicaCloth = array2[num5];
					if ((UnityEngine.Object)(magicaCloth) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_008f;
				case 7:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0083;
				case 5:
					num6 = ExprUtility.Add((num6), (1));
					goto IL_00bf;
				case 8:
					if (num6 < array2.Length)
					{
						num = 2;
					}
					else
					{
						num = ((num4 == 0) ? 3 : 0);
					}
					continue;
				default:
					array2 = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponentsInChildren<MagicaCloth>((((byte)(1))) != 0);
					num4 = 0;
					num6 = 0;
					goto IL_00bf;
				case 3:
					clothSlots = Array.Empty<ClothSlotInfo>();
					return;
				case 9:
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 2:
					if ((UnityEngine.Object)(array2[num6]) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					break;
				case 6:
					if (num5 < array2.Length)
					{
						num = 10;
						continue;
					}
					return;
				case 0:
					clothSlots = new ClothSlotInfo[num4];
					num3 = 0;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0083;
				case 4:
					{
						ClothSlotInfo[] array = clothSlots;
						int num2 = num3;
						num3 = num2 + (1);
						array[num2] = new ClothSlotInfo
						{
							cloth = magicaCloth,
							category = (EClothCategory)5
						};
						goto IL_008f;
					}
					IL_00bf:
					num = 8;
					continue;
					IL_008f:
					num = 7;
					continue;
					IL_0083:
					num = 6;
					continue;
				}
				num = 5;
			}
		}

		private static bool IsClothBuiltOrBuilding(MagicaCloth cloth)
		{
			int num = 5;
			ClothProcess clothProcess = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((ClothProcess)(clothProcess)).TeamId > 0;
				case 3:
					clothProcess = ((MagicaCloth)(cloth)).Process;
					if (!((ClothProcess)(clothProcess)).IsState((5)))
					{
						num = 2;
						break;
					}
					goto IL_0026;
				case 2:
					if (!((ClothProcess)(clothProcess)).IsState((6)))
					{
						num = 0;
						break;
					}
					goto IL_0026;
				default:
					num = ((UnityEngine.Object)(cloth) == (UnityEngine.Object)(null) ? 4 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_0026:
					num = 1;
					break;
				}
			}
		}

		private bool EnsureClothsBuilt()
		{
			int num = 15;
			MagicaCloth cloth = default;
			int num3 = default;
			MagicaCloth cloth2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					if (!((Behaviour)(cloth)).enabled)
					{
						num = 8;
						break;
					}
					goto IL_0149;
				case 11:
					num = ((num3 < _slots.Length) ? 1 : 5);
					break;
				case 19:
					num = (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy ? 10 : 16);
					break;
				case 1:
					cloth2 = _slots[num3].cloth;
					if (!(UnityEngine.Object)(cloth2) == (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_02a6;
				case 21:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00c4;
				case 13:
					return (byte)(1) != 0;
				case 4:
					if (!((GameObject)(((UnityEngine.Component)(cloth)).gameObject)).activeSelf)
					{
						num = 0;
						break;
					}
					goto IL_028d;
				case 0:
					((GameObject)(((UnityEngine.Component)(cloth)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_028d;
				case 10:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0179;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					cloth = _slots[num2].cloth;
					if (!(UnityEngine.Object)(cloth) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0325;
				case 18:
					if (!MagClothHandler.IsClothBuiltOrBuilding((MagicaCloth)(cloth)))
					{
						num = 20;
						break;
					}
					goto IL_0325;
				case 2:
					((MagicaCloth)(cloth2)).BuildAndRun();
					goto IL_02a6;
				case 6:
					((MagicaCloth)(cloth)).Initialize();
					goto IL_0325;
				default:
					num = (_clothsBuilt ? 13 : 19);
					break;
				case 8:
					((Behaviour)(cloth)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					goto IL_0149;
				case 17:
					if (!MagClothHandler.IsClothBuiltOrBuilding((MagicaCloth)(cloth2)))
					{
						num = 2;
						break;
					}
					goto IL_02a6;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0179;
				case 12:
					num3 = 0;
					goto IL_00c4;
				case 7:
					num = ((num2 >= _slots.Length) ? 12 : 3);
					break;
				case 9:
					if (!((ClothProcess)(((MagicaCloth)(cloth)).Process)).IsState((4)))
					{
						num = 6;
						break;
					}
					goto IL_0325;
				case 5:
					{
						_clothsBuilt = (byte)(1) != 0;
						return (byte)(1) != 0;
					}
					IL_00c4:
					num = 11;
					break;
					IL_02a6:
					num = 21;
					break;
					IL_0325:
					num = 14;
					break;
					IL_0179:
					num = 7;
					break;
					IL_0149:
					num = 9;
					break;
					IL_028d:
					num = 18;
					break;
				}
			}
		}

		private void PrebuildClothsSilentInTPose()
		{
			int num = 32;
			MagicaCloth cloth2 = default;
			int num3 = default;
			bool flag2 = default;
			bool flag = default;
			Vector3 vector = default;
			int num2 = default;
			MagicaCloth cloth = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					num = (MagClothHandler.HasSyncPreBuildData((MagicaCloth)(cloth2)) ? 2 : 5);
					break;
				case 18:
					((Behaviour)(cloth2)).enabled = (((byte)(0))) != 0;
					goto IL_0451;
				case 8:
					if (num3 < _slots.Length)
					{
						num = 7;
						break;
					}
					if (flag2)
					{
						num = 27;
						break;
					}
					return;
				case 4:
					if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
					{
						return;
					}
					num = 15;
					break;
				case 13:
					flag = (byte)(0) != 0;
					goto IL_00bf;
				case 25:
					if (!_explicitlyDisabled)
					{
						num = 28;
						break;
					}
					return;
				case 33:
					((GameObject)(((UnityEngine.Component)(cloth2)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_0591;
				case 15:
					vector = ((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale;
					if (Mathf.Approximately((vector.x), (1913848805)))
					{
						return;
					}
					num = 35;
					break;
				default:
					if (!_clothsBuilt)
					{
						num = 25;
						break;
					}
					return;
				case 34:
					if (num2 >= _slots.Length)
					{
						if (!flag)
						{
							return;
						}
						num = 3;
					}
					else
					{
						num = 6;
					}
					break;
				case 19:
					if (((GameObject)(((UnityEngine.Component)(cloth)).gameObject)).activeInHierarchy)
					{
						num = 30;
						break;
					}
					goto IL_00bf;
				case 28:
					if (_slots.Length == 0)
					{
						return;
					}
					num = 12;
					break;
				case 23:
					if (!((ClothProcess)(((MagicaCloth)(cloth2)).Process)).IsState((4)))
					{
						num = 29;
						break;
					}
					goto IL_0298;
				case 30:
					if (((ClothProcess)(((MagicaCloth)(cloth)).Process)).IsState((ExprUtility.Add((2018297415), (-2018297411)))))
					{
						num = 0;
						break;
					}
					goto IL_00bf;
				case 6:
					cloth = _slots[num2].cloth;
					if (!(UnityEngine.Object)(cloth) == (UnityEngine.Object)(null))
					{
						num = 24;
						break;
					}
					goto IL_00bf;
				case 21:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_05e7;
				case 35:
					if (Mathf.Approximately((vector.y), (1913848805)))
					{
						return;
					}
					num = 9;
					break;
				case 24:
					if (!MagClothHandler.IsClothBuiltOrBuilding((MagicaCloth)(cloth)))
					{
						num = 19;
						break;
					}
					goto IL_00bf;
				case 16:
					num = ((!((GameObject)(((UnityEngine.Component)(cloth2)).gameObject)).activeInHierarchy) ? 22 : 23);
					break;
				case 7:
					cloth2 = _slots[num3].cloth;
					if (!(UnityEngine.Object)(cloth2) == (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					goto IL_062e;
				case 1:
					flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_062e;
				case 11:
					num3 += 1;
					goto IL_04bc;
				case 9:
					if (Mathf.Approximately((vector.z), (1913848805)))
					{
						return;
					}
					num = 14;
					break;
				case 20:
					if (!MagClothHandler.IsClothBuiltOrBuilding((MagicaCloth)(cloth2)))
					{
						num = 26;
						break;
					}
					goto IL_062e;
				case 0:
					if (MagClothHandler.HasSyncPreBuildData((MagicaCloth)(cloth)))
					{
						num = 36;
						break;
					}
					goto IL_00bf;
				case 22:
					flag = (byte)(0) != 0;
					goto IL_062e;
				case 3:
					_clothsBuilt = (byte)(1) != 0;
					return;
				case 14:
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(1) != 0;
					num3 = 0;
					goto IL_04bc;
				case 29:
					((MagicaCloth)(cloth2)).Initialize();
					goto IL_0298;
				case 12:
					if (!MagicaManager.IsPlaying())
					{
						return;
					}
					num = 4;
					break;
				case 5:
					flag = (byte)(0) != 0;
					goto IL_062e;
				case 31:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_062e;
				case 2:
					if (!((GameObject)(((UnityEngine.Component)(cloth2)).gameObject)).activeSelf)
					{
						num = 10;
						break;
					}
					goto IL_0591;
				case 10:
					if (((Behaviour)(cloth2)).enabled)
					{
						num = 18;
						break;
					}
					goto IL_0451;
				case 17:
					num = (((ClothProcess)(((MagicaCloth)(cloth2)).Process)).IsState((ExprUtility.Add((2018297415), (-2018297411)))) ? 1 : 31);
					break;
				case 36:
					((MagicaCloth)(cloth)).BuildAndRun();
					if (!MagClothHandler.IsClothBuiltOrBuilding((MagicaCloth)(cloth)))
					{
						num = 13;
						break;
					}
					goto IL_00bf;
				case 27:
					{
						num2 = 0;
						goto IL_05e7;
					}
					IL_0298:
					num = 17;
					break;
					IL_00bf:
					num = 21;
					break;
					IL_0451:
					num = 33;
					break;
					IL_04bc:
					num = 8;
					break;
					IL_062e:
					num = 11;
					break;
					IL_05e7:
					num = 34;
					break;
					IL_0591:
					num = 16;
					break;
				}
			}
		}

		private static bool HasSyncPreBuildData(MagicaCloth cloth)
		{
			int num = 1;
			PreBuildSerializeData preBuildSerializeData = default;
			ClothSerializeData2 clothSerializeData2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					return ((PreBuildSerializeData)(preBuildSerializeData)).GetSharePreBuildData() != null;
				case 7:
				{
					ClothSerializeData2 clothSerializeData = ((MagicaCloth)(cloth)).GetSerializeData2();
					if (clothSerializeData == null)
					{
						clothSerializeData2 = clothSerializeData;
						num = 0;
					}
					else
					{
						clothSerializeData2 = clothSerializeData;
						num = 8;
					}
					break;
				}
				default:
					num = ((UnityEngine.Object)(cloth) == (UnityEngine.Object)(null) ? 5 : 7);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					if (preBuildSerializeData.enabled)
					{
						num = 2;
						break;
					}
					goto IL_0063;
				case 8:
					obj2 = clothSerializeData2.preBuildData;
					goto IL_00fb;
				case 0:
					obj2 = null;
					goto IL_00fb;
				case 2:
					if (preBuildSerializeData.uniquePreBuildData != null)
					{
						num = 6;
						break;
					}
					goto IL_0063;
				case 9:
					preBuildSerializeData = (PreBuildSerializeData)obj;
					if (preBuildSerializeData != null)
					{
						num = 3;
						break;
					}
					goto IL_0063;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_00fb:
					obj = obj2;
					num = 9;
					break;
					IL_0063:
					num = 4;
					break;
				}
			}
		}

		public void PrepareForCutsceneSpawn()
		{
			int num = 2;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((MagClothHandler)(this)).SetCutsceneCameraCullingDisabled((((byte)(1))) != 0);
					flag = (int)((MagClothHandler)(this)).LifecycleState == 2;
					_hasPendingTeleportCheck = (byte)(0) != 0;
					((MagClothHandler)(this)).SetAllComponentEnabled((((byte)(0))) != 0);
					if (!((MagClothHandler)(this)).IsFakeHidden())
					{
						num = 5;
						break;
					}
					goto IL_00c7;
				case 5:
					if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
					{
						goto IL_00c7;
					}
					num = 7;
					break;
				case 1:
					((MagClothHandler)(this)).EnableMagicCloth((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 4:
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)3));
					_suspendedByFakeHidden = ((MagClothHandler)(this)).IsFakeHidden();
					((MagClothHandler)(this)).SyncRouterRegistration((((byte)(0))) != 0);
					_isDirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 0:
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)(0)));
					_isDirty = (byte)(0) != 0;
					return;
				case 6:
					((MagClothHandler)(this)).EnsureSlotsCaptured();
					_explicitlyDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = ((_slots.Length == 0) ? 0 : 3);
					break;
				default:
					num = ((!Application.isPlaying) ? 1 : 6);
					break;
				case 7:
					{
						((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)ExprUtility.Xor((-2097817526), (-2097817525))));
						_suspendedByFakeHidden = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						((MagClothHandler)(this)).SyncRouterRegistration(((flag ? ((byte)1) : ((byte)0))) != 0);
						((MagClothHandler)(this)).ScheduleFlush();
						return;
					}
					IL_00c7:
					num = 4;
					break;
				}
			}
		}

		public void EnableMagicCloth(bool state)
		{
			int num = 6;
			MagicaCloth[] array = default;
			int num5 = default;
			int num4 = default;
			MagClothHandler magClothHandler3 = default;
			MagicaCloth cloth = default;
			MagClothHandler magClothHandler = default;
			int num2 = default;
			while (true)
			{
				MagClothHandler magClothHandler2;
				int num3;
				switch (num)
				{
				case 0:
					if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
					{
						goto IL_01ba;
					}
					num = 23;
					break;
				case 8:
					if (!(UnityEngine.Object)(array[num5]) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0145;
				case 24:
					((MagClothHandler)(this)).SetAllComponentEnabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)3));
					_suspendedByFakeHidden = ((MagClothHandler)(this)).IsFakeHidden();
					_hasPendingTeleportCheck = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((MagClothHandler)(this)).SyncRouterRegistration((((byte)(0))) != 0);
					_isDirty = (byte)(0) != 0;
					return;
				case 18:
					array = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponentsInChildren<MagicaCloth>((((byte)(1))) != 0);
					num5 = 0;
					goto IL_04d0;
				default:
					num = ((!Application.isPlaying) ? 4 : 1);
					break;
				case 15:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0219;
				case 19:
					magClothHandler2 = magClothHandler3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0510;
				case 21:
					if (clothSlots.Length != 0)
					{
						num = 13;
						break;
					}
					goto IL_0426;
				case 17:
					if (num5 >= array.Length)
					{
						goto IL_0183;
					}
					num = 8;
					break;
				case 20:
					if (!state)
					{
						magClothHandler3 = this;
						num = 19;
					}
					else
					{
						magClothHandler3 = this;
						num = 5;
					}
					break;
				case 11:
					((Behaviour)(cloth)).enabled = ((state ? ((byte)1) : ((byte)0))) != 0;
					((GameObject)(((UnityEngine.Component)(cloth)).gameObject)).SetActive(((state ? ((byte)1) : ((byte)0))) != 0);
					goto IL_019d;
				case 10:
					((MagClothHandler)(magClothHandler)).LifecycleState = (EClothLifecycleState)(((byte)num2));
					return;
				case 3:
					num5 += 1;
					goto IL_04d0;
				case 23:
					if ((int)((MagClothHandler)(this)).LifecycleState != 2)
					{
						num = 2;
						break;
					}
					return;
				case 7:
					if (num4 < clothSlots.Length)
					{
						num = 16;
						break;
					}
					goto IL_0183;
				case 9:
					if (!((MagClothHandler)(this)).IsFakeHidden())
					{
						num = 0;
						break;
					}
					goto IL_01ba;
				case 4:
					if (clothSlots != null)
					{
						num = 21;
						break;
					}
					goto IL_0426;
				case 13:
					num4 = 0;
					goto IL_0219;
				case 16:
					cloth = clothSlots[num4].cloth;
					if (!(UnityEngine.Object)(cloth) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_019d;
				case 12:
					((Behaviour)(array[num5])).enabled = ((state ? ((byte)1) : ((byte)0))) != 0;
					((GameObject)(((UnityEngine.Component)(array[num5])).gameObject)).SetActive(((state ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0145;
				case 14:
					if (_slots.Length == 0)
					{
						goto IL_0432;
					}
					num = 9;
					break;
				case 22:
					((MagClothHandler)(this)).SetAllComponentEnabled((((byte)(0))) != 0);
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)(0)));
					_suspendedByFakeHidden = (byte)(0) != 0;
					_hasPendingTeleportCheck = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((MagClothHandler)(this)).SyncRouterRegistration((((byte)(0))) != 0);
					_isDirty = (byte)(0) != 0;
					return;
				case 2:
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)(1)));
					_suspendedByFakeHidden = (byte)(0) != 0;
					((MagClothHandler)(this)).SyncRouterRegistration((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((MagClothHandler)(this)).ScheduleFlush();
					return;
				case 5:
					magClothHandler2 = magClothHandler3;
					num3 = 2;
					goto IL_0510;
				case 1:
					{
						((MagClothHandler)(this)).EnsureSlotsCaptured();
						_explicitlyDisabled = (state ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
						if (state)
						{
							num = 14;
							break;
						}
						goto IL_0432;
					}
					IL_0510:
					num2 = num3;
					magClothHandler = magClothHandler2;
					num = 10;
					break;
					IL_0432:
					num = 22;
					break;
					IL_0219:
					num = 7;
					break;
					IL_0145:
					num = 3;
					break;
					IL_019d:
					num = 15;
					break;
					IL_04d0:
					num = 17;
					break;
					IL_0183:
					num = 20;
					break;
					IL_01ba:
					num = 24;
					break;
					IL_0426:
					num = 18;
					break;
				}
			}
		}

		public void SuspendSimulation()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((MagClothHandler)(this)).IsFakeHidden())
					{
						num = 4;
						break;
					}
					return;
				case 0:
					num = (((int)((MagClothHandler)(this)).LifecycleState == 3) ? 3 : 2);
					break;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 5;
					break;
				case 5:
					((MagClothHandler)(this)).EnsureSlotsCaptured();
					if (((MagClothHandler)(this)).LifecycleState == EClothLifecycleState.Disabled)
					{
						return;
					}
					num = 0;
					break;
				case 4:
					_suspendedByFakeHidden = (byte)(1) != 0;
					return;
				case 2:
					((MagClothHandler)(this)).SetAllComponentEnabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)3));
					_suspendedByFakeHidden = ((MagClothHandler)(this)).IsFakeHidden();
					_hasPendingTeleportCheck = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((MagClothHandler)(this)).SyncRouterRegistration((((byte)(0))) != 0);
					_isDirty = (byte)(0) != 0;
					return;
				}
			}
		}

		public void ResumeSimulation(bool deferToLateUpdate = true)
		{
						goto __obf_state_436_default;
			__obf_state_436_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_436_3;
			__obf_state_436_6:
				if ((int)((MagClothHandler)(this)).LifecycleState != 3)
				{
					return;
				}
				goto __obf_state_436_7;
			__obf_state_436_0:
				((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)(1)));
				_suspendedByFakeHidden = (byte)(0) != 0;
				((MagClothHandler)(this)).SyncRouterRegistration((((byte)(0))) != 0);
				if (!deferToLateUpdate)
				{
					goto __obf_state_436_8;
				}
				goto IL_004e;
			__obf_state_436_3:
				((MagClothHandler)(this)).EnsureSlotsCaptured();
				if (!_explicitlyDisabled)
				{
					goto __obf_state_436_2;
				}
				return;
			__obf_state_436_8:
				if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
				{
					goto IL_004e;
				}
				goto __obf_state_436_4;
			__obf_state_436_7:
				if (((MagClothHandler)(this)).IsFakeHidden())
				{
					return;
				}
				goto __obf_state_436_0;
			__obf_state_436_2:
				if (_slots.Length == 0)
				{
					return;
				}
				goto __obf_state_436_6;
			__obf_state_436_1:
				((MagClothHandler)(this)).ScheduleFlush();
				return;
			__obf_state_436_4:
				{
					((MagClothHandler)(this)).FlushDirtyFrame();
					return;
				}
			IL_004e:
				goto __obf_state_436_1;


		}

		public unsafe void ResetForPoolReturn()
		{
			int num = 11;
			int num5 = default;
			RuntimeSlot runtimeSlot = default;
			int num3 = default;
			MagicaCloth cloth = default;
			MagClothHandler magClothHandler3 = default;
			MagClothHandler magClothHandler = default;
			int num2 = default;
			while (true)
			{
				MagClothHandler magClothHandler2;
				int num4;
				switch (num)
				{
				case 0:
					num5 = 0;
					goto IL_00da;
				case 19:
					runtimeSlot = _slots[num3];
					cloth = runtimeSlot.cloth;
					if (!(UnityEngine.Object)(cloth) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_00b6;
				case 18:
					if (_slots.Length == 0)
					{
						magClothHandler3 = this;
						num = 15;
					}
					else
					{
						magClothHandler3 = this;
						num = 14;
					}
					break;
				default:
					num = (Application.isPlaying ? 5 : 4);
					break;
				case 14:
					magClothHandler2 = magClothHandler3;
					num4 = 3;
					goto IL_0432;
				case 8:
					runtimeSlot.hasEnvWind = (byte)(0) != 0;
					runtimeSlot.hasEnvGravity = (byte)(0) != 0;
					runtimeSlot.paramDirty = (byte)(0) != 0;
					runtimeSlot.colliderDirty = (byte)(0) != 0;
					runtimeSlot.pendingReset = (byte)(0) != 0;
					((MagClothHandler)(this)).SetEditorExtCount((MagClothHandler.RuntimeSlot)(runtimeSlot), (ExprUtility.Multiply((-1691519837), (0))));
					if (((Behaviour)(cloth)).enabled)
					{
						num = 2;
						break;
					}
					goto IL_00b6;
				case 20:
					num = ((num3 >= _slots.Length) ? 3 : 19);
					break;
				case 4:
					((MagClothHandler)(this)).EnableMagicCloth((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 7:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00da;
				case 9:
					if (num5 < _poseColliderDrivers.Length)
					{
						num = 13;
						break;
					}
					goto IL_01ff;
				case 13:
					if ((UnityEngine.Object)(_poseColliderDrivers[num5]) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0315;
				case 10:
					((ClothBaselineSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref runtimeSlot.baseline)))->RestoreTo((MagicaCloth)(cloth));
					runtimeSlot.paramModified = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					runtimeSlot.colliderModified = (byte)(0) != 0;
					runtimeSlot.needsSyncOnEnable = _clothsBuilt;
					goto IL_0087;
				case 16:
					if (!runtimeSlot.colliderModified)
					{
						goto IL_0087;
					}
					goto IL_00c2;
				case 3:
					if (_poseColliderDrivers != null)
					{
						num = 0;
						break;
					}
					goto IL_01ff;
				case 2:
					((Behaviour)(cloth)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					goto IL_00b6;
				case 6:
					((MagPoseColliderDriver)(_poseColliderDrivers[num5])).ResetToRest();
					goto IL_0315;
				case 15:
					magClothHandler2 = magClothHandler3;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0432;
				case 1:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01c0;
				case 12:
					if (!runtimeSlot.paramModified)
					{
						num = 16;
						break;
					}
					goto IL_00c2;
				case 5:
					((MagClothHandler)(this)).EnsureSlotsCaptured();
					((MagClothHandler)(this)).UnregisterFromRouterIfNeeded();
					_explicitlyDisabled = (byte)(0) != 0;
					_overrides.Clear();
					_leases.Clear();
					_matchedAutoHandlers.Clear();
					_autoLeaseItems.Clear();
					_autoSuppressSources.Clear();
					((MagClothHandler)(this)).SetCutsceneCameraCullingDisabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num3 = 0;
					goto IL_01c0;
				case 17:
					{
						((MagClothHandler)(magClothHandler)).LifecycleState = (EClothLifecycleState)(((byte)num2));
						_suspendedByFakeHidden = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						_hasPendingTeleportCheck = (byte)(0) != 0;
						_isDirty = (byte)(0) != 0;
						return;
					}
					IL_0432:
					num2 = num4;
					magClothHandler = magClothHandler2;
					num = 17;
					break;
					IL_01c0:
					num = 20;
					break;
					IL_00c2:
					num = 10;
					break;
					IL_0087:
					num = 8;
					break;
					IL_0315:
					num = 7;
					break;
					IL_01ff:
					num = 18;
					break;
					IL_00da:
					num = 9;
					break;
					IL_00b6:
					num = 1;
					break;
				}
			}
		}

		private void SetCutsceneCameraCullingDisabled(bool disabled)
		{
			int num = 1;
			int num3 = default;
			CullingSettings cullingSettings2 = default;
			RuntimeSlot runtimeSlot = default;
			ClothSerializeData clothSerializeData2 = default;
			object obj = default;
			CullingSettings cullingSettings3 = default;
			int cameraCullingMode = default;
			while (true)
			{
				CullingSettings cullingSettings;
				int num2;
				object obj2;
				switch (num)
				{
				case 10:
					_cutsceneCullingDisabled = disabled;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00af;
				case 7:
					cullingSettings = cullingSettings2;
					num2 = 0;
					break;
				case 8:
				{
					ClothSerializeData clothSerializeData = ((MagicaCloth)(runtimeSlot.cloth)).SerializeData;
					if (clothSerializeData == null)
					{
						clothSerializeData2 = clothSerializeData;
						num = 9;
					}
					else
					{
						clothSerializeData2 = clothSerializeData;
						num = 11;
					}
					continue;
				}
				case 2:
					runtimeSlot = _slots[num3];
					if (!(UnityEngine.Object)(runtimeSlot.cloth) == (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					goto IL_00ba;
				case 11:
					obj2 = clothSerializeData2.cullingSettings;
					goto IL_019b;
				case 0:
					if (num3 >= _slots.Length)
					{
						return;
					}
					num = 2;
					continue;
				case 5:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00af;
				case 9:
					obj2 = null;
					goto IL_019b;
				default:
					if (_cutsceneCullingDisabled == disabled)
					{
						return;
					}
					num = 10;
					continue;
				case 6:
				{
					CullingSettings cullingSettings4 = ((MagicaCloth)(runtimeSlot.cloth)).SerializeData.cullingSettings;
					if (!disabled)
					{
						cullingSettings2 = cullingSettings4;
						num = 12;
					}
					else
					{
						cullingSettings2 = cullingSettings4;
						num = 7;
					}
					continue;
				}
				case 4:
					if (obj != null)
					{
						num = 6;
						continue;
					}
					goto IL_00ba;
				case 3:
					cullingSettings3.cameraCullingMode = (CullingSettings.CameraCullingMode)cameraCullingMode;
					goto IL_00ba;
				case 12:
					{
						cullingSettings = cullingSettings2;
						num2 = (int)runtimeSlot.baseline.cameraCullingMode;
						break;
					}
					IL_00ba:
					num = 5;
					continue;
					IL_00af:
					num = 0;
					continue;
					IL_019b:
					obj = obj2;
					num = 4;
					continue;
				}
				cameraCullingMode = num2;
				cullingSettings3 = cullingSettings;
				num = 3;
			}
		}

		private void EvaluatePoseColliderDrivers(bool force)
		{
			int num2 = default;
			MagPoseColliderDriver magPoseColliderDriver = default;
						goto __obf_state_437_default;
			__obf_state_437_4:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00b7;
			__obf_state_437_6:
				if (((Behaviour)(magPoseColliderDriver)).isActiveAndEnabled)
				{
					goto __obf_state_437_1;
				}
				goto IL_004b;
			__obf_state_437_2:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00b7;
			__obf_state_437_default:
				if (_poseColliderDrivers != null)
				{
					goto __obf_state_437_2;
				}
				return;
			__obf_state_437_1:
				((MagPoseColliderDriver)(magPoseColliderDriver)).EvaluateNow(((force ? ((byte)1) : ((byte)0))) != 0);
				goto IL_004b;
			__obf_state_437_3:
				magPoseColliderDriver = _poseColliderDrivers[num2];
				if ((UnityEngine.Object)(magPoseColliderDriver) != (UnityEngine.Object)(null))
				{
					goto __obf_state_437_6;
				}
				goto IL_004b;
			__obf_state_437_5:
				{
					if (num2 < _poseColliderDrivers.Length)
					{
						goto __obf_state_437_3;
					}
					return;
				}
			IL_00b7:
				goto __obf_state_437_5;
			IL_004b:
				goto __obf_state_437_4;


		}

		public unsafe void ResetSessionState()
		{
			int num = 20;
			int num2 = default;
			RuntimeSlot runtimeSlot = default;
			RuntimeSlot runtimeSlot4 = default;
			int num3 = default;
			int num6 = default;
			bool explicitlyDisabled = default;
			RuntimeSlot runtimeSlot2 = default;
			int paramModified = default;
			while (true)
			{
				RuntimeSlot runtimeSlot3;
				int num5;
				int num4;
				switch (num)
				{
				case 35:
					if (!_slotsCaptured)
					{
						return;
					}
					num = 22;
					break;
				case 31:
					num2 += 1;
					goto IL_0580;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 35;
					break;
				case 13:
				{
					RuntimeSlot runtimeSlot5 = runtimeSlot;
					if (!runtimeSlot.hasEnvWind)
					{
						runtimeSlot4 = runtimeSlot5;
						num = 7;
					}
					else
					{
						runtimeSlot4 = runtimeSlot5;
						num = 10;
					}
					break;
				}
				case 10:
					runtimeSlot3 = runtimeSlot4;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_068a;
				case 33:
					runtimeSlot = _slots[num3];
					if (!(UnityEngine.Object)(runtimeSlot.cloth) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_03c1;
				case 23:
					if (num2 >= _poseColliderDrivers.Length)
					{
						return;
					}
					num = 0;
					break;
				case 7:
					runtimeSlot3 = runtimeSlot4;
					num5 = (runtimeSlot.hasEnvGravity ? 1 : 0);
					goto IL_068a;
				case 26:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0554;
				case 16:
					if (_leases.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 17;
						break;
					}
					goto IL_0331;
				case 28:
				{
					int num7 = num6;
					_explicitlyDisabled = (byte)(0) != 0;
					_overrides.Clear();
					_leases.Clear();
					_autoSuppressSources.Clear();
					((MagClothHandler)(this)).SetCutsceneCameraCullingDisabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (num7 != 0)
					{
						if (explicitlyDisabled)
						{
							num = 29;
							break;
						}
						goto IL_0385;
					}
					return;
				}
				case 18:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0554;
				case 0:
					if ((UnityEngine.Object)(_poseColliderDrivers[num2]) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0391;
				case 30:
					((MagClothHandler)(this)).MarkDirty((EClothCategoryMask)(63), (((byte)(1))) != 0, (((byte)(1))) != 0);
					return;
				case 17:
					num4 = ((_autoSuppressSources.Count > 0) ? 1 : 0);
					goto IL_0660;
				case 24:
					num = (((MagClothHandler)(this)).IsActiveLifecycle() ? 30 : 18);
					break;
				case 25:
					runtimeSlot.paramDirty = (byte)(0) != 0;
					runtimeSlot.colliderDirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_03c1;
				case 22:
					explicitlyDisabled = _explicitlyDisabled;
					if (!explicitlyDisabled)
					{
						num = 6;
						break;
					}
					goto IL_0331;
				case 9:
					num = ((num3 < _slots.Length) ? 33 : 1);
					break;
				case 3:
					if (runtimeSlot.hasEnvGravity)
					{
						num = 4;
						break;
					}
					goto IL_00ad;
				case 15:
					if (!runtimeSlot.paramModified)
					{
						num = 34;
						break;
					}
					goto IL_0628;
				case 21:
					num4 = 1;
					goto IL_0660;
				case 27:
					if (!((MagClothHandler)(this)).IsFakeHidden())
					{
						num = 32;
						break;
					}
					goto IL_01b3;
				case 29:
					if (_slots.Length != 0)
					{
						num = 11;
						break;
					}
					goto IL_0385;
				case 32:
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)ExprUtility.Xor((-2097817526), (-2097817525))));
					_suspendedByFakeHidden = (byte)(0) != 0;
					((MagClothHandler)(this)).SyncRouterRegistration((((byte)(0))) != 0);
					((MagClothHandler)(this)).ScheduleFlush();
					return;
				case 2:
					((MagicaCloth)(runtimeSlot.cloth)).SerializeData.wind.influence = Mathf.Clamp((runtimeSlot.envWindInfluence), (1913848805), (-1492999995));
					goto IL_058c;
				case 34:
					if (!runtimeSlot.colliderModified)
					{
						goto IL_0325;
					}
					goto IL_0628;
				case 14:
					runtimeSlot2.paramModified = (byte)paramModified != 0;
					runtimeSlot.colliderModified = (byte)(0) != 0;
					runtimeSlot.needsSyncOnEnable = _clothsBuilt;
					goto IL_0325;
				case 1:
					if (_poseColliderDrivers != null)
					{
						num = 12;
						break;
					}
					return;
				case 11:
					if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
					{
						num = 27;
						break;
					}
					goto IL_01b3;
				case 12:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0580;
				case 19:
					((ClothBaselineSnapshot*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref runtimeSlot.baseline)))->RestoreTo((MagicaCloth)(runtimeSlot.cloth));
					if (runtimeSlot.hasEnvWind)
					{
						num = 2;
						break;
					}
					goto IL_058c;
				case 8:
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)3));
					_suspendedByFakeHidden = ((MagClothHandler)(this)).IsFakeHidden();
					goto IL_0385;
				case 5:
					((MagPoseColliderDriver)(_poseColliderDrivers[num2])).ResetToRest();
					goto IL_0391;
				case 4:
					((MagicaCloth)(runtimeSlot.cloth)).SerializeData.gravity = runtimeSlot.envGravity;
					((MagicaCloth)(runtimeSlot.cloth)).SerializeData.gravityDirection = runtimeSlot.envGravityDir;
					goto IL_00ad;
				case 6:
					{
						if (_overrides.Count <= 0)
						{
							num = 16;
							break;
						}
						goto IL_0331;
					}
					IL_0385:
					num = 24;
					break;
					IL_0580:
					num = 23;
					break;
					IL_0331:
					num = 21;
					break;
					IL_0325:
					num = 25;
					break;
					IL_058c:
					num = 3;
					break;
					IL_0554:
					num = 9;
					break;
					IL_01b3:
					num = 8;
					break;
					IL_0628:
					num = 19;
					break;
					IL_00ad:
					num = 13;
					break;
					IL_03c1:
					num = 26;
					break;
					IL_0660:
					num6 = num4;
					num = 28;
					break;
					IL_068a:
					paramModified = num5;
					runtimeSlot2 = runtimeSlot3;
					num = 14;
					break;
					IL_0391:
					num = 31;
					break;
				}
			}
		}

		public void NotifyStationTeleportIfMoved(Vector3 prevWorldPos, Quaternion prevWorldRot)
		{
						goto __obf_state_438_default;
			__obf_state_438_6:
				if (_slotsCaptured)
				{
					goto __obf_state_438_2;
				}
				return;
			__obf_state_438_4:
				((MagClothHandler)(this)).SetCutsceneCameraCullingDisabled((((byte)(1))) != 0);
				if ((int)((MagClothHandler)(this)).LifecycleState == 2)
				{
					goto __obf_state_438_7;
				}
				return;
			__obf_state_438_5:
				if (_slots.Length == 0)
				{
					return;
				}
				goto __obf_state_438_9;
			__obf_state_438_0:
				_hasPendingTeleportCheck = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				_teleportPrevPos = prevWorldPos;
				_teleportPrevRot = prevWorldRot;
				goto IL_00a3;
			__obf_state_438_2:
				if (!_explicitlyDisabled)
				{
					goto __obf_state_438_5;
				}
				return;
			__obf_state_438_7:
				if (!_hasPendingTeleportCheck)
				{
					goto __obf_state_438_0;
				}
				goto IL_00a3;
			__obf_state_438_3:
				if (!((MagClothHandler)(this)).IsFakeHidden())
				{
					goto __obf_state_438_8;
				}
				goto IL_010d;
			__obf_state_438_9:
				if ((int)((MagClothHandler)(this)).LifecycleState == 3)
				{
					goto __obf_state_438_3;
				}
				goto IL_010d;
			__obf_state_438_default:
				if (Application.isPlaying)
				{
					goto __obf_state_438_6;
				}
				return;
			__obf_state_438_8:
				((MagClothHandler)(this)).PrepareForCutsceneSpawn();
				return;
			__obf_state_438_1:
				{
					((MagClothHandler)(this)).ScheduleFlush();
					return;
				}
			IL_00a3:
				goto __obf_state_438_1;
			IL_010d:
				goto __obf_state_438_4;


		}

		public void SetOverride(int sourceId, EClothCategoryMask mask, in ClothParamOverride param, int priority = 0)
		{
			int num = 0;
			int index = default;
			int num2 = default;
			int num3 = default;
			OverrideEntry overrideEntry = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					index = num2;
					goto IL_01fd;
				case 6:
					_overrides.RemoveAt(num3);
					goto IL_00c5;
				case 5:
					if (num2 >= _overrides.Count)
					{
						goto IL_01fd;
					}
					num = 2;
					break;
				case 1:
					((MagClothHandler)(this)).MarkDirty((EClothCategoryMask)((int)mask), (((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_00c5;
				case 7:
					index = _overrides.Count;
					num2 = 0;
					goto IL_0062;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0062;
				default:
					((MagClothHandler)(this)).EnsureSlotsCaptured();
					num = ((mask != EClothCategoryMask.None) ? 11 : 8);
					break;
				case 4:
					_overrides[num3] = overrideEntry;
					return;
				case 11:
					overrideEntry = new OverrideEntry
					{
						sourceId = sourceId,
						priority = priority,
						mask = mask,
						param = param
					};
					num3 = ((MagClothHandler)(this)).FindOverride((sourceId));
					num = ((num3 >= 0) ? 3 : 1);
					break;
				case 3:
				{
					OverrideEntry overrideEntry2 = _overrides[num3];
					((MagClothHandler)(this)).MarkDirty((EClothCategoryMask)((int)(overrideEntry2.mask | mask)), (((byte)(1))) != 0, (((byte)(0))) != 0);
					num = ((overrideEntry2.priority != priority) ? 6 : 4);
					break;
				}
				case 8:
					((MagClothHandler)(this)).ClearOverride((sourceId));
					return;
				case 2:
					num = ((_overrides[num2].priority <= priority) ? 10 : 9);
					break;
				case 12:
					{
						_overrides.Insert(index, overrideEntry);
						return;
					}
					IL_0062:
					num = 5;
					break;
					IL_01fd:
					num = 12;
					break;
					IL_00c5:
					num = 7;
					break;
				}
			}
		}

		public void ClearOverride(int sourceId)
		{
			int num2 = default;
						goto __obf_state_439_default;
			__obf_state_439_default:
				if (!_slotsCaptured)
				{
					return;
				}
				goto __obf_state_439_3;
			__obf_state_439_0:
				num2 = ((MagClothHandler)(this)).FindOverride((sourceId));
				if (num2 >= 0)
				{
					goto __obf_state_439_2;
				}
				return;
			__obf_state_439_3:
				if (_overrides.Count == 0)
				{
					return;
				}
				goto __obf_state_439_0;
			__obf_state_439_2:
				{
					OverrideEntry overrideEntry = _overrides[num2];
					_overrides.RemoveAt(num2);
					((MagClothHandler)(this)).MarkDirty((EClothCategoryMask)((int)overrideEntry.mask), (((byte)(1))) != 0, (((byte)(0))) != 0);
					return;
				}


		}

		public bool SyncExternalEnvironmentBaseline(MagicaCloth cloth, float windInfluence, bool updateGravity = false, float gravity = 0f, float3 gravityDirection = default(float3), bool subParamsChanged = false)
		{
			int num = 11;
			bool flag = default;
			RuntimeSlot runtimeSlot = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 12:
					flag = (byte)(1) != 0;
					goto IL_02ae;
				case 3:
					if (math.lengthsq(((runtimeSlot.envGravityDir) - (gravityDirection))) > -1114971619)
					{
						goto IL_005d;
					}
					goto IL_02ae;
				case 0:
					((MagClothHandler)(this)).ScheduleFlush();
					goto IL_018a;
				case 1:
					if (Mathf.Approximately((runtimeSlot.envGravity), (gravity)))
					{
						num = 3;
						break;
					}
					goto IL_005d;
				case 6:
					num3 = (((Mathf.Approximately((runtimeSlot.envWindInfluence), (windInfluence)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_02d4;
				case 5:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_02a3;
				case 8:
					if (runtimeSlot.hasEnvGravity)
					{
						num = 1;
						break;
					}
					goto IL_005d;
				case 9:
					runtimeSlot = _slots[num4];
					if (!(UnityEngine.Object)(runtimeSlot.cloth) != (UnityEngine.Object)(cloth))
					{
						if (!subParamsChanged)
						{
							num = 15;
							break;
						}
						goto IL_0065;
					}
					num = 5;
					break;
				case 13:
					num3 = 1;
					goto IL_02d4;
				case 14:
					return (byte)(1) != 0;
				case 10:
					num = ((num4 >= _slots.Length) ? 2 : 9);
					break;
				case 4:
					runtimeSlot.paramModified = (byte)(1) != 0;
					runtimeSlot.paramDirty = (byte)(1) != 0;
					runtimeSlot.needsSyncOnEnable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (((MagClothHandler)(this)).IsActiveLifecycle())
					{
						num = 0;
						break;
					}
					goto IL_018a;
				default:
					((MagClothHandler)(this)).EnsureSlotsCaptured();
					num4 = 0;
					goto IL_02a3;
				case 16:
					runtimeSlot.hasEnvGravity = (byte)(1) != 0;
					runtimeSlot.envGravity = gravity;
					runtimeSlot.envGravityDir = gravityDirection;
					goto IL_00cc;
				case 7:
					flag = (byte)num2 != 0;
					runtimeSlot.hasEnvWind = (byte)(1) != 0;
					runtimeSlot.envWindInfluence = windInfluence;
					if (updateGravity)
					{
						num = 8;
						break;
					}
					goto IL_00cc;
				case 15:
					if (runtimeSlot.hasEnvWind)
					{
						num = 6;
						break;
					}
					goto IL_0065;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_02a3:
					num = 10;
					break;
					IL_00cc:
					if (flag)
					{
						num = 4;
						break;
					}
					goto IL_018a;
					IL_02d4:
					num2 = num3;
					num = 7;
					break;
					IL_02ae:
					num = 16;
					break;
					IL_018a:
					num = 14;
					break;
					IL_005d:
					num = 12;
					break;
					IL_0065:
					num = 13;
					break;
				}
			}
		}

		public unsafe void AcquireExternalColliders(int ownerId, IReadOnlyList<(ColliderComponent collider, EClothCategoryMask affectMask)> items)
		{
			int num = 8;
			int num2 = default;
			ColliderLease colliderLease = default;
			EClothCategoryMask eClothCategoryMask = default;
			EClothCategoryMask eClothCategoryMask2 = default;
			ColliderComponent colliderComponent = default;
			EClothCategoryMask eClothCategoryMask3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 += 1;
					goto IL_0082;
				case 5:
					colliderLease = ((MagClothHandler)(this)).GetOrCreateLease((ownerId), out *(EClothCategoryMask*)((UIntPtr)(&eClothCategoryMask)));
					eClothCategoryMask2 = (EClothCategoryMask)(0);
					num2 = 0;
					goto IL_0082;
				case 4:
					if (items.Count == 0)
					{
						goto IL_006d;
					}
					num = 5;
					break;
				default:
					((MagClothHandler)(this)).EnsureSlotsCaptured();
					if (items != null)
					{
						num = 4;
						break;
					}
					goto IL_006d;
				case 1:
					((MagClothHandler)(this)).ReleaseExternalColliders((ownerId));
					return;
				case 0:
					(colliderComponent, eClothCategoryMask3) = items[num2];
					if ((UnityEngine.Object)(colliderComponent) != (UnityEngine.Object)(null) && eClothCategoryMask3 != EClothCategoryMask.None)
					{
						num = 2;
						break;
					}
					goto IL_0106;
				case 6:
					num = ((num2 < items.Count) ? 0 : 3);
					break;
				case 2:
					colliderLease.items.Add((colliderComponent, eClothCategoryMask3));
					eClothCategoryMask2 = (EClothCategoryMask)ExprUtility.Or(((int)eClothCategoryMask2), ((int)eClothCategoryMask3));
					goto IL_0106;
				case 3:
					{
						((MagClothHandler)(this)).FinishLeaseUpdate((MagClothHandler.ColliderLease)(colliderLease), (EClothCategoryMask)((int)(eClothCategoryMask | eClothCategoryMask2)));
						return;
					}
					IL_006d:
					num = 1;
					break;
					IL_0082:
					num = 6;
					break;
					IL_0106:
					num = 7;
					break;
				}
			}
		}

		public void ReleaseExternalColliders(int ownerId)
		{
			int num2 = default;
						goto __obf_state_440_default;
			__obf_state_440_3:
				if (_leases.Count == 0)
				{
					return;
				}
				goto __obf_state_440_1;
			__obf_state_440_1:
				num2 = ((MagClothHandler)(this)).FindLease((ownerId));
				if (num2 < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_440_0;
			__obf_state_440_default:
				if (_slotsCaptured)
				{
					goto __obf_state_440_3;
				}
				return;
			__obf_state_440_0:
				{
					ColliderLease colliderLease = _leases[num2];
					_leases.RemoveAt(num2);
					((MagClothHandler)(this)).MarkDirty((EClothCategoryMask)((int)MagClothHandler.CollectLeaseMask((MagClothHandler.ColliderLease)(colliderLease))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					return;
				}


		}

		public void SetAutoExternalCollidersSuppressed(int sourceId, bool suppressed)
		{
			int num = 4;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					if (num3 != (((MagClothHandler)(this)).IsAutoExternalCollidersSuppressed ? 1 : 0))
					{
						num = 1;
						continue;
					}
					return;
				case 6:
					((MagClothHandler)(this)).MarkDirty((EClothCategoryMask)((int)((MagClothHandler)(this)).CollectAutoItemsMask()), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 0:
					num2 = num4;
					if (!_autoSuppressSources.Contains(sourceId))
					{
						num3 = num2;
						num = 5;
						continue;
					}
					goto IL_0127;
				case 2:
					num2 = num4;
					_autoSuppressSources.Remove(sourceId);
					goto IL_0127;
				case 1:
					if (_autoLeaseItems.Count > 0)
					{
						num = 6;
						continue;
					}
					return;
				case 5:
					{
						num2 = num3;
						_autoSuppressSources.Add(sourceId);
						goto IL_0127;
					}
					IL_0127:
					num3 = num2;
					num = 3;
					continue;
				}
				((MagClothHandler)(this)).EnsureSlotsCaptured();
				bool flag = ((MagClothHandler)(this)).IsAutoExternalCollidersSuppressed;
				if (suppressed)
				{
					num4 = (flag ? 1 : 0);
					num = 0;
				}
				else
				{
					num4 = (flag ? 1 : 0);
					num = 2;
				}
			}
		}

		public void ResetCloths(EClothCategoryMask mask = EClothCategoryMask.All, bool keepPose = false, bool immediate = false)
		{
			int num2 = default;
			RuntimeSlot runtimeSlot = default;
						goto __obf_state_441_default;
			__obf_state_441_4:
				num2 += 1;
				goto IL_010c;
			__obf_state_441_2:
				if (_clothsBuilt)
				{
					goto __obf_state_441_10;
				}
				goto IL_006b;
			__obf_state_441_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_441_0;
			__obf_state_441_7:
				if (num2 >= _slots.Length)
				{
					return;
				}
				goto __obf_state_441_6;
			__obf_state_441_8:
				((MagClothHandler)(this)).MarkReset((EClothCategoryMask)((int)mask), ((keepPose ? ((byte)1) : ((byte)0))) != 0);
				if (((MagClothHandler)(this)).IsActiveLifecycle())
				{
					goto __obf_state_441_5;
				}
				return;
			__obf_state_441_6:
				runtimeSlot = _slots[num2];
				if (!(UnityEngine.Object)(runtimeSlot.cloth) == (UnityEngine.Object)(null))
				{
					goto __obf_state_441_3;
				}
				goto IL_00ab;
			__obf_state_441_0:
				((MagClothHandler)(this)).EnsureSlotsCaptured();
				if (immediate)
				{
					goto __obf_state_441_2;
				}
				goto IL_006b;
			__obf_state_441_5:
				((MagClothHandler)(this)).ScheduleFlush();
				return;
			__obf_state_441_10:
				num2 = 0;
				goto IL_010c;
			__obf_state_441_3:
				if ((runtimeSlot.categoryMask & mask) != 0)
				{
					goto __obf_state_441_1;
				}
				goto IL_00ab;
			__obf_state_441_1:
				{
					runtimeSlot.pendingReset = (byte)(0) != 0;
					((MagicaCloth)(runtimeSlot.cloth)).ResetCloth(((keepPose ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00ab;
				}
			IL_00ab:
				goto __obf_state_441_4;
			IL_010c:
				goto __obf_state_441_7;
			IL_006b:
				goto __obf_state_441_8;


		}

		public unsafe void FlushDirtyFrame()
		{
			int num = 16;
			RuntimeSlot runtimeSlot4 = default;
			MagClothHandler magClothHandler3 = default;
			RuntimeSlot runtimeSlot11 = default;
			RuntimeSlot runtimeSlot8 = default;
			int num9 = default;
			bool flag6 = default;
			bool flag8 = default;
			MagicaCloth cloth = default;
			RuntimeSlot runtimeSlot12 = default;
			int num18 = default;
			int num17 = default;
			RuntimeSlot runtimeSlot3 = default;
			bool flag9 = default;
			int num3 = default;
			RuntimeSlot runtimeSlot2 = default;
			bool flag4 = default;
			bool flag2 = default;
			RuntimeSlot runtimeSlot5 = default;
			int num15 = default;
			bool flag7 = default;
			bool flag = default;
			int num14 = default;
			bool needsSyncOnEnable = default;
			bool flag5 = default;
			int num6 = default;
			int num16 = default;
			bool flag3 = default;
			RuntimeSlot runtimeSlot10 = default;
			int num12 = default;
			int num13 = default;
			MagClothHandler magClothHandler = default;
			RuntimeSlot runtimeSlot6 = default;
			int num5 = default;
			while (true)
			{
				MagClothHandler magClothHandler2;
				RuntimeSlot runtimeSlot9;
				int num11;
				RuntimeSlot runtimeSlot7;
				int num8;
				int num10;
				RuntimeSlot runtimeSlot;
				int num2;
				int num4;
				int num7;
				switch (num)
				{
				case 12:
					runtimeSlot4.needsSyncOnEnable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0c4d;
				case 36:
					magClothHandler2 = magClothHandler3;
					runtimeSlot9 = runtimeSlot11;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0dad;
				case 53:
					if (((MagClothHandler)(this)).LifecycleState != EClothLifecycleState.Disabled)
					{
						num = 11;
						break;
					}
					goto IL_011b;
				case 50:
					runtimeSlot4.pendingReset = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0620;
				case 47:
					runtimeSlot7 = runtimeSlot8;
					num8 = num9;
					num10 = 1;
					goto IL_0d3b;
				case 11:
					if ((int)((MagClothHandler)(this)).LifecycleState == 3)
					{
						goto IL_011b;
					}
					num = 45;
					break;
				case 4:
					_hasPendingTeleportCheck = (byte)(0) != 0;
					_isDirty = (byte)(0) != 0;
					return;
				case 21:
					flag6 = (_clothsBuilt ? 1 : 0) == 0;
					if (flag8 | flag6)
					{
						num = 18;
						break;
					}
					goto IL_036e;
				case 5:
					runtimeSlot4.colliderDirty = (byte)(0) != 0;
					runtimeSlot4.paramDirty = (byte)(0) != 0;
					runtimeSlot4.pendingReset = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_062c;
				case 57:
					if (!((ClothProcess)(((MagicaCloth)(cloth)).Process)).IsState((6)))
					{
						num = 31;
						break;
					}
					goto IL_07f6;
				case 58:
				{
					runtimeSlot12.paramDirty = (byte)ExprUtility.Or((num18), (num17)) != 0;
					RuntimeSlot runtimeSlot15 = runtimeSlot3;
					bool colliderDirty = runtimeSlot15.colliderDirty;
					if (!flag9)
					{
						num3 = (colliderDirty ? 1 : 0);
						runtimeSlot2 = runtimeSlot15;
						num = 61;
					}
					else
					{
						num3 = (colliderDirty ? 1 : 0);
						runtimeSlot2 = runtimeSlot15;
						num = 3;
					}
					break;
				}
				case 3:
					runtimeSlot = runtimeSlot2;
					num2 = num3;
					num4 = 1;
					goto IL_0d6d;
				case 45:
					num = ((!((MagClothHandler)(this)).IsFakeHidden()) ? 37 : 34);
					break;
				case 54:
					runtimeSlot4.needsSyncOnEnable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_09eb;
				case 28:
					if (((MagicaCloth)(cloth)).IsValid())
					{
						num = 22;
						break;
					}
					if (flag4)
					{
						num = 54;
						break;
					}
					goto IL_09eb;
				case 62:
					flag2 = (byte)ExprUtility.Or((flag2 ? 1 : 0), (((MagClothHandler)(this)).RebuildColliders((MagClothHandler.RuntimeSlot)(runtimeSlot5)) ? 1 : 0)) != 0;
					runtimeSlot5.colliderDirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0cde;
				case 27:
					if (num15 < _slots.Length)
					{
						num = 26;
						break;
					}
					if (!flag7)
					{
						num = 39;
						break;
					}
					return;
				case 40:
					magClothHandler2 = magClothHandler3;
					runtimeSlot9 = runtimeSlot11;
					num11 = (runtimeSlot4.paramDirty ? 1 : 0);
					goto IL_0dad;
				case 43:
					flag4 = (byte)(0) != 0;
					if (!flag6)
					{
						num = 41;
						break;
					}
					goto IL_0bee;
				case 17:
					if (!((MagClothHandler)(this)).EnsureClothsBuilt())
					{
						return;
					}
					goto IL_0cb5;
				case 46:
					flag = MagClothHandler.IsClothBuiltOrBuilding((MagicaCloth)(runtimeSlot5.cloth));
					flag2 = (byte)(0) != 0;
					if (runtimeSlot5.colliderDirty)
					{
						num = 62;
						break;
					}
					goto IL_0cde;
				case 2:
					num7 = ((Mathf.Abs((Quaternion.Dot((((Transform)(((UnityEngine.Component)(this)).transform)).rotation), (_teleportPrevRot)))) < 1765137252) ? 1 : 0);
					goto IL_0d7f;
				case 25:
					_hasPendingTeleportCheck = (byte)(0) != 0;
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)2));
					MagClothColliderRouter.EvaluateActorImmediate((MagClothHandler)(this));
					flag9 = ((MagClothHandler)(this)).HasAnyActiveExternalColliders();
					num14 = 0;
					goto IL_0919;
				case 22:
					needsSyncOnEnable = runtimeSlot4.needsSyncOnEnable;
					flag4 |= needsSyncOnEnable;
					runtimeSlot4.needsSyncOnEnable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					runtimeSlot4.colliderDirty = (byte)(0) != 0;
					runtimeSlot4.paramDirty = (byte)(0) != 0;
					if (flag4)
					{
						num = 8;
						break;
					}
					goto IL_0658;
				case 24:
					((MagicaCloth)(cloth)).SetParameterChange();
					goto IL_0658;
				case 9:
					num15 = ExprUtility.Add((num15), (1));
					goto IL_0c59;
				case 55:
					if (!((Behaviour)(cloth)).enabled)
					{
						if (flag4)
						{
							num = 12;
							break;
						}
						goto IL_0c4d;
					}
					if (flag5 && !flag8)
					{
						num = 50;
						break;
					}
					goto IL_0620;
				case 14:
					if (runtimeSlot4.pendingReset)
					{
						num = 48;
						break;
					}
					goto IL_062c;
				case 42:
					if (num14 >= _slots.Length)
					{
						goto IL_0ace;
					}
					num = 52;
					break;
				case 44:
					num = ((num6 < _slots.Length) ? 1 : 17);
					break;
				case 34:
					((MagClothHandler)(this)).SetAllComponentEnabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((MagClothHandler)(this)).LifecycleState = (EClothLifecycleState)(((byte)3));
					_suspendedByFakeHidden = (byte)(1) != 0;
					_hasPendingTeleportCheck = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((MagClothHandler)(this)).SyncRouterRegistration((((byte)(0))) != 0);
					_isDirty = (byte)(0) != 0;
					return;
				case 52:
				{
					runtimeSlot3 = _slots[num14];
					RuntimeSlot runtimeSlot14 = runtimeSlot3;
					bool paramDirty = runtimeSlot14.paramDirty;
					if (_overrides.Count <= 0)
					{
						num9 = (paramDirty ? 1 : 0);
						runtimeSlot8 = runtimeSlot14;
						num = 6;
					}
					else
					{
						num9 = (paramDirty ? 1 : 0);
						runtimeSlot8 = runtimeSlot14;
						num = 47;
					}
					break;
				}
				default:
					if (_slotsCaptured)
					{
						num = 35;
						break;
					}
					goto IL_011b;
				case 29:
					flag7 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num15 = 0;
					goto IL_0c59;
				case 8:
					if (ExprUtility.Or((((flag6 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0), (needsSyncOnEnable ? 1 : 0)) != 0)
					{
						num = 24;
						break;
					}
					goto IL_0658;
				case 30:
					runtimeSlot4.colliderDirty = (byte)(0) != 0;
					runtimeSlot4.paramDirty = (byte)(0) != 0;
					runtimeSlot4.pendingReset = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_062c;
				case 37:
					if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
					{
						num = 56;
						break;
					}
					return;
				case 23:
					if (runtimeSlot4.needsSyncOnEnable)
					{
						goto IL_0606;
					}
					goto IL_062c;
				case 0:
				{
					RuntimeSlot runtimeSlot13 = runtimeSlot4;
					if (!flag6)
					{
						runtimeSlot11 = runtimeSlot13;
						magClothHandler3 = this;
						num = 40;
					}
					else
					{
						runtimeSlot11 = runtimeSlot13;
						magClothHandler3 = this;
						num = 36;
					}
					break;
				}
				case 26:
					runtimeSlot4 = _slots[num15];
					cloth = runtimeSlot4.cloth;
					if (!(UnityEngine.Object)(cloth) == (UnityEngine.Object)(null))
					{
						if (!flag8 && !flag6)
						{
							num = 60;
							break;
						}
						goto IL_0606;
					}
					goto IL_062c;
				case 63:
					if (num16 != 0)
					{
						num = 7;
						break;
					}
					goto IL_0ace;
				case 32:
					if (!runtimeSlot4.colliderDirty)
					{
						num = 10;
						break;
					}
					goto IL_0606;
				case 18:
					((MagClothHandler)(this)).EvaluatePoseColliderDrivers((((byte)(1))) != 0);
					goto IL_036e;
				case 10:
					if (!runtimeSlot4.pendingReset)
					{
						num = 23;
						break;
					}
					goto IL_0606;
				case 60:
					if (!runtimeSlot4.paramDirty)
					{
						num = 32;
						break;
					}
					goto IL_0606;
				case 15:
				{
					_hasPendingTeleportCheck = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					Vector3 vector = (((Transform)(((UnityEngine.Component)(this)).transform)).position) - (_teleportPrevPos);
					num = ((!(((Vector3*)((nint)(&vector)))->sqrMagnitude > 1514203143)) ? 2 : 51);
					break;
				}
				case 7:
					MagClothColliderRouter.EvaluateActorImmediate((MagClothHandler)(this));
					((MagClothHandler)(this)).MarkReset((EClothCategoryMask)(63), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0ace;
				case 20:
					((Behaviour)(cloth)).enabled = ((flag3 ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0863;
				case 1:
					runtimeSlot5 = _slots[num6];
					if (!(UnityEngine.Object)(runtimeSlot5.cloth) == (UnityEngine.Object)(null))
					{
						num = 46;
						break;
					}
					goto IL_0153;
				case 56:
					flag8 = (int)((MagClothHandler)(this)).LifecycleState == (1);
					num = ((!flag8) ? 64 : 25);
					break;
				case 33:
					num6 += 1;
					goto IL_08bb;
				case 13:
					runtimeSlot10.colliderDirty = (byte)(num12 | num13) != 0;
					runtimeSlot3.pendingReset = (byte)(1) != 0;
					runtimeSlot3.pendingKeepPose = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num14 = ExprUtility.Add((num14), (1));
					goto IL_0919;
				case 64:
					if (_hasPendingTeleportCheck)
					{
						num = 15;
						break;
					}
					goto IL_0ace;
				case 6:
					runtimeSlot7 = runtimeSlot8;
					num8 = num9;
					num10 = (runtimeSlot3.paramModified ? 1 : 0);
					goto IL_0d3b;
				case 31:
					flag7 = (byte)(1) != 0;
					goto IL_062c;
				case 39:
					_isDirty = (byte)(0) != 0;
					return;
				case 51:
					num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0d7f;
				case 35:
					if (_slots.Length != 0)
					{
						num = 53;
						break;
					}
					goto IL_011b;
				case 38:
					flag4 |= ((MagClothHandler)(this)).RebuildColliders((MagClothHandler.RuntimeSlot)(runtimeSlot4));
					goto IL_0bee;
				case 59:
					num6 = 0;
					goto IL_08bb;
				case 49:
					if (((ClothProcess)(((MagicaCloth)(cloth)).Process)).IsState((5)))
					{
						num = 57;
						break;
					}
					goto IL_07f6;
				case 48:
				{
					bool pendingKeepPose = runtimeSlot4.pendingKeepPose;
					runtimeSlot4.pendingReset = (byte)(0) != 0;
					runtimeSlot4.pendingKeepPose = (byte)(0) != 0;
					((MagicaCloth)(cloth)).ResetCloth(((pendingKeepPose ? ((byte)1) : ((byte)0))) != 0);
					goto IL_062c;
				}
				case 65:
					flag3 = ((MagClothHandler)(magClothHandler)).ResolveSlotParameters((MagClothHandler.RuntimeSlot)(runtimeSlot6), (((byte)num5)) != 0, ref *(bool*)((UIntPtr)(&flag4)));
					flag5 = (byte)ExprUtility.And((((((Behaviour)(cloth)).enabled ? 1 : 0) == 0) ? 1 : 0), (flag3 ? 1 : 0)) != 0;
					if (((Behaviour)(cloth)).enabled != flag3)
					{
						num = 20;
						break;
					}
					goto IL_0863;
				case 19:
					((MagClothHandler)(this)).ResolveSlotParameters((MagClothHandler.RuntimeSlot)(runtimeSlot5), ((runtimeSlot5.paramDirty ? ((byte)1) : ((byte)0))) != 0, ref *(bool*)((UIntPtr)(&flag2)));
					runtimeSlot5.paramDirty = (byte)(0) != 0;
					runtimeSlot5.needsSyncOnEnable = flag & flag2;
					goto IL_0153;
				case 41:
					if (runtimeSlot4.colliderDirty)
					{
						num = 38;
						break;
					}
					goto IL_0bee;
				case 61:
					{
						runtimeSlot = runtimeSlot2;
						num2 = num3;
						num4 = (runtimeSlot3.colliderModified ? 1 : 0);
						goto IL_0d6d;
					}
					IL_036e:
					if (flag6)
					{
						num = 59;
						break;
					}
					goto IL_0cb5;
					IL_0dad:
					num5 = num11;
					runtimeSlot6 = runtimeSlot9;
					magClothHandler = magClothHandler2;
					num = 65;
					break;
					IL_08bb:
					num = 44;
					break;
					IL_0bee:
					num = 0;
					break;
					IL_0153:
					num = 33;
					break;
					IL_0863:
					num = 55;
					break;
					IL_0cb5:
					num = 29;
					break;
					IL_0cde:
					num = 19;
					break;
					IL_0d3b:
					num17 = num10;
					num18 = num8;
					runtimeSlot12 = runtimeSlot7;
					num = 58;
					break;
					IL_09eb:
					num = 49;
					break;
					IL_0606:
					num = 43;
					break;
					IL_0620:
					num = 28;
					break;
					IL_0d6d:
					num13 = num4;
					num12 = num2;
					runtimeSlot10 = runtimeSlot;
					num = 13;
					break;
					IL_0ace:
					num = 21;
					break;
					IL_0c4d:
					num = 5;
					break;
					IL_011b:
					num = 4;
					break;
					IL_07f6:
					num = 30;
					break;
					IL_062c:
					num = 9;
					break;
					IL_0c59:
					num = 27;
					break;
					IL_0658:
					num = 14;
					break;
					IL_0919:
					num = 42;
					break;
					IL_0d7f:
					num16 = num7;
					num = 63;
					break;
				}
			}
		}

		public Vector3 GetActorBodyCenter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Transform)(_bodyCenterBone)).position;
				case 0:
					return (((Transform)(((UnityEngine.Component)(this)).transform)).position) + (new Vector3(1913848805, -2038845233, 1913848805));
				}
				num = ((!(UnityEngine.Object)(_bodyCenterBone) != (UnityEngine.Object)(null)) ? 0 : 2);
			}
		}

		public Bounds GetActorWorldBounds(Vector3 bodyCenter)
		{
			return new Bounds(bodyCenter, s_ActorBoundsSize);
		}

		internal void SyncAutoExternalHandlers(List<MagColliderHandler> handlers)
		{
			int num;
			if (handlers != null)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_013e;
			IL_013e:
			num = 1;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			int count = default;
			bool flag = default;
			EClothCategoryMask eClothCategoryMask = default;
			EClothCategoryMask eClothCategoryMask2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= count)
					{
						goto IL_0075;
					}
					num = 3;
					continue;
				case 7:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num2 = 0;
					goto IL_00ca;
				case 10:
					((MagClothHandler)(this)).EnsureSlotsCaptured();
					count = handlers.Count;
					if (count == _matchedAutoHandlers.Count)
					{
						num = 7;
						continue;
					}
					goto IL_00e2;
				case 5:
					eClothCategoryMask = ((MagClothHandler)(this)).CollectAutoItemsMask();
					_matchedAutoHandlers.Clear();
					_matchedAutoHandlers.AddRange(handlers);
					eClothCategoryMask2 = ((MagClothHandler)(this)).RebuildAutoLeaseItems();
					if (!((MagClothHandler)(this)).IsAutoExternalCollidersSuppressed)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					num = (((object)_matchedAutoHandlers[num2] == handlers[num2]) ? 9 : 8);
					continue;
				case 0:
					if (ExprUtility.Or(((int)eClothCategoryMask), ((int)eClothCategoryMask2)) != 0)
					{
						num = 6;
						continue;
					}
					return;
				case 1:
					((MagClothHandler)(this)).ClearAutoExternalHandlers();
					return;
				case 6:
					((MagClothHandler)(this)).MarkDirty((EClothCategoryMask)(ExprUtility.Or(((int)eClothCategoryMask), ((int)eClothCategoryMask2))), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 8:
					flag = (byte)(0) != 0;
					goto IL_0075;
				case 9:
					{
						num2 += 1;
						goto IL_00ca;
					}
					IL_00ca:
					num = 2;
					continue;
					IL_0075:
					if (flag)
					{
						return;
					}
					goto IL_00e2;
					IL_00e2:
					num = 5;
					continue;
				}
				if (handlers.Count == 0)
				{
					break;
				}
				num = 10;
			}
			goto IL_013e;
		}

		internal bool RemoveAutoExternalHandler(MagColliderHandler handler)
		{
			int num = 1;
			EClothCategoryMask eClothCategoryMask = default;
			EClothCategoryMask eClothCategoryMask2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					eClothCategoryMask = ((MagClothHandler)(this)).CollectAutoItemsMask();
					eClothCategoryMask2 = ((MagClothHandler)(this)).RebuildAutoLeaseItems();
					if (!((MagClothHandler)(this)).IsAutoExternalCollidersSuppressed)
					{
						num = 5;
						break;
					}
					goto IL_00e8;
				case 5:
					if ((eClothCategoryMask | eClothCategoryMask2) != EClothCategoryMask.None)
					{
						num = 4;
						break;
					}
					goto IL_00e8;
				case 4:
					((MagClothHandler)(this)).MarkDirty((EClothCategoryMask)((int)(eClothCategoryMask | eClothCategoryMask2)), (((byte)(0))) != 0, (((byte)(1))) != 0);
					goto IL_00e8;
				case 7:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((!_matchedAutoHandlers.Remove(handler)) ? 0 : 8);
					break;
				case 6:
					if (_matchedAutoHandlers.Count != 0)
					{
						num = 2;
						break;
					}
					goto IL_0110;
				default:
					if (!(UnityEngine.Object)(handler) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0110;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_0110:
					num = 7;
					break;
					IL_00e8:
					num = 3;
					break;
				}
			}
		}

		internal void ClearAutoExternalHandlers()
		{
			int num = 1;
			EClothCategoryMask eClothCategoryMask = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((MagClothHandler)(this)).MarkDirty((EClothCategoryMask)((int)eClothCategoryMask), (((byte)(0))) != 0, (((byte)(1))) != 0);
					return;
				case 2:
					eClothCategoryMask = ((MagClothHandler)(this)).CollectAutoItemsMask();
					_matchedAutoHandlers.Clear();
					_autoLeaseItems.Clear();
					if (eClothCategoryMask != EClothCategoryMask.None)
					{
						num = 3;
						continue;
					}
					return;
				default:
					if (_matchedAutoHandlers.Count == 0)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (_autoLeaseItems.Count == 0)
					{
						return;
					}
					break;
				}
				num = 2;
			}
		}

		private void SyncRouterRegistration(bool forceImmediateEval = false)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 6:
					if (((_registeredInRouter ? 1 : 0) == 0) | forceImmediateEval)
					{
						num = 4;
						continue;
					}
					return;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					num3 = 0;
					break;
				case 4:
					_registeredInRouter = (byte)(1) != 0;
					MagClothColliderRouter.RegisterActor((MagClothHandler)(this));
					return;
				case 1:
					num = ((!((MagClothHandler)(this)).IsActiveForAutoRouting) ? 3 : 5);
					continue;
				case 7:
					((MagClothHandler)(this)).UnregisterFromRouterIfNeeded();
					return;
				case 5:
					num3 = (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy ? 1 : 0);
					break;
				case 2:
					num = ((num2 != 0) ? 6 : 7);
					continue;
				}
				num2 = num3;
				num = 2;
			}
		}

		private void UnregisterFromRouterIfNeeded()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_registeredInRouter)
					{
						return;
					}
					break;
				case 0:
					_registeredInRouter = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					MagClothColliderRouter.UnregisterActor((MagClothHandler)(this));
					((MagClothHandler)(this)).ClearAutoExternalHandlers();
					return;
				}
				num = 0;
			}
		}

		private bool HasAnyActiveExternalColliders()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					num = ((_leases.Count <= 0) ? 1 : 0);
					break;
				case 3:
					return _autoLeaseItems.Count > 0;
				case 1:
					num = ((!((MagClothHandler)(this)).IsAutoExternalCollidersSuppressed) ? 3 : 2);
					break;
				case 0:
					return (byte)(1) != 0;
				}
			}
		}

		private void ResolveBodyCenterBone()
		{
			int num = 18;
			MagClothHandler magClothHandler5 = default;
			List<Transform> rootBones = default;
			int num3 = default;
			MagClothHandler magClothHandler4 = default;
			ColliderComponent colliderComponent = default;
			int num4 = default;
			MagClothHandler magClothHandler8 = default;
			Transform bodyCenterBone = default;
			int num2 = default;
			ColliderComponent[] baseColliders = default;
			string text = default;
			MagClothHandler magClothHandler10 = default;
			Transform bodyCenterBone3 = default;
			MagClothHandler magClothHandler2 = default;
			MagClothHandler magClothHandler9 = default;
			Transform bodyCenterBone2 = default;
			MagicaCloth cloth = default;
			while (true)
			{
				MagClothHandler magClothHandler7;
				Transform transform2;
				MagClothHandler magClothHandler11;
				Transform transform3;
				MagClothHandler magClothHandler3;
				MagClothHandler magClothHandler;
				MagClothHandler magClothHandler6;
				Transform transform;
				switch (num)
				{
				case 28:
					magClothHandler7 = magClothHandler5;
					transform2 = ((Transform)(rootBones[0])).parent;
					break;
				case 15:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0390;
				case 20:
					if (!(UnityEngine.Object)(((Transform)(rootBones[0])).parent) != (UnityEngine.Object)(null))
					{
						magClothHandler5 = this;
						num = 13;
					}
					else
					{
						magClothHandler5 = this;
						num = 28;
					}
					continue;
				case 25:
					magClothHandler11 = magClothHandler4;
					transform3 = ((Transform)(((UnityEngine.Component)(colliderComponent)).transform)).parent;
					goto IL_062e;
				case 27:
					if (rootBones.Count > 0)
					{
						num = 12;
						continue;
					}
					goto IL_0103;
				default:
					_bodyCenterBone = null;
					num4 = 0;
					goto IL_01b6;
				case 14:
					magClothHandler8._bodyCenterBone = bodyCenterBone;
					return;
				case 34:
					num = ((num4 >= _slots.Length) ? 22 : 8);
					continue;
				case 17:
					num2 += 1;
					goto IL_00f7;
				case 24:
					magClothHandler3 = this;
					if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(colliderComponent)).transform)).parent) != (UnityEngine.Object)(null))
					{
						magClothHandler4 = magClothHandler3;
						num = 30;
						continue;
					}
					goto IL_0612;
				case 5:
					magClothHandler11 = magClothHandler4;
					transform3 = ((UnityEngine.Component)(colliderComponent)).transform;
					goto IL_062e;
				case 9:
					colliderComponent = baseColliders[num3];
					if (!(UnityEngine.Object)(colliderComponent) == (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_0341;
				case 30:
					magClothHandler3 = magClothHandler4;
					if (!(UnityEngine.Object)(((Transform)(((UnityEngine.Component)(colliderComponent)).transform)).parent) != (UnityEngine.Object)(((UnityEngine.Component)(this)).transform))
					{
						goto IL_0612;
					}
					magClothHandler4 = magClothHandler3;
					num = 25;
					continue;
				case 8:
					baseColliders = _slots[num4].baseline.baseColliders;
					if (baseColliders != null)
					{
						num = 3;
						continue;
					}
					goto IL_023c;
				case 26:
					text = ((UnityEngine.Object)(((UnityEngine.Component)(colliderComponent)).transform)).name;
					if (text.IndexOf("Pelvis", (StringComparison)5) < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 23;
						continue;
					}
					goto IL_0384;
				case 16:
					magClothHandler10._bodyCenterBone = bodyCenterBone3;
					goto IL_0341;
				case 7:
					if (!(colliderComponent is MagicaPlaneCollider))
					{
						num = 26;
						continue;
					}
					goto IL_0341;
				case 21:
					magClothHandler = this;
					if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(colliderComponent)).transform)).parent) != (UnityEngine.Object)(null))
					{
						magClothHandler2 = magClothHandler;
						num = 6;
						continue;
					}
					goto IL_05d8;
				case 31:
					if (num2 >= _slots.Length)
					{
						return;
					}
					num = 1;
					continue;
				case 33:
					magClothHandler9._bodyCenterBone = bodyCenterBone2;
					return;
				case 12:
					if ((UnityEngine.Object)(rootBones[0]) != (UnityEngine.Object)(null))
					{
						num = 20;
						continue;
					}
					goto IL_0103;
				case 22:
					if ((UnityEngine.Object)(_bodyCenterBone) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					continue;
				case 29:
					rootBones = ((MagicaCloth)(cloth)).SerializeData.rootBones;
					if (rootBones != null)
					{
						num = 27;
						continue;
					}
					goto IL_0103;
				case 0:
					if (text.IndexOf("Spine", (StringComparison)5) >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 24;
						continue;
					}
					goto IL_0341;
				case 32:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_01b6;
				case 11:
					magClothHandler6 = magClothHandler2;
					transform = ((Transform)(((UnityEngine.Component)(colliderComponent)).transform)).parent;
					goto IL_05f4;
				case 23:
					if (text.IndexOf("Hips", (StringComparison)5) < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					goto IL_0384;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f7;
				case 10:
					if (num3 < baseColliders.Length)
					{
						num = 9;
						continue;
					}
					goto IL_023c;
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0390;
				case 2:
					if ((UnityEngine.Object)(_bodyCenterBone) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_0341;
				case 13:
					magClothHandler7 = magClothHandler5;
					transform2 = rootBones[0];
					break;
				case 19:
					magClothHandler6 = magClothHandler2;
					transform = ((UnityEngine.Component)(colliderComponent)).transform;
					goto IL_05f4;
				case 1:
					cloth = _slots[num2].cloth;
					if (!(UnityEngine.Object)(cloth) == (UnityEngine.Object)(null))
					{
						num = 29;
						continue;
					}
					goto IL_0103;
				case 6:
					{
						magClothHandler = magClothHandler2;
						if (!(UnityEngine.Object)(((Transform)(((UnityEngine.Component)(colliderComponent)).transform)).parent) != (UnityEngine.Object)(((UnityEngine.Component)(this)).transform))
						{
							goto IL_05d8;
						}
						magClothHandler2 = magClothHandler;
						num = 11;
						continue;
					}
					IL_0612:
					magClothHandler4 = magClothHandler3;
					num = 5;
					continue;
					IL_00f7:
					num = 31;
					continue;
					IL_05f4:
					bodyCenterBone = transform;
					magClothHandler8 = magClothHandler6;
					num = 14;
					continue;
					IL_0390:
					num = 10;
					continue;
					IL_01b6:
					num = 34;
					continue;
					IL_05d8:
					magClothHandler2 = magClothHandler;
					num = 19;
					continue;
					IL_0384:
					num = 21;
					continue;
					IL_0103:
					num = 17;
					continue;
					IL_023c:
					num = 32;
					continue;
					IL_062e:
					bodyCenterBone3 = transform3;
					magClothHandler10 = magClothHandler11;
					num = 16;
					continue;
					IL_0341:
					num = 15;
					continue;
				}
				bodyCenterBone2 = transform2;
				magClothHandler9 = magClothHandler7;
				num = 33;
			}
		}

		private EClothCategoryMask RebuildAutoLeaseItems()
		{
			ColliderSlotInfo colliderSlotInfo = default;
			IReadOnlyList<ColliderSlotInfo> readOnlyList = default;
			int num2 = default;
			EClothCategoryMask eClothCategoryMask = default;
			int num3 = default;
			MagColliderHandler magColliderHandler = default;
						goto __obf_state_442_default;
			__obf_state_442_10:
				colliderSlotInfo = readOnlyList[num2];
				if (!(UnityEngine.Object)(colliderSlotInfo.collider) == (UnityEngine.Object)(null))
				{
					goto __obf_state_442_4;
				}
				goto IL_0186;
			__obf_state_442_default:
				_autoLeaseItems.Clear();
				eClothCategoryMask = (EClothCategoryMask)(0);
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_01a5;
			__obf_state_442_5:
				readOnlyList = ((MagColliderHandler)(magColliderHandler)).ColliderSlots;
				if (readOnlyList != null)
				{
					goto __obf_state_442_0;
				}
				goto IL_00cd;
			__obf_state_442_2:
				magColliderHandler = _matchedAutoHandlers[num3];
				if (!(UnityEngine.Object)(magColliderHandler) == (UnityEngine.Object)(null))
				{
					goto __obf_state_442_1;
				}
				goto IL_00cd;
			__obf_state_442_8:
				if (colliderSlotInfo.affectMask != EClothCategoryMask.None)
				{
					goto __obf_state_442_9;
				}
				goto IL_0186;
			__obf_state_442_6:
				num2 += 1;
				goto IL_0073;
			__obf_state_442_11:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_01a5;
			__obf_state_442_0:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0073;
			__obf_state_442_7:
				if (num3 < _matchedAutoHandlers.Count)
				{
					goto __obf_state_442_2;
				}
				return eClothCategoryMask;
			__obf_state_442_1:
				if (((Behaviour)(magColliderHandler)).isActiveAndEnabled)
				{
					goto __obf_state_442_5;
				}
				goto IL_00cd;
			__obf_state_442_4:
				if (((Behaviour)(colliderSlotInfo.collider)).isActiveAndEnabled)
				{
					goto __obf_state_442_8;
				}
				goto IL_0186;
			__obf_state_442_3:
				if (num2 < readOnlyList.Count)
				{
					goto __obf_state_442_10;
				}
				goto IL_00cd;
			__obf_state_442_9:
				{
					_autoLeaseItems.Add((colliderSlotInfo.collider, colliderSlotInfo.affectMask));
					eClothCategoryMask |= colliderSlotInfo.affectMask;
					goto IL_0186;
				}
			IL_0186:
				goto __obf_state_442_6;
			IL_00cd:
				goto __obf_state_442_11;
			IL_0073:
				goto __obf_state_442_3;
			IL_01a5:
				goto __obf_state_442_7;


		}

		private EClothCategoryMask CollectAutoItemsMask()
		{
			EClothCategoryMask eClothCategoryMask = default;
			int num2 = default;
						goto __obf_state_443_default;
			__obf_state_443_1:
				eClothCategoryMask |= _autoLeaseItems[num2].mask;
				num2 += 1;
				goto IL_0069;
			__obf_state_443_default:
				eClothCategoryMask = (EClothCategoryMask)(0);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0069;
			__obf_state_443_2:
				{
					if (num2 < _autoLeaseItems.Count)
					{
						goto __obf_state_443_1;
					}
					return eClothCategoryMask;
				}
			IL_0069:
				goto __obf_state_443_2;


		}

		private void ScheduleFlush()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (Application.isPlaying)
					{
						break;
					}
					return;
				case 0:
					_isDirty = (byte)(1) != 0;
					return;
				}
				num = 0;
			}
		}

		private bool IsActiveLifecycle()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (int)((MagClothHandler)(this)).LifecycleState == (1);
				case 2:
					return (byte)(1) != 0;
				}
				num = (((int)((MagClothHandler)(this)).LifecycleState != 2) ? 0 : 2);
			}
		}

		private void OnFakeActiveChanged(GameObject target, bool visible)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(target) != (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject))
					{
						return;
					}
					num = (visible ? 4 : 6);
					break;
				case 5:
					((MagClothHandler)(this)).SyncRouterRegistration((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 2:
					((MagClothHandler)(this)).SuspendSimulation();
					return;
				case 4:
					num = (((int)((MagClothHandler)(this)).LifecycleState == 2) ? 5 : 0);
					break;
				case 3:
					if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
					{
						num = 1;
						break;
					}
					goto IL_00ae;
				case 1:
					((MagClothHandler)(this)).ScheduleFlush();
					return;
				case 6:
					if ((int)((MagClothHandler)(this)).LifecycleState == 2)
					{
						num = 3;
						break;
					}
					goto IL_00ae;
				case 0:
					{
						((MagClothHandler)(this)).ResumeSimulation((((byte)(1))) != 0);
						return;
					}
					IL_00ae:
					num = 2;
					break;
				}
			}
		}

		private bool IsFakeHidden()
		{
			return Mathf.Approximately((((Transform)(((UnityEngine.Component)(this)).transform)).position.z), (520639460));
		}

		private void SetAllComponentEnabled(bool state)
		{
			int num = 0;
			int num2 = default;
			MagicaCloth cloth = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= _slots.Length)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					cloth = _slots[num2].cloth;
					if ((UnityEngine.Object)(cloth) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					((Behaviour)(cloth)).enabled = ((state ? ((byte)1) : ((byte)0))) != 0;
					break;
				case 1:
					if (((Behaviour)(cloth)).enabled != state)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					num2 += 1;
					goto IL_0062;
				default:
					{
						num2 = 0;
						goto IL_0062;
					}
					IL_0062:
					num = 2;
					continue;
				}
				num = 5;
			}
		}

		private void MarkDirty(EClothCategoryMask mask, bool param, bool col)
		{
			int num = 2;
			RuntimeSlot runtimeSlot = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((MagClothHandler)(this)).IsActiveLifecycle())
					{
						num = 1;
						break;
					}
					return;
				case 6:
					runtimeSlot.colliderDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0121;
				default:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0066;
				case 7:
					runtimeSlot.paramDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_015d;
				case 5:
					if (num2 >= _slots.Length)
					{
						if (!flag)
						{
							return;
						}
						num = 8;
					}
					else
					{
						num = 0;
					}
					break;
				case 0:
					runtimeSlot = _slots[num2];
					if ((runtimeSlot.categoryMask & mask) == 0)
					{
						goto IL_00d5;
					}
					if (param)
					{
						num = 7;
						break;
					}
					goto IL_015d;
				case 3:
					num2 += 1;
					goto IL_0066;
				case 1:
					((MagClothHandler)(this)).ScheduleFlush();
					return;
				case 4:
					{
						flag = (byte)(1) != 0;
						goto IL_00d5;
					}
					IL_00d5:
					num = 3;
					break;
					IL_0066:
					num = 5;
					break;
					IL_0121:
					num = 4;
					break;
					IL_015d:
					if (col)
					{
						num = 6;
						break;
					}
					goto IL_0121;
				}
			}
		}

		private void MarkReset(EClothCategoryMask mask, bool keepPose)
		{
			int num2 = default;
			RuntimeSlot runtimeSlot = default;
						goto __obf_state_444_default;
			__obf_state_444_default:
				num2 = 0;
				goto IL_0045;
			__obf_state_444_2:
				runtimeSlot.pendingKeepPose = (byte)(0) != 0;
				goto IL_002f;
			__obf_state_444_5:
				runtimeSlot.pendingReset = (byte)(1) != 0;
				runtimeSlot.pendingKeepPose = keepPose;
				goto IL_002f;
			__obf_state_444_1:
				runtimeSlot = _slots[num2];
				if ((runtimeSlot.categoryMask & mask) != 0)
				{
					goto __obf_state_444_3;
				}
				goto IL_002f;
			__obf_state_444_3:
				if (runtimeSlot.pendingReset)
				{
					if (!keepPose)
					{
						goto __obf_state_444_2;
					}
					goto IL_002f;
				}
				goto __obf_state_444_5;
			__obf_state_444_0:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0045;
			__obf_state_444_6:
				{
					if (num2 < _slots.Length)
					{
						goto __obf_state_444_1;
					}
					return;
				}
			IL_002f:
				goto __obf_state_444_0;
			IL_0045:
				goto __obf_state_444_6;


		}

		private bool ResolveSlotParameters(RuntimeSlot s, bool writeParams, ref bool changed)
		{
			int num = 40;
			ClothSerializeData clothSerializeData = default;
			float num21 = default;
			bool flag = default;
			bool flag4 = default;
			int num25 = default;
			float num19 = default;
			ref ClothBaselineSnapshot baseline = default;
			bool flag2 = default;
			int num5 = default;
			OverrideEntry overrideEntry = default;
			int num6 = default;
			ClothParamOverride param = default;
			bool defaultEnabled = default;
			float num7 = default;
			float num20 = default;
			float num12 = default;
			ColliderCollisionConstraint.Mode collisionMode = default;
			float num23 = default;
			float num22 = default;
			float num11 = default;
			float num13 = default;
			float num10 = default;
			float num26 = default;
			RuntimeSlot runtimeSlot3 = default;
			float num2 = default;
			float num16 = default;
			float3 float6 = default;
			float3 float7 = default;
			float num14 = default;
			OverrideEntry overrideEntry2 = default;
			bool flag3 = default;
			float num8 = default;
			float num17 = default;
			float num9 = default;
			RuntimeSlot runtimeSlot = default;
			int paramModified = default;
			while (true)
			{
				float3 float5;
				int num24;
				float num18;
				RuntimeSlot runtimeSlot4;
				RuntimeSlot runtimeSlot2;
				int num3;
				float num15;
				float num4;
				switch (num)
				{
				case 26:
					clothSerializeData.animationPoseRatio = num21;
					flag = (byte)(1) != 0;
					goto IL_0eec;
				case 79:
					flag4 = (byte)num25 != 0;
					num19 = baseline.followWeight;
					flag2 = (byte)(0) != 0;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04f0;
				case 17:
					if (overrideEntry.param.overrideEnabled)
					{
						num = 5;
						break;
					}
					goto IL_02f1;
				case 49:
					num6 = 0;
					goto IL_068e;
				case 33:
					if (param.overrideLocalInertia)
					{
						num = 13;
						break;
					}
					goto IL_0d73;
				case 61:
					defaultEnabled = param.enabled;
					goto IL_0224;
				case 72:
					num7 = Mathf.Lerp((num7), (Mathf.Clamp01((param.worldInertia))), (num20));
					goto IL_0439;
				case 84:
					num12 = Mathf.Lerp((num12), (Mathf.Clamp((param.friction), (1913848805), (1671585825))), (num20));
					goto IL_03b4;
				case 14:
					changed = (byte)(1) != 0;
					goto IL_0a40;
				case 77:
					collisionMode = param.collisionMode;
					goto IL_0c6a;
				case 4:
					num23 = num22;
					if (!s.hasEnvGravity)
					{
						num = 2;
						break;
					}
					float5 = s.envGravityDir;
					goto IL_0f6f;
				case 67:
					num24 = 0;
					goto IL_0f7d;
				case 29:
					if (!Mathf.Approximately((clothSerializeData.gravity), (num23)))
					{
						num = 80;
						break;
					}
					goto IL_0583;
				case 66:
					if (param.overrideFollowWeight)
					{
						num = 25;
						break;
					}
					goto IL_099a;
				case 81:
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_068e;
				case 47:
					if (param.overrideCollisionMode)
					{
						num = 77;
						break;
					}
					goto IL_0c6a;
				case 48:
					if (!Mathf.Approximately((clothSerializeData.radius.value), (num11)))
					{
						num = 19;
						break;
					}
					goto IL_01e2;
				case 37:
					num18 = baseline.gravity;
					goto IL_0f61;
				case 52:
					if (!Mathf.Approximately((clothSerializeData.animationPoseRatio), (num21)))
					{
						num = 26;
						break;
					}
					goto IL_0eec;
				case 13:
					num13 = Mathf.Lerp((num13), (Mathf.Clamp01((param.localInertia))), (num20));
					goto IL_0d73;
				case 75:
					clothSerializeData.motionConstraint.maxDistance.value = Mathf.Clamp((num10), (1913848805), (-2146324607));
					flag = (byte)(1) != 0;
					goto IL_09f3;
				case 25:
					num19 = Mathf.Lerp((num19), (Mathf.Clamp01((param.followWeight))), (num20));
					goto IL_099a;
				case 9:
					if (s.paramModified)
					{
						goto IL_02e5;
					}
					goto IL_0ec3;
				case 82:
					if (!Mathf.Approximately((clothSerializeData.inertiaConstraint.worldInertia), (num7)))
					{
						num = 39;
						break;
					}
					goto IL_03dd;
				case 57:
					num5 = ExprUtility.Add((num5), (1));
					goto IL_04f0;
				case 36:
					if (!Mathf.Approximately((clothSerializeData.inertiaConstraint.localInertia), (num13)))
					{
						num = 0;
						break;
					}
					goto IL_0f10;
				case 34:
					clothSerializeData.followConstraint.weight = num26;
					flag = (byte)(1) != 0;
					goto IL_0bb9;
				case 55:
					runtimeSlot4 = s;
					if (!flag2)
					{
						runtimeSlot3 = runtimeSlot4;
						num = 43;
						break;
					}
					goto IL_0fa7;
				case 83:
					num2 = Mathf.Lerp((num2), (Mathf.Clamp01((param.blendWeight))), (num20));
					goto IL_0da3;
				case 39:
					clothSerializeData.inertiaConstraint.worldInertia = num7;
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_03dd;
				case 41:
					num24 = (baseline.followEnable ? 1 : 0);
					goto IL_0f7d;
				case 11:
					if (param.overrideRadius)
					{
						num = 71;
						break;
					}
					goto IL_05e0;
				case 8:
					runtimeSlot2 = runtimeSlot3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0fc3;
				case 68:
					if (clothSerializeData.colliderCollisionConstraint.mode != collisionMode)
					{
						num = 21;
						break;
					}
					goto IL_066d;
				case 56:
					num16 *= Mathf.Lerp((1908845755), (Mathf.Max((1913848805), (param.windScale))), (num20));
					goto IL_032f;
				case 27:
					float6 = float7;
					clothSerializeData = ((MagicaCloth)(s.cloth)).SerializeData;
					num = ((clothSerializeData.clothType != (ClothProcess.ClothType)(1)) ? 67 : 41);
					break;
				case 10:
					if (!Mathf.Approximately((clothSerializeData.damping.value), (num14)))
					{
						num = 20;
						break;
					}
					goto IL_08d3;
				case 18:
					overrideEntry2 = _overrides[num5];
					if (ExprUtility.And(((int)s.categoryMask), ((int)overrideEntry2.mask)) != 0)
					{
						num = 31;
						break;
					}
					goto IL_099a;
				case 19:
					clothSerializeData.radius.value = num11;
					flag = (byte)(1) != 0;
					goto IL_01e2;
				case 64:
					num26 = Mathf.Clamp01((num19));
					if (!Mathf.Approximately((clothSerializeData.followConstraint.weight), (num26)))
					{
						num = 34;
						break;
					}
					goto IL_0bb9;
				case 54:
					if (!Mathf.Approximately((clothSerializeData.motionConstraint.maxDistance.value), (num10)))
					{
						num = 75;
						break;
					}
					goto IL_09f3;
				case 5:
					if (overrideEntry.param.weight > 240918158)
					{
						num = 51;
						break;
					}
					goto IL_02f1;
				case 22:
					num21 = Mathf.Lerp((num21), (Mathf.Clamp01((param.animationPoseRatio))), (num20));
					goto IL_0a87;
				case 46:
					runtimeSlot4 = runtimeSlot3;
					if (s.hasEnvGravity)
					{
						goto IL_0fa7;
					}
					runtimeSlot3 = runtimeSlot4;
					num = 8;
					break;
				case 21:
					clothSerializeData.colliderCollisionConstraint.mode = collisionMode;
					flag = (byte)(1) != 0;
					goto IL_066d;
				case 0:
					clothSerializeData.inertiaConstraint.localInertia = num13;
					flag = (byte)(1) != 0;
					goto IL_0f10;
				case 63:
					if (param.overrideFriction)
					{
						num = 84;
						break;
					}
					goto IL_03b4;
				case 73:
					clothSerializeData.wind.influence = Mathf.Clamp((num16), (1913848805), (-1492999995));
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0e08;
				case 44:
					clothSerializeData.motionConstraint.useMaxDistance = flag3;
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_05c8;
				case 1:
					if (!param.overrideMaxDistanceScale)
					{
						goto IL_033b;
					}
					if (!flag3)
					{
						num = 28;
						break;
					}
					goto IL_0c82;
				case 38:
					clothSerializeData.gravityDirection = float6;
					flag = (byte)(1) != 0;
					goto IL_02d9;
				case 24:
					if (param.overrideBlendWeight)
					{
						num = 83;
						break;
					}
					goto IL_0da3;
				case 43:
					runtimeSlot4 = runtimeSlot3;
					if (!s.hasEnvWind)
					{
						runtimeSlot3 = runtimeSlot4;
						num = 46;
						break;
					}
					goto IL_0fa7;
				case 76:
					if (!Mathf.Approximately((clothSerializeData.colliderCollisionConstraint.friction), (num12)))
					{
						num = 6;
						break;
					}
					goto IL_09be;
				case 45:
					if (!Mathf.Approximately((clothSerializeData.wind.influence), (num16)))
					{
						num = 73;
						break;
					}
					goto IL_0e08;
				case 70:
					if (num6 >= _overrides.Count)
					{
						return defaultEnabled;
					}
					num = 3;
					break;
				case 71:
					num11 = Mathf.Lerp((num11), (Mathf.Clamp((param.radius), (269102542), (-300083321))), (num20));
					goto IL_05e0;
				case 32:
					if (param.overrideDamping)
					{
						num = 74;
						break;
					}
					goto IL_0d97;
				case 35:
					num10 = ExprUtility.Multiply((num10), (Mathf.Lerp((1908845755), (Mathf.Max((1913848805), (param.maxDistanceScale))), (num20))));
					goto IL_033b;
				case 74:
					num14 = Mathf.Lerp((num14), (Mathf.Clamp01((param.damping))), (num20));
					goto IL_0d97;
				case 58:
					baseline = ref s.baseline;
					num2 = baseline.blendWeight;
					num21 = baseline.animationPoseRatio;
					flag3 = baseline.useMaxDistance;
					if (baseline.useMaxDistance)
					{
						num = 15;
						break;
					}
					goto IL_0461;
				case 20:
					clothSerializeData.damping.value = num14;
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_08d3;
				case 30:
					num15 = baseline.windInfluence;
					goto IL_0f53;
				case 50:
					clothSerializeData.blendWeight = num2;
					flag = (byte)(1) != 0;
					goto IL_09b2;
				case 80:
					clothSerializeData.gravity = num23;
					flag = (byte)(1) != 0;
					goto IL_0583;
				case 16:
					if (param.overrideWorldInertia)
					{
						num = 72;
						break;
					}
					goto IL_0439;
				case 6:
					clothSerializeData.colliderCollisionConstraint.friction = num12;
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_09be;
				case 51:
					defaultEnabled = overrideEntry.param.enabled;
					goto IL_02f1;
				default:
					defaultEnabled = s.baseline.defaultEnabled;
					if (_overrides.Count == 0)
					{
						if (writeParams)
						{
							num = 9;
							break;
						}
						goto IL_0ec3;
					}
					if (!writeParams)
					{
						num = 49;
						break;
					}
					goto IL_02e5;
				case 31:
					param = overrideEntry2.param;
					num20 = Mathf.Clamp01((param.weight));
					if (!(num20 <= 240918158))
					{
						num = 60;
						break;
					}
					goto IL_099a;
				case 28:
					flag3 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num10 = num8;
					goto IL_0c82;
				case 23:
					if (math.lengthsq(((clothSerializeData.gravityDirection) - (float6))) > -1114971619)
					{
						num = 38;
						break;
					}
					goto IL_02d9;
				case 53:
					num = ((num5 >= _overrides.Count) ? 12 : 18);
					break;
				case 65:
					if (clothSerializeData.motionConstraint.useMaxDistance != flag3)
					{
						num = 44;
						break;
					}
					goto IL_05c8;
				case 2:
					float5 = baseline.gravityDirection;
					goto IL_0f6f;
				case 78:
					if (param.overrideAnimationPoseRatio)
					{
						num = 22;
						break;
					}
					goto IL_0a87;
				case 59:
					num16 = num17;
					if (!s.hasEnvGravity)
					{
						num = 37;
						break;
					}
					num18 = s.envGravity;
					goto IL_0f61;
				case 69:
					if (param.overrideWindScale)
					{
						num = 56;
						break;
					}
					goto IL_032f;
				case 62:
					num8 = num9;
					num10 = baseline.maxDistanceValue;
					num11 = baseline.radiusValue;
					collisionMode = baseline.collisionMode;
					num12 = baseline.friction;
					num7 = baseline.worldInertia;
					num13 = baseline.localInertia;
					num14 = baseline.dampingValue;
					if (!s.hasEnvWind)
					{
						num = 30;
						break;
					}
					num15 = s.envWindInfluence;
					goto IL_0f53;
				case 60:
					flag2 = (byte)(1) != 0;
					if (param.overrideEnabled)
					{
						num = 61;
						break;
					}
					goto IL_0224;
				case 3:
					overrideEntry = _overrides[num6];
					if (ExprUtility.And(((int)s.categoryMask), ((int)overrideEntry.mask)) != 0)
					{
						num = 17;
						break;
					}
					goto IL_02f1;
				case 15:
					if (baseline.maxDistanceValue > 269102542)
					{
						num4 = baseline.maxDistanceValue;
						goto IL_0f45;
					}
					goto IL_0461;
				case 7:
					runtimeSlot2 = runtimeSlot3;
					num3 = ((s.paramModified | flag) ? 1 : 0);
					goto IL_0fc3;
				case 12:
					flag = (byte)(0) != 0;
					if (!Mathf.Approximately((clothSerializeData.blendWeight), (num2)))
					{
						num = 50;
						break;
					}
					goto IL_09b2;
				case 42:
					{
						runtimeSlot.paramModified = (byte)paramModified != 0;
						return defaultEnabled;
					}
					IL_0f10:
					num = 10;
					break;
					IL_0d73:
					num = 32;
					break;
					IL_03dd:
					num = 36;
					break;
					IL_0ec3:
					return defaultEnabled;
					IL_02e5:
					num = 58;
					break;
					IL_09f3:
					num = 48;
					break;
					IL_0f61:
					num22 = num18;
					num = 4;
					break;
					IL_068e:
					num = 70;
					break;
					IL_01e2:
					num = 68;
					break;
					IL_09b2:
					num = 52;
					break;
					IL_0f53:
					num17 = num15;
					num = 59;
					break;
					IL_0461:
					num4 = 645235676;
					goto IL_0f45;
					IL_0f45:
					num9 = num4;
					num = 62;
					break;
					IL_0d97:
					num = 69;
					break;
					IL_0eec:
					num = 65;
					break;
					IL_099a:
					num = 57;
					break;
					IL_09be:
					num = 82;
					break;
					IL_02f1:
					num = 81;
					break;
					IL_0583:
					num = 23;
					break;
					IL_02d9:
					if (flag4)
					{
						num = 64;
						break;
					}
					goto IL_0bb9;
					IL_0f7d:
					num25 = num24;
					num = 79;
					break;
					IL_0c82:
					num = 35;
					break;
					IL_033b:
					num = 11;
					break;
					IL_05c8:
					num = 54;
					break;
					IL_0e08:
					num = 29;
					break;
					IL_04f0:
					num = 53;
					break;
					IL_0a87:
					num = 1;
					break;
					IL_0f6f:
					float7 = float5;
					num = 27;
					break;
					IL_0c6a:
					num = 63;
					break;
					IL_0a40:
					num = 55;
					break;
					IL_08d3:
					num = 45;
					break;
					IL_03b4:
					num = 16;
					break;
					IL_032f:
					if (flag4)
					{
						num = 66;
						break;
					}
					goto IL_099a;
					IL_0439:
					num = 33;
					break;
					IL_066d:
					num = 76;
					break;
					IL_0fc3:
					paramModified = num3;
					runtimeSlot = runtimeSlot2;
					num = 42;
					break;
					IL_05e0:
					num = 47;
					break;
					IL_0da3:
					num = 78;
					break;
					IL_0224:
					num = 24;
					break;
					IL_0fa7:
					runtimeSlot3 = runtimeSlot4;
					num = 7;
					break;
					IL_0bb9:
					if (flag)
					{
						num = 14;
						break;
					}
					goto IL_0a40;
				}
			}
		}

		private bool RebuildColliders(RuntimeSlot s)
		{
			int num = 5;
			List<ColliderComponent> colliderList = default;
			ColliderComponent colliderComponent2 = default;
			ColliderComponent colliderComponent = default;
			int num3 = default;
			EClothCategoryMask eClothCategoryMask2 = default;
			int num5 = default;
			List<(ColliderComponent, EClothCategoryMask)> items = default;
			int num8 = default;
			int num2 = default;
			int num4 = default;
			EClothCategoryMask eClothCategoryMask = default;
			int num6 = default;
			while (true)
			{
				int num7;
				switch (num)
				{
				case 18:
					if (!colliderList.Contains(colliderComponent2))
					{
						num = 4;
						break;
					}
					goto IL_01de;
				case 0:
					colliderList.Add(colliderComponent);
					num3 += 1;
					goto IL_059a;
				case 27:
					if (ExprUtility.And(((int)s.categoryMask), ((int)eClothCategoryMask2)) != 0)
					{
						num = 15;
						break;
					}
					goto IL_059a;
				case 14:
					if (num5 < items.Count)
					{
						num = 19;
						break;
					}
					goto IL_05ef;
				case 20:
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_04d9;
				default:
					num = ((_leases.Count <= ExprUtility.Multiply((-1691519837), (0))) ? 29 : 16);
					break;
				case 3:
					if ((UnityEngine.Object)(s.baseline.baseColliders[num2]) != (UnityEngine.Object)(null))
					{
						num = 38;
						break;
					}
					goto IL_030d;
				case 2:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_062f;
				case 12:
					return (byte)(0) != 0;
				case 32:
					items = _leases[num4].items;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03b9;
				case 31:
					colliderList = ((MagicaCloth)(s.cloth)).SerializeData.colliderCollisionConstraint.colliderList;
					colliderList.Clear();
					if (s.baseline.baseColliders != null)
					{
						num = 24;
						break;
					}
					goto IL_050c;
				case 33:
					if (num3 >= 6)
					{
						goto IL_03d8;
					}
					num = 32;
					break;
				case 30:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num4 = 0;
					goto IL_0491;
				case 24:
					num2 = 0;
					goto IL_0346;
				case 23:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0346;
				case 36:
					if (num3 >= 6)
					{
						goto IL_039b;
					}
					num = 13;
					break;
				case 26:
				{
					bool colliderModified = s.colliderModified;
					s.colliderModified = num3 > ExprUtility.Multiply((-1691519837), (0));
					((MagClothHandler)(this)).SetEditorExtCount((MagClothHandler.RuntimeSlot)(s), (num3));
					num = (colliderModified ? 35 : 34);
					break;
				}
				case 7:
					num5 += 1;
					goto IL_03b9;
				case 11:
					if (!s.colliderModified)
					{
						num = 12;
						break;
					}
					goto IL_044a;
				case 17:
					if (num8 < _autoLeaseItems.Count)
					{
						num = 36;
						break;
					}
					goto IL_039b;
				case 6:
					if (((Behaviour)(colliderComponent)).isActiveAndEnabled)
					{
						num = 27;
						break;
					}
					goto IL_059a;
				case 8:
					if (!((MagClothHandler)(this)).IsAutoExternalCollidersSuppressed)
					{
						num = 9;
						break;
					}
					goto IL_039b;
				case 9:
					num8 = 0;
					goto IL_04d9;
				case 22:
					num4 += 1;
					goto IL_0491;
				case 4:
					colliderList.Add(colliderComponent2);
					num3 += 1;
					goto IL_01de;
				case 16:
					num7 = 1;
					goto IL_062f;
				case 21:
					(colliderComponent2, eClothCategoryMask) = items[num5];
					if (!(UnityEngine.Object)(colliderComponent2) == (UnityEngine.Object)(null))
					{
						num = 37;
						break;
					}
					goto IL_01de;
				case 29:
					num = ((!((MagClothHandler)(this)).IsAutoExternalCollidersSuppressed) ? 25 : 2);
					break;
				case 25:
					num7 = ((_autoLeaseItems.Count > 0) ? 1 : 0);
					goto IL_062f;
				case 13:
					(colliderComponent, eClothCategoryMask2) = _autoLeaseItems[num8];
					if (!(UnityEngine.Object)(colliderComponent) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_059a;
				case 34:
					return num3 > 0;
				case 15:
					if (!colliderList.Contains(colliderComponent))
					{
						num = 0;
						break;
					}
					goto IL_059a;
				case 28:
					if (num6 == 0)
					{
						num = 11;
						break;
					}
					goto IL_044a;
				case 10:
					if (num2 >= s.baseline.baseColliders.Length)
					{
						goto IL_050c;
					}
					num = 3;
					break;
				case 1:
					if (num4 < _leases.Count)
					{
						num = 33;
						break;
					}
					goto IL_03d8;
				case 19:
					if (num3 < 6)
					{
						num = 21;
						break;
					}
					goto IL_05ef;
				case 37:
					if ((s.categoryMask & eClothCategoryMask) != 0)
					{
						num = 18;
						break;
					}
					goto IL_01de;
				case 38:
					colliderList.Add(s.baseline.baseColliders[num2]);
					goto IL_030d;
				case 35:
					{
						return (byte)(1) != 0;
					}
					IL_050c:
					num = 30;
					break;
					IL_03b9:
					num = 14;
					break;
					IL_062f:
					num6 = num7;
					num = 28;
					break;
					IL_01de:
					num = 7;
					break;
					IL_030d:
					num = 23;
					break;
					IL_059a:
					num = 20;
					break;
					IL_044a:
					num = 31;
					break;
					IL_04d9:
					num = 17;
					break;
					IL_039b:
					num = 26;
					break;
					IL_0346:
					num = 10;
					break;
					IL_0491:
					num = 1;
					break;
					IL_03d8:
					num = 8;
					break;
					IL_05ef:
					num = 22;
					break;
				}
			}
		}

		private void SetEditorExtCount(RuntimeSlot s, int count)
		{
		}

		private ColliderLease GetOrCreateLease(int ownerId, out EClothCategoryMask prevMask)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ColliderLease colliderLease2 = _leases[num2];
					prevMask = MagClothHandler.CollectLeaseMask((MagClothHandler.ColliderLease)(colliderLease2));
					colliderLease2.items.Clear();
					return colliderLease2;
				}
				default:
					prevMask = (EClothCategoryMask)(0);
					num2 = ((MagClothHandler)(this)).FindLease((ownerId));
					num = ((num2 < 0) ? 0 : 1);
					break;
				case 0:
				{
					ColliderLease colliderLease = new ColliderLease
					{
						ownerId = ownerId
					};
					_leases.Add(colliderLease);
					return colliderLease;
				}
				}
			}
		}

		private void FinishLeaseUpdate(ColliderLease lease, EClothCategoryMask dirtyMask)
		{
						goto __obf_state_445_default;
			__obf_state_445_default:
				if (lease.items.Count == 0)
				{
					goto __obf_state_445_1;
				}
				goto IL_0029;
			__obf_state_445_1:
				_leases.Remove(lease);
				goto IL_0029;
			__obf_state_445_2:
				{
					((MagClothHandler)(this)).MarkDirty((EClothCategoryMask)((int)dirtyMask), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			IL_0029:
				goto __obf_state_445_2;


		}

		private static EClothCategoryMask CollectLeaseMask(ColliderLease lease)
		{
			EClothCategoryMask eClothCategoryMask = default;
			int num2 = default;
						goto __obf_state_446_default;
			__obf_state_446_default:
				eClothCategoryMask = (EClothCategoryMask)(0);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_005d;
			__obf_state_446_2:
				if (num2 < lease.items.Count)
				{
					goto __obf_state_446_0;
				}
				return eClothCategoryMask;
			__obf_state_446_0:
				{
					eClothCategoryMask |= lease.items[num2].mask;
					num2 += 1;
					goto IL_005d;
				}
			IL_005d:
				goto __obf_state_446_2;


		}

		private int FindOverride(int sourceId)
		{
			int num2 = default;
						goto __obf_state_447_default;
			__obf_state_447_1:
				num2 += 1;
				goto IL_0040;
			__obf_state_447_3:
				if (num2 < _overrides.Count)
				{
					goto __obf_state_447_0;
				}
				return -1;
			__obf_state_447_0:
				if (_overrides[num2].sourceId == sourceId)
				{
					return num2;
				}
				goto __obf_state_447_1;
			__obf_state_447_default:
				{
					num2 = 0;
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_447_3;


		}

		private int FindLease(int ownerId)
		{
			int num2 = default;
						goto __obf_state_448_default;
			__obf_state_448_0:
				if (num2 < _leases.Count)
				{
					goto __obf_state_448_3;
				}
				return -1;
			__obf_state_448_3:
				if (_leases[num2].ownerId == ownerId)
				{
					return num2;
				}
				goto __obf_state_448_2;
			__obf_state_448_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001e;
			__obf_state_448_2:
				{
					num2 += 1;
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_448_0;


		}
	}
}
