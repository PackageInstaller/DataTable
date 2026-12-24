namespace VGame.Battle.Model
{
	public class BattleRoundTableDebugState
	{
		private const EBattleRoundTableDebugResultMask OffensiveResults = EBattleRoundTableDebugResultMask.Crush | EBattleRoundTableDebugResultMask.Focus;

		private const EBattleRoundTableDebugResultMask DefensiveResults = EBattleRoundTableDebugResultMask.Dodge | EBattleRoundTableDebugResultMask.Block;

		public cfg.skill.EAttackResult SelfResult
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				int num2 = default;
				BattleRoundTableDebugState battleRoundTableDebugState = default;
				while (true)
				{
					BattleRoundTableDebugState battleRoundTableDebugState2;
					int num3;
					switch (num)
					{
					default:
						battleRoundTableDebugState2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleRoundTableDebugState = battleRoundTableDebugState2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 1:
						battleRoundTableDebugState2 = battleRoundTableDebugState;
						num3 = TraceRt.WI((num2), (46420833));
						goto IL_004a;
					case 2:
						{
							battleRoundTableDebugState.<SelfResult>k__BackingField = (cfg.skill.EAttackResult)num2;
							return;
						}
						IL_004a:
						num2 = num3;
						battleRoundTableDebugState = battleRoundTableDebugState2;
						num = 2;
						break;
					}
				}
			}
		}

		public cfg.skill.EAttackResult EnemyResult
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				BattleRoundTableDebugState battleRoundTableDebugState = default;
				int num2 = default;
				while (true)
				{
					BattleRoundTableDebugState battleRoundTableDebugState2;
					int num3;
					switch (num)
					{
					case 2:
						battleRoundTableDebugState2 = battleRoundTableDebugState;
						num3 = TraceRt.WI((num2), (416811142));
						goto IL_0050;
					default:
						battleRoundTableDebugState2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleRoundTableDebugState = battleRoundTableDebugState2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 1:
						{
							battleRoundTableDebugState.<EnemyResult>k__BackingField = (cfg.skill.EAttackResult)num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleRoundTableDebugState = battleRoundTableDebugState2;
						num = 1;
						break;
					}
				}
			}
		}

		public EBattleRoundTableDebugResultMask SelfSuppressedResults
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				BattleRoundTableDebugState battleRoundTableDebugState = default;
				int num2 = default;
				while (true)
				{
					BattleRoundTableDebugState battleRoundTableDebugState2;
					int num3;
					switch (num)
					{
					case 0:
						battleRoundTableDebugState2 = battleRoundTableDebugState;
						num3 = TraceRt.WI((num2), (381123979));
						goto IL_0050;
					default:
						battleRoundTableDebugState2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleRoundTableDebugState = battleRoundTableDebugState2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 1:
						{
							battleRoundTableDebugState.<SelfSuppressedResults>k__BackingField = (EBattleRoundTableDebugResultMask)num2;
							return;
						}
						IL_0050:
						num2 = num3;
						battleRoundTableDebugState = battleRoundTableDebugState2;
						num = 1;
						break;
					}
				}
			}
		}

		public EBattleRoundTableDebugResultMask EnemySuppressedResults
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				BattleRoundTableDebugState battleRoundTableDebugState = default;
				int num2 = default;
				while (true)
				{
					BattleRoundTableDebugState battleRoundTableDebugState2;
					int num3;
					switch (num)
					{
					case 2:
						battleRoundTableDebugState2 = battleRoundTableDebugState;
						num3 = TraceRt.WI((num2), (ExprUtility.Add((1561928247), (-1324632803))));
						goto IL_0059;
					default:
						battleRoundTableDebugState2 = this;
						num3 = (int)value;
						if (TraceRt.On)
						{
							num2 = num3;
							battleRoundTableDebugState = battleRoundTableDebugState2;
							num = 2;
							break;
						}
						goto IL_0059;
					case 0:
						{
							battleRoundTableDebugState.<EnemySuppressedResults>k__BackingField = (EBattleRoundTableDebugResultMask)num2;
							return;
						}
						IL_0059:
						num2 = num3;
						battleRoundTableDebugState = battleRoundTableDebugState2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool HasOverride
		{
			get
			{
								goto __obf_state_2375_default;
				__obf_state_2375_3:
					return (uint)((BattleRoundTableDebugState)(this)).EnemySuppressedResults > (uint)(0);
				__obf_state_2375_0:
					if (((BattleRoundTableDebugState)(this)).SelfSuppressedResults == EBattleRoundTableDebugResultMask.None)
					{
						goto __obf_state_2375_3;
					}
					goto IL_0070;
				__obf_state_2375_2:
					if (((BattleRoundTableDebugState)(this)).EnemyResult == cfg.skill.EAttackResult.None)
					{
						goto __obf_state_2375_0;
					}
					goto IL_0070;
				__obf_state_2375_default:
					if (((BattleRoundTableDebugState)(this)).SelfResult == cfg.skill.EAttackResult.None)
					{
						goto __obf_state_2375_2;
					}
					goto IL_0070;
				__obf_state_2375_1:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				IL_0070:
					goto __obf_state_2375_1;


			}
		}

		public cfg.skill.EAttackResult GetResult(EBattleRoundTableDebugCamp camp)
		{
			int num = ((camp != EBattleRoundTableDebugCamp.Self) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((BattleRoundTableDebugState)(this)).SelfResult;
				case 0:
					return ((BattleRoundTableDebugState)(this)).EnemyResult;
				case 2:
					return (cfg.skill.EAttackResult)(0);
				}
				num = ((camp == (EBattleRoundTableDebugCamp)(1)) ? 0 : 2);
			}
		}

		public bool TrySetResult(EBattleRoundTableDebugCamp camp, cfg.skill.EAttackResult result)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_0099;
			IL_0099:
			num = 7;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!BattleRoundTableDebugState.IsSupportedResult((cfg.skill.EAttackResult)((int)result)))
					{
						goto IL_007c;
					}
					if (result != cfg.skill.EAttackResult.None)
					{
						num = 0;
						continue;
					}
					goto IL_0133;
				case 1:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					((BattleRoundTableDebugState)(this)).EnemyResult = (cfg.skill.EAttackResult)((int)result);
					goto IL_00a4;
				case 3:
					((BattleRoundTableDebugState)(this)).SelfResult = (cfg.skill.EAttackResult)((int)result);
					goto IL_00a4;
				case 0:
					((BattleRoundTableDebugState)(this)).SetSuppressed((EBattleRoundTableDebugCamp)((int)camp), (cfg.skill.EAttackResult)((int)result), (((byte)(0))) != 0);
					goto IL_0133;
				case 7:
					if (BattleRoundTableDebugState.IsSupportedCamp((EBattleRoundTableDebugCamp)((int)camp)))
					{
						num = 6;
						continue;
					}
					goto IL_007c;
				case 5:
					{
						((BattleRoundTableDebugState)(this)).ClearOpposingConflict((EBattleRoundTableDebugCamp)((int)camp), (cfg.skill.EAttackResult)((int)result));
						return (byte)(1) != 0;
					}
					IL_00a4:
					num = ((result != cfg.skill.EAttackResult.None) ? 5 : 1);
					continue;
					IL_007c:
					num = 4;
					continue;
					IL_0133:
					num = ((camp == EBattleRoundTableDebugCamp.Self) ? 3 : 2);
					continue;
				}
				break;
			}
			TraceRt.E0((78539185));
			goto IL_0099;
		}

		public EBattleRoundTableDebugResultMask GetSuppressedResults(EBattleRoundTableDebugCamp camp)
		{
			int num = ((camp != EBattleRoundTableDebugCamp.Self) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((BattleRoundTableDebugState)(this)).SelfSuppressedResults;
				case 3:
					return ((BattleRoundTableDebugState)(this)).EnemySuppressedResults;
				case 2:
					return (EBattleRoundTableDebugResultMask)(0);
				}
				num = ((camp == (EBattleRoundTableDebugCamp)(1)) ? 3 : 2);
			}
		}

		public unsafe bool IsSuppressed(EBattleRoundTableDebugCamp camp, cfg.skill.EAttackResult result)
		{
			int num = 0;
			EBattleRoundTableDebugResultMask eBattleRoundTableDebugResultMask = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (uint)(((BattleRoundTableDebugState)(this)).GetSuppressedResults((EBattleRoundTableDebugCamp)((int)camp)) & eBattleRoundTableDebugResultMask) > (uint)(0);
				case 2:
					return (byte)(0) != 0;
				}
				num = (BattleRoundTableDebugState.TryGetResultMask((cfg.skill.EAttackResult)((int)result), out eBattleRoundTableDebugResultMask) ? 1 : 2);
			}
		}

		public unsafe bool SetSuppressed(EBattleRoundTableDebugCamp camp, cfg.skill.EAttackResult result, bool suppressed)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0166;
			IL_0166:
			num = 0;
			goto IL_0008;
			IL_0008:
			EBattleRoundTableDebugResultMask eBattleRoundTableDebugResultMask = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!BattleRoundTableDebugState.TryGetResultMask((cfg.skill.EAttackResult)((int)result), out eBattleRoundTableDebugResultMask))
					{
						goto IL_015b;
					}
					if (camp != EBattleRoundTableDebugCamp.Self)
					{
						num = (suppressed ? 3 : 10);
					}
					else
					{
						num = ((!suppressed) ? 7 : 6);
					}
					continue;
				case 3:
					((BattleRoundTableDebugState)(this)).EnemySuppressedResults = (EBattleRoundTableDebugResultMask)(((byte)(((BattleRoundTableDebugState)(this)).EnemySuppressedResults | eBattleRoundTableDebugResultMask)));
					goto IL_004c;
				case 9:
					if (((BattleRoundTableDebugState)(this)).GetResult((EBattleRoundTableDebugCamp)((int)camp)) == result)
					{
						num = 2;
						continue;
					}
					goto IL_00a1;
				case 8:
					return (byte)(0) != 0;
				case 7:
					((BattleRoundTableDebugState)(this)).SelfSuppressedResults = (EBattleRoundTableDebugResultMask)(((byte)ExprUtility.And(((int)((BattleRoundTableDebugState)(this)).SelfSuppressedResults), ((byte)ExprUtility.Not(((int)eBattleRoundTableDebugResultMask))))));
					goto IL_004c;
				case 2:
					((BattleRoundTableDebugState)(this)).Clear((EBattleRoundTableDebugCamp)((int)camp));
					goto IL_00a1;
				case 0:
					if (BattleRoundTableDebugState.IsSupportedCamp((EBattleRoundTableDebugCamp)((int)camp)))
					{
						num = 4;
						continue;
					}
					goto IL_015b;
				case 10:
					((BattleRoundTableDebugState)(this)).EnemySuppressedResults = (EBattleRoundTableDebugResultMask)(((byte)ExprUtility.And(((int)((BattleRoundTableDebugState)(this)).EnemySuppressedResults), ((byte)(~(int)eBattleRoundTableDebugResultMask)))));
					goto IL_004c;
				case 6:
					((BattleRoundTableDebugState)(this)).SelfSuppressedResults = (EBattleRoundTableDebugResultMask)(((byte)(((BattleRoundTableDebugState)(this)).SelfSuppressedResults | eBattleRoundTableDebugResultMask)));
					goto IL_004c;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_00a1:
					num = 5;
					continue;
					IL_004c:
					if (suppressed)
					{
						num = 9;
						continue;
					}
					goto IL_00a1;
					IL_015b:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((479484846), (suppressed ? 1 : 0));
			goto IL_0166;
		}

		public void ClearSuppressed(EBattleRoundTableDebugCamp camp)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00bb;
			IL_00bb:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((camp == EBattleRoundTableDebugCamp.Self) ? 0 : 4);
					continue;
				case 0:
					((BattleRoundTableDebugState)(this)).SelfSuppressedResults = (EBattleRoundTableDebugResultMask)(((byte)(0)));
					return;
				case 2:
					((BattleRoundTableDebugState)(this)).EnemySuppressedResults = (EBattleRoundTableDebugResultMask)(((byte)(0)));
					return;
				case 4:
					if (camp == (EBattleRoundTableDebugCamp)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((525713861));
			goto IL_00bb;
		}

		public EBattleRoundTableDebugResultMask GetApplicableSuppressedResults(bool attackerIsSelf, bool defenderIsSelf)
		{
			int num = ((!attackerIsSelf) ? 2 : 4);
			int num7 = default;
			int num6 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				EBattleRoundTableDebugResultMask eBattleRoundTableDebugResultMask2;
				int num8;
				EBattleRoundTableDebugResultMask eBattleRoundTableDebugResultMask3;
				switch (num)
				{
				case 4:
					eBattleRoundTableDebugResultMask2 = ((BattleRoundTableDebugState)(this)).SelfSuppressedResults;
					goto IL_0079;
				case 5:
					num8 = num7;
					eBattleRoundTableDebugResultMask3 = ((BattleRoundTableDebugState)(this)).EnemySuppressedResults;
					goto IL_009a;
				default:
					eBattleRoundTableDebugResultMask2 = ((BattleRoundTableDebugState)(this)).EnemySuppressedResults;
					goto IL_0079;
				case 0:
					num8 = num7;
					eBattleRoundTableDebugResultMask3 = ((BattleRoundTableDebugState)(this)).SelfSuppressedResults;
					goto IL_009a;
				case 1:
				{
					int num5 = num6;
					if (!defenderIsSelf)
					{
						num7 = num5;
						num = 5;
					}
					else
					{
						num7 = num5;
						num = 0;
					}
					break;
				}
				case 3:
					{
						int num2 = num3;
						EBattleRoundTableDebugResultMask eBattleRoundTableDebugResultMask = (EBattleRoundTableDebugResultMask)num4;
						return (EBattleRoundTableDebugResultMask)((num2 & (12)) | ExprUtility.And(((int)eBattleRoundTableDebugResultMask), (3)));
					}
					IL_0079:
					num6 = (int)eBattleRoundTableDebugResultMask2;
					num = 1;
					break;
					IL_009a:
					num4 = (int)eBattleRoundTableDebugResultMask3;
					num3 = num8;
					num = 3;
					break;
				}
			}
		}

		public void Clear(EBattleRoundTableDebugCamp camp)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0093;
			IL_0093:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((camp == EBattleRoundTableDebugCamp.Self) ? 1 : 4);
					continue;
				case 0:
					((BattleRoundTableDebugState)(this)).EnemyResult = (cfg.skill.EAttackResult)(0);
					return;
				case 4:
					if (camp == (EBattleRoundTableDebugCamp)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					((BattleRoundTableDebugState)(this)).SelfResult = (cfg.skill.EAttackResult)(0);
					return;
				}
				break;
			}
			TraceRt.E0((167131963));
			goto IL_0093;
		}

		public void ClearAll()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BattleRoundTableDebugState)(this)).SelfResult = (cfg.skill.EAttackResult)(0);
				((BattleRoundTableDebugState)(this)).EnemyResult = (cfg.skill.EAttackResult)(0);
				((BattleRoundTableDebugState)(this)).SelfSuppressedResults = (EBattleRoundTableDebugResultMask)(((byte)(0)));
				((BattleRoundTableDebugState)(this)).EnemySuppressedResults = (EBattleRoundTableDebugResultMask)(((byte)ExprUtility.Multiply((-1691519837), (0))));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((-2045320131), (458700594))));
			goto IL_0041;
		}

		public bool TryResolve(bool attackerIsSelf, bool defenderIsSelf, out cfg.skill.EAttackResult result)
		{
			int num = ((!attackerIsSelf) ? 14 : 13);
			cfg.skill.EAttackResult eAttackResult3 = default;
			int num7 = default;
			cfg.skill.EAttackResult eAttackResult = default;
			int num8 = default;
			ref cfg.skill.EAttackResult reference3 = default;
			int num4 = default;
			int num3 = default;
			ref cfg.skill.EAttackResult reference = default;
			int num2 = default;
			while (true)
			{
				int num6;
				int num5;
				cfg.skill.EAttackResult eAttackResult5;
				cfg.skill.EAttackResult eAttackResult4;
				ref cfg.skill.EAttackResult reference2;
				cfg.skill.EAttackResult eAttackResult2;
				switch (num)
				{
				case 1:
					eAttackResult3 = (cfg.skill.EAttackResult)num7;
					if (BattleRoundTableDebugState.IsOffensive((cfg.skill.EAttackResult)((int)eAttackResult)))
					{
						num6 = (int)eAttackResult;
						goto IL_01b3;
					}
					num = 5;
					break;
				case 11:
					num5 = 0;
					goto IL_01c0;
				case 12:
					eAttackResult = (cfg.skill.EAttackResult)num8;
					if (!BattleRoundTableDebugState.IsDefensive((cfg.skill.EAttackResult)((int)eAttackResult3)))
					{
						num = 11;
						break;
					}
					num5 = (int)eAttackResult3;
					goto IL_01c0;
				case 10:
					result = (cfg.skill.EAttackResult)(0);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					if (eAttackResult == cfg.skill.EAttackResult.None)
					{
						reference3 = ref result;
						num = 7;
					}
					else
					{
						reference3 = ref result;
						num = 6;
					}
					break;
				case 3:
					eAttackResult5 = ((BattleRoundTableDebugState)(this)).EnemyResult;
					goto IL_01a6;
				case 13:
					eAttackResult4 = ((BattleRoundTableDebugState)(this)).SelfResult;
					goto IL_019a;
				case 2:
					eAttackResult3 = (cfg.skill.EAttackResult)num4;
					num = ((eAttackResult == cfg.skill.EAttackResult.None || eAttackResult3 == cfg.skill.EAttackResult.None) ? 8 : 10);
					break;
				case 4:
					eAttackResult5 = ((BattleRoundTableDebugState)(this)).SelfResult;
					goto IL_01a6;
				default:
					eAttackResult4 = ((BattleRoundTableDebugState)(this)).EnemyResult;
					goto IL_019a;
				case 6:
					reference2 = ref reference3;
					eAttackResult2 = eAttackResult;
					goto IL_01e7;
				case 5:
					num6 = 0;
					goto IL_01b3;
				case 7:
					reference2 = ref reference3;
					eAttackResult2 = eAttackResult3;
					goto IL_01e7;
				case 0:
					eAttackResult = (cfg.skill.EAttackResult)num3;
					num = (defenderIsSelf ? 4 : 3);
					break;
				case 9:
					{
						reference = (cfg.skill.EAttackResult)num2;
						return (uint)result > (uint)(0);
					}
					IL_01c0:
					num4 = num5;
					num = 2;
					break;
					IL_01e7:
					num2 = (int)eAttackResult2;
					reference = ref reference2;
					num = 9;
					break;
					IL_01b3:
					num8 = num6;
					num = 12;
					break;
					IL_019a:
					num3 = (int)eAttackResult4;
					num = 0;
					break;
					IL_01a6:
					num7 = (int)eAttackResult5;
					num = 1;
					break;
				}
			}
		}

		private void ClearOpposingConflict(EBattleRoundTableDebugCamp camp, cfg.skill.EAttackResult result)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_011f;
			IL_011f:
			num = 0;
			goto IL_000b;
			IL_000b:
			cfg.skill.EAttackResult eAttackResult2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				cfg.skill.EAttackResult eAttackResult;
				switch (num)
				{
				case 9:
					if (!BattleRoundTableDebugState.IsDefensive((cfg.skill.EAttackResult)((int)eAttackResult2)))
					{
						goto IL_00f8;
					}
					num = 4;
					continue;
				case 4:
					num2 = 1;
					goto IL_01a8;
				case 8:
					eAttackResult = ((BattleRoundTableDebugState)(this)).SelfResult;
					goto IL_019c;
				case 1:
					((BattleRoundTableDebugState)(this)).EnemyResult = (cfg.skill.EAttackResult)(ExprUtility.Multiply((-1691519837), (0)));
					return;
				case 2:
					eAttackResult = ((BattleRoundTableDebugState)(this)).EnemyResult;
					goto IL_019c;
				case 11:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a8;
				case 6:
					eAttackResult2 = (cfg.skill.EAttackResult)num4;
					if (BattleRoundTableDebugState.IsOffensive((cfg.skill.EAttackResult)((int)result)))
					{
						num = 9;
						continue;
					}
					goto IL_00f8;
				case 3:
					num = (BattleRoundTableDebugState.IsDefensive((cfg.skill.EAttackResult)((int)result)) ? 10 : 11);
					continue;
				case 7:
					if (num3 != 0)
					{
						num = ((camp == EBattleRoundTableDebugCamp.Self) ? 1 : 5);
						continue;
					}
					return;
				case 10:
					num2 = (BattleRoundTableDebugState.IsOffensive((cfg.skill.EAttackResult)((int)eAttackResult2)) ? 1 : 0);
					goto IL_01a8;
				case 0:
					num = ((camp == EBattleRoundTableDebugCamp.Self) ? 2 : 8);
					continue;
				case 5:
					{
						((BattleRoundTableDebugState)(this)).SelfResult = (cfg.skill.EAttackResult)(0);
						return;
					}
					IL_019c:
					num4 = (int)eAttackResult;
					num = 6;
					continue;
					IL_01a8:
					num3 = num2;
					num = 7;
					continue;
					IL_00f8:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((433605693));
			goto IL_011f;
		}

		private static bool IsSupportedCamp(EBattleRoundTableDebugCamp camp)
		{
			return ((camp == EBattleRoundTableDebugCamp.Self) ? 0 : 1) switch
			{
				0 => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 
				_ => camp == (EBattleRoundTableDebugCamp)ExprUtility.Xor((-2097817526), (-2097817525)), 
			};
		}

		private static bool IsSupportedResult(cfg.skill.EAttackResult result)
		{
			int num;
			if (result != cfg.skill.EAttackResult.None)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0030;
			IL_0030:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return BattleRoundTableDebugState.IsDefensive((cfg.skill.EAttackResult)((int)result));
				case 2:
					return (byte)(1) != 0;
				}
				if (BattleRoundTableDebugState.IsOffensive((cfg.skill.EAttackResult)((int)result)))
				{
					break;
				}
				num = 1;
			}
			goto IL_0030;
		}

		private static bool TryGetResultMask(cfg.skill.EAttackResult result, out EBattleRoundTableDebugResultMask mask)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					mask = (EBattleRoundTableDebugResultMask)(1);
					return (byte)(1) != 0;
				case 5:
					mask = (EBattleRoundTableDebugResultMask)8;
					return (byte)(1) != 0;
				case 1:
					mask = (EBattleRoundTableDebugResultMask)(4);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					mask = (EBattleRoundTableDebugResultMask)2;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					mask = (EBattleRoundTableDebugResultMask)ExprUtility.Multiply((-1691519837), (0));
					return (byte)(0) != 0;
				}
				num = (result - 2) switch
				{
					cfg.skill.EAttackResult.Hit => 0, 
					cfg.skill.EAttackResult.Dodge => 5, 
					cfg.skill.EAttackResult.None => 4, 
					cfg.skill.EAttackResult.Block => 1, 
					_ => 3, 
				};
			}
		}

		private static bool IsOffensive(cfg.skill.EAttackResult result)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return result == (cfg.skill.EAttackResult)5;
				case 2:
					return (byte)(1) != 0;
				}
				num = ((result == (cfg.skill.EAttackResult)(4)) ? 2 : 1);
			}
		}

		private static bool IsDefensive(cfg.skill.EAttackResult result)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return result == (cfg.skill.EAttackResult)3;
				case 2:
					return (byte)(1) != 0;
				}
				num = ((result == (cfg.skill.EAttackResult)2) ? 2 : 1);
			}
		}
	}
}
