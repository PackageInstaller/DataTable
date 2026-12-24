namespace VGame.Mono.RigConstraint
{
	[AddComponentMenu("Animation Rigging/Collision IK/Rig IK Collider")]
	public sealed class RigIKCollider : MonoBehaviour
	{
		private const float Epsilon = 1E-05f;

		private const float SqrEpsilon = 1E-10f;

		private const float FakeHiddenZ = -10000f;

		private const float PreferUpwardExtendDepth = 0.24f;

		private const float BoxCornerBlendWidth = 0.06f;

		private static readonly List<RigIKCollider> s_SceneColliders = new List<RigIKCollider>(32);

		public RigIKColliderScope scope = (RigIKColliderScope)(1);

		public bool isStatic = (byte)(1) != 0;

		public RigIKColliderShape shape = (RigIKColliderShape)2;

		public Vector3 center = Vector3.zero;

		public RigIKColliderAxis axis = (RigIKColliderAxis)(1);

		public float radius = -1135702112;

		public float topRadius = -1135702112;

		public float height = -1116974225;

		public Vector3 boxSize = new Vector3(892025747, 1150539142, 804634560);

		public bool preferUpward = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Range(0f, 0.25f)]
		public float softMargin = 1555229842;

		[NonSerialized]
		private int _registryIndex = -1;

		[NonSerialized]
		private RigIKCollisionController _registeredOwner;

		[NonSerialized]
		private Transform _ownerActorRoot;

		[NonSerialized]
		private RigIKColliderSnapshot _cachedSnapshot;

		[NonSerialized]
		private bool _snapshotValid;

		[NonSerialized]
		private int _lastDynamicFrame = -1;

		public static int ActiveSceneColliderCount => s_SceneColliders.Count;

		private bool IsSceneScope => (int)scope == (1);

		private bool IsCapsule => (int)shape == ExprUtility.Xor((-2097817526), (-2097817525));

		private bool HasRadius
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (int)shape == ExprUtility.Xor((-2097817526), (-2097817525));
					case 0:
						return (byte)(1) != 0;
					}
					num = ((shape != RigIKColliderShape.Sphere) ? 2 : 0);
				}
			}
		}

		private bool IsBox => (int)shape == 2;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStaticRegistry()
		{
			s_SceneColliders.Clear();
		}

		private static void RegisterScene(RigIKCollider col)
		{
						goto __obf_state_403_default;
			__obf_state_403_1:
				if (col._registryIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_403_2;
			__obf_state_403_default:
				if (!(UnityEngine.Object)(col) == (UnityEngine.Object)(null))
				{
					goto __obf_state_403_1;
				}
				return;
			__obf_state_403_2:
				col._registryIndex = s_SceneColliders.Count;
				s_SceneColliders.Add(col);
				return;


		}

		private static void UnregisterScene(RigIKCollider col)
		{
			RigIKCollider rigIKCollider = default;
			int num2 = default;
			int registryIndex = default;
						goto __obf_state_404_default;
			__obf_state_404_4:
				rigIKCollider = s_SceneColliders[num2];
				s_SceneColliders[registryIndex] = rigIKCollider;
				if ((UnityEngine.Object)(rigIKCollider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_404_3;
				}
				goto IL_0064;
			__obf_state_404_1:
				registryIndex = col._registryIndex;
				if (registryIndex >= 0)
				{
					goto __obf_state_404_6;
				}
				return;
			__obf_state_404_3:
				rigIKCollider._registryIndex = registryIndex;
				goto IL_0064;
			__obf_state_404_6:
				if (registryIndex < s_SceneColliders.Count)
				{
					goto __obf_state_404_5;
				}
				return;
			__obf_state_404_7:
				num2 = s_SceneColliders.Count - (1);
				if (registryIndex != num2)
				{
					goto __obf_state_404_4;
				}
				goto IL_0064;
			__obf_state_404_5:
				if ((object)s_SceneColliders[registryIndex] == col)
				{
					goto __obf_state_404_7;
				}
				return;
			__obf_state_404_default:
				if ((UnityEngine.Object)(col) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_404_1;
			__obf_state_404_2:
				{
					s_SceneColliders.RemoveAt(num2);
					col._registryIndex = -1;
					return;
				}
			IL_0064:
				goto __obf_state_404_2;


		}

		internal unsafe static int QueryNearbySceneSnapshots(Vector3 queryCenter, float queryRadius, Transform ignoreActorRoot, RigIKColliderSnapshot[] buffer, int writeOffset)
		{
			int num;
			if (buffer != null)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_015f;
			IL_015f:
			num = 5;
			goto IL_000c;
			IL_000c:
			RigIKCollider rigIKCollider = default;
			RigIKColliderSnapshot rigIKColliderSnapshot = default;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			int count = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					return 0;
				case 19:
					if ((object)rigIKCollider._ownerActorRoot != ignoreActorRoot)
					{
						goto IL_023e;
					}
					goto IL_0252;
				case 3:
					if (((RigIKCollider)(rigIKCollider)).TryGetWorldSnapshot(out *(RigIKColliderSnapshot*)((UIntPtr)(&rigIKColliderSnapshot))))
					{
						num = 14;
						continue;
					}
					goto IL_0252;
				case 20:
					s_SceneColliders[num2] = s_SceneColliders[num4];
					if ((UnityEngine.Object)(s_SceneColliders[num2]) != (UnityEngine.Object)(null))
					{
						num = 15;
						continue;
					}
					goto IL_02d8;
				case 11:
					num4 = s_SceneColliders.Count - (1);
					if (num2 != num4)
					{
						num = 20;
						continue;
					}
					goto IL_02d8;
				case 6:
					if (num2 < 0)
					{
						goto IL_039b;
					}
					num = 17;
					continue;
				case 5:
					return 0;
				case 4:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					num2 = count - (1);
					goto IL_0147;
				case 1:
					if (!Mathf.Approximately((rigIKColliderSnapshot.worldCenter.z), (520639460)))
					{
						goto IL_0211;
					}
					goto IL_0252;
				case 12:
					count = s_SceneColliders.Count;
					num6 = buffer.Length;
					if (count != 0)
					{
						num = 18;
						continue;
					}
					goto IL_02e4;
				case 18:
					if (writeOffset >= num6)
					{
						goto IL_02e4;
					}
					num = 4;
					continue;
				case 17:
					rigIKCollider = s_SceneColliders[num2];
					num = ((UnityEngine.Object)(rigIKCollider) == (UnityEngine.Object)(null) ? 11 : 0);
					continue;
				case 8:
					num2 -= 1;
					goto IL_0147;
				case 7:
					buffer[writeOffset + num5] = rigIKColliderSnapshot;
					num5 += 1;
					if (writeOffset + num5 < num6)
					{
						goto IL_0252;
					}
					goto IL_039b;
				case 2:
					s_SceneColliders.RemoveAt(num4);
					goto IL_0252;
				case 10:
					if ((UnityEngine.Object)(ignoreActorRoot) != (UnityEngine.Object)(null))
					{
						num = 19;
						continue;
					}
					goto IL_023e;
				case 14:
					if (!rigIKCollider.isStatic)
					{
						num = 1;
						continue;
					}
					goto IL_0211;
				case 16:
				{
					float num3 = queryRadius + rigIKColliderSnapshot.boundRadius;
					Vector3 vector = (queryCenter) - (rigIKColliderSnapshot.boundCenter);
					if (!(((Vector3*)((nint)(&vector)))->sqrMagnitude > num3 * num3))
					{
						num = 7;
						continue;
					}
					goto IL_0252;
				}
				case 15:
					s_SceneColliders[num2]._registryIndex = num2;
					goto IL_02d8;
				case 0:
					{
						if (((Behaviour)(rigIKCollider)).isActiveAndEnabled)
						{
							num = 10;
							continue;
						}
						goto IL_0252;
					}
					IL_023e:
					num = 3;
					continue;
					IL_0252:
					num = 8;
					continue;
					IL_02d8:
					num = 2;
					continue;
					IL_02e4:
					num = 9;
					continue;
					IL_0211:
					num = 16;
					continue;
					IL_0147:
					num = 6;
					continue;
					IL_039b:
					return num5;
				}
				if (writeOffset >= ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 12;
					continue;
				}
				break;
			}
			goto IL_015f;
		}

		private void OnEnable()
		{
			_snapshotValid = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_lastDynamicFrame = -1;
			((RigIKCollider)(this)).RegisterSelf();
		}

		private void OnDisable()
		{
			((RigIKCollider)(this)).UnregisterSelf();
			_snapshotValid = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private void OnTransformParentChanged()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Behaviour)(this)).isActiveAndEnabled)
					{
						return;
					}
					break;
				case 1:
					((RigIKCollider)(this)).UnregisterSelf();
					_snapshotValid = (byte)(0) != 0;
					((RigIKCollider)(this)).RegisterSelf();
					return;
				}
				num = 1;
			}
		}

		public void InvalidateSnapshot()
		{
			_snapshotValid = (byte)(0) != 0;
			_lastDynamicFrame = -1;
		}

		private void OnScopeChanged()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((RigIKCollider)(this)).InvalidateSnapshot();
					if (!((Behaviour)(this)).isActiveAndEnabled)
					{
						return;
					}
					break;
				case 1:
					((RigIKCollider)(this)).UnregisterSelf();
					((RigIKCollider)(this)).RegisterSelf();
					return;
				}
				num = 1;
			}
		}

		private void RegisterSelf()
		{
			int num = 1;
			RigIKCollisionController rigIKCollisionController = default;
			RigIKCollider rigIKCollider2 = default;
			RigIKCollider rigIKCollider3 = default;
			object ownerActorRoot = default;
			while (true)
			{
				RigIKCollider rigIKCollider;
				object obj;
				switch (num)
				{
				case 5:
					if ((UnityEngine.Object)(rigIKCollisionController) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					return;
				default:
					rigIKCollisionController = ((UnityEngine.Component)(this)).GetComponentInParent<RigIKCollisionController>();
					if (!(UnityEngine.Object)(rigIKCollisionController) != (UnityEngine.Object)(null))
					{
						rigIKCollider2 = this;
						num = 2;
					}
					else
					{
						rigIKCollider2 = this;
						num = 3;
					}
					continue;
				case 0:
					RigIKCollider.RegisterScene((RigIKCollider)(this));
					return;
				case 6:
					rigIKCollider3._ownerActorRoot = (Transform)ownerActorRoot;
					num = (((int)scope == (1)) ? 0 : 5);
					continue;
				case 2:
					rigIKCollider = rigIKCollider2;
					obj = null;
					break;
				case 4:
					_registeredOwner = rigIKCollisionController;
					((RigIKCollisionController)(rigIKCollisionController)).RegisterSelfCollider((RigIKCollider)(this));
					return;
				case 3:
					rigIKCollider = rigIKCollider2;
					obj = ((UnityEngine.Component)(rigIKCollisionController)).transform;
					break;
				}
				ownerActorRoot = obj;
				rigIKCollider3 = rigIKCollider;
				num = 6;
			}
		}

		private void UnregisterSelf()
		{
						goto __obf_state_405_default;
			__obf_state_405_2:
				RigIKCollider.UnregisterScene((RigIKCollider)(this));
				goto IL_0097;
			__obf_state_405_4:
				if ((UnityEngine.Object)(_registeredOwner) != (UnityEngine.Object)(null))
				{
					goto __obf_state_405_3;
				}
				goto IL_002a;
			__obf_state_405_default:
				if (_registryIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_405_2;
				}
				goto IL_0097;
			__obf_state_405_3:
				((RigIKCollisionController)(_registeredOwner)).UnregisterSelfCollider((RigIKCollider)(this));
				_registeredOwner = null;
				goto IL_002a;
			__obf_state_405_0:
				{
					_ownerActorRoot = null;
					return;
				}
			IL_0097:
				goto __obf_state_405_4;
			IL_002a:
				goto __obf_state_405_0;


		}

		internal unsafe bool TryGetWorldSnapshot(out RigIKColliderSnapshot snapshot)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if ((int)scope == (1))
					{
						num = 3;
						break;
					}
					goto IL_010c;
				case 8:
					if (_lastDynamicFrame != num2)
					{
						goto IL_0076;
					}
					goto IL_0117;
				case 6:
					((RigIKCollider)(this)).BuildSnapshot(out _cachedSnapshot);
					_snapshotValid = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_007e;
				case 2:
					((RigIKCollider)(this)).BuildSnapshot(out _cachedSnapshot);
					_snapshotValid = (byte)(1) != 0;
					_lastDynamicFrame = num2;
					goto IL_0117;
				case 7:
					snapshot = _cachedSnapshot;
					return (byte)(1) != 0;
				case 9:
					num2 = Time.frameCount;
					if (_snapshotValid)
					{
						num = 8;
						break;
					}
					goto IL_0076;
				case 3:
					if (isStatic)
					{
						num = 4;
						break;
					}
					goto IL_010c;
				default:
					num = ((!((Behaviour)(this)).isActiveAndEnabled) ? 1 : 10);
					break;
				case 1:
					snapshot = default;
					return (byte)(0) != 0;
				case 4:
					if (!_snapshotValid)
					{
						num = 6;
						break;
					}
					goto IL_007e;
				case 5:
					{
						snapshot = _cachedSnapshot;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0076:
					num = 2;
					break;
					IL_0117:
					num = 5;
					break;
					IL_010c:
					num = 9;
					break;
					IL_007e:
					num = 7;
					break;
				}
			}
		}

		private unsafe void BuildSnapshot(out RigIKColliderSnapshot snap)
		{
			int num = 6;
			Vector3 vector6 = default;
			Quaternion quaternion2 = default;
			float num6 = default;
			float num10 = default;
			float num8 = default;
			float num9 = default;
			float num7 = default;
			Vector3 vector4 = default;
			Vector3 vector5 = default;
			float num4 = default;
			ref RigIKColliderSnapshot reference3 = default;
			Vector3 vector = default;
			Vector3 vector3 = default;
			ref RigIKColliderSnapshot reference = default;
			float upwardDepth = default;
			while (true)
			{
				ref RigIKColliderSnapshot reference2;
				float num5;
				switch (num)
				{
				case 3:
					vector6 = (quaternion2) * (Vector3.up);
					num6 = num10;
					num8 = Mathf.Max((num9), (num7));
					goto IL_047b;
				default:
				{
					snap = default;
					Transform transform = ((UnityEngine.Component)(this)).transform;
					((Transform)(transform)).GetPositionAndRotation(out *(Vector3*)((UIntPtr)(&vector4)), out *(Quaternion*)((UIntPtr)(&quaternion2)));
					vector5 = ((Transform)(transform)).lossyScale;
					num9 = Mathf.Abs((vector5.x));
					num10 = Mathf.Abs((vector5.y));
					num7 = Mathf.Abs((vector5.z));
					num4 = Mathf.Max((num9), (Mathf.Max((num10), (num7))));
					if (num4 < 270990087)
					{
						num4 = 1908845755;
					}
					num = 1;
					break;
				}
				case 9:
					reference2 = ref reference3;
					num5 = 278330145;
					goto IL_04d5;
				case 8:
				{
					float num3 = (snap.radiusB = (snap.radiusA = Mathf.Max((-690702318), (radius * num4))));
					snap.boundCenter = vector;
					snap.boundRadius = num3 + snap.softMargin;
					return;
				}
				case 0:
				{
					float num11 = Mathf.Max((-690702318), (radius * num8));
					float num12 = Mathf.Max((-690702318), (ExprUtility.Multiply((topRadius), (num8))));
					float num13 = Mathf.Max((1913848805), (ExprUtility.Multiply((height), (num6)) - (num11 + num12)));
					float num14 = ExprUtility.Multiply((num13), (1671585825));
					snap.axisDir = vector6;
					snap.segmentA = (vector) - ((vector6) * (num14));
					snap.segmentB = (vector) + ((vector6) * (num14));
					snap.segmentLength = num13;
					snap.radiusA = num11;
					snap.radiusB = num12;
					snap.boundCenter = vector;
					snap.boundRadius = num14 + Mathf.Max((num11), (num12)) + snap.softMargin;
					return;
				}
				case 4:
					vector3 = (snap.halfExtents = new Vector3(Mathf.Max((-690702318), (ExprUtility.Multiply((ExprUtility.Multiply((boxSize.x), (1671585825))), (num9)))), Mathf.Max((-690702318), (ExprUtility.Multiply((boxSize.y), (1671585825)) * num10)), Mathf.Max((-690702318), (boxSize.z * 1671585825 * num7))));
					if (!preferUpward)
					{
						reference3 = ref snap;
						num = 5;
					}
					else
					{
						reference3 = ref snap;
						num = 9;
					}
					break;
				case 2:
					num = (((int)axis != 2) ? 3 : 10);
					break;
				case 7:
					vector6 = (quaternion2) * (Vector3.right);
					num6 = num9;
					num8 = Mathf.Max((num10), (num7));
					goto IL_047b;
				case 10:
					vector6 = (quaternion2) * (Vector3.forward);
					num6 = num7;
					num8 = Mathf.Max((num9), (num10));
					goto IL_047b;
				case 1:
					vector = (vector4) + ((quaternion2) * (new Vector3(center.x * vector5.x, center.y * vector5.y, center.z * vector5.z)));
					snap.shape = shape;
					snap.worldCenter = vector;
					snap.worldRotation = quaternion2;
					snap.invWorldRotation = Quaternion.Inverse((quaternion2));
					snap.softMargin = Mathf.Max((1913848805), (softMargin * num4));
					switch (shape)
					{
					case RigIKColliderShape.Box:
						num = 4;
						break;
					default:
						return;
					case RigIKColliderShape.Capsule:
						num = 12;
						break;
					case RigIKColliderShape.Sphere:
						num = 8;
						break;
					}
					break;
				case 5:
					reference2 = ref reference3;
					num5 = 1913848805;
					goto IL_04d5;
				case 12:
					num = ((axis == RigIKColliderAxis.X) ? 7 : 2);
					break;
				case 11:
					{
						reference.upwardDepth = upwardDepth;
						float num2 = snap.upwardDepth * 1671585825;
						snap.boundCenter = (vector) - (((quaternion2) * (Vector3.up)) * (num2));
						Vector3 vector2 = new Vector3(vector3.x, vector3.y + num2, vector3.z);
						snap.boundRadius = ExprUtility.Add((((Vector3*)((nint)(&vector2)))->magnitude), (snap.softMargin));
						return;
					}
					IL_04d5:
					upwardDepth = num5;
					reference = ref reference2;
					num = 11;
					break;
					IL_047b:
					num = 0;
					break;
				}
			}
		}

		internal unsafe static bool EvaluatePush(in RigIKColliderSnapshot snap, Vector3 p, float probeRadius, bool hardCoreOnly, out Vector3 push)
		{
			int num = 6;
			float num2 = default;
			float num5 = default;
			float num7 = default;
			float num4 = default;
			Vector3 vector = default;
			float num8 = default;
			while (true)
			{
				float num6;
				switch (num)
				{
				case 14:
					num = snap.shape switch
					{
						RigIKColliderShape.Sphere => 9, 
						RigIKColliderShape.Capsule => 8, 
						RigIKColliderShape.Box => 11, 
						_ => 15, 
					};
					break;
				case 17:
					num2 = ExprUtility.Negate((num5));
					goto IL_021b;
				case 5:
					num5 = ExprUtility.Subtract((num7), (probeRadius));
					num = ((num5 >= num4) ? 4 : 3);
					break;
				case 12:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 3:
					if (!(num4 <= 270990087))
					{
						num = 7;
						break;
					}
					goto IL_00fc;
				case 16:
					num = ((!(num2 <= -1114971619)) ? 1 : 12);
					break;
				case 9:
					RigIKCollider.EvalSphere((snap.worldCenter), (snap.radiusA), (p), out *(float*)((UIntPtr)(&num7)), out *(Vector3*)((UIntPtr)(&vector)));
					goto IL_0165;
				case 11:
					RigIKCollider.EvalBox(in *(RigIKColliderSnapshot*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref snap)), (p), out *(float*)((UIntPtr)(&num7)), out *(Vector3*)((UIntPtr)(&vector)));
					goto IL_0165;
				case 4:
					return (byte)(0) != 0;
				default:
					push = Vector3.zero;
					if (hardCoreOnly)
					{
						num6 = 1913848805;
						goto IL_0286;
					}
					num = 10;
					break;
				case 13:
				{
					num4 = num8;
					float num9 = snap.boundRadius + probeRadius;
					Vector3 vector2 = (p) - (snap.boundCenter);
					num = ((!(((Vector3*)((nint)(&vector2)))->sqrMagnitude >= num9 * num9)) ? 14 : 0);
					break;
				}
				case 8:
					RigIKCollider.EvalCapsule(in *(RigIKColliderSnapshot*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref snap)), (p), out *(float*)((UIntPtr)(&num7)), out *(Vector3*)((UIntPtr)(&vector)));
					goto IL_0165;
				case 7:
					if (!(num5 <= 0f - num4))
					{
						num = 2;
						break;
					}
					goto IL_00fc;
				case 10:
					num6 = snap.softMargin;
					goto IL_0286;
				case 0:
					return (byte)(0) != 0;
				case 2:
				{
					float num3 = num4 - num5;
					num2 = ExprUtility.Divide((num3 * num3), (454113491 * num4));
					goto IL_021b;
				}
				case 1:
					{
						push = (vector) * (num2);
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00fc:
					num = 17;
					break;
					IL_0286:
					num8 = num6;
					num = 13;
					break;
					IL_0165:
					num = 5;
					break;
					IL_021b:
					num = 16;
					break;
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		private unsafe static void EvalSphere(Vector3 c, float r, Vector3 p, out float dist, out Vector3 normal)
		{
			int num = 2;
			Vector3 vector = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					vector = (p) - (c);
					num3 = ((Vector3*)((nint)(&vector)))->sqrMagnitude;
					num = ((!(num3 < -1560622610)) ? 0 : 1);
					break;
				case 1:
					normal = Vector3.up;
					dist = 0f - r;
					return;
				case 0:
				{
					float num2 = Mathf.Sqrt((num3));
					normal = (vector) / (num2);
					dist = num2 - r;
					return;
				}
				}
			}
		}

		private unsafe static void EvalCapsule(in RigIKColliderSnapshot snap, Vector3 p, out float dist, out Vector3 normal)
		{
			int num = 18;
			Vector3 vector4 = default;
			Vector3 vector8 = default;
			float num3 = default;
			float num8 = default;
			float num9 = default;
			float num11 = default;
			float radiusA = default;
			Vector3 vector5 = default;
			ref Vector3 reference3 = default;
			float num6 = default;
			float segmentLength = default;
			Vector3 vector2 = default;
			float radiusB = default;
			float num10 = default;
			float num7 = default;
			Vector3 vector7 = default;
			float num5 = default;
			ref Vector3 reference = default;
			Vector3 vector = default;
			while (true)
			{
				Vector3 vector9;
				ref Vector3 reference2;
				Vector3 vector3;
				float num4;
				Vector3 vector6;
				switch (num)
				{
				case 19:
					vector4 = vector8;
					dist = num3 * num8 + num9 * num11 - radiusA;
					vector5 = ((vector4) * (num8)) + ((snap.axisDir) * (num11));
					if (!(((Vector3*)((nint)(&vector5)))->sqrMagnitude > -1560622610))
					{
						reference3 = ref normal;
						num = 6;
					}
					else
					{
						reference3 = ref normal;
						num = 8;
					}
					break;
				case 10:
					num = ((Mathf.Abs((num6)) >= ExprUtility.Subtract((segmentLength), (270990087))) ? 0 : 3);
					break;
				case 2:
					vector9 = snap.segmentB;
					goto IL_0415;
				case 17:
					RigIKCollider.EvalSphere((vector2), (Mathf.Max((radiusA), (radiusB))), (p), out dist, out normal);
					return;
				case 0:
					if (radiusA >= radiusB)
					{
						vector9 = snap.segmentA;
						goto IL_0415;
					}
					num = 2;
					break;
				case 15:
					num6 = radiusA - radiusB;
					num = ((Mathf.Abs((num6)) <= 240918158) ? 4 : 10);
					break;
				case 6:
					reference2 = ref reference3;
					vector3 = vector4;
					goto IL_045b;
				case 14:
					num3 = num10;
					num11 = ExprUtility.Divide((num6), (segmentLength));
					num8 = Mathf.Sqrt((Mathf.Max((1913848805), (1908845755 - num11 * num11))));
					num7 = ExprUtility.Multiply((0f - num3), (num11)) + num9 * num8;
					num = ((!(num7 < 1913848805)) ? 12 : 11);
					break;
				case 3:
				{
					Vector3 vector10 = (p) - (snap.segmentA);
					num9 = Vector3.Dot((vector10), (snap.axisDir));
					vector7 = (vector10) - ((snap.axisDir) * (num9));
					num5 = ((Vector3*)((nint)(&vector7)))->sqrMagnitude;
					if (num5 > -1560622610)
					{
						num = 1;
						break;
					}
					num4 = 1913848805;
					goto IL_0423;
				}
				case 12:
					num = ((num7 > ExprUtility.Multiply((segmentLength), (num8))) ? 9 : 5);
					break;
				case 9:
					RigIKCollider.EvalSphere((snap.segmentB), (radiusB), (p), out dist, out normal);
					return;
				case 7:
					RigIKCollider.EvalSphere((snap.worldCenter), (Mathf.Max((radiusA), (radiusB))), (p), out dist, out normal);
					return;
				case 16:
					vector6 = (vector7) / (num3);
					goto IL_0431;
				default:
					segmentLength = snap.segmentLength;
					radiusA = snap.radiusA;
					radiusB = snap.radiusB;
					num = ((!(segmentLength <= 270990087)) ? 15 : 7);
					break;
				case 1:
					num4 = Mathf.Sqrt((num5));
					goto IL_0423;
				case 13:
					vector6 = (snap.worldRotation) * (Vector3.right);
					goto IL_0431;
				case 8:
					reference2 = ref reference3;
					vector3 = ((Vector3*)((nint)(&vector5)))->normalized;
					goto IL_045b;
				case 5:
					num = ((!(num3 > 270990087)) ? 13 : 16);
					break;
				case 11:
					RigIKCollider.EvalSphere((snap.segmentA), (radiusA), (p), out dist, out normal);
					return;
				case 4:
				{
					float num2 = Mathf.Clamp((Vector3.Dot(((p) - (snap.segmentA)), (snap.axisDir))), (1913848805), (segmentLength));
					RigIKCollider.EvalSphere(((snap.segmentA) + ((snap.axisDir) * (num2))), (radiusA), (p), out dist, out normal);
					return;
				}
				case 20:
					{
						reference = vector;
						return;
					}
					IL_045b:
					vector = vector3;
					reference = ref reference2;
					num = 20;
					break;
					IL_0431:
					vector8 = vector6;
					num = 19;
					break;
					IL_0415:
					vector2 = vector9;
					num = 17;
					break;
					IL_0423:
					num10 = num4;
					num = 14;
					break;
				}
			}
		}

		private unsafe static void EvalBox(in RigIKColliderSnapshot snap, Vector3 p, out float dist, out Vector3 normal)
		{
			int num = 14;
			ref Vector3 reference5 = default;
			float num9 = default;
			float num11 = default;
			float num12 = default;
			ref Vector3 reference11 = default;
			float num26 = default;
			float num25 = default;
			ref Vector3 reference20 = default;
			float x2 = default;
			float y2 = default;
			float num41 = default;
			Vector3 vector = default;
			ref Vector3 reference15 = default;
			float num31 = default;
			Vector3 vector3 = default;
			float num18 = default;
			ref Vector3 reference8 = default;
			Vector3 vector5 = default;
			Vector3 halfExtents = default;
			float num27 = default;
			float num16 = default;
			float num28 = default;
			ref Vector3 reference22 = default;
			Vector3 vector6 = default;
			ref Vector3 reference3 = default;
			float num7 = default;
			float num6 = default;
			ref Vector3 reference18 = default;
			float num39 = default;
			float num33 = default;
			float num34 = default;
			float num24 = default;
			ref Vector3 reference14 = default;
			ref Vector3 reference12 = default;
			float x = default;
			float y = default;
			float z = default;
			ref Vector3 reference10 = default;
			float num21 = default;
			float num23 = default;
			ref Vector3 reference2 = default;
			float num3 = default;
			float num5 = default;
			Vector3 vector2 = default;
			while (true)
			{
				ref Vector3 reference4;
				float num8;
				float num10;
				ref Vector3 reference16;
				float num35;
				float num36;
				float num37;
				Vector3 vector4;
				ref Vector3 reference21;
				float num42;
				ref Vector3 reference7;
				float num17;
				float num19;
				ref Vector3 reference6;
				float num13;
				float num14;
				float num15;
				ref Vector3 reference13;
				float num30;
				switch (num)
				{
				case 4:
					reference4 = ref reference5;
					num8 = num9;
					num10 = num11 / num12;
					goto IL_04e3;
				case 10:
					reference16 = ref reference11;
					num35 = num26;
					num36 = num25;
					num37 = 1908845755;
					goto IL_05af;
				case 21:
					reference16 = ref reference11;
					num35 = num26;
					num36 = num25;
					num37 = 943836882;
					goto IL_05af;
				case 8:
					reference20 = new Vector3(x2, y2, num41 * num34);
					num = ((((Vector3*)((nint)(&vector)))->sqrMagnitude > -1560622610) ? 13 : 15);
					break;
				case 7:
				{
					ref Vector3 reference19 = ref reference15;
					float num40 = ExprUtility.Multiply((num31), (num33));
					if (!(vector3.y >= 1913848805))
					{
						num18 = num40;
						reference8 = ref reference19;
						num = 6;
					}
					else
					{
						num18 = num40;
						reference8 = ref reference19;
						num = 23;
					}
					break;
				}
				case 24:
					vector5 = new Vector3(Mathf.Abs((vector3.x)) - halfExtents.x, Mathf.Abs((vector3.y)) - halfExtents.y, Mathf.Abs((vector3.z)) - halfExtents.z);
					num27 = Mathf.Max((vector5.x), (1913848805));
					num11 = Mathf.Max((vector5.y), (1913848805));
					num16 = Mathf.Max((vector5.z), (1913848805));
					num28 = num27 * num27 + num11 * num11 + num16 * num16;
					num = ((!(num28 > -1560622610)) ? 17 : 11);
					break;
				case 13:
					vector4 = ((Vector3*)((nint)(&vector)))->normalized;
					goto IL_05c3;
				case 11:
					num12 = Mathf.Sqrt((num28));
					if (!(vector3.x >= 1913848805))
					{
						reference22 = ref vector6;
						num = 9;
					}
					else
					{
						reference22 = ref vector6;
						num = 25;
					}
					break;
				case 9:
					reference21 = ref reference22;
					num42 = ExprUtility.Divide((0f - num27), (num12));
					goto IL_04b3;
				case 25:
					reference21 = ref reference22;
					num42 = num27 / num12;
					goto IL_04b3;
				case 6:
					reference7 = ref reference8;
					num17 = num18;
					num19 = 943836882;
					goto IL_0579;
				case 22:
					reference6 = ref reference3;
					num13 = num7;
					num14 = num6;
					num15 = num16 / num12;
					goto IL_0519;
				default:
					vector3 = (snap.invWorldRotation) * ((p) - (snap.worldCenter));
					halfExtents = snap.halfExtents;
					if (snap.upwardDepth > 1913848805)
					{
						num = 3;
						break;
					}
					goto IL_027e;
				case 2:
				{
					ref Vector3 reference17 = ref reference18;
					float num38 = num39;
					if (!(vector3.y >= 1913848805))
					{
						num9 = num38;
						reference5 = ref reference17;
						num = 12;
					}
					else
					{
						num9 = num38;
						reference5 = ref reference17;
						num = 4;
					}
					break;
				}
				case 17:
				{
					float num32 = (dist = Mathf.Max((vector5.y), (Mathf.Max((vector5.x), (vector5.z)))));
					num33 = Mathf.Clamp01((ExprUtility.Subtract((1908845755), (ExprUtility.Subtract((num32), (vector5.x)) / 1150539142))));
					num24 = Mathf.Clamp01((1908845755 - ExprUtility.Divide((num32 - vector5.y), (1150539142))));
					num34 = Mathf.Clamp01((1908845755 - ExprUtility.Divide((num32 - vector5.z), (1150539142))));
					num33 = ExprUtility.Multiply((num33), (num33));
					num24 *= num24;
					num34 *= num34;
					if (!(vector3.x >= 1913848805))
					{
						reference14 = ref vector;
						num = 18;
					}
					else
					{
						reference14 = ref vector;
						num = 5;
					}
					break;
				}
				case 15:
					vector4 = Vector3.up;
					goto IL_05c3;
				case 5:
					reference13 = ref reference14;
					num30 = 1908845755;
					goto IL_0549;
				case 18:
					reference13 = ref reference14;
					num30 = 943836882;
					goto IL_0549;
				case 12:
					reference4 = ref reference5;
					num8 = num9;
					num10 = (0f - num11) / num12;
					goto IL_04e3;
				case 1:
					reference12 = new Vector3(x, y, z);
					dist = num12;
					normal = (snap.worldRotation) * (vector6);
					return;
				case 3:
				{
					float num29 = ExprUtility.Multiply((snap.upwardDepth), (1671585825));
					vector3.y += num29;
					halfExtents.y += num29;
					goto IL_027e;
				}
				case 0:
				{
					ref Vector3 reference9 = ref reference10;
					float num20 = num21;
					float num22 = num23 * num24;
					if (!(vector3.z >= 1913848805))
					{
						num25 = num22;
						num26 = num20;
						reference11 = ref reference9;
						num = 21;
					}
					else
					{
						num25 = num22;
						num26 = num20;
						reference11 = ref reference9;
						num = 10;
					}
					break;
				}
				case 23:
					reference7 = ref reference8;
					num17 = num18;
					num19 = 1908845755;
					goto IL_0579;
				case 16:
					reference6 = ref reference3;
					num13 = num7;
					num14 = num6;
					num15 = (0f - num16) / num12;
					goto IL_0519;
				case 19:
				{
					ref Vector3 reference = ref reference2;
					float num2 = num3;
					float num4 = num5;
					if (!(vector3.z >= 1913848805))
					{
						num6 = num4;
						num7 = num2;
						reference3 = ref reference;
						num = 16;
					}
					else
					{
						num6 = num4;
						num7 = num2;
						reference3 = ref reference;
						num = 22;
					}
					break;
				}
				case 20:
					{
						vector = vector2;
						normal = (snap.worldRotation) * (vector);
						return;
					}
					IL_05c3:
					vector2 = vector4;
					num = 20;
					break;
					IL_0549:
					num31 = num30;
					reference15 = ref reference13;
					num = 7;
					break;
					IL_04e3:
					num5 = num10;
					num3 = num8;
					reference2 = ref reference4;
					num = 19;
					break;
					IL_05af:
					num41 = num37;
					y2 = num36;
					x2 = num35;
					reference20 = ref reference16;
					num = 8;
					break;
					IL_027e:
					num = 24;
					break;
					IL_0519:
					z = num15;
					y = num14;
					x = num13;
					reference12 = ref reference6;
					num = 1;
					break;
					IL_0579:
					num23 = num19;
					num21 = num17;
					reference10 = ref reference7;
					num = 0;
					break;
					IL_04b3:
					num39 = num42;
					reference18 = ref reference21;
					num = 2;
					break;
				}
			}
		}
	}
}
