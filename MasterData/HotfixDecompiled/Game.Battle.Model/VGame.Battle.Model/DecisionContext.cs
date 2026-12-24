namespace VGame.Battle.Model
{
	public class DecisionContext
	{
		public EBattleState battleState;

		public EDecisionReason reason;

		public EDecisionSubState decisionSubState;

		public bool GetHalfEnd;

		public void Reset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_012a;
			IL_012a:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num6 = default;
			DecisionContext decisionContext5 = default;
			DecisionContext decisionContext7 = default;
			int num8 = default;
			int num5 = default;
			DecisionContext decisionContext4 = default;
			int num2 = default;
			DecisionContext decisionContext = default;
			while (true)
			{
				DecisionContext decisionContext8;
				int num9;
				DecisionContext decisionContext3;
				int num4;
				DecisionContext decisionContext2;
				int num3;
				DecisionContext decisionContext6;
				int num7;
				switch (num)
				{
				case 0:
					decisionContext8 = this;
					num9 = 0;
					if (TraceRt.On)
					{
						num6 = num9;
						decisionContext5 = decisionContext8;
						num = 4;
						continue;
					}
					goto IL_0172;
				case 4:
					decisionContext8 = decisionContext5;
					num9 = TraceRt.WI((num6), (464186977));
					goto IL_0172;
				case 2:
					decisionContext7.reason = (EDecisionReason)num8;
					decisionContext3 = this;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num5 = num4;
						decisionContext4 = decisionContext3;
						num = 7;
						continue;
					}
					goto IL_01aa;
				case 9:
					decisionContext4.decisionSubState = (EDecisionSubState)num5;
					decisionContext2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						decisionContext = decisionContext2;
						num = 6;
						continue;
					}
					goto IL_01c8;
				case 1:
					decisionContext6 = decisionContext7;
					num7 = TraceRt.WI((num8), (448898812));
					goto IL_018d;
				case 8:
					decisionContext5.battleState = (EBattleState)num6;
					decisionContext6 = this;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num8 = num7;
						decisionContext7 = decisionContext6;
						num = 1;
						continue;
					}
					goto IL_018d;
				case 7:
					decisionContext3 = decisionContext4;
					num4 = TraceRt.WI((num5), (65593236));
					goto IL_01aa;
				case 6:
					decisionContext2 = decisionContext;
					num3 = TraceRt.WI((num2), (440672424));
					goto IL_01c8;
				case 3:
					{
						decisionContext.GetHalfEnd = (byte)num2 != 0;
						return;
					}
					IL_018d:
					num8 = num7;
					decisionContext7 = decisionContext6;
					num = 2;
					continue;
					IL_01c8:
					num2 = num3;
					decisionContext = decisionContext2;
					num = 3;
					continue;
					IL_0172:
					num6 = num9;
					decisionContext5 = decisionContext8;
					num = 8;
					continue;
					IL_01aa:
					num5 = num4;
					decisionContext4 = decisionContext3;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((292834832));
			goto IL_012a;
		}

		public void EnterDecisionPhase(EDecisionReason reason)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_008b;
			IL_008b:
			num = 7;
			goto IL_000b;
			IL_000b:
			DecisionContext decisionContext8 = default;
			int num8 = default;
			int num2 = default;
			DecisionContext decisionContext = default;
			DecisionContext decisionContext5 = default;
			DecisionContext decisionContext3 = default;
			int num4 = default;
			DecisionContext decisionContext7 = default;
			int num7 = default;
			while (true)
			{
				DecisionContext decisionContext9;
				int num9;
				DecisionContext decisionContext4;
				int num5;
				DecisionContext decisionContext2;
				int num3;
				DecisionContext decisionContext6;
				int num6;
				switch (num)
				{
				case 2:
					decisionContext9 = decisionContext8;
					num9 = num8;
					if (TraceRt.On)
					{
						num2 = num9;
						decisionContext = decisionContext9;
						num = 9;
						continue;
					}
					goto IL_019e;
				case 6:
					decisionContext4 = decisionContext5;
					num5 = 2;
					goto IL_0180;
				case 5:
					decisionContext2 = decisionContext3;
					num3 = TraceRt.WI((num4), (63073748));
					goto IL_013d;
				case 1:
					decisionContext7.reason = (EDecisionReason)num7;
					if (reason != EDecisionReason.RoundEnd)
					{
						decisionContext5 = this;
						num = 6;
					}
					else
					{
						decisionContext5 = this;
						num = 3;
					}
					continue;
				case 9:
					decisionContext9 = decisionContext;
					num9 = TraceRt.WI((num2), (39651020));
					goto IL_019e;
				case 0:
					decisionContext6 = decisionContext7;
					num6 = TraceRt.WI((num7), (313361716));
					goto IL_0158;
				case 3:
					decisionContext4 = decisionContext5;
					num5 = 1;
					goto IL_0180;
				case 10:
					decisionContext3.battleState = (EBattleState)num4;
					decisionContext6 = this;
					num6 = (int)reason;
					if (TraceRt.On)
					{
						num7 = num6;
						decisionContext7 = decisionContext6;
						num = 0;
						continue;
					}
					goto IL_0158;
				case 7:
					decisionContext2 = this;
					num3 = 1;
					if (TraceRt.On)
					{
						num4 = num3;
						decisionContext3 = decisionContext2;
						num = 5;
						continue;
					}
					goto IL_013d;
				case 8:
					{
						decisionContext.decisionSubState = (EDecisionSubState)num2;
						return;
					}
					IL_0180:
					num8 = num5;
					decisionContext8 = decisionContext4;
					num = 2;
					continue;
					IL_0158:
					num7 = num6;
					decisionContext7 = decisionContext6;
					num = 1;
					continue;
					IL_019e:
					num2 = num9;
					decisionContext = decisionContext9;
					num = 8;
					continue;
					IL_013d:
					num4 = num3;
					decisionContext3 = decisionContext2;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((22361520));
			goto IL_008b;
		}

		public void ExitDecisionPhase()
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_0048;
			IL_0048:
			num = 6;
			goto IL_000b;
			IL_000b:
			DecisionContext decisionContext2 = default;
			int num3 = default;
			DecisionContext decisionContext = default;
			int num2 = default;
			while (true)
			{
				DecisionContext decisionContext4;
				int num5;
				DecisionContext decisionContext3;
				int num4;
				switch (num)
				{
				case 2:
					decisionContext4 = decisionContext2;
					num5 = TraceRt.WI((num3), (ExprUtility.Multiply((-482211105), (-115670844))));
					goto IL_012a;
				case 1:
					decisionContext4 = this;
					num5 = 0;
					if (TraceRt.On)
					{
						num3 = num5;
						decisionContext2 = decisionContext4;
						num = 2;
						continue;
					}
					goto IL_012a;
				case 5:
					decisionContext3 = decisionContext;
					num4 = TraceRt.WI((num2), (261169236));
					goto IL_0145;
				case 3:
					((DecisionContext)(this)).EnterWaitStartPhase();
					goto IL_00fc;
				case 6:
					num = ((!GetHalfEnd) ? 3 : 7);
					continue;
				case 7:
					((DecisionContext)(this)).EnterFightingPhase();
					goto IL_00fc;
				case 0:
					decisionContext2.reason = (EDecisionReason)num3;
					decisionContext3 = this;
					num4 = 0;
					if (TraceRt.On)
					{
						num2 = num4;
						decisionContext = decisionContext3;
						num = 5;
						continue;
					}
					goto IL_0145;
				case 4:
					{
						decisionContext.decisionSubState = (EDecisionSubState)num2;
						return;
					}
					IL_012a:
					num3 = num5;
					decisionContext2 = decisionContext4;
					num = 0;
					continue;
					IL_00fc:
					num = 1;
					continue;
					IL_0145:
					num2 = num4;
					decisionContext = decisionContext3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((271867646));
			goto IL_0048;
		}

		public void EnterFightingPhase()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00a8;
			IL_00a8:
			num = 4;
			goto IL_0008;
			IL_0008:
			int num4 = default;
			DecisionContext decisionContext3 = default;
			DecisionContext decisionContext = default;
			int num2 = default;
			while (true)
			{
				DecisionContext decisionContext2;
				int num3;
				DecisionContext decisionContext4;
				int num5;
				switch (num)
				{
				case 4:
					decisionContext2 = this;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num4 = num3;
						decisionContext3 = decisionContext2;
						num = 0;
						continue;
					}
					goto IL_00d9;
				case 1:
					decisionContext4 = decisionContext;
					num5 = TraceRt.WI((num2), (48607226));
					goto IL_00f4;
				case 2:
					decisionContext3.battleState = (EBattleState)num4;
					decisionContext4 = this;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num5;
						decisionContext = decisionContext4;
						num = 1;
						continue;
					}
					goto IL_00f4;
				case 0:
					decisionContext2 = decisionContext3;
					num3 = TraceRt.WI((num4), (536004274));
					goto IL_00d9;
				case 3:
					{
						decisionContext.GetHalfEnd = (byte)num2 != 0;
						return;
					}
					IL_00d9:
					num4 = num3;
					decisionContext3 = decisionContext2;
					num = 2;
					continue;
					IL_00f4:
					num2 = num5;
					decisionContext = decisionContext4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((448240080));
			goto IL_00a8;
		}

		public void EnterWaitStartPhase()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 3;
			goto IL_0008;
			IL_0008:
			DecisionContext decisionContext = default;
			int num2 = default;
			while (true)
			{
				DecisionContext decisionContext2;
				int num3;
				switch (num)
				{
				case 0:
					decisionContext2 = decisionContext;
					num3 = TraceRt.WI((num2), (391461597));
					goto IL_007d;
				case 3:
					decisionContext2 = this;
					num3 = 2;
					if (TraceRt.On)
					{
						num2 = num3;
						decisionContext = decisionContext2;
						num = 0;
						continue;
					}
					goto IL_007d;
				case 1:
					{
						decisionContext.battleState = (EBattleState)num2;
						return;
					}
					IL_007d:
					num2 = num3;
					decisionContext = decisionContext2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((159879275));
			goto IL_003f;
		}

		public void SetHalfEnd()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003d;
			IL_003d:
			num = 3;
			goto IL_0008;
			IL_0008:
			DecisionContext decisionContext2 = default;
			int num3 = default;
			while (true)
			{
				DecisionContext decisionContext;
				int num2;
				switch (num)
				{
				case 2:
					decisionContext = decisionContext2;
					num2 = TraceRt.WI((num3), (ExprUtility.Xor((1558681241), (1599079551))));
					goto IL_00be;
				case 0:
					((DecisionContext)(this)).EnterFightingPhase();
					return;
				case 4:
					decisionContext2.GetHalfEnd = (byte)num3 != 0;
					if (battleState == (EBattleState)2)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					{
						decisionContext = this;
						num2 = 1;
						if (TraceRt.On)
						{
							num3 = num2;
							decisionContext2 = decisionContext;
							num = 2;
							continue;
						}
						goto IL_00be;
					}
					IL_00be:
					num3 = num2;
					decisionContext2 = decisionContext;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((224245509));
			goto IL_003d;
		}

		public void SetBattleState(EBattleState state)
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
			DecisionContext decisionContext = default;
			int num2 = default;
			while (true)
			{
				DecisionContext decisionContext2;
				int num3;
				switch (num)
				{
				case 2:
					decisionContext2 = decisionContext;
					num3 = TraceRt.WI((num2), (535874051));
					goto IL_0082;
				case 3:
					decisionContext2 = this;
					num3 = (int)state;
					if (TraceRt.On)
					{
						num2 = num3;
						decisionContext = decisionContext2;
						num = 2;
						continue;
					}
					goto IL_0082;
				case 1:
					{
						decisionContext.battleState = (EBattleState)num2;
						return;
					}
					IL_0082:
					num2 = num3;
					decisionContext = decisionContext2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1840218382), (1872781143))));
			goto IL_0020;
		}

		public void SetReason(EDecisionReason reason)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0070;
			IL_0070:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			DecisionContext decisionContext = default;
			while (true)
			{
				DecisionContext decisionContext2;
				int num3;
				switch (num)
				{
				case 2:
					decisionContext2 = this;
					num3 = (int)reason;
					if (TraceRt.On)
					{
						num2 = num3;
						decisionContext = decisionContext2;
						num = 3;
						continue;
					}
					goto IL_0082;
				case 3:
					decisionContext2 = decisionContext;
					num3 = TraceRt.WI((num2), (ExprUtility.Xor((-189186030), (-54887557))));
					goto IL_0082;
				case 0:
					{
						decisionContext.reason = (EDecisionReason)num2;
						return;
					}
					IL_0082:
					num2 = num3;
					decisionContext = decisionContext2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((286666319));
			goto IL_0070;
		}

		public void SetSubState(EDecisionSubState subState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0056;
			IL_0056:
			num = 3;
			goto IL_0008;
			IL_0008:
			DecisionContext decisionContext = default;
			int num2 = default;
			while (true)
			{
				DecisionContext decisionContext2;
				int num3;
				switch (num)
				{
				case 1:
					decisionContext2 = decisionContext;
					num3 = TraceRt.WI((num2), (123723233));
					goto IL_007f;
				case 3:
					decisionContext2 = this;
					num3 = (int)subState;
					if (TraceRt.On)
					{
						num2 = num3;
						decisionContext = decisionContext2;
						num = 1;
						continue;
					}
					goto IL_007f;
				case 2:
					{
						decisionContext.decisionSubState = (EDecisionSubState)num2;
						return;
					}
					IL_007f:
					num2 = num3;
					decisionContext = decisionContext2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((350330585));
			goto IL_0056;
		}
	}
}
