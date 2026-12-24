namespace VGame.Mono.MagCloth
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(100095)]
	public sealed class MagPoseBoneDriver : MonoBehaviour
	{
		private struct PoseRotationCache
		{
			private Transform _first;

			private Transform _second;

			private Quaternion _firstRotation;

			private Quaternion _secondRotation;

			public Quaternion ReadLocal(Transform bone)
			{
				int num = 1;
				Quaternion quaternion2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						_second = bone;
						_secondRotation = quaternion2;
						break;
					case 2:
						return _firstRotation;
					case 7:
						num = (((object)bone == _second) ? 5 : 4);
						continue;
					case 4:
						quaternion2 = ((Transform)(bone)).localRotation;
						num = (((object)_first == null) ? 0 : 6);
						continue;
					default:
						num = (((object)bone != _first) ? 7 : 2);
						continue;
					case 0:
						_first = bone;
						_firstRotation = quaternion2;
						break;
					case 6:
						if ((object)_second == null)
						{
							num = 3;
							continue;
						}
						break;
					case 5:
						return _secondRotation;
					}
					break;
				}
				return quaternion2;
			}
		}

		private struct BoneRuntimeSlot
		{
			public Transform bone;

			public Vector3 restPos;

			public Quaternion restRot;

			public Vector3 restScale;

			public bool everDrivesPos;

			public bool everDrivesRot;

			public bool everDrivesScale;

			public Vector3 accPos;

			public Quaternion accRot;

			public Vector3 accScale;

			public bool touchedPos;

			public bool touchedRot;

			public bool touchedScale;

			public bool wasPosApplied;

			public bool wasRotApplied;

			public bool wasScaleApplied;
		}

		private struct RuleRuntimeCache
		{
			public PoseBoneRule source;

			public Transform driver;

			public Transform reference;

			public Vector3 boneAxisN;

			public Vector3 restDirN;

			public Vector3 orthoTarget;

			public Transform refBone;

			public bool isDirectParent;

			public bool hasLastPose;

			public Quaternion lastDriverRot;

			public Quaternion lastRefWorldRot;

			public int[] targetSlotIndices;
		}

		private const float WeightEpsilon = 0.0001f;

		private const float DirSqrEpsilon = 1E-06f;

		private const float RotDotThreshold = 0.9999999f;

		public List<PoseBoneRule> rules = new List<PoseBoneRule>();

		[NonSerialized]
		private BoneRuntimeSlot[] _boneSlots = Array.Empty<BoneRuntimeSlot>();

		[NonSerialized]
		private RuleRuntimeCache[] _ruleCaches = Array.Empty<RuleRuntimeCache>();

		[NonSerialized]
		private bool _cacheReady;

		[NonSerialized]
		private bool _wasActive;

		private void Awake()
		{
			((MagPoseBoneDriver)(this)).SanitizeAndEnsureDefaults();
			((MagPoseBoneDriver)(this)).InvalidateCache();
		}

		private void OnEnable()
		{
			((MagPoseBoneDriver)(this)).SanitizeAndEnsureDefaults();
			((MagPoseBoneDriver)(this)).InvalidateCache();
		}

		private void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MagPoseBoneDriver)(this)).ResetToRest((((byte)(1))) != 0);
					return;
				}
				if (_wasActive)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnValidate()
		{
			((MagPoseBoneDriver)(this)).SanitizeAndEnsureDefaults();
			((MagPoseBoneDriver)(this)).InvalidateCache();
		}

		private void LateUpdate()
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
					((MagPoseBoneDriver)(this)).EvaluateNow((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void InvalidateCache()
		{
			_cacheReady = (byte)(0) != 0;
		}

		public unsafe void EvaluateNow(bool force = false)
		{
			int num = 22;
			PoseBoneRule poseBoneRule2 = default;
			int num9 = default;
			int num12 = default;
			int[] targetSlotIndices = default;
			int num5 = default;
			PoseBoneRule poseBoneRule = default;
			int num6 = default;
			Transform bone = default;
			ref BoneRuntimeSlot reference2 = default;
			ref RuleRuntimeCache reference = default;
			ref BoneRuntimeSlot reference3 = default;
			int num4 = default;
			DrivenBoneTarget drivenBoneTarget = default;
			PoseRotationCache poseRotationCache = default;
			bool flag = default;
			int num8 = default;
			int count = default;
			int num7 = default;
			float lastWeight = default;
			float num3 = default;
			float num2 = default;
			bool flag2 = default;
			int num11 = default;
			Quaternion quaternion3 = default;
			Quaternion quaternion4 = default;
			while (true)
			{
				int num10;
				Quaternion quaternion2;
				switch (num)
				{
				case 26:
					((MagPoseBoneDriver)(this)).ResetToRest((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0be6;
				case 51:
					poseBoneRule2 = rules[num9];
					if (poseBoneRule2 != null)
					{
						num = 0;
						break;
					}
					goto IL_0534;
				case 45:
					num12 = Mathf.Min((poseBoneRule2.targets.Count), (targetSlotIndices.Length));
					num5 = 0;
					goto IL_0510;
				case 53:
					if (poseBoneRule.targets.Count == 0)
					{
						goto IL_02b4;
					}
					num = 37;
					break;
				case 0:
					if (poseBoneRule2.enabled)
					{
						num = 24;
						break;
					}
					goto IL_0534;
				case 57:
					num = ((num6 < _boneSlots.Length) ? 55 : 40);
					break;
				case 66:
					((Transform)(bone)).localRotation = (reference2.restRot);
					reference2.wasRotApplied = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0c42;
				case 55:
					reference2 = ref _boneSlots[num6];
					bone = reference2.bone;
					if (!(UnityEngine.Object)(bone) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_051c;
				case 10:
					num6 = 0;
					goto IL_0ced;
				case 76:
					reference.hasLastPose = (byte)(0) != 0;
					if (poseBoneRule != null)
					{
						num = 43;
						break;
					}
					goto IL_0a56;
				case 15:
					if (reference2.touchedPos)
					{
						num = 77;
						break;
					}
					goto IL_0712;
				case 69:
					reference3 = ref _boneSlots[num4];
					if (drivenBoneTarget.drivePosition)
					{
						num = 72;
						break;
					}
					goto IL_01d4;
				case 12:
					num10 = (((uint)poseBoneRule.measureMode > (uint)(0)) ? 1 : 0);
					goto IL_0ee7;
				case 29:
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0510;
				case 25:
					((MagPoseBoneDriver)(this)).ResetToRest((((byte)(1))) != 0);
					return;
				case 49:
					poseRotationCache = default;
					flag = (byte)(0) != 0;
					num8 = 0;
					goto IL_02c0;
				case 23:
					if (reference2.wasRotApplied)
					{
						num = 48;
						break;
					}
					goto IL_0c42;
				case 14:
					if (MagPoseBoneDriver.IsFinite((reference2.accScale)))
					{
						num = 39;
						break;
					}
					goto IL_0551;
				case 31:
					if (num8 < count)
					{
						num = 46;
					}
					else
					{
						num = (flag ? 27 : 62);
					}
					break;
				case 67:
				{
					ref BoneRuntimeSlot reference4 = ref _boneSlots[num7];
					reference4.accPos = reference4.restPos;
					reference4.accRot = reference4.restRot;
					reference4.accScale = reference4.restScale;
					reference4.touchedPos = (byte)(0) != 0;
					reference4.touchedRot = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					reference4.touchedScale = (byte)(0) != 0;
					num7 += 1;
					goto IL_0abf;
				}
				case 72:
				{
					ref Vector3 accPos = ref reference3.accPos;
					accPos = (accPos) + ((drivenBoneTarget.positionOffset) * (lastWeight));
					reference3.touchedPos = (byte)(1) != 0;
					goto IL_01d4;
				}
				case 44:
					if (poseBoneRule.targets != null)
					{
						num = 53;
						break;
					}
					goto IL_02b4;
				case 5:
					if (reference2.touchedScale)
					{
						num = 14;
						break;
					}
					goto IL_0551;
				case 8:
					if (num3 > 240918158)
					{
						num = 17;
						break;
					}
					goto IL_0a56;
				case 74:
					num4 = targetSlotIndices[num5];
					if ((uint)num4 < (uint)_boneSlots.Length)
					{
						num = 64;
						break;
					}
					goto IL_07af;
				case 58:
					((Transform)(bone)).localPosition = (reference2.accPos);
					reference2.wasPosApplied = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_071e;
				case 2:
					if (_boneSlots.Length == 0)
					{
						return;
					}
					num = 49;
					break;
				case 11:
					reference.hasLastPose = (byte)(1) != 0;
					num2 = MagPoseBoneDriver.MeasureRuleAngle((PoseBoneRule)(poseBoneRule), ref reference);
					if (!float.IsNaN(num2))
					{
						num = 28;
						break;
					}
					goto IL_0dfd;
				case 38:
					if (!MagPoseBoneDriver.RotApproxEqual((((Transform)(reference.refBone)).rotation), (reference.lastRefWorldRot)))
					{
						goto IL_0bda;
					}
					goto IL_0e63;
				case 32:
					((Transform)(bone)).localPosition = (reference2.restPos);
					reference2.wasPosApplied = (byte)(0) != 0;
					goto IL_071e;
				case 21:
					if (reference2.wasScaleApplied)
					{
						num = 9;
						break;
					}
					goto IL_051c;
				case 71:
				{
					Quaternion quaternion5 = Quaternion.SlerpUnclamped((Quaternion.identity), (drivenBoneTarget.rotationOffset), (lastWeight));
					reference3.accRot = (reference3.accRot) * (quaternion5);
					reference3.touchedRot = (byte)(1) != 0;
					goto IL_0e31;
				}
				case 60:
					reference.lastRefWorldRot = ((Transform)(reference.refBone)).rotation;
					goto IL_0973;
				case 36:
					lastWeight = poseBoneRule2.lastWeight;
					targetSlotIndices = _ruleCaches[num9].targetSlotIndices;
					if (targetSlotIndices != null)
					{
						num = 45;
						break;
					}
					goto IL_0534;
				case 48:
					if (MagPoseBoneDriver.IsFinite((reference2.restRot)))
					{
						num = 66;
						break;
					}
					goto IL_0c42;
				case 79:
					num10 = 1;
					goto IL_0ee7;
				case 68:
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02c0;
				case 35:
					if ((UnityEngine.Object)(reference.refBone) != (UnityEngine.Object)(null))
					{
						num = 60;
						break;
					}
					goto IL_0973;
				case 19:
					flag2 = (byte)num11 != 0;
					num = (flag2 ? 30 : 47);
					break;
				case 82:
					if (MagPoseBoneDriver.IsFinite((reference2.accRot)))
					{
						num = 42;
						break;
					}
					goto IL_0eb5;
				case 1:
					reference.lastDriverRot = quaternion3;
					if (!flag2)
					{
						num = 35;
						break;
					}
					goto IL_0973;
				case 73:
					if (!(UnityEngine.Object)(reference.refBone) == (UnityEngine.Object)(null))
					{
						num = 38;
						break;
					}
					goto IL_0e63;
				case 70:
					if (num5 >= num12)
					{
						goto IL_0534;
					}
					num = 74;
					break;
				case 63:
					if (_wasActive)
					{
						num = 26;
						break;
					}
					goto IL_0be6;
				case 6:
					if (reference2.touchedRot)
					{
						num = 82;
						break;
					}
					goto IL_0eb5;
				case 61:
					num9 = ExprUtility.Add((num9), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0c5c;
				case 13:
				{
					ref Vector3 accScale = ref reference3.accScale;
					accScale = (accScale) + ((drivenBoneTarget.scaleOffset) * (lastWeight));
					reference3.touchedScale = (byte)(1) != 0;
					goto IL_07af;
				}
				case 18:
					((Transform)(bone)).localScale = (reference2.restScale);
					reference2.wasScaleApplied = (byte)(0) != 0;
					goto IL_051c;
				case 77:
					if (MagPoseBoneDriver.IsFinite((reference2.accPos)))
					{
						num = 58;
						break;
					}
					goto IL_0712;
				case 4:
					if (MagPoseBoneDriver.IsFinite((reference2.restPos)))
					{
						num = 32;
						break;
					}
					goto IL_071e;
				case 62:
					if (_wasActive)
					{
						num = 25;
						break;
					}
					return;
				case 56:
					if (poseBoneRule.enabled)
					{
						num = 54;
						break;
					}
					goto IL_02b4;
				case 43:
					poseBoneRule.lastWeight = 1913848805;
					poseBoneRule.lastAngleDeg = 1913848805;
					goto IL_0a56;
				case 41:
					((MagPoseBoneDriver)(this)).RebuildCache();
					goto IL_0c74;
				case 20:
					num3 = poseBoneRule.lastWeight;
					goto IL_0825;
				case 3:
					((MagPoseBoneDriver)(this)).InvalidateCache();
					return;
				case 9:
					if (MagPoseBoneDriver.IsFinite((reference2.restScale)))
					{
						num = 18;
						break;
					}
					goto IL_051c;
				case 24:
					if (!(poseBoneRule2.lastWeight <= 240918158))
					{
						num = 59;
						break;
					}
					goto IL_0534;
				case 46:
					poseBoneRule = rules[num8];
					reference = ref _ruleCaches[num8];
					if (poseBoneRule != null)
					{
						num = 56;
						break;
					}
					goto IL_02b4;
				case 47:
					quaternion2 = ((Transform)(poseBoneRule.driverBone)).rotation;
					goto IL_0ef5;
				case 7:
					num9 = 0;
					goto IL_0c5c;
				case 27:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0abf;
				case 65:
					if (!MagPoseBoneDriver.RotApproxEqual((quaternion3), (reference.lastDriverRot)))
					{
						goto IL_0bda;
					}
					if (!flag2)
					{
						num = 73;
						break;
					}
					goto IL_0e63;
				case 84:
					if (drivenBoneTarget.driveRotation)
					{
						num = 71;
						break;
					}
					goto IL_0e31;
				case 83:
					if (drivenBoneTarget.driveScale)
					{
						num = 13;
						break;
					}
					goto IL_07af;
				case 81:
					num = ((num9 >= count) ? 10 : 51);
					break;
				case 78:
					quaternion3 = quaternion4;
					if (!force)
					{
						num = 34;
						break;
					}
					goto IL_0bda;
				default:
					if (rules != null)
					{
						num = 50;
						break;
					}
					goto IL_0d2c;
				case 54:
					if (!(UnityEngine.Object)(poseBoneRule.driverBone) == (UnityEngine.Object)(null))
					{
						num = 44;
						break;
					}
					goto IL_02b4;
				case 28:
					if (!float.IsInfinity(num2))
					{
						goto IL_0c68;
					}
					goto IL_0dfd;
				case 59:
					if (poseBoneRule2.targets != null)
					{
						num = 36;
						break;
					}
					goto IL_0534;
				case 16:
					num = ((num7 < _boneSlots.Length) ? 67 : 7);
					break;
				case 39:
					((Transform)(bone)).localScale = (reference2.accScale);
					reference2.wasScaleApplied = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_051c;
				case 30:
					quaternion2 = ((MagPoseBoneDriver.PoseRotationCache*)((nint)(&poseRotationCache)))->ReadLocal((Transform)(poseBoneRule.driverBone));
					goto IL_0ef5;
				case 33:
					if (reference2.wasPosApplied)
					{
						num = 4;
						break;
					}
					goto IL_071e;
				case 75:
					num6 += 1;
					goto IL_0ced;
				case 42:
					((Transform)(bone)).localRotation = (MagPoseBoneDriver.NormalizeSafe((reference2.accRot)));
					reference2.wasRotApplied = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0c42;
				case 80:
					count = rules.Count;
					if (!((MagPoseBoneDriver)(this)).CacheMatchesBindings())
					{
						num = 41;
						break;
					}
					goto IL_0c74;
				case 37:
					num = ((!reference.isDirectParent) ? 12 : 79);
					break;
				case 64:
					drivenBoneTarget = poseBoneRule2.targets[num5];
					if (drivenBoneTarget != null)
					{
						num = 69;
						break;
					}
					goto IL_07af;
				case 50:
					if (rules.Count != 0)
					{
						num = 80;
						break;
					}
					goto IL_0d2c;
				case 34:
					if (reference.hasLastPose)
					{
						num = 65;
						break;
					}
					goto IL_0bda;
				case 52:
					poseBoneRule.lastAngleDeg = num2;
					num3 = (poseBoneRule.lastWeight = MagPoseBoneDriver.ComputeRuleWeight((num2), (poseBoneRule.startAngle), (poseBoneRule.fullAngle), ((poseBoneRule.useSmoothStep ? ((byte)1) : ((byte)0))) != 0));
					goto IL_0825;
				case 17:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0a56;
				case 40:
					{
						_wasActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_0510:
					num = 70;
					break;
					IL_07af:
					num = 29;
					break;
					IL_051c:
					num = 75;
					break;
					IL_0c42:
					num = 5;
					break;
					IL_0abf:
					num = 16;
					break;
					IL_0d2c:
					num = 63;
					break;
					IL_0be6:
					num = 3;
					break;
					IL_0534:
					num = 61;
					break;
					IL_0ef5:
					quaternion4 = quaternion2;
					num = 78;
					break;
					IL_0551:
					num = 21;
					break;
					IL_0825:
					num = 8;
					break;
					IL_0c74:
					num = 2;
					break;
					IL_02c0:
					num = 31;
					break;
					IL_0c5c:
					num = 81;
					break;
					IL_0ee7:
					num11 = num10;
					num = 19;
					break;
					IL_02b4:
					num = 76;
					break;
					IL_01d4:
					num = 84;
					break;
					IL_0eb5:
					num = 23;
					break;
					IL_0712:
					num = 33;
					break;
					IL_0a56:
					num = 68;
					break;
					IL_0973:
					num = 11;
					break;
					IL_0e31:
					num = 83;
					break;
					IL_0e63:
					num = 20;
					break;
					IL_0bda:
					num = 1;
					break;
					IL_0ced:
					num = 57;
					break;
					IL_0dfd:
					num2 = 1913848805;
					goto IL_0c68;
					IL_0c68:
					num = 52;
					break;
					IL_071e:
					num = 6;
					break;
				}
			}
		}

		public void ResetToRest(bool onlyApplied = false)
		{
			int num;
			if (!onlyApplied)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_00b7;
			IL_00b7:
			num = 20;
			goto IL_000c;
			IL_000c:
			int num14 = default;
			ref BoneRuntimeSlot reference = default;
			int num8 = default;
			int num6 = default;
			bool flag2 = default;
			int num7 = default;
			int num4 = default;
			int num2 = default;
			int num16 = default;
			int num11 = default;
			bool flag4 = default;
			int num12 = default;
			int num3 = default;
			while (true)
			{
				int num13;
				bool flag5;
				int num9;
				bool flag3;
				bool flag;
				switch (num)
				{
				default:
					if (!((MagPoseBoneDriver)(this)).CacheMatchesBindings())
					{
						num = 0;
						continue;
					}
					break;
				case 21:
					num13 = num14;
					flag5 = reference.wasRotApplied;
					goto IL_04da;
				case 0:
					((MagPoseBoneDriver)(this)).RebuildCache();
					break;
				case 28:
					if (MagPoseBoneDriver.IsFinite((reference.restScale)))
					{
						num = 17;
						continue;
					}
					goto IL_04a4;
				case 22:
					num9 = num8;
					flag3 = reference.everDrivesScale;
					goto IL_0506;
				case 2:
					if (MagPoseBoneDriver.IsFinite((reference.restRot)))
					{
						num = 12;
						continue;
					}
					goto IL_0361;
				case 19:
				{
					int num5 = num6;
					flag2 = (byte)num7 != 0;
					if (!onlyApplied)
					{
						num8 = num5;
						num = 22;
					}
					else
					{
						num8 = num5;
						num = 26;
					}
					continue;
				}
				case 17:
					((Transform)(reference.bone)).localScale = (reference.restScale);
					goto IL_04a4;
				case 30:
					num4 += 1;
					goto IL_01f0;
				case 27:
					num = ((num4 < _boneSlots.Length) ? 1 : 4);
					continue;
				case 14:
					flag = reference.everDrivesPos;
					goto IL_04b0;
				case 15:
					((Transform)(reference.bone)).localPosition = (reference.restPos);
					goto IL_035c;
				case 7:
					if (MagPoseBoneDriver.IsFinite((reference.restPos)))
					{
						num = 15;
						continue;
					}
					goto IL_035c;
				case 13:
					num2 = 0;
					goto IL_0369;
				case 3:
				{
					int num15 = num16;
					if (!onlyApplied)
					{
						num14 = num15;
						num = 23;
					}
					else
					{
						num14 = num15;
						num = 21;
					}
					continue;
				}
				case 20:
					num4 = 0;
					goto IL_01f0;
				case 23:
					num13 = num14;
					flag5 = reference.everDrivesRot;
					goto IL_04da;
				case 11:
					if (rules != null)
					{
						num = 13;
						continue;
					}
					goto IL_00a3;
				case 29:
				{
					int num10 = num11;
					flag4 = (byte)num12 != 0;
					if (num10 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_035c;
				}
				case 9:
					if (num2 >= rules.Count)
					{
						goto IL_00a3;
					}
					num = 8;
					continue;
				case 5:
					_ruleCaches[num3].hasLastPose = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01e4;
				case 26:
					num9 = num8;
					flag3 = reference.wasScaleApplied;
					goto IL_0506;
				case 4:
					num3 = 0;
					goto IL_01e4;
				case 1:
					reference = ref _boneSlots[num4];
					if ((UnityEngine.Object)(reference.bone) == (UnityEngine.Object)(null))
					{
						goto IL_020e;
					}
					if (!onlyApplied)
					{
						num = 14;
						continue;
					}
					flag = reference.wasPosApplied;
					goto IL_04b0;
				case 18:
					num = ((num3 < _ruleCaches.Length) ? 5 : 11);
					continue;
				case 16:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0369;
				case 10:
					rules[num2].lastWeight = 1913848805;
					rules[num2].lastAngleDeg = 1913848805;
					goto IL_01d8;
				case 8:
					if (rules[num2] != null)
					{
						num = 10;
						continue;
					}
					goto IL_01d8;
				case 24:
					reference.wasPosApplied = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					reference.wasRotApplied = (byte)(0) != 0;
					reference.wasScaleApplied = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_020e;
				case 12:
					((Transform)(reference.bone)).localRotation = (reference.restRot);
					goto IL_0361;
				case 25:
					{
						_wasActive = (byte)(0) != 0;
						return;
					}
					IL_01d8:
					num = 16;
					continue;
					IL_01f0:
					num = 27;
					continue;
					IL_04a4:
					num = 24;
					continue;
					IL_020e:
					num = 30;
					continue;
					IL_01e4:
					num = 18;
					continue;
					IL_00a3:
					num = 25;
					continue;
					IL_0361:
					if (flag4)
					{
						num = 28;
						continue;
					}
					goto IL_04a4;
					IL_04da:
					num7 = (flag5 ? 1 : 0);
					num6 = num13;
					num = 19;
					continue;
					IL_0369:
					num = 9;
					continue;
					IL_035c:
					if (flag2)
					{
						num = 2;
						continue;
					}
					goto IL_0361;
					IL_0506:
					num12 = (flag3 ? 1 : 0);
					num11 = num9;
					num = 29;
					continue;
					IL_04b0:
					num16 = (flag ? 1 : 0);
					num = 3;
					continue;
				}
				break;
			}
			goto IL_00b7;
		}

		private void RestoreAppliedSlots()
		{
			int num = 0;
			ref BoneRuntimeSlot reference = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (reference.wasRotApplied)
					{
						num = 10;
						break;
					}
					goto IL_01ba;
				case 7:
					if (MagPoseBoneDriver.IsFinite((reference.restPos)))
					{
						num = 12;
						break;
					}
					goto IL_0247;
				case 13:
					((Transform)(reference.bone)).localRotation = (reference.restRot);
					goto IL_01ba;
				case 1:
					num = ((num2 < _boneSlots.Length) ? 2 : 9);
					break;
				case 4:
					if (reference.wasScaleApplied)
					{
						num = 14;
						break;
					}
					goto IL_023c;
				case 8:
					num2 += 1;
					goto IL_019f;
				case 2:
					reference = ref _boneSlots[num2];
					if (!(UnityEngine.Object)(reference.bone) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0179;
				case 12:
					((Transform)(reference.bone)).localPosition = (reference.restPos);
					goto IL_0247;
				case 10:
					if (MagPoseBoneDriver.IsFinite((reference.restRot)))
					{
						num = 13;
						break;
					}
					goto IL_01ba;
				default:
					num2 = 0;
					goto IL_019f;
				case 6:
					((Transform)(reference.bone)).localScale = (reference.restScale);
					goto IL_023c;
				case 11:
					if (reference.wasPosApplied)
					{
						num = 7;
						break;
					}
					goto IL_0247;
				case 14:
					if (MagPoseBoneDriver.IsFinite((reference.restScale)))
					{
						num = 6;
						break;
					}
					goto IL_023c;
				case 5:
					reference.wasPosApplied = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					reference.wasRotApplied = (byte)(0) != 0;
					reference.wasScaleApplied = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0179;
				case 9:
					{
						_wasActive = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return;
					}
					IL_0247:
					num = 3;
					break;
					IL_0179:
					num = 8;
					break;
					IL_019f:
					num = 1;
					break;
					IL_01ba:
					num = 4;
					break;
					IL_023c:
					num = 5;
					break;
				}
			}
		}

		private bool CacheMatchesBindings()
		{
			int num = 19;
			int num5 = default;
			List<DrivenBoneTarget> list = default;
			int num7 = default;
			int num12 = default;
			int num11 = default;
			ref RuleRuntimeCache reference = default;
			Transform transform = default;
			PoseBoneRule poseBoneRule = default;
			int[] targetSlotIndices = default;
			DrivenBoneTarget drivenBoneTarget2 = default;
			int num3 = default;
			object obj2 = default;
			int num2 = default;
			List<PoseBoneRule> list3 = default;
			int num16 = default;
			int num9 = default;
			int num10 = default;
			while (true)
			{
				int num14;
				int num15;
				int num6;
				int num8;
				object obj;
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 12:
					num14 = num5;
					num15 = list.Count;
					goto IL_04ca;
				case 21:
					num6 = num7;
					num8 = 0;
					goto IL_049a;
				case 20:
					if (num12 != num11)
					{
						goto IL_024a;
					}
					num = 8;
					break;
				case 23:
					if ((object)reference.refBone != null)
					{
						num = 28;
						break;
					}
					goto IL_00c8;
				case 7:
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 29;
						break;
					}
					goto IL_03af;
				case 9:
					if ((object)reference.reference == poseBoneRule.referenceBone && targetSlotIndices != null)
					{
						num = 24;
						break;
					}
					goto IL_040b;
				case 22:
					targetSlotIndices = reference.targetSlotIndices;
					if ((object)reference.driver == poseBoneRule.driverBone)
					{
						num = 9;
						break;
					}
					goto IL_040b;
				case 27:
					obj = drivenBoneTarget2.bone;
					goto IL_04f6;
				case 17:
					if (num3 < targetSlotIndices.Length)
					{
						num = 26;
						break;
					}
					goto IL_03a3;
				case 13:
					transform = (Transform)obj2;
					num = (((uint)num2 >= (uint)_boneSlots.Length) ? 7 : 15);
					break;
				case 10:
					obj = null;
					goto IL_04f6;
				case 0:
					num6 = num7;
					num8 = list3.Count;
					goto IL_049a;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 31:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_03e7;
				case 29:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num16 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03cf;
				case 18:
					num = ((num16 < _ruleCaches.Length) ? 5 : 14);
					break;
				case 5:
					poseBoneRule = rules[num16];
					reference = ref _ruleCaches[num16];
					if (reference.source != poseBoneRule)
					{
						num = 3;
						break;
					}
					if (poseBoneRule != null)
					{
						num = 22;
						break;
					}
					goto IL_03a3;
				case 33:
					num14 = num5;
					num15 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04ca;
				default:
					if (_cacheReady)
					{
						num = 4;
						break;
					}
					goto IL_024a;
				case 25:
					num16 += 1;
					goto IL_03cf;
				case 4:
				{
					int num13 = _ruleCaches.Length;
					List<PoseBoneRule> list2 = rules;
					if (list2 == null)
					{
						list3 = list2;
						num7 = num13;
						num = 21;
					}
					else
					{
						list3 = list2;
						num7 = num13;
						num = 0;
					}
					break;
				}
				case 28:
					if ((UnityEngine.Object)(reference.refBone) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00c8;
				case 11:
					if (num9 != num10)
					{
						goto IL_040b;
					}
					num = 16;
					break;
				case 16:
					if (!reference.isDirectParent)
					{
						num = 23;
						break;
					}
					goto IL_00c8;
				case 15:
					if ((object)_boneSlots[num2].bone != transform)
					{
						num = 6;
						break;
					}
					goto IL_03af;
				case 24:
				{
					int num4 = targetSlotIndices.Length;
					List<DrivenBoneTarget> targets = poseBoneRule.targets;
					if (targets == null)
					{
						list = targets;
						num5 = num4;
						num = 33;
					}
					else
					{
						list = targets;
						num5 = num4;
						num = 12;
					}
					break;
				}
				case 32:
					return (byte)(0) != 0;
				case 2:
					num3 = 0;
					goto IL_03e7;
				case 30:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 26:
				{
					num2 = targetSlotIndices[num3];
					DrivenBoneTarget drivenBoneTarget = poseBoneRule.targets[num3];
					if (drivenBoneTarget == null)
					{
						drivenBoneTarget2 = drivenBoneTarget;
						num = 10;
					}
					else
					{
						drivenBoneTarget2 = drivenBoneTarget;
						num = 27;
					}
					break;
				}
				case 14:
					{
						return (byte)(1) != 0;
					}
					IL_03a3:
					num = 25;
					break;
					IL_04f6:
					obj2 = obj;
					num = 13;
					break;
					IL_049a:
					num11 = num8;
					num12 = num6;
					num = 20;
					break;
					IL_040b:
					num = 32;
					break;
					IL_04ca:
					num10 = num15;
					num9 = num14;
					num = 11;
					break;
					IL_03af:
					num = 31;
					break;
					IL_00c8:
					num = 2;
					break;
					IL_03cf:
					num = 18;
					break;
					IL_03e7:
					num = 17;
					break;
					IL_024a:
					num = 30;
					break;
				}
			}
		}

		private void RebuildCache()
		{
			int num = 32;
			List<BoneRuntimeSlot> list7 = default;
			ref BoneRuntimeSlot reference13 = default;
			Vector3 restScale2 = default;
			BoneRuntimeSlot item = default;
			List<BoneRuntimeSlot> list5 = default;
			ref BoneRuntimeSlot reference11 = default;
			DrivenBoneTarget drivenBoneTarget = default;
			List<DrivenBoneTarget> list2 = default;
			int num2 = default;
			ref BoneRuntimeSlot reference5 = default;
			Vector3 restScale = default;
			ref RuleRuntimeCache reference8 = default;
			int[] targetSlotIndices = default;
			int num4 = default;
			PoseBoneRule poseBoneRule = default;
			int value2 = default;
			List<BoneRuntimeSlot> list = default;
			Dictionary<Transform, int> dictionary = default;
			BoneRuntimeSlot value = default;
			RuleRuntimeCache ruleRuntimeCache = default;
			MagPoseBoneDriver magPoseBoneDriver6 = default;
			ref RuleRuntimeCache reference2 = default;
			Transform transform = default;
			RuleRuntimeCache ruleRuntimeCache2 = default;
			int num9 = default;
			int num10 = default;
			List<PoseBoneRule> list3 = default;
			ref BoneRuntimeSlot reference4 = default;
			int num3 = default;
			int num8 = default;
			ref RuleRuntimeCache reference7 = default;
			ref RuleRuntimeCache reference10 = default;
			int isDirectParent = default;
			MagPoseBoneDriver magPoseBoneDriver4 = default;
			MagPoseBoneDriver magPoseBoneDriver2 = default;
			RuleRuntimeCache[] ruleCaches = default;
			MagPoseBoneDriver magPoseBoneDriver = default;
			BoneRuntimeSlot[] boneSlots = default;
			while (true)
			{
				List<BoneRuntimeSlot> list6;
				ref BoneRuntimeSlot reference12;
				Vector3 vector2;
				int num5;
				MagPoseBoneDriver magPoseBoneDriver5;
				RuleRuntimeCache[] array2;
				ref RuleRuntimeCache reference9;
				int num6;
				ref RuleRuntimeCache reference;
				int num7;
				MagPoseBoneDriver magPoseBoneDriver3;
				BoneRuntimeSlot[] array;
				ref RuleRuntimeCache reference6;
				int[] array3;
				ref BoneRuntimeSlot reference3;
				Vector3 vector;
				switch (num)
				{
				case 51:
				{
					List<BoneRuntimeSlot> list8 = list7;
					reference13.restScale = restScale2;
					list8.Add(item);
					goto IL_077b;
				}
				case 4:
					list6 = list5;
					reference12 = ref reference11;
					vector2 = drivenBoneTarget.restLocalScale;
					goto IL_08e2;
				default:
					if (_wasActive)
					{
						num = 17;
						break;
					}
					goto IL_027d;
				case 29:
					num5 = list2.Count;
					goto IL_0888;
				case 49:
					num2 += 1;
					goto IL_040b;
				case 8:
					reference5.restScale = restScale;
					goto IL_06b8;
				case 35:
					reference8.targetSlotIndices = targetSlotIndices;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014e;
				case 0:
					poseBoneRule = rules[num2];
					if (poseBoneRule != null)
					{
						num = 39;
						break;
					}
					goto IL_02a6;
				case 15:
				{
					value2 = list.Count;
					dictionary.Add(drivenBoneTarget.bone, value2);
					List<BoneRuntimeSlot> list4 = list;
					item = new BoneRuntimeSlot
					{
						bone = drivenBoneTarget.bone,
						restPos = drivenBoneTarget.restLocalPosition,
						restRot = MagPoseBoneDriver.NormalizeSafe((drivenBoneTarget.restLocalRotation))
					};
					if (!MagPoseBoneDriver.IsFinite((drivenBoneTarget.restLocalScale)))
					{
						reference11 = ref item;
						list5 = list4;
						num = 34;
					}
					else
					{
						reference11 = ref item;
						list5 = list4;
						num = 4;
					}
					break;
				}
				case 25:
					list[value2] = value;
					ruleRuntimeCache.targetSlotIndices[num4] = value2;
					goto IL_03e0;
				case 52:
					value.restRot = MagPoseBoneDriver.NormalizeSafe((drivenBoneTarget.restLocalRotation));
					goto IL_050e;
				case 18:
					((MagPoseBoneDriver)(this)).RestoreAppliedSlots();
					goto IL_027d;
				case 33:
					magPoseBoneDriver5 = magPoseBoneDriver6;
					array2 = Array.Empty<RuleRuntimeCache>();
					goto IL_0822;
				case 28:
					if (drivenBoneTarget.driveScale)
					{
						num = 11;
						break;
					}
					goto IL_055d;
				case 17:
					if (_boneSlots.Length != 0)
					{
						num = 18;
						break;
					}
					goto IL_027d;
				case 5:
					reference9 = ref reference2;
					num6 = ((UnityEngine.Object)(((Transform)(poseBoneRule.driverBone)).parent) == (UnityEngine.Object)(transform) ? 1 : 0);
					goto IL_085c;
				case 39:
				{
					poseBoneRule.lastWeight = 1913848805;
					poseBoneRule.lastAngleDeg = 1913848805;
					Vector3 vector3 = MagPoseBoneDriver.NormalizeSafe((poseBoneRule.boneAxis), (Vector3.left));
					Vector3 vector4 = MagPoseBoneDriver.NormalizeSafe((poseBoneRule.restDirection), (vector3));
					Vector3 vector5 = MagPoseBoneDriver.NormalizeSafe((poseBoneRule.targetDirection), (Vector3.up));
					transform = MagPoseBoneDriver.ResolveReference((PoseBoneRule)(poseBoneRule));
					ruleRuntimeCache2 = new RuleRuntimeCache
					{
						source = poseBoneRule,
						driver = poseBoneRule.driverBone,
						reference = poseBoneRule.referenceBone,
						boneAxisN = vector3,
						restDirN = vector4,
						orthoTarget = MagPoseBoneDriver.Orthogonalize((vector5), (vector4)),
						refBone = transform
					};
					reference = ref ruleRuntimeCache2;
					if ((UnityEngine.Object)(poseBoneRule.driverBone) != (UnityEngine.Object)(null))
					{
						reference2 = ref reference;
						num = 19;
						break;
					}
					goto IL_084e;
				}
				case 34:
					list6 = list5;
					reference12 = ref reference11;
					vector2 = Vector3.one;
					goto IL_08e2;
				case 40:
					num7 = 0;
					goto IL_07f8;
				case 53:
					ruleRuntimeCache.targetSlotIndices[num4] = -1;
					goto IL_03e0;
				case 11:
					if (!value.everDrivesScale)
					{
						num = 21;
						break;
					}
					goto IL_06b8;
				case 41:
					value = list[value2];
					if (drivenBoneTarget.drivePosition)
					{
						num = 43;
						break;
					}
					goto IL_0289;
				case 26:
					num4 += 1;
					goto IL_014e;
				case 2:
					if (!dictionary.TryGetValue(drivenBoneTarget.bone, out value2))
					{
						num = 15;
						break;
					}
					goto IL_077b;
				case 6:
					num9 = num10;
					if (num9 <= 0)
					{
						magPoseBoneDriver6 = this;
						num = 33;
					}
					else
					{
						magPoseBoneDriver6 = this;
						num = 10;
					}
					break;
				case 45:
					num = ((num2 >= num9) ? 20 : 0);
					break;
				case 13:
				{
					List<PoseBoneRule> list9 = rules;
					if (list9 == null)
					{
						list3 = list9;
						num = 40;
					}
					else
					{
						list3 = list9;
						num = 1;
					}
					break;
				}
				case 46:
					value.everDrivesScale = (byte)(1) != 0;
					goto IL_055d;
				case 10:
					magPoseBoneDriver5 = magPoseBoneDriver6;
					array2 = new RuleRuntimeCache[num9];
					goto IL_0822;
				case 16:
					value.everDrivesPos = (byte)(1) != 0;
					goto IL_0289;
				case 23:
					value.everDrivesRot = (byte)(1) != 0;
					goto IL_0569;
				case 9:
					drivenBoneTarget = poseBoneRule.targets[num4];
					if (drivenBoneTarget != null)
					{
						num = 7;
						break;
					}
					goto IL_02c0;
				case 21:
					if (!MagPoseBoneDriver.IsFinite((drivenBoneTarget.restLocalScale)))
					{
						reference4 = ref value;
						num = 38;
					}
					else
					{
						reference4 = ref value;
						num = 37;
					}
					break;
				case 42:
					num3 = num8;
					if (num3 <= 0)
					{
						reference7 = ref ruleRuntimeCache;
						num = 54;
					}
					else
					{
						reference7 = ref ruleRuntimeCache;
						num = 14;
					}
					break;
				case 1:
					num7 = list3.Count;
					goto IL_07f8;
				case 36:
				{
					reference10.isDirectParent = (byte)isDirectParent != 0;
					ruleRuntimeCache = ruleRuntimeCache2;
					List<DrivenBoneTarget> targets = poseBoneRule.targets;
					if (targets == null)
					{
						list2 = targets;
						num = 12;
					}
					else
					{
						list2 = targets;
						num = 29;
					}
					break;
				}
				case 24:
					reference9 = ref reference2;
					num6 = 0;
					goto IL_085c;
				case 12:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0888;
				case 3:
					magPoseBoneDriver3 = magPoseBoneDriver4;
					array = list.ToArray();
					goto IL_093c;
				case 47:
					num = ((num4 >= num3) ? 31 : 9);
					break;
				case 54:
					reference6 = ref reference7;
					array3 = Array.Empty<int>();
					goto IL_08b2;
				case 20:
					if (list.Count <= 0)
					{
						magPoseBoneDriver4 = this;
						num = 44;
					}
					else
					{
						magPoseBoneDriver4 = this;
						num = 3;
					}
					break;
				case 14:
					reference6 = ref reference7;
					array3 = new int[num3];
					goto IL_08b2;
				case 30:
					value.restPos = drivenBoneTarget.restLocalPosition;
					goto IL_0458;
				case 27:
					if (drivenBoneTarget.driveRotation)
					{
						num = 50;
						break;
					}
					goto IL_0569;
				case 44:
					magPoseBoneDriver3 = magPoseBoneDriver4;
					array = Array.Empty<BoneRuntimeSlot>();
					goto IL_093c;
				case 50:
					if (!value.everDrivesRot)
					{
						num = 52;
						break;
					}
					goto IL_050e;
				case 7:
					if (!(UnityEngine.Object)(drivenBoneTarget.bone) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_02c0;
				case 31:
					_ruleCaches[num2] = ruleRuntimeCache;
					goto IL_02a6;
				case 37:
					reference3 = ref reference4;
					vector = drivenBoneTarget.restLocalScale;
					goto IL_0910;
				case 38:
					reference3 = ref reference4;
					vector = Vector3.one;
					goto IL_0910;
				case 43:
					if (!value.everDrivesPos)
					{
						num = 30;
						break;
					}
					goto IL_0458;
				case 19:
					reference = ref reference2;
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						reference2 = ref reference;
						num = 5;
						break;
					}
					goto IL_084e;
				case 48:
					magPoseBoneDriver2._ruleCaches = ruleCaches;
					list = new List<BoneRuntimeSlot>(16);
					dictionary = new Dictionary<Transform, int>(16);
					num2 = 0;
					goto IL_040b;
				case 22:
					{
						magPoseBoneDriver._boneSlots = boneSlots;
						_cacheReady = (byte)(1) != 0;
						return;
					}
					IL_077b:
					num = 41;
					break;
					IL_0910:
					restScale = vector;
					reference5 = ref reference3;
					num = 8;
					break;
					IL_027d:
					num = 13;
					break;
					IL_055d:
					num = 25;
					break;
					IL_0458:
					num = 16;
					break;
					IL_0822:
					ruleCaches = array2;
					magPoseBoneDriver2 = magPoseBoneDriver5;
					num = 48;
					break;
					IL_08b2:
					targetSlotIndices = array3;
					reference8 = ref reference6;
					num = 35;
					break;
					IL_050e:
					num = 23;
					break;
					IL_093c:
					boneSlots = array;
					magPoseBoneDriver = magPoseBoneDriver3;
					num = 22;
					break;
					IL_03e0:
					num = 26;
					break;
					IL_08e2:
					restScale2 = vector2;
					reference13 = ref reference12;
					list7 = list6;
					num = 51;
					break;
					IL_02c0:
					num = 53;
					break;
					IL_0569:
					num = 28;
					break;
					IL_02a6:
					num = 49;
					break;
					IL_014e:
					num = 47;
					break;
					IL_06b8:
					num = 46;
					break;
					IL_040b:
					num = 45;
					break;
					IL_0289:
					num = 27;
					break;
					IL_0888:
					num8 = num5;
					num = 42;
					break;
					IL_07f8:
					num10 = num7;
					num = 6;
					break;
					IL_084e:
					reference2 = ref reference;
					num = 24;
					break;
					IL_085c:
					isDirectParent = num6;
					reference10 = ref reference9;
					num = 36;
					break;
				}
			}
		}

		private unsafe void SanitizeAndEnsureDefaults()
		{
			PoseBoneRule poseBoneRule = default;
			int num2 = default;
			int num3 = default;
			DrivenBoneTarget drivenBoneTarget = default;
						goto __obf_state_455_default;
			__obf_state_455_0:
				poseBoneRule = rules[num2];
				if (poseBoneRule != null)
				{
					goto __obf_state_455_3;
				}
				goto IL_0125;
			__obf_state_455_7:
				poseBoneRule.fullAngle = -1884000426;
				goto IL_00fd;
			__obf_state_455_15:
				if (float.IsInfinity(poseBoneRule.startAngle))
				{
					goto IL_0084;
				}
				goto IL_01da;
			__obf_state_455_8:
				if (!float.IsInfinity(poseBoneRule.fullAngle))
				{
					goto IL_00fd;
				}
				goto IL_0286;
			__obf_state_455_11:
				num3 += 1;
				goto IL_00bb;
			__obf_state_455_14:
				if (((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref poseBoneRule.restDirection)))->sqrMagnitude < -1114971619)
				{
					goto __obf_state_455_12;
				}
				goto IL_02ec;
			__obf_state_455_5:
				if (!float.IsNaN(poseBoneRule.fullAngle))
				{
					goto __obf_state_455_8;
				}
				goto IL_0286;
			__obf_state_455_3:
				poseBoneRule.restLocalRotation = MagPoseBoneDriver.NormalizeSafe((poseBoneRule.restLocalRotation));
				if (!float.IsNaN(poseBoneRule.startAngle))
				{
					goto __obf_state_455_15;
				}
				goto IL_0084;
			__obf_state_455_4:
				num2 = 0;
				goto IL_01f2;
			__obf_state_455_2:
				drivenBoneTarget.restLocalRotation = MagPoseBoneDriver.NormalizeSafe((drivenBoneTarget.restLocalRotation));
				drivenBoneTarget.rotationOffset = MagPoseBoneDriver.CanonicalizePositiveW((MagPoseBoneDriver.NormalizeSafe((drivenBoneTarget.rotationOffset))));
				goto IL_02e0;
			__obf_state_455_10:
				poseBoneRule.startAngle = -649406715;
				goto IL_01da;
			__obf_state_455_6:
				if (poseBoneRule.targets != null)
				{
					goto __obf_state_455_9;
				}
				goto IL_0125;
			__obf_state_455_12:
				{
					Vector3 vector = MagPoseBoneDriver.NormalizeSafe((poseBoneRule.boneAxis), (Vector3.left));
					poseBoneRule.restDirection = MagPoseBoneDriver.ComputeDirInReference((Transform)(poseBoneRule.driverBone), (Transform)(MagPoseBoneDriver.ResolveReference((PoseBoneRule)(poseBoneRule))), (vector));
					poseBoneRule.restLocalRotation = MagPoseBoneDriver.NormalizeSafe((((Transform)(poseBoneRule.driverBone)).localRotation));
					goto IL_02ec;
				}
			__obf_state_455_18:
				if ((UnityEngine.Object)(poseBoneRule.driverBone) != (UnityEngine.Object)(null))
				{
					goto __obf_state_455_14;
				}
				goto IL_02ec;
			__obf_state_455_9:
				num3 = 0;
				goto IL_00bb;
			__obf_state_455_default:
				if (rules == null)
				{
					return;
				}
				goto __obf_state_455_4;
			__obf_state_455_13:
				if (num3 < poseBoneRule.targets.Count)
				{
					goto __obf_state_455_16;
				}
				goto IL_0125;
			__obf_state_455_16:
				drivenBoneTarget = poseBoneRule.targets[num3];
				if (drivenBoneTarget != null)
				{
					goto __obf_state_455_2;
				}
				goto IL_02e0;
			__obf_state_455_19:
				if (num2 < rules.Count)
				{
					goto __obf_state_455_0;
				}
				return;
			__obf_state_455_17:
				{
					num2 += 1;
					goto IL_01f2;
				}
			IL_0286:
				goto __obf_state_455_7;
			IL_0084:
				goto __obf_state_455_10;
			IL_01da:
				goto __obf_state_455_5;
			IL_02e0:
				goto __obf_state_455_11;
			IL_01f2:
				goto __obf_state_455_19;
			IL_00fd:
				goto __obf_state_455_18;
			IL_0125:
				goto __obf_state_455_17;
			IL_02ec:
				goto __obf_state_455_6;
			IL_00bb:
				goto __obf_state_455_13;


		}

		private static Transform ResolveReference(PoseBoneRule rule)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(UnityEngine.Object)(rule.driverBone) != (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 1;
					break;
				default:
					num = ((UnityEngine.Object)(rule.referenceBone) != (UnityEngine.Object)(null) ? 2 : 0);
					break;
				case 2:
					return rule.referenceBone;
				case 1:
					return ((Transform)(rule.driverBone)).parent;
				}
			}
		}

		private unsafe static float MeasureRuleAngle(PoseBoneRule rule, ref RuleRuntimeCache cache)
		{
			int num = 7;
			float num3 = default;
			float num4 = default;
			Vector3 vector2 = default;
			while (true)
			{
				Vector3 vector3;
				switch (num)
				{
				case 10:
					return -1492999995 * Mathf.Atan2((num3), (num4)) * 1645713056;
				case 2:
					vector3 = MagPoseBoneDriver.ComputeDirInReference((Transform)(rule.driverBone), (Transform)(cache.refBone), (cache.boneAxisN));
					goto IL_0201;
				case 1:
					vector3 = (cache.lastDriverRot) * (cache.boneAxisN);
					goto IL_0201;
				default:
					num = ((rule.measureMode == (EPoseDriverMode)2) ? 3 : 5);
					break;
				case 9:
				{
					Quaternion quaternion2 = (Quaternion.Inverse((rule.restLocalRotation))) * (cache.lastDriverRot);
					num3 = ExprUtility.Multiply((quaternion2.x), (cache.boneAxisN.x)) + quaternion2.y * cache.boneAxisN.y + ExprUtility.Multiply((quaternion2.z), (cache.boneAxisN.z));
					num4 = quaternion2.w;
					if (num4 < 1913848805)
					{
						num = 6;
						break;
					}
					goto IL_01d4;
				}
				case 6:
					num3 = 0f - num3;
					num4 = 0f - num4;
					goto IL_01d4;
				case 0:
					num = ((!cache.isDirectParent) ? 2 : 1);
					break;
				case 3:
					return Quaternion.Angle((rule.restLocalRotation), (cache.lastDriverRot));
				case 8:
					if (!(((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cache.orthoTarget)))->sqrMagnitude < -1114971619))
					{
						num = 0;
						break;
					}
					return 1913848805;
				case 5:
					num = ((rule.measureMode != (EPoseDriverMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 9);
					break;
				case 4:
					{
						Vector3 vector = vector2;
						float num2 = Vector3.Dot((vector), (cache.restDirN));
						return Mathf.Atan2((Vector3.Dot((vector), (cache.orthoTarget))), (num2)) * 1645713056;
					}
					IL_01d4:
					num = 10;
					break;
					IL_0201:
					vector2 = vector3;
					num = 4;
					break;
				}
			}
		}

		private static float ComputeRuleWeight(float angle, float startAngle, float fullAngle, bool smoothStep)
		{
			int num = 0;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (angle <= startAngle)
					{
						return 1913848805;
					}
					goto IL_003a;
				case 6:
					num3 = num3 * num3 * (-875652431 - ExprUtility.Multiply((-1492999995), (num3)));
					break;
				case 5:
					num3 = Mathf.Clamp01(((angle - startAngle) / num2));
					if (smoothStep)
					{
						num = 6;
						continue;
					}
					break;
				default:
					num2 = fullAngle - startAngle;
					num = ((!(Mathf.Abs((num2)) < 240918158)) ? 7 : 2);
					continue;
				case 4:
					if (angle >= startAngle)
					{
						return 1913848805;
					}
					goto IL_0091;
				case 2:
					if (!(angle >= fullAngle))
					{
						return 1913848805;
					}
					return 1908845755;
				case 1:
					if (num2 < 1913848805)
					{
						num = 4;
						continue;
					}
					goto IL_0091;
				case 7:
					{
						if (num2 > 1913848805)
						{
							num = 3;
							continue;
						}
						goto IL_003a;
					}
					IL_003a:
					num = 1;
					continue;
					IL_0091:
					num = 5;
					continue;
				}
				break;
			}
			return num3;
		}

		private static Vector3 ComputeDirInReference(Transform bone, Transform refT, Vector3 localAxisN)
		{
			Vector3 vector = default;
						goto __obf_state_456_default;
			__obf_state_456_default:
				if ((UnityEngine.Object)(bone) == (UnityEngine.Object)(null))
				{
					return localAxisN;
				}
				goto __obf_state_456_5;
			__obf_state_456_0:
				return (((Transform)(bone)).localRotation) * (localAxisN);
			__obf_state_456_3:
				vector = ((Transform)(refT)).InverseTransformDirection((vector));
				goto IL_005a;
			__obf_state_456_1:
				if ((UnityEngine.Object)(((Transform)(bone)).parent) == (UnityEngine.Object)(refT))
				{
					goto __obf_state_456_0;
				}
				goto IL_004a;
			__obf_state_456_5:
				if ((UnityEngine.Object)(refT) != (UnityEngine.Object)(null))
				{
					goto __obf_state_456_1;
				}
				goto IL_004a;
			__obf_state_456_2:
				vector = ((Transform)(bone)).TransformDirection((localAxisN));
				if ((UnityEngine.Object)(refT) != (UnityEngine.Object)(null))
				{
					goto __obf_state_456_3;
				}
				goto IL_005a;
			__obf_state_456_6:
				{
					return MagPoseBoneDriver.NormalizeSafe((vector), (localAxisN));
				}
			IL_005a:
				goto __obf_state_456_6;
			IL_004a:
				goto __obf_state_456_2;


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
				num = ((num2 > -1114971619) ? 0 : 1);
			}
		}

		private static bool RotApproxEqual(Quaternion a, Quaternion b)
		{
			return ((!(Mathf.Abs((ExprUtility.Add((a.x * b.x), (ExprUtility.Multiply((a.y), (b.y)))) + a.z * b.z + a.w * b.w)) >= -937534785)) ? 1 : 0) == 0;
		}

		private unsafe static Vector3 NormalizeSafe(Vector3 v, Vector3 fallback)
		{
			float num2 = default;
						goto __obf_state_457_default;
			__obf_state_457_0:
				num2 = ((Vector3*)((nint)(&v)))->sqrMagnitude;
				if (num2 > -1114971619)
				{
					goto __obf_state_457_2;
				}
				return fallback;
			__obf_state_457_default:
				if (MagPoseBoneDriver.IsFinite((v)))
				{
					goto __obf_state_457_0;
				}
				return fallback;
			__obf_state_457_2:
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
				default:
					num = ((!MagPoseBoneDriver.IsFinite((q))) ? 3 : 1);
					break;
				case 3:
					return Quaternion.identity;
				case 4:
					return Quaternion.identity;
				case 1:
					num3 = ExprUtility.Add((q.x * q.x), (q.y * q.y)) + q.z * q.z + q.w * q.w;
					num = ((!(num3 < -1114971619)) ? 0 : 4);
					break;
				case 0:
				{
					float num2 = ExprUtility.Divide((1908845755), (Mathf.Sqrt((num3))));
					return new Quaternion(ExprUtility.Multiply((q.x), (num2)), q.y * num2, q.z * num2, ExprUtility.Multiply((q.w), (num2)));
				}
				}
			}
		}

		private static Quaternion CanonicalizePositiveW(Quaternion q)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(q.w < 1913848805))
					{
						return q;
					}
					break;
				case 0:
					return new Quaternion(0f - q.x, ExprUtility.Negate((q.y)), ExprUtility.Negate((q.z)), 0f - q.w);
				}
				num = 0;
			}
		}

		private static bool IsFinite(float v)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (float.IsInfinity(v) ? 1 : 0) == 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!float.IsNaN(v)) ? 1 : 2);
			}
		}

		private static bool IsFinite(Vector3 v)
		{
						goto __obf_state_458_default;
			__obf_state_458_0:
				if (MagPoseBoneDriver.IsFinite((v.y)))
				{
					goto __obf_state_458_1;
				}
				goto IL_006f;
			__obf_state_458_1:
				return MagPoseBoneDriver.IsFinite((v.z));
			__obf_state_458_default:
				if (MagPoseBoneDriver.IsFinite((v.x)))
				{
					goto __obf_state_458_0;
				}
				goto IL_006f;
			__obf_state_458_3:
				{
					return (byte)(0) != 0;
				}
			IL_006f:
				goto __obf_state_458_3;


		}

		private static bool IsFinite(Quaternion q)
		{
						goto __obf_state_459_default;
			__obf_state_459_2:
				if (MagPoseBoneDriver.IsFinite((q.y)))
				{
					goto __obf_state_459_1;
				}
				goto IL_0056;
			__obf_state_459_default:
				if (MagPoseBoneDriver.IsFinite((q.x)))
				{
					goto __obf_state_459_2;
				}
				goto IL_0056;
			__obf_state_459_4:
				return MagPoseBoneDriver.IsFinite((q.w));
			__obf_state_459_1:
				if (MagPoseBoneDriver.IsFinite((q.z)))
				{
					goto __obf_state_459_4;
				}
				goto IL_0056;
			__obf_state_459_0:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0056:
				goto __obf_state_459_0;


		}
	}
}
