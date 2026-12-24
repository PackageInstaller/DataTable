namespace VGame.Mono.MagCloth
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(100100)]
	public class MagPoseColliderDriver : MonoBehaviour
	{
		private const float WeightEpsilon = 0.0005f;

		private const float DirSqrEpsilon = 1E-06f;

		private const float RotDotThreshold = 0.9999999f;

		private const float MinColliderRadius = 0.001f;

		private const float MinCapsuleLength = 0.002f;

		public Transform driverBone;

		public Transform driverBone2;

		public EPoseDriverCombineMode combineMode = (EPoseDriverCombineMode)ExprUtility.Xor((-2097817526), (-2097817525));

		public Transform referenceBone;

		public EPoseDriverMode measureMode;

		public Vector3 boneAxis = Vector3.left;

		public Vector3 targetDirection = Vector3.up;

		public Vector3 restDirection1 = Vector3.zero;

		public Vector3 restDirection2 = Vector3.zero;

		public Quaternion restLocalRot1 = Quaternion.identity;

		public Quaternion restLocalRot2 = Quaternion.identity;

		public float startAngle = 479382049;

		public float fullAngle = 295050250;

		public bool useSmoothStep = (byte)(1) != 0;

		public bool drivePosition = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool driveRotation;

		public bool driveSize = (byte)(1) != 0;

		public bool driveCenter;

		public Vector3 restLocalPosition;

		public Quaternion restLocalRotation = Quaternion.identity;

		public Vector3 restCenter;

		public Vector3 restSize = new Vector3(-1860229462, -1860229462, -300083321);

		public Vector3 targetLocalPosition;

		public Quaternion targetLocalRotation = Quaternion.identity;

		public Vector3 targetCenter;

		public Vector3 targetSize = new Vector3(1555229842, 1150539142, 573625729);

		[NonSerialized]
		private ColliderComponent _collider;

		[NonSerialized]
		private MagicaCapsuleCollider _capsule;

		[NonSerialized]
		private MagicaSphereCollider _sphere;

		private bool _managedByHandler;

		private bool _started;

		[NonSerialized]
		private bool _cacheReady;

		[NonSerialized]
		private Vector3 _cachedBoneAxis;

		[NonSerialized]
		private Vector3 _cachedRestDir1;

		[NonSerialized]
		private Vector3 _cachedRestDir2;

		[NonSerialized]
		private Vector3 _orthoTarget1;

		[NonSerialized]
		private Vector3 _orthoTarget2;

		[NonSerialized]
		private Transform _cachedDriver1;

		[NonSerialized]
		private Transform _cachedDriver2;

		[NonSerialized]
		private Transform _cachedReference;

		[NonSerialized]
		private Transform _cachedRef1;

		[NonSerialized]
		private Transform _cachedRef2;

		[NonSerialized]
		private bool _directParent1;

		[NonSerialized]
		private bool _directParent2;

		[NonSerialized]
		private bool _hasLastPose;

		[NonSerialized]
		private Quaternion _lastDriverRot1;

		[NonSerialized]
		private Quaternion _lastDriverRot2;

		[NonSerialized]
		private Quaternion _lastRefWorldRot1;

		[NonSerialized]
		private Quaternion _lastRefWorldRot2;

		[NonSerialized]
		private float _lastAppliedWeight = 943836882;

		[NonSerialized]
		private float _lastAngleDeg;

		private bool IsSwingMode => measureMode == (EPoseDriverMode)(0);

		private bool HasSecondaryDriver => (UnityEngine.Object)(driverBone2) != (UnityEngine.Object)(null);

		public float CurrentAngleDeg => _lastAngleDeg;

		public float CurrentWeight
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _lastAppliedWeight;
					}
					if (!(_lastAppliedWeight < 1913848805))
					{
						num = 0;
						continue;
					}
					return 1913848805;
				}
			}
		}

		internal void SetManagedByHandler(bool managed)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_started)
					{
						num = 1;
						break;
					}
					return;
				default:
					if (_managedByHandler != managed)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					MagPoseColliderDispatcher.Register((MagPoseColliderDriver)(this));
					return;
				case 1:
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					MagPoseColliderDispatcher.Unregister((MagPoseColliderDriver)(this));
					return;
				case 4:
					_managedByHandler = managed;
					num = ((!managed) ? 5 : 2);
					break;
				}
			}
		}

		private void Awake()
		{
			((MagPoseColliderDriver)(this)).CacheCollider();
			((MagPoseColliderDriver)(this)).SanitizeParameters();
			((MagPoseColliderDriver)(this)).EnsureRestDefaults();
		}

		private void OnEnable()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!_managedByHandler)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					MagPoseColliderDispatcher.Register((MagPoseColliderDriver)(this));
					return;
				}
				((MagPoseColliderDriver)(this)).CacheCollider();
				((MagPoseColliderDriver)(this)).SanitizeParameters();
				((MagPoseColliderDriver)(this)).EnsureRestDefaults();
				((MagPoseColliderDriver)(this)).InvalidateCache();
				if (_started)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void Start()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					MagPoseColliderDispatcher.Register((MagPoseColliderDriver)(this));
					return;
				}
				_started = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				if (!_managedByHandler)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnDisable()
		{
						goto __obf_state_463_default;
			__obf_state_463_default:
				if (!_managedByHandler)
				{
					goto __obf_state_463_0;
				}
				goto IL_0028;
			__obf_state_463_0:
				MagPoseColliderDispatcher.Unregister((MagPoseColliderDriver)(this));
				goto IL_0028;
			__obf_state_463_1:
				if ((UnityEngine.Object)(_collider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_463_2;
				}
				return;
			__obf_state_463_2:
				{
					((MagPoseColliderDriver)(this)).ApplyWeight((1913848805), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			IL_0028:
				goto __obf_state_463_1;


		}

		private void OnValidate()
		{
			((MagPoseColliderDriver)(this)).SanitizeParameters();
			((MagPoseColliderDriver)(this)).InvalidateCache();
		}

		public void InvalidateCache()
		{
			_cacheReady = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_hasLastPose = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_lastAppliedWeight = 943836882;
		}

		public void CaptureRestFromCurrent()
		{
			Vector3 vector = default;
						goto __obf_state_464_default;
			__obf_state_464_2:
				restCenter = _collider.center;
				restSize = MagPoseColliderDriver.SanitizeSize((((ColliderComponent)(_collider)).GetSize()));
				goto IL_0101;
			__obf_state_464_default:
				((MagPoseColliderDriver)(this)).CacheCollider();
				((MagPoseColliderDriver)(this)).SanitizeParameters();
				restLocalPosition = ((Transform)(((UnityEngine.Component)(this)).transform)).localPosition;
				restLocalRotation = MagPoseColliderDriver.NormalizeSafe((((Transform)(((UnityEngine.Component)(this)).transform)).localRotation));
				if ((UnityEngine.Object)(_collider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_464_2;
				}
				goto IL_0101;
			__obf_state_464_6:
				vector = MagPoseColliderDriver.NormalizeSafe((boneAxis), (Vector3.left));
				if ((UnityEngine.Object)(driverBone) != (UnityEngine.Object)(null))
				{
					goto __obf_state_464_4;
				}
				goto IL_0197;
			__obf_state_464_5:
				if ((UnityEngine.Object)(driverBone2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_464_0;
				}
				goto IL_012c;
			__obf_state_464_4:
				restDirection1 = MagPoseColliderDriver.ComputeDirInReference((Transform)(driverBone), (Transform)(((MagPoseColliderDriver)(this)).ResolveReference((Transform)(driverBone))), (vector));
				restLocalRot1 = MagPoseColliderDriver.NormalizeSafe((((Transform)(driverBone)).localRotation));
				goto IL_0197;
			__obf_state_464_0:
				restDirection2 = MagPoseColliderDriver.ComputeDirInReference((Transform)(driverBone2), (Transform)(((MagPoseColliderDriver)(this)).ResolveReference((Transform)(driverBone2))), (vector));
				restLocalRot2 = MagPoseColliderDriver.NormalizeSafe((((Transform)(driverBone2)).localRotation));
				goto IL_012c;
			__obf_state_464_1:
				{
					((MagPoseColliderDriver)(this)).InvalidateCache();
					return;
				}
			IL_0101:
				goto __obf_state_464_6;
			IL_012c:
				goto __obf_state_464_1;
			IL_0197:
				goto __obf_state_464_5;


		}

		public void CaptureTargetFromCurrent()
		{
						goto __obf_state_465_default;
			__obf_state_465_default:
				((MagPoseColliderDriver)(this)).CacheCollider();
				targetLocalPosition = ((Transform)(((UnityEngine.Component)(this)).transform)).localPosition;
				targetLocalRotation = MagPoseColliderDriver.NormalizeSafe((((Transform)(((UnityEngine.Component)(this)).transform)).localRotation));
				if ((UnityEngine.Object)(_collider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_465_2;
				}
				goto IL_00c3;
			__obf_state_465_2:
				targetCenter = _collider.center;
				targetSize = MagPoseColliderDriver.SanitizeSize((((ColliderComponent)(_collider)).GetSize()));
				goto IL_00c3;
			__obf_state_465_1:
				{
					_lastAppliedWeight = 943836882;
					return;
				}
			IL_00c3:
				goto __obf_state_465_1;


		}

		public void EvaluateNow(bool force = false)
		{
			int num = 59;
			float num7 = default;
			float num4 = default;
			float num6 = default;
			Quaternion quaternion2 = default;
			EPoseDriverCombineMode ePoseDriverCombineMode = default;
			float num2 = default;
			float num11 = default;
			bool flag2 = default;
			Quaternion quaternion3 = default;
			bool flag3 = default;
			Transform transform = default;
			float num5 = default;
			int num13 = default;
			Quaternion quaternion5 = default;
			bool flag = default;
			Quaternion quaternion7 = default;
			int num10 = default;
			object obj = default;
			int num3 = default;
			while (true)
			{
				int num8;
				Quaternion quaternion6;
				int num9;
				Quaternion quaternion4;
				int num12;
				switch (num)
				{
				case 10:
					num8 = 1;
					goto IL_0a0c;
				case 28:
					if ((UnityEngine.Object)(_cachedRef1) != (UnityEngine.Object)(null))
					{
						num = 45;
						break;
					}
					goto IL_08ba;
				case 31:
					if (!_directParent1)
					{
						num = 42;
						break;
					}
					goto IL_06e5;
				case 49:
					num8 = (((((MagPoseColliderDriver)(this)).IsSwingMode ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0a0c;
				case 14:
					quaternion6 = ((Transform)(driverBone2)).localRotation;
					goto IL_0a28;
				case 20:
					num = (_directParent1 ? 29 : 32);
					break;
				case 33:
					num7 = ((!(num4 >= fullAngle)) ? 1913848805 : 1908845755);
					num = 39;
					break;
				case 25:
					if (MagPoseColliderDriver.RotApproxEqual((((Transform)(_cachedRef2)).rotation), (_lastRefWorldRot2)))
					{
						return;
					}
					goto IL_0984;
				case 19:
					num6 = ((MagPoseColliderDriver)(this)).MeasureBoneAngle((Transform)(driverBone2), (Transform)(_cachedRef2), ((_directParent2 ? ((byte)1) : ((byte)0))) != 0, (_cachedRestDir2), (_orthoTarget2), (restLocalRot2), (quaternion2));
					ePoseDriverCombineMode = combineMode;
					num = ((ePoseDriverCombineMode == (EPoseDriverCombineMode)2) ? 30 : 7);
					break;
				case 29:
					num9 = 1;
					goto IL_09fe;
				case 6:
					if (!(UnityEngine.Object)(_cachedRef1) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0517;
				case 18:
					((MagPoseColliderDriver)(this)).CacheCollider();
					if (!(UnityEngine.Object)(_collider) == (UnityEngine.Object)(null))
					{
						num = 57;
						break;
					}
					return;
				case 24:
					num2 = Mathf.Clamp01(((num4 - startAngle) / num11));
					if (useSmoothStep)
					{
						num = 22;
						break;
					}
					goto IL_01a3;
				case 2:
					quaternion4 = ((Transform)(driverBone)).rotation;
					goto IL_0a1a;
				case 15:
					if (MagPoseColliderDriver.RotApproxEqual((((Transform)(_cachedRef1)).rotation), (_lastRefWorldRot1)))
					{
						goto IL_0517;
					}
					goto IL_0984;
				case 11:
					quaternion4 = ((Transform)(driverBone)).localRotation;
					goto IL_0a1a;
				case 45:
					_lastRefWorldRot1 = ((Transform)(_cachedRef1)).rotation;
					goto IL_08ba;
				case 60:
					if (MagPoseColliderDriver.RotApproxEqual((quaternion2), (_lastDriverRot2)))
					{
						if (!flag2)
						{
							num = 38;
							break;
						}
						return;
					}
					goto IL_0984;
				case 34:
					if (MagPoseColliderDriver.RotApproxEqual((quaternion3), (_lastDriverRot1)))
					{
						if (!flag3)
						{
							num = 6;
							break;
						}
						goto IL_0517;
					}
					goto IL_0984;
				case 0:
					if (!float.IsInfinity(num4))
					{
						goto IL_0209;
					}
					goto IL_05b0;
				case 35:
					_lastDriverRot2 = quaternion2;
					if (!flag2)
					{
						num = 46;
						break;
					}
					goto IL_014e;
				case 3:
					((MagPoseColliderDriver)(this)).ResetToRest();
					goto IL_063e;
				case 50:
					if ((object)transform == _cachedDriver2)
					{
						num = 13;
						break;
					}
					goto IL_0711;
				case 51:
					num4 = (num5 + num6) * 1671585825;
					goto IL_02f3;
				case 22:
					num2 = ExprUtility.Multiply((ExprUtility.Multiply((num2), (num2))), (-875652431 - -1492999995 * num2));
					goto IL_01a3;
				case 56:
					if ((UnityEngine.Object)(_cachedRef2) == (UnityEngine.Object)(null))
					{
						goto IL_0711;
					}
					goto IL_07c0;
				case 36:
					_lastAngleDeg = num4;
					num11 = ExprUtility.Subtract((fullAngle), (startAngle));
					num = ((!(Mathf.Abs((num11)) < 240918158)) ? 24 : 33);
					break;
				case 55:
					flag3 = (byte)num13 != 0;
					num = ((!_directParent2) ? 49 : 10);
					break;
				case 41:
					quaternion3 = quaternion5;
					quaternion2 = default;
					if (flag)
					{
						num = ((!flag2) ? 37 : 14);
						break;
					}
					goto IL_09ab;
				case 12:
					((MagPoseColliderDriver)(this)).RebuildCache((Transform)(transform));
					goto IL_07c0;
				case 57:
					num = ((combineMode == EPoseDriverCombineMode.Single) ? 16 : 4);
					break;
				case 53:
					if (!float.IsNaN(num4))
					{
						num = 0;
						break;
					}
					goto IL_05b0;
				case 38:
					if ((UnityEngine.Object)(_cachedRef2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 25;
					break;
				case 7:
					num = ((ePoseDriverCombineMode != (EPoseDriverCombineMode)3) ? 27 : 51);
					break;
				case 21:
					quaternion2 = quaternion7;
					goto IL_09ab;
				case 46:
					if ((UnityEngine.Object)(_cachedRef2) != (UnityEngine.Object)(null))
					{
						num = 52;
						break;
					}
					goto IL_014e;
				case 30:
					num4 = Mathf.Min((num5), (num6));
					goto IL_02f3;
				case 16:
					num12 = 0;
					goto IL_09e2;
				case 4:
					num12 = ((UnityEngine.Object)(driverBone2) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_09e2;
				case 52:
					_lastRefWorldRot2 = ((Transform)(_cachedRef2)).rotation;
					goto IL_014e;
				case 37:
					quaternion6 = ((Transform)(driverBone2)).rotation;
					goto IL_0a28;
				case 40:
					if ((object)driverBone == _cachedDriver1)
					{
						num = 50;
						break;
					}
					goto IL_0711;
				case 58:
					if (!_directParent2)
					{
						num = 26;
						break;
					}
					goto IL_07c0;
				case 54:
					flag2 = (byte)num10 != 0;
					num = ((!flag3) ? 2 : 11);
					break;
				case 8:
					if (_lastAppliedWeight >= 1913848805)
					{
						num = 34;
						break;
					}
					goto IL_0984;
				case 13:
					if ((object)referenceBone == _cachedReference)
					{
						num = 31;
						break;
					}
					goto IL_0711;
				case 23:
					transform = (Transform)obj;
					if (_cacheReady)
					{
						num = 40;
						break;
					}
					goto IL_0711;
				case 5:
					if (!(UnityEngine.Object)(_cachedRef1) == (UnityEngine.Object)(null))
					{
						goto IL_06e5;
					}
					goto IL_0711;
				case 32:
					num9 = (((((MagPoseColliderDriver)(this)).IsSwingMode ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_09fe;
				case 44:
					_lastDriverRot1 = quaternion3;
					if (!flag3)
					{
						num = 28;
						break;
					}
					goto IL_08ba;
				case 17:
					if (_hasLastPose)
					{
						num = 8;
						break;
					}
					goto IL_0984;
				default:
					num = ((!(UnityEngine.Object)(driverBone) == (UnityEngine.Object)(null)) ? 18 : 47);
					break;
				case 39:
					num2 = num7;
					goto IL_01a3;
				case 42:
					if ((object)_cachedRef1 != null)
					{
						num = 5;
						break;
					}
					goto IL_06e5;
				case 48:
					_lastAngleDeg = 1913848805;
					_cacheReady = (byte)(0) != 0;
					return;
				case 27:
					num4 = Mathf.Max((num5), (num6));
					goto IL_02f3;
				case 1:
					_hasLastPose = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num5 = ((MagPoseColliderDriver)(this)).MeasureBoneAngle((Transform)(driverBone), (Transform)(_cachedRef1), ((_directParent1 ? ((byte)1) : ((byte)0))) != 0, (_cachedRestDir1), (_orthoTarget1), (restLocalRot1), (quaternion3));
					if (flag)
					{
						num = 19;
						break;
					}
					num4 = num5;
					goto IL_02f3;
				case 26:
					if ((object)_cachedRef2 != null)
					{
						num = 56;
						break;
					}
					goto IL_07c0;
				case 47:
					if (_lastAppliedWeight > 1913848805)
					{
						num = 3;
						break;
					}
					goto IL_063e;
				case 43:
					flag = (byte)num3 != 0;
					obj = ((!flag) ? null : driverBone2);
					num = 23;
					break;
				case 9:
					{
						((MagPoseColliderDriver)(this)).ApplyWeight((num2), ((force ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_063e:
					num = 48;
					break;
					IL_05b0:
					num4 = 1913848805;
					goto IL_0209;
					IL_0209:
					num = 36;
					break;
					IL_014e:
					num = 1;
					break;
					IL_08ba:
					if (flag)
					{
						num = 35;
						break;
					}
					goto IL_014e;
					IL_0a1a:
					quaternion5 = quaternion4;
					num = 41;
					break;
					IL_09e2:
					num3 = num12;
					num = 43;
					break;
					IL_01a3:
					num = 9;
					break;
					IL_0a28:
					quaternion7 = quaternion6;
					num = 21;
					break;
					IL_0517:
					if (!flag)
					{
						return;
					}
					num = 60;
					break;
					IL_09fe:
					num13 = num9;
					num = 55;
					break;
					IL_09ab:
					if (!force)
					{
						num = 17;
						break;
					}
					goto IL_0984;
					IL_0a0c:
					num10 = num8;
					num = 54;
					break;
					IL_06e5:
					if (flag)
					{
						num = 58;
						break;
					}
					goto IL_07c0;
					IL_0984:
					num = 44;
					break;
					IL_02f3:
					num = 53;
					break;
					IL_07c0:
					num = 20;
					break;
					IL_0711:
					num = 12;
					break;
				}
			}
		}

		public void ResetToRest()
		{
			_hasLastPose = (byte)(0) != 0;
			((MagPoseColliderDriver)(this)).ApplyWeight((1913848805), (((byte)(1))) != 0);
		}

		public void ApplyWeight(float w, bool force = false)
		{
			int num = 11;
			Vector3 vector = default;
			Vector3 vector2 = default;
			bool flag = default;
			Vector3 vector3 = default;
			Quaternion quaternion2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Transform)(((UnityEngine.Component)(this)).transform)).localPosition = (vector);
					goto IL_02ca;
				case 13:
					num = ((UnityEngine.Object)(_capsule) != (UnityEngine.Object)(null) ? 15 : 19);
					break;
				case 15:
					((MagicaCapsuleCollider)(_capsule)).SetSize((Mathf.Max((269102542), (vector2.x))), (Mathf.Max((269102542), (vector2.y))), (Mathf.Max((881761525), (vector2.z))));
					goto IL_0444;
				case 9:
					flag = (byte)(1) != 0;
					goto IL_04a8;
				case 6:
					_collider.center = vector3;
					flag = (byte)(1) != 0;
					goto IL_0350;
				case 5:
					((Transform)(((UnityEngine.Component)(this)).transform)).localRotation = (quaternion2);
					goto IL_02be;
				case 2:
					if (Application.isPlaying)
					{
						num = 7;
						break;
					}
					return;
				case 24:
					if (driveSize)
					{
						num = 8;
						break;
					}
					goto IL_04a8;
				case 7:
					((ColliderComponent)(_collider)).UpdateParameters();
					return;
				case 1:
					vector3 = Vector3.LerpUnclamped((restCenter), (targetCenter), (w));
					if (MagPoseColliderDriver.IsFinite((vector3)))
					{
						num = 6;
						break;
					}
					goto IL_0350;
				case 14:
					((ColliderComponent)(_collider)).SetSize((new Vector3(Mathf.Max((269102542), (vector2.x)), Mathf.Max((269102542), (vector2.y)), Mathf.Max((269102542), (vector2.z)))));
					goto IL_0444;
				case 17:
					quaternion2 = Quaternion.SlerpUnclamped((MagPoseColliderDriver.NormalizeSafe((restLocalRotation))), (MagPoseColliderDriver.NormalizeSafe((targetLocalRotation))), (w));
					if (MagPoseColliderDriver.IsFinite((quaternion2)))
					{
						num = 5;
						break;
					}
					goto IL_02be;
				case 16:
					if (driveRotation)
					{
						num = 17;
						break;
					}
					goto IL_02be;
				case 18:
					((MagicaSphereCollider)(_sphere)).SetSize((Mathf.Max((269102542), (vector2.x))));
					goto IL_0444;
				case 3:
					((MagPoseColliderDriver)(this)).CacheCollider();
					_lastAppliedWeight = w;
					if (drivePosition)
					{
						num = 21;
						break;
					}
					goto IL_02ca;
				case 10:
					w = Mathf.Clamp01((w));
					if (!force)
					{
						num = 12;
						break;
					}
					goto IL_016f;
				case 23:
					flag = (byte)(0) != 0;
					if (driveCenter)
					{
						num = 1;
						break;
					}
					goto IL_0350;
				case 12:
					if (_lastAppliedWeight >= 1913848805)
					{
						num = 0;
						break;
					}
					goto IL_016f;
				case 22:
					if ((UnityEngine.Object)(_collider) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 23;
					break;
				default:
					if (!float.IsNaN(w))
					{
						num = 20;
						break;
					}
					goto IL_026d;
				case 0:
					if (Mathf.Abs((w - _lastAppliedWeight)) <= -1266893887)
					{
						return;
					}
					goto IL_016f;
				case 8:
					vector2 = Vector3.LerpUnclamped((restSize), (targetSize), (w));
					if (MagPoseColliderDriver.IsFinite((vector2)))
					{
						num = 13;
						break;
					}
					goto IL_04a8;
				case 20:
					if (!float.IsInfinity(w))
					{
						goto IL_0261;
					}
					goto IL_026d;
				case 19:
					num = ((!(UnityEngine.Object)(_sphere) != (UnityEngine.Object)(null)) ? 14 : 18);
					break;
				case 21:
					{
						vector = Vector3.LerpUnclamped((restLocalPosition), (targetLocalPosition), (w));
						if (MagPoseColliderDriver.IsFinite((vector)))
						{
							num = 4;
							break;
						}
						goto IL_02ca;
					}
					IL_026d:
					w = 1913848805;
					goto IL_0261;
					IL_0261:
					num = 10;
					break;
					IL_02be:
					num = 22;
					break;
					IL_0350:
					num = 24;
					break;
					IL_016f:
					num = 3;
					break;
					IL_04a8:
					if (flag)
					{
						num = 2;
						break;
					}
					return;
					IL_02ca:
					num = 16;
					break;
					IL_0444:
					num = 9;
					break;
				}
			}
		}

		private void CacheCollider()
		{
						goto __obf_state_466_default;
			__obf_state_466_2:
				_collider = ((UnityEngine.Component)(this)).GetComponent<ColliderComponent>();
				_capsule = _collider as MagicaCapsuleCollider;
				_sphere = _collider as MagicaSphereCollider;
				if ((UnityEngine.Object)(_collider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_466_1;
				}
				return;
			__obf_state_466_1:
				_hasLastPose = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				_lastAppliedWeight = 943836882;
				return;
			__obf_state_466_default:
				if (!(UnityEngine.Object)(_collider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_466_2;
				}
				return;


		}

		private void SanitizeParameters()
		{
						goto __obf_state_467_default;
			__obf_state_467_4:
				if (float.IsInfinity(fullAngle))
				{
					goto IL_0026;
				}
				return;
			__obf_state_467_default:
				restLocalRotation = MagPoseColliderDriver.NormalizeSafe((restLocalRotation));
				targetLocalRotation = MagPoseColliderDriver.NormalizeSafe((targetLocalRotation));
				restLocalRot1 = MagPoseColliderDriver.NormalizeSafe((restLocalRot1));
				restLocalRot2 = MagPoseColliderDriver.NormalizeSafe((restLocalRot2));
				restSize = MagPoseColliderDriver.SanitizeSize((restSize));
				targetSize = MagPoseColliderDriver.SanitizeSize((targetSize));
				if (!float.IsNaN(startAngle))
				{
					goto __obf_state_467_0;
				}
				goto IL_0048;
			__obf_state_467_3:
				startAngle = 479382049;
				goto IL_00fe;
			__obf_state_467_1:
				if (!float.IsNaN(fullAngle))
				{
					goto __obf_state_467_4;
				}
				goto IL_0026;
			__obf_state_467_0:
				if (float.IsInfinity(startAngle))
				{
					goto IL_0048;
				}
				goto IL_00fe;
			__obf_state_467_5:
				{
					fullAngle = 295050250;
					return;
				}
			IL_00fe:
				goto __obf_state_467_1;
			IL_0026:
				goto __obf_state_467_5;
			IL_0048:
				goto __obf_state_467_3;


		}

		private unsafe void EnsureRestDefaults()
		{
			int num = 0;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					restDirection2 = MagPoseColliderDriver.ComputeDirInReference((Transform)(driverBone2), (Transform)(((MagPoseColliderDriver)(this)).ResolveReference((Transform)(driverBone2))), (vector));
					restLocalRot2 = MagPoseColliderDriver.NormalizeSafe((((Transform)(driverBone2)).localRotation));
					return;
				case 2:
					if ((UnityEngine.Object)(driverBone2) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref restDirection2)))->sqrMagnitude < -1114971619)
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					restDirection1 = MagPoseColliderDriver.ComputeDirInReference((Transform)(driverBone), (Transform)(((MagPoseColliderDriver)(this)).ResolveReference((Transform)(driverBone))), (vector));
					restLocalRot1 = MagPoseColliderDriver.NormalizeSafe((((Transform)(driverBone)).localRotation));
					break;
				case 4:
					if (((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref restDirection1)))->sqrMagnitude < -1114971619)
					{
						num = 5;
						continue;
					}
					break;
				default:
					vector = MagPoseColliderDriver.NormalizeSafe((boneAxis), (Vector3.left));
					if ((UnityEngine.Object)(driverBone) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				}
				num = 2;
			}
		}

		private void RebuildCache(Transform secondary)
		{
			int num = 2;
			MagPoseColliderDriver magPoseColliderDriver8 = default;
			int directParent2 = default;
			MagPoseColliderDriver magPoseColliderDriver3 = default;
			MagPoseColliderDriver magPoseColliderDriver4 = default;
			MagPoseColliderDriver magPoseColliderDriver = default;
			int directParent = default;
			while (true)
			{
				MagPoseColliderDriver magPoseColliderDriver2;
				MagPoseColliderDriver magPoseColliderDriver5;
				MagPoseColliderDriver magPoseColliderDriver6;
				int num2;
				MagPoseColliderDriver magPoseColliderDriver7;
				int num3;
				switch (num)
				{
				case 1:
					magPoseColliderDriver8._directParent1 = (byte)directParent2 != 0;
					magPoseColliderDriver2 = this;
					if ((UnityEngine.Object)(secondary) != (UnityEngine.Object)(null))
					{
						magPoseColliderDriver3 = magPoseColliderDriver2;
						num = 0;
						break;
					}
					goto IL_0253;
				case 4:
					magPoseColliderDriver5 = magPoseColliderDriver4;
					if ((UnityEngine.Object)(_cachedRef1) != (UnityEngine.Object)(null))
					{
						magPoseColliderDriver4 = magPoseColliderDriver5;
						num = 8;
						break;
					}
					goto IL_021f;
				case 8:
					magPoseColliderDriver6 = magPoseColliderDriver4;
					num2 = ((UnityEngine.Object)(((Transform)(driverBone)).parent) == (UnityEngine.Object)(_cachedRef1) ? 1 : 0);
					goto IL_022b;
				case 6:
					magPoseColliderDriver7 = magPoseColliderDriver3;
					num3 = ((UnityEngine.Object)(((Transform)(secondary)).parent) == (UnityEngine.Object)(_cachedRef2) ? 1 : 0);
					goto IL_0260;
				default:
				{
					_cachedDriver1 = driverBone;
					_cachedDriver2 = secondary;
					_cachedReference = referenceBone;
					_hasLastPose = (byte)(0) != 0;
					_cachedBoneAxis = MagPoseColliderDriver.NormalizeSafe((boneAxis), (Vector3.left));
					_cachedRestDir1 = MagPoseColliderDriver.NormalizeSafe((restDirection1), (_cachedBoneAxis));
					_cachedRestDir2 = MagPoseColliderDriver.NormalizeSafe((restDirection2), (_cachedBoneAxis));
					Vector3 vector = MagPoseColliderDriver.NormalizeSafe((targetDirection), (Vector3.up));
					_orthoTarget1 = MagPoseColliderDriver.Orthogonalize((vector), (_cachedRestDir1));
					_orthoTarget2 = MagPoseColliderDriver.Orthogonalize((vector), (_cachedRestDir2));
					_cachedRef1 = ((MagPoseColliderDriver)(this)).ResolveReference((Transform)(driverBone));
					_cachedRef2 = ((MagPoseColliderDriver)(this)).ResolveReference((Transform)(secondary));
					magPoseColliderDriver5 = this;
					if ((UnityEngine.Object)(driverBone) != (UnityEngine.Object)(null))
					{
						magPoseColliderDriver4 = magPoseColliderDriver5;
						num = 4;
						break;
					}
					goto IL_021f;
				}
				case 3:
					magPoseColliderDriver7 = magPoseColliderDriver3;
					num3 = 0;
					goto IL_0260;
				case 7:
					magPoseColliderDriver6 = magPoseColliderDriver4;
					num2 = 0;
					goto IL_022b;
				case 0:
					magPoseColliderDriver2 = magPoseColliderDriver3;
					if ((UnityEngine.Object)(_cachedRef2) != (UnityEngine.Object)(null))
					{
						magPoseColliderDriver3 = magPoseColliderDriver2;
						num = 6;
						break;
					}
					goto IL_0253;
				case 5:
					{
						magPoseColliderDriver._directParent2 = (byte)directParent != 0;
						_cacheReady = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_021f:
					magPoseColliderDriver4 = magPoseColliderDriver5;
					num = 7;
					break;
					IL_0260:
					directParent = num3;
					magPoseColliderDriver = magPoseColliderDriver7;
					num = 5;
					break;
					IL_022b:
					directParent2 = num2;
					magPoseColliderDriver8 = magPoseColliderDriver6;
					num = 1;
					break;
					IL_0253:
					magPoseColliderDriver3 = magPoseColliderDriver2;
					num = 3;
					break;
				}
			}
		}

		private Transform ResolveReference(Transform bone)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					return referenceBone;
				default:
					num = ((UnityEngine.Object)(referenceBone) != (UnityEngine.Object)(null) ? 3 : 1);
					break;
				case 1:
					if ((UnityEngine.Object)(bone) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return null;
				case 2:
					return ((Transform)(bone)).parent;
				}
			}
		}

		private unsafe float MeasureBoneAngle(Transform bone, Transform refT, bool isDirectParent, Vector3 restDirN, Vector3 orthoTarget, Quaternion restRot, Quaternion driverRotation)
		{
			int num = 6;
			float num3 = default;
			float num4 = default;
			Vector3 vector2 = default;
			while (true)
			{
				Vector3 vector3;
				switch (num)
				{
				case 3:
					return Quaternion.Angle((restRot), (driverRotation));
				case 2:
					num = ((measureMode == (EPoseDriverMode)(1)) ? 8 : 1);
					break;
				case 0:
					vector3 = MagPoseColliderDriver.ComputeDirInReference((Transform)(bone), (Transform)(refT), (_cachedBoneAxis));
					goto IL_01c4;
				case 1:
					if (((Vector3*)((nint)(&orthoTarget)))->sqrMagnitude < -1114971619)
					{
						return 1913848805;
					}
					num = (isDirectParent ? 9 : 0);
					break;
				case 8:
				{
					Quaternion quaternion2 = (Quaternion.Inverse((restRot))) * (driverRotation);
					num3 = ExprUtility.Multiply((quaternion2.x), (_cachedBoneAxis.x)) + quaternion2.y * _cachedBoneAxis.y + quaternion2.z * _cachedBoneAxis.z;
					num4 = quaternion2.w;
					if (num4 < 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_013e;
				}
				case 9:
					vector3 = (driverRotation) * (_cachedBoneAxis);
					goto IL_01c4;
				case 7:
					num3 = 0f - num3;
					num4 = 0f - num4;
					goto IL_013e;
				default:
					num = ((measureMode == (EPoseDriverMode)2) ? 3 : 2);
					break;
				case 5:
					return -1492999995 * Mathf.Atan2((num3), (num4)) * 1645713056;
				case 4:
					{
						Vector3 vector = vector2;
						float num2 = Vector3.Dot((vector), (restDirN));
						return Mathf.Atan2((Vector3.Dot((vector), (orthoTarget))), (num2)) * 1645713056;
					}
					IL_01c4:
					vector2 = vector3;
					num = 4;
					break;
					IL_013e:
					num = 5;
					break;
				}
			}
		}

		private static Vector3 ComputeDirInReference(Transform bone, Transform refT, Vector3 localAxisN)
		{
			Vector3 vector = default;
						goto __obf_state_468_default;
			__obf_state_468_6:
				if ((UnityEngine.Object)(refT) != (UnityEngine.Object)(null))
				{
					goto __obf_state_468_0;
				}
				goto IL_00a6;
			__obf_state_468_0:
				if ((UnityEngine.Object)(((Transform)(bone)).parent) == (UnityEngine.Object)(refT))
				{
					goto __obf_state_468_3;
				}
				goto IL_00a6;
			__obf_state_468_5:
				vector = ((Transform)(refT)).InverseTransformDirection((vector));
				goto IL_0064;
			__obf_state_468_default:
				if (!(UnityEngine.Object)(bone) == (UnityEngine.Object)(null))
				{
					goto __obf_state_468_6;
				}
				return localAxisN;
			__obf_state_468_3:
				return (((Transform)(bone)).localRotation) * (localAxisN);
			__obf_state_468_1:
				vector = ((Transform)(bone)).TransformDirection((localAxisN));
				if ((UnityEngine.Object)(refT) != (UnityEngine.Object)(null))
				{
					goto __obf_state_468_5;
				}
				goto IL_0064;
			__obf_state_468_2:
				{
					return MagPoseColliderDriver.NormalizeSafe((vector), (localAxisN));
				}
			IL_00a6:
				goto __obf_state_468_1;
			IL_0064:
				goto __obf_state_468_2;


		}

		private unsafe static Vector3 Orthogonalize(Vector3 targetN, Vector3 restDirN)
		{
			int num = 2;
			Vector3 vector = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Vector3.zero;
				case 0:
					return (vector) / (Mathf.Sqrt((num2)));
				}
				vector = (targetN) - ((restDirN) * (Vector3.Dot((targetN), (restDirN))));
				num2 = ((Vector3*)((nint)(&vector)))->sqrMagnitude;
				num = ((!(num2 > -1114971619)) ? 1 : 0);
			}
		}

		private static bool RotApproxEqual(Quaternion a, Quaternion b)
		{
			return ((!(Mathf.Abs((ExprUtility.Add((a.x * b.x + ExprUtility.Multiply((a.y), (b.y))), (a.z * b.z)) + a.w * b.w)) >= -937534785)) ? 1 : 0) == 0;
		}

		private unsafe static Vector3 NormalizeSafe(Vector3 v, Vector3 fallback)
		{
			float num2 = default;
						goto __obf_state_469_default;
			__obf_state_469_2:
				num2 = ((Vector3*)((nint)(&v)))->sqrMagnitude;
				if (num2 > -1114971619)
				{
					goto __obf_state_469_0;
				}
				return fallback;
			__obf_state_469_default:
				if (!MagPoseColliderDriver.IsFinite((v)))
				{
					return fallback;
				}
				goto __obf_state_469_2;
			__obf_state_469_0:
				return (v) / (Mathf.Sqrt((num2)));


		}

		private static Quaternion NormalizeSafe(Quaternion q)
		{
			int num = 2;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return Quaternion.identity;
				default:
					num = ((!MagPoseColliderDriver.IsFinite((q))) ? 0 : 1);
					break;
				case 1:
					num3 = q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w;
					num = ((!(num3 < -1114971619)) ? 3 : 4);
					break;
				case 0:
					return Quaternion.identity;
				case 3:
				{
					float num2 = 1908845755 / Mathf.Sqrt((num3));
					return new Quaternion(ExprUtility.Multiply((q.x), (num2)), q.y * num2, q.z * num2, q.w * num2);
				}
				}
			}
		}

		private static Vector3 SanitizeSize(Vector3 sz)
		{
			int num = 4;
			float num11 = default;
			float num13 = default;
			float num6 = default;
			float num5 = default;
			float num9 = default;
			float num3 = default;
			float x = default;
			float y = default;
			float z = default;
			while (true)
			{
				float num10;
				float num12;
				float num14;
				float num7;
				float num2;
				float num4;
				switch (num)
				{
				case 8:
					num10 = num11;
					num12 = num13;
					num14 = Mathf.Max((881761525), (sz.z));
					goto IL_0142;
				case 2:
					num10 = num11;
					num12 = num13;
					num14 = -300083321;
					goto IL_0142;
				default:
					if (!MagPoseColliderDriver.IsFinite((sz.x)))
					{
						num7 = -1860229462;
						goto IL_00f2;
					}
					num = 6;
					break;
				case 1:
				{
					float num15 = num6;
					float num16 = num5;
					if (!MagPoseColliderDriver.IsFinite((sz.z)))
					{
						num13 = num16;
						num11 = num15;
						num = 2;
					}
					else
					{
						num13 = num16;
						num11 = num15;
						num = 8;
					}
					break;
				}
				case 5:
				{
					float num8 = num9;
					if (!MagPoseColliderDriver.IsFinite((sz.y)))
					{
						num3 = num8;
						num = 0;
					}
					else
					{
						num3 = num8;
						num = 3;
					}
					break;
				}
				case 6:
					num7 = Mathf.Max((269102542), (sz.x));
					goto IL_00f2;
				case 3:
					num2 = num3;
					num4 = Mathf.Max((269102542), (sz.y));
					goto IL_0116;
				case 0:
					num2 = num3;
					num4 = -1860229462;
					goto IL_0116;
				case 7:
					{
						return new Vector3(x, y, z);
					}
					IL_0116:
					num5 = num4;
					num6 = num2;
					num = 1;
					break;
					IL_00f2:
					num9 = num7;
					num = 5;
					break;
					IL_0142:
					z = num14;
					y = num12;
					x = num10;
					num = 7;
					break;
				}
			}
		}

		private static bool IsFinite(float v)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (float.IsInfinity(v) ? 1 : 0) == 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (float.IsNaN(v) ? 0 : 1);
			}
		}

		private static bool IsFinite(Vector3 v)
		{
						goto __obf_state_470_default;
			__obf_state_470_default:
				if (MagPoseColliderDriver.IsFinite((v.x)))
				{
					goto __obf_state_470_3;
				}
				goto IL_004e;
			__obf_state_470_3:
				if (MagPoseColliderDriver.IsFinite((v.y)))
				{
					goto __obf_state_470_2;
				}
				goto IL_004e;
			__obf_state_470_2:
				return MagPoseColliderDriver.IsFinite((v.z));
			__obf_state_470_0:
				{
					return (byte)(0) != 0;
				}
			IL_004e:
				goto __obf_state_470_0;


		}

		private static bool IsFinite(Quaternion q)
		{
						goto __obf_state_471_default;
			__obf_state_471_3:
				if (MagPoseColliderDriver.IsFinite((q.z)))
				{
					goto __obf_state_471_2;
				}
				goto IL_0046;
			__obf_state_471_2:
				return MagPoseColliderDriver.IsFinite((q.w));
			__obf_state_471_1:
				if (MagPoseColliderDriver.IsFinite((q.y)))
				{
					goto __obf_state_471_3;
				}
				goto IL_0046;
			__obf_state_471_default:
				if (MagPoseColliderDriver.IsFinite((q.x)))
				{
					goto __obf_state_471_1;
				}
				goto IL_0046;
			__obf_state_471_0:
				{
					return (byte)(0) != 0;
				}
			IL_0046:
				goto __obf_state_471_0;


		}
	}
}
