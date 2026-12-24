namespace VGame.Battle.Function
{
	public static class BattleRoundTableDebugSystem
	{
		public static void ApplySuppressedProbabilities(EBattleRoundTableDebugResultMask suppressedResults, ref FP focus, ref FP crush, ref FP dodge, ref FP block)
		{
						goto __obf_state_5_default;
			__obf_state_5_1:
				if (ExprUtility.And(((int)suppressedResults), (4)) != 0)
				{
					goto __obf_state_5_4;
				}
				goto IL_004b;
			__obf_state_5_5:
				if (((uint)suppressedResults & (uint)2) != 0)
				{
					goto __obf_state_5_3;
				}
				return;
			__obf_state_5_3:
				block = FP.Zero;
				return;
			__obf_state_5_4:
				crush = FP.Zero;
				goto IL_004b;
			__obf_state_5_0:
				focus = FP.Zero;
				goto IL_00b7;
			__obf_state_5_default:
				if (((uint)suppressedResults & (uint)8) != 0)
				{
					goto __obf_state_5_0;
				}
				goto IL_00b7;
			__obf_state_5_6:
				dodge = FP.Zero;
				goto IL_0053;
			__obf_state_5_2:
				{
					if (ExprUtility.And(((int)suppressedResults), (1)) != 0)
					{
						goto __obf_state_5_6;
					}
					goto IL_0053;
				}
			IL_004b:
				goto __obf_state_5_2;
			IL_0053:
				goto __obf_state_5_5;
			IL_00b7:
				goto __obf_state_5_1;


		}

		public unsafe static bool TryResolveResult(bool isUnAvoid, in BattleRoundTableDebugState state, bool attackerIsSelf, bool defenderIsSelf, out EAttackResult result)
		{
			switch (isUnAvoid ? 1 : 0)
			{
			default:
				result = (EAttackResult)(0);
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 0:
				return ((BattleRoundTableDebugState)(state)).TryResolve(((attackerIsSelf ? ((byte)1) : ((byte)0))) != 0, ((defenderIsSelf ? ((byte)1) : ((byte)0))) != 0, out *(EAttackResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
			}
		}

		public unsafe static bool TryApplyResult(in BattleRoundTableDebugState state, bool attackerIsSelf, bool defenderIsSelf, ref EAttackResult attackResult, out bool focus, out bool crush, out bool dodge, out bool block)
		{
			int num = 0;
			EAttackResult eAttackResult = default;
			while (true)
			{
				switch (num)
				{
				default:
					focus = (byte)(0) != 0;
					crush = (byte)(0) != 0;
					dodge = (byte)(0) != 0;
					block = (byte)(0) != 0;
					num = (((BattleRoundTableDebugState)(state)).TryResolve(((attackerIsSelf ? ((byte)1) : ((byte)0))) != 0, ((defenderIsSelf ? ((byte)1) : ((byte)0))) != 0, out *(EAttackResult*)((UIntPtr)(&eAttackResult))) ? 2 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					attackResult = eAttackResult;
					focus = eAttackResult == (EAttackResult)(4);
					crush = eAttackResult == (EAttackResult)5;
					dodge = eAttackResult == (EAttackResult)2;
					block = eAttackResult == (EAttackResult)3;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}
	}
}
