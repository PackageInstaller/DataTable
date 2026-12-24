namespace VGame.Battle.Function
{
	[FriendOf(typeof(PhysicsComponent))]
	[FriendOf(typeof(SimpleMoveComponent))]
	public static class PhysicsComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_PhysicsComponent_AwakeSystem : AwakeSystem<PhysicsComponent>
		{
			protected override void Awake(PhysicsComponent self)
			{
				PhysicsComponentSystem.Awake((PhysicsComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_PhysicsComponent_ResetSystem : ResetSystem<PhysicsComponent>
		{
			protected override void Reset(PhysicsComponent self)
			{
				PhysicsComponentSystem.Reset((PhysicsComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this PhysicsComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((PhysicsComponent)(self)).ValidateData();
				return;
			}
			TraceRt.E0((218791950));
			goto IL_003a;
		}

		[EntitySystem]
		private static void Reset(this PhysicsComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				self.WillSelfVelocity = default;
				((PhysicsComponent)(self)).ValidateData();
				return;
			}
			TraceRt.E0((298582738));
			goto IL_003a;
		}

		public static void ReInit(this PhysicsComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				PhysicsComponentSystem.Reset((PhysicsComponent)(self));
				return;
			}
			TraceRt.E0((ExprUtility.Add((993410559), (-867145507))));
			goto IL_0049;
		}

		public static void EnterFrame(this PhysicsComponent self, FP fixedDeltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0052;
			IL_0052:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((PhysicsComponent)(self)).PreSimulationInterpolationUpdate((fixedDeltaTime));
				((PhysicsComponent)(self)).UpdatePhase1((fixedDeltaTime));
				((PhysicsComponent)(self)).UpdatePhase2((fixedDeltaTime));
				return;
			}
			int num2 = 457294091;
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0052;
		}

		public static void PreSimulationInterpolationUpdate(this PhysicsComponent self, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00b6;
			IL_00b6:
			num = 1;
			goto IL_000b;
			IL_000b:
			PhysicsComponent physicsComponent = default;
			TSQuaternion tSQuaternion = default;
			PhysicsComponent physicsComponent3 = default;
			TSVector tSVector2 = default;
			while (true)
			{
				PhysicsComponent physicsComponent4;
				TSQuaternion tSQuaternion2;
				PhysicsComponent physicsComponent2;
				TSVector tSVector;
				switch (num)
				{
				case 4:
					physicsComponent4 = physicsComponent;
					tSQuaternion2 = __TraceHelpers.W_TSQuaternion((tSQuaternion), (237311659));
					goto IL_00fd;
				case 2:
					physicsComponent2 = physicsComponent3;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (250311433));
					goto IL_00e2;
				case 0:
					physicsComponent3.InitialTickPosition = tSVector2;
					physicsComponent4 = self;
					tSQuaternion2 = ((PhysicsComponent)(self)).TransientRotation;
					if (TraceRt.On)
					{
						tSQuaternion = tSQuaternion2;
						physicsComponent = physicsComponent4;
						num = 4;
						continue;
					}
					goto IL_00fd;
				case 1:
					physicsComponent2 = self;
					tSVector = ((PhysicsComponent)(self)).TransientPosition;
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						physicsComponent3 = physicsComponent2;
						num = 2;
						continue;
					}
					goto IL_00e2;
				case 3:
					{
						physicsComponent.InitialTickRotation = tSQuaternion;
						return;
					}
					IL_00fd:
					tSQuaternion = tSQuaternion2;
					physicsComponent = physicsComponent4;
					num = 3;
					continue;
					IL_00e2:
					tSVector2 = tSVector;
					physicsComponent3 = physicsComponent2;
					num = 0;
					continue;
				}
				break;
			}
			int num2 = 461655605;
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_00b6;
		}

		public static void UpdatePhase1(this PhysicsComponent self, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000b;
			}
			goto IL_013d;
			IL_013d:
			num = 0;
			goto IL_000b;
			IL_000b:
			TSVector tSVector2 = default;
			PhysicsComponent physicsComponent6 = default;
			TSVector tSVector6 = default;
			PhysicsComponent physicsComponent14 = default;
			PhysicsComponent physicsComponent2 = default;
			TSQuaternion tSQuaternion = default;
			int num4 = default;
			PhysicsComponent physicsComponent4 = default;
			int num7 = default;
			PhysicsComponent physicsComponent11 = default;
			PhysicsComponent physicsComponent8 = default;
			TSVector tSVector4 = default;
			int num2 = default;
			PhysicsComponent physicsComponent = default;
			while (true)
			{
				PhysicsComponent physicsComponent5;
				TSVector tSVector;
				PhysicsComponent physicsComponent13;
				TSVector tSVector5;
				PhysicsComponent physicsComponent12;
				TSQuaternion tSQuaternion2;
				PhysicsComponent physicsComponent3;
				int num3;
				PhysicsComponent physicsComponent10;
				int num6;
				PhysicsComponent physicsComponent7;
				TSVector tSVector3;
				PhysicsComponent physicsComponent9;
				int num5;
				switch (num)
				{
				case 8:
					physicsComponent5 = self;
					tSVector = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						physicsComponent6 = physicsComponent5;
						num = 7;
						continue;
					}
					goto IL_0499;
				case 25:
					physicsComponent13 = self;
					tSVector5 = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector6 = tSVector5;
						physicsComponent14 = physicsComponent13;
						num = 26;
						continue;
					}
					goto IL_047d;
				case 24:
					physicsComponent12 = physicsComponent2;
					tSQuaternion2 = __TraceHelpers.W_TSQuaternion((tSQuaternion), (365831932));
					goto IL_04d5;
				case 14:
					physicsComponent6.AttachedVelocity = tSVector2;
					goto IL_031c;
				case 17:
					physicsComponent2.InitialSimulationRotation = tSQuaternion;
					physicsComponent3 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						physicsComponent4 = physicsComponent3;
						num = 18;
						continue;
					}
					goto IL_04f3;
				case 2:
					physicsComponent14.WillSelfVelocity = tSVector6;
					goto IL_025e;
				case 12:
					if (!FP.IsNaN((self.AttachedVelocity.z)))
					{
						goto IL_031c;
					}
					goto IL_034b;
				case 27:
					if (!FP.IsNaN((((PhysicsComponent)(self)).SelfVelocity.y)))
					{
						num = 4;
						continue;
					}
					goto IL_0201;
				case 20:
					physicsComponent4._rigidbodyProjectionHitCount = num4;
					physicsComponent10 = self;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num7 = num6;
						physicsComponent11 = physicsComponent10;
						num = 22;
						continue;
					}
					goto IL_0511;
				case 9:
					if (!FP.IsNaN((self.AttachedVelocity.x)))
					{
						num = 10;
						continue;
					}
					goto IL_034b;
				case 4:
					if (FP.IsNaN((((PhysicsComponent)(self)).SelfVelocity.z)))
					{
						goto IL_0201;
					}
					goto IL_020c;
				case 16:
					physicsComponent7 = physicsComponent8;
					tSVector3 = __TraceHelpers.W_TSVector((tSVector4), (5167466));
					goto IL_04b7;
				case 26:
					physicsComponent13 = physicsComponent14;
					tSVector5 = __TraceHelpers.W_TSVector((tSVector6), (205818819));
					goto IL_047d;
				case 15:
					physicsComponent8.InitialSimulationPosition = tSVector4;
					physicsComponent12 = self;
					tSQuaternion2 = ((PhysicsComponent)(self)).TransientRotation;
					if (TraceRt.On)
					{
						tSQuaternion = tSQuaternion2;
						physicsComponent2 = physicsComponent12;
						num = 24;
						continue;
					}
					goto IL_04d5;
				case 10:
					if (!FP.IsNaN((self.AttachedVelocity.y)))
					{
						num = 12;
						continue;
					}
					goto IL_034b;
				case 3:
					if (!FP.IsNaN((self.WillSelfVelocity.y)))
					{
						num = 23;
						continue;
					}
					goto IL_0102;
				case 23:
					if (FP.IsNaN((self.WillSelfVelocity.z)))
					{
						goto IL_0102;
					}
					goto IL_025e;
				case 21:
					physicsComponent11._overlapsCount = num7;
					physicsComponent9 = self;
					num5 = 0;
					if (TraceRt.On)
					{
						num2 = num5;
						physicsComponent = physicsComponent9;
						num = 6;
						continue;
					}
					goto IL_052f;
				case 22:
					physicsComponent10 = physicsComponent11;
					num6 = TraceRt.WI((num7), (18960535));
					goto IL_0511;
				case 5:
					((PhysicsComponent)(self)).SelfVelocity = (TSVector.zero);
					goto IL_020c;
				case 19:
					if (!FP.IsNaN((self.WillSelfVelocity.x)))
					{
						num = 3;
						continue;
					}
					goto IL_0102;
				case 6:
					physicsComponent9 = physicsComponent;
					num5 = TraceRt.WI((num2), (79284870));
					goto IL_052f;
				case 11:
				{
					Unit unit = ((Entity)(self)).GetParent<Unit>();
					((PhysicsComponent)(self)).TransientPosition = (((Unit)(unit)).Position);
					((PhysicsComponent)(self)).TransientRotation = (((Unit)(unit)).Rotation);
					physicsComponent7 = self;
					tSVector3 = ((PhysicsComponent)(self)).TransientPosition;
					if (TraceRt.On)
					{
						tSVector4 = tSVector3;
						physicsComponent8 = physicsComponent7;
						num = 16;
						continue;
					}
					goto IL_04b7;
				}
				case 18:
					physicsComponent3 = physicsComponent4;
					num3 = TraceRt.WI((num4), (410530111));
					goto IL_04f3;
				case 7:
					physicsComponent5 = physicsComponent6;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (136745394));
					goto IL_0499;
				case 0:
					if (!FP.IsNaN((((PhysicsComponent)(self)).SelfVelocity.x)))
					{
						num = 27;
						continue;
					}
					goto IL_0201;
				case 1:
					{
						physicsComponent._lastSolvedOverlapNormalDirty = (byte)num2 != 0;
						PhysicsComponentSystem.HandleMovePosition((PhysicsComponent)(self), (deltaTime));
						PhysicsComponentSystem.InitialGrounded((PhysicsComponent)(self));
						PhysicsComponentSystem.GroundedCheckAndSteping((PhysicsComponent)(self), (deltaTime));
						return;
					}
					IL_04f3:
					num4 = num3;
					physicsComponent4 = physicsComponent3;
					num = 20;
					continue;
					IL_052f:
					num2 = num5;
					physicsComponent = physicsComponent9;
					num = 1;
					continue;
					IL_031c:
					num = 11;
					continue;
					IL_0102:
					num = 25;
					continue;
					IL_04d5:
					tSQuaternion = tSQuaternion2;
					physicsComponent2 = physicsComponent12;
					num = 17;
					continue;
					IL_04b7:
					tSVector4 = tSVector3;
					physicsComponent8 = physicsComponent7;
					num = 15;
					continue;
					IL_020c:
					num = 19;
					continue;
					IL_0499:
					tSVector2 = tSVector;
					physicsComponent6 = physicsComponent5;
					num = 14;
					continue;
					IL_0511:
					num7 = num6;
					physicsComponent11 = physicsComponent10;
					num = 21;
					continue;
					IL_047d:
					tSVector6 = tSVector5;
					physicsComponent14 = physicsComponent13;
					num = 2;
					continue;
					IL_0201:
					num = 5;
					continue;
					IL_034b:
					num = 8;
					continue;
					IL_025e:
					num = 9;
					continue;
				}
				break;
			}
			int num8 = ExprUtility.Add((1542447188), (-1526534009));
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num8), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_013d;
		}

		public unsafe static void UpdatePhase2(this PhysicsComponent self, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000b;
			}
			goto IL_0121;
			IL_0121:
			num = 1;
			goto IL_000b;
			IL_000b:
			PhysicsComponent physicsComponent = default;
			int num2 = default;
			TSVector willSelfVelocity = default;
			PhysicsComponent physicsComponent3 = default;
			TSVector tSVector2 = default;
			PhysicsComponent physicsComponent5 = default;
			TSVector tSVector4 = default;
			while (true)
			{
				PhysicsComponent physicsComponent6;
				int num3;
				PhysicsComponent physicsComponent4;
				TSVector tSVector3;
				PhysicsComponent physicsComponent2;
				TSVector tSVector;
				switch (num)
				{
				case 16:
					physicsComponent6 = physicsComponent;
					num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-514999465), (1172012460))));
					goto IL_03fb;
				case 14:
					PhysicsComponentSystem.HandleAttachRigidbody((PhysicsComponent)(self), (deltaTime));
					willSelfVelocity = self.WillSelfVelocity;
					((PhysicsComponent)(self)).UpdateVelocity(ref *(TSVector*)((UIntPtr)Unsafe.AsPointer(ref self.WillSelfVelocity)), (deltaTime));
					if ((willSelfVelocity.y) != ((0)))
					{
						num = 2;
						continue;
					}
					goto IL_0116;
				case 5:
					if ((((TSVector*)((nint)Unsafe.AsPointer(ref self.WillSelfVelocity)))->magnitude) < (PhysicsComponent.MinVelocityMagnitude))
					{
						num = 9;
						continue;
					}
					goto IL_00e5;
				case 4:
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_FloatApex
					{
						velocityY = TSMath.Abs((self.WillSelfVelocity.y))
					}));
					goto IL_0116;
				case 15:
					physicsComponent3.WillSelfVelocity = tSVector2;
					if ((willSelfVelocity) != (TSVector.zero))
					{
						num = 10;
						continue;
					}
					goto IL_00e5;
				case 11:
					((PhysicsComponent)(self)).TransientPosition = (new TSVector(((PhysicsComponent)(self)).TransientPosition.x, (10), ((PhysicsComponent)(self)).TransientPosition.z));
					return;
				case 2:
					if ((self.WillSelfVelocity.y) != ((0)))
					{
						num = 4;
						continue;
					}
					goto IL_0116;
				case 3:
					physicsComponent5.LastWillVelocity = tSVector4;
					PhysicsComponentSystem.HandleMovementByVelocity((PhysicsComponent)(self), (deltaTime));
					if ((((PhysicsComponent)(self)).TransientPosition.y) <= ((-1000)))
					{
						num = 11;
						continue;
					}
					return;
				case 8:
					((PhysicsComponent)(self)).TransientRotation = (self.MoveRotationTarget);
					physicsComponent6 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						physicsComponent = physicsComponent6;
						num = 16;
						continue;
					}
					goto IL_03fb;
				case 7:
					((PhysicsComponent)(self)).SelfVelocity = ((((PhysicsComponent)(self)).SelfVelocity) + (self.WillSelfVelocity));
					physicsComponent4 = self;
					tSVector3 = self.WillSelfVelocity;
					if (TraceRt.On)
					{
						tSVector4 = tSVector3;
						physicsComponent5 = physicsComponent4;
						num = 12;
						continue;
					}
					goto IL_0437;
				case 1:
				{
					TSQuaternion tSQuaternion = ((PhysicsComponent)(self)).TransientRotation;
					PhysicsComponentSystem.UpdateRotation((PhysicsComponent)(self), ref *(TSQuaternion*)((UIntPtr)(&tSQuaternion)), (deltaTime));
					((PhysicsComponent)(self)).TransientRotation = (tSQuaternion);
					if (self.MoveRotationDirty)
					{
						num = 8;
						continue;
					}
					goto IL_0368;
				}
				case 0:
					physicsComponent2 = physicsComponent3;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (257345666));
					goto IL_0419;
				case 12:
					physicsComponent4 = physicsComponent5;
					tSVector3 = __TraceHelpers.W_TSVector((tSVector4), (27241586));
					goto IL_0437;
				case 10:
					((PhysicsComponent)(self)).NormalStop();
					goto IL_00e5;
				case 9:
					physicsComponent2 = self;
					tSVector = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						physicsComponent3 = physicsComponent2;
						num = 0;
						continue;
					}
					goto IL_0419;
				case 6:
					{
						physicsComponent.MoveRotationDirty = (byte)num2 != 0;
						goto IL_0368;
					}
					IL_0419:
					tSVector2 = tSVector;
					physicsComponent3 = physicsComponent2;
					num = 15;
					continue;
					IL_0368:
					num = 14;
					continue;
					IL_0437:
					tSVector4 = tSVector3;
					physicsComponent5 = physicsComponent4;
					num = 3;
					continue;
					IL_00e5:
					num = 7;
					continue;
					IL_03fb:
					num2 = num3;
					physicsComponent = physicsComponent6;
					num = 6;
					continue;
					IL_0116:
					num = 5;
					continue;
				}
				break;
			}
			int num4 = ExprUtility.Xor((1144529735), (1194297411));
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num4), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0121;
		}

		public unsafe static void UpdateVelocity(this PhysicsComponent self, ref TSVector currentVelocity, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 21;
				goto IL_000c;
			}
			goto IL_047e;
			IL_047e:
			num = 22;
			goto IL_000c;
			IL_000c:
			SimpleMoveComponent simpleMoveComponent2 = default;
			TSVector tSVector7 = default;
			TSVector tSVector = default;
			TSVector tSVector2 = default;
			TSVector tSVector3 = default;
			TSVector tSVector9 = default;
			FP fP3 = default;
			SimpleMoveComponent simpleMoveComponent = default;
			TSVector onceVelocity = default;
			FP fP5 = default;
			PhysicsComponent physicsComponent = default;
			FP fP = default;
			FP fP2 = default;
			MotionAccumulateComponent motionAccumulateComponent = default;
			TSVector tSVector5 = default;
			TSVector tSVector6 = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent3;
				TSVector tSVector8;
				PhysicsComponent physicsComponent2;
				FP fP4;
				TSVector tSVector4;
				switch (num)
				{
				case 16:
					simpleMoveComponent3 = simpleMoveComponent2;
					tSVector8 = __TraceHelpers.W_TSVector((tSVector7), (490069532));
					goto IL_0782;
				case 4:
					tSVector = ((PhysicsComponent)(self)).ProjectToSurface((tSVector), (self.GroundingStatus.GroundNormal));
					tSVector2 = (tSVector3) * (((TSVector*)((nint)(&tSVector9)))->magnitude);
					fP3 = ((SimpleMoveComponent)(simpleMoveComponent)).Acceleration;
					if ((((TSVector*)((nint)(&tSVector2)))->sqrMagnitude) == ((0)))
					{
						num = 9;
						continue;
					}
					goto IL_02e1;
				case 17:
					currentVelocity = tSVector;
					if ((((TSVector*)((nint)(&onceVelocity)))->sqrMagnitude) > ((0)))
					{
						num = 13;
						continue;
					}
					return;
				case 20:
					fP5 = (((SimpleMoveComponent)(simpleMoveComponent)).FrictionAcceleration) * (((SimpleMoveComponent)(simpleMoveComponent)).FrictionRate);
					goto IL_0472;
				case 27:
					physicsComponent2 = physicsComponent;
					fP4 = __TraceHelpers.W_FP((fP), (477953427));
					goto IL_07a2;
				case 13:
					currentVelocity = (currentVelocity) + (onceVelocity);
					return;
				case 1:
					physicsComponent._mustUngroundVelocity = fP;
					num = ((!(self._mustUngroundVelocity) != ((ExprUtility.Multiply((-1691519837), (0))))) ? 18 : 2);
					continue;
				case 3:
					tSVector.y = (ExprUtility.Multiply((-1691519837), (0)));
					goto IL_02a4;
				case 8:
					if ((simpleMoveComponent.OnceVelocity.y) > ((0)))
					{
						num = 24;
						continue;
					}
					goto IL_0735;
				case 19:
					physicsComponent2 = self;
					fP4 = onceVelocity.y;
					if (TraceRt.On)
					{
						fP = fP4;
						physicsComponent = physicsComponent2;
						num = 27;
						continue;
					}
					goto IL_07a2;
				case 10:
				{
					FP y2 = tSVector.y;
					tSVector = TSVector.MoveTowards((tSVector), (tSVector2), ((fP5) * (deltaTime)));
					tSVector.y = y2;
					fP2 = (((SimpleMoveComponent)(simpleMoveComponent)).Gravity) * (((SimpleMoveComponent)(simpleMoveComponent)).GravityRate);
					if (!((MotionAccumulateComponent)(motionAccumulateComponent)).RootMotionHasY)
					{
						num = 28;
						continue;
					}
					goto IL_00a4;
				}
				case 26:
					tSVector = (tSVector5) + (tSVector6);
					onceVelocity = simpleMoveComponent.OnceVelocity;
					simpleMoveComponent3 = simpleMoveComponent;
					tSVector8 = self.CachedZeroVector;
					if (TraceRt.On)
					{
						tSVector7 = tSVector8;
						simpleMoveComponent2 = simpleMoveComponent3;
						num = 16;
						continue;
					}
					goto IL_0782;
				case 14:
					tSVector = currentVelocity;
					tSVector6 = TSVector.ProjectOnPlane((tSVector), (self.CharacterUp));
					tSVector4 = (tSVector) - (tSVector6);
					if (((FSMComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<FSMComponent>())).CurrentRootStateTag() == (cfg.action.EActionType)2)
					{
						tSVector5 = tSVector4;
						num = 5;
						continue;
					}
					goto IL_0764;
				case 2:
				{
					FP mustUngroundVelocity = self._mustUngroundVelocity;
					FP fP6 = fP2;
					FP y = (mustUngroundVelocity) + ((fP6) * (deltaTime));
					tSVector.y = y;
					onceVelocity.y = (0);
					goto IL_00a4;
				}
				case 18:
					tSVector = (tSVector) + (((self.CachedWorldUp) * (fP2)) * (deltaTime));
					goto IL_00a4;
				case 15:
					tSVector = TSVector.MoveTowards((tSVector), (tSVector2), ((fP3) * (deltaTime)));
					goto IL_02a4;
				case 23:
					tSVector2 = (tSVector3) * (((TSVector*)((nint)(&tSVector9)))->magnitude);
					fP5 = ((SimpleMoveComponent)(simpleMoveComponent)).Acceleration;
					if ((((TSVector*)((nint)(&tSVector2)))->sqrMagnitude) == ((0)))
					{
						num = 20;
						continue;
					}
					goto IL_0472;
				case 25:
					if ((((TSVector*)((nint)(&tSVector9)))->magnitude) > (self.SpeedLimit))
					{
						num = 6;
						continue;
					}
					goto IL_0298;
				case 6:
					tSVector9 = (((TSVector*)((nint)(&tSVector9)))->normalized) * (self.SpeedLimit);
					goto IL_0298;
				case 9:
					fP3 = (((SimpleMoveComponent)(simpleMoveComponent)).FrictionAcceleration) * (((SimpleMoveComponent)(simpleMoveComponent)).FrictionRate);
					goto IL_02e1;
				case 28:
					if ((fP2) < ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 19;
						continue;
					}
					goto IL_00a4;
				case 22:
					simpleMoveComponent = ((Entity)(((Entity)(self)).Parent)).GetComponent<SimpleMoveComponent>();
					motionAccumulateComponent = ((Entity)(((Entity)(self)).Parent)).GetComponent<MotionAccumulateComponent>();
					tSVector9 = simpleMoveComponent.TargetVelocity;
					if ((self.SpeedLimit) > ((0)))
					{
						num = 25;
						continue;
					}
					goto IL_0298;
				case 7:
					simpleMoveComponent2.OnceVelocity = tSVector7;
					tSVector3 = self.CharacterForward;
					if (!simpleMoveComponent.RotateFace)
					{
						num = 11;
						continue;
					}
					goto IL_0566;
				case 5:
					tSVector4 = tSVector5;
					tSVector6 = (self.CharacterForward) * (((TSVector*)((nint)(&tSVector6)))->magnitude);
					goto IL_0764;
				case 24:
					simpleMoveComponent.OnceVelocity.y = (0);
					goto IL_0735;
				case 11:
					tSVector3 = ((TSVector*)((nint)Unsafe.AsPointer(ref simpleMoveComponent.TargetDirection)))->normalized;
					goto IL_0566;
				case 12:
					tSVector2 = TSVector.zero;
					num = ((!self.GroundingStatus.IsStableOnGround) ? 23 : 8);
					continue;
				case 0:
					{
						if (((PhysicsComponent)(self)).IgnoreFloat)
						{
							num = 3;
							continue;
						}
						goto IL_02a4;
					}
					IL_02a4:
					num = 17;
					continue;
					IL_0782:
					tSVector7 = tSVector8;
					simpleMoveComponent2 = simpleMoveComponent3;
					num = 7;
					continue;
					IL_0566:
					num = 12;
					continue;
					IL_02e1:
					num = 15;
					continue;
					IL_0298:
					num = 14;
					continue;
					IL_07a2:
					fP = fP4;
					physicsComponent = physicsComponent2;
					num = 1;
					continue;
					IL_0764:
					tSVector5 = tSVector4;
					num = 26;
					continue;
					IL_0472:
					num = 10;
					continue;
					IL_00a4:
					num = 0;
					continue;
					IL_0735:
					num = 4;
					continue;
				}
				break;
			}
			int num2 = 56386643;
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_047e;
		}

		private unsafe static void UpdateRotation(this PhysicsComponent self, ref TSQuaternion quaternion, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((SimpleMoveComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<SimpleMoveComponent>())).ApplyRotation(ref *(TSQuaternion*)((UIntPtr)Unsafe.AsPointer(ref quaternion)), (deltaTime));
				return;
			}
			int num2 = 407456461;
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0038;
		}

		internal static void ValidateData(this PhysicsComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00be;
			IL_00be:
			num = 3;
			goto IL_0008;
			IL_0008:
			PhysicsComponent physicsComponent3 = default;
			FP fP3 = default;
			PhysicsComponent physicsComponent6 = default;
			FP fP6 = default;
			FP fP = default;
			PhysicsComponent physicsComponent = default;
			while (true)
			{
				PhysicsComponent physicsComponent4;
				FP fP4;
				PhysicsComponent physicsComponent5;
				FP fP5;
				PhysicsComponent physicsComponent2;
				FP fP2;
				switch (num)
				{
				case 4:
					physicsComponent4 = physicsComponent3;
					fP4 = __TraceHelpers.W_FP((fP3), (10064506));
					goto IL_021f;
				case 2:
					physicsComponent6.MaxStepHeight = fP6;
					physicsComponent4 = self;
					fP4 = TSMath.Clamp((self.MinRequiredStepDepth), ((FP)(1913848805)), (((PhysicsComponent)(self)).CapsuleRadius));
					if (TraceRt.On)
					{
						fP3 = fP4;
						physicsComponent3 = physicsComponent4;
						num = 4;
						continue;
					}
					goto IL_021f;
				case 1:
					physicsComponent5 = physicsComponent6;
					fP5 = __TraceHelpers.W_FP((fP6), (158397088));
					goto IL_0204;
				case 3:
					((PhysicsComponent)(self)).CapsuleRadius = (TSMath.Clamp((((PhysicsComponent)(self)).CapsuleRadius), ((FP)(1913848805)), ((((PhysicsComponent)(self)).CapsuleHeight) * ((FP)(1671585825)))));
					((PhysicsComponent)(self)).SetCapsuleDimensions((((PhysicsComponent)(self)).CapsuleRadius), (((PhysicsComponent)(self)).CapsuleHeight), (((PhysicsComponent)(self)).CapsuleYOffset));
					physicsComponent5 = self;
					fP5 = TSMath.Clamp((self.MaxStepHeight), ((FP)(1913848805)), (TSMath.Infinity));
					if (TraceRt.On)
					{
						fP6 = fP5;
						physicsComponent6 = physicsComponent5;
						num = 1;
						continue;
					}
					goto IL_0204;
				case 7:
					physicsComponent3.MinRequiredStepDepth = fP3;
					physicsComponent2 = self;
					fP2 = TSMath.Clamp((self.MaxStableDistanceFromLedge), ((FP)(1913848805)), (((PhysicsComponent)(self)).CapsuleRadius));
					if (TraceRt.On)
					{
						fP = fP2;
						physicsComponent = physicsComponent2;
						num = 6;
						continue;
					}
					goto IL_023c;
				case 6:
					physicsComponent2 = physicsComponent;
					fP2 = __TraceHelpers.W_FP((fP), (273224638));
					goto IL_023c;
				case 0:
					{
						physicsComponent.MaxStableDistanceFromLedge = fP;
						((PhysicsComponent)(self)).TransientPosition = (((Unit)(((Entity)(self)).GetParent<Unit>())).Position);
						((PhysicsComponent)(self)).TransientRotation = (((Unit)(((Entity)(self)).GetParent<Unit>())).Rotation);
						return;
					}
					IL_021f:
					fP3 = fP4;
					physicsComponent3 = physicsComponent4;
					num = 7;
					continue;
					IL_023c:
					fP = fP2;
					physicsComponent = physicsComponent2;
					num = 0;
					continue;
					IL_0204:
					fP6 = fP5;
					physicsComponent6 = physicsComponent5;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1735441411), (-339355073))));
			goto IL_00be;
		}

		private unsafe static void HandleMovePosition(this PhysicsComponent self, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_018c;
			IL_018c:
			num = 1;
			goto IL_000b;
			IL_000b:
			TSVector tSVector = default;
			int num3 = default;
			PhysicsComponent physicsComponent2 = default;
			while (true)
			{
				PhysicsComponent physicsComponent;
				int num2;
				switch (num)
				{
				case 4:
					tSVector = ((PhysicsComponent)(self)).GetVelocityFromMovement(((self.MovePositionTarget) - (((PhysicsComponent)(self)).TransientPosition)), (deltaTime));
					if (PhysicsComponentSystem.InternalCharacterMove((PhysicsComponent)(self), ref *(TSVector*)((UIntPtr)(&tSVector)), (deltaTime)))
					{
						num = 8;
						continue;
					}
					goto IL_0124;
				case 6:
					physicsComponent = self;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						physicsComponent2 = physicsComponent;
						num = 0;
						continue;
					}
					goto IL_0216;
				case 7:
					((PhysicsComponent)(self)).SelfVelocity = (tSVector);
					goto IL_003f;
				case 0:
					physicsComponent = physicsComponent2;
					num2 = TraceRt.WI((num3), (226652481));
					goto IL_0216;
				case 3:
					((PhysicsComponent)(self)).SelfVelocity = (((self.MovePositionTarget) - (((PhysicsComponent)(self)).TransientPosition)) / (deltaTime));
					((PhysicsComponent)(self)).TransientPosition = (self.MovePositionTarget);
					goto IL_003f;
				case 1:
					((PhysicsComponent)(self)).SelfVelocity = (TSVector.zero);
					if (self.MovePositionDirty)
					{
						num = 2;
						continue;
					}
					return;
				case 8:
					if (self.InteractiveRigidbodyHandling)
					{
						num = 9;
						continue;
					}
					goto IL_0124;
				case 10:
					physicsComponent2.MovePositionDirty = (byte)num3 != 0;
					return;
				case 9:
					PhysicsComponentSystem.ProcessVelocityForRigidbodyHits((PhysicsComponent)(self), ref *(TSVector*)((UIntPtr)(&tSVector)), (deltaTime));
					goto IL_0124;
				case 2:
					{
						num = (self.SolveMovementCollisions ? 4 : 3);
						continue;
					}
					IL_0124:
					num = 7;
					continue;
					IL_0216:
					num3 = num2;
					physicsComponent2 = physicsComponent;
					num = 10;
					continue;
					IL_003f:
					num = 6;
					continue;
				}
				break;
			}
			int num4 = 74948190;
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num4), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_018c;
		}

		private unsafe static void InitialGrounded(this PhysicsComponent self)
		{
			((CharacterTransientGroundingReport*)((nint)Unsafe.AsPointer(ref self.LastGroundingStatus)))->CopyFrom((self.GroundingStatus));
			self.GroundingStatus = default;
			self.GroundingStatus.GroundNormal = self.CharacterUp;
		}

		private unsafe static void GroundedCheckAndSteping(this PhysicsComponent self, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000b;
			}
			goto IL_03e8;
			IL_03e8:
			num = 18;
			goto IL_000b;
			IL_000b:
			FP fP3 = default;
			PhysicsComponent physicsComponent2 = default;
			int num3 = default;
			PhysicsComponent physicsComponent = default;
			int num2 = default;
			PhysicsComponent physicsComponent6 = default;
			FP fP2 = default;
			while (true)
			{
				PhysicsComponent physicsComponent4;
				int num5;
				PhysicsComponent physicsComponent3;
				int num4;
				PhysicsComponent physicsComponent5;
				FP fP;
				switch (num)
				{
				case 3:
				{
					TSVector tSVector = ((PhysicsComponent)(self)).TransientPosition;
					((PhysicsComponent)(self)).ProbeGround(ref *(TSVector*)((UIntPtr)(&tSVector)), (((PhysicsComponent)(self)).TransientRotation), (fP3), ref *(CharacterGroundingReport*)((UIntPtr)Unsafe.AsPointer(ref self.GroundingStatus)));
					((PhysicsComponent)(self)).TransientPosition = (tSVector);
					if (!self.LastGroundingStatus.IsStableOnGround)
					{
						num = 11;
						continue;
					}
					goto IL_02a2;
				}
				case 1:
					num = ((self.StepHandling == StepHandlingMethod.None) ? 2 : 19);
					continue;
				case 17:
					physicsComponent2.LastMovementIterationFoundAnyGround = (byte)num3 != 0;
					if ((self._mustUngroundTimeCounter) > ((FP)(1913848805)))
					{
						num = 8;
						continue;
					}
					goto IL_036b;
				case 13:
					physicsComponent4 = physicsComponent;
					num5 = TraceRt.WI((num2), (20273690));
					goto IL_0449;
				case 6:
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				case 20:
					physicsComponent3 = self;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num4;
						physicsComponent2 = physicsComponent3;
						num = 21;
						continue;
					}
					goto IL_040d;
				case 10:
					physicsComponent6._mustUngroundTimeCounter = fP2;
					goto IL_036b;
				case 19:
					fP3 = TSMath.Max((((PhysicsComponent)(self)).CapsuleRadius), (self.MaxStepHeight));
					goto IL_014d;
				case 2:
					fP3 = ((PhysicsComponent)(self)).CapsuleRadius;
					goto IL_014d;
				case 14:
					fP3 = (fP3) + (self.GroundDetectionExtraDistance);
					goto IL_0195;
				case 8:
					physicsComponent5 = self;
					fP = (physicsComponent5._mustUngroundTimeCounter) - (deltaTime);
					if (TraceRt.On)
					{
						fP2 = fP;
						physicsComponent6 = physicsComponent5;
						num = 22;
						continue;
					}
					goto IL_042b;
				case 16:
					fP3 = PhysicsComponent.MinimumGroundProbingDistance;
					if (!self.LastGroundingStatus.SnappingPrevented)
					{
						num = 0;
						continue;
					}
					goto IL_0195;
				case 12:
					if (!self.LastMovementIterationFoundAnyGround)
					{
						goto IL_0195;
					}
					goto IL_03f3;
				case 4:
					((PhysicsComponent)(self)).TransientPosition = ((((PhysicsComponent)(self)).TransientPosition) + ((self.CharacterUp) * ((PhysicsComponent.MinimumGroundProbingDistance) * ((FP)(-1719887780)))));
					goto IL_02a2;
				case 0:
					if (!self.LastGroundingStatus.IsStableOnGround)
					{
						num = 12;
						continue;
					}
					goto IL_03f3;
				case 5:
					physicsComponent4 = self;
					num5 = 0;
					if (TraceRt.On)
					{
						num2 = num5;
						physicsComponent = physicsComponent4;
						num = 13;
						continue;
					}
					goto IL_0449;
				case 22:
					physicsComponent5 = physicsComponent6;
					fP = __TraceHelpers.W_FP((fP2), (338271542));
					goto IL_042b;
				case 18:
					if (self._solveGrounding)
					{
						num = 7;
						continue;
					}
					goto IL_02a2;
				case 7:
					num = ((!((PhysicsComponent)(self)).MustUnground()) ? 16 : 4);
					continue;
				case 11:
					_ = self.GroundingStatus.IsStableOnGround;
					goto IL_02a2;
				case 21:
					physicsComponent3 = physicsComponent2;
					num4 = TraceRt.WI((num3), (217935463));
					goto IL_040d;
				case 9:
					{
						physicsComponent._mustUnground = (byte)num2 != 0;
						if (((PhysicsComponent)(self)).Grounded())
						{
							num = 6;
							continue;
						}
						return;
					}
					IL_040d:
					num3 = num4;
					physicsComponent2 = physicsComponent3;
					num = 17;
					continue;
					IL_0449:
					num2 = num5;
					physicsComponent = physicsComponent4;
					num = 9;
					continue;
					IL_02a2:
					num = 20;
					continue;
					IL_03f3:
					num = 1;
					continue;
					IL_036b:
					num = 5;
					continue;
					IL_042b:
					fP2 = fP;
					physicsComponent6 = physicsComponent5;
					num = 10;
					continue;
					IL_0195:
					num = 3;
					continue;
					IL_014d:
					num = 14;
					continue;
				}
				break;
			}
			int num6 = ExprUtility.Xor((237586998), (271580379));
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num6), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_03e8;
		}

		private static void HandleAttachRigidbody(this PhysicsComponent self, FP deltaTime)
		{
		}

		private unsafe static void HandleMovementByVelocity(this PhysicsComponent self, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0069;
			IL_0069:
			num = 6;
			goto IL_0008;
			IL_0008:
			TSVector tSVector2 = default;
			TSVector tSVector3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((PhysicsComponent)(self)).TransientPosition = ((((PhysicsComponent)(self)).TransientPosition) + ((tSVector2) * (deltaTime)));
					goto IL_01c6;
				case 4:
					tSVector3 = tSVector2;
					num = (self.SolveMovementCollisions ? 3 : 5);
					continue;
				case 0:
					if (self.InteractiveRigidbodyHandling)
					{
						num = 2;
						continue;
					}
					return;
				case 6:
					tSVector2 = (self.WillSelfVelocity) + (((Entity)(((Entity)(self)).Parent)).GetComponent<SimpleMoveComponent>().OtherAddVelocity);
					if ((((TSVector*)((nint)(&tSVector2)))->sqrMagnitude) > ((FP)(1913848805)))
					{
						num = 4;
						continue;
					}
					goto IL_01c6;
				case 3:
					PhysicsComponentSystem.InternalCharacterMove((PhysicsComponent)(self), ref *(TSVector*)((UIntPtr)(&tSVector2)), (deltaTime));
					((PhysicsComponent)(self)).SelfVelocity = (((((PhysicsComponent)(self)).SelfVelocity) - (tSVector3)) + (tSVector2));
					goto IL_01c6;
				case 2:
					{
						TSVector tSVector = tSVector2;
						PhysicsComponentSystem.ProcessVelocityForRigidbodyHits((PhysicsComponent)(self), ref *(TSVector*)((UIntPtr)(&tSVector2)), (deltaTime));
						((PhysicsComponent)(self)).SelfVelocity = (((((PhysicsComponent)(self)).SelfVelocity) - (tSVector)) + (tSVector2));
						return;
					}
					IL_01c6:
					num = 0;
					continue;
				}
				break;
			}
			int num2 = 167103433;
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0069;
		}

		internal static TSVector GetVelocityFromMovement(this PhysicsComponent self, TSVector movement, FP deltaTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((deltaTime) <= (FP.Zero))
					{
						return TSVector.zero;
					}
					break;
				case 1:
					return (movement) / (deltaTime);
				}
				num = 1;
			}
		}

		private static bool IsStableOnNormal(this PhysicsComponent self, TSVector normal)
		{
			return (TSVector.Angle((self.CharacterUp), (normal))) <= (self.MaxStableSlopeAngle);
		}

		private unsafe static TSVector GetObstructionNormal(this PhysicsComponent self, TSVector hitNormal, bool stableOnHit)
		{
			int num = 1;
			TSVector tSVector2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					tSVector2 = hitNormal;
					if (self.GroundingStatus.IsStableOnGround)
					{
						num = 3;
						continue;
					}
					goto IL_0032;
				case 2:
				{
					TSVector tSVector = TSVector.Cross((self.GroundingStatus.GroundNormal), (tSVector2));
					tSVector = TSVector.Cross((((TSVector*)((nint)(&tSVector)))->normalized), (self.CharacterUp));
					tSVector2 = ((TSVector*)((nint)(&tSVector)))->normalized;
					goto IL_0032;
				}
				case 0:
					if ((((TSVector*)((nint)(&tSVector2)))->sqrMagnitude) == ((FP)(1913848805)))
					{
						tSVector2 = hitNormal;
					}
					break;
				case 3:
					{
						if (!((PhysicsComponent)(self)).MustUnground() && !stableOnHit)
						{
							num = 2;
							continue;
						}
						goto IL_0032;
					}
					IL_0032:
					num = 0;
					continue;
				}
				break;
			}
			return tSVector2;
		}

		internal static bool MustUnground(this PhysicsComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (self._mustUngroundTimeCounter) > ((FP)(1913848805));
				case 2:
					return (byte)(1) != 0;
				}
				num = (self._mustUnground ? 2 : 0);
			}
		}

		internal unsafe static void ProbeGround(this PhysicsComponent self, ref TSVector probingPosition, TSQuaternion atRotation, FP probingDistance, ref CharacterGroundingReport groundingReport)
		{
			int num = 7;
			FP fP = default;
			bool flag = default;
			int num2 = default;
			HitStabilityReport hitStabilityReport = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((fP) > ((0)))
					{
						num = 1;
						break;
					}
					return;
				case 8:
					groundingReport.IsStableOnGround = (byte)(0) != 0;
					flag = (byte)(1) != 0;
					goto IL_00a4;
				case 6:
					probingPosition.y = (ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0204;
				case 2:
					num2 += 1;
					goto IL_0078;
				case 5:
					flag = (byte)(1) != 0;
					goto IL_00a4;
				default:
					if ((probingDistance) < (PhysicsComponent.MinimumGroundProbingDistance))
					{
						probingDistance = PhysicsComponent.MinimumGroundProbingDistance;
					}
					num = 4;
					break;
				case 9:
					groundingReport.SnappingPrevented = (PhysicsComponentSystem.IsStableWithSpecialCases((PhysicsComponent)(self), ref *(HitStabilityReport*)((UIntPtr)(&hitStabilityReport)), (self.WillSelfVelocity)) ? 1 : 0) == 0;
					groundingReport.IsStableOnGround = (byte)(1) != 0;
					if (!groundingReport.SnappingPrevented)
					{
						num = 6;
						break;
					}
					goto IL_0204;
				case 3:
					hitStabilityReport = new HitStabilityReport
					{
						IsStable = ((byte)(1) != 0)
					};
					groundingReport.FoundAnyGround = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					groundingReport.GroundNormal = TSVector.up;
					groundingReport.InnerGroundNormal = hitStabilityReport.InnerNormal;
					groundingReport.OuterGroundNormal = hitStabilityReport.OuterNormal;
					groundingReport.SnappingPrevented = (byte)(0) != 0;
					if (hitStabilityReport.IsStable)
					{
						num = 9;
						break;
					}
					goto IL_00a4;
				case 10:
					num = ((!(((PhysicsComponent)(self)).TransientPosition.y) <= ((0))) ? 8 : 3);
					break;
				case 4:
					num2 = 0;
					flag = (byte)(0) != 0;
					((atRotation) * (self.CachedWorldUp)) * ((-1));
					fP = probingDistance;
					goto IL_0078;
				case 1:
					{
						if (num2 > PhysicsComponent.MaxGroundingSweepIterations || flag)
						{
							return;
						}
						num = 10;
						break;
					}
					IL_0078:
					num = 0;
					break;
					IL_0204:
					num = 5;
					break;
					IL_00a4:
					num = 2;
					break;
				}
			}
		}

		private unsafe static bool InternalCharacterMove(this PhysicsComponent self, ref TSVector transientVelocity, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0215;
			IL_0215:
			num = 8;
			goto IL_000c;
			IL_000c:
			TSVector normal = default;
			int num4 = default;
			TSVector tSVector7 = default;
			MovementSweepState movementSweepState = default;
			bool flag2 = default;
			TSVector tSVector8 = default;
			TSVector tSVector9 = default;
			FP fP = default;
			TSVector tSVector3 = default;
			PhysicsComponent physicsComponent = default;
			TSVector tSVector = default;
			bool result = default;
			int num2 = default;
			TSVector tSVector2 = default;
			while (true)
			{
				int num3;
				PhysicsComponent physicsComponent2;
				TSVector tSVector4;
				switch (num)
				{
				case 4:
					num = ((!PhysicsComponentSystem.IsStableOnNormal((PhysicsComponent)(self), (normal))) ? 12 : 13);
					continue;
				case 11:
				{
					bool flag = (byte)num4 != 0;
					TSVector tSVector5 = transientVelocity;
					TSVector tSVector6 = PhysicsComponentSystem.GetObstructionNormal((PhysicsComponent)(self), (normal), ((flag ? ((byte)1) : ((byte)0))) != 0);
					PhysicsComponentSystem.InternalHandleVelocityProjection((PhysicsComponent)(self), ((flag ? ((byte)1) : ((byte)0))) != 0, (normal), (tSVector6), (tSVector7), ref *(MovementSweepState*)((UIntPtr)(&movementSweepState)), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (tSVector8), (tSVector9), ref *(TSVector*)((UIntPtr)Unsafe.AsPointer(ref transientVelocity)), ref *(FP*)((UIntPtr)(&fP)), ref *(TSVector*)((UIntPtr)(&tSVector3)));
					flag2 = flag;
					tSVector8 = tSVector5;
					tSVector9 = tSVector6;
					goto IL_0149;
				}
				case 13:
					num3 = (((((PhysicsComponent)(self)).MustUnground() ? 1 : 0) == 0) ? 1 : 0);
					goto IL_02e9;
				case 8:
					num = ((deltaTime) <= ((FP)(1913848805)) ? 1 : 2);
					continue;
				case 7:
					physicsComponent2 = physicsComponent;
					tSVector4 = __TraceHelpers.W_TSVector((tSVector), (522705359));
					goto IL_0307;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					result = (byte)(1) != 0;
					tSVector3 = ((TSVector*)((nint)Unsafe.AsPointer(ref transientVelocity)))->normalized;
					fP = (((TSVector*)((nint)Unsafe.AsPointer(ref transientVelocity)))->magnitude) * (deltaTime);
					tSVector7 = tSVector3;
					tSVector2 = ((PhysicsComponent)(self)).TransientPosition;
					flag2 = (byte)(0) != 0;
					tSVector8 = self.CachedZeroVector;
					tSVector9 = self.CachedZeroVector;
					movementSweepState = (MovementSweepState)(0);
					num2 = 0;
					goto IL_0059;
				case 12:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02e9;
				case 6:
					physicsComponent2 = self;
					tSVector4 = (tSVector3) * (fP);
					if (TraceRt.On)
					{
						tSVector = tSVector4;
						physicsComponent = physicsComponent2;
						num = 7;
						continue;
					}
					goto IL_0307;
				case 5:
					normal = self._overlaps[num2].Normal;
					if ((TSVector.Dot((tSVector3), (normal))) < ((FP)(1913848805)))
					{
						num = 4;
						continue;
					}
					goto IL_0149;
				case 9:
					num2 += 1;
					goto IL_0059;
				case 10:
					num = ((num2 >= self._overlapsCount) ? 6 : 5);
					continue;
				case 0:
					{
						physicsComponent.LastRealMovement = tSVector;
						tSVector2 = (tSVector2) + ((tSVector3) * (fP));
						((PhysicsComponent)(self)).TransientPosition = (tSVector2);
						return result;
					}
					IL_02e9:
					num4 = num3;
					num = 11;
					continue;
					IL_0059:
					num = 10;
					continue;
					IL_0307:
					tSVector = tSVector4;
					physicsComponent = physicsComponent2;
					num = 0;
					continue;
					IL_0149:
					num = 9;
					continue;
				}
				break;
			}
			int num5 = 495259308;
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num5), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0215;
		}

		private unsafe static void InternalHandleVelocityProjection(this PhysicsComponent self, bool stableOnHit, TSVector hitNormal, TSVector obstructionNormal, TSVector originalDirection, ref MovementSweepState sweepState, bool previousHitIsStable, TSVector previousVelocity, TSVector previousObstructionNormal, ref TSVector transientVelocity, ref FP remainingMovementMagnitude, ref TSVector remainingMovementDirection)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_01ec;
			IL_01ec:
			num = 6;
			goto IL_000c;
			IL_000c:
			TSVector tSVector = default;
			PhysicsComponent physicsComponent5 = default;
			int num11 = default;
			int num2 = default;
			int num3 = default;
			TSVector tSVector3 = default;
			TSVector tSVector4 = default;
			TSVector tSVector5 = default;
			TSVector tSVector6 = default;
			PhysicsComponent physicsComponent = default;
			TSVector tSVector15 = default;
			PhysicsComponent physicsComponent3 = default;
			TSVector tSVector14 = default;
			TSVector tSVector13 = default;
			TSVector tSVector12 = default;
			TSVector tSVector11 = default;
			int num9 = default;
			int num8 = default;
			int num7 = default;
			bool flag3 = default;
			while (true)
			{
				PhysicsComponent physicsComponent4;
				int num10;
				PhysicsComponent physicsComponent2;
				TSVector tSVector7;
				TSVector tSVector8;
				TSVector tSVector9;
				TSVector tSVector10;
				int num4;
				int num5;
				int num6;
				switch (num)
				{
				case 11:
					tSVector = transientVelocity;
					num = (stableOnHit ? 9 : 14);
					continue;
				case 3:
					((PhysicsComponent)(self)).HandleVelocityProjection(ref *(TSVector*)((UIntPtr)Unsafe.AsPointer(ref transientVelocity)), (obstructionNormal), ((stableOnHit ? ((byte)1) : ((byte)0))) != 0);
					sweepState = (MovementSweepState)(1);
					goto IL_02c7;
				case 12:
					if (sweepState == (MovementSweepState)2)
					{
						num = 13;
						continue;
					}
					goto IL_02c7;
				case 0:
					if (!((PhysicsComponent)(self)).MustUnground())
					{
						num = 18;
						continue;
					}
					goto IL_0088;
				case 7:
					physicsComponent4 = physicsComponent5;
					num10 = TraceRt.WI((num11), (417916457));
					goto IL_0370;
				case 19:
				{
					TSVector tSVector2 = transientVelocity;
					bool flag = stableOnHit;
					bool flag2 = previousHitIsStable;
					if (self.GroundingStatus.IsStableOnGround)
					{
						num2 = (flag2 ? 1 : 0);
						num3 = (flag ? 1 : 0);
						tSVector3 = previousObstructionNormal;
						tSVector4 = obstructionNormal;
						tSVector5 = previousVelocity;
						tSVector6 = tSVector2;
						physicsComponent = self;
						num = 17;
					}
					else
					{
						num2 = (flag2 ? 1 : 0);
						num3 = (flag ? 1 : 0);
						tSVector3 = previousObstructionNormal;
						tSVector4 = obstructionNormal;
						tSVector5 = previousVelocity;
						tSVector6 = tSVector2;
						physicsComponent = self;
						num = 20;
					}
					continue;
				}
				case 1:
					if (self.GroundingStatus.IsStableOnGround)
					{
						num = 0;
						continue;
					}
					goto IL_0088;
				case 4:
					physicsComponent5.LastMovementIterationFoundAnyGround = (byte)num11 != 0;
					((PhysicsComponent)(self)).HandleVelocityProjection(ref *(TSVector*)((UIntPtr)Unsafe.AsPointer(ref transientVelocity)), (obstructionNormal), ((stableOnHit ? ((byte)1) : ((byte)0))) != 0);
					goto IL_02c7;
				case 14:
					num = ((sweepState != MovementSweepState.Initial) ? 16 : 3);
					continue;
				case 15:
					transientVelocity = TSVector.Project((transientVelocity), (tSVector15));
					sweepState = (MovementSweepState)2;
					goto IL_02c7;
				case 2:
					PhysicsComponentSystem.EvaluateCrease((PhysicsComponent)(physicsComponent3), (tSVector14), (tSVector13), (tSVector12), (tSVector11), (((byte)num9)) != 0, (((byte)num8)) != 0, (((byte)num7)) != 0, out *(bool*)((UIntPtr)(&flag3)), out *(TSVector*)((UIntPtr)(&tSVector15)));
					num = (flag3 ? 1 : 10);
					continue;
				case 10:
					((PhysicsComponent)(self)).HandleVelocityProjection(ref *(TSVector*)((UIntPtr)Unsafe.AsPointer(ref transientVelocity)), (obstructionNormal), ((stableOnHit ? ((byte)1) : ((byte)0))) != 0);
					goto IL_02c7;
				case 6:
					if (!(((TSVector*)((nint)Unsafe.AsPointer(ref transientVelocity)))->sqrMagnitude) <= ((FP)(1913848805)))
					{
						num = 11;
						continue;
					}
					return;
				case 9:
					physicsComponent4 = self;
					num10 = 1;
					if (TraceRt.On)
					{
						num11 = num10;
						physicsComponent5 = physicsComponent4;
						num = 7;
						continue;
					}
					goto IL_0370;
				case 13:
					transientVelocity = TSVector.zero;
					sweepState = (MovementSweepState)3;
					goto IL_02c7;
				case 17:
					physicsComponent2 = physicsComponent;
					tSVector7 = tSVector6;
					tSVector8 = tSVector5;
					tSVector9 = tSVector4;
					tSVector10 = tSVector3;
					num4 = num3;
					num5 = num2;
					num6 = (((((PhysicsComponent)(self)).MustUnground() ? 1 : 0) == 0) ? 1 : 0);
					goto IL_03b4;
				case 18:
					transientVelocity = TSVector.zero;
					sweepState = (MovementSweepState)3;
					goto IL_02c7;
				case 20:
					physicsComponent2 = physicsComponent;
					tSVector7 = tSVector6;
					tSVector8 = tSVector5;
					tSVector9 = tSVector4;
					tSVector10 = tSVector3;
					num4 = num3;
					num5 = num2;
					num6 = 0;
					goto IL_03b4;
				case 16:
					num = ((sweepState == (MovementSweepState)(1)) ? 19 : 12);
					continue;
				case 5:
					{
						FP fP = (((TSVector*)((nint)Unsafe.AsPointer(ref transientVelocity)))->magnitude) / (((TSVector*)((nint)(&tSVector)))->magnitude);
						remainingMovementMagnitude = (remainingMovementMagnitude) * (fP);
						remainingMovementDirection = ((TSVector*)((nint)Unsafe.AsPointer(ref transientVelocity)))->normalized;
						return;
					}
					IL_03b4:
					num7 = num6;
					num8 = num5;
					num9 = num4;
					tSVector11 = tSVector10;
					tSVector12 = tSVector9;
					tSVector13 = tSVector8;
					tSVector14 = tSVector7;
					physicsComponent3 = physicsComponent2;
					num = 2;
					continue;
					IL_0370:
					num11 = num10;
					physicsComponent5 = physicsComponent4;
					num = 4;
					continue;
					IL_02c7:
					num = 5;
					continue;
					IL_0088:
					num = 15;
					continue;
				}
				break;
			}
			TraceRt.E2((ExprUtility.Xor((1576724312), (1351861095))), (stableOnHit ? 1 : 0), (previousHitIsStable ? 1 : 0));
			goto IL_01ec;
		}

		private unsafe static bool IsStableWithSpecialCases(this PhysicsComponent self, ref HitStabilityReport stabilityReport, TSVector velocity)
		{
			int num = 11;
			FP maxStableDistanceFromLedge = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (stabilityReport.LedgeDetected)
					{
						num = 12;
						break;
					}
					goto IL_010f;
				case 14:
					if ((((TSVector*)((nint)Unsafe.AsPointer(ref stabilityReport.OuterNormal)))->sqrMagnitude) != ((FP)(1913848805)))
					{
						num = 9;
						break;
					}
					goto IL_0225;
				case 7:
					if ((stabilityReport.DistanceFromLedge) > (maxStableDistanceFromLedge))
					{
						num = 10;
						break;
					}
					goto IL_010f;
				case 13:
					return (byte)(0) != 0;
				case 6:
					if (self.LastGroundingStatus.FoundAnyGround)
					{
						num = 1;
						break;
					}
					goto IL_0225;
				case 10:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
					maxStableDistanceFromLedge = self.MaxStableDistanceFromLedge;
					if (stabilityReport.IsOnEmptySideOfLedge)
					{
						num = 7;
						break;
					}
					goto IL_010f;
				case 15:
				{
					TSVector tSVector = TSVector.Project((velocity), (stabilityReport.LedgeFacingDirection));
					if ((((TSVector*)((nint)(&tSVector)))->magnitude) >= (self.MaxVelocityForLedgeSnap))
					{
						num = 2;
						break;
					}
					goto IL_0182;
				}
				case 12:
					if (stabilityReport.IsMovingTowardsEmptySideOfLedge)
					{
						num = 15;
						break;
					}
					goto IL_0182;
				default:
					if (self.LedgeAndDenivelationHandling)
					{
						num = 5;
						break;
					}
					goto IL_0225;
				case 9:
					num = ((TSVector.Angle((stabilityReport.InnerNormal), (stabilityReport.OuterNormal))) > (self.MaxStableDenivelationAngle) ? 13 : 0);
					break;
				case 1:
					if ((((TSVector*)((nint)Unsafe.AsPointer(ref stabilityReport.InnerNormal)))->sqrMagnitude) != ((FP)(1913848805)))
					{
						num = 14;
						break;
					}
					goto IL_0225;
				case 0:
					if ((TSVector.Angle((self.LastGroundingStatus.InnerGroundNormal), (stabilityReport.OuterNormal))) > (self.MaxStableDenivelationAngle))
					{
						num = 8;
						break;
					}
					goto IL_0225;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_0225:
					num = 3;
					break;
					IL_0182:
					num = 4;
					break;
					IL_010f:
					num = 6;
					break;
				}
			}
		}

		private static void ProcessVelocityForRigidbodyHits(this PhysicsComponent self, ref TSVector processedVelocity, FP deltaTime)
		{
		}

		internal unsafe static void HandleVelocityProjection(this PhysicsComponent self, ref TSVector velocity, TSVector obstructionNormal, bool stableOnHit)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					velocity = TSVector.ProjectOnPlane((velocity), (self.CharacterUp));
					velocity = ((PhysicsComponent)(self)).ProjectToSurface((velocity), (obstructionNormal));
					return;
				case 1:
					if (!((PhysicsComponent)(self)).MustUnground())
					{
						num = ((!stableOnHit) ? 5 : 2);
						break;
					}
					goto IL_00b7;
				default:
					if (self.GroundingStatus.IsStableOnGround)
					{
						num = 1;
						break;
					}
					goto IL_00b7;
				case 5:
				{
					TSVector tSVector = TSVector.Cross((obstructionNormal), (self.GroundingStatus.GroundNormal));
					tSVector = TSVector.Cross((((TSVector*)((nint)(&tSVector)))->normalized), (obstructionNormal));
					TSVector tSVector2 = ((TSVector*)((nint)(&tSVector)))->normalized;
					velocity = ((PhysicsComponent)(self)).ProjectToSurface((velocity), (tSVector2));
					velocity = TSVector.ProjectOnPlane((velocity), (obstructionNormal));
					return;
				}
				case 2:
					velocity = ((PhysicsComponent)(self)).ProjectToSurface((velocity), (obstructionNormal));
					return;
				case 4:
					{
						velocity = TSVector.ProjectOnPlane((velocity), (obstructionNormal));
						return;
					}
					IL_00b7:
					num = ((!stableOnHit) ? 4 : 3);
					break;
				}
			}
		}

		internal static TSVector ProjectToSurface(this PhysicsComponent self, TSVector direction, TSVector surfaceNormal)
		{
			TSVector tSVector = TSVector.Cross((direction), (self.CharacterUp));
			return TSVector.Cross((surfaceNormal), (tSVector));
		}

		private unsafe static void EvaluateCrease(this PhysicsComponent self, TSVector currentCharacterVelocity, TSVector previousCharacterVelocity, TSVector currentHitNormal, TSVector previousHitNormal, bool currentHitIsStable, bool previousHitIsStable, bool characterIsStable, out bool isValidCrease, out TSVector creaseDirection)
		{
			int num = 6;
			TSVector tSVector2 = default;
			bool flag = default;
			TSVector tSVector4 = default;
			FP fP2 = default;
			TSVector tSVector3 = default;
			while (true)
			{
				TSVector tSVector;
				switch (num)
				{
				default:
					isValidCrease = (byte)(0) != 0;
					creaseDirection = default;
					if (!characterIsStable || !currentHitIsStable || !previousHitIsStable)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					if ((TSVector.Dot((tSVector2), (currentCharacterVelocity))) < ((FP)(1913848805)))
					{
						num = 4;
						break;
					}
					goto IL_00bc;
				case 2:
					flag = (byte)(1) != 0;
					goto IL_00c8;
				case 5:
				{
					tSVector = TSVector.ProjectOnPlane((currentHitNormal), (tSVector2));
					TSVector tSVector5 = ((TSVector*)((nint)(&tSVector)))->normalized;
					tSVector = TSVector.ProjectOnPlane((previousHitNormal), (tSVector2));
					tSVector4 = ((TSVector*)((nint)(&tSVector)))->normalized;
					fP2 = TSVector.Dot((tSVector5), (tSVector4));
					tSVector = TSVector.ProjectOnPlane((previousCharacterVelocity), (tSVector2));
					tSVector3 = ((TSVector*)((nint)(&tSVector)))->normalized;
					if ((fP2) <= ((TSVector.Dot((((-1)) * (tSVector3)), (tSVector5))) + ((FP)(269102542))))
					{
						num = 7;
						break;
					}
					goto IL_00c8;
				}
				case 4:
					tSVector2 = ((-1)) * (tSVector2);
					goto IL_00bc;
				case 1:
					isValidCrease = (byte)(1) != 0;
					creaseDirection = tSVector2;
					return;
				case 7:
					if ((fP2) <= ((TSVector.Dot((((-1)) * (tSVector3)), (tSVector4))) + ((FP)(269102542))))
					{
						num = 2;
						break;
					}
					goto IL_00c8;
				case 3:
					{
						tSVector = TSVector.Cross((currentHitNormal), (previousHitNormal));
						tSVector2 = ((TSVector*)((nint)(&tSVector)))->normalized;
						FP fP = TSVector.Dot((currentHitNormal), (previousHitNormal));
						flag = (byte)(0) != 0;
						if ((fP) < ((FP)(1221030169)))
						{
							num = 5;
							break;
						}
						goto IL_00c8;
					}
					IL_00bc:
					num = 1;
					break;
					IL_00c8:
					if (flag)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		public static TSVector GetWillSelfVelocity(this PhysicsComponent self)
		{
			return self.WillSelfVelocity;
		}
	}
}
