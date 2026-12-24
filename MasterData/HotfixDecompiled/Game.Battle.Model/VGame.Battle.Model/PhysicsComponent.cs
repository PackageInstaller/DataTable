namespace VGame.Battle.Model
{
	public class PhysicsComponent : Entity, IAwake, IDestroy, IReset, IBattleLogicComponent
	{
		public FP MaxStableSlopeAngle;

		public FP MinAirSpeed;

		public FP MaxStepHeight;

		public FP MaxVelocityForLedgeSnap;

		public FP MaxStableDistanceFromLedge;

		public FP MaxStableDenivelationAngle;

		public bool AllowSteppingWithoutStableGrounding;

		public FP MinRequiredStepDepth;

		public bool InteractiveRigidbodyHandling;

		public bool LedgeAndDenivelationHandling;

		public FP GroundDetectionExtraDistance;

		public int MaxMovementIterations;

		public bool CheckMovementInitialOverlaps;

		public StepHandlingMethod StepHandling;

		public bool KillRemainingMovementWhenExceedMaxMovementIterations;

		public bool KillVelocityWhenExceedMaxMovementIterations;

		public TSVector WillSelfVelocity;

		public TSVector AttachedVelocity;

		public FP SpeedLimit;

		public TSVector CharacterUp;

		public TSVector CharacterForward;

		public TSVector CharacterRight;

		public TSVector InitialSimulationPosition;

		public TSQuaternion InitialSimulationRotation;

		public TSVector InitialTickPosition;

		public TSQuaternion InitialTickRotation;

		public bool MovePositionDirty;

		public TSVector MovePositionTarget;

		public bool MoveRotationDirty;

		public TSQuaternion MoveRotationTarget;

		public bool SolveMovementCollisions;

		public CharacterTransientGroundingReport LastGroundingStatus;

		public CharacterGroundingReport GroundingStatus;

		public bool _mustUnground;

		public FP _mustUngroundTimeCounter;

		public FP _mustUngroundVelocity;

		public TSVector CachedWorldUp;

		public TSVector CachedWorldForward;

		public TSVector CachedWorldRight;

		public TSVector CachedZeroVector;

		public bool _lastSolvedOverlapNormalDirty;

		public int _overlapsCount;

		public OverlapResult[] _overlaps;

		public bool _solveGrounding;

		public int _rigidbodyProjectionHitCount;

		public RigidbodyProjectionHit[] _internalRigidbodyProjectionHits;

		public bool _isMovingFromAttachedRigidbody;

		public bool LastMovementIterationFoundAnyGround;

		public TSVector LastRealMovement;

		public TSVector LastWillVelocity;

		internal TSVector _characterTransformToCapsuleCenter;

		internal TSVector _characterTransformToCapsuleBottom;

		internal TSVector _characterTransformToCapsuleTop;

		internal TSVector _characterTransformToCapsuleBottomHemi;

		internal TSVector _characterTransformToCapsuleTopHemi;

		public FP _rotationVelocity;

		public bool ignoreFloat;

		public static FP CollisionOffset = (FP)(755033775);

		public static int MaxHitsBudget = 16;

		public static int MaxCollisionBudget = 16;

		public static int MaxGroundingSweepIterations = 2;

		public static FP GroundProbeReboundDistance = (FP)(365246041);

		public static FP GroundProbingBackstepDistance = (FP)(1657413863);

		public static int MaxRigidbodyOverlapsCount = 16;

		public static FP SweepProbingBackstepDistance = (FP)(881761525);

		public static FP MinDistanceForLedge = (FP)(1555229842);

		public static FP SecondaryProbesVertical = (FP)(365246041);

		public static FP SecondaryProbesHorizontal = (FP)(269102542);

		public static FP CorrelationForVerticalObstruction = (FP)(755033775);

		public static FP SteppingForwardDistance = (FP)(-1860229462);

		public static FP MinimumGroundProbingDistance = (FP)(-690702318);

		public static FP MinVelocityMagnitude = (FP)(755033775);

		public FP CapsuleRadius
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				PhysicsComponent physicsComponent = default;
				FP fP = default;
				while (true)
				{
					PhysicsComponent physicsComponent2;
					FP fP2;
					switch (num)
					{
					case 0:
						physicsComponent2 = physicsComponent;
						fP2 = __TraceHelpers.W_FP((fP), (111983986));
						goto IL_0050;
					default:
						physicsComponent2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							physicsComponent = physicsComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 2:
						{
							physicsComponent.<CapsuleRadius>k__BackingField = fP;
							return;
						}
						IL_0050:
						fP = fP2;
						physicsComponent = physicsComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public FP CapsuleHeight
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				PhysicsComponent physicsComponent = default;
				FP fP = default;
				while (true)
				{
					PhysicsComponent physicsComponent2;
					FP fP2;
					switch (num)
					{
					case 2:
						physicsComponent2 = physicsComponent;
						fP2 = __TraceHelpers.W_FP((fP), (18066131));
						goto IL_0050;
					default:
						physicsComponent2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							physicsComponent = physicsComponent2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 1:
						{
							physicsComponent.<CapsuleHeight>k__BackingField = fP;
							return;
						}
						IL_0050:
						fP = fP2;
						physicsComponent = physicsComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public FP CapsuleYOffset
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				PhysicsComponent physicsComponent = default;
				FP fP = default;
				while (true)
				{
					PhysicsComponent physicsComponent2;
					FP fP2;
					switch (num)
					{
					case 0:
						physicsComponent2 = physicsComponent;
						fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Multiply((614481655), (-733353332))));
						goto IL_0059;
					default:
						physicsComponent2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							physicsComponent = physicsComponent2;
							num = 0;
							break;
						}
						goto IL_0059;
					case 2:
						{
							physicsComponent.<CapsuleYOffset>k__BackingField = fP;
							return;
						}
						IL_0059:
						fP = fP2;
						physicsComponent = physicsComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public TSVector SelfVelocity
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				PhysicsComponent physicsComponent = default;
				TSVector tSVector = default;
				while (true)
				{
					PhysicsComponent physicsComponent2;
					TSVector tSVector2;
					switch (num)
					{
					case 2:
						physicsComponent2 = physicsComponent;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (0x7854E413 ^ 1932364739));
						goto IL_0050;
					default:
						physicsComponent2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							physicsComponent = physicsComponent2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 0:
						{
							physicsComponent.<SelfVelocity>k__BackingField = tSVector;
							return;
						}
						IL_0050:
						tSVector = tSVector2;
						physicsComponent = physicsComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public TSVector CurrentVelocity => WillSelfVelocity;

		public TSVector GlobalVelocity => (((PhysicsComponent)(this)).SelfVelocity) + (AttachedVelocity);

		public TSVector TransientPosition
		{
			get
			{
				return ((Unit)(((Entity)(this)).GetParent<Unit>())).Position;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((Unit)(((Entity)(this)).GetParent<Unit>())).LerpTransform((value), (((Unit)(((Entity)(this)).GetParent<Unit>())).Rotation), (((Unit)(((Entity)(this)).GetParent<Unit>())).LocalScale));
					return;
				}
				TraceRt.E0((40604977));
				goto IL_0020;
			}
		}

		public TSQuaternion TransientRotation
		{
			get
			{
				return ((Unit)(((Entity)(this)).GetParent<Unit>())).Rotation;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_000b;
				}
				goto IL_00cb;
				IL_00cb:
				num = 7;
				goto IL_000b;
				IL_000b:
				PhysicsComponent physicsComponent4 = default;
				TSVector tSVector4 = default;
				PhysicsComponent physicsComponent2 = default;
				TSVector tSVector2 = default;
				PhysicsComponent physicsComponent = default;
				TSVector tSVector = default;
				while (true)
				{
					PhysicsComponent physicsComponent5;
					TSVector tSVector5;
					PhysicsComponent physicsComponent6;
					TSVector tSVector6;
					PhysicsComponent physicsComponent3;
					TSVector tSVector3;
					switch (num)
					{
					case 1:
						physicsComponent5 = physicsComponent4;
						tSVector5 = __TraceHelpers.W_TSVector((tSVector4), (424344542));
						goto IL_016b;
					case 7:
						((Unit)(((Entity)(this)).GetParent<Unit>())).LerpTransform((((Unit)(((Entity)(this)).GetParent<Unit>())).Position), (value), (((Unit)(((Entity)(this)).GetParent<Unit>())).LocalScale));
						physicsComponent5 = this;
						tSVector5 = (value) * (CachedWorldUp);
						if (TraceRt.On)
						{
							tSVector4 = tSVector5;
							physicsComponent4 = physicsComponent5;
							num = 1;
							continue;
						}
						goto IL_016b;
					case 5:
						physicsComponent6 = physicsComponent2;
						tSVector6 = __TraceHelpers.W_TSVector((tSVector2), (235731665));
						goto IL_0186;
					case 3:
						physicsComponent3 = physicsComponent;
						tSVector3 = __TraceHelpers.W_TSVector((tSVector), (424968363));
						goto IL_01a3;
					case 4:
						physicsComponent4.CharacterUp = tSVector4;
						physicsComponent6 = this;
						tSVector6 = (value) * (CachedWorldForward);
						if (TraceRt.On)
						{
							tSVector2 = tSVector6;
							physicsComponent2 = physicsComponent6;
							num = 5;
							continue;
						}
						goto IL_0186;
					case 2:
						physicsComponent2.CharacterForward = tSVector2;
						physicsComponent3 = this;
						tSVector3 = (value) * (CachedWorldRight);
						if (TraceRt.On)
						{
							tSVector = tSVector3;
							physicsComponent = physicsComponent3;
							num = 3;
							continue;
						}
						goto IL_01a3;
					case 6:
						{
							physicsComponent.CharacterRight = tSVector;
							return;
						}
						IL_016b:
						tSVector4 = tSVector5;
						physicsComponent4 = physicsComponent5;
						num = 4;
						continue;
						IL_01a3:
						tSVector = tSVector3;
						physicsComponent = physicsComponent3;
						num = 6;
						continue;
						IL_0186:
						tSVector2 = tSVector6;
						physicsComponent2 = physicsComponent6;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((94190735));
				goto IL_00cb;
			}
		}

		public bool IgnoreFloat
		{
			get
			{
				return ignoreFloat;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 1;
				goto IL_0008;
				IL_0008:
				PhysicsComponent physicsComponent = default;
				int num2 = default;
				while (true)
				{
					PhysicsComponent physicsComponent2;
					int num3;
					switch (num)
					{
					case 0:
						physicsComponent2 = physicsComponent;
						num3 = TraceRt.WI((num2), (18375473));
						goto IL_007a;
					case 1:
						physicsComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							physicsComponent = physicsComponent2;
							num = 0;
							continue;
						}
						goto IL_007a;
					case 3:
						{
							physicsComponent.ignoreFloat = (byte)num2 != 0;
							return;
						}
						IL_007a:
						num2 = num3;
						physicsComponent = physicsComponent2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E1((67379368), (value ? 1 : 0));
				goto IL_0031;
			}
		}

		public PhysicsComponent()
		{
			CapsuleRadius = (FP)(573625729);
			CapsuleHeight = (FP)(-2041078734);
			CapsuleYOffset = (FP)(1674237483);
			MaxStableSlopeAngle = (FP)(497178723);
			MinAirSpeed = (FP)(-300083321);
			MaxStepHeight = (FP)(-1530698754);
			MaxVelocityForLedgeSnap = (FP)(1913848805);
			MaxStableDistanceFromLedge = (FP)(573625729);
			MaxStableDenivelationAngle = (FP)(1281707553);
			MinRequiredStepDepth = (FP)(1657413863);
			InteractiveRigidbodyHandling = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			LedgeAndDenivelationHandling = (byte)(1) != 0;
			GroundDetectionExtraDistance = (FP)(1913848805);
			MaxMovementIterations = 5;
			CheckMovementInitialOverlaps = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			StepHandling = (StepHandlingMethod)ExprUtility.Xor((-2097817526), (-2097817525));
			KillRemainingMovementWhenExceedMaxMovementIterations = (byte)(1) != 0;
			KillVelocityWhenExceedMaxMovementIterations = (byte)(1) != 0;
			SpeedLimit = (FP)(ExprUtility.Multiply((-1691519837), (0)));
			MoveRotationTarget = TSQuaternion.identity;
			SolveMovementCollisions = (byte)(1) != 0;
			_mustUngroundTimeCounter = (FP)(1913848805);
			_mustUngroundVelocity = (FP)(1913848805);
			CachedWorldUp = TSVector.up;
			CachedWorldForward = TSVector.forward;
			CachedWorldRight = TSVector.right;
			CachedZeroVector = TSVector.zero;
			_overlaps = new OverlapResult[MaxRigidbodyOverlapsCount];
			_solveGrounding = (byte)(1) != 0;
			_internalRigidbodyProjectionHits = new RigidbodyProjectionHit[MaxRigidbodyOverlapsCount];
			base..ctor();
		}
	}
}
