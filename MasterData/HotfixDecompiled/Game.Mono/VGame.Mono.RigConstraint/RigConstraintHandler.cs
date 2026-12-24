namespace VGame.Mono.RigConstraint
{
	[DisallowMultipleComponent]
	public sealed class RigConstraintHandler : MonoBehaviour
	{
		private readonly struct TargetState(Transform target, bool restorePosition = true)
		{
			private readonly Transform _target = target;

			private readonly Vector3 _localPosition = ((Transform)(target)).localPosition;

			private readonly Quaternion _localRotation = ((Transform)(target)).localRotation;

			private readonly Transform _parent = ((Transform)(target)).parent;

			private readonly bool _restorePosition = restorePosition;

			public void Restore(Transform actor)
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((!_restorePosition) ? 5 : 4);
						break;
					case 4:
						((Transform)(_target)).SetLocalPositionAndRotation((_localPosition), (_localRotation));
						return;
					case 2:
						if ((UnityEngine.Object)(((Transform)(_target)).parent) != (UnityEngine.Object)(_parent))
						{
							return;
						}
						num = 0;
						break;
					default:
						if (!(UnityEngine.Object)(_target) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						return;
					case 0:
						if (!((Transform)(_target)).IsChildOf((Transform)(actor)))
						{
							return;
						}
						num = 1;
						break;
					case 5:
						((Transform)(_target)).localRotation = (_localRotation);
						return;
					}
				}
			}
		}

		private readonly struct LayerState(RigLayer layer)
		{
			private readonly RigLayer _layer = layer;

			private readonly bool _defaultActive = ((RigLayer)(layer)).active;

			public void SetActive(bool active)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (_layer != null)
						{
							break;
						}
						return;
					case 0:
						((RigLayer)(_layer)).active = ((active ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					num = 0;
				}
			}

			public unsafe void Restore()
			{
				((RigConstraintHandler.LayerState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->SetActive(((_defaultActive ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		private const string FullBodyRigName = "Rig_BodyIK";

		[SerializeField]
		[HideInInspector]
		private RigBuilder rigBuilder;

		[SerializeField]
		[HideInInspector]
		private Rig fullBodyRig;

		[SerializeField]
		[HideInInspector]
		private MultiParentConstraint pelvis;

		[SerializeField]
		[HideInInspector]
		private TwoBoneIKConstraint leftHand;

		[SerializeField]
		[HideInInspector]
		private TwoBoneIKConstraint rightHand;

		[SerializeField]
		[HideInInspector]
		private TwoBoneIKConstraint leftFoot;

		[SerializeField]
		[HideInInspector]
		private TwoBoneIKConstraint rightFoot;

		[SerializeField]
		private bool resetOnDisable = (byte)(1) != 0;

		[SerializeField]
		private bool enableCollisionIK;

		private readonly List<LayerState> _rigLayerDefaults = new List<LayerState>();

		private readonly List<TargetState> _targetDefaults = new List<TargetState>();

		private TargetState[] _poolPose;

		private bool _defaultCollisionIK;

		private bool _restoredForPool;

		private bool _initialized;

		private bool _rigConstraintEnabled = (byte)(1) != 0;

		private bool _manualEvaluation;

		private IRigCollisionIKProvider _collisionProvider;

		[CompilerGenerated]
		private Action<RigConstraintHandler> m_BeforeManualEvaluate;

		public bool IsReady
		{
			get
			{
								goto __obf_state_419_default;
				__obf_state_419_7:
					if (RigConstraintHandler.IsValid((TwoBoneIKConstraint)(rightHand)))
					{
						goto __obf_state_419_2;
					}
					goto IL_00f2;
				__obf_state_419_1:
					if ((UnityEngine.Object)(fullBodyRig) != (UnityEngine.Object)(null))
					{
						goto __obf_state_419_9;
					}
					goto IL_00f2;
				__obf_state_419_3:
					if (RigConstraintHandler.IsValid((TwoBoneIKConstraint)(leftHand)))
					{
						goto __obf_state_419_7;
					}
					goto IL_00f2;
				__obf_state_419_default:
					if (_initialized)
					{
						goto __obf_state_419_5;
					}
					goto IL_00f2;
				__obf_state_419_2:
					if (RigConstraintHandler.IsValid((TwoBoneIKConstraint)(leftFoot)))
					{
						goto __obf_state_419_0;
					}
					goto IL_00f2;
				__obf_state_419_6:
					if (RigConstraintHandler.IsValid((MultiParentConstraint)(pelvis)))
					{
						goto __obf_state_419_3;
					}
					goto IL_00f2;
				__obf_state_419_9:
					if (((RigConstraintHandler)(this)).HasRigLayer((Rig)(fullBodyRig)))
					{
						goto __obf_state_419_6;
					}
					goto IL_00f2;
				__obf_state_419_5:
					if ((UnityEngine.Object)(rigBuilder) != (UnityEngine.Object)(null))
					{
						goto __obf_state_419_1;
					}
					goto IL_00f2;
				__obf_state_419_0:
					return RigConstraintHandler.IsValid((TwoBoneIKConstraint)(rightFoot));
				__obf_state_419_4:
					{
						return (byte)(0) != 0;
					}
				IL_00f2:
					goto __obf_state_419_4;


			}
		}

		public bool IsIKActive
		{
			get
			{
								goto __obf_state_420_default;
				__obf_state_420_default:
					if ((UnityEngine.Object)(fullBodyRig) != (UnityEngine.Object)(null))
					{
						goto __obf_state_420_0;
					}
					goto IL_001e;
				__obf_state_420_2:
					return ((RigConstraintHandler)(this)).IsRigLayerActive((Rig)(fullBodyRig));
				__obf_state_420_0:
					if (((Rig)(fullBodyRig)).weight > 1913848805)
					{
						goto __obf_state_420_2;
					}
					goto IL_001e;
				__obf_state_420_3:
					{
						return (byte)(0) != 0;
					}
				IL_001e:
					goto __obf_state_420_3;


			}
		}

		public float IKWeight
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(fullBodyRig) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 0:
						return ((Rig)(fullBodyRig)).weight;
					}
					num = 0;
				}
			}
		}

		public bool IsRigConstraintEnabled => _rigConstraintEnabled;

		public bool IsManualEvaluation => _manualEvaluation;

		public bool IsCollisionIKEnabled
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _rigConstraintEnabled;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((!enableCollisionIK) ? 2 : 0);
				}
			}
		}

		public int ManagedRigLayerCount => _rigLayerDefaults.Count;

		public unsafe bool IsEditorPreviewing
		{
			get
			{
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						PlayableGraph playableGraph = ((RigBuilder)(rigBuilder)).graph;
						return ((PlayableGraph*)((nint)(&playableGraph)))->IsValid();
					}
					case 1:
						return (byte)(0) != 0;
					case 3:
						num = ((!(UnityEngine.Object)(rigBuilder) != (UnityEngine.Object)(null)) ? 5 : 2);
						break;
					default:
						num = ((!Application.isPlaying) ? 4 : 1);
						break;
					case 4:
						if ((UnityEngine.Object)(rigBuilder) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0048;
					case 0:
						rigBuilder = ((UnityEngine.Component)(this)).GetComponent<RigBuilder>();
						goto IL_0048;
					case 5:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_0048:
						num = 3;
						break;
					}
				}
			}
		}

		public event Action<RigConstraintHandler> BeforeManualEvaluate
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<RigConstraintHandler> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_BeforeManualEvaluate;
						break;
					case 1:
					{
						Action<RigConstraintHandler> action = action2;
						Action<RigConstraintHandler> value2 = (Action<RigConstraintHandler>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_BeforeManualEvaluate, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<RigConstraintHandler> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_BeforeManualEvaluate;
						break;
					case 0:
					{
						Action<RigConstraintHandler> action = action2;
						Action<RigConstraintHandler> value2 = (Action<RigConstraintHandler>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_BeforeManualEvaluate, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		private void Awake()
		{
			((RigConstraintHandler)(this)).Initialize();
			_defaultCollisionIK = enableCollisionIK;
			((RigConstraintHandler)(this)).CachePoolPose();
		}

		private unsafe void OnTransformParentChanged()
		{
			PoolObject poolObject = default;
						goto __obf_state_421_default;
			__obf_state_421_0:
				if (poolObject.isPooled)
				{
					goto __obf_state_421_3;
				}
				return;
			__obf_state_421_default:
				if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeSelf)
				{
					goto __obf_state_421_1;
				}
				return;
			__obf_state_421_3:
				((RigConstraintHandler)(this)).RestoreHandBindRotationsForPool();
				return;
			__obf_state_421_1:
				if (((UnityEngine.Component)(this)).TryGetComponent(out *(PoolObject*)((UIntPtr)(&poolObject))))
				{
					goto __obf_state_421_0;
				}
				return;


		}

		private void OnDisable()
		{
			int num = 1;
			IRigCollisionIKProvider rigCollisionIKProvider = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (resetOnDisable)
					{
						num = 6;
						continue;
					}
					goto IL_0040;
				case 5:
					num = 4;
					continue;
				case 0:
					((IRigCollisionIKProvider)(rigCollisionIKProvider)).ResetCollisionState();
					goto case 5;
				case 4:
					if (Application.isPlaying)
					{
						num = 3;
						continue;
					}
					goto IL_0040;
				case 6:
					if (_initialized)
					{
						num = 2;
						continue;
					}
					goto IL_0040;
				case 2:
					((RigConstraintHandler)(this)).CleanupFullBodyIK();
					return;
				case 7:
					{
						((RigConstraintHandler)(this)).ExitManualEvaluation();
						return;
					}
					IL_0040:
					num = 7;
					continue;
				}
				_restoredForPool = (byte)(0) != 0;
				IRigCollisionIKProvider collisionProvider = _collisionProvider;
				if (collisionProvider == null)
				{
					rigCollisionIKProvider = collisionProvider;
					num = 5;
				}
				else
				{
					rigCollisionIKProvider = collisionProvider;
					num = 0;
				}
			}
		}

		public bool Initialize()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					fullBodyRig = ((RigConstraintHandler)(this)).FindFullBodyRig();
					goto IL_002a;
				case 0:
					if ((UnityEngine.Object)(rigBuilder) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0032;
				case 4:
					return ((RigConstraintHandler)(this)).IsReady;
				default:
					num = (_initialized ? 4 : 0);
					break;
				case 1:
					if ((UnityEngine.Object)(fullBodyRig) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_002a;
				case 2:
					rigBuilder = ((UnityEngine.Component)(this)).GetComponent<RigBuilder>();
					goto IL_0032;
				case 6:
					{
						((RigConstraintHandler)(this)).CacheRigLayerDefaults();
						((RigConstraintHandler)(this)).CacheTargetDefaults();
						_initialized = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return ((RigConstraintHandler)(this)).IsReady;
					}
					IL_002a:
					num = 6;
					break;
					IL_0032:
					num = 1;
					break;
				}
			}
		}

		public void Configure(RigBuilder targetRigBuilder, Rig targetFullBodyRig, MultiParentConstraint pelvisConstraint, TwoBoneIKConstraint leftHandConstraint, TwoBoneIKConstraint rightHandConstraint, TwoBoneIKConstraint leftFootConstraint, TwoBoneIKConstraint rightFootConstraint)
		{
			rigBuilder = targetRigBuilder;
			fullBodyRig = targetFullBodyRig;
			pelvis = pelvisConstraint;
			leftHand = leftHandConstraint;
			rightHand = rightHandConstraint;
			leftFoot = leftFootConstraint;
			rightFoot = rightFootConstraint;
			((RigConstraintHandler)(this)).RefreshRigConstraintLayers();
		}

		[ContextMenu("Refresh Rig Constraint Layers")]
		public void RefreshRigConstraintLayers()
		{
						goto __obf_state_422_default;
			__obf_state_422_1:
				rigBuilder = ((UnityEngine.Component)(this)).GetComponent<RigBuilder>();
				goto IL_0045;
			__obf_state_422_default:
				_initialized = (byte)(0) != 0;
				if ((UnityEngine.Object)(rigBuilder) == (UnityEngine.Object)(null))
				{
					goto __obf_state_422_1;
				}
				goto IL_0045;
			__obf_state_422_4:
				if ((UnityEngine.Object)(fullBodyRig) == (UnityEngine.Object)(null))
				{
					goto __obf_state_422_0;
				}
				goto IL_0022;
			__obf_state_422_0:
				fullBodyRig = ((RigConstraintHandler)(this)).FindFullBodyRig();
				goto IL_0022;
			__obf_state_422_3:
				{
					((RigConstraintHandler)(this)).CacheRigLayerDefaults();
					((RigConstraintHandler)(this)).CacheTargetDefaults();
					_initialized = (byte)(1) != 0;
					return;
				}
			IL_0022:
				goto __obf_state_422_3;
			IL_0045:
				goto __obf_state_422_4;


		}

		public unsafe bool Validate(out string error)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (!RigConstraintHandler.IsValid((TwoBoneIKConstraint)(rightHand)))
					{
						goto IL_0152;
					}
					num = 6;
					break;
				case 0:
					return RigConstraintHandler.Fail((string)("脚部 IK 约束无效。"), out error);
				case 9:
					return RigConstraintHandler.Fail((string)("缺少 RigBuilder。"), out error);
				case 6:
					if (RigConstraintHandler.IsValid((TwoBoneIKConstraint)(leftFoot)))
					{
						num = 10;
						break;
					}
					goto IL_0187;
				case 11:
					num = ((!((RigConstraintHandler)(this)).HasRigLayer((Rig)(fullBodyRig))) ? 12 : 5);
					break;
				case 2:
					num = ((!(UnityEngine.Object)(fullBodyRig) == (UnityEngine.Object)(null)) ? 11 : 13);
					break;
				default:
					((RigConstraintHandler)(this)).Initialize();
					num = ((!(UnityEngine.Object)(rigBuilder) == (UnityEngine.Object)(null)) ? 2 : 9);
					break;
				case 14:
					if (RigConstraintHandler.IsValid((TwoBoneIKConstraint)(leftHand)))
					{
						num = 7;
						break;
					}
					goto IL_0152;
				case 5:
					num = (RigConstraintHandler.IsValid((MultiParentConstraint)(pelvis)) ? 14 : 8);
					break;
				case 13:
					return RigConstraintHandler.Fail((string)("缺少 FullBody Rig。"), out error);
				case 8:
					return RigConstraintHandler.Fail((string)("Pelvis 约束无效。"), out error);
				case 10:
					if (!RigConstraintHandler.IsValid((TwoBoneIKConstraint)(rightFoot)))
					{
						goto IL_0187;
					}
					num = 1;
					break;
				case 4:
					return RigConstraintHandler.Fail((string)("手部 IK 约束无效。"), out error);
				case 12:
					return RigConstraintHandler.Fail((string)("FullBody Rig 未注册到 RigBuilder Layers。"), out error);
				case 1:
					{
						error = string.Empty;
						return (byte)(1) != 0;
					}
					IL_0152:
					num = 4;
					break;
					IL_0187:
					num = 0;
					break;
				}
			}
		}

		public unsafe bool TryGetLimbBones(RigIKChain chain, out Transform root, out Transform mid, out Transform tip)
		{
			int num = 2;
			TwoBoneIKConstraint twoBoneIKConstraint = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if ((UnityEngine.Object)(mid) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00e2;
				default:
					twoBoneIKConstraint = ((RigConstraintHandler)(this)).GetLimb((RigIKChain)((int)chain));
					num = ((!(UnityEngine.Object)(twoBoneIKConstraint) == (UnityEngine.Object)(null)) ? 0 : 4);
					break;
				case 4:
					root = null;
					mid = null;
					tip = null;
					return (byte)(0) != 0;
				case 0:
					root = ((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).data)))->root;
					mid = ((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).data)))->mid;
					tip = ((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).data)))->tip;
					if ((UnityEngine.Object)(root) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00e2;
				case 3:
					return (UnityEngine.Object)(tip) != (UnityEngine.Object)(null);
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_00e2:
					num = 1;
					break;
				}
			}
		}

		public unsafe bool TryGetBone(RigIKChain chain, out Transform bone)
		{
			int num = ((chain != RigIKChain.Pelvis) ? 1 : 2);
			ref Transform reference = default;
			ref Transform reference2 = default;
			object obj = default;
			ref Transform reference4 = default;
			TwoBoneIKConstraint twoBoneIKConstraint = default;
			ref Transform reference5 = default;
			object obj3 = default;
			while (true)
			{
				ref Transform reference6;
				object obj4;
				ref Transform reference3;
				object obj2;
				switch (num)
				{
				case 7:
					reference6 = ref reference;
					obj4 = null;
					goto IL_00fe;
				case 0:
					reference2 = (Transform)obj;
					goto IL_0083;
				case 4:
					reference6 = ref reference;
					obj4 = ((MultiParentConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<MultiParentConstraintJob, MultiParentConstraintData, MultiParentConstraintJobBinder<MultiParentConstraintData>>)(pelvis)).data)))->constrainedObject;
					goto IL_00fe;
				case 8:
					reference3 = ref reference4;
					obj2 = ((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).data)))->tip;
					goto IL_0126;
				case 1:
					twoBoneIKConstraint = ((RigConstraintHandler)(this)).GetLimb((RigIKChain)((int)chain));
					if (!(UnityEngine.Object)(twoBoneIKConstraint) != (UnityEngine.Object)(null))
					{
						reference4 = ref bone;
						num = 6;
					}
					else
					{
						reference4 = ref bone;
						num = 8;
					}
					break;
				case 5:
					reference5 = (Transform)obj3;
					goto IL_0083;
				case 6:
					reference3 = ref reference4;
					obj2 = null;
					goto IL_0126;
				default:
					if (!(UnityEngine.Object)(pelvis) != (UnityEngine.Object)(null))
					{
						reference = ref bone;
						num = 7;
					}
					else
					{
						reference = ref bone;
						num = 4;
					}
					break;
				case 3:
					{
						return (UnityEngine.Object)(bone) != (UnityEngine.Object)(null);
					}
					IL_0083:
					num = 3;
					break;
					IL_00fe:
					obj = obj4;
					reference2 = ref reference6;
					num = 0;
					break;
					IL_0126:
					obj3 = obj2;
					reference5 = ref reference3;
					num = 5;
					break;
				}
			}
		}

		public unsafe bool TryGetTarget(RigIKChain chain, out Transform target)
		{
			int num = ((chain != RigIKChain.Pelvis) ? 1 : 4);
			ref Transform reference7 = default;
			object obj4 = default;
			ref Transform reference2 = default;
			ref Transform reference4 = default;
			TwoBoneIKConstraint twoBoneIKConstraint = default;
			ref Transform reference3 = default;
			object obj2 = default;
			while (true)
			{
				ref Transform reference5;
				WeightedTransformArray weightedTransformArray;
				ref Transform reference;
				object obj;
				ref Transform reference6;
				object obj3;
				switch (num)
				{
				case 9:
					reference7 = (Transform)obj4;
					goto IL_003e;
				case 3:
					reference5 = ref reference2;
					weightedTransformArray = ((MultiParentConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<MultiParentConstraintJob, MultiParentConstraintData, MultiParentConstraintJobBinder<MultiParentConstraintData>>)(pelvis)).data)))->sourceObjects;
					if (((WeightedTransformArray*)((nint)(&weightedTransformArray)))->Count <= 0)
					{
						goto IL_0154;
					}
					reference2 = ref reference5;
					num = 2;
					break;
				case 2:
					reference = ref reference2;
					weightedTransformArray = ((MultiParentConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<MultiParentConstraintJob, MultiParentConstraintData, MultiParentConstraintJobBinder<MultiParentConstraintData>>)(pelvis)).data)))->sourceObjects;
					obj = (*(WeightedTransformArray*)((nint)(&weightedTransformArray)))[(0)].transform;
					goto IL_016c;
				default:
					reference5 = ref target;
					if ((UnityEngine.Object)(pelvis) != (UnityEngine.Object)(null))
					{
						reference2 = ref reference5;
						num = 3;
						break;
					}
					goto IL_0154;
				case 8:
					reference6 = ref reference4;
					obj3 = null;
					goto IL_0195;
				case 5:
					reference6 = ref reference4;
					obj3 = ((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).data)))->target;
					goto IL_0195;
				case 1:
					twoBoneIKConstraint = ((RigConstraintHandler)(this)).GetLimb((RigIKChain)((int)chain));
					if (!(UnityEngine.Object)(twoBoneIKConstraint) != (UnityEngine.Object)(null))
					{
						reference4 = ref target;
						num = 8;
					}
					else
					{
						reference4 = ref target;
						num = 5;
					}
					break;
				case 6:
					reference3 = (Transform)obj2;
					goto IL_003e;
				case 0:
					reference = ref reference2;
					obj = null;
					goto IL_016c;
				case 7:
					{
						return (UnityEngine.Object)(target) != (UnityEngine.Object)(null);
					}
					IL_0154:
					reference2 = ref reference5;
					num = 0;
					break;
					IL_003e:
					num = 7;
					break;
					IL_0195:
					obj2 = obj3;
					reference3 = ref reference6;
					num = 6;
					break;
					IL_016c:
					obj4 = obj;
					reference7 = ref reference;
					num = 9;
					break;
				}
			}
		}

		public unsafe bool TryGetHint(RigIKChain chain, out Transform hint)
		{
			int num = 2;
			ref Transform reference3 = default;
			TwoBoneIKConstraint twoBoneIKConstraint = default;
			ref Transform reference = default;
			object obj = default;
			while (true)
			{
				ref Transform reference2;
				object obj2;
				switch (num)
				{
				case 0:
					reference2 = ref reference3;
					obj2 = null;
					goto IL_0072;
				case 1:
					reference2 = ref reference3;
					obj2 = ((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).data)))->hint;
					goto IL_0072;
				case 3:
					{
						reference = (Transform)obj;
						return (UnityEngine.Object)(hint) != (UnityEngine.Object)(null);
					}
					IL_0072:
					obj = obj2;
					reference = ref reference2;
					num = 3;
					continue;
				}
				twoBoneIKConstraint = ((RigConstraintHandler)(this)).GetLimb((RigIKChain)((int)chain));
				if (!(UnityEngine.Object)(twoBoneIKConstraint) != (UnityEngine.Object)(null))
				{
					reference3 = ref hint;
					num = 0;
				}
				else
				{
					reference3 = ref hint;
					num = 1;
				}
			}
		}

		public bool SetIKWeight(float weight)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((RigConstraintHandler)(this)).IsIKApplicable() ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					((RigConstraintHandler)(this)).SetIKWeightInternal((weight));
					return (byte)(1) != 0;
				}
			}
		}

		public bool SetChainWeight(RigIKChain chain, float weight)
		{
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return ((RigConstraintHandler)(this)).SetChainWeightInternal((RigIKChain)((int)chain), (weight));
				}
				num = ((!((RigConstraintHandler)(this)).IsIKApplicable()) ? 1 : 0);
			}
		}

		public float GetChainWeight(RigIKChain chain)
		{
			int num = ((chain != RigIKChain.Pelvis) ? 1 : 2);
			TwoBoneIKConstraint twoBoneIKConstraint = default;
						goto __obf_state_423_default;
			__obf_state_423_1:
				twoBoneIKConstraint = ((RigConstraintHandler)(this)).GetLimb((RigIKChain)((int)chain));
				if ((UnityEngine.Object)(twoBoneIKConstraint) != (UnityEngine.Object)(null))
				{
					goto __obf_state_423_3;
				}
				return 1913848805;
			__obf_state_423_0:
				return ((RigConstraint<MultiParentConstraintJob, MultiParentConstraintData, MultiParentConstraintJobBinder<MultiParentConstraintData>>)(pelvis)).weight;
			__obf_state_423_default:
				if (!(UnityEngine.Object)(pelvis) != (UnityEngine.Object)(null))
				{
					return 1913848805;
				}
				goto __obf_state_423_0;
			__obf_state_423_3:
				return ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).weight;


		}

		public bool SetLimbWeights(RigIKChain chain, float positionWeight, float rotationWeight)
		{
			return ((RigConstraintHandler)(this)).SetLimbWeights((RigIKChain)((int)chain), (positionWeight), (rotationWeight), (Mathf.Max((positionWeight), (rotationWeight))));
		}

		public bool SetLimbWeights(RigIKChain chain, float positionWeight, float rotationWeight, float hintWeight)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return ((RigConstraintHandler)(this)).SetLimbWeightsInternal((RigIKChain)((int)chain), (positionWeight), (rotationWeight), (hintWeight));
				}
				num = (((RigConstraintHandler)(this)).IsIKApplicable() ? 1 : 2);
			}
		}

		private unsafe bool SetLimbWeightsInternal(RigIKChain chain, float positionWeight, float rotationWeight, float hintWeight)
		{
			int num = 2;
			TwoBoneIKConstraint twoBoneIKConstraint3 = default;
			TwoBoneIKConstraint twoBoneIKConstraint4 = default;
			TwoBoneIKConstraint twoBoneIKConstraint = default;
			float num2 = default;
			while (true)
			{
				TwoBoneIKConstraint twoBoneIKConstraint5;
				float num3;
				TwoBoneIKConstraint twoBoneIKConstraint2;
				switch (num)
				{
				case 6:
					twoBoneIKConstraint5 = twoBoneIKConstraint3;
					num3 = 1913848805;
					goto IL_014e;
				default:
					twoBoneIKConstraint4 = ((RigConstraintHandler)(this)).GetLimb((RigIKChain)((int)chain));
					num = ((UnityEngine.Object)(twoBoneIKConstraint4) == (UnityEngine.Object)(null) ? 5 : 7);
					break;
				case 4:
					twoBoneIKConstraint2 = twoBoneIKConstraint3;
					if (!(rotationWeight > 1913848805))
					{
						twoBoneIKConstraint3 = twoBoneIKConstraint2;
						num = 1;
						break;
					}
					goto IL_0142;
				case 7:
					positionWeight = Mathf.Clamp01((positionWeight));
					rotationWeight = Mathf.Clamp01((rotationWeight));
					hintWeight = Mathf.Clamp01((hintWeight));
					((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint4)).data)))->targetPositionWeight = (positionWeight);
					((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint4)).data)))->targetRotationWeight = (rotationWeight);
					((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint4)).data)))->hintWeight = (hintWeight);
					twoBoneIKConstraint2 = twoBoneIKConstraint4;
					if (!(positionWeight > 1913848805))
					{
						twoBoneIKConstraint3 = twoBoneIKConstraint2;
						num = 4;
						break;
					}
					goto IL_0142;
				case 0:
					twoBoneIKConstraint5 = twoBoneIKConstraint3;
					num3 = 1908845755;
					goto IL_014e;
				case 1:
					twoBoneIKConstraint2 = twoBoneIKConstraint3;
					if (!(hintWeight > 1913848805))
					{
						twoBoneIKConstraint3 = twoBoneIKConstraint2;
						num = 6;
						break;
					}
					goto IL_0142;
				case 5:
					return (byte)(0) != 0;
				case 3:
					{
						((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).weight = (num2);
						return (byte)(1) != 0;
					}
					IL_014e:
					num2 = num3;
					twoBoneIKConstraint = twoBoneIKConstraint5;
					num = 3;
					break;
					IL_0142:
					twoBoneIKConstraint3 = twoBoneIKConstraint2;
					num = 0;
					break;
				}
			}
		}

		public unsafe bool SetTargetWorldPose(RigIKChain chain, Vector3 position, Quaternion rotation)
		{
			Transform transform = default;
						goto __obf_state_424_default;
			__obf_state_424_0:
				if (!((RigConstraintHandler)(this)).TryGetTarget((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform))))
				{
					goto IL_003f;
				}
				goto __obf_state_424_3;
			__obf_state_424_default:
				if (((RigConstraintHandler)(this)).IsIKApplicable())
				{
					goto __obf_state_424_0;
				}
				goto IL_003f;
			__obf_state_424_1:
				return (byte)(0) != 0;
			__obf_state_424_3:
				{
					((Transform)(transform)).SetPositionAndRotation((position), (rotation));
					return (byte)(1) != 0;
				}
			IL_003f:
				goto __obf_state_424_1;


		}

		public unsafe bool SetTargetLocalPose(RigIKChain chain, Vector3 position, Quaternion rotation)
		{
			Transform transform = default;
						goto __obf_state_425_default;
			__obf_state_425_2:
				if (!((RigConstraintHandler)(this)).TryGetTarget((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform))))
				{
					goto IL_0040;
				}
				goto __obf_state_425_0;
			__obf_state_425_1:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_425_default:
				if (((RigConstraintHandler)(this)).IsIKApplicable())
				{
					goto __obf_state_425_2;
				}
				goto IL_0040;
			__obf_state_425_0:
				{
					((Transform)(transform)).SetLocalPositionAndRotation((position), (rotation));
					return (byte)(1) != 0;
				}
			IL_0040:
				goto __obf_state_425_1;


		}

		public unsafe bool SetTargetPoseFromBone(RigIKChain chain, Vector3 localPositionOffset, Quaternion localRotationOffset)
		{
			Transform transform2 = default;
			Transform transform = default;
						goto __obf_state_426_default;
			__obf_state_426_4:
				return (byte)(0) != 0;
			__obf_state_426_3:
				if (((RigConstraintHandler)(this)).TryGetBone((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform2))))
				{
					goto __obf_state_426_1;
				}
				goto IL_0079;
			__obf_state_426_default:
				if (((RigConstraintHandler)(this)).IsIKApplicable())
				{
					goto __obf_state_426_3;
				}
				goto IL_0079;
			__obf_state_426_1:
				if (((RigConstraintHandler)(this)).TryGetTarget((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform))))
				{
					goto __obf_state_426_0;
				}
				goto IL_0079;
			__obf_state_426_0:
				{
					((Transform)(transform)).SetPositionAndRotation(((((Transform)(transform2)).position) + ((((Transform)(transform2)).rotation) * (localPositionOffset))), ((((Transform)(transform2)).rotation) * (localRotationOffset)));
					return (byte)(1) != 0;
				}
			IL_0079:
				goto __obf_state_426_4;


		}

		public unsafe bool SetHintWorldPosition(RigIKChain chain, Vector3 position, float weight = 1f)
		{
			int num = 0;
			TwoBoneIKConstraint twoBoneIKConstraint = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					twoBoneIKConstraint = ((RigConstraintHandler)(this)).GetLimb((RigIKChain)((int)chain));
					if (!(UnityEngine.Object)(twoBoneIKConstraint) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00bf;
				case 1:
					if (!(UnityEngine.Object)(((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).data)))->hint) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00bf;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				default:
					num = (((RigConstraintHandler)(this)).IsIKApplicable() ? 4 : 5);
					break;
				case 3:
					{
						((Transform)(((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).data)))->hint)).position = (position);
						((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).data)))->hintWeight = (Mathf.Clamp01((weight)));
						return (byte)(1) != 0;
					}
					IL_00bf:
					num = 2;
					break;
				}
			}
		}

		private unsafe void CachePoolPose()
		{
			int num = 1;
			<>c__DisplayClass57_0 obj = default;
			Transform transform2 = default;
			Transform transform = default;
			List<IRigConstraint> list = default;
			RigLayer current = default;
			object obj3 = default;
			TwoBoneIKConstraint twoBoneIKConstraint = default;
			int num4 = default;
			int num5 = default;
			IRigConstraint current2 = default;
			BendCorrectionConstraint bendCorrectionConstraint = default;
			BendCorrectionTargetArray bendCorrectionTargetArray = default;
			int num3 = default;
			int num2 = default;
			TwistCorrection twistCorrection = default;
			WeightedTransformArray weightedTransformArray = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj.<>4__this = this;
					if ((UnityEngine.Object)(rigBuilder) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					UnityEngine.Pool.PooledObject<Dictionary<Transform, bool>> pooledObject = UnityEngine.Pool.CollectionPool<Dictionary<Transform, bool>, KeyValuePair<Transform, bool>>.Get(out *(Dictionary<Transform, bool>*)((UIntPtr)(&obj.nodes)));
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								{
									void Cache(Transform bone, bool flag = false, ref RigConstraintHandler.<>c__DisplayClass57_0 reference)
											{
															goto __obf_state_485_default;
												__obf_state_485_0:
													reference.nodes[bone] = flag;
													return;
												__obf_state_485_1:
													if (reference.nodes.ContainsKey(bone))
													{
														return;
													}
													goto IL_00b7;
												__obf_state_485_4:
													if (!((Transform)(bone)).IsChildOf((Transform)(((UnityEngine.Component)((this))).transform)))
													{
														return;
													}
													if (!flag)
													{
														goto __obf_state_485_1;
													}
													goto IL_00b7;
												__obf_state_485_default:
													if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(null))
													{
														return;
													}
													goto __obf_state_485_3;
												__obf_state_485_3:
													{
														if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(((UnityEngine.Component)((this))).transform))
														{
															return;
														}
														goto __obf_state_485_4;
													}
												IL_00b7:
													goto __obf_state_485_0;


											}
									Cache((Transform)(transform2), (((byte)(0))) != 0, ref obj);
								}
								goto IL_00a2;
							case 4:
								{
									void Cache(Transform bone, bool flag = false, ref RigConstraintHandler.<>c__DisplayClass57_0 reference)
											{
															goto __obf_state_485_default;
												__obf_state_485_0:
													reference.nodes[bone] = flag;
													return;
												__obf_state_485_1:
													if (reference.nodes.ContainsKey(bone))
													{
														return;
													}
													goto IL_00b7;
												__obf_state_485_4:
													if (!((Transform)(bone)).IsChildOf((Transform)(((UnityEngine.Component)((this))).transform)))
													{
														return;
													}
													if (!flag)
													{
														goto __obf_state_485_1;
													}
													goto IL_00b7;
												__obf_state_485_default:
													if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(null))
													{
														return;
													}
													goto __obf_state_485_3;
												__obf_state_485_3:
													{
														if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(((UnityEngine.Component)((this))).transform))
														{
															return;
														}
														goto __obf_state_485_4;
													}
												IL_00b7:
													goto __obf_state_485_0;


											}
									Cache((Transform)(transform), (((byte)(0))) != 0, ref obj);
								}
								goto IL_0099;
							case 0:
								if (((RigConstraintHandler)(this)).TryGetBone((RigIKChain)(2), out *(Transform*)((UIntPtr)(&transform2))))
								{
									num = 3;
									break;
								}
								goto IL_00a2;
							default:
								if (((RigConstraintHandler)(this)).TryGetBone((RigIKChain)(1), out *(Transform*)((UIntPtr)(&transform))))
								{
									num = 4;
									break;
								}
								goto IL_0099;
							case 1:
								{
									UnityEngine.Pool.PooledObject<List<IRigConstraint>> pooledObject2 = UnityEngine.Pool.CollectionPool<List<IRigConstraint>, IRigConstraint>.Get(out *(List<IRigConstraint>*)((UIntPtr)(&list)));
									try
									{
										switch (0)
										{
										default:
										{
											List<RigLayer>.Enumerator enumerator = ((RigBuilder)(rigBuilder)).layers.GetEnumerator();
											try
											{
												while (true)
												{
													switch (0)
													{
													default:
														if (!enumerator.MoveNext())
														{
															break;
														}
														num = 2;
														while (true)
														{
															object obj2;
															switch (num)
															{
															default:
																current = enumerator.Current;
																if (current != null)
																{
																	num = 1;
																	continue;
																}
																obj2 = null;
																goto IL_0210;
															case 4:
																if (((Transform)(((UnityEngine.Component)(((RigLayer)(current)).rig)).transform)).IsChildOf((Transform)(((UnityEngine.Component)(this)).transform)))
																{
																	num = 0;
																	continue;
																}
																break;
															case 3:
																if (!(UnityEngine.Object)(obj3) == (UnityEngine.Object)(null))
																{
																	num = 4;
																	continue;
																}
																break;
															case 1:
																obj2 = ((RigLayer)(current)).rig;
																goto IL_0210;
															case 0:
																{
																	((UnityEngine.Component)(((RigLayer)(current)).rig)).GetComponentsInChildren((((byte)(1))) != 0, (List<IRigConstraint>)(list));
																	List<IRigConstraint>.Enumerator enumerator2 = list.GetEnumerator();
																	try
																	{
																		while (true)
																		{
																			IL_0429:
																			num = 8;
																			while (true)
																			{
																				switch (num)
																				{
																				case 13:
																					{
																						void Cache(Transform bone, bool flag = false, ref RigConstraintHandler.<>c__DisplayClass57_0 reference)
																								{
																												goto __obf_state_485_default;
																									__obf_state_485_0:
																										reference.nodes[bone] = flag;
																										return;
																									__obf_state_485_1:
																										if (reference.nodes.ContainsKey(bone))
																										{
																											return;
																										}
																										goto IL_00b7;
																									__obf_state_485_4:
																										if (!((Transform)(bone)).IsChildOf((Transform)(((UnityEngine.Component)((this))).transform)))
																										{
																											return;
																										}
																										if (!flag)
																										{
																											goto __obf_state_485_1;
																										}
																										goto IL_00b7;
																									__obf_state_485_default:
																										if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(null))
																										{
																											return;
																										}
																										goto __obf_state_485_3;
																									__obf_state_485_3:
																										{
																											if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(((UnityEngine.Component)((this))).transform))
																											{
																												return;
																											}
																											goto __obf_state_485_4;
																										}
																									IL_00b7:
																										goto __obf_state_485_0;


																								}
																						Cache((Transform)(((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).data)))->hint), (((byte)(1))) != 0, ref obj);
																					}
																					break;
																				case 3:
																					if (num4 < num5)
																					{
																						num = 11;
																						continue;
																					}
																					break;
																				case 8:
																					if (!enumerator2.MoveNext())
																					{
																						goto end_IL_0256;
																					}
																					num = 10;
																					continue;
																				default:
																					current2 = enumerator2.Current;
																					twoBoneIKConstraint = current2 as TwoBoneIKConstraint;
																					if ((object)twoBoneIKConstraint != null)
																					{
																						num = 0;
																						continue;
																					}
																					goto IL_02e2;
																				case 1:
																					bendCorrectionConstraint = current2 as BendCorrectionConstraint;
																					if ((object)bendCorrectionConstraint != null)
																					{
																						num = 4;
																						continue;
																					}
																					break;
																				case 2:
																					{
																						void Cache(Transform bone, bool flag = false, ref RigConstraintHandler.<>c__DisplayClass57_0 reference)
																								{
																												goto __obf_state_485_default;
																									__obf_state_485_0:
																										reference.nodes[bone] = flag;
																										return;
																									__obf_state_485_1:
																										if (reference.nodes.ContainsKey(bone))
																										{
																											return;
																										}
																										goto IL_00b7;
																									__obf_state_485_4:
																										if (!((Transform)(bone)).IsChildOf((Transform)(((UnityEngine.Component)((this))).transform)))
																										{
																											return;
																										}
																										if (!flag)
																										{
																											goto __obf_state_485_1;
																										}
																										goto IL_00b7;
																									__obf_state_485_default:
																										if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(null))
																										{
																											return;
																										}
																										goto __obf_state_485_3;
																									__obf_state_485_3:
																										{
																											if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(((UnityEngine.Component)((this))).transform))
																											{
																												return;
																											}
																											goto __obf_state_485_4;
																										}
																									IL_00b7:
																										goto __obf_state_485_0;


																								}
																						Cache((Transform)(((BendCorrectionConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<BendCorrectionConstraintJob, BendCorrectionConstraintData, BendCorrectionConstraintJobBinder<BendCorrectionConstraintData>>)(bendCorrectionConstraint)).data)))->sourceObject), (((byte)(0))) != 0, ref obj);
																					}
																					bendCorrectionTargetArray = ((BendCorrectionConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<BendCorrectionConstraintJob, BendCorrectionConstraintData, BendCorrectionConstraintJobBinder<BendCorrectionConstraintData>>)(bendCorrectionConstraint)).data)))->targets;
																					num3 = Mathf.Min((((BendCorrectionTargetArray*)((nint)(&bendCorrectionTargetArray)))->Count), (8));
																					num2 = 0;
																					goto IL_0367;
																				case 7:
																					if ((UnityEngine.Object)(twistCorrection) != (UnityEngine.Object)(null))
																					{
																						num = 6;
																						continue;
																					}
																					goto IL_02ee;
																				case 11:
																					{
																						void Cache(Transform bone, bool flag = false, ref RigConstraintHandler.<>c__DisplayClass57_0 reference)
																								{
																												goto __obf_state_485_default;
																									__obf_state_485_0:
																										reference.nodes[bone] = flag;
																										return;
																									__obf_state_485_1:
																										if (reference.nodes.ContainsKey(bone))
																										{
																											return;
																										}
																										goto IL_00b7;
																									__obf_state_485_4:
																										if (!((Transform)(bone)).IsChildOf((Transform)(((UnityEngine.Component)((this))).transform)))
																										{
																											return;
																										}
																										if (!flag)
																										{
																											goto __obf_state_485_1;
																										}
																										goto IL_00b7;
																									__obf_state_485_default:
																										if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(null))
																										{
																											return;
																										}
																										goto __obf_state_485_3;
																									__obf_state_485_3:
																										{
																											if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(((UnityEngine.Component)((this))).transform))
																											{
																												return;
																											}
																											goto __obf_state_485_4;
																										}
																									IL_00b7:
																										goto __obf_state_485_0;


																								}
																						Cache((Transform)(((WeightedTransformArray*)((nint)(&weightedTransformArray)))->GetTransform((num4))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ref obj);
																					}
																					num4 = ExprUtility.Add((num4), (1));
																					goto IL_031f;
																				case 6:
																					{
																						void Cache(Transform bone, bool flag = false, ref RigConstraintHandler.<>c__DisplayClass57_0 reference)
																								{
																												goto __obf_state_485_default;
																									__obf_state_485_0:
																										reference.nodes[bone] = flag;
																										return;
																									__obf_state_485_1:
																										if (reference.nodes.ContainsKey(bone))
																										{
																											return;
																										}
																										goto IL_00b7;
																									__obf_state_485_4:
																										if (!((Transform)(bone)).IsChildOf((Transform)(((UnityEngine.Component)((this))).transform)))
																										{
																											return;
																										}
																										if (!flag)
																										{
																											goto __obf_state_485_1;
																										}
																										goto IL_00b7;
																									__obf_state_485_default:
																										if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(null))
																										{
																											return;
																										}
																										goto __obf_state_485_3;
																									__obf_state_485_3:
																										{
																											if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(((UnityEngine.Component)((this))).transform))
																											{
																												return;
																											}
																											goto __obf_state_485_4;
																										}
																									IL_00b7:
																										goto __obf_state_485_0;


																								}
																						Cache((Transform)(((TwistCorrectionData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwistCorrectionJob, TwistCorrectionData, TwistCorrectionJobBinder<TwistCorrectionData>>)(twistCorrection)).data)))->sourceObject), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ref obj);
																					}
																					weightedTransformArray = ((TwistCorrectionData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwistCorrectionJob, TwistCorrectionData, TwistCorrectionJobBinder<TwistCorrectionData>>)(twistCorrection)).data)))->twistNodes;
																					num5 = Mathf.Min((((WeightedTransformArray*)((nint)(&weightedTransformArray)))->Count), (WeightedTransformArray.k_MaxLength));
																					num4 = 0;
																					goto IL_031f;
																				case 0:
																					if ((UnityEngine.Object)(twoBoneIKConstraint) != (UnityEngine.Object)(null))
																					{
																						num = 13;
																						continue;
																					}
																					goto IL_02e2;
																				case 12:
																				{
																					BendCorrectionTarget bendCorrectionTarget = (*(BendCorrectionTargetArray*)((nint)(&bendCorrectionTargetArray)))[(num2)];
																					{
																						void Cache(Transform bone, bool flag = false, ref RigConstraintHandler.<>c__DisplayClass57_0 reference)
																								{
																												goto __obf_state_485_default;
																									__obf_state_485_0:
																										reference.nodes[bone] = flag;
																										return;
																									__obf_state_485_1:
																										if (reference.nodes.ContainsKey(bone))
																										{
																											return;
																										}
																										goto IL_00b7;
																									__obf_state_485_4:
																										if (!((Transform)(bone)).IsChildOf((Transform)(((UnityEngine.Component)((this))).transform)))
																										{
																											return;
																										}
																										if (!flag)
																										{
																											goto __obf_state_485_1;
																										}
																										goto IL_00b7;
																									__obf_state_485_default:
																										if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(null))
																										{
																											return;
																										}
																										goto __obf_state_485_3;
																									__obf_state_485_3:
																										{
																											if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(((UnityEngine.Component)((this))).transform))
																											{
																												return;
																											}
																											goto __obf_state_485_4;
																										}
																									IL_00b7:
																										goto __obf_state_485_0;


																								}
																						Cache((Transform)(((BendCorrectionTarget*)((nint)(&bendCorrectionTarget)))->transform), (((byte)(1))) != 0, ref obj);
																					}
																					num2 += 1;
																					goto IL_0367;
																				}
																				case 9:
																					if (num2 < num3)
																					{
																						num = 12;
																						continue;
																					}
																					break;
																				case 5:
																					twistCorrection = current2 as TwistCorrection;
																					if ((object)twistCorrection != null)
																					{
																						num = 7;
																						continue;
																					}
																					goto IL_02ee;
																				case 4:
																					{
																						if ((UnityEngine.Object)(bendCorrectionConstraint) != (UnityEngine.Object)(null))
																						{
																							num = 2;
																							continue;
																						}
																						break;
																					}
																					IL_02e2:
																					num = 5;
																					continue;
																					IL_031f:
																					num = 3;
																					continue;
																					IL_02ee:
																					num = 1;
																					continue;
																					IL_0367:
																					num = 9;
																					continue;
																				}
																				goto IL_0429;
																				continue;
																				end_IL_0256:
																				break;
																			}
																			break;
																		}
																	}
																	finally
																	{
																		switch (0)
																		{
																		default:
																			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																			break;
																		}
																	}
																	break;
																}
																IL_0210:
																obj3 = obj2;
																num = 3;
																continue;
															}
															break;
														}
														continue;
													}
													break;
												}
											}
											finally
											{
												switch (0)
												{
												default:
													((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											switch (0)
											{
											default:
											{
												_poolPose = new TargetState[obj.nodes.Count];
												int num6 = ExprUtility.Multiply((-1691519837), (0));
												Dictionary<Transform, bool>.Enumerator enumerator3 = obj.nodes.GetEnumerator();
												try
												{
													while (true)
													{
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 1:
																if (enumerator3.MoveNext())
																{
																	num = 0;
																	continue;
																}
																return;
															}
															break;
														}
														KeyValuePair<Transform, bool> current3 = enumerator3.Current;
														TargetState[] poolPose = _poolPose;
														int num7 = num6;
														num6 = num7 + (1);
														poolPose[num7] = new TargetState(current3.Key, current3.Value);
													}
												}
												finally
												{
													switch (0)
													{
													default:
														((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
											}
											}
										}
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								IL_00a2:
								num = 1;
								break;
								IL_0099:
								num = 0;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public unsafe void RestoreHandBindRotationsForPool()
		{
			TargetState[] poolPose = default;
			int num2 = default;
						goto __obf_state_427_default;
			__obf_state_427_10:
				{
					TargetState targetState = poolPose[num2];
					((RigConstraintHandler.TargetState*)((nint)(&targetState)))->Restore((Transform)(((UnityEngine.Component)(this)).transform));
					num2 += 1;
					goto IL_0188;
				}
			__obf_state_427_6:
				if (!((Behaviour)(this)).enabled)
				{
					goto IL_00d9;
				}
				goto IL_0119;
			__obf_state_427_5:
				enableCollisionIK = _defaultCollisionIK;
				((RigConstraintHandler)(this)).SetRigConstraintEnabled((((byte)(1))) != 0);
				poolPose = _poolPose;
				num2 = 0;
				goto IL_0188;
			__obf_state_427_3:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_427_0;
			__obf_state_427_0:
				_restoredForPool = (byte)(1) != 0;
				this.m_BeforeManualEvaluate = null;
				if ((UnityEngine.Object)(rigBuilder) != (UnityEngine.Object)(null))
				{
					goto __obf_state_427_9;
				}
				goto IL_00fa;
			__obf_state_427_12:
				_manualEvaluation = (byte)(0) != 0;
				if (resetOnDisable)
				{
					goto __obf_state_427_6;
				}
				goto IL_00d9;
			__obf_state_427_7:
				if (num2 < poolPose.Length)
				{
					goto __obf_state_427_10;
				}
				return;
			__obf_state_427_2:
				if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeSelf)
				{
					return;
				}
				goto __obf_state_427_3;
			__obf_state_427_9:
				((RigBuilder)(rigBuilder)).SetManualEvaluation((((byte)(0))) != 0);
				goto IL_00fa;
			__obf_state_427_8:
				((RigConstraintHandler)(this)).ResetFullBodyIK();
				goto IL_0119;
			__obf_state_427_default:
				if (_poolPose == null)
				{
					return;
				}
				goto __obf_state_427_1;
			__obf_state_427_4:
				if (((Behaviour)(this)).enabled)
				{
					return;
				}
				goto IL_00ce;
			__obf_state_427_1:
				{
					if (_restoredForPool)
					{
						goto __obf_state_427_4;
					}
					goto IL_00ce;
				}
			IL_0188:
				goto __obf_state_427_7;
			IL_00ce:
				goto __obf_state_427_2;
			IL_00d9:
				goto __obf_state_427_8;
			IL_0119:
				goto __obf_state_427_5;
			IL_00fa:
				goto __obf_state_427_12;


		}

		private void ResetFullBodyIK()
		{
			((RigConstraintHandler)(this)).SetChainWeightInternal((RigIKChain)(ExprUtility.Multiply((-1691519837), (0))), (1913848805));
			((RigConstraintHandler)(this)).SetChainWeightInternal((RigIKChain)(1), (1913848805));
			((RigConstraintHandler)(this)).SetChainWeightInternal((RigIKChain)(2), (1913848805));
			((RigConstraintHandler)(this)).SetChainWeightInternal((RigIKChain)(3), (1913848805));
			((RigConstraintHandler)(this)).SetChainWeightInternal((RigIKChain)(ExprUtility.Add((2018297415), (-2018297411))), (1913848805));
			((RigConstraintHandler)(this)).SetIKWeightInternal((1913848805));
			((RigConstraintHandler)(this)).RestoreTargetDefaults();
		}

		public void CleanupFullBodyIK()
		{
			((RigConstraintHandler)(this)).ExitManualEvaluation();
			((RigConstraintHandler)(this)).ResetFullBodyIK();
		}

		public void SetRigConstraintEnabled(bool state)
		{
			int num = 7;
			IRigCollisionIKProvider rigCollisionIKProvider = default;
			IRigCollisionIKProvider rigCollisionIKProvider2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((IRigCollisionIKProvider)(rigCollisionIKProvider)).OnCollisionIKToggleChanged(((((RigConstraintHandler)(this)).IsCollisionIKEnabled ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 5:
				{
					this.m_BeforeManualEvaluate = null;
					IRigCollisionIKProvider collisionProvider2 = _collisionProvider;
					if (collisionProvider2 == null)
					{
						rigCollisionIKProvider2 = collisionProvider2;
						num = 2;
					}
					else
					{
						rigCollisionIKProvider2 = collisionProvider2;
						num = 0;
					}
					break;
				}
				default:
					if (!_initialized)
					{
						num = 1;
						break;
					}
					goto IL_004d;
				case 8:
				{
					((RigConstraintHandler)(this)).RestoreRigLayerDefaults();
					IRigCollisionIKProvider collisionProvider = _collisionProvider;
					if (collisionProvider == null)
					{
						rigCollisionIKProvider = collisionProvider;
						num = 3;
					}
					else
					{
						rigCollisionIKProvider = collisionProvider;
						num = 6;
					}
					break;
				}
				case 0:
					((IRigCollisionIKProvider)(rigCollisionIKProvider2)).OnCollisionIKToggleChanged((((byte)(0))) != 0);
					goto case 2;
				case 2:
					num = 4;
					break;
				case 1:
					((RigConstraintHandler)(this)).Initialize();
					goto IL_004d;
				case 9:
					_rigConstraintEnabled = state;
					num = ((!state) ? 5 : 8);
					break;
				case 3:
					return;
				case 4:
					{
						((RigConstraintHandler)(this)).CleanupFullBodyIK();
						((RigConstraintHandler)(this)).DisableAllRigLayers();
						return;
					}
					IL_004d:
					num = 9;
					break;
				}
			}
		}

		public void SetCollisionIKEnabled(bool enabled)
		{
			int num = 0;
			IRigCollisionIKProvider rigCollisionIKProvider = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				default:
					if (enableCollisionIK != enabled)
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					enableCollisionIK = enabled;
					IRigCollisionIKProvider collisionProvider = _collisionProvider;
					if (collisionProvider == null)
					{
						rigCollisionIKProvider = collisionProvider;
						num = 2;
					}
					else
					{
						rigCollisionIKProvider = collisionProvider;
						num = 3;
					}
					break;
				}
				case 3:
					((IRigCollisionIKProvider)(rigCollisionIKProvider)).OnCollisionIKToggleChanged(((((RigConstraintHandler)(this)).IsCollisionIKEnabled ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		private bool SetRigLayerActive(Rig rig, bool active)
		{
			int num = 6;
			int num2 = default;
			RigLayer rigLayer = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num2 += 1;
					goto IL_00e8;
				case 8:
					rigLayer = ((RigBuilder)(rigBuilder)).layers[num2];
					if (rigLayer != null)
					{
						num = 1;
						break;
					}
					goto IL_0160;
				case 1:
					if (!(UnityEngine.Object)(((RigLayer)(rigLayer)).rig) != (UnityEngine.Object)(rig))
					{
						num = 3;
						break;
					}
					goto IL_0160;
				case 2:
					num = ((num2 >= ((RigBuilder)(rigBuilder)).layers.Count) ? 5 : 8);
					break;
				case 0:
					if (!(UnityEngine.Object)(rig) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0049;
				case 7:
					num2 = 0;
					goto IL_00e8;
				case 3:
					((RigLayer)(rigLayer)).active = ((active ? ((byte)1) : ((byte)0))) != 0;
					return (byte)(1) != 0;
				default:
					if (!(UnityEngine.Object)(rigBuilder) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0049;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_0049:
					num = 9;
					break;
					IL_0160:
					num = 4;
					break;
					IL_00e8:
					num = 2;
					break;
				}
			}
		}

		private bool IsRigLayerActive(Rig rig)
		{
			int num = 0;
			RigLayer rigLayer = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					if ((UnityEngine.Object)(rig) == (UnityEngine.Object)(null))
					{
						goto IL_0109;
					}
					num = 6;
					break;
				case 7:
					rigLayer = ((RigBuilder)(rigBuilder)).layers[num2];
					if (rigLayer != null)
					{
						num = 1;
						break;
					}
					goto IL_00a8;
				case 8:
					num2 += 1;
					goto IL_0114;
				case 2:
					num = ((num2 >= ((RigBuilder)(rigBuilder)).layers.Count) ? 9 : 7);
					break;
				case 6:
					num2 = 0;
					goto IL_0114;
				default:
					if (!(UnityEngine.Object)(rigBuilder) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0109;
				case 3:
					return ((RigLayer)(rigLayer)).active;
				case 1:
					if ((UnityEngine.Object)(((RigLayer)(rigLayer)).rig) == (UnityEngine.Object)(rig))
					{
						num = 3;
						break;
					}
					goto IL_00a8;
				case 9:
					{
						return (byte)(0) != 0;
					}
					IL_00a8:
					num = 8;
					break;
					IL_0109:
					num = 4;
					break;
					IL_0114:
					num = 2;
					break;
				}
			}
		}

		public bool EnsureSceneIK()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!(UnityEngine.Object)(rigBuilder) != (UnityEngine.Object)(null)) ? 4 : 0);
					break;
				case 0:
					return ((RigBuilder)(rigBuilder)).BuildSceneIK();
				default:
					if ((UnityEngine.Object)(rigBuilder) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0050;
				case 1:
					rigBuilder = ((UnityEngine.Component)(this)).GetComponent<RigBuilder>();
					goto IL_0050;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0050:
					num = 2;
					break;
				}
			}
		}

		public bool SetManualEvaluation(bool manual)
		{
			int num = (manual ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = (((RigConstraintHandler)(this)).IsCurrentManualGraph() ? 7 : 3);
					break;
				case 0:
					if (_rigConstraintEnabled)
					{
						num = 6;
						break;
					}
					goto IL_0078;
				case 5:
					if (!((RigBuilder)(rigBuilder)).isBuilt)
					{
						goto IL_0078;
					}
					num = 2;
					break;
				default:
					((RigConstraintHandler)(this)).ExitManualEvaluation();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					if (!(UnityEngine.Object)(rigBuilder) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0078;
				case 3:
					{
						((RigConstraintHandler)(this)).ExitManualEvaluation();
						_manualEvaluation = ((RigBuilder)(rigBuilder)).SetManualEvaluation((((byte)(1))) != 0);
						return _manualEvaluation;
					}
					IL_0078:
					num = 1;
					break;
				}
			}
		}

		public bool ManualEvaluate(float deltaTime)
		{
			int num = 7;
			Action<RigConstraintHandler> action2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (_rigConstraintEnabled ? 5 : 1);
					break;
				case 4:
					action2(this);
					goto case 2;
				case 2:
					num = 6;
					break;
				case 5:
					num = (((RigConstraintHandler)(this)).IsCurrentManualGraph() ? 3 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					((RigConstraintHandler)(this)).ExitManualEvaluation();
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
				{
					Action<RigConstraintHandler> action = this.m_BeforeManualEvaluate;
					if (action == null)
					{
						action2 = action;
						num = 2;
					}
					else
					{
						action2 = action;
						num = 4;
					}
					break;
				}
				case 6:
					((RigBuilder)(rigBuilder)).Evaluate((Mathf.Max((1913848805), (deltaTime))));
					return (byte)(1) != 0;
				}
			}
		}

		internal void RegisterCollisionIKProvider(IRigCollisionIKProvider provider)
		{
			_collisionProvider = provider;
		}

		internal void UnregisterCollisionIKProvider(IRigCollisionIKProvider provider)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_collisionProvider == provider)
					{
						break;
					}
					return;
				case 0:
					_collisionProvider = null;
					return;
				}
				num = 0;
			}
		}

		internal unsafe float GetLimbEffectivePositionWeight(RigIKChain chain)
		{
			int num = 0;
			TwoBoneIKConstraint twoBoneIKConstraint = default;
			while (true)
			{
				switch (num)
				{
				default:
					twoBoneIKConstraint = ((RigConstraintHandler)(this)).GetLimb((RigIKChain)((int)chain));
					if (!(UnityEngine.Object)(twoBoneIKConstraint) != (UnityEngine.Object)(null))
					{
						return 1913848805;
					}
					break;
				case 1:
					return ExprUtility.Multiply((((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).weight), (((TwoBoneIKConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(twoBoneIKConstraint)).data)))->targetPositionWeight));
				}
				num = 1;
			}
		}

		private TwoBoneIKConstraint GetLimb(RigIKChain chain)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					return leftHand;
				case 0:
					return leftFoot;
				case 2:
					return rightHand;
				case 1:
					return rightFoot;
				}
				switch (chain - (1))
				{
				case RigIKChain.LeftFoot:
					num = 1;
					break;
				case RigIKChain.RightHand:
					num = 0;
					break;
				case RigIKChain.Pelvis:
					num = 4;
					break;
				case RigIKChain.LeftHand:
					num = 2;
					break;
				default:
					return null;
				}
			}
		}

		private Rig FindFullBodyRig()
		{
			int num = 1;
			Rig[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					array = ((UnityEngine.Component)(this)).GetComponentsInChildren<Rig>((((byte)(1))) != 0);
					num2 = 0;
					goto IL_0063;
				case 3:
					return array[num2];
				case 4:
					if (num2 < array.Length)
					{
						num = 2;
						break;
					}
					return null;
				case 2:
					num = ((((UnityEngine.Object)(array[num2])).name == "Rig_BodyIK") ? 3 : 0);
					break;
				case 0:
					{
						num2 += 1;
						goto IL_0063;
					}
					IL_0063:
					num = 4;
					break;
				}
			}
		}

		private void CacheRigLayerDefaults()
		{
			RigLayer rigLayer = default;
			int num2 = default;
						goto __obf_state_428_default;
			__obf_state_428_4:
				rigLayer = ((RigBuilder)(rigBuilder)).layers[num2];
				if (rigLayer != null)
				{
					goto __obf_state_428_5;
				}
				goto IL_0063;
			__obf_state_428_5:
				if ((UnityEngine.Object)(((RigLayer)(rigLayer)).rig) != (UnityEngine.Object)(null))
				{
					goto __obf_state_428_6;
				}
				goto IL_0063;
			__obf_state_428_6:
				_rigLayerDefaults.Add(new LayerState(rigLayer));
				goto IL_0063;
			__obf_state_428_0:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00de;
			__obf_state_428_1:
				if (num2 < ((RigBuilder)(rigBuilder)).layers.Count)
				{
					goto __obf_state_428_4;
				}
				return;
			__obf_state_428_2:
				num2 = 0;
				goto IL_00de;
			__obf_state_428_default:
				{
					_rigLayerDefaults.Clear();
					if ((UnityEngine.Object)(rigBuilder) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto __obf_state_428_2;
				}
			IL_0063:
				goto __obf_state_428_0;
			IL_00de:
				goto __obf_state_428_1;


		}

		private unsafe void DisableAllRigLayers()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= _rigLayerDefaults.Count)
					{
						return;
					}
					num = 1;
					continue;
				default:
					num2 = 0;
					break;
				case 1:
				{
					LayerState layerState = _rigLayerDefaults[num2];
					((RigConstraintHandler.LayerState*)((nint)(&layerState)))->SetActive((((byte)(0))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 2;
			}
		}

		private unsafe void RestoreRigLayerDefaults()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= _rigLayerDefaults.Count)
					{
						return;
					}
					num = 2;
					continue;
				default:
					num2 = 0;
					break;
				case 2:
				{
					LayerState layerState = _rigLayerDefaults[num2];
					((RigConstraintHandler.LayerState*)((nint)(&layerState)))->Restore();
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				}
				num = 1;
			}
		}

		private bool IsIKApplicable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((RigConstraintHandler)(this)).Initialize();
				case 1:
					return (byte)(0) != 0;
				}
				num = (_rigConstraintEnabled ? 2 : 1);
			}
		}

		private void SetIKWeightInternal(float weight)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(fullBodyRig) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Rig)(fullBodyRig)).weight = (Mathf.Clamp01((weight)));
					((RigConstraintHandler)(this)).SetRigLayerActive((Rig)(fullBodyRig), (((((Rig)(fullBodyRig)).weight > 1913848805) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private bool SetChainWeightInternal(RigIKChain chain, float weight)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((UnityEngine.Object)(pelvis) == (UnityEngine.Object)(null) ? 3 : 1);
					break;
				default:
					weight = Mathf.Clamp01((weight));
					num = ((chain == RigIKChain.Pelvis) ? 2 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					((RigConstraint<MultiParentConstraintJob, MultiParentConstraintData, MultiParentConstraintJobBinder<MultiParentConstraintData>>)(pelvis)).weight = (weight);
					return (byte)(1) != 0;
				case 0:
					return ((RigConstraintHandler)(this)).SetLimbWeightsInternal((RigIKChain)((int)chain), (weight), (weight), (weight));
				}
			}
		}

		private void CacheTargetDefaults()
		{
			_targetDefaults.Clear();
			((RigConstraintHandler)(this)).CacheTargetDefault((RigIKChain)(0));
			((RigConstraintHandler)(this)).CacheTargetDefault((RigIKChain)(1));
			((RigConstraintHandler)(this)).CacheTargetDefault((RigIKChain)(2));
			((RigConstraintHandler)(this)).CacheTargetDefault((RigIKChain)(3));
			((RigConstraintHandler)(this)).CacheTargetDefault((RigIKChain)(4));
		}

		private unsafe void CacheTargetDefault(RigIKChain chain)
		{
			int num = 0;
			Transform target = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_targetDefaults.Add(new TargetState(target, (byte)(1) != 0));
					return;
				}
				if (((RigConstraintHandler)(this)).TryGetTarget((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&target))))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void RestoreTargetDefaults()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					TargetState targetState = _targetDefaults[num2];
					((RigConstraintHandler.TargetState*)((nint)(&targetState)))->Restore((Transform)(((UnityEngine.Component)(this)).transform));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				default:
					num2 = 0;
					break;
				case 2:
					if (num2 < _targetDefaults.Count)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		private bool IsCurrentManualGraph()
		{
						goto __obf_state_429_default;
			__obf_state_429_0:
				if ((UnityEngine.Object)(rigBuilder) != (UnityEngine.Object)(null))
				{
					goto __obf_state_429_2;
				}
				goto IL_0044;
			__obf_state_429_2:
				return ((RigBuilder)(rigBuilder)).isManualEvaluation;
			__obf_state_429_default:
				if (_manualEvaluation)
				{
					goto __obf_state_429_0;
				}
				goto IL_0044;
			__obf_state_429_3:
				{
					return (byte)(0) != 0;
				}
			IL_0044:
				goto __obf_state_429_3;


		}

		private void ExitManualEvaluation()
		{
						goto __obf_state_430_default;
			__obf_state_430_1:
				((RigBuilder)(rigBuilder)).SetManualEvaluation((((byte)(0))) != 0);
				goto IL_0044;
			__obf_state_430_default:
				if (_manualEvaluation)
				{
					goto __obf_state_430_2;
				}
				goto IL_0044;
			__obf_state_430_2:
				if ((UnityEngine.Object)(rigBuilder) != (UnityEngine.Object)(null))
				{
					goto __obf_state_430_1;
				}
				goto IL_0044;
			__obf_state_430_0:
				{
					_manualEvaluation = (byte)(0) != 0;
					return;
				}
			IL_0044:
				goto __obf_state_430_0;


		}

		private bool HasRigLayer(Rig rig)
		{
			int num = 4;
			int num2 = default;
			object obj = default;
			RigLayer rigLayer2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 11:
					return (byte)(1) != 0;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009a;
				case 10:
					obj2 = null;
					goto IL_017d;
				case 8:
					num = ((UnityEngine.Object)(obj) == (UnityEngine.Object)(rig) ? 11 : 3);
					break;
				case 3:
					num2 += 1;
					goto IL_009a;
				case 2:
					obj2 = ((RigLayer)(rigLayer2)).rig;
					goto IL_017d;
				case 1:
					return (byte)(0) != 0;
				case 7:
					num = ((num2 < ((RigBuilder)(rigBuilder)).layers.Count) ? 9 : 0);
					break;
				case 9:
				{
					RigLayer rigLayer = ((RigBuilder)(rigBuilder)).layers[num2];
					if (rigLayer == null)
					{
						rigLayer2 = rigLayer;
						num = 10;
					}
					else
					{
						rigLayer2 = rigLayer;
						num = 2;
					}
					break;
				}
				case 5:
					if (!(UnityEngine.Object)(rig) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00f7;
				default:
					if (!(UnityEngine.Object)(rigBuilder) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00f7;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_00f7:
					num = 1;
					break;
					IL_009a:
					num = 7;
					break;
					IL_017d:
					obj = obj2;
					num = 8;
					break;
				}
			}
		}

		private unsafe static bool IsValid(MultiParentConstraint constraint)
		{
			int num = 3;
			int num2 = default;
			WeightedTransformArray weightedTransformArray = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0046;
				default:
					if (!(UnityEngine.Object)(constraint) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_003e;
				case 2:
					num = ((UnityEngine.Object)(((WeightedTransformArray*)((nint)(&weightedTransformArray)))->GetTransform((num2))) == (UnityEngine.Object)(null) ? 8 : 9);
					break;
				case 6:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 0:
					num = ((num2 < ((WeightedTransformArray*)((nint)(&weightedTransformArray)))->Count) ? 2 : 4);
					break;
				case 7:
					weightedTransformArray = ((MultiParentConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<MultiParentConstraintJob, MultiParentConstraintData, MultiParentConstraintJobBinder<MultiParentConstraintData>>)(constraint)).data)))->sourceObjects;
					if (((WeightedTransformArray*)((nint)(&weightedTransformArray)))->Count >= (1))
					{
						num = 1;
						break;
					}
					goto IL_004e;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0046;
				case 10:
					return (byte)(0) != 0;
				case 11:
					if (!(UnityEngine.Object)(((MultiParentConstraintData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((RigConstraint<MultiParentConstraintJob, MultiParentConstraintData, MultiParentConstraintJobBinder<MultiParentConstraintData>>)(constraint)).data)))->constrainedObject) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_003e;
				case 1:
					if (((WeightedTransformArray*)((nint)(&weightedTransformArray)))->Count <= WeightedTransformArray.k_MaxLength)
					{
						num = 5;
						break;
					}
					goto IL_004e;
				case 4:
					{
						return (byte)(1) != 0;
					}
					IL_003e:
					num = 6;
					break;
					IL_004e:
					num = 10;
					break;
					IL_0046:
					num = 0;
					break;
				}
			}
		}

		private static bool IsValid(TwoBoneIKConstraint constraint)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>)(constraint)).IsValid();
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!(UnityEngine.Object)(constraint) != (UnityEngine.Object)(null)) ? 1 : 0);
			}
		}

		private static bool Fail(string message, out string error)
		{
			error = message;
			return (byte)(0) != 0;
		}
	}
}
