namespace VGame.Battle.Function
{
	[FriendOf(typeof(SimpleMoveComponent))]
	[FriendOf(typeof(VelocityOnceComponent))]
	public static class SimpleMoveComponentInternalSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_SimpleMoveComponent_AwakeSystem : AwakeSystem<SimpleMoveComponent>
		{
			protected override void Awake(SimpleMoveComponent self)
			{
				SimpleMoveComponentInternalSystem.Awake((SimpleMoveComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_SimpleMoveComponent_ResetSystem : ResetSystem<SimpleMoveComponent>
		{
			protected override void Reset(SimpleMoveComponent self)
			{
				SimpleMoveComponentInternalSystem.Reset((SimpleMoveComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this SimpleMoveComponent self)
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
				((Entity)(self)).GetOrAddComponent<VelocityOnceComponent>();
				SimpleMoveComponentInternalSystem.Reset((SimpleMoveComponent)(self));
				return;
			}
			TraceRt.E0((519474735));
			goto IL_0038;
		}

		[EntitySystem]
		private static void Reset(this SimpleMoveComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00be;
			IL_00be:
			num = 3;
			goto IL_000b;
			IL_000b:
			SimpleMoveComponent simpleMoveComponent4 = default;
			FP fP = default;
			SimpleMoveComponent simpleMoveComponent2 = default;
			TSVector tSVector2 = default;
			FixedLengthQueue<VelocityOnce> fixedLengthQueue = default;
			int num2 = default;
			SimpleMoveComponent simpleMoveComponent3 = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent5;
				FP fP2;
				FixedLengthQueue<VelocityOnce> fixedLengthQueue2;
				SimpleMoveComponent simpleMoveComponent6;
				int num3;
				SimpleMoveComponent simpleMoveComponent;
				TSVector tSVector;
				switch (num)
				{
				case 6:
					simpleMoveComponent5 = simpleMoveComponent4;
					fP2 = __TraceHelpers.W_FP((fP), (143952703));
					goto IL_0231;
				case 0:
					simpleMoveComponent2._SelfPosOffset = tSVector2;
					((SimpleMoveComponent)(self)).SelfAgainstOffset = (TSVector.zero);
					((SimpleMoveComponent)(self)).ClearOverrideOffset();
					((SimpleMoveComponent)(self)).Stop();
					fixedLengthQueue2 = ((Entity)(self)).GetComponent<VelocityOnceComponent>().VelocityOnceQueue;
					if (TraceRt.On)
					{
						fixedLengthQueue = fixedLengthQueue2;
						num = 5;
						continue;
					}
					goto IL_0285;
				case 9:
					simpleMoveComponent4.puppetSpeed = fP;
					((SimpleMoveComponent)(self)).FrictionAcceleration = (((TbParam)(((Tables)(CfgManager.tables)).TbParam)).Friction);
					self._rotationVelocity = default;
					self.RotateSmoothTime = default;
					simpleMoveComponent6 = self;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						simpleMoveComponent3 = simpleMoveComponent6;
						num = 7;
						continue;
					}
					goto IL_024c;
				case 3:
					((SimpleMoveComponent)(self)).Gravity = (((TbParam)(((Tables)(CfgManager.tables)).TbParam)).JumpGravity);
					simpleMoveComponent5 = self;
					fP2 = ((TbParam)(((Tables)(CfgManager.tables)).TbParam)).PuppetSpeed;
					if (TraceRt.On)
					{
						fP = fP2;
						simpleMoveComponent4 = simpleMoveComponent5;
						num = 6;
						continue;
					}
					goto IL_0231;
				case 5:
					fixedLengthQueue2 = fixedLengthQueue;
					TraceRt.WS((ExprUtility.Add((1220778950), (-817081769))));
					goto IL_0285;
				case 7:
					simpleMoveComponent6 = simpleMoveComponent3;
					num3 = TraceRt.WI((num2), (40936567));
					goto IL_024c;
				case 1:
					simpleMoveComponent3.RotateFace = (byte)num2 != 0;
					((SimpleMoveComponent)(self)).Acceleration = ((100000));
					simpleMoveComponent = self;
					tSVector = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						simpleMoveComponent2 = simpleMoveComponent;
						num = 4;
						continue;
					}
					goto IL_0269;
				case 4:
					simpleMoveComponent = simpleMoveComponent2;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (534100451));
					goto IL_0269;
				case 2:
					{
						fixedLengthQueue.Clear();
						return;
					}
					IL_0231:
					fP = fP2;
					simpleMoveComponent4 = simpleMoveComponent5;
					num = 9;
					continue;
					IL_0269:
					tSVector2 = tSVector;
					simpleMoveComponent2 = simpleMoveComponent;
					num = 0;
					continue;
					IL_0285:
					fixedLengthQueue = fixedLengthQueue2;
					num = 2;
					continue;
					IL_024c:
					num2 = num3;
					simpleMoveComponent3 = simpleMoveComponent6;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((353588899));
			goto IL_00be;
		}

		public static void ClearOverrideOffset(this SimpleMoveComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0047;
			IL_0047:
			num = 2;
			goto IL_000b;
			IL_000b:
			SimpleMoveComponent simpleMoveComponent3 = default;
			int num3 = default;
			TSVector tSVector = default;
			SimpleMoveComponent simpleMoveComponent = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent4;
				TSVector tSVector2;
				SimpleMoveComponent simpleMoveComponent2;
				int num2;
				switch (num)
				{
				case 5:
					simpleMoveComponent3.bOverrideSelfPosOffset = (byte)num3 != 0;
					simpleMoveComponent4 = self;
					tSVector2 = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector = tSVector2;
						simpleMoveComponent = simpleMoveComponent4;
						num = 4;
						continue;
					}
					goto IL_00f4;
				case 4:
					simpleMoveComponent4 = simpleMoveComponent;
					tSVector2 = __TraceHelpers.W_TSVector((tSVector), (0x77FA64F7 ^ 1778417635));
					goto IL_00f4;
				case 0:
					simpleMoveComponent2 = simpleMoveComponent3;
					num2 = TraceRt.WI((num3), (ExprUtility.Xor((-342508278), (-393952821))));
					goto IL_00d9;
				case 2:
					simpleMoveComponent2 = self;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						simpleMoveComponent3 = simpleMoveComponent2;
						num = 0;
						continue;
					}
					goto IL_00d9;
				case 3:
					{
						simpleMoveComponent.OverrideSelfPosOffset = tSVector;
						return;
					}
					IL_00f4:
					tSVector = tSVector2;
					simpleMoveComponent = simpleMoveComponent4;
					num = 3;
					continue;
					IL_00d9:
					num3 = num2;
					simpleMoveComponent3 = simpleMoveComponent2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((270324122));
			goto IL_0047;
		}

		public static void SetOverrideOffset(this SimpleMoveComponent self, TSVector newValue)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 0;
			goto IL_0008;
			IL_0008:
			SimpleMoveComponent simpleMoveComponent3 = default;
			int num3 = default;
			SimpleMoveComponent simpleMoveComponent = default;
			TSVector tSVector = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent2;
				int num2;
				SimpleMoveComponent simpleMoveComponent4;
				TSVector tSVector2;
				switch (num)
				{
				case 1:
					simpleMoveComponent2 = simpleMoveComponent3;
					num2 = TraceRt.WI((num3), (78927021));
					goto IL_00c3;
				case 4:
					simpleMoveComponent4 = simpleMoveComponent;
					tSVector2 = __TraceHelpers.W_TSVector((tSVector), (277975324));
					goto IL_00de;
				case 3:
					simpleMoveComponent3.bOverrideSelfPosOffset = (byte)num3 != 0;
					simpleMoveComponent4 = self;
					tSVector2 = newValue;
					if (TraceRt.On)
					{
						tSVector = tSVector2;
						simpleMoveComponent = simpleMoveComponent4;
						num = 4;
						continue;
					}
					goto IL_00de;
				case 0:
					simpleMoveComponent2 = self;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num2;
						simpleMoveComponent3 = simpleMoveComponent2;
						num = 1;
						continue;
					}
					goto IL_00c3;
				case 5:
					{
						simpleMoveComponent.OverrideSelfPosOffset = tSVector;
						return;
					}
					IL_00c3:
					num3 = num2;
					simpleMoveComponent3 = simpleMoveComponent2;
					num = 3;
					continue;
					IL_00de:
					tSVector = tSVector2;
					simpleMoveComponent = simpleMoveComponent4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((143977656));
			goto IL_003e;
		}

