namespace VGame.Battle.Function.Timer
{
	[FriendOf(typeof(TimeScaleComponent))]
	public static class TimeScaleComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_Timer_TimeScaleComponent_DestroySystem : DestroySystem<TimeScaleComponent>
		{
			protected override void Destroy(TimeScaleComponent self)
			{
				TimeScaleComponentSystem.Destroy((TimeScaleComponent)(self));
			}
		}

		[EntitySystem]
		private static void Destroy(this TimeScaleComponent self)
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
			while (true)
			{
				switch (num)
				{
				case 2:
					((TimeScaleComponent)(self)).RemoveCurrentTask();
					return;
				case 1:
					if (self.CurrentTask.Enable)
					{
						goto IL_0063;
					}
					return;
				}
				break;
				IL_0063:
				num = 2;
			}
			TraceRt.E0((462612299));
			goto IL_003a;
		}

		public static void EnterFrame(this TimeScaleComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0084;
			IL_0084:
			num = 4;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					TimeScaleComponentSystem.ApplyLogicTimeScale((TimeScaleComponent)(self), (self.CurrentTask.TimeScaleList[self.CurrentTask.CurrentFrame]));
					self.CurrentTask.CurrentFrame += ExprUtility.Xor((-2097817526), (-2097817525));
					return;
				case 3:
					((TimeScaleComponent)(self)).RemoveCurrentTask();
					return;
				case 0:
					num = ((self.CurrentTask.CurrentFrame >= self.CurrentTask.TimeScaleList.Count) ? 3 : 2);
					continue;
				case 4:
					if (self.CurrentTask.Enable)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((227560084));
			goto IL_0084;
		}

		public static void AddTask(this TimeScaleComponent self, List<FP> timeScaleList, int priority)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00df;
			IL_00df:
			num = 1;
			goto IL_000b;
			IL_000b:
			TimeScaleComponent.Task task = default;
			TimeScaleComponent timeScaleComponent = default;
			while (true)
			{
				TimeScaleComponent timeScaleComponent2;
				TimeScaleComponent.Task task2;
				switch (num)
				{
				case 0:
					timeScaleComponent2 = self;
					task2 = new TimeScaleComponent.Task
					{
						Enable = ((byte)(1) != 0),
						TimeScaleList = timeScaleList,
						OriginTimeScale = (1),
						CurrentFrame = 0,
						Priority = priority
					};
					if (TraceRt.On)
					{
						task = task2;
						timeScaleComponent = timeScaleComponent2;
						num = 8;
						continue;
					}
					goto IL_0199;
				case 2:
					if (self.CurrentTask.Enable)
					{
						num = 4;
						continue;
					}
					goto IL_0149;
				case 4:
					Log.LogInfo((string)("旧逻辑TimeScale被覆盖"));
					((TimeScaleComponent)(self)).RemoveCurrentTask();
					goto IL_0149;
				case 7:
					if (self.CurrentTask.Priority > priority)
					{
						return;
					}
					goto IL_003a;
				case 8:
					timeScaleComponent2 = timeScaleComponent;
					task2 = task;
					TraceRt.WS((21872272));
					goto IL_0199;
				case 3:
					if (timeScaleList.Count != 0)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					if (self.CurrentTask.Enable)
					{
						num = 7;
						continue;
					}
					goto IL_003a;
				case 5:
					{
						timeScaleComponent.CurrentTask = task;
						return;
					}
					IL_0199:
					task = task2;
					timeScaleComponent = timeScaleComponent2;
					num = 5;
					continue;
					IL_0149:
					num = 0;
					continue;
					IL_003a:
					if (timeScaleList != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E1((147730725), (priority));
			goto IL_00df;
		}

		public static void RemoveTaskIfCurrent(this TimeScaleComponent self, List<FP> data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (self.CurrentTask.Enable)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (self.CurrentTask.TimeScaleList == data)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((TimeScaleComponent)(self)).RemoveCurrentTask();
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((62744652), (57333479))));
			goto IL_0076;
		}

		public static void ResetForBattleStart(this TimeScaleComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_006f;
			IL_006f:
			num = 4;
			goto IL_000b;
			IL_000b:
			FP fP = default;
			BattleExecutionContext battleExecutionContext3 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			while (true)
			{
				FP fP2;
				BattleExecutionContext battleExecutionContext;
				switch (num)
				{
				case 5:
					fP2 = __TraceHelpers.W_FP((fP), (535559151));
					goto IL_0112;
				case 7:
					((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(battleExecutionContext3)).Clock)).Logic)).ResetBattleTimeScale();
					return;
				case 1:
					battleExecutionContext = BattleExecutionContext.Current;
					goto IL_00fa;
				case 3:
					fP2 = FP.One;
					if (TraceRt.On)
					{
						fP = fP2;
						num = 5;
						continue;
					}
					goto IL_0112;
				case 6:
					battleExecutionContext3 = battleExecutionContext2;
					num = ((battleExecutionContext3 != null) ? 7 : 3);
					continue;
				case 4:
					self.CurrentTask = default;
					battleExecutionContext = ((Entity)(self)).BattleContext();
					if (battleExecutionContext == null)
					{
						battleExecutionContext2 = battleExecutionContext;
						num = 1;
						continue;
					}
					goto IL_00fa;
				case 0:
					{
						EngineTime.logicTimeScale = fP;
						return;
					}
					IL_00fa:
					battleExecutionContext2 = battleExecutionContext;
					num = 6;
					continue;
					IL_0112:
					fP = fP2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((164639633));
			goto IL_006f;
		}

		public static void RemoveCurrentTask(this TimeScaleComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (self.CurrentTask.Enable)
					{
						goto IL_0047;
					}
					return;
				case 2:
					TimeScaleComponentSystem.ApplyLogicTimeScale((TimeScaleComponent)(self), (self.CurrentTask.OriginTimeScale));
					self.CurrentTask.Enable = (byte)(0) != 0;
					return;
				}
				break;
				IL_0047:
				num = 2;
			}
			TraceRt.E0((142099577));
			goto IL_003f;
		}

		private unsafe static void ApplyLogicTimeScale(this TimeScaleComponent self, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00e7;
			IL_00e7:
			num = 1;
			goto IL_000b;
			IL_000b:
			BattleExecutionContext battleExecutionContext3 = default;
			BattleExecutionContext battleExecutionContext2 = default;
			FP fP = default;
			while (true)
			{
				FP fP2;
				BattleExecutionContext battleExecutionContext;
				switch (num)
				{
				case 2:
					battleExecutionContext3 = battleExecutionContext2;
					num = ((battleExecutionContext3 != null) ? 0 : 7);
					continue;
				case 7:
					fP2 = value;
					if (TraceRt.On)
					{
						fP = fP2;
						num = 4;
						continue;
					}
					goto IL_013a;
				case 0:
					((BattleClock)(((BattleExecutionContext)(battleExecutionContext3)).Clock)).SetLogicTimeScale((((FP*)((nint)(&value)))->RawValue));
					return;
				case 1:
					battleExecutionContext = ((Entity)(self)).BattleContext();
					if (battleExecutionContext == null)
					{
						battleExecutionContext2 = battleExecutionContext;
						num = 5;
						continue;
					}
					goto IL_0122;
				case 4:
					fP2 = __TraceHelpers.W_FP((fP), (410878179));
					goto IL_013a;
				case 5:
					battleExecutionContext = BattleExecutionContext.Current;
					goto IL_0122;
				case 3:
					{
						EngineTime.logicTimeScale = fP;
						return;
					}
					IL_013a:
					fP = fP2;
					num = 3;
					continue;
					IL_0122:
					battleExecutionContext2 = battleExecutionContext;
					num = 2;
					continue;
				}
				break;
			}
			int num2 = 221706459;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_00e7;
		}

		[LogTrackIgnore]
		public static bool IsInTimeScale(this TimeScaleComponent self)
		{
			return self.CurrentTask.Enable;
		}
	}
}
