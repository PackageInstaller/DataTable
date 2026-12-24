namespace VGame.Mono.MagCloth
{
	[DisallowMultipleComponent]
	public class MagColliderHandler : MonoBehaviour
	{
		private const float BoundsChangeThresholdSqr = 0.0004f;

		private const float FakeHiddenZ = -10000f;

		public bool autoRegisterToNearbyActors = (byte)(1) != 0;

		public bool isStaticCollider;

		[Range(0.05f, 2f)]
		public float detectPadding = -1446002369;

		public EClothCategoryMask defaultAffectMask = (EClothCategoryMask)(63);

		[SerializeField]
		private ColliderSlotInfo[] colliderSlots = Array.Empty<ColliderSlotInfo>();

		[NonSerialized]
		private Bounds _cachedWorldBounds;

		[NonSerialized]
		private bool _boundsCached;

		[NonSerialized]
		private bool _registeredInRouter;

		[NonSerialized]
		private bool _runtimeFallbackChecked;

		[NonSerialized]
		private bool _subscribedFakeActive;

		[NonSerialized]
		private Transform _attachedActorRoot;

		public int ColliderCount
		{
			get
			{
				int num = 0;
				ColliderSlotInfo[] array = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 0;
					case 2:
						return array.Length;
					}
					ColliderSlotInfo[] array2 = colliderSlots;
					if (array2 == null)
					{
						array = array2;
						num = 1;
					}
					else
					{
						array = array2;
						num = 2;
					}
				}
			}
		}

		internal Transform AttachedActorRoot => _attachedActorRoot;

		public IReadOnlyList<ColliderSlotInfo> ColliderSlots
		{
			get
			{
				int num = 3;
				ColliderSlotInfo[] result = default;
				while (true)
				{
					ColliderSlotInfo[] array;
					switch (num)
					{
					default:
						if (Application.isPlaying)
						{
							num = 0;
							break;
						}
						goto IL_002a;
					case 1:
						array = colliderSlots;
						if (array == null)
						{
							result = array;
							num = 4;
							break;
						}
						goto IL_0072;
					case 4:
						array = Array.Empty<ColliderSlotInfo>();
						goto IL_0072;
					case 0:
						((MagColliderHandler)(this)).EnsureRuntimeFallbackIfEmpty();
						goto IL_002a;
					case 2:
						{
							return result;
						}
						IL_002a:
						num = 1;
						break;
						IL_0072:
						result = array;
						num = 2;
						break;
					}
				}
			}
		}

		public Bounds CachedWorldBounds
		{
			get
			{
								goto __obf_state_450_default;
				__obf_state_450_2:
					((MagColliderHandler)(this)).RefreshWorldBoundsIfNeeded();
					goto IL_0030;
				__obf_state_450_default:
					if (!_boundsCached)
					{
						goto __obf_state_450_2;
					}
					goto IL_0030;
				__obf_state_450_1:
					{
						return _cachedWorldBounds;
					}
				IL_0030:
					goto __obf_state_450_1;


			}
		}

		private void Awake()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((MagColliderHandler)(this)).EnsureRuntimeFallbackIfEmpty();
					return;
				}
				if (Application.isPlaying)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnEnable()
		{
			int num = 0;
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
				case 1:
					((MagColliderHandler)(this)).EnsureRuntimeFallbackIfEmpty();
					((MagColliderHandler)(this)).RefreshAttachedActorRoot();
					((MagColliderHandler)(this)).UpdateFakeActiveSubscription((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					_boundsCached = (byte)(0) != 0;
					((MagColliderHandler)(this)).SyncRouterRegistration((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void OnDisable()
		{
						goto __obf_state_451_default;
			__obf_state_451_2:
				((MagColliderHandler)(this)).UpdateFakeActiveSubscription((((byte)(0))) != 0);
				_attachedActorRoot = null;
				if (_registeredInRouter)
				{
					goto __obf_state_451_1;
				}
				return;
			__obf_state_451_default:
				if (Application.isPlaying)
				{
					goto __obf_state_451_2;
				}
				return;
			__obf_state_451_1:
				_registeredInRouter = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				MagClothColliderRouter.UnregisterCollider((MagColliderHandler)(this));
				return;


		}

		private void OnTransformParentChanged()
		{
						goto __obf_state_452_default;
			__obf_state_452_1:
				if (!((Behaviour)(this)).isActiveAndEnabled)
				{
					return;
				}
				goto __obf_state_452_2;
			__obf_state_452_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_452_1;
			__obf_state_452_2:
				((MagColliderHandler)(this)).RefreshAttachedActorRoot();
				((MagColliderHandler)(this)).InvalidateBoundsCache();
				return;


		}

		public void SetColliderSlots(ColliderSlotInfo[] slots)
		{
			int num = 4;
			MagColliderHandler magColliderHandler2 = default;
			ColliderSlotInfo[] array2 = default;
			while (true)
			{
				MagColliderHandler magColliderHandler;
				ColliderSlotInfo[] array;
				switch (num)
				{
				case 1:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						num = 2;
						break;
					}
					goto IL_0086;
				case 3:
					magColliderHandler2.colliderSlots = array2;
					_runtimeFallbackChecked = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (Application.isPlaying)
					{
						num = 1;
						break;
					}
					goto IL_0086;
				case 0:
					magColliderHandler = magColliderHandler2;
					array = Array.Empty<ColliderSlotInfo>();
					goto IL_00bd;
				default:
					magColliderHandler = this;
					array = slots;
					if (array == null)
					{
						array2 = array;
						magColliderHandler2 = magColliderHandler;
						num = 0;
						break;
					}
					goto IL_00bd;
				case 2:
					((MagColliderHandler)(this)).UpdateFakeActiveSubscription((((byte)(1))) != 0);
					goto IL_0086;
				case 5:
					{
						((MagColliderHandler)(this)).InvalidateBoundsCache();
						return;
					}
					IL_00bd:
					array2 = array;
					magColliderHandler2 = magColliderHandler;
					num = 3;
					break;
					IL_0086:
					num = 5;
					break;
				}
			}
		}

		public void SetSlotAffectMask(int index, EClothCategoryMask affectMask)
		{
						goto __obf_state_453_default;
			__obf_state_453_default:
				if (colliderSlots == null)
				{
					return;
				}
				goto __obf_state_453_0;
			__obf_state_453_2:
				if (index >= colliderSlots.Length)
				{
					return;
				}
				goto __obf_state_453_1;
			__obf_state_453_0:
				if (index < 0)
				{
					return;
				}
				goto __obf_state_453_2;
			__obf_state_453_1:
				colliderSlots[index].affectMask = affectMask;
				return;


		}

		public void SetCollidersEnabled(bool state)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009d;
				case 3:
					if ((UnityEngine.Object)(colliderSlots[num2].collider) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_00d1;
				case 6:
					((Behaviour)(colliderSlots[num2].collider)).enabled = ((state ? ((byte)1) : ((byte)0))) != 0;
					goto IL_00d1;
				case 0:
					num = ((num2 < colliderSlots.Length) ? 3 : 2);
					continue;
				case 4:
					num2 = 0;
					goto IL_009d;
				case 2:
					{
						((MagColliderHandler)(this)).InvalidateBoundsCache();
						return;
					}
					IL_009d:
					num = 0;
					continue;
					IL_00d1:
					num = 1;
					continue;
				}
				((MagColliderHandler)(this)).EnsureRuntimeFallbackIfEmpty();
				if (colliderSlots == null)
				{
					return;
				}
				num = 4;
			}
		}

		public void RefreshColliderParameters()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 >= colliderSlots.Length) ? 4 : 2);
					continue;
				case 2:
					if ((UnityEngine.Object)(colliderSlots[num2].collider) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0065;
				case 3:
					num2 += 1;
					goto IL_006d;
				case 6:
					num2 = 0;
					goto IL_006d;
				case 5:
					((ColliderComponent)(colliderSlots[num2].collider)).UpdateParameters();
					goto IL_0065;
				case 4:
					{
						((MagColliderHandler)(this)).InvalidateBoundsCache();
						return;
					}
					IL_006d:
					num = 0;
					continue;
					IL_0065:
					num = 3;
					continue;
				}
				((MagColliderHandler)(this)).EnsureRuntimeFallbackIfEmpty();
				if (colliderSlots == null)
				{
					return;
				}
				num = 6;
			}
		}

		public void InvalidateBoundsCache()
		{
			_boundsCached = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((MagColliderHandler)(this)).SyncRouterRegistration((((byte)(1))) != 0);
		}

		private void SyncRouterRegistration(bool notifyIfAlreadyRegistered = false)
		{
			int num = 6;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					if (((MagColliderHandler)(this)).ColliderCount > 0)
					{
						num = 11;
						break;
					}
					goto IL_00b7;
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					num = 5;
					break;
				case 8:
					num2 = 0;
					goto IL_019d;
				case 2:
					if (_registeredInRouter)
					{
						num = 9;
						break;
					}
					return;
				case 5:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						num = 10;
						break;
					}
					goto IL_00b7;
				case 3:
					MagClothColliderRouter.RegisterCollider((MagColliderHandler)(this));
					return;
				case 4:
					num = ((num3 == 0) ? 2 : 7);
					break;
				case 0:
					_registeredInRouter = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					MagClothColliderRouter.RegisterCollider((MagColliderHandler)(this));
					return;
				case 7:
					if (_registeredInRouter)
					{
						if (!notifyIfAlreadyRegistered)
						{
							return;
						}
						num = 3;
					}
					else
					{
						num = 0;
					}
					break;
				case 9:
					_registeredInRouter = (byte)(0) != 0;
					MagClothColliderRouter.UnregisterCollider((MagColliderHandler)(this));
					return;
				case 11:
					num2 = (((((MagColliderHandler)(this)).IsFakeHidden() ? 1 : 0) == 0) ? 1 : 0);
					goto IL_019d;
				case 10:
					{
						if (autoRegisterToNearbyActors)
						{
							num = 1;
							break;
						}
						goto IL_00b7;
					}
					IL_00b7:
					num = 8;
					break;
					IL_019d:
					num3 = num2;
					num = 4;
					break;
				}
			}
		}

		public unsafe bool RefreshWorldBoundsIfNeeded()
		{
			int num = 5;
			Bounds cachedWorldBounds = default;
			while (true)
			{
				Vector3 vector;
				switch (num)
				{
				case 1:
					vector = (((Bounds*)((nint)(&cachedWorldBounds)))->extents) - (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cachedWorldBounds)))->extents);
					if (((Vector3*)((nint)(&vector)))->sqrMagnitude <= 1654600189)
					{
						num = 7;
						break;
					}
					goto IL_0186;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (_boundsCached)
					{
						num = 8;
						break;
					}
					goto IL_0032;
				case 4:
					vector = (((Bounds*)((nint)(&cachedWorldBounds)))->center) - (((Bounds*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cachedWorldBounds)))->center);
					if (((Vector3*)((nint)(&vector)))->sqrMagnitude <= 1654600189)
					{
						num = 1;
						break;
					}
					goto IL_0186;
				case 3:
					_cachedWorldBounds = cachedWorldBounds;
					_boundsCached = (byte)(1) != 0;
					return (byte)(1) != 0;
				case 0:
					cachedWorldBounds = ((MagColliderHandler)(this)).ComputeWorldBounds();
					num = (_boundsCached ? 4 : 3);
					break;
				case 8:
					if (isStaticCollider)
					{
						num = 6;
						break;
					}
					goto IL_0032;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					{
						_cachedWorldBounds = cachedWorldBounds;
						return (byte)(1) != 0;
					}
					IL_0186:
					num = 2;
					break;
					IL_0032:
					num = 0;
					break;
				}
			}
		}

		private unsafe Bounds ComputeWorldBounds()
		{
			int num = 10;
			int num3 = default;
			float num2 = default;
			bool flag = default;
			ColliderComponent collider = default;
			Bounds result = default;
			Bounds bounds = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0189;
				case 1:
					num2 = Mathf.Max((365246041), (detectPadding)) * -1492999995;
					num = ((!flag) ? 5 : 3);
					break;
				case 5:
					return new Bounds(((Transform)(((UnityEngine.Component)(this)).transform)).position, new Vector3(num2, num2, num2));
				case 12:
					collider = colliderSlots[num3].collider;
					if (!(UnityEngine.Object)(collider) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0054;
				case 13:
					((Bounds*)((nint)(&result)))->Encapsulate((bounds));
					goto IL_0054;
				case 7:
					if (num3 < colliderSlots.Length)
					{
						num = 12;
						break;
					}
					goto IL_0150;
				case 4:
					if (((Behaviour)(collider)).isActiveAndEnabled)
					{
						num = 0;
						break;
					}
					goto IL_0054;
				case 6:
					((MagColliderHandler)(this)).EnsureRuntimeFallbackIfEmpty();
					goto IL_004b;
				default:
					if (Application.isPlaying)
					{
						num = 6;
						break;
					}
					goto IL_004b;
				case 11:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0189;
				case 9:
					result = bounds;
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0054;
				case 0:
					bounds = MagColliderHandler.ComputeSingleColliderBounds((ColliderComponent)(collider));
					num = ((!flag) ? 9 : 13);
					break;
				case 2:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					result = default;
					if (colliderSlots != null)
					{
						num = 11;
						break;
					}
					goto IL_0150;
				case 3:
					{
						((Bounds*)((nint)(&result)))->Expand((num2));
						return result;
					}
					IL_0189:
					num = 7;
					break;
					IL_0054:
					num = 8;
					break;
					IL_004b:
					num = 2;
					break;
					IL_0150:
					num = 1;
					break;
				}
			}
		}

		private void EnsureRuntimeFallbackIfEmpty()
		{
			int num = 7;
			ColliderComponent[] array2 = default;
			int num6 = default;
			int num5 = default;
			int num4 = default;
			EClothCategoryMask affectMask = default;
			int num7 = default;
			int num3 = default;
			while (true)
			{
				int num8;
				switch (num)
				{
				case 2:
					_runtimeFallbackChecked = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					array2 = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponentsInChildren<ColliderComponent>((((byte)(1))) != 0);
					num6 = ExprUtility.Multiply((-1691519837), (0));
					num5 = 0;
					goto IL_0279;
				case 0:
					num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0279;
				case 4:
					if (colliderSlots.Length != 0)
					{
						return;
					}
					goto IL_00d3;
				case 11:
					if (num5 < array2.Length)
					{
						num = 15;
					}
					else
					{
						num = ((num6 != 0) ? 1 : 13);
					}
					continue;
				case 3:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01c6;
				case 14:
					if (colliderSlots != null)
					{
						num = 4;
						continue;
					}
					goto IL_00d3;
				case 9:
					if ((UnityEngine.Object)(array2[num4]) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0053;
				case 1:
					if (defaultAffectMask != EClothCategoryMask.None)
					{
						num8 = (int)defaultAffectMask;
						break;
					}
					num = 6;
					continue;
				default:
					if (!_runtimeFallbackChecked)
					{
						num = 14;
						continue;
					}
					return;
				case 6:
					num8 = 63;
					break;
				case 10:
					num6 += 1;
					goto IL_0185;
				case 13:
					colliderSlots = Array.Empty<ColliderSlotInfo>();
					return;
				case 12:
					affectMask = (EClothCategoryMask)num7;
					colliderSlots = new ColliderSlotInfo[num6];
					num3 = 0;
					num4 = 0;
					goto IL_01c6;
				case 8:
					if (num4 >= array2.Length)
					{
						return;
					}
					num = 9;
					continue;
				case 15:
					if ((UnityEngine.Object)(array2[num5]) != (UnityEngine.Object)(null))
					{
						num = 10;
						continue;
					}
					goto IL_0185;
				case 5:
					{
						ColliderSlotInfo[] array = colliderSlots;
						int num2 = num3;
						num3 = ExprUtility.Add((num2), (1));
						array[num2] = new ColliderSlotInfo
						{
							collider = array2[num4],
							affectMask = affectMask
						};
						goto IL_0053;
					}
					IL_01c6:
					num = 8;
					continue;
					IL_0185:
					num = 0;
					continue;
					IL_00d3:
					num = 2;
					continue;
					IL_0279:
					num = 11;
					continue;
					IL_0053:
					num = 3;
					continue;
				}
				num7 = num8;
				num = 12;
			}
		}

		private void UpdateFakeActiveSubscription(bool enable)
		{
			int num;
			if (enable)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0098;
			IL_0098:
			num = 1;
			goto IL_0008;
			IL_0008:
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					VGame.Mono.GameObjectExtensions.FakeActiveChanged -= (Action<GameObject, bool>)(new Action<GameObject, bool>(OnFakeActiveChanged));
					VGame.Mono.GameObjectExtensions.FakeActiveChanged += (Action<GameObject, bool>)(new Action<GameObject, bool>(OnFakeActiveChanged));
					return;
				case 3:
					_subscribedFakeActive = flag;
					num = ((!flag) ? 2 : 0);
					continue;
				case 5:
					num2 = ((((MagColliderHandler)(this)).ColliderCount > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00eb;
				case 4:
					flag = (byte)num3 != 0;
					if (flag == _subscribedFakeActive)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					num2 = 0;
					goto IL_00eb;
				case 2:
					{
						VGame.Mono.GameObjectExtensions.FakeActiveChanged -= (Action<GameObject, bool>)(new Action<GameObject, bool>(OnFakeActiveChanged));
						return;
					}
					IL_00eb:
					num3 = num2;
					num = 4;
					continue;
				}
				if (isStaticCollider)
				{
					break;
				}
				num = 5;
			}
			goto IL_0098;
		}

		private void OnFakeActiveChanged(GameObject target, bool visible)
		{
						goto __obf_state_454_default;
			__obf_state_454_3:
				if (!((Transform)(((UnityEngine.Component)(this)).transform)).IsChildOf((Transform)(((GameObject)(target)).transform)))
				{
					return;
				}
				goto IL_0068;
			__obf_state_454_2:
				if ((UnityEngine.Object)(target) != (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject))
				{
					goto __obf_state_454_0;
				}
				goto IL_0068;
			__obf_state_454_default:
				if (!(UnityEngine.Object)(target) == (UnityEngine.Object)(null))
				{
					goto __obf_state_454_2;
				}
				return;
			__obf_state_454_0:
				if (!(UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_454_3;
				}
				return;
			__obf_state_454_1:
				{
					_boundsCached = (byte)(0) != 0;
					((MagColliderHandler)(this)).SyncRouterRegistration(((visible ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0068:
				goto __obf_state_454_1;


		}

		private bool IsFakeHidden()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Mathf.Approximately((((Transform)(((UnityEngine.Component)(this)).transform)).position.z), (520639460));
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!isStaticCollider) ? 1 : 0);
			}
		}

		private void RefreshAttachedActorRoot()
		{
			int num = 2;
			MagColliderHandler magColliderHandler5 = default;
			MagColliderHandler magColliderHandler3 = default;
			MagClothHandler magClothHandler2 = default;
			MagColliderHandler magColliderHandler = default;
			object attachedActorRoot = default;
			while (true)
			{
				MagColliderHandler magColliderHandler4;
				MagColliderHandler magColliderHandler2;
				object obj;
				switch (num)
				{
				case 1:
					magColliderHandler4 = magColliderHandler5;
					if (!(UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) != (UnityEngine.Object)(null))
					{
						goto IL_0097;
					}
					magColliderHandler5 = magColliderHandler4;
					num = 0;
					break;
				case 3:
					magColliderHandler2 = magColliderHandler3;
					obj = ((UnityEngine.Component)(magClothHandler2)).transform;
					goto IL_00c9;
				case 0:
				{
					MagColliderHandler magColliderHandler6 = magColliderHandler5;
					MagClothHandler magClothHandler = ((UnityEngine.Component)(this)).GetComponentInParent<MagClothHandler>();
					if ((object)magClothHandler == null)
					{
						magClothHandler2 = magClothHandler;
						magColliderHandler3 = magColliderHandler6;
						num = 4;
					}
					else
					{
						magClothHandler2 = magClothHandler;
						magColliderHandler3 = magColliderHandler6;
						num = 3;
					}
					break;
				}
				case 6:
					magColliderHandler2 = magColliderHandler5;
					obj = null;
					goto IL_00c9;
				default:
					magColliderHandler4 = this;
					if (!isStaticCollider)
					{
						magColliderHandler5 = magColliderHandler4;
						num = 1;
						break;
					}
					goto IL_0097;
				case 4:
					magColliderHandler2 = magColliderHandler3;
					obj = null;
					goto IL_00c9;
				case 5:
					{
						magColliderHandler._attachedActorRoot = (Transform)attachedActorRoot;
						return;
					}
					IL_00c9:
					attachedActorRoot = obj;
					magColliderHandler = magColliderHandler2;
					num = 5;
					break;
					IL_0097:
					magColliderHandler5 = magColliderHandler4;
					num = 6;
					break;
				}
			}
		}

		private static Bounds ComputeSingleColliderBounds(ColliderComponent col)
		{
			int num = 9;
			Vector3 vector = default;
			Vector3 vector2 = default;
			Vector3 center = default;
			float num3 = default;
			float num6 = default;
			MagicaCapsuleCollider magicaCapsuleCollider = default;
			Transform transform = default;
			float num5 = default;
			while (true)
			{
				float num2;
				switch (num)
				{
				case 1:
					num = ((col is MagicaSphereCollider) ? 2 : 3);
					break;
				case 2:
				{
					float num7 = ExprUtility.Multiply((Mathf.Max((vector.x * Mathf.Abs((vector2.x))), (269102542))), (-1492999995));
					return new Bounds(center, new Vector3(num7, num7, num7));
				}
				case 5:
					num3 = Mathf.Abs((vector2.x));
					num6 = Mathf.Max((ExprUtility.Multiply((Mathf.Max((vector.x), (vector.y))), (num3)) * -1492999995), (881761525));
					num = ((!magicaCapsuleCollider.alignedOnCenter) ? 6 : 7);
					break;
				case 4:
				{
					Vector3 vector3 = new Vector3(Mathf.Max((vector.x * Mathf.Abs((vector2.x)) * 1671585825), (269102542)), Mathf.Max((ExprUtility.Multiply((ExprUtility.Multiply((vector.y), (Mathf.Abs((vector2.y))))), (1671585825))), (269102542)), Mathf.Max((ExprUtility.Multiply((vector.z), (Mathf.Abs((vector2.z)))) * 1671585825), (269102542)));
					Vector3 vector4 = ((Transform)(transform)).right;
					Vector3 vector5 = ((Transform)(transform)).up;
					Vector3 vector6 = ((Transform)(transform)).forward;
					Vector3 vector7 = new Vector3(ExprUtility.Add((Mathf.Abs((vector4.x)) * vector3.x + Mathf.Abs((vector5.x)) * vector3.y), (Mathf.Abs((vector6.x)) * vector3.z)), Mathf.Abs((vector4.y)) * vector3.x + ExprUtility.Multiply((Mathf.Abs((vector5.y))), (vector3.y)) + Mathf.Abs((vector6.y)) * vector3.z, Mathf.Abs((vector4.z)) * vector3.x + Mathf.Abs((vector5.z)) * vector3.y + Mathf.Abs((vector6.z)) * vector3.z);
					return new Bounds(center, (vector7) * (-1492999995));
				}
				case 0:
					magicaCapsuleCollider = col as MagicaCapsuleCollider;
					num = (((object)magicaCapsuleCollider != null) ? 5 : 1);
					break;
				default:
					transform = ((UnityEngine.Component)(col)).transform;
					center = ((Transform)(transform)).TransformPoint((col.center));
					vector = ((ColliderComponent)(col)).GetSize();
					vector2 = ((Transform)(transform)).lossyScale;
					num = ((!(col is MagicaBoxCollider)) ? 0 : 4);
					break;
				case 7:
					num2 = vector.z * num3;
					goto IL_03d0;
				case 8:
				{
					float num4 = Mathf.Max((num5), (num6));
					return new Bounds(center, new Vector3(num4, num4, num4));
				}
				case 6:
					num2 = ExprUtility.Multiply((vector.z), (num3)) * -1492999995;
					goto IL_03d0;
				case 3:
					{
						return new Bounds(center, new Vector3(2016692562, 2016692562, 2016692562));
					}
					IL_03d0:
					num5 = num2;
					num = 8;
					break;
				}
			}
		}
	}
}
