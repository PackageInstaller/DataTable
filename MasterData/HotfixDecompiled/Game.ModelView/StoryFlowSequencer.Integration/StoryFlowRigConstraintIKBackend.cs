namespace StoryFlowSequencer.Integration
{
	public sealed class StoryFlowRigConstraintIKBackend : IStoryFlowIKBackend
	{
		private struct ChainGoal
		{
			public bool hasPose;

			public Pose pose;

			public float positionWeight;

			public float rotationWeight;

			public Vector3 hint;

			public float hintWeight;

			public static ChainGoal Owned(Pose pose, float positionWeight, float rotationWeight)
			{
				return new ChainGoal
				{
					hasPose = ((byte)(1) != 0),
					pose = pose,
					positionWeight = positionWeight,
					rotationWeight = rotationWeight
				};
			}

			public static ChainGoal External(float positionWeight, float rotationWeight)
			{
				return new ChainGoal
				{
					positionWeight = positionWeight,
					rotationWeight = rotationWeight
				};
			}
		}

		private const int SolvedBoneCapacity = 13;

		private static readonly RigIKChain[] Limbs;

		private readonly GameObject _actor;

		private readonly Transform _spine;

		private readonly Transform _chest;

		private readonly Transform _leftMiddle;

		private readonly Transform _rightMiddle;

		private RigConstraintHandler _ik;

		private bool _solving;

		private Pose _pelvisFrom;

		private Pose _pelvisTo;

		private readonly Transform[] _solvedBones;

		private readonly Vector3[] _prePositions;

		private readonly Quaternion[] _preRotations;

		private readonly Vector3[] _postPositions;

		private readonly Quaternion[] _postRotations;

		private int _solvedBoneCount;

		public bool IsReady
		{
			get
			{
				int num = 2;
				RigConstraintHandler rigConstraintHandler = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((RigConstraintHandler)(rigConstraintHandler)).Initialize();
					case 0:
						return (byte)(0) != 0;
					}
					rigConstraintHandler = ((StoryFlowRigConstraintIKBackend)(this)).ResolveHandler();
					num = ((UnityEngine.Object)(rigConstraintHandler) != (UnityEngine.Object)(null) ? 1 : 0);
				}
			}
		}

		public StoryFlowRigConstraintIKBackend(GameObject actor)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_pelvisFrom = Pose.identity;
					_pelvisTo = Pose.identity;
					_solvedBones = new Transform[13];
					_prePositions = new Vector3[13];
					_preRotations = new Quaternion[13];
					_postPositions = new Vector3[13];
					_postRotations = new Quaternion[13];
					base..ctor();
					_actor = actor;
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					Transform transform = ((GameObject)(actor)).transform;
					_spine = ((Transform)(transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine"));
					_chest = ((Transform)(transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2"));
					_leftMiddle = ((Transform)(transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_L_Clavicle/Bip01_L_UpperArm/Bip01_L_Forearm/Bip01_L_Hand/Bip01_L_Finger2"));
					_rightMiddle = ((Transform)(transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_R_Clavicle/Bip01_R_UpperArm/Bip01_R_Forearm/Bip01_R_Hand/Bip01_R_Finger2"));
					return;
				}
				}
				num = 0;
			}
		}

		public unsafe void ApplyAndSolve(in StoryFlowResolvedIKFrame frame)
		{
			int num = 4;
			float num3 = default;
			ref Vector3 reference2 = default;
			Vector3 vector = default;
			RigConstraintHandler rigConstraintHandler = default;
			ref Vector3 reference3 = default;
			float x = default;
			float y = default;
			int num5 = default;
			while (true)
			{
				ref Vector3 reference;
				float num2;
				float num4;
				ChainGoal chainGoal;
				switch (num)
				{
				case 2:
				{
					_solving = (byte)(1) != 0;
					float num6 = 1913848805;
					if (!frame.hasSitHeight)
					{
						num3 = num6;
						reference2 = ref vector;
						num = 10;
					}
					else
					{
						num3 = num6;
						reference2 = ref vector;
						num = 1;
					}
					break;
				}
				case 10:
					reference = ref reference2;
					num2 = num3;
					num4 = 1913848805;
					goto IL_02f7;
				case 7:
					if (!((RigConstraintHandler)(rigConstraintHandler)).SetManualEvaluation((((byte)(1))) != 0))
					{
						return;
					}
					num = 2;
					break;
				default:
					rigConstraintHandler = ((StoryFlowRigConstraintIKBackend)(this)).ResolveHandler();
					if (!(UnityEngine.Object)(rigConstraintHandler) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 6:
				{
					reference3 = new Vector3(x, y, 1913848805);
					Pose pose2 = StoryFlowRigConstraintIKBackend.ReadBone((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(0));
					RigConstraintHandler rigConstraintHandler3 = rigConstraintHandler;
					int num7 = 0;
					chainGoal = ((StoryFlowRigConstraintIKBackend)(this)).ResolveLowerGoal((RigConstraintHandler)(rigConstraintHandler), in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)), (RigIKChain)(ExprUtility.Multiply((-1691519837), (0))), (vector), (pose2));
					ChainGoal chainGoal3 = ((StoryFlowRigConstraintIKBackend)(this)).ApplyAdditive((RigConstraintHandler)(rigConstraintHandler3), in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)), (RigIKChain)(num7), (pose2), in *(StoryFlowRigConstraintIKBackend.ChainGoal*)((UIntPtr)(&chainGoal)));
					_pelvisFrom = pose2;
					_pelvisTo = StoryFlowRigConstraintIKBackend.EffectivePose((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(0), (pose2), in *(StoryFlowRigConstraintIKBackend.ChainGoal*)((UIntPtr)(&chainGoal3)));
					((StoryFlowRigConstraintIKBackend)(this)).WriteGoal((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(0), in *(StoryFlowRigConstraintIKBackend.ChainGoal*)((UIntPtr)(&chainGoal3)));
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0187;
				}
				case 0:
				{
					RigIKChain rigIKChain = Limbs[num5];
					Pose pose = StoryFlowRigConstraintIKBackend.ReadBone((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)((int)rigIKChain));
					RigConstraintHandler rigConstraintHandler2 = rigConstraintHandler;
					chainGoal = ((StoryFlowRigConstraintIKBackend)(this)).ResolveLowerGoal((RigConstraintHandler)(rigConstraintHandler), in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)), (RigIKChain)((int)rigIKChain), (vector), (pose));
					ChainGoal chainGoal2 = ((StoryFlowRigConstraintIKBackend)(this)).ApplyAdditive((RigConstraintHandler)(rigConstraintHandler2), in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)), (RigIKChain)((int)rigIKChain), (pose), in *(StoryFlowRigConstraintIKBackend.ChainGoal*)((UIntPtr)(&chainGoal)));
					((StoryFlowRigConstraintIKBackend)(this)).WriteGoal((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)((int)rigIKChain), in *(StoryFlowRigConstraintIKBackend.ChainGoal*)((UIntPtr)(&chainGoal2)));
					num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0187;
				}
				case 8:
					((StoryFlowRigConstraintIKBackend)(this)).Stop((RigConstraintHandler)(rigConstraintHandler));
					return;
				case 5:
					if (!((RigConstraintHandler)(rigConstraintHandler)).IsEditorPreviewing)
					{
						num = 11;
						break;
					}
					return;
				case 12:
					num = ((num5 >= Limbs.Length) ? 3 : 0);
					break;
				case 9:
					if (((RigConstraintHandler)(rigConstraintHandler)).EnsureSceneIK())
					{
						num = 7;
						break;
					}
					return;
				case 11:
					((StoryFlowRigConstraintIKBackend)(this)).RestoreUntouchedBones();
					num = ((!StoryFlowRigConstraintIKBackend.HasEffectiveContribution(in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)))) ? 8 : 9);
					break;
				case 1:
					reference = ref reference2;
					num2 = num3;
					num4 = frame.sitHeightParams.heightOffset;
					goto IL_02f7;
				case 3:
					{
						((StoryFlowRigConstraintIKBackend)(this)).CaptureSolvedBones((RigConstraintHandler)(rigConstraintHandler));
						((RigConstraintHandler)(rigConstraintHandler)).SetIKWeight((1908845755));
						((RigConstraintHandler)(rigConstraintHandler)).ManualEvaluate((Time.deltaTime));
						((StoryFlowRigConstraintIKBackend)(this)).CacheSolvedPoses();
						return;
					}
					IL_0187:
					num = 12;
					break;
					IL_02f7:
					y = num4;
					x = num2;
					reference3 = ref reference;
					num = 6;
					break;
				}
			}
		}

		private static bool HasEffectiveContribution(in StoryFlowResolvedIKFrame frame)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!(frame.fullBodyWeight > 1913848805))
					{
						goto IL_00a7;
					}
					goto IL_010d;
				case 4:
					return frame.additiveWeight > 1913848805;
				case 5:
					return (byte)(0) != 0;
				case 2:
					if (frame.hasFullBody)
					{
						num = 1;
						break;
					}
					goto IL_00a7;
				case 6:
					num = (frame.hasAdditive ? 4 : 5);
					break;
				case 9:
					if (Mathf.Approximately((frame.sitHeightParams.heightOffset), (1913848805)))
					{
						goto IL_00e2;
					}
					goto IL_010d;
				case 3:
					if (!(frame.handWeight > 1913848805))
					{
						goto IL_00b2;
					}
					goto IL_010d;
				default:
					if (frame.hasSitHeight)
					{
						num = 9;
						break;
					}
					goto IL_00e2;
				case 0:
					if (frame.hasHandCorrection)
					{
						num = 3;
						break;
					}
					goto IL_00b2;
				case 8:
					{
						return (byte)(1) != 0;
					}
					IL_00b2:
					num = 2;
					break;
					IL_00e2:
					num = 0;
					break;
					IL_00a7:
					num = 6;
					break;
					IL_010d:
					num = 8;
					break;
				}
			}
		}

		private void WriteGoal(RigConstraintHandler ik, RigIKChain chain, in ChainGoal goal)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((RigConstraintHandler)(ik)).SetTargetWorldPose((RigIKChain)((int)chain), (goal.pose.position), (goal.pose.rotation));
					goto IL_0031;
				case 2:
					((RigConstraintHandler)(ik)).SetChainWeight((RigIKChain)((int)chain), (goal.positionWeight));
					return;
				case 5:
					((RigConstraintHandler)(ik)).SetHintWorldPosition((RigIKChain)((int)chain), (goal.hint), (goal.hintWeight));
					goto IL_0029;
				case 4:
					if (goal.hintWeight > 1913848805)
					{
						num = 5;
						break;
					}
					goto IL_0029;
				default:
					if (goal.hasPose)
					{
						num = 1;
						break;
					}
					goto IL_0031;
				case 3:
					{
						((RigConstraintHandler)(ik)).SetLimbWeights((RigIKChain)((int)chain), (goal.positionWeight), (goal.rotationWeight), (goal.hintWeight));
						return;
					}
					IL_0031:
					num = ((chain == RigIKChain.Pelvis) ? 2 : 4);
					break;
					IL_0029:
					num = 3;
					break;
				}
			}
		}

		private static Pose EffectivePose(RigConstraintHandler ik, RigIKChain chain, Pose fk, in ChainGoal goal)
		{
			int num = 3;
			Pose pose2 = default;
			while (true)
			{
				Pose pose3;
				switch (num)
				{
				case 2:
					if (goal.hasPose)
					{
						pose3 = goal.pose;
						goto IL_0083;
					}
					num = 1;
					break;
				case 1:
					pose3 = StoryFlowRigConstraintIKBackend.ReadTarget((RigConstraintHandler)(ik), (RigIKChain)((int)chain), (fk));
					goto IL_0083;
				default:
					if (goal.positionWeight <= 1913848805)
					{
						num = 4;
						break;
					}
					goto IL_002c;
				case 4:
					if (goal.rotationWeight <= 1913848805)
					{
						return fk;
					}
					goto IL_002c;
				case 0:
					{
						Pose pose = pose2;
						return new Pose(Vector3.Lerp((fk.position), (pose.position), (goal.positionWeight)), Quaternion.Lerp((fk.rotation), (pose.rotation), (goal.rotationWeight)));
					}
					IL_0083:
					pose2 = pose3;
					num = 0;
					break;
					IL_002c:
					num = 2;
					break;
				}
			}
		}

		private unsafe ChainGoal ResolveLowerGoal(RigConstraintHandler ik, in StoryFlowResolvedIKFrame frame, RigIKChain chain, Vector3 sit, Pose fk)
		{
			int num = ((chain != RigIKChain.Pelvis) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((StoryFlowRigConstraintIKBackend)(this)).HandGoal((RigConstraintHandler)(ik), in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)), (RigIKChain)((int)chain), (sit), (fk));
				case 2:
					return StoryFlowRigConstraintIKBackend.PelvisGoal((RigConstraintHandler)(ik), in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)), (sit), (fk));
				case 0:
					return StoryFlowRigConstraintIKBackend.FootGoal((RigConstraintHandler)(ik), in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)), (RigIKChain)((int)chain), (sit.y), (fk));
				}
				num = (((uint)ExprUtility.Subtract(((int)chain), (ExprUtility.Xor((-2097817526), (-2097817525)))) > (uint)(1)) ? 0 : 1);
			}
		}

		private unsafe static ChainGoal PelvisGoal(RigConstraintHandler ik, in StoryFlowResolvedIKFrame frame, Vector3 sit, Pose fk)
		{
			int num = 2;
			Pose pose = default;
			float num3 = default;
			float num2 = default;
			Pose pose2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					pose = fk;
					num3 = ((sit.y == 1913848805) ? 1913848805 : 1908845755);
					num = 4;
					break;
				case 4:
					num2 = num3;
					if (StoryFlowRigConstraintIKBackend.TryGetFullBodyTarget((RigConstraintHandler)(ik), in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)), (RigIKChain)(ExprUtility.Multiply((-1691519837), (0))), out *(Pose*)((UIntPtr)(&pose2)), out *(bool*)((UIntPtr)(&flag))))
					{
						num = ((!flag) ? 1 : 0);
						break;
					}
					goto IL_008a;
				case 1:
					return StoryFlowRigConstraintIKBackend.ChainGoal.External((frame.fullBodyWeight), (frame.fullBodyWeight));
				case 0:
				{
					float fullBodyWeight = frame.fullBodyWeight;
					pose = new Pose(Vector3.Lerp((pose.position), (pose2.position), (fullBodyWeight)), Quaternion.Slerp((pose.rotation), (pose2.rotation), (fullBodyWeight)));
					num2 = 1908845755;
					goto IL_008a;
				}
				case 3:
					{
						return StoryFlowRigConstraintIKBackend.ChainGoal.Owned((new Pose((pose.position) + (sit), pose.rotation)), (num2), (num2));
					}
					IL_008a:
					num = 3;
					break;
				}
			}
		}

		private unsafe ChainGoal HandGoal(RigConstraintHandler ik, in StoryFlowResolvedIKFrame frame, RigIKChain chain, Vector3 sit, Pose fk)
		{
			int num = 3;
			Vector3 vector2 = default;
			Vector3 vector = default;
			bool flag = default;
			Pose pose = default;
			bool flag2 = default;
			float handWeight = default;
			ChainGoal result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!(frame.handWeight <= 1913848805))
					{
						num = 8;
						continue;
					}
					goto IL_010e;
				case 4:
					return default;
				case 8:
					if (!((StoryFlowRigConstraintIKBackend)(this)).TryGetHandCorrection((RigConstraintHandler)(ik), in *(StoryFlowHandCorrectionParams*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.handCorrectionParams)), (RigIKChain)((int)chain), out *(Vector3*)((UIntPtr)(&vector2)), out *(Vector3*)((UIntPtr)(&vector)), out *(bool*)((UIntPtr)(&flag))))
					{
						goto IL_010e;
					}
					num = 6;
					continue;
				case 5:
					if (frame.hasHandCorrection)
					{
						num = 2;
						continue;
					}
					goto IL_010e;
				case 0:
					return StoryFlowRigConstraintIKBackend.ChainGoal.Owned((new Pose((pose.position) + (sit), pose.rotation)), (frame.fullBodyWeight), (frame.fullBodyWeight));
				default:
					if (StoryFlowRigConstraintIKBackend.TryGetFullBodyTarget((RigConstraintHandler)(ik), in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)), (RigIKChain)((int)chain), out *(Pose*)((UIntPtr)(&pose)), out *(bool*)((UIntPtr)(&flag2))))
					{
						num = ((!flag2) ? 7 : 0);
					}
					else
					{
						num = 5;
					}
					continue;
				case 7:
					return StoryFlowRigConstraintIKBackend.ChainGoal.External((frame.fullBodyWeight), (frame.fullBodyWeight));
				case 6:
					handWeight = frame.handWeight;
					result = StoryFlowRigConstraintIKBackend.ChainGoal.Owned((new Pose((Vector3.Lerp((fk.position), (vector2), (handWeight))) + (sit), fk.rotation)), (1908845755), (1913848805));
					if (flag)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						result.hint = (vector) + (sit);
						result.hintWeight = handWeight * ((StoryFlowRigConstraintIKBackend)(this)).HintFade((RigConstraintHandler)(ik), (RigIKChain)((int)chain), (result.pose.position));
						break;
					}
					IL_010e:
					num = 4;
					continue;
				}
				break;
			}
			return result;
		}

		private unsafe static ChainGoal FootGoal(RigConstraintHandler ik, in StoryFlowResolvedIKFrame frame, RigIKChain chain, float height, Pose fk)
		{
			int num = 0;
			Pose pose = default;
			StoryFlowSitHeightParams sitHeightParams = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					return StoryFlowRigConstraintIKBackend.ChainGoal.Owned((pose), (frame.fullBodyWeight), (frame.fullBodyWeight));
				case 11:
					if (height < 1913848805)
					{
						num = 13;
						break;
					}
					goto IL_00e8;
				case 3:
					return default;
				case 10:
					return StoryFlowRigConstraintIKBackend.ChainGoal.External((frame.fullBodyWeight), (frame.fullBodyWeight));
				case 12:
					num3 = 1;
					goto IL_01b0;
				case 1:
					num3 = 0;
					goto IL_01b0;
				case 13:
					if (sitHeightParams.useFootPin)
					{
						num = 12;
						break;
					}
					goto IL_00e8;
				case 8:
					num = ((height > 1913848805) ? 7 : 9);
					break;
				case 7:
					num3 = (sitHeightParams.useFootPinWhenBodyUp ? 1 : 0);
					goto IL_01b0;
				case 9:
					num3 = 0;
					goto IL_01b0;
				case 5:
					sitHeightParams = frame.sitHeightParams;
					num = (frame.hasSitHeight ? 11 : 1);
					break;
				default:
					if (StoryFlowRigConstraintIKBackend.TryGetFullBodyTarget((RigConstraintHandler)(ik), in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)), (RigIKChain)((int)chain), out *(Pose*)((UIntPtr)(&pose)), out *(bool*)((UIntPtr)(&flag))))
					{
						num = (flag ? 2 : 10);
					}
					else
					{
						num = 5;
					}
					break;
				case 4:
					num = ((num2 != 0) ? 6 : 3);
					break;
				case 6:
					{
						return StoryFlowRigConstraintIKBackend.ChainGoal.Owned((fk), (frame.sitWeight), (1913848805));
					}
					IL_00e8:
					num = 8;
					break;
					IL_01b0:
					num2 = num3;
					num = 4;
					break;
				}
			}
		}

		private unsafe ChainGoal ApplyAdditive(RigConstraintHandler ik, in StoryFlowResolvedIKFrame frame, RigIKChain chain, Pose fk, in ChainGoal lower)
		{
			int num = 7;
			Transform transform = default;
			StoryFlowIKChainOffset storyFlowIKChainOffset = default;
			Transform transform2 = default;
			object obj = default;
			ref ChainGoal reference2 = default;
			Vector3 vector = default;
			float num2 = default;
			Vector3 vector2 = default;
			Pose pose = default;
			int num5 = default;
			float num4 = default;
			ChainGoal result = default;
			ref ChainGoal reference = default;
			Vector3 hint = default;
			while (true)
			{
				Vector3 vector3;
				float num6;
				object obj2;
				ref ChainGoal reference3;
				Vector3 vector5;
				switch (num)
				{
				case 13:
					vector3 = ((Transform)(transform)).TransformVector((storyFlowIKChainOffset.position));
					goto IL_02d1;
				case 8:
					if (frame.additiveWeight <= 1913848805)
					{
						goto IL_009c;
					}
					num = 2;
					break;
				case 11:
					num6 = ((Transform)(transform)).lossyScale.x;
					goto IL_02df;
				case 4:
					obj2 = ((Transform)(transform2)).parent;
					goto IL_02c3;
				case 0:
					transform = (Transform)obj;
					num = ((!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null)) ? 14 : 13);
					break;
				case 10:
					reference3 = ref reference2;
					vector5 = vector;
					goto IL_0309;
				case 9:
					reference3 = ref reference2;
					vector5 = Vector3.Lerp((lower.hint), (vector), (num2));
					goto IL_0309;
				case 5:
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					num6 = 1908845755;
					goto IL_02df;
				case 1:
				{
					Vector3 vector4 = vector2;
					Pose pose2 = StoryFlowRigConstraintIKBackend.EffectivePose((RigConstraintHandler)(ik), (RigIKChain)((int)chain), (fk), in *(StoryFlowRigConstraintIKBackend.ChainGoal*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref lower)));
					pose = new Pose((Vector3.Lerp((pose2.position), (fk.position), (num2))) + (vector4), (Quaternion.Slerp((pose2.rotation), (fk.rotation), (num2))) * (((StoryFlowIKChainOffset*)((nint)(&storyFlowIKChainOffset)))->rotation));
					num = ((chain == RigIKChain.Pelvis) ? 6 : 5);
					break;
				}
				case 14:
					vector3 = storyFlowIKChainOffset.position;
					goto IL_02d1;
				case 2:
					num5 = (int)chain;
					num2 = Mathf.Clamp01((frame.additiveWeight));
					storyFlowIKChainOffset = ((StoryFlowIKAdditiveParams*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.additiveOffsets)))->GetTarget((num5));
					if (((RigConstraintHandler)(ik)).TryGetTarget((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform2))))
					{
						num = 4;
						break;
					}
					obj2 = null;
					goto IL_02c3;
				case 15:
				{
					float num3 = num4;
					vector = StoryFlowRigConstraintIKBackend.BuildAdditiveHint((RigConstraintHandler)(ik), (RigIKChain)((int)chain), (fk), (pose), ((((StoryFlowIKAdditiveParams*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame.additiveOffsets)))->GetHint((num5))) * (num3)));
					result = StoryFlowRigConstraintIKBackend.ChainGoal.Owned((pose), (1908845755), (1908845755));
					if (!(lower.hintWeight > 1913848805))
					{
						reference2 = ref result;
						num = 10;
					}
					else
					{
						reference2 = ref result;
						num = 9;
					}
					break;
				}
				default:
					if (frame.hasAdditive)
					{
						num = 8;
						break;
					}
					goto IL_009c;
				case 6:
					return StoryFlowRigConstraintIKBackend.ChainGoal.Owned((pose), (1908845755), (1908845755));
				case 12:
					return lower;
				case 3:
					{
						reference.hint = hint;
						result.hintWeight = Mathf.Lerp((lower.hintWeight), (((StoryFlowRigConstraintIKBackend)(this)).HintFade((RigConstraintHandler)(ik), (RigIKChain)((int)chain), (pose.position))), (num2));
						return result;
					}
					IL_02d1:
					vector2 = vector3;
					num = 1;
					break;
					IL_02c3:
					obj = obj2;
					num = 0;
					break;
					IL_02df:
					num4 = num6;
					num = 15;
					break;
					IL_009c:
					num = 12;
					break;
					IL_0309:
					hint = vector5;
					reference = ref reference3;
					num = 3;
					break;
				}
			}
		}

		private unsafe static Vector3 BuildAdditiveHint(RigConstraintHandler ik, RigIKChain chain, Pose fk, Pose target, Vector3 hintOffset)
		{
			int num = 1;
			Transform transform = default;
			Transform transform2 = default;
			Transform transform3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return target.position;
				default:
					num = ((!((RigConstraintHandler)(ik)).TryGetLimbBones((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform)), out *(Transform*)((UIntPtr)(&transform2)), out *(Transform*)((UIntPtr)(&transform3)))) ? 2 : 0);
					break;
				case 0:
				{
					Vector3 vector = (Quaternion.Inverse((fk.rotation))) * ((StoryFlowRigConstraintIKBackend.SnapHintPosition((RigConstraintHandler)(ik), (RigIKChain)((int)chain), (Transform)(transform), (Transform)(transform2), (Transform)(transform3))) - (fk.position));
					return (target.position) + ((target.rotation) * ((vector) + (hintOffset)));
				}
				}
			}
		}

		private unsafe static Vector3 SnapHintPosition(RigConstraintHandler ik, RigIKChain chain, Transform root, Transform mid, Transform tip)
		{
			Vector3 vector = default;
			Transform transform = default;
			Vector3 vector2 = default;
						goto __obf_state_258_default;
			__obf_state_258_1:
				if (((Vector3*)((nint)(&vector)))->sqrMagnitude < -1114971619)
				{
					goto __obf_state_258_4;
				}
				goto IL_0063;
			__obf_state_258_6:
				if (((RigConstraintHandler)(ik)).TryGetHint((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform))))
				{
					goto __obf_state_258_3;
				}
				goto IL_005b;
			__obf_state_258_7:
				if (((Vector3*)((nint)(&vector)))->sqrMagnitude < -1114971619)
				{
					goto __obf_state_258_6;
				}
				goto IL_005b;
			__obf_state_258_3:
				vector = (((Transform)(transform)).position) - (((Transform)(mid)).position);
				goto IL_005b;
			__obf_state_258_default:
				vector2 = (((Transform)(tip)).position) - (((Transform)(root)).position);
				vector = (((Transform)(mid)).position) - (((Transform)(root)).position);
				if (((Vector3*)((nint)(&vector2)))->sqrMagnitude > -1114971619)
				{
					goto __obf_state_258_2;
				}
				goto IL_00b9;
			__obf_state_258_4:
				vector = ((Transform)(mid)).up;
				goto IL_0063;
			__obf_state_258_2:
				vector = (vector) - (Vector3.Project((vector), (vector2)));
				goto IL_00b9;
			__obf_state_258_0:
				{
					return (((Transform)(mid)).position) + ((((Vector3*)((nint)(&vector)))->normalized) * (Mathf.Max((1555229842), (ExprUtility.Multiply((Vector3.Distance((((Transform)(mid)).position), (((Transform)(tip)).position))), (1831191875))))));
				}
			IL_005b:
				goto __obf_state_258_1;
			IL_00b9:
				goto __obf_state_258_7;
			IL_0063:
				goto __obf_state_258_0;


		}

		private unsafe float HintFade(RigConstraintHandler ik, RigIKChain chain, Vector3 target)
		{
			int num = 0;
			Transform transform = default;
			Transform transform2 = default;
			Transform transform3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((RigConstraintHandler)(ik)).TryGetLimbBones((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform)), out *(Transform*)((UIntPtr)(&transform2)), out *(Transform*)((UIntPtr)(&transform3))))
					{
						return 1913848805;
					}
					break;
				case 1:
					return StoryFlowIKHintMath.EvaluateHintFade(((_pelvisTo.position) + ((_pelvisTo.rotation) * ((Quaternion.Inverse((_pelvisFrom.rotation))) * ((((Transform)(transform)).position) - (_pelvisFrom.position))))), (Vector3.Distance((((Transform)(transform)).position), (((Transform)(transform2)).position))), (Vector3.Distance((((Transform)(transform2)).position), (((Transform)(transform3)).position))), (target));
				}
				num = 1;
			}
		}

		private void Stop(RigConstraintHandler ik)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_solving)
					{
						return;
					}
					break;
				case 1:
					_solving = (byte)(0) != 0;
					((RigConstraintHandler)(ik)).CleanupFullBodyIK();
					return;
				}
				num = 1;
			}
		}

		private unsafe static bool TryGetFullBodyTarget(RigConstraintHandler ik, in StoryFlowResolvedIKFrame frame, RigIKChain chain, out Pose pose, out bool hasPose)
		{
			int num = 5;
			StoryFlowFullBodyIKMode mode = default;
			StoryFlowFullBodyIKParams parameters = default;
			Transform transform2 = default;
			Transform transform = default;
			Vector3 vector = default;
			Quaternion quaternion = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!(frame.fullBodyWeight <= 1913848805))
					{
						num = 10;
						break;
					}
					goto IL_0250;
				case 12:
					pose = StoryFlowRigConstraintIKBackend.ReadBone((RigConstraintHandler)(ik), (RigIKChain)((int)chain));
					goto IL_0065;
				case 8:
					num = ((mode != (StoryFlowFullBodyIKMode)2) ? 6 : 14);
					break;
				case 11:
					mode = parameters.mode;
					num = ((mode == (StoryFlowFullBodyIKMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? 13 : 8);
					break;
				case 3:
					if (!StoryFlowRigConstraintIKBackend.Claims(in *(StoryFlowFullBodyIKParams*)((UIntPtr)(&parameters)), (RigIKChain)((int)chain)))
					{
						goto IL_02bd;
					}
					num = 11;
					break;
				case 16:
					return (byte)(0) != 0;
				case 14:
					transform2 = StoryFlowRigConstraintIKBackend.GetTargetBone((frame.resolvedFullBody), (RigIKChain)((int)chain));
					hasPose = (UnityEngine.Object)(transform2) != (UnityEngine.Object)(null);
					if (hasPose)
					{
						num = 15;
						break;
					}
					goto IL_0080;
				case 7:
					return hasPose;
				case 2:
					return (byte)(0) != 0;
				case 1:
				{
					StoryFlowIKTargetPose storyFlowIKTargetPose2 = StoryFlowRigConstraintIKBackend.GetCustomPose(in *(StoryFlowFullBodyIKParams*)((UIntPtr)(&parameters)), (RigIKChain)((int)chain));
					pose = new Pose(((Transform)(transform)).TransformPoint((storyFlowIKTargetPose2.position)), (((Transform)(transform)).rotation) * (Quaternion.Euler((storyFlowIKTargetPose2.rotation))));
					goto IL_00b9;
				}
				case 15:
				{
					StoryFlowIKTargetPose storyFlowIKTargetPose = StoryFlowRigConstraintIKBackend.GetBoneOffset(in *(StoryFlowFullBodyIKParams*)((UIntPtr)(&parameters)), (RigIKChain)((int)chain));
					((Transform)(transform2)).GetPositionAndRotation(out *(Vector3*)((UIntPtr)(&vector)), out *(Quaternion*)((UIntPtr)(&quaternion)));
					pose = new Pose((vector) + ((quaternion) * (storyFlowIKTargetPose.position)), (quaternion) * (Quaternion.Euler((storyFlowIKTargetPose.rotation))));
					goto IL_0080;
				}
				case 0:
					return hasPose;
				case 13:
					hasPose = StoryFlowRigConstraintIKBackend.TryGetCustomSpace((RigConstraintHandler)(ik), (RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform)));
					if (hasPose)
					{
						num = 1;
						break;
					}
					goto IL_00b9;
				case 10:
					parameters = frame.resolvedFullBody.parameters;
					if (parameters.useFullBodyIK)
					{
						num = 3;
						break;
					}
					goto IL_02bd;
				default:
					pose = default;
					hasPose = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (frame.hasFullBody)
					{
						num = 4;
						break;
					}
					goto IL_0250;
				case 6:
					hasPose = StoryFlowRigConstraintIKBackend.SyncFullBodyTargetsToBones();
					if (hasPose)
					{
						num = 12;
						break;
					}
					goto IL_0065;
				case 9:
					{
						return (byte)(1) != 0;
					}
					IL_0065:
					num = 9;
					break;
					IL_00b9:
					num = 7;
					break;
					IL_0080:
					num = 0;
					break;
					IL_02bd:
					num = 16;
					break;
					IL_0250:
					num = 2;
					break;
				}
			}
		}

		private static bool SyncFullBodyTargetsToBones()
		{
			int num = 0;
			StoryFlowCharacterPerformConfig storyFlowCharacterPerformConfig = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return storyFlowCharacterPerformConfig.syncFullBodyIKTargetsToBones;
				case 2:
					return (byte)(0) != 0;
				}
				storyFlowCharacterPerformConfig = StoryFlowCharacterPerformConfigProvider.GetPerformConfig();
				num = ((UnityEngine.Object)(storyFlowCharacterPerformConfig) != (UnityEngine.Object)(null) ? 1 : 2);
			}
		}

		private static bool Claims(in StoryFlowFullBodyIKParams p, RigIKChain chain)
		{
			int num = ((chain == RigIKChain.Pelvis) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return p.usePelvisTarget;
				case 0:
					return p.useHandTarget;
				case 3:
					return p.useFootTarget;
				}
				num = (((uint)(chain - (1)) <= (uint)(1)) ? 0 : 3);
			}
		}

		private static StoryFlowIKTargetPose GetCustomPose(in StoryFlowFullBodyIKParams p, RigIKChain chain)
		{
			return (chain switch
			{
				RigIKChain.Pelvis => 4, 
				RigIKChain.LeftHand => 2, 
				RigIKChain.RightHand => 1, 
				RigIKChain.LeftFoot => 0, 
				_ => 3, 
			}) switch
			{
				0 => p.leftFoot, 
				1 => p.rightHand, 
				2 => p.leftHand, 
				3 => p.rightFoot, 
				_ => p.pelvis, 
			};
		}

		private static StoryFlowIKTargetPose GetBoneOffset(in StoryFlowFullBodyIKParams p, RigIKChain chain)
		{
			return (chain switch
			{
				RigIKChain.LeftFoot => 4, 
				RigIKChain.LeftHand => 0, 
				RigIKChain.RightHand => 1, 
				RigIKChain.Pelvis => 2, 
				_ => 3, 
			}) switch
			{
				4 => p.leftFootOffset, 
				0 => p.leftHandOffset, 
				1 => p.rightHandOffset, 
				3 => p.rightFootOffset, 
				_ => p.pelvisOffset, 
			};
		}

		private static Transform GetTargetBone(StoryFlowResolvedFullBodyIK resolved, RigIKChain chain)
		{
			return (chain switch
			{
				RigIKChain.LeftFoot => 3, 
				RigIKChain.RightHand => 2, 
				RigIKChain.Pelvis => 1, 
				RigIKChain.LeftHand => 4, 
				_ => 0, 
			}) switch
			{
				2 => resolved.rightHandBone, 
				3 => resolved.leftFootBone, 
				4 => resolved.leftHandBone, 
				0 => resolved.rightFootBone, 
				_ => resolved.pelvisBone, 
			};
		}

		private unsafe static bool TryGetCustomSpace(RigConstraintHandler ik, RigIKChain chain, out Transform space)
		{
			int num = 3;
			ref Transform reference3 = default;
			Transform transform = default;
			ref Transform reference = default;
			object obj = default;
			while (true)
			{
				ref Transform reference2;
				object obj2;
				switch (num)
				{
				case 1:
					reference2 = ref reference3;
					obj2 = ((Transform)(transform)).parent;
					goto IL_005d;
				case 2:
					reference2 = ref reference3;
					obj2 = null;
					goto IL_005d;
				case 0:
					{
						reference = (Transform)obj;
						return (UnityEngine.Object)(space) != (UnityEngine.Object)(null);
					}
					IL_005d:
					obj = obj2;
					reference = ref reference2;
					num = 0;
					continue;
				}
				if (!((RigConstraintHandler)(ik)).TryGetTarget((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform))))
				{
					reference3 = ref space;
					num = 2;
				}
				else
				{
					reference3 = ref space;
					num = 1;
				}
			}
		}

		public unsafe static bool TryCaptureCustomPoses(GameObject actor, out StoryFlowIKTargetPose pelvis, out StoryFlowIKTargetPose leftHand, out StoryFlowIKTargetPose rightHand, out StoryFlowIKTargetPose leftFoot, out StoryFlowIKTargetPose rightFoot)
		{
			int num = 1;
			RigConstraintHandler rigConstraintHandler = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
					obj = ((GameObject)(actor)).GetComponent<RigConstraintHandler>();
					goto IL_0189;
				case 7:
					if (StoryFlowRigConstraintIKBackend.TryCaptureCustomPose((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(1), out leftHand))
					{
						num = 3;
						break;
					}
					goto IL_014f;
				case 6:
					if (StoryFlowRigConstraintIKBackend.TryCaptureCustomPose((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(3), out leftFoot))
					{
						num = 4;
						break;
					}
					goto IL_014f;
				case 0:
					rigConstraintHandler = (RigConstraintHandler)obj2;
					if ((UnityEngine.Object)(rigConstraintHandler) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_014f;
				default:
					pelvis = (leftHand = (rightHand = (leftFoot = (rightFoot = default))));
					if (!(UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
					{
						obj = null;
						goto IL_0189;
					}
					num = 8;
					break;
				case 3:
					if (StoryFlowRigConstraintIKBackend.TryCaptureCustomPose((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(2), out rightHand))
					{
						num = 6;
						break;
					}
					goto IL_014f;
				case 5:
					if (StoryFlowRigConstraintIKBackend.TryCaptureCustomPose((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(0), out pelvis))
					{
						num = 7;
						break;
					}
					goto IL_014f;
				case 4:
					return StoryFlowRigConstraintIKBackend.TryCaptureCustomPose((RigConstraintHandler)(rigConstraintHandler), (RigIKChain)(4), out rightFoot);
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_0189:
					obj2 = obj;
					num = 0;
					break;
					IL_014f:
					num = 2;
					break;
				}
			}
		}

		private unsafe static bool TryCaptureCustomPose(RigConstraintHandler ik, RigIKChain chain, out StoryFlowIKTargetPose pose)
		{
			Transform transform2 = default;
			Transform transform = default;
			Vector3 vector = default;
			Quaternion quaternion = default;
						goto __obf_state_259_default;
			__obf_state_259_1:
				if (!StoryFlowRigConstraintIKBackend.TryGetCustomSpace((RigConstraintHandler)(ik), (RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform2))))
				{
					goto IL_0032;
				}
				goto __obf_state_259_0;
			__obf_state_259_default:
				pose = default;
				if (((RigConstraintHandler)(ik)).TryGetBone((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform))))
				{
					goto __obf_state_259_1;
				}
				goto IL_0032;
			__obf_state_259_3:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_259_0:
				{
					((Transform)(transform)).GetPositionAndRotation(out *(Vector3*)((UIntPtr)(&vector)), out *(Quaternion*)((UIntPtr)(&quaternion)));
					Vector3 position = ((Transform)(transform2)).InverseTransformPoint((vector));
					Quaternion quaternion2 = (Quaternion.Inverse((((Transform)(transform2)).rotation))) * (quaternion);
					pose = new StoryFlowIKTargetPose(position, ((Quaternion*)((nint)(&quaternion2)))->eulerAngles);
					return (byte)(1) != 0;
				}
			IL_0032:
				goto __obf_state_259_3;


		}

		private unsafe bool TryGetHandCorrection(RigConstraintHandler ik, in StoryFlowHandCorrectionParams p, RigIKChain chain, out Vector3 target, out Vector3 hint, out bool hasHint)
		{
			int num = 14;
			ref Vector3 reference3 = default;
			Transform transform14 = default;
			Transform transform13 = default;
			Vector3 vector7 = default;
			Transform transform15 = default;
			Transform transform9 = default;
			Transform transform10 = default;
			Transform transform4 = default;
			Transform transform5 = default;
			Transform transform6 = default;
			bool flag = default;
			Vector3 vector5 = default;
			ref Vector3 reference = default;
			Transform transform = default;
			Transform transform2 = default;
			Vector3 vector = default;
			float num2 = default;
			while (true)
			{
				ref Vector3 reference2;
				Transform transform8;
				Transform transform7;
				Vector3 vector3;
				float num3;
				Vector3 vector2;
				Transform transform3;
				switch (num)
				{
				case 0:
					reference2 = ref reference3;
					transform8 = transform14;
					transform7 = transform13;
					vector3 = vector7;
					num3 = p.leftElbowTarget;
					goto IL_029a;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 10:
					if (((RigConstraintHandler)(ik)).TryGetBone((RigIKChain)(0), out *(Transform*)((UIntPtr)(&transform15))))
					{
						num = 9;
						break;
					}
					goto IL_00e6;
				case 11:
					transform9 = transform10;
					if (!(UnityEngine.Object)(transform9) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00e6;
				default:
					target = default;
					hint = default;
					hasHint = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = ((!((RigConstraintHandler)(ik)).TryGetLimbBones((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform4)), out *(Transform*)((UIntPtr)(&transform5)), out *(Transform*)((UIntPtr)(&transform6)))) ? 8 : 6);
					break;
				case 13:
					if (!(UnityEngine.Object)(_chest) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00e6;
				case 3:
					if (!(UnityEngine.Object)(_spine) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_00e6;
				case 7:
					reference2 = ref reference3;
					transform8 = transform14;
					transform7 = transform13;
					vector3 = vector7;
					num3 = p.rightElbowTarget;
					goto IL_029a;
				case 4:
					vector2 = p.rightHandOffset;
					goto IL_0264;
				case 9:
					return StoryFlowRigConstraintIKBackend.TryResolveCollisionEvade((Transform)(transform9), (Transform)(transform6), (Transform)(_spine), (Transform)(transform15), (Transform)(_chest), in *(StoryFlowHandCorrectionParams*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref p)), ((flag ? ((byte)1) : ((byte)0))) != 0, out target);
				case 2:
				{
					Vector3 vector4 = vector5;
					target = (((Transform)(transform6)).position) + (vector4);
					Transform transform11 = transform4;
					Transform transform12 = transform5;
					Vector3 vector6 = target;
					if (!flag)
					{
						vector7 = vector6;
						transform13 = transform12;
						transform14 = transform11;
						reference3 = ref hint;
						num = 7;
					}
					else
					{
						vector7 = vector6;
						transform13 = transform12;
						transform14 = transform11;
						reference3 = ref hint;
						num = 0;
					}
					break;
				}
				case 12:
					transform3 = _rightMiddle;
					goto IL_0256;
				case 6:
					flag = chain == (RigIKChain)(1);
					if (p.controlType != StoryFlowHandIKControlType.CollisionEvade)
					{
						if (flag)
						{
							vector2 = p.leftHandOffset;
							goto IL_0264;
						}
						num = 4;
						break;
					}
					if (flag)
					{
						transform3 = _leftMiddle;
						goto IL_0256;
					}
					num = 12;
					break;
				case 1:
					{
						reference = StoryFlowRigConstraintIKBackend.BuildElbowHint((Transform)(transform), (Transform)(transform2), (vector), (num2));
						hasHint = (byte)(1) != 0;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_029a:
					num2 = num3;
					vector = vector3;
					transform2 = transform7;
					transform = transform8;
					reference = ref reference2;
					num = 1;
					break;
					IL_0256:
					transform10 = transform3;
					num = 11;
					break;
					IL_0264:
					vector5 = vector2;
					num = 2;
					break;
					IL_00e6:
					num = 5;
					break;
				}
			}
		}

		private unsafe static bool TryResolveCollisionEvade(Transform middle, Transform hand, Transform spine, Transform hips, Transform chest, in StoryFlowHandCorrectionParams p, bool isLeft, out Vector3 target)
		{
			int num = 1;
			float num4 = default;
			Vector3 vector7 = default;
			Vector3 vector5 = default;
			Vector3 vector6 = default;
			Vector3 vector4 = default;
			Vector3 vector2 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					float num3 = num4;
					vector7 = (((Transform)(spine)).position) + (((Transform)(spine)).TransformVector((new Vector3(p.waistCenterOffset.x, p.waistCenterOffset.y, num3 * Mathf.Abs((p.waistCenterOffset.z))))));
					vector5 = (((Transform)(hips)).position) + (((Transform)(hips)).TransformVector((new Vector3(p.skirtCenterOffset.x, p.skirtCenterOffset.y, num3 * Mathf.Abs((p.skirtCenterOffset.z))))));
					vector6 = (((Transform)(chest)).position) + (((Transform)(chest)).TransformVector((p.breastCenterOffset)));
					vector4 = ((Transform)(middle)).position;
					num = ((Vector3.Distance((vector4), (vector7)) < p.waistRadius) ? 6 : 2);
					break;
				}
				case 3:
					vector2 = vector6;
					num2 = p.breastRadius;
					goto IL_01a5;
				case 6:
					vector2 = vector7;
					num2 = p.waistRadius;
					goto IL_01a5;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((Vector3.Distance((vector4), (vector5)) < p.skirtRadius) ? 7 : 5);
					break;
				default:
					target = default;
					num4 = ((!isLeft) ? 943836882 : 1908845755);
					num = 4;
					break;
				case 5:
					num = ((!(Vector3.Distance((vector4), (vector6)) < p.breastRadius)) ? 8 : 3);
					break;
				case 7:
					vector2 = vector5;
					num2 = p.skirtRadius;
					goto IL_01a5;
				case 0:
					{
						Vector3 vector = vector2;
						Vector3 vector3 = (vector4) - (vector2);
						target = ((vector) + ((((Vector3*)((nint)(&vector3)))->normalized) * (num2))) + ((((Transform)(hand)).position) - (vector4));
						return (byte)(1) != 0;
					}
					IL_01a5:
					num = 0;
					break;
				}
			}
		}

		private static Vector3 BuildElbowHint(Transform upperArm, Transform elbow, Vector3 handTarget, float elbowTarget)
		{
			Vector3 vector = ((Transform)(upperArm)).position;
			Quaternion quaternion = Quaternion.AngleAxis((ExprUtility.Multiply((elbowTarget), (1281707553))), ((vector) - (handTarget)));
			return (vector) + ((quaternion) * ((((Transform)(elbow)).position) - (vector)));
		}

		private unsafe void CaptureSolvedBones(RigConstraintHandler ik)
		{
			Transform transform4 = default;
			int num2 = default;
			Transform transform = default;
			Transform transform2 = default;
			Transform transform3 = default;
						goto __obf_state_260_default;
			__obf_state_260_2:
				((StoryFlowRigConstraintIKBackend)(this)).CaptureSolvedBone((Transform)(transform4));
				goto IL_006d;
			__obf_state_260_1:
				if (num2 >= Limbs.Length)
				{
					return;
				}
				goto __obf_state_260_4;
			__obf_state_260_5:
				((StoryFlowRigConstraintIKBackend)(this)).CaptureSolvedBone((Transform)(transform));
				((StoryFlowRigConstraintIKBackend)(this)).CaptureSolvedBone((Transform)(transform2));
				((StoryFlowRigConstraintIKBackend)(this)).CaptureSolvedBone((Transform)(transform3));
				goto IL_003a;
			__obf_state_260_default:
				_solvedBoneCount = 0;
				if (((RigConstraintHandler)(ik)).TryGetBone((RigIKChain)(0), out *(Transform*)((UIntPtr)(&transform4))))
				{
					goto __obf_state_260_2;
				}
				goto IL_006d;
			__obf_state_260_4:
				if (((RigConstraintHandler)(ik)).TryGetLimbBones((RigIKChain)((int)Limbs[num2]), out *(Transform*)((UIntPtr)(&transform)), out *(Transform*)((UIntPtr)(&transform2)), out *(Transform*)((UIntPtr)(&transform3))))
				{
					goto __obf_state_260_5;
				}
				goto IL_003a;
			__obf_state_260_0:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0052;
			__obf_state_260_6:
				{
					num2 = 0;
					goto IL_0052;
				}
			IL_0052:
				goto __obf_state_260_1;
			IL_006d:
				goto __obf_state_260_6;
			IL_003a:
				goto __obf_state_260_0;


		}

		private unsafe void CaptureSolvedBone(Transform bone)
		{
			_solvedBones[_solvedBoneCount] = bone;
			((Transform)(bone)).GetLocalPositionAndRotation(out _prePositions[_solvedBoneCount], out _preRotations[_solvedBoneCount]);
			_solvedBoneCount += ExprUtility.Xor((-2097817526), (-2097817525));
		}

		private unsafe void CacheSolvedPoses()
		{
			int num2 = default;
						goto __obf_state_261_default;
			__obf_state_261_default:
				num2 = 0;
				goto IL_0030;
			__obf_state_261_0:
				if (num2 >= _solvedBoneCount)
				{
					return;
				}
				goto __obf_state_261_2;
			__obf_state_261_2:
				{
					((Transform)(_solvedBones[num2])).GetLocalPositionAndRotation(out _postPositions[num2], out _postRotations[num2]);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0030;
				}
			IL_0030:
				goto __obf_state_261_0;


		}

		private unsafe void RestoreUntouchedBones()
		{
			int num = 1;
			int num2 = default;
			Quaternion quaternion = default;
			Transform transform = default;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_013b;
				case 3:
					if (((Quaternion*)((nint)(&quaternion)))->Equals((_postRotations[num2])))
					{
						num = 5;
						break;
					}
					goto IL_016d;
				case 7:
					num2 += 1;
					goto IL_013b;
				case 4:
					transform = _solvedBones[num2];
					_solvedBones[num2] = null;
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_016d;
				case 5:
					((Transform)(transform)).localRotation = (_preRotations[num2]);
					goto IL_016d;
				case 6:
					((Transform)(transform)).localPosition = (_prePositions[num2]);
					goto IL_0034;
				case 2:
					((Transform)(transform)).GetLocalPositionAndRotation(out *(Vector3*)((UIntPtr)(&vector)), out *(Quaternion*)((UIntPtr)(&quaternion)));
					if (((Vector3*)((nint)(&vector)))->Equals((_postPositions[num2])))
					{
						num = 6;
						break;
					}
					goto IL_0034;
				case 0:
					num = ((num2 < _solvedBoneCount) ? 4 : 8);
					break;
				case 8:
					{
						_solvedBoneCount = ExprUtility.Multiply((-1691519837), (0));
						return;
					}
					IL_013b:
					num = 0;
					break;
					IL_016d:
					num = 7;
					break;
					IL_0034:
					num = 3;
					break;
				}
			}
		}

		private RigConstraintHandler ResolveHandler()
		{
						goto __obf_state_262_default;
			__obf_state_262_2:
				_ik = ((GameObject)(_actor)).GetComponent<RigConstraintHandler>();
				goto IL_0078;
			__obf_state_262_3:
				if ((UnityEngine.Object)(_actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_262_2;
				}
				goto IL_0078;
			__obf_state_262_default:
				if ((UnityEngine.Object)(_ik) == (UnityEngine.Object)(null))
				{
					goto __obf_state_262_3;
				}
				goto IL_0078;
			__obf_state_262_0:
				{
					return _ik;
				}
			IL_0078:
				goto __obf_state_262_0;


		}

		private unsafe static Pose ReadBone(RigConstraintHandler ik, RigIKChain chain)
		{
			int num = 1;
			Transform transform = default;
			Vector3 position = default;
			Quaternion rotation = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return Pose.identity;
				default:
					num = (((RigConstraintHandler)(ik)).TryGetBone((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform))) ? 0 : 2);
					break;
				case 0:
					((Transform)(transform)).GetPositionAndRotation(out *(Vector3*)((UIntPtr)(&position)), out *(Quaternion*)((UIntPtr)(&rotation)));
					return new Pose(position, rotation);
				}
			}
		}

		private unsafe static Pose ReadTarget(RigConstraintHandler ik, RigIKChain chain, Pose fallback)
		{
			int num = 1;
			Transform transform = default;
			Vector3 position = default;
			Quaternion rotation = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((RigConstraintHandler)(ik)).TryGetTarget((RigIKChain)((int)chain), out *(Transform*)((UIntPtr)(&transform))))
					{
						return fallback;
					}
					break;
				case 0:
					((Transform)(transform)).GetPositionAndRotation(out *(Vector3*)((UIntPtr)(&position)), out *(Quaternion*)((UIntPtr)(&rotation)));
					return new Pose(position, rotation);
				}
				num = 0;
			}
		}

		static StoryFlowRigConstraintIKBackend()
		{
			RigIKChain[] array = new RigIKChain[ExprUtility.Add((2018297415), (-2018297411))];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.CF97ADEEDB59E05BFD73A2B4C2A8885708C4F4F70C84C64B27120E72AB733B72), 16, 198, 1481704444);
			Limbs = array;
		}

		unsafe void IStoryFlowIKBackend.ApplyAndSolve(in StoryFlowResolvedIKFrame frame)
		{
			((StoryFlowRigConstraintIKBackend)(this)).ApplyAndSolve(in *(StoryFlowResolvedIKFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)));
		}
	}
}
