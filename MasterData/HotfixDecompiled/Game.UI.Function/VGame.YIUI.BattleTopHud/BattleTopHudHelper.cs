namespace VGame.YIUI.BattleTopHud
{
	public static class BattleTopHudHelper
	{
		public static EAttackTokenState GetAttackTokenState(EAttackResult eAttackResult)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (EAttackTokenState)ExprUtility.Xor((-2097817526), (-2097817525));
				case 3:
					return (EAttackTokenState)(0);
				case 1:
					return (EAttackTokenState)(0);
				}
				switch (eAttackResult - ExprUtility.Xor((-2097817526), (-2097817525)))
				{
				case EAttackResult.Block:
					return (EAttackTokenState)2;
				case EAttackResult.Hit:
					num = 3;
					break;
				default:
					num = 1;
					break;
				case EAttackResult.None:
					return (EAttackTokenState)2;
				case EAttackResult.Dodge:
					return (EAttackTokenState)3;
				case EAttackResult.Focus:
					num = 2;
					break;
				}
			}
		}

		public static EAttackResult HighestAttack(in BattleWorldUnit unit)
		{
			FP crushVal = default;
			FP dodgeVal = default;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (EAttackResult)ExprUtility.Add((2018297415), (-2018297411));
				default:
				{
					FP focusVal = unit.FocusVal;
					crushVal = unit.CrushVal;
					dodgeVal = unit.DodgeVal;
					FP blockVal = unit.BlockVal;
					fP = TSMath.Max((TSMath.Max((focusVal), (crushVal))), (TSMath.Max((dodgeVal), (blockVal))));
					num = ((fP) == (focusVal) ? 1 : 3);
					break;
				}
				case 0:
					if ((fP) == (dodgeVal))
					{
						return (EAttackResult)2;
					}
					return (EAttackResult)3;
				case 3:
					if ((fP) == (crushVal))
					{
						return (EAttackResult)5;
					}
					num = 0;
					break;
				}
			}
		}

		public static bool HasSceneRoundFeature(BattleWorldSnapshot snapshot)
		{
			int num = ((snapshot != null) ? 2 : 1);
			int num2 = default;
						goto __obf_state_929_2;
			__obf_state_929_0:
				return (uint)((BattleWorldSnapshot)(snapshot)).FeatureIdAt((num2)) > (uint)ExprUtility.Multiply((-1691519837), (0));
			__obf_state_929_4:
				if (((BattleWorldSnapshot)(snapshot)).FeatureCount > num2)
				{
					goto __obf_state_929_0;
				}
				goto IL_0027;
			__obf_state_929_2:
				num2 = ExprUtility.Subtract((((BattleWorldSnapshot)(snapshot)).CurRound), (1));
				if (num2 >= 0)
				{
					goto __obf_state_929_4;
				}
				goto IL_0027;
			__obf_state_929_default:
				return (byte)(0) != 0;
			__obf_state_929_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0027:
				goto __obf_state_929_3;


		}

		public static int FeatureResultCount(BattleWorldSnapshot snapshot)
		{
			int num = ((snapshot == null) ? 3 : 0);
			int num2 = default;
			int num4 = default;
			int num3 = default;
						goto __obf_state_930_2;
			__obf_state_930_4:
				num2 += 1;
				goto IL_00ea;
			__obf_state_930_5:
				num4 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0095;
			__obf_state_930_2:
				if (num4 < num3)
				{
					goto __obf_state_930_1;
				}
				return num2;
			__obf_state_930_default:
				return ExprUtility.Multiply((-1691519837), (0));
			__obf_state_930_1:
				if (((BattleWorldSnapshot)(snapshot)).FeatureResultAt((num4)) != -1)
				{
					goto __obf_state_930_4;
				}
				goto IL_00ea;
			__obf_state_930_0:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = ((BattleWorldSnapshot)(snapshot)).FeatureCount;
					num4 = 0;
					goto IL_0095;
				}
			IL_0095:
				goto __obf_state_930_2;
			IL_00ea:
				goto __obf_state_930_5;


		}

		public static EAgainstTag TacticOnRound(BattleWorldSnapshot snapshot, in BattleWorldTeam team, int round)
		{
			int num2 = default;
						goto __obf_state_931_default;
			__obf_state_931_default:
				num2 = ExprUtility.Subtract((round), (ExprUtility.Xor((-2097817526), (-2097817525))));
				if (snapshot != null)
				{
					goto __obf_state_931_3;
				}
				goto IL_007e;
			__obf_state_931_0:
				return (EAgainstTag)(0);
			__obf_state_931_4:
				if (num2 >= team.TacticCount)
				{
					goto IL_007e;
				}
				goto __obf_state_931_2;
			__obf_state_931_3:
				if (num2 >= 0)
				{
					goto __obf_state_931_4;
				}
				goto IL_007e;
			__obf_state_931_2:
				{
					return (EAgainstTag)((BattleWorldSnapshot)(snapshot)).TacticAt((ExprUtility.Add((team.TacticStart), (num2))));
				}
			IL_007e:
				goto __obf_state_931_0;


		}

		public unsafe static void CollectAgainstWinFeatures(BattleWorldSnapshot snapshot, in BattleWorldTeam team, int settledRounds, List<int> featureIds)
		{
			if (snapshot == null || featureIds == null)
			{
				return;
			}
			HashSet<int> hashSet = default;
			int num6 = default;
			EAgainstTag eAgainstTag = default;
			int num3 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((BattleWorldSnapshot)(snapshot)).InBattle)
					{
						return;
					}
					break;
				case 1:
				{
					int num2 = Math.Min(Math.Min(settledRounds, ((BattleWorldSnapshot)(snapshot)).CurRound), Math.Min(team.AgainstWinCount, team.TacticCount));
					VGame.Core.Pool.PooledObject<HashSet<int>> pooledObject = VGame.Core.Pool.HashSetPool<int>.Get(out hashSet);
					try
					{
						num = 8;
												goto __obf_state_932_0;
						__obf_state_932_4:
							if (((HashSet<int>)(hashSet)).Add((num6)))
							{
								goto __obf_state_932_6;
							}
							goto IL_01ba;
						__obf_state_932_3:
							eAgainstTag = BattleTopHudHelper.TacticOnRound((BattleWorldSnapshot)(snapshot), in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref team)), (num3 + (1)));
							num5 = ((BattleWorldSnapshot)(snapshot)).TacticFeatureCountOf(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref team)), (EAgainstTag)((int)eAgainstTag));
							num4 = 0;
							goto IL_01ae;
						__obf_state_932_0:
							num4 += 1;
							goto IL_01ae;
						__obf_state_932_7:
							if (((BattleWorldSnapshot)(snapshot)).AgainstWinAt((team.AgainstWinStart + num3)))
							{
								goto __obf_state_932_3;
							}
							goto IL_0123;
						__obf_state_932_6:
							featureIds.Add(num6);
							goto IL_01ba;
						__obf_state_932_9:
							num3 += 1;
							goto IL_00b7;
						__obf_state_932_1:
							num6 = ((BattleWorldSnapshot)(snapshot)).TacticFeatureAt(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref team)), (EAgainstTag)((int)eAgainstTag), (num4));
							if (num6 != 0)
							{
								goto __obf_state_932_4;
							}
							goto IL_01ba;
						__obf_state_932_2:
							if (num3 < num2)
							{
								goto __obf_state_932_7;
							}
							return;
						__obf_state_932_5:
							if (num4 >= num5)
							{
								goto IL_0123;
							}
							goto __obf_state_932_1;
						__obf_state_932_default:
							{
								num3 = 0;
								goto IL_00b7;
							}
						IL_01ae:
							goto __obf_state_932_5;
						IL_00b7:
							goto __obf_state_932_2;
						IL_01ba:
							goto __obf_state_932_0;
						IL_0123:
							goto __obf_state_932_9;


					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		internal unsafe static HashSet<int> GetAgainstWinFeatureIds(BattleWorldSnapshot snapshot, in BattleWorldTeam team, IReadOnlyList<int> featureIds)
		{
			HashSet<int> hashSet = default;
			int num3 = default;
			CFeature cFeature = default;
			int num2 = default;
						goto __obf_state_933_default;
			__obf_state_933_5:
				((HashSet<int>)(hashSet)).Add((num3));
				goto IL_010b;
			__obf_state_933_6:
				if (((BattleWorldSnapshot)(snapshot)).HasWonTactic(in *(BattleWorldTeam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref team)), (EAgainstTag)((int)((CFeature)(cFeature)).AgainstTag)))
				{
					goto __obf_state_933_5;
				}
				goto IL_010b;
			__obf_state_933_3:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00c4;
			__obf_state_933_2:
				num3 = featureIds[num2];
				cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).Get((num3));
				if (cFeature != null)
				{
					goto __obf_state_933_6;
				}
				goto IL_010b;
			__obf_state_933_4:
				if (num2 < featureIds.Count)
				{
					goto __obf_state_933_2;
				}
				return hashSet;
			__obf_state_933_0:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00c4;
			__obf_state_933_default:
				{
					hashSet = new HashSet<int>();
					if (!((BattleWorldSnapshot)(snapshot)).InBattle)
					{
						return hashSet;
					}
					goto __obf_state_933_0;
				}
			IL_00c4:
				goto __obf_state_933_4;
			IL_010b:
				goto __obf_state_933_3;


		}
	}
}
