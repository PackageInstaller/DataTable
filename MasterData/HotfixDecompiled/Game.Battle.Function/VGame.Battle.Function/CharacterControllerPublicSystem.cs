namespace VGame.Battle.Function
{
	[FriendOf(typeof(PhysicsComponent))]
	[FriendOf(typeof(SimpleMoveComponent))]
	public static class CharacterControllerPublicSystem
	{
		public static void SetPosition(this PhysicsComponent self, TSVector position, bool bypassInterpolation = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0089;
			IL_0089:
			num = 6;
			goto IL_000b;
			IL_000b:
			PhysicsComponent physicsComponent3 = default;
			TSVector tSVector3 = default;
			Unit unit = default;
			TSVector tSVector = default;
			PhysicsComponent physicsComponent = default;
			while (true)
			{
				PhysicsComponent physicsComponent4;
				TSVector tSVector4;
				PhysicsComponent physicsComponent2;
				TSVector tSVector2;
				switch (num)
				{
				case 4:
					physicsComponent4 = physicsComponent3;
					tSVector4 = __TraceHelpers.W_TSVector((tSVector3), (320721961));
					goto IL_0125;
				case 6:
					unit = ((Entity)(self)).GetParent<Unit>();
					((Unit)(unit)).Position_NoCheck = (position);
					physicsComponent2 = self;
					tSVector2 = position;
					if (TraceRt.On)
					{
						tSVector = tSVector2;
						physicsComponent = physicsComponent2;
						num = 0;
						continue;
					}
					goto IL_0109;
				case 2:
					physicsComponent4 = self;
					tSVector4 = position;
					if (TraceRt.On)
					{
						tSVector3 = tSVector4;
						physicsComponent3 = physicsComponent4;
						num = 4;
						continue;
					}
					goto IL_0125;
				case 3:
					physicsComponent3.InitialTickPosition = tSVector3;
					((Unit)(unit)).EmitViewTeleport();
					return;
				case 0:
					physicsComponent2 = physicsComponent;
					tSVector2 = __TraceHelpers.W_TSVector((tSVector), (317643872));
					goto IL_0109;
				case 1:
					{
						physicsComponent.InitialSimulationPosition = tSVector;
						if (bypassInterpolation)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_0109:
					tSVector = tSVector2;
					physicsComponent = physicsComponent2;
					num = 1;
					continue;
					IL_0125:
					tSVector3 = tSVector4;
					physicsComponent3 = physicsComponent4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((338350902), (bypassInterpolation ? 1 : 0));
			goto IL_0089;
		}

		public static void SetRotation(this PhysicsComponent self, TSQuaternion rotation, bool bypassInterpolation = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_0008;
			}
			goto IL_01c7;
			IL_01c7:
			num = 10;
			goto IL_0008;
			IL_0008:
			PhysicsComponent physicsComponent2 = default;
			TSQuaternion tSQuaternion2 = default;
			Unit unit = default;
			PhysicsComponent physicsComponent10 = default;
			TSQuaternion tSQuaternion4 = default;
			PhysicsComponent physicsComponent3 = default;
			TSVector tSVector = default;
			TSVector tSVector6 = default;
			PhysicsComponent physicsComponent8 = default;
			TSVector tSVector4 = default;
			PhysicsComponent physicsComponent6 = default;
			while (true)
			{
				PhysicsComponent physicsComponent;
				TSQuaternion tSQuaternion;
				PhysicsComponent physicsComponent9;
				TSQuaternion tSQuaternion3;
				PhysicsComponent physicsComponent4;
				TSVector tSVector2;
				PhysicsComponent physicsComponent7;
				TSVector tSVector5;
				PhysicsComponent physicsComponent5;
				TSVector tSVector3;
				switch (num)
				{
				case 3:
					physicsComponent2.InitialTickRotation = tSQuaternion2;
					((Unit)(unit)).EmitViewTeleport();
					return;
				case 8:
					physicsComponent = physicsComponent2;
					tSQuaternion = __TraceHelpers.W_TSQuaternion((tSQuaternion2), (130344303));
					goto IL_0278;
				case 4:
					physicsComponent9 = physicsComponent10;
					tSQuaternion3 = __TraceHelpers.W_TSQuaternion((tSQuaternion4), (ExprUtility.Add((2082374810), (-1598258409))));
					goto IL_0202;
				case 1:
					physicsComponent4 = physicsComponent3;
					tSVector2 = __TraceHelpers.W_TSVector((tSVector), (299753500));
					goto IL_025a;
				case 2:
					physicsComponent10.InitialSimulationRotation = tSQuaternion4;
					physicsComponent7 = self;
					tSVector5 = (rotation) * (self.CachedWorldUp);
					if (TraceRt.On)
					{
						tSVector6 = tSVector5;
						physicsComponent8 = physicsComponent7;
						num = 6;
						continue;
					}
					goto IL_021e;
				case 10:
					unit = ((Entity)(self)).GetParent<Unit>();
					((Unit)(unit)).Rotation = (rotation);
					physicsComponent9 = self;
					tSQuaternion3 = rotation;
					if (TraceRt.On)
					{
						tSQuaternion4 = tSQuaternion3;
						physicsComponent10 = physicsComponent9;
						num = 4;
						continue;
					}
					goto IL_0202;
				case 7:
					physicsComponent3.CharacterRight = tSVector;
					if (bypassInterpolation)
					{
						num = 5;
						continue;
					}
					return;
				case 12:
					physicsComponent8.CharacterUp = tSVector6;
					physicsComponent5 = self;
					tSVector3 = (rotation) * (self.CachedWorldForward);
					if (TraceRt.On)
					{
						tSVector4 = tSVector3;
						physicsComponent6 = physicsComponent5;
						num = 0;
						continue;
					}
					goto IL_023c;
				case 11:
					physicsComponent6.CharacterForward = tSVector4;
					physicsComponent4 = self;
					tSVector2 = (rotation) * (self.CachedWorldRight);
					if (TraceRt.On)
					{
						tSVector = tSVector2;
						physicsComponent3 = physicsComponent4;
						num = 1;
						continue;
					}
					goto IL_025a;
				case 6:
					physicsComponent7 = physicsComponent8;
					tSVector5 = __TraceHelpers.W_TSVector((tSVector6), (40308291));
					goto IL_021e;
				case 0:
					physicsComponent5 = physicsComponent6;
					tSVector3 = __TraceHelpers.W_TSVector((tSVector4), (288703318));
					goto IL_023c;
				case 5:
					{
						physicsComponent = self;
						tSQuaternion = rotation;
						if (TraceRt.On)
						{
							tSQuaternion2 = tSQuaternion;
							physicsComponent2 = physicsComponent;
							num = 8;
							continue;
						}
						goto IL_0278;
					}
					IL_025a:
					tSVector = tSVector2;
					physicsComponent3 = physicsComponent4;
					num = 7;
					continue;
					IL_0202:
					tSQuaternion4 = tSQuaternion3;
					physicsComponent10 = physicsComponent9;
					num = 2;
					continue;
					IL_023c:
					tSVector4 = tSVector3;
					physicsComponent6 = physicsComponent5;
					num = 11;
					continue;
					IL_0278:
					tSQuaternion2 = tSQuaternion;
					physicsComponent2 = physicsComponent;
					num = 3;
					continue;
					IL_021e:
					tSVector6 = tSVector5;
					physicsComponent8 = physicsComponent7;
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E1((88127224), (bypassInterpolation ? 1 : 0));
			goto IL_01c7;
		}

		public static void SetPositionAndRotation(this PhysicsComponent self, TSVector position, TSQuaternion rotation, bool bypassInterpolation = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_001f;
			IL_001f:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					((PhysicsComponent)(self)).Stop();
					((PhysicsComponent)(self)).SetPosition((position), ((bypassInterpolation ? ((byte)1) : ((byte)0))) != 0);
					((PhysicsComponent)(self)).SetRotation((rotation), ((bypassInterpolation ? ((byte)1) : ((byte)0))) != 0);
					if (!bypassInterpolation)
					{
						goto IL_0052;
					}
					return;
				case 1:
					((Unit)(((Entity)(self)).GetParent<Unit>())).EmitViewTeleport();
					return;
				}
				break;
				IL_0052:
				num = 1;
			}
			TraceRt.E1((5516787), (bypassInterpolation ? 1 : 0));
			goto IL_001f;
		}

		public static void Stop(this PhysicsComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0064;
			IL_0064:
			num = 2;
			goto IL_000b;
			IL_000b:
			PhysicsComponent physicsComponent3 = default;
			TSVector tSVector3 = default;
			PhysicsComponent physicsComponent = default;
			TSVector tSVector = default;
			while (true)
			{
				PhysicsComponent physicsComponent2;
				TSVector tSVector2;
				PhysicsComponent physicsComponent4;
				TSVector tSVector4;
				switch (num)
				{
				case 4:
					physicsComponent2 = physicsComponent3;
					tSVector2 = __TraceHelpers.W_TSVector((tSVector3), (27967910));
					goto IL_00d1;
				case 0:
					physicsComponent4 = physicsComponent;
					tSVector4 = __TraceHelpers.W_TSVector((tSVector), (357672905));
					goto IL_00ec;
				case 3:
					physicsComponent3.WillSelfVelocity = tSVector3;
					physicsComponent4 = self;
					tSVector4 = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector = tSVector4;
						physicsComponent = physicsComponent4;
						num = 0;
						continue;
					}
					goto IL_00ec;
				case 2:
					((PhysicsComponent)(self)).SelfVelocity = (TSVector.zero);
					physicsComponent2 = self;
					tSVector2 = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector3 = tSVector2;
						physicsComponent3 = physicsComponent2;
						num = 4;
						continue;
					}
					goto IL_00d1;
				case 5:
					{
						physicsComponent.LastWillVelocity = tSVector;
						((SimpleMoveComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<SimpleMoveComponent>())).Stop();
						return;
					}
					IL_00d1:
					tSVector3 = tSVector2;
					physicsComponent3 = physicsComponent2;
					num = 3;
					continue;
					IL_00ec:
					tSVector = tSVector4;
					physicsComponent = physicsComponent4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((357504935));
			goto IL_0064;
		}

		public static void StopWithoutBehit(this PhysicsComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0096;
			IL_0096:
			num = 3;
			goto IL_000b;
			IL_000b:
			PhysicsComponent physicsComponent2 = default;
			TSVector tSVector2 = default;
			SimpleMoveComponent simpleMoveComponent = default;
			TSVector tSVector4 = default;
			PhysicsComponent physicsComponent4 = default;
			while (true)
			{
				PhysicsComponent physicsComponent;
				TSVector tSVector;
				PhysicsComponent physicsComponent3;
				TSVector tSVector3;
				switch (num)
				{
				case 4:
					physicsComponent = physicsComponent2;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (281437455));
					goto IL_012b;
				case 3:
					simpleMoveComponent = ((Entity)(((Entity)(self)).Parent)).GetComponent<SimpleMoveComponent>();
					if (simpleMoveComponent.VelocitySource != (EVelocitySource)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					physicsComponent2.WillSelfVelocity = tSVector2;
					physicsComponent3 = self;
					tSVector3 = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector4 = tSVector3;
						physicsComponent4 = physicsComponent3;
						num = 2;
						continue;
					}
					goto IL_0147;
				case 6:
					physicsComponent4.LastWillVelocity = tSVector4;
					((SimpleMoveComponent)(simpleMoveComponent)).Stop();
					return;
				case 2:
					physicsComponent3 = physicsComponent4;
					tSVector3 = __TraceHelpers.W_TSVector((tSVector4), (133089830));
					goto IL_0147;
				case 0:
					{
						((PhysicsComponent)(self)).SelfVelocity = (TSVector.zero);
						physicsComponent = self;
						tSVector = TSVector.zero;
						if (TraceRt.On)
						{
							tSVector2 = tSVector;
							physicsComponent2 = physicsComponent;
							num = 4;
							continue;
						}
						goto IL_012b;
					}
					IL_012b:
					tSVector2 = tSVector;
					physicsComponent2 = physicsComponent;
					num = 1;
					continue;
					IL_0147:
					tSVector4 = tSVector3;
					physicsComponent4 = physicsComponent3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((290456441));
			goto IL_0096;
		}

		public static void NormalStop(this PhysicsComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				SimpleMoveComponent simpleMoveComponent = ((Entity)(((Entity)(self)).Parent)).GetComponent<SimpleMoveComponent>();
				((SimpleMoveComponent)(simpleMoveComponent)).GravityRate = ((ExprUtility.Xor((-2097817526), (-2097817525))));
				((SimpleMoveComponent)(simpleMoveComponent)).FrictionRate = ((ExprUtility.Xor((-2097817526), (-2097817525))));
				return;
			}
			}
			TraceRt.E0((270250850));
			goto IL_002f;
		}

		public static void MoveCharacter(this PhysicsComponent self, TSVector toPosition)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0091;
			IL_0091:
			num = 2;
			goto IL_0008;
			IL_0008:
			PhysicsComponent physicsComponent4 = default;
			int num3 = default;
			TSVector tSVector = default;
			PhysicsComponent physicsComponent = default;
			while (true)
			{
				PhysicsComponent physicsComponent3;
				int num2;
				PhysicsComponent physicsComponent2;
				TSVector tSVector2;
				switch (num)
				{
				case 5:
					physicsComponent3 = physicsComponent4;
					num2 = TraceRt.WI((num3), (107655014));
					goto IL_00b4;
				case 0:
					physicsComponent4.MovePositionDirty = (byte)num3 != 0;
					physicsComponent2 = self;
					tSVector2 = toPosition;
					if (TraceRt.On)
					{
						tSVector = tSVector2;
						physicsComponent = physicsComponent2;
						num = 3;
						continue;
					}
					goto IL_00cf;
				case 2:
					physicsComponent3 = self;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						physicsComponent4 = physicsComponent3;
						num = 5;
						continue;
					}
					goto IL_00b4;
				case 3:
					physicsComponent2 = physicsComponent;
					tSVector2 = __TraceHelpers.W_TSVector((tSVector), (415715650));
					goto IL_00cf;
				case 1:
					{
						physicsComponent.MovePositionTarget = tSVector;
						return;
					}
					IL_00b4:
					num3 = num2;
					physicsComponent4 = physicsComponent3;
					num = 0;
					continue;
					IL_00cf:
					tSVector = tSVector2;
					physicsComponent = physicsComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((133788030));
			goto IL_0091;
		}

		public static void RotateCharacter(this PhysicsComponent self, TSQuaternion toRotation)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0063;
			IL_0063:
			num = 3;
			goto IL_000b;
			IL_000b:
			PhysicsComponent physicsComponent2 = default;
			int num2 = default;
			PhysicsComponent physicsComponent = default;
			TSQuaternion tSQuaternion = default;
			while (true)
			{
				PhysicsComponent physicsComponent4;
				int num3;
				PhysicsComponent physicsComponent3;
				TSQuaternion tSQuaternion2;
				switch (num)
				{
				case 0:
					physicsComponent4 = physicsComponent2;
					num3 = TraceRt.WI((num2), (183865908));
					goto IL_00c3;
				case 4:
					physicsComponent3 = physicsComponent;
					tSQuaternion2 = __TraceHelpers.W_TSQuaternion((tSQuaternion), (201442766));
					goto IL_00de;
				case 3:
					physicsComponent4 = self;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						physicsComponent2 = physicsComponent4;
						num = 0;
						continue;
					}
					goto IL_00c3;
				case 2:
					physicsComponent2.MoveRotationDirty = (byte)num2 != 0;
					physicsComponent3 = self;
					tSQuaternion2 = toRotation;
					if (TraceRt.On)
					{
						tSQuaternion = tSQuaternion2;
						physicsComponent = physicsComponent3;
						num = 4;
						continue;
					}
					goto IL_00de;
				case 5:
					{
						physicsComponent.MoveRotationTarget = tSQuaternion;
						return;
					}
					IL_00c3:
					num2 = num3;
					physicsComponent2 = physicsComponent4;
					num = 2;
					continue;
					IL_00de:
					tSQuaternion = tSQuaternion2;
					physicsComponent = physicsComponent3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((390062681));
			goto IL_0063;
		}

		public static void ActiveCollision(this PhysicsComponent self, bool active)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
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
					num3 = TraceRt.WI((num2), (397249269));
					goto IL_0074;
				case 1:
					physicsComponent2 = self;
					num3 = (active ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						physicsComponent = physicsComponent2;
						num = 0;
						continue;
					}
					goto IL_0074;
				case 3:
					{
						physicsComponent.SolveMovementCollisions = (byte)num2 != 0;
						return;
					}
					IL_0074:
					num2 = num3;
					physicsComponent = physicsComponent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((357921950), (active ? 1 : 0));
			goto IL_0020;
		}

		public static void ActiveGroundSolving(this PhysicsComponent self, bool stabilitySolvingActive)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			PhysicsComponent physicsComponent = default;
			while (true)
			{
				PhysicsComponent physicsComponent2;
				int num3;
				switch (num)
				{
				case 2:
					physicsComponent2 = self;
					num3 = (stabilitySolvingActive ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						physicsComponent = physicsComponent2;
						num = 3;
						continue;
					}
					goto IL_0074;
				case 3:
					physicsComponent2 = physicsComponent;
					num3 = TraceRt.WI((num2), (404532839));
					goto IL_0074;
				case 0:
					{
						physicsComponent._solveGrounding = (byte)num2 != 0;
						return;
					}
					IL_0074:
					num2 = num3;
					physicsComponent = physicsComponent2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((487494463), (stabilitySolvingActive ? 1 : 0));
			goto IL_003e;
		}

		public static void SetCapsuleDimensions(this PhysicsComponent self, FP radius, FP height, FP yOffset)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				height = TSMath.Max((height), (((radius) * ((FP)(-1492999995))) + ((FP)(755033775))));
				TSVector tSVector = ((Unit)(((Entity)(self)).GetParent<Unit>())).LocalScale;
				((PhysicsComponent)(self)).CapsuleRadius = ((radius) * (tSVector.x));
				((PhysicsComponent)(self)).CapsuleHeight = ((height) * (tSVector.y));
				((PhysicsComponent)(self)).CapsuleYOffset = ((yOffset) * (tSVector.y));
				return;
			}
			}
			int num2 = 489749246;
			long serializedValue = radius._serializedValue;
			int num3 = (int)ExprUtility.Xor((serializedValue), (serializedValue >> 32));
			long serializedValue2 = height._serializedValue;
			int num4 = (int)(serializedValue2 ^ (serializedValue2 >> 32));
			long serializedValue3 = yOffset._serializedValue;
			TraceRt.E3((num2), (num3), (num4), ((int)(serializedValue3 ^ (serializedValue3 >> 32))));
			goto IL_0029;
		}

		public static void ForceUnground(this PhysicsComponent self, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 2;
			goto IL_0008;
			IL_0008:
			PhysicsComponent physicsComponent3 = default;
			int num3 = default;
			FP fP = default;
			PhysicsComponent physicsComponent = default;
			while (true)
			{
				PhysicsComponent physicsComponent4;
				FP fP2;
				PhysicsComponent physicsComponent2;
				int num2;
				switch (num)
				{
				case 4:
					physicsComponent3._mustUnground = (byte)num3 != 0;
					physicsComponent4 = self;
					fP2 = time;
					if (TraceRt.On)
					{
						fP = fP2;
						physicsComponent = physicsComponent4;
						num = 0;
						continue;
					}
					goto IL_00f3;
				case 2:
					physicsComponent2 = self;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num2;
						physicsComponent3 = physicsComponent2;
						num = 5;
						continue;
					}
					goto IL_00d8;
				case 0:
					physicsComponent4 = physicsComponent;
					fP2 = __TraceHelpers.W_FP((fP), (361254634));
					goto IL_00f3;
				case 5:
					physicsComponent2 = physicsComponent3;
					num2 = TraceRt.WI((num3), (190888865));
					goto IL_00d8;
				case 1:
					{
						physicsComponent._mustUngroundTimeCounter = fP;
						return;
					}
					IL_00f3:
					fP = fP2;
					physicsComponent = physicsComponent4;
					num = 1;
					continue;
					IL_00d8:
					num3 = num2;
					physicsComponent3 = physicsComponent2;
					num = 4;
					continue;
				}
				break;
			}
			int num4 = 216962367;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num4), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0030;
		}

		public static bool Grounded(this PhysicsComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
				num = (self.GroundingStatus.IsStableOnGround ? 2 : 1);
			}
		}
	}
}
