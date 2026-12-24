namespace VGame.Battle.Function
{
	[FriendOf(typeof(MotionAccumulateComponent))]
	public static class MotionAccumulateComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_MotionAccumulateComponent_AwakeSystem : AwakeSystem<MotionAccumulateComponent>
		{
			protected override void Awake(MotionAccumulateComponent self)
			{
				MotionAccumulateComponentSystem.Awake((MotionAccumulateComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_MotionAccumulateComponent_ResetSystem : ResetSystem<MotionAccumulateComponent>
		{
			protected override void Reset(MotionAccumulateComponent self)
			{
				MotionAccumulateComponentSystem.Reset((MotionAccumulateComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this MotionAccumulateComponent self)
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
				MotionAccumulateComponentSystem.Reset((MotionAccumulateComponent)(self));
				return;
			}
			TraceRt.E0((18272136));
			goto IL_0029;
		}

		[EntitySystem]
		private static void Reset(this MotionAccumulateComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<MotionCommand> list = default;
			while (true)
			{
				List<MotionCommand> list2;
				switch (num)
				{
				case 2:
					list2 = self.Commands;
					if (TraceRt.On)
					{
						list = list2;
						num = 3;
						continue;
					}
					goto IL_0075;
				case 3:
					list2 = list;
					TraceRt.WS((182518506));
					goto IL_0075;
				case 0:
					{
						list.Clear();
						((MotionAccumulateComponent)(self)).RootMotionHasY = (((byte)(0))) != 0;
						((MotionAccumulateComponent)(self)).CurrentRootMotion = (CLIP_RootMotion)(null);
						((MotionAccumulateComponent)(self)).CancelPositionTransition();
						return;
					}
					IL_0075:
					list = list2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((334995868));
			goto IL_0041;
		}

		public static void StartPositionTransition(this MotionAccumulateComponent self, TSVector target, int frames)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_003e;
			IL_003e:
			num = 6;
			goto IL_000b;
			IL_000b:
			MotionAccumulateComponent motionAccumulateComponent8 = default;
			int num5 = default;
			int num2 = default;
			MotionAccumulateComponent motionAccumulateComponent = default;
			TSVector tSVector2 = default;
			MotionAccumulateComponent motionAccumulateComponent4 = default;
			TSVector tSVector4 = default;
			MotionAccumulateComponent motionAccumulateComponent6 = default;
			while (true)
			{
				MotionAccumulateComponent motionAccumulateComponent2;
				int num3;
				MotionAccumulateComponent motionAccumulateComponent3;
				TSVector tSVector;
				MotionAccumulateComponent motionAccumulateComponent5;
				TSVector tSVector3;
				MotionAccumulateComponent motionAccumulateComponent7;
				int num4;
				switch (num)
				{
				case 1:
					motionAccumulateComponent8.PositionTransitionFrames = num5;
					motionAccumulateComponent2 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						motionAccumulateComponent = motionAccumulateComponent2;
						num = 5;
						continue;
					}
					goto IL_01aa;
				case 6:
					motionAccumulateComponent3 = self;
					tSVector = ((Unit)(((Entity)(self)).GetParent<Unit>())).Position;
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						motionAccumulateComponent4 = motionAccumulateComponent3;
						num = 7;
						continue;
					}
					goto IL_0154;
				case 9:
					motionAccumulateComponent4.PositionTransitionStart = tSVector2;
					motionAccumulateComponent5 = self;
					tSVector3 = target;
					if (TraceRt.On)
					{
						tSVector4 = tSVector3;
						motionAccumulateComponent6 = motionAccumulateComponent5;
						num = 8;
						continue;
					}
					goto IL_016f;
				case 3:
					motionAccumulateComponent6.PositionTransitionTarget = tSVector4;
					motionAccumulateComponent7 = self;
					num4 = frames;
					if (TraceRt.On)
					{
						num5 = num4;
						motionAccumulateComponent8 = motionAccumulateComponent7;
						num = 0;
						continue;
					}
					goto IL_018c;
				case 0:
					motionAccumulateComponent7 = motionAccumulateComponent8;
					num4 = TraceRt.WI((num5), (219166700));
					goto IL_018c;
				case 8:
					motionAccumulateComponent5 = motionAccumulateComponent6;
					tSVector3 = __TraceHelpers.W_TSVector((tSVector4), (427955914));
					goto IL_016f;
				case 7:
					motionAccumulateComponent3 = motionAccumulateComponent4;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (317477570));
					goto IL_0154;
				case 5:
					motionAccumulateComponent2 = motionAccumulateComponent;
					num3 = TraceRt.WI((num2), (512410822));
					goto IL_01aa;
				case 4:
					{
						motionAccumulateComponent.PositionTransitionElapsed = num2;
						return;
					}
					IL_0154:
					tSVector2 = tSVector;
					motionAccumulateComponent4 = motionAccumulateComponent3;
					num = 9;
					continue;
					IL_018c:
					num5 = num4;
					motionAccumulateComponent8 = motionAccumulateComponent7;
					num = 1;
					continue;
					IL_016f:
					tSVector4 = tSVector3;
					motionAccumulateComponent6 = motionAccumulateComponent5;
					num = 3;
					continue;
					IL_01aa:
					num2 = num3;
					motionAccumulateComponent = motionAccumulateComponent2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((101808731), (frames));
			goto IL_003e;
		}

		public static void CancelPositionTransition(this MotionAccumulateComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			MotionAccumulateComponent motionAccumulateComponent = default;
			int num2 = default;
			while (true)
			{
				MotionAccumulateComponent motionAccumulateComponent2;
				int num3;
				switch (num)
				{
				case 2:
					motionAccumulateComponent2 = motionAccumulateComponent;
					num3 = TraceRt.WI((num2), (236988761));
					goto IL_0083;
				case 3:
					motionAccumulateComponent2 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						motionAccumulateComponent = motionAccumulateComponent2;
						num = 2;
						continue;
					}
					goto IL_0083;
				case 1:
					{
						motionAccumulateComponent.PositionTransitionFrames = num2;
						return;
					}
					IL_0083:
					num2 = num3;
					motionAccumulateComponent = motionAccumulateComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((141040717));
			goto IL_0020;
		}

		public static void Submit(this MotionAccumulateComponent self, MotionCommand cmd)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			MotionCommand motionCommand = default;
			List<MotionCommand> list = default;
			while (true)
			{
				List<MotionCommand> list2;
				MotionCommand motionCommand2;
				switch (num)
				{
				case 1:
					list2 = self.Commands;
					motionCommand2 = cmd;
					if (TraceRt.On)
					{
						motionCommand = motionCommand2;
						list = list2;
						num = 2;
						continue;
					}
					goto IL_007e;
				case 2:
					list2 = list;
					motionCommand2 = motionCommand;
					TraceRt.WS((504066823));
					goto IL_007e;
				case 3:
					{
						list.Add(motionCommand);
						return;
					}
					IL_007e:
					motionCommand = motionCommand2;
					list = list2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((269655229));
			goto IL_0020;
		}

		public static void EnterFrame(this MotionAccumulateComponent self, FP fixedDeltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00a9;
			IL_00a9:
			num = 2;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			List<MotionCommand> list = default;
			while (true)
			{
				List<MotionCommand> list2;
				switch (num)
				{
				case 2:
					unit = ((Entity)(self)).GetParent<Unit>();
					num = ((unit == null) ? 3 : 5);
					continue;
				case 1:
					list2 = list;
					TraceRt.WS((463478848));
					goto IL_00eb;
				case 5:
					MotionAccumulateComponentSystem.SubmitPositionTransition((MotionAccumulateComponent)(self));
					MotionAccumulateComponentSystem.Resolve((MotionAccumulateComponent)(self), (Unit)(unit));
					list2 = self.Commands;
					if (TraceRt.On)
					{
						list = list2;
						num = 1;
						continue;
					}
					goto IL_00eb;
				case 3:
					MotionAccumulateComponentSystem.Reset((MotionAccumulateComponent)(self));
					return;
				case 4:
					{
						list.Clear();
						return;
					}
					IL_00eb:
					list = list2;
					num = 4;
					continue;
				}
				break;
			}
			int num2 = 133956219;
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_00a9;
		}

		private static void SubmitPositionTransition(this MotionAccumulateComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_00fa;
			IL_00fa:
			num = 8;
			goto IL_000c;
			IL_000c:
			MotionAccumulateComponent motionAccumulateComponent2 = default;
			ref MotionCommand reference = default;
			int num3 = default;
			int positionTransitionFrames = default;
			int num4 = default;
			int num2 = default;
			MotionAccumulateComponent motionAccumulateComponent = default;
			MotionAccumulateComponent motionAccumulateComponent4 = default;
			ref MotionCommand reference2 = default;
			TSVector vector = default;
			MotionCommand motionCommand = default;
			bool flag = default;
			while (true)
			{
				MotionAccumulateComponent motionAccumulateComponent5;
				ref MotionCommand reference3;
				TSVector tSVector;
				MotionAccumulateComponent motionAccumulateComponent6;
				int num5;
				switch (num)
				{
				case 7:
					((MotionAccumulateComponent)(self)).CancelPositionTransition();
					return;
				case 6:
					motionAccumulateComponent5 = motionAccumulateComponent2;
					reference3 = ref reference;
					tSVector = TSVector.Lerp((self.PositionTransitionStart), (self.PositionTransitionTarget), (((num3)) / ((positionTransitionFrames))));
					goto IL_01f4;
				case 8:
					positionTransitionFrames = self.PositionTransitionFrames;
					if (positionTransitionFrames <= 0)
					{
						return;
					}
					num = 5;
					continue;
				case 5:
					motionAccumulateComponent6 = self;
					num4 = motionAccumulateComponent6.PositionTransitionElapsed + (1);
					num5 = num4;
					if (TraceRt.On)
					{
						num2 = num5;
						motionAccumulateComponent = motionAccumulateComponent6;
						num = 1;
						continue;
					}
					goto IL_01c4;
				case 2:
					motionAccumulateComponent5 = motionAccumulateComponent2;
					reference3 = ref reference;
					tSVector = self.PositionTransitionTarget;
					goto IL_01f4;
				case 1:
					motionAccumulateComponent6 = motionAccumulateComponent;
					num5 = TraceRt.WI((num2), (70796752));
					goto IL_01c4;
				case 4:
				{
					MotionAccumulateComponent motionAccumulateComponent3 = motionAccumulateComponent4;
					reference2.Vector = vector;
					((MotionAccumulateComponent)(motionAccumulateComponent3)).Submit((motionCommand));
					if (flag)
					{
						num = 7;
						continue;
					}
					return;
				}
				case 3:
					{
						motionAccumulateComponent.PositionTransitionElapsed = num2;
						num3 = num4;
						flag = num3 == positionTransitionFrames;
						motionCommand = new MotionCommand
						{
							Channel = (EMotionChannel)(1),
							Op = (EMotionOp)(1),
							Priority = 200
						};
						if (!flag)
						{
							reference = ref motionCommand;
							motionAccumulateComponent2 = self;
							num = 6;
						}
						else
						{
							reference = ref motionCommand;
							motionAccumulateComponent2 = self;
							num = 2;
						}
						continue;
					}
					IL_01f4:
					vector = tSVector;
					reference2 = ref reference3;
					motionAccumulateComponent4 = motionAccumulateComponent5;
					num = 4;
					continue;
					IL_01c4:
					num2 = num5;
					motionAccumulateComponent = motionAccumulateComponent6;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((324288567));
			goto IL_00fa;
		}

		private unsafe static void Resolve(this MotionAccumulateComponent self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0098;
			IL_0098:
			num = 1;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			int num2 = default;
			MotionCommand motionCommand = default;
			TSVector tSVector2 = default;
			List<MotionCommand> commands = default;
			int num5 = default;
			EMotionChannel channel = default;
			bool flag5 = default;
			TSQuaternion tSQuaternion = default;
			TSQuaternion tSQuaternion3 = default;
			bool flag2 = default;
			TSVector tSVector = default;
			bool flag3 = default;
			bool flag4 = default;
			TSVector tSVector3 = default;
			TSVector tSVector4 = default;
			MotionAccumulateComponent motionAccumulateComponent3 = default;
			MotionAccumulateComponent motionAccumulateComponent = default;
			int num3 = default;
			while (true)
			{
				MotionAccumulateComponent motionAccumulateComponent2;
				int num4;
				TSQuaternion tSQuaternion2;
				switch (num)
				{
				case 24:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num2 = motionCommand.Priority;
					tSVector2 = motionCommand.Vector;
					goto IL_0324;
				case 6:
					motionCommand = commands[num5];
					channel = motionCommand.Channel;
					num = (((int)channel == (1)) ? 5 : 21);
					continue;
				case 27:
					flag5 = (byte)(1) != 0;
					goto IL_0324;
				case 25:
					tSQuaternion = tSQuaternion3;
					flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0324;
				case 15:
					tSVector = TSVector.zero;
					if (flag3)
					{
						num = 23;
						continue;
					}
					if (flag4)
					{
						num = 26;
						continue;
					}
					goto IL_0535;
				case 3:
					tSVector = (tSVector) + (tSVector3);
					goto IL_0535;
				case 19:
					num = ((num5 < commands.Count) ? 6 : 10);
					continue;
				case 26:
					tSVector = (tSVector) + (tSVector3);
					goto IL_0535;
				case 22:
					((Unit)(unit)).Position = ((((Unit)(unit)).Position) + (tSVector));
					return;
				case 23:
					tSVector = (tSVector) + (tSVector4);
					if (flag4 & flag5)
					{
						num = 3;
						continue;
					}
					goto IL_0535;
				case 11:
					((Unit)(unit)).Position = (tSVector2);
					return;
				case 2:
					motionAccumulateComponent2 = motionAccumulateComponent3;
					num4 = 0;
					goto IL_058c;
				case 5:
					if ((int)motionCommand.Op != (1))
					{
						num = 8;
						continue;
					}
					if (flag)
					{
						num = 20;
						continue;
					}
					goto IL_04d6;
				case 20:
					if (motionCommand.Priority < num2)
					{
						goto IL_0324;
					}
					goto IL_04d6;
				case 10:
					if (flag4)
					{
						motionAccumulateComponent3 = self;
						num = 12;
					}
					else
					{
						motionAccumulateComponent3 = self;
						num = 2;
					}
					continue;
				case 14:
					tSQuaternion2 = (tSQuaternion) * (motionCommand.Quat);
					goto IL_0562;
				case 21:
					if ((int)channel == 2)
					{
						num = 18;
						continue;
					}
					goto IL_0324;
				case 17:
					num5 += 1;
					goto IL_022d;
				case 13:
					tSVector4 = (tSVector4) + (motionCommand.Vector);
					flag3 = (byte)(1) != 0;
					goto IL_0324;
				case 16:
					tSVector3 = (tSVector3) + (motionCommand.Vector);
					flag4 = (byte)(1) != 0;
					if (((uint)motionCommand.GroupMask & (uint)ExprUtility.Xor((-2097817526), (-2097817525))) != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0324;
				case 18:
					if (motionCommand.Op == EMotionOp.Delta)
					{
						num = ((!flag2) ? 28 : 14);
						continue;
					}
					goto IL_0324;
				case 8:
					num = (((int)motionCommand.Type == 2) ? 13 : 16);
					continue;
				case 1:
					commands = self.Commands;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					tSQuaternion = TSQuaternion.identity;
					flag = (byte)(0) != 0;
					num2 = -2147483648;
					tSVector2 = TSVector.zero;
					flag3 = (byte)(0) != 0;
					tSVector4 = TSVector.zero;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					tSVector3 = TSVector.zero;
					flag5 = (byte)(0) != 0;
					num5 = 0;
					goto IL_022d;
				case 12:
					motionAccumulateComponent2 = motionAccumulateComponent3;
					num4 = ((tSVector3.y) != (FP.Zero) ? 1 : 0);
					goto IL_058c;
				case 28:
					tSQuaternion2 = motionCommand.Quat;
					goto IL_0562;
				case 9:
					((Unit)(unit)).Rotation = ((((Unit)(unit)).Rotation) * (tSQuaternion));
					goto IL_034b;
				case 7:
					((MotionAccumulateComponent)(motionAccumulateComponent)).RootMotionHasY = (((byte)num3)) != 0;
					if (flag2)
					{
						num = 9;
						continue;
					}
					goto IL_034b;
				case 0:
					{
						if ((((TSVector*)((nint)(&tSVector)))->sqrMagnitude) > (FP.Zero))
						{
							num = 22;
							continue;
						}
						return;
					}
					IL_034b:
					num = ((!flag) ? 15 : 11);
					continue;
					IL_058c:
					num3 = num4;
					motionAccumulateComponent = motionAccumulateComponent2;
					num = 7;
					continue;
					IL_0535:
					num = 0;
					continue;
					IL_022d:
					num = 19;
					continue;
					IL_0562:
					tSQuaternion3 = tSQuaternion2;
					num = 25;
					continue;
					IL_0324:
					num = 17;
					continue;
					IL_04d6:
					num = 24;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1224264717), (-1583310269))));
			goto IL_0098;
		}
	}
}
