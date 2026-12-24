namespace VGame.Battle.Function
{
	[FriendOf(typeof(ExecuteComponent))]
	public static class ExecuteComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_ExecuteComponent_AwakeSystem : AwakeSystem<ExecuteComponent>
		{
			protected override void Awake(ExecuteComponent self)
			{
				ExecuteComponentSystem.Awake((ExecuteComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_ExecuteComponent_DestroySystem : DestroySystem<ExecuteComponent>
		{
			protected override void Destroy(ExecuteComponent self)
			{
				ExecuteComponentSystem.Destroy((ExecuteComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_ExecuteComponent_ResetSystem : ResetSystem<ExecuteComponent>
		{
			protected override void Reset(ExecuteComponent self)
			{
				ExecuteComponentSystem.Reset((ExecuteComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this ExecuteComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_007a;
			IL_007a:
			num = 4;
			goto IL_0008;
			IL_0008:
			ExecuteComponent executeComponent4 = default;
			FP fP3 = default;
			object obj = default;
			ExecuteComponent executeComponent = default;
			ExecuteComponent executeComponent8 = default;
			int num3 = default;
			FP fP = default;
			ExecuteComponent executeComponent2 = default;
			while (true)
			{
				ExecuteComponent executeComponent6;
				object obj2;
				ExecuteComponent executeComponent5;
				FP fP4;
				ExecuteComponent executeComponent3;
				FP fP2;
				ExecuteComponent executeComponent7;
				int num2;
				switch (num)
				{
				case 9:
					executeComponent4.ExecuteDamage = fP3;
					executeComponent6 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						executeComponent = executeComponent6;
						num = 8;
						continue;
					}
					goto IL_01a4;
				case 0:
					executeComponent8.Enabled = (byte)num3 != 0;
					executeComponent5 = self;
					fP4 = FP.Zero;
					if (TraceRt.On)
					{
						fP = fP4;
						executeComponent2 = executeComponent5;
						num = 7;
						continue;
					}
					goto IL_0169;
				case 3:
					executeComponent3 = executeComponent4;
					fP2 = __TraceHelpers.W_FP((fP3), (253298398));
					goto IL_0186;
				case 1:
					executeComponent7 = executeComponent8;
					num2 = TraceRt.WI((num3), (454873659));
					goto IL_014e;
				case 4:
					executeComponent7 = self;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						executeComponent8 = executeComponent7;
						num = 1;
						continue;
					}
					goto IL_014e;
				case 8:
					executeComponent6 = executeComponent;
					obj2 = obj;
					TraceRt.WO((obj2), (ExprUtility.Add((1805253867), (-1431577059))));
					goto IL_01a4;
				case 7:
					executeComponent5 = executeComponent2;
					fP4 = __TraceHelpers.W_FP((fP), (368840374));
					goto IL_0169;
				case 6:
					executeComponent2.HpLineRatio = fP;
					executeComponent3 = self;
					fP2 = FP.Zero;
					if (TraceRt.On)
					{
						fP3 = fP2;
						executeComponent4 = executeComponent3;
						num = 3;
						continue;
					}
					goto IL_0186;
				case 5:
					{
						executeComponent.Source = obj;
						return;
					}
					IL_0169:
					fP = fP4;
					executeComponent2 = executeComponent5;
					num = 6;
					continue;
					IL_014e:
					num3 = num2;
					executeComponent8 = executeComponent7;
					num = 0;
					continue;
					IL_0186:
					fP3 = fP2;
					executeComponent4 = executeComponent3;
					num = 9;
					continue;
					IL_01a4:
					obj = obj2;
					executeComponent = executeComponent6;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((24213698));
			goto IL_007a;
		}

		[EntitySystem]
		private static void Destroy(this ExecuteComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0043;
			IL_0043:
			num = 2;
			goto IL_000b;
			IL_000b:
			ExecuteComponent executeComponent = default;
			object obj = default;
			int num3 = default;
			ExecuteComponent executeComponent3 = default;
			while (true)
			{
				ExecuteComponent executeComponent4;
				object obj2;
				ExecuteComponent executeComponent2;
				int num2;
				switch (num)
				{
				case 3:
					executeComponent4 = executeComponent;
					obj2 = obj;
					TraceRt.WO((obj2), (513298539));
					goto IL_00e5;
				case 2:
					executeComponent2 = self;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						executeComponent3 = executeComponent2;
						num = 0;
						continue;
					}
					goto IL_00ca;
				case 4:
					executeComponent3.Enabled = (byte)num3 != 0;
					executeComponent4 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						executeComponent = executeComponent4;
						num = 3;
						continue;
					}
					goto IL_00e5;
				case 0:
					executeComponent2 = executeComponent3;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((193153349), (32503949))));
					goto IL_00ca;
				case 5:
					{
						executeComponent.Source = obj;
						return;
					}
					IL_00e5:
					obj = obj2;
					executeComponent = executeComponent4;
					num = 5;
					continue;
					IL_00ca:
					num3 = num2;
					executeComponent3 = executeComponent2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((331639677));
			goto IL_0043;
		}

		[EntitySystem]
		private static void Reset(this ExecuteComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00a6;
			IL_00a6:
			num = 8;
			goto IL_000b;
			IL_000b:
			ExecuteComponent executeComponent7 = default;
			int num2 = default;
			FP fP2 = default;
			ExecuteComponent executeComponent3 = default;
			ExecuteComponent executeComponent5 = default;
			FP fP4 = default;
			object obj = default;
			ExecuteComponent executeComponent = default;
			while (true)
			{
				ExecuteComponent executeComponent2;
				FP fP;
				ExecuteComponent executeComponent8;
				int num3;
				ExecuteComponent executeComponent6;
				object obj2;
				ExecuteComponent executeComponent4;
				FP fP3;
				switch (num)
				{
				case 4:
					executeComponent7.Enabled = (byte)num2 != 0;
					executeComponent2 = self;
					fP = FP.Zero;
					if (TraceRt.On)
					{
						fP2 = fP;
						executeComponent3 = executeComponent2;
						num = 0;
						continue;
					}
					goto IL_0172;
				case 5:
					executeComponent8 = executeComponent7;
					num3 = TraceRt.WI((num2), (69938097));
					goto IL_0157;
				case 8:
					executeComponent8 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						executeComponent7 = executeComponent8;
						num = 5;
						continue;
					}
					goto IL_0157;
				case 9:
					executeComponent5.ExecuteDamage = fP4;
					executeComponent6 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						executeComponent = executeComponent6;
						num = 3;
						continue;
					}
					goto IL_01ad;
				case 6:
					executeComponent3.HpLineRatio = fP2;
					executeComponent4 = self;
					fP3 = FP.Zero;
					if (TraceRt.On)
					{
						fP4 = fP3;
						executeComponent5 = executeComponent4;
						num = 2;
						continue;
					}
					goto IL_018f;
				case 3:
					executeComponent6 = executeComponent;
					obj2 = obj;
					TraceRt.WO((obj2), (330078990));
					goto IL_01ad;
				case 2:
					executeComponent4 = executeComponent5;
					fP3 = __TraceHelpers.W_FP((fP4), (238263192));
					goto IL_018f;
				case 0:
					executeComponent2 = executeComponent3;
					fP = __TraceHelpers.W_FP((fP2), (52983912));
					goto IL_0172;
				case 1:
					{
						executeComponent.Source = obj;
						return;
					}
					IL_0157:
					num2 = num3;
					executeComponent7 = executeComponent8;
					num = 4;
					continue;
					IL_018f:
					fP4 = fP3;
					executeComponent5 = executeComponent4;
					num = 9;
					continue;
					IL_01ad:
					obj = obj2;
					executeComponent = executeComponent6;
					num = 1;
					continue;
					IL_0172:
					fP2 = fP;
					executeComponent3 = executeComponent2;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((430880726));
			goto IL_00a6;
		}

		public static void SetExecute(Unit attacker, FP hpLineRatio, FP executeDamage, object source = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0171;
			IL_0171:
			num = 2;
			goto IL_000b;
			IL_000b:
			ExecuteComponent executeComponent = default;
			int num2 = default;
			ExecuteComponent executeComponent10 = default;
			ExecuteComponent executeComponent12 = default;
			FP fP3 = default;
			FP fP = default;
			ExecuteComponent executeComponent7 = default;
			ExecuteComponent executeComponent6 = default;
			ExecuteComponent executeComponent3 = default;
			ExecuteComponent executeComponent4 = default;
			object obj = default;
			while (true)
			{
				ExecuteComponent executeComponent2;
				int num3;
				ExecuteComponent executeComponent13;
				ExecuteComponent executeComponent14;
				FP fP4;
				ExecuteComponent executeComponent9;
				ExecuteComponent executeComponent11;
				FP fP2;
				ExecuteComponent executeComponent5;
				ExecuteComponent executeComponent8;
				object obj2;
				switch (num)
				{
				case 11:
					if (((Entity)(attacker)).IsDisposed)
					{
						return;
					}
					num = 5;
					continue;
				case 2:
					if (attacker != null)
					{
						num = 11;
						continue;
					}
					return;
				case 6:
					executeComponent2 = executeComponent;
					num3 = TraceRt.WI((num2), (210568700));
					goto IL_022d;
				case 10:
					executeComponent13 = executeComponent10;
					executeComponent12.HpLineRatio = fP3;
					executeComponent14 = executeComponent13;
					fP4 = executeDamage;
					if (TraceRt.On)
					{
						fP = fP4;
						executeComponent7 = executeComponent14;
						executeComponent6 = executeComponent13;
						num = 3;
						continue;
					}
					goto IL_01eb;
				case 5:
					executeComponent9 = ((Entity)(attacker)).GetOrAddComponent<ExecuteComponent>();
					executeComponent11 = executeComponent9;
					fP2 = hpLineRatio;
					if (TraceRt.On)
					{
						fP3 = fP2;
						executeComponent12 = executeComponent11;
						executeComponent10 = executeComponent9;
						num = 7;
						continue;
					}
					goto IL_01cc;
				case 8:
					executeComponent5 = executeComponent3;
					executeComponent8 = executeComponent4;
					obj2 = obj;
					TraceRt.WO((obj2), (426627509));
					goto IL_020d;
				case 3:
					executeComponent13 = executeComponent6;
					executeComponent14 = executeComponent7;
					fP4 = __TraceHelpers.W_FP((fP), (348993749));
					goto IL_01eb;
				case 7:
					executeComponent9 = executeComponent10;
					executeComponent11 = executeComponent12;
					fP2 = __TraceHelpers.W_FP((fP3), (383983913));
					goto IL_01cc;
				case 4:
					executeComponent5 = executeComponent6;
					executeComponent7.ExecuteDamage = fP;
					executeComponent8 = executeComponent5;
					obj2 = source;
					if (TraceRt.On)
					{
						obj = obj2;
						executeComponent4 = executeComponent8;
						executeComponent3 = executeComponent5;
						num = 8;
						continue;
					}
					goto IL_020d;
				case 9:
					executeComponent2 = executeComponent3;
					executeComponent4.Source = obj;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						executeComponent = executeComponent2;
						num = 6;
						continue;
					}
					goto IL_022d;
				case 1:
					{
						executeComponent.Enabled = (byte)num2 != 0;
						return;
					}
					IL_022d:
					num2 = num3;
					executeComponent = executeComponent2;
					num = 1;
					continue;
					IL_020d:
					obj = obj2;
					executeComponent4 = executeComponent8;
					executeComponent3 = executeComponent5;
					num = 9;
					continue;
					IL_01cc:
					fP3 = fP2;
					executeComponent12 = executeComponent11;
					executeComponent10 = executeComponent9;
					num = 10;
					continue;
					IL_01eb:
					fP = fP4;
					executeComponent7 = executeComponent14;
					executeComponent6 = executeComponent13;
					num = 4;
					continue;
				}
				break;
			}
			int num4 = ExprUtility.Multiply((688658213), (-2089675702));
			long serializedValue = hpLineRatio._serializedValue;
			int num5 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = executeDamage._serializedValue;
			TraceRt.E2((num4), (num5), ((int)(serializedValue2 ^ ExprUtility.ShiftRight((serializedValue2), (32)))));
			goto IL_0171;
		}

		public static bool ClearExecute(Unit attacker, object source = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0111;
			IL_0111:
			num = 6;
			goto IL_000b;
			IL_000b:
			ExecuteComponent executeComponent2 = default;
			int num2 = default;
			ExecuteComponent executeComponent = default;
			object obj = default;
			ExecuteComponent executeComponent4 = default;
			while (true)
			{
				ExecuteComponent executeComponent5;
				int num3;
				ExecuteComponent executeComponent3;
				object obj2;
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 7:
					executeComponent5 = executeComponent2;
					num3 = TraceRt.WI((num2), (201805720));
					goto IL_01ca;
				case 11:
					executeComponent3 = executeComponent;
					obj2 = obj;
					TraceRt.WO((obj2), (495414483));
					goto IL_01e6;
				case 12:
					executeComponent5 = executeComponent4;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						executeComponent2 = executeComponent5;
						num = 7;
						continue;
					}
					goto IL_01ca;
				case 3:
					executeComponent4 = ((Entity)(attacker)).GetComponent<ExecuteComponent>();
					if (executeComponent4 != null)
					{
						num = 4;
						continue;
					}
					goto IL_004e;
				case 13:
					return (byte)(0) != 0;
				case 8:
					if (!((Entity)(attacker)).IsDisposed)
					{
						num = 3;
						continue;
					}
					goto IL_00a2;
				case 6:
					if (attacker != null)
					{
						num = 8;
						continue;
					}
					goto IL_00a2;
				case 1:
					if (executeComponent4.Source != source)
					{
						num = 10;
						continue;
					}
					goto IL_0127;
				case 4:
					if (executeComponent4.Enabled)
					{
						if (source != null)
						{
							num = 1;
							continue;
						}
						goto IL_0127;
					}
					goto IL_004e;
				case 5:
					executeComponent2.Enabled = (byte)num2 != 0;
					executeComponent3 = executeComponent4;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						executeComponent = executeComponent3;
						num = 11;
						continue;
					}
					goto IL_01e6;
				case 2:
					{
						executeComponent.Source = obj;
						return (byte)(1) != 0;
					}
					IL_01e6:
					obj = obj2;
					executeComponent = executeComponent3;
					num = 2;
					continue;
					IL_0127:
					num = 12;
					continue;
					IL_00a2:
					num = 13;
					continue;
					IL_01ca:
					num2 = num3;
					executeComponent2 = executeComponent5;
					num = 5;
					continue;
					IL_004e:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((552599075), (-1064308589))));
			goto IL_0111;
		}

		public static bool TryGetExecuteDamage(Unit attacker, TeamEntity enemyTeam, out FP executeHp)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000c;
			}
			goto IL_00f8;
			IL_00f8:
			num = 8;
			goto IL_000c;
			IL_000c:
			FP fP = default;
			FP fP2 = default;
			ExecuteComponent executeComponent = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((fP) / (fP2)) > (executeComponent.HpLineRatio) ? 12 : 4);
					continue;
				case 15:
					executeComponent = ((Entity)(attacker)).GetComponent<ExecuteComponent>();
					if (executeComponent != null)
					{
						num = 5;
						continue;
					}
					goto IL_0255;
				case 5:
					if (!executeComponent.Enabled)
					{
						goto IL_0255;
					}
					num = 7;
					continue;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 8:
					executeHp = FP.Zero;
					if (attacker != null)
					{
						num = 14;
						continue;
					}
					goto IL_0081;
				case 12:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					fP2 = ((NumericComponent)(numericComponent)).GetPart((ENumericId)(1), (ENumericPart)(7));
					num = ((fP2) <= (FP.Zero) ? 0 : 3);
					continue;
				case 9:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 7:
					numericComponent = ((Entity)(enemyTeam)).GetComponent<NumericComponent>();
					num = ((numericComponent == null) ? 6 : 10);
					continue;
				case 14:
					if (!((Entity)(attacker)).IsDisposed && enemyTeam != null)
					{
						num = 15;
						continue;
					}
					goto IL_0081;
				case 3:
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(1));
					num = ((fP) <= (FP.Zero) ? 9 : 1);
					continue;
				case 4:
					{
						executeHp = executeComponent.ExecuteDamage;
						return (byte)(1) != 0;
					}
					IL_0081:
					num = 2;
					continue;
					IL_0255:
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E0((444543540));
			goto IL_00f8;
		}
	}
}