		public static void EnterFrame(this SimpleMoveComponent self, FP fixedDeltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				SimpleMoveComponentInternalSystem.PuppetMove((SimpleMoveComponent)(self), (fixedDeltaTime), (((byte)(0))) != 0);
				return;
			}
			int num2 = 280266656;
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_004a;
		}

		public static void Align(this SimpleMoveComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				SimpleMoveComponentInternalSystem.PuppetMove((SimpleMoveComponent)(self), ((ExprUtility.Multiply((-1691519837), (0)))), (((byte)(1))) != 0);
				return;
			}
			TraceRt.E0((4724421));
			goto IL_0029;
		}

		private unsafe static void PuppetMove(this SimpleMoveComponent self, FP fixedDeltaTime, bool immediate)
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000c;
			}
			goto IL_0078;
			IL_0078:
			num = 18;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			Unit unit2 = default;
			TSVector tSVector2 = default;
			bool flag2 = default;
			int num4 = default;
			cfg.action.EActionType eActionType = default;
			FSMComponent fSMComponent = default;
			bool flag = default;
			int num5 = default;
			CPuppetFollowInfo cPuppetFollowInfo = default;
			FP fP2 = default;
			FP fP = default;
			TSVector tSVector = default;
			while (true)
			{
				int num3;
				TSVector tSVector3;
				int num2;
				switch (num)
				{
				case 2:
					num3 = 1;
					goto IL_0690;
				case 22:
					((Unit)(unit)).Rotation = (((Unit)(unit2)).Rotation);
					((Unit)(unit)).Position = (tSVector2);
					return;
				case 1:
					flag2 = (byte)num4 != 0;
					eActionType = ((FSMComponent)(fSMComponent)).CurrentLeafStateTag();
					if (eActionType != (cfg.action.EActionType)(1))
					{
						num = 8;
						continue;
					}
					goto IL_01da;
				case 18:
					unit = ((Entity)(self)).GetParent<Unit>();
					if (((Unit)(unit)).Type != (EEntityType)3)
					{
						return;
					}
					num = 11;
					continue;
				case 14:
					flag = (byte)num5 != 0;
					num = ((((FSMComponent)(((Entity)(unit2)).GetComponent<FSMComponent>())).CurrentLeafStateTag() != (cfg.action.EActionType)2) ? 6 : 2);
					continue;
				case 10:
				{
					VirtualInputComponent virtualInputComponent = ((Entity)(((Entity)(self)).Parent)).GetComponent<VirtualInputComponent>();
					int num6 = 18;
					tSVector3 = default;
					((VirtualInputComponent)(virtualInputComponent)).SetInputValue((EInputKey)(num6), (tSVector3));
					return;
				}
				case 23:
					((Unit)(unit)).Rotation = (((Unit)(unit2)).Rotation);
					goto IL_0239;
				case 3:
					if (eActionType == (cfg.action.EActionType)2)
					{
						num = 4;
						continue;
					}
					if (flag)
					{
						num = 17;
						continue;
					}
					return;
				case 20:
					Log.LogError((string)("傀儡的跟随信息为空，puppetId={0}，characterId={1}"), (((Unit)(unit)).ConfigId), (((Unit)(unit2)).ConfigId));
					return;
				case 13:
				{
					tSVector2 = (((Unit)(unit2)).Position) + ((((Unit)(unit2)).Rotation) * (new TSVector(((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetX, ((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetY, ((CPuppetFollowInfo)(cPuppetFollowInfo)).OffsetZ)));
					FP zero = ((CPuppetFollowInfo)(cPuppetFollowInfo)).AreaX;
					fP2 = ((CPuppetFollowInfo)(cPuppetFollowInfo)).AreaY;
					fP = ((CPuppetFollowInfo)(cPuppetFollowInfo)).AreaZ;
					tSVector = (TSQuaternion.Inverse((((Unit)(unit)).Rotation))) * ((((Unit)(unit)).Position) - (tSVector2));
					if (!(TSMath.Abs((tSVector.x))) > (zero))
					{
						num = 19;
						continue;
					}
					goto IL_010e;
				}
				case 6:
					tSVector3 = ((PhysicsComponent)(((Entity)(unit2)).GetComponent<PhysicsComponent>())).CurrentVelocity;
					num3 = ((((TSVector*)((nint)(&tSVector3)))->sqrMagnitude) > (FP.EN3) ? 1 : 0);
					goto IL_0690;
				case 9:
					if ((TSMath.Abs((tSVector.y))) < (FP.EN2))
					{
						num = 7;
						continue;
					}
					return;
				case 7:
					if ((TSMath.Abs((tSVector.z))) < (FP.EN2) && !flag2)
					{
						num = 10;
						continue;
					}
					return;
				case 0:
					num2 = 1;
					goto IL_0682;
				case 19:
					if (!(TSMath.Abs((tSVector.y))) > (fP2))
					{
						num = 16;
						continue;
					}
					goto IL_010e;
				case 5:
					((VirtualInputComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<VirtualInputComponent>())).SetInputValue((EInputKey)(18), ((((Unit)(unit2)).Position) - (((Unit)(unit)).Position)));
					((Unit)(unit)).Position = (TSVector.Lerp((((Unit)(unit)).Position), (tSVector2), ((fixedDeltaTime) * (self.puppetSpeed))));
					return;
				case 17:
					if (eActionType == (cfg.action.EActionType)(1))
					{
						num = 5;
						continue;
					}
					return;
				case 8:
					if (eActionType == (cfg.action.EActionType)2)
					{
						goto IL_01da;
					}
					goto IL_0239;
				case 21:
				{
					fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					unit2 = ((Unit)(unit)).FollowUnit;
					cPuppetFollowInfo = ((TbPuppetFollowInfo)(((Tables)(CfgManager.tables)).TbPuppetFollowInfo)).Get((((Unit)(unit)).ConfigId), (((Unit)(unit2)).ConfigId));
					FP zero = FP.Zero;
					fP2 = FP.Zero;
					fP = FP.Zero;
					if (cPuppetFollowInfo == null)
					{
						num = 12;
						continue;
					}
					goto IL_00ca;
				}
				case 4:
					((Unit)(unit)).Position = (TSVector.Lerp((((Unit)(unit)).Position), (tSVector2), ((fixedDeltaTime) * (self.puppetSpeed))));
					if ((TSMath.Abs((tSVector.x))) < (FP.EN2))
					{
						num = 9;
						continue;
					}
					return;
				case 12:
					cPuppetFollowInfo = ((TbPuppetFollowInfo)(((Tables)(CfgManager.tables)).TbPuppetFollowInfo)).DataList[0];
					goto IL_00ca;
				case 16:
					num2 = ((TSMath.Abs((tSVector.z))) > (fP) ? 1 : 0);
					goto IL_0682;
				case 11:
					{
						if (((Unit)(unit)).GetConfig<CPuppet>() == null)
						{
							return;
						}
						num = 21;
						continue;
					}
					IL_00ca:
					num = ((cPuppetFollowInfo == null) ? 20 : 13);
					continue;
					IL_0239:
					num = ((!immediate) ? 3 : 22);
					continue;
					IL_0682:
					num5 = num2;
					num = 14;
					continue;
					IL_0690:
					num4 = num3;
					num = 1;
					continue;
					IL_01da:
					num = 23;
					continue;
					IL_010e:
					num = 0;
					continue;
				}
				break;
			}
			int num7 = ExprUtility.Xor((-386359764), (-1854401));
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E2((num7), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))), (immediate ? 1 : 0));
			goto IL_0078;
		}

		public static void AddForceVelocity(this SimpleMoveComponent self, TSVector velocity, EVelocitySource source = EVelocitySource.Nan)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_014b;
			IL_014b:
			num = 5;
			goto IL_000b;
			IL_000b:
			TSVector tSVector2 = default;
			SimpleMoveComponent simpleMoveComponent2 = default;
			SimpleMoveComponent simpleMoveComponent4 = default;
			int num3 = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent;
				TSVector tSVector;
				SimpleMoveComponent simpleMoveComponent3;
				int num2;
				switch (num)
				{
				case 5:
					simpleMoveComponent = self;
					tSVector = (simpleMoveComponent.OnceVelocity) + (velocity);
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						simpleMoveComponent2 = simpleMoveComponent;
						num = 0;
						continue;
					}
					goto IL_0163;
				case 4:
					simpleMoveComponent3 = simpleMoveComponent4;
					num2 = TraceRt.WI((num3), (0x2160FAD0 ^ 710559015));
					goto IL_017e;
				case 1:
					((PhysicsComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<PhysicsComponent>())).ForceUnground(((FP)(1657413863)));
					return;
				case 2:
					simpleMoveComponent4.VelocitySource = (EVelocitySource)num3;
					if ((velocity.y) > ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 1;
						continue;
					}
					return;
				case 6:
					simpleMoveComponent2.OnceVelocity = tSVector2;
					simpleMoveComponent3 = self;
					num2 = (int)source;
					if (TraceRt.On)
					{
						num3 = num2;
						simpleMoveComponent4 = simpleMoveComponent3;
						num = 4;
						continue;
					}
					goto IL_017e;
				case 0:
					{
						simpleMoveComponent = simpleMoveComponent2;
						tSVector = __TraceHelpers.W_TSVector((tSVector2), (ExprUtility.Add((523214233), (-198417843))));
						goto IL_0163;
					}
					IL_0163:
					tSVector2 = tSVector;
					simpleMoveComponent2 = simpleMoveComponent;
					num = 6;
					continue;
					IL_017e:
					num3 = num2;
					simpleMoveComponent4 = simpleMoveComponent3;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((196815400));
			goto IL_014b;
		}

		public static void AddForceVelocityRelative(this SimpleMoveComponent self, TSVector velocity, EVelocitySource source = EVelocitySource.Nan)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0055;
			IL_0055:
			num = 4;
			goto IL_000b;
			IL_000b:
			SimpleMoveComponent simpleMoveComponent3 = default;
			int num2 = default;
			SimpleMoveComponent simpleMoveComponent2 = default;
			TSVector tSVector2 = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent4;
				int num3;
				SimpleMoveComponent simpleMoveComponent;
				TSVector tSVector;
				switch (num)
				{
				case 2:
					simpleMoveComponent4 = simpleMoveComponent3;
					num3 = TraceRt.WI((num2), (314734287));
					goto IL_0196;
				case 5:
					simpleMoveComponent3.VelocitySource = (EVelocitySource)num2;
					if ((velocity.y) > ((0)))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((PhysicsComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<PhysicsComponent>())).ForceUnground(((FP)(1657413863)));
					return;
				case 6:
					simpleMoveComponent = simpleMoveComponent2;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (ExprUtility.Multiply((-676227233), (-373327036))));
					goto IL_017a;
				case 1:
					simpleMoveComponent2.OnceVelocity = tSVector2;
					simpleMoveComponent4 = self;
					num3 = (int)source;
					if (TraceRt.On)
					{
						num2 = num3;
						simpleMoveComponent3 = simpleMoveComponent4;
						num = 2;
						continue;
					}
					goto IL_0196;
				case 4:
					{
						Unit unit = ((Entity)(self)).GetParent<Unit>();
						simpleMoveComponent = self;
						tSVector = (simpleMoveComponent.OnceVelocity) + ((((Unit)(unit)).Rotation) * (velocity));
						if (TraceRt.On)
						{
							tSVector2 = tSVector;
							simpleMoveComponent2 = simpleMoveComponent;
							num = 6;
							continue;
						}
						goto IL_017a;
					}
					IL_0196:
					num2 = num3;
					simpleMoveComponent3 = simpleMoveComponent4;
					num = 5;
					continue;
					IL_017a:
					tSVector2 = tSVector;
					simpleMoveComponent2 = simpleMoveComponent;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-573365933), (760594365))));
			goto IL_0055;
		}

		public static void ReInit(this SimpleMoveComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				SimpleMoveComponentInternalSystem.Reset((SimpleMoveComponent)(self));
				((SimpleMoveComponent)(self)).Gravity = (((TbParam)(((Tables)(CfgManager.tables)).TbParam)).JumpGravity);
				((SimpleMoveComponent)(self)).FrictionAcceleration = (((TbParam)(((Tables)(CfgManager.tables)).TbParam)).Friction);
				return;
			}
			TraceRt.E0((0x1E341370 ^ 517168615));
			goto IL_0021;
		}

		public static void SetTargetRotation(this SimpleMoveComponent self, TSVector forward, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0064;
			IL_0064:
			num = 5;
			goto IL_0008;
			IL_0008:
			SimpleMoveComponent simpleMoveComponent3 = default;
			TSVector tSVector2 = default;
			FP fP = default;
			SimpleMoveComponent simpleMoveComponent = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent2;
				TSVector tSVector;
				SimpleMoveComponent simpleMoveComponent4;
				FP fP2;
				switch (num)
				{
				case 2:
					simpleMoveComponent2 = simpleMoveComponent3;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (0x557B81E5 ^ 1398567319));
					goto IL_00bf;
				case 0:
					simpleMoveComponent3.TargetDirection = tSVector2;
					simpleMoveComponent4 = self;
					fP2 = time;
					if (TraceRt.On)
					{
						fP = fP2;
						simpleMoveComponent = simpleMoveComponent4;
						num = 1;
						continue;
					}
					goto IL_00da;
				case 1:
					simpleMoveComponent4 = simpleMoveComponent;
					fP2 = __TraceHelpers.W_FP((fP), (217270439));
					goto IL_00da;
				case 5:
					simpleMoveComponent2 = self;
					tSVector = forward;
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						simpleMoveComponent3 = simpleMoveComponent2;
						num = 2;
						continue;
					}
					goto IL_00bf;
				case 3:
					{
						simpleMoveComponent.RotateSmoothTime = fP;
						return;
					}
					IL_00bf:
					tSVector2 = tSVector;
					simpleMoveComponent3 = simpleMoveComponent2;
					num = 0;
					continue;
					IL_00da:
					fP = fP2;
					simpleMoveComponent = simpleMoveComponent4;
					num = 3;
					continue;
				}
				break;
			}
			int num2 = 318063851;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0064;
		}

		public static void SetTargetHorizontalVelocity(this SimpleMoveComponent self, TSVector velocity, FP acceleration, FP rotateSmoothTime, bool instant = false, bool rotateFace = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0216;
			IL_0216:
			num = 12;
			goto IL_000b;
			IL_000b:
			SimpleMoveComponent simpleMoveComponent5 = default;
			TSVector tSVector4 = default;
			FP fP4 = default;
			SimpleMoveComponent simpleMoveComponent11 = default;
			SimpleMoveComponent simpleMoveComponent8 = default;
			int num3 = default;
			SimpleMoveComponent simpleMoveComponent = default;
			FP fP = default;
			TSVector tSVector5 = default;
			SimpleMoveComponent simpleMoveComponent9 = default;
			SimpleMoveComponent simpleMoveComponent13 = default;
			TSVector tSVector7 = default;
			TSVector tSVector2 = default;
			SimpleMoveComponent simpleMoveComponent3 = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent10;
				FP fP3;
				SimpleMoveComponent simpleMoveComponent7;
				int num2;
				SimpleMoveComponent simpleMoveComponent6;
				FP fP2;
				SimpleMoveComponent simpleMoveComponent14;
				TSVector tSVector8;
				SimpleMoveComponent simpleMoveComponent12;
				TSVector tSVector6;
				SimpleMoveComponent simpleMoveComponent2;
				TSVector tSVector;
				SimpleMoveComponent simpleMoveComponent4;
				TSVector tSVector3;
				switch (num)
				{
				case 5:
					simpleMoveComponent5.TargetDirection = tSVector4;
					((SimpleMoveComponent)(self)).Acceleration = ((1000000));
					simpleMoveComponent10 = self;
					fP3 = (0);
					if (TraceRt.On)
					{
						fP4 = fP3;
						simpleMoveComponent11 = simpleMoveComponent10;
						num = 13;
						continue;
					}
					goto IL_0362;
				case 2:
					if (!(((SimpleMoveComponent)(self)).Acceleration) <= ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 16;
						continue;
					}
					goto IL_00f2;
				case 13:
					simpleMoveComponent10 = simpleMoveComponent11;
					fP3 = __TraceHelpers.W_FP((fP4), (ExprUtility.Multiply((563658729), (132999831))));
					goto IL_0362;
				case 18:
					simpleMoveComponent7 = simpleMoveComponent8;
					num2 = TraceRt.WI((num3), (154117591));
					goto IL_030c;
				case 0:
					simpleMoveComponent6 = simpleMoveComponent;
					fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Xor((-1777374962), (-1868585429))));
					goto IL_03bc;
				case 3:
					simpleMoveComponent14 = self;
					tSVector8 = velocity;
					if (TraceRt.On)
					{
						tSVector5 = tSVector8;
						simpleMoveComponent9 = simpleMoveComponent14;
						num = 14;
						continue;
					}
					goto IL_0327;
				case 4:
					simpleMoveComponent12 = simpleMoveComponent13;
					tSVector6 = __TraceHelpers.W_TSVector((tSVector7), (370228328));
					goto IL_0380;
				case 14:
					simpleMoveComponent14 = simpleMoveComponent9;
					tSVector8 = __TraceHelpers.W_TSVector((tSVector5), (362873028));
					goto IL_0327;
				case 10:
					simpleMoveComponent13.TargetVelocity = tSVector7;
					simpleMoveComponent2 = self;
					tSVector = velocity;
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						simpleMoveComponent3 = simpleMoveComponent2;
						num = 15;
						continue;
					}
					goto IL_039e;
				case 7:
					simpleMoveComponent11.RotateSmoothTime = fP4;
					return;
				case 16:
					simpleMoveComponent12 = self;
					tSVector6 = velocity;
					if (TraceRt.On)
					{
						tSVector7 = tSVector6;
						simpleMoveComponent13 = simpleMoveComponent12;
						num = 4;
						continue;
					}
					goto IL_0380;
				case 12:
					velocity.y = (0);
					simpleMoveComponent7 = self;
					num2 = (rotateFace ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						simpleMoveComponent8 = simpleMoveComponent7;
						num = 18;
						continue;
					}
					goto IL_030c;
				case 17:
					simpleMoveComponent9.TargetVelocity = tSVector5;
					simpleMoveComponent4 = self;
					tSVector3 = velocity;
					if (TraceRt.On)
					{
						tSVector4 = tSVector3;
						simpleMoveComponent5 = simpleMoveComponent4;
						num = 11;
						continue;
					}
					goto IL_0344;
				case 8:
					simpleMoveComponent8.RotateFace = (byte)num3 != 0;
					if (!instant)
					{
						num = 2;
						continue;
					}
					goto IL_00f2;
				case 9:
					simpleMoveComponent3.TargetDirection = tSVector2;
					((SimpleMoveComponent)(self)).Acceleration = (acceleration);
					simpleMoveComponent6 = self;
					fP2 = rotateSmoothTime;
					if (TraceRt.On)
					{
						fP = fP2;
						simpleMoveComponent = simpleMoveComponent6;
						num = 0;
						continue;
					}
					goto IL_03bc;
				case 11:
					simpleMoveComponent4 = simpleMoveComponent5;
					tSVector3 = __TraceHelpers.W_TSVector((tSVector4), (287975411));
					goto IL_0344;
				case 15:
					simpleMoveComponent2 = simpleMoveComponent3;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (337616733));
					goto IL_039e;
				case 6:
					{
						simpleMoveComponent.RotateSmoothTime = fP;
						return;
					}
					IL_030c:
					num3 = num2;
					simpleMoveComponent8 = simpleMoveComponent7;
					num = 8;
					continue;
					IL_0344:
					tSVector4 = tSVector3;
					simpleMoveComponent5 = simpleMoveComponent4;
					num = 5;
					continue;
					IL_00f2:
					num = 3;
					continue;
					IL_0362:
					fP4 = fP3;
					simpleMoveComponent11 = simpleMoveComponent10;
					num = 7;
					continue;
					IL_039e:
					tSVector2 = tSVector;
					simpleMoveComponent3 = simpleMoveComponent2;
					num = 9;
					continue;
					IL_0380:
					tSVector7 = tSVector6;
					simpleMoveComponent13 = simpleMoveComponent12;
					num = 10;
					continue;
					IL_0327:
					tSVector5 = tSVector8;
					simpleMoveComponent9 = simpleMoveComponent14;
					num = 17;
					continue;
					IL_03bc:
					fP = fP2;
					simpleMoveComponent = simpleMoveComponent6;
					num = 6;
					continue;
				}
				break;
			}
			int num4 = 513530059;
			long serializedValue = acceleration._serializedValue;
			int num5 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = rotateSmoothTime._serializedValue;
			TraceRt.E4((num4), (num5), ((int)ExprUtility.Xor((serializedValue2), (serializedValue2 >> 32))), (instant ? 1 : 0), (rotateFace ? 1 : 0));
			goto IL_0216;
		}

		public unsafe static void ApplyRotation(this SimpleMoveComponent self, ref TSQuaternion currentRotation, FP deltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_0175;
			IL_0175:
			num = 12;
			goto IL_000c;
			IL_000c:
			SimpleMoveComponent simpleMoveComponent4 = default;
			FP fP5 = default;
			TSVector tSVector3 = default;
			FP fP3 = default;
			TSVector tSVector5 = default;
			TSVector tSVector2 = default;
			SimpleMoveComponent simpleMoveComponent2 = default;
			TSVector tSVector4 = default;
			FP fP2 = default;
			TSVector tSVector6 = default;
			FP fP = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent3;
				FP fP4;
				TSQuaternion tSQuaternion;
				SimpleMoveComponent simpleMoveComponent;
				TSVector tSVector;
				switch (num)
				{
				case 12:
					if (!self.RotateFace)
					{
						return;
					}
					num = 13;
					continue;
				case 3:
					simpleMoveComponent3 = simpleMoveComponent4;
					fP4 = __TraceHelpers.W_FP((fP5), (ExprUtility.Multiply((1737381117), (1614704191))));
					goto IL_0385;
				case 11:
					tSQuaternion = TSQuaternion.LookRotation((tSVector3), (TSVector.up));
					((TSQuaternion*)((nint)(&tSQuaternion)))->ToAngleAxis(out *(FP*)((UIntPtr)(&fP3)), out *(TSVector*)((UIntPtr)(&tSVector5)));
					if ((tSVector5.y) < ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 4;
						continue;
					}
					goto IL_01d3;
				case 0:
					simpleMoveComponent4._rotationVelocity = fP5;
					simpleMoveComponent = self;
					tSVector = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						simpleMoveComponent2 = simpleMoveComponent;
						num = 10;
						continue;
					}
					goto IL_03a5;
				case 5:
					tSQuaternion = TSQuaternion.LookRotation((tSVector4), (TSVector.up));
					((TSQuaternion*)((nint)(&tSQuaternion)))->ToAngleAxis(out *(FP*)((UIntPtr)(&fP2)), out *(TSVector*)((UIntPtr)(&tSVector6)));
					if ((tSVector6.y) < ((0)))
					{
						num = 6;
						continue;
					}
					goto IL_028a;
				case 9:
					simpleMoveComponent2.TargetDirection = tSVector2;
					goto IL_00d9;
				case 4:
					fP3 = -(fP3);
					goto IL_01d3;
				case 1:
					fP = TSMath.SmoothDampAngle((fP2), (fP3), ref *(FP*)((UIntPtr)Unsafe.AsPointer(ref self._rotationVelocity)), (self.RotateSmoothTime), ((10000)), (deltaTime));
					if ((FP.Abs(((fP) - (fP3)))) < (FP.EN2))
					{
						num = 7;
						continue;
					}
					goto IL_00d9;
				case 7:
					fP = fP3;
					simpleMoveComponent3 = self;
					fP4 = (0);
					if (TraceRt.On)
					{
						fP5 = fP4;
						simpleMoveComponent4 = simpleMoveComponent3;
						num = 3;
						continue;
					}
					goto IL_0385;
				case 13:
					tSVector3 = self.TargetDirection;
					tSVector3.y = (ExprUtility.Multiply((-1691519837), (0)));
					tSVector3 = ((TSVector*)((nint)(&tSVector3)))->normalized;
					tSVector4 = ((Unit)(((Entity)(self)).GetParent<Unit>())).Forward;
					tSVector4.y = (0);
					tSVector4 = ((TSVector*)((nint)(&tSVector4)))->normalized;
					if ((((TSVector*)((nint)Unsafe.AsPointer(ref self.TargetDirection)))->magnitude) <= (FP.EN4))
					{
						tSVector3 = tSVector4;
					}
					num = 11;
					continue;
				case 6:
					fP2 = -(fP2);
					goto IL_028a;
				case 10:
					simpleMoveComponent = simpleMoveComponent2;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (100454938));
					goto IL_03a5;
				case 2:
					{
						currentRotation = TSQuaternion.AngleAxis((fP), (TSVector.up));
						return;
					}
					IL_03a5:
					tSVector2 = tSVector;
					simpleMoveComponent2 = simpleMoveComponent;
					num = 9;
					continue;
					IL_01d3:
					num = 5;
					continue;
					IL_00d9:
					num = 2;
					continue;
					IL_028a:
					num = 1;
					continue;
					IL_0385:
					fP5 = fP4;
					simpleMoveComponent4 = simpleMoveComponent3;
					num = 0;
					continue;
				}
				break;
			}
			int num2 = ExprUtility.Multiply((778329517), (1810397503));
			long serializedValue = deltaTime._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0175;
		}

		public static void Stop(this SimpleMoveComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_0008;
			}
			goto IL_012a;
			IL_012a:
			num = 3;
			goto IL_0008;
			IL_0008:
			SimpleMoveComponent simpleMoveComponent5 = default;
			TSVector tSVector5 = default;
			SimpleMoveComponent simpleMoveComponent9 = default;
			TSVector tSVector7 = default;
			TSVector tSVector2 = default;
			SimpleMoveComponent simpleMoveComponent2 = default;
			SimpleMoveComponent simpleMoveComponent7 = default;
			int num3 = default;
			SimpleMoveComponent simpleMoveComponent = default;
			TSVector tSVector = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent4;
				TSVector tSVector4;
				SimpleMoveComponent simpleMoveComponent10;
				TSVector tSVector8;
				SimpleMoveComponent simpleMoveComponent8;
				TSVector tSVector6;
				SimpleMoveComponent simpleMoveComponent6;
				int num2;
				SimpleMoveComponent simpleMoveComponent3;
				TSVector tSVector3;
				switch (num)
				{
				case 0:
					simpleMoveComponent4 = simpleMoveComponent5;
					tSVector4 = __TraceHelpers.W_TSVector((tSVector5), (320834341));
					goto IL_0251;
				case 3:
					((SimpleMoveComponent)(self)).GravityRate = ((1));
					if (((Unit)(((Entity)(self)).GetParent<Unit>())).Type == (EEntityType)3)
					{
						num = 2;
						continue;
					}
					goto IL_021e;
				case 1:
					((SimpleMoveComponent)(self)).FrictionRate = ((ExprUtility.Xor((-2097817526), (-2097817525))));
					simpleMoveComponent4 = self;
					tSVector4 = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector5 = tSVector4;
						simpleMoveComponent5 = simpleMoveComponent4;
						num = 0;
						continue;
					}
					goto IL_0251;
				case 11:
					simpleMoveComponent9.OtherAddVelocity = tSVector7;
					simpleMoveComponent10 = self;
					tSVector8 = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector2 = tSVector8;
						simpleMoveComponent2 = simpleMoveComponent10;
						num = 5;
						continue;
					}
					goto IL_02a7;
				case 5:
					simpleMoveComponent10 = simpleMoveComponent2;
					tSVector8 = __TraceHelpers.W_TSVector((tSVector2), (ExprUtility.Add((-1795836691), (2022128973))));
					goto IL_02a7;
				case 2:
					((SimpleMoveComponent)(self)).GravityRate = ((0));
					goto IL_021e;
				case 8:
					simpleMoveComponent8 = simpleMoveComponent9;
					tSVector6 = __TraceHelpers.W_TSVector((tSVector7), (ExprUtility.Add((-883504312), (1149587079))));
					goto IL_0289;
				case 4:
					simpleMoveComponent6 = simpleMoveComponent7;
					num2 = TraceRt.WI((num3), (51745392));
					goto IL_026c;
				case 12:
					simpleMoveComponent3 = simpleMoveComponent;
					tSVector3 = __TraceHelpers.W_TSVector((tSVector), (93280189));
					goto IL_02c5;
				case 10:
					simpleMoveComponent7.VelocitySource = (EVelocitySource)num3;
					simpleMoveComponent8 = self;
					tSVector6 = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector7 = tSVector6;
						simpleMoveComponent9 = simpleMoveComponent8;
						num = 8;
						continue;
					}
					goto IL_0289;
				case 9:
					simpleMoveComponent5.OnceVelocity = tSVector5;
					simpleMoveComponent6 = self;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						simpleMoveComponent7 = simpleMoveComponent6;
						num = 4;
						continue;
					}
					goto IL_026c;
				case 6:
					simpleMoveComponent2.TargetVelocity = tSVector2;
					simpleMoveComponent3 = self;
					tSVector3 = TSVector.zero;
					if (TraceRt.On)
					{
						tSVector = tSVector3;
						simpleMoveComponent = simpleMoveComponent3;
						num = 12;
						continue;
					}
					goto IL_02c5;
				case 7:
					{
						simpleMoveComponent.TargetDirection = tSVector;
						return;
					}
					IL_0251:
					tSVector5 = tSVector4;
					simpleMoveComponent5 = simpleMoveComponent4;
					num = 9;
					continue;
					IL_02c5:
					tSVector = tSVector3;
					simpleMoveComponent = simpleMoveComponent3;
					num = 7;
					continue;
					IL_026c:
					num3 = num2;
					simpleMoveComponent7 = simpleMoveComponent6;
					num = 10;
					continue;
					IL_0289:
					tSVector7 = tSVector6;
					simpleMoveComponent9 = simpleMoveComponent8;
					num = 11;
					continue;
					IL_021e:
					num = 1;
					continue;
					IL_02a7:
					tSVector2 = tSVector8;
					simpleMoveComponent2 = simpleMoveComponent10;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((190865824));
			goto IL_012a;
		}
	}
}
