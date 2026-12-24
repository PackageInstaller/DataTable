namespace VGame.Battle.Function
{
	[FriendOf(typeof(BattleComponent))]
	[FriendOf(typeof(SkillComponent))]
	[FriendOf(typeof(NumericComponent))]
	public static class BattleComponentSystem
	{
		private enum EAttackResultGroup
		{
			Hit,
			Attack,
			Defense
		}

		[EntitySystem]
		public class VGame_Battle_Model_BattleComponent_Game_Base_Runtime_EngineRuntime_AwakeSystem : AwakeSystem<BattleComponent, EngineRuntime>
		{
			protected override void Awake(BattleComponent self, EngineRuntime engine)
			{
				BattleComponentSystem.Awake((BattleComponent)(self), (EngineRuntime)(engine));
			}
		}

		[EntitySystem]
		private static void Awake(this BattleComponent self, EngineRuntime engine)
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
				((BattleComponent)(self)).Engine = (EngineRuntime)(engine);
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((1902636339), (-1979558317))));
			goto IL_0038;
		}

		public static bool IsAgainstNid(ENumericId nid)
		{
						goto __obf_state_3_default;
			__obf_state_3_0:
				if (nid != (ENumericId)(112))
				{
					goto __obf_state_3_3;
				}
				goto IL_0075;
			__obf_state_3_4:
				if (nid != (ENumericId)ExprUtility.Multiply((279410775), (1201556140)))
				{
					goto __obf_state_3_0;
				}
				goto IL_0075;
			__obf_state_3_default:
				if (nid != (ENumericId)110)
				{
					goto __obf_state_3_4;
				}
				goto IL_0075;
			__obf_state_3_3:
				return nid == (ENumericId)ExprUtility.Add((1108619749), (-1108619635));
			__obf_state_3_2:
				{
					return (byte)(1) != 0;
				}
			IL_0075:
				goto __obf_state_3_2;


		}

		public static (EAttackResult atk, ENumericId nid, FP value) GetHighestValue(this Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001a;
			IL_001a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				NumericComponent numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
				FP fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(110));
				FP fP2 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(116));
				FP fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-1283068237), (-1515113008))));
				FP fP4 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(114));
				return BattleComponentSystem.GetHighestValue((fP), (fP2), (fP3), (fP4));
			}
			}
			TraceRt.E0((192530153));
			goto IL_001a;
		}

		public static (EAttackResult atk, ENumericId nid, FP value) GetHighestValue(FP focus, FP crush, FP dodge, FP block)
		{
			int num = 3;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (atk: (EAttackResult)2, nid: (ENumericId)(112), value: dodge);
				case 0:
					num = ((!(fP) == (crush)) ? 5 : 2);
					break;
				case 5:
					num = ((fP) == (dodge) ? 6 : 4);
					break;
				case 2:
					return (atk: (EAttackResult)5, nid: (ENumericId)ExprUtility.Multiply((279410775), (1201556140)), value: crush);
				default:
					fP = TSMath.Max((TSMath.Max((focus), (crush))), (TSMath.Max((dodge), (block))));
					num = ((fP) == (focus) ? 1 : 0);
					break;
				case 1:
					return (atk: (EAttackResult)(4), nid: (ENumericId)110, value: focus);
				case 4:
					return (atk: (EAttackResult)3, nid: (ENumericId)ExprUtility.Add((1108619749), (-1108619635)), value: block);
				}
			}
		}

		public static bool IsAdvantageTo(this EAttackResult self, EAttackResult enemy)
		{
						goto __obf_state_4_default;
			__obf_state_4_11:
				if (self == (EAttackResult)3)
				{
					goto __obf_state_4_4;
				}
				goto IL_00eb;
			__obf_state_4_10:
				if (self == (EAttackResult)2)
				{
					goto __obf_state_4_6;
				}
				goto IL_0073;
			__obf_state_4_1:
				return (byte)(1) != 0;
			__obf_state_4_6:
				if (enemy == (EAttackResult)5)
				{
					goto __obf_state_4_0;
				}
				goto IL_0073;
			__obf_state_4_2:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_4_0:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_4_4:
				if (enemy == (EAttackResult)(4))
				{
					goto __obf_state_4_1;
				}
				goto IL_00eb;
			__obf_state_4_3:
				if (enemy == (EAttackResult)3)
				{
					goto __obf_state_4_9;
				}
				goto IL_0101;
			__obf_state_4_default:
				if (self == (EAttackResult)ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_4_5;
				}
				goto IL_0124;
			__obf_state_4_8:
				if (self == (EAttackResult)5)
				{
					goto __obf_state_4_3;
				}
				goto IL_0101;
			__obf_state_4_9:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_4_5:
				if (enemy == (EAttackResult)2)
				{
					goto __obf_state_4_2;
				}
				goto IL_0124;
			__obf_state_4_7:
				{
					return (byte)(0) != 0;
				}
			IL_0124:
				goto __obf_state_4_10;
			IL_00eb:
				goto __obf_state_4_7;
			IL_0101:
				goto __obf_state_4_11;
			IL_0073:
				goto __obf_state_4_8;


		}

		public static void CustomNewAttack(this Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 6;
			goto IL_0008;
			IL_0008:
			Unit unit5 = default;
			ref Evt_PointEvent reference3 = default;
			Evt_PointEvent evt_PointEvent = default;
			Unit unit6 = default;
			Unit unit3 = default;
			ref Evt_PointEvent reference = default;
			int unitId = default;
			while (true)
			{
				Unit unit4;
				ref Evt_PointEvent reference2;
				int num2;
				switch (num)
				{
				case 5:
					unit4 = unit5;
					reference2 = ref reference3;
					num2 = 0;
					goto IL_0124;
				case 6:
					num = ((((Unit)(unit)).ResetAttackResult((EAttackResult)(0), (List<EActionTag>)(null)) == EAttackResult.None) ? 4 : 2);
					continue;
				case 2:
				{
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = ((Unit)(unit)).RootUnit
					};
					Unit unit7 = ((Unit)(unit)).RootUnit;
					if (unit7 == null)
					{
						unit6 = unit7;
						reference3 = ref evt_PointEvent;
						unit5 = unit;
						num = 5;
					}
					else
					{
						unit6 = unit7;
						reference3 = ref evt_PointEvent;
						unit5 = unit;
						num = 1;
					}
					continue;
				}
				case 4:
					Log.LogBattleInfo((BattleLogTag)(23), (string)(((Unit)(unit)).Name()), (string)("重复开启新攻击！"));
					return;
				case 1:
					unit4 = unit5;
					reference2 = ref reference3;
					num2 = ((Unit)(unit6)).LogicId;
					goto IL_0124;
				case 3:
					{
						Unit unit2 = unit3;
						reference.UnitId = unitId;
						evt_PointEvent.Team = ((Entity)(unit)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
						evt_PointEvent.TeamId = ((Entity)(unit)).BelongTeamId();
						evt_PointEvent.EventID = BPDef.OneHitEvtID;
						((Entity)(unit2)).FireBattlePoint((evt_PointEvent));
						return;
					}
					IL_0124:
					unitId = num2;
					reference = ref reference2;
					unit3 = unit4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((674226774), (-291360841))));
			goto IL_0082;
		}

		public static EAttackResult ResetAttackResult(this Unit attacker, EAttackResult newResult = EAttackResult.None, List<EActionTag> actionTags = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_018b;
			IL_018b:
			num = 6;
			goto IL_000b;
			IL_000b:
			EAttackResult result = default;
			AttackComponent attackComponent = default;
			List<EActionTag> list = default;
			List<EActionTag> list4 = default;
			List<EActionTag> list3 = default;
			List<EActionTag> list5 = default;
			while (true)
			{
				List<EActionTag> list2;
				List<EActionTag> list7;
				List<EActionTag> list6;
				List<EActionTag> list8;
				switch (num)
				{
				case 8:
					result = ((AttackComponent)(attackComponent)).AttackResult;
					((AttackComponent)(attackComponent)).AttackResult = (EAttackResult)((int)newResult);
					list2 = ((AttackComponent)(attackComponent)).curResultActionTag;
					if (TraceRt.On)
					{
						list = list2;
						num = 0;
						continue;
					}
					goto IL_01e4;
				case 7:
					list7 = ((AttackComponent)(attackComponent)).curResultActionTag;
					list6 = actionTags;
					if (TraceRt.On)
					{
						list4 = list6;
						list3 = list7;
						num = 4;
						continue;
					}
					goto IL_01c8;
				case 4:
					list7 = list3;
					list6 = list4;
					TraceRt.WS((77115904));
					goto IL_01c8;
				case 5:
					list8 = list5;
					TraceRt.WS((311715640));
					goto IL_01ad;
				case 10:
					BattleTestSession.ClearAttack((Unit)(attacker));
					goto IL_01f1;
				case 0:
					list2 = list;
					TraceRt.WS((364396616));
					goto IL_01e4;
				case 6:
					attacker = ((Unit)(attacker)).RootUnit;
					attackComponent = ((Entity)(attacker)).GetComponent<AttackComponent>();
					list8 = ((AttackComponent)(attackComponent)).curResultActionTag;
					if (TraceRt.On)
					{
						list5 = list8;
						num = 5;
						continue;
					}
					goto IL_01ad;
				case 9:
					list5.Clear();
					if (actionTags != null)
					{
						num = 7;
						continue;
					}
					goto IL_0174;
				case 3:
					list3.AddRange(list4);
					goto IL_0174;
				case 1:
					{
						list.Clear();
						if (newResult == EAttackResult.None)
						{
							num = 10;
							continue;
						}
						goto IL_01f1;
					}
					IL_01e4:
					list = list2;
					num = 1;
					continue;
					IL_01c8:
					list4 = list6;
					list3 = list7;
					num = 3;
					continue;
					IL_0174:
					num = 8;
					continue;
					IL_01f1:
					return result;
					IL_01ad:
					list5 = list8;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1899406139), (-216398365))));
			goto IL_018b;
		}

		public static bool IsHoldAttackResult(this Unit attacker)
		{
			attacker = ((Unit)(attacker)).RootUnit;
			return ((AttackComponent)(((Entity)(attacker)).GetComponent<AttackComponent>())).bHoldAttackResult;
		}

		public static void ActiveHoldAttackResult(this Unit attacker, ref bool bChangeDef, List<Unit> defUnits)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00e6;
			IL_00e6:
			num = 4;
			goto IL_000b;
			IL_000b:
			List<Unit> list6 = default;
			List<Unit> list2 = default;
			List<Unit> list4 = default;
			AttackComponent attackComponent = default;
			while (true)
			{
				List<Unit> list5;
				List<Unit> list;
				List<Unit> list3;
				switch (num)
				{
				case 5:
					list5 = defUnits;
					if (TraceRt.On)
					{
						list6 = list5;
						num = 7;
						continue;
					}
					goto IL_0122;
				case 0:
					list2.AddRange(list4);
					goto IL_00f1;
				case 2:
					list6.Clear();
					list = defUnits;
					list3 = ((AttackComponent)(attackComponent)).HoldAttackResult_Detail.ChangeDefUnits;
					if (TraceRt.On)
					{
						list4 = list3;
						list2 = list;
						num = 1;
						continue;
					}
					goto IL_013c;
				case 4:
					attacker = ((Unit)(attacker)).RootUnit;
					attackComponent = ((Entity)(attacker)).GetComponent<AttackComponent>();
					bChangeDef = ((AttackComponent)(attackComponent)).HoldAttackResult_Detail.bChangeDef;
					if (defUnits != null)
					{
						num = 5;
						continue;
					}
					goto IL_00f1;
				case 7:
					list5 = list6;
					TraceRt.WS((195958202));
					goto IL_0122;
				case 1:
					list = list2;
					list3 = list4;
					TraceRt.WS((150996322));
					goto IL_013c;
				case 6:
					{
						((Unit)(attacker)).ResetAttackResult((EAttackResult)((int)((AttackComponent)(attackComponent)).HoldAttackResult_Detail.AttackResult), (List<EActionTag>)(((AttackComponent)(attackComponent)).HoldAttackResult_Detail.ActionTag));
						((AttackResultDetailInfo)(((AttackComponent)(attackComponent)).HoldAttackResult_Detail)).Clear();
						((AttackComponent)(attackComponent)).bHoldAttackResult = (((byte)(0))) != 0;
						return;
					}
					IL_0122:
					list6 = list5;
					num = 2;
					continue;
					IL_013c:
					list4 = list3;
					list2 = list;
					num = 0;
					continue;
					IL_00f1:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((374603910));
			goto IL_00e6;
		}

		public static void SetHoldAttackResult(this Unit attacker, bool bChangeDef = false, List<Unit> defUnits = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00e7;
			IL_00e7:
			num = 10;
			goto IL_000b;
			IL_000b:
			AttackResultDetailInfo attackResultDetailInfo3 = default;
			int num4 = default;
			List<Unit> list7 = default;
			AttackResultDetailInfo attackResultDetailInfo2 = default;
			int num3 = default;
			AttackComponent attackComponent = default;
			List<EActionTag> list = default;
			List<EActionTag> list2 = default;
			List<EActionTag> list8 = default;
			List<Unit> list6 = default;
			List<Unit> list5 = default;
			while (true)
			{
				AttackResultDetailInfo attackResultDetailInfo4;
				int num5;
				List<Unit> list12;
				AttackResultDetailInfo attackResultDetailInfo;
				int num2;
				List<EActionTag> list9;
				List<EActionTag> list10;
				List<EActionTag> list11;
				List<Unit> list3;
				List<Unit> list4;
				switch (num)
				{
				case 4:
					attackResultDetailInfo4 = attackResultDetailInfo3;
					num5 = TraceRt.WI((num4), (ExprUtility.Xor((-1265765928), (-1321858969))));
					goto IL_027b;
				case 5:
					list12 = list7;
					TraceRt.WS((ExprUtility.Add((2034435443), (-1830466883))));
					goto IL_0295;
				case 11:
					list7.Clear();
					if (defUnits != null)
					{
						num = 13;
						continue;
					}
					goto IL_0263;
				case 8:
					attackResultDetailInfo = attackResultDetailInfo2;
					num2 = TraceRt.WI((num3), (435606822));
					goto IL_02cf;
				case 10:
					attacker = ((Unit)(attacker)).RootUnit;
					attackComponent = ((Entity)(attacker)).GetComponent<AttackComponent>();
					((AttackComponent)(attackComponent)).bHoldAttackResult = (((byte)(1))) != 0;
					attackResultDetailInfo4 = ((AttackComponent)(attackComponent)).HoldAttackResult_Detail;
					num5 = (bChangeDef ? 1 : 0);
					if (TraceRt.On)
					{
						num4 = num5;
						attackResultDetailInfo3 = attackResultDetailInfo4;
						num = 4;
						continue;
					}
					goto IL_027b;
				case 12:
					attackResultDetailInfo3.bChangeDef = (byte)num4 != 0;
					list12 = ((AttackComponent)(attackComponent)).HoldAttackResult_Detail.ChangeDefUnits;
					if (TraceRt.On)
					{
						list7 = list12;
						num = 5;
						continue;
					}
					goto IL_0295;
				case 3:
					list9 = list;
					list10 = list2;
					TraceRt.WS((107712021));
					goto IL_0307;
				case 15:
					list11 = list8;
					TraceRt.WS((235373957));
					goto IL_02eb;
				case 9:
					attackResultDetailInfo2.AttackResult = (EAttackResult)num3;
					list11 = ((AttackComponent)(attackComponent)).HoldAttackResult_Detail.ActionTag;
					if (TraceRt.On)
					{
						list8 = list11;
						num = 15;
						continue;
					}
					goto IL_02eb;
				case 2:
					list8.Clear();
					list9 = ((AttackComponent)(attackComponent)).HoldAttackResult_Detail.ActionTag;
					list10 = ((AttackComponent)(attackComponent)).curResultActionTag;
					if (TraceRt.On)
					{
						list2 = list10;
						list = list9;
						num = 3;
						continue;
					}
					goto IL_0307;
				case 1:
					attackResultDetailInfo = ((AttackComponent)(attackComponent)).HoldAttackResult_Detail;
					num2 = (int)((AttackComponent)(attackComponent)).AttackResult;
					if (TraceRt.On)
					{
						num3 = num2;
						attackResultDetailInfo2 = attackResultDetailInfo;
						num = 8;
						continue;
					}
					goto IL_02cf;
				case 0:
					list6.AddRange(list5);
					goto IL_0263;
				case 6:
					list3 = list6;
					list4 = list5;
					TraceRt.WS((195411876));
					goto IL_02b1;
				case 13:
					list3 = ((AttackComponent)(attackComponent)).HoldAttackResult_Detail.ChangeDefUnits;
					list4 = defUnits;
					if (TraceRt.On)
					{
						list5 = list4;
						list6 = list3;
						num = 6;
						continue;
					}
					goto IL_02b1;
				case 14:
					{
						list.AddRange(list2);
						return;
					}
					IL_02b1:
					list5 = list4;
					list6 = list3;
					num = 0;
					continue;
					IL_027b:
					num4 = num5;
					attackResultDetailInfo3 = attackResultDetailInfo4;
					num = 12;
					continue;
					IL_0263:
					num = 1;
					continue;
					IL_02eb:
					list8 = list11;
					num = 2;
					continue;
					IL_0307:
					list2 = list10;
					list = list9;
					num = 14;
					continue;
					IL_0295:
					list7 = list12;
					num = 11;
					continue;
					IL_02cf:
					num3 = num2;
					attackResultDetailInfo2 = attackResultDetailInfo;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E1((169675566), (bChangeDef ? 1 : 0));
			goto IL_00e7;
		}

		public static EAttackResult GetAttackResult(this Unit attacker)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 3;
			goto IL_0008;
			IL_0008:
			AttackComponent attackComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((attacker != null) ? 1 : 0);
					continue;
				case 1:
					attacker = ((Unit)(attacker)).RootUnit;
					attackComponent = ((Entity)(attacker)).GetComponent<AttackComponent>();
					num = ((((AttackComponent)(attackComponent)).AttackResult != EAttackResult.None) ? 4 : 2);
					continue;
				case 0:
					return (EAttackResult)(0);
				case 2:
					Log.LogBattleInfo((BattleLogTag)(23), (string)(((Unit)(attacker)).Name()), (string)("Attack Result尚未生成！清使用新版攻击配置！"));
					return (EAttackResult)(0);
				case 4:
					return ((AttackComponent)(attackComponent)).AttackResult;
				}
				break;
			}
			TraceRt.E0((227647773));
			goto IL_0082;
		}

		public unsafe static EAttackResult CheckNewAttackResult(this Unit attacker, Unit defender, bool isUnAvoid, List<EActionTag> actionTags)
		{
			int num;
			if (TraceRt.On)
			{
				num = 29;
				goto IL_000c;
			}
			goto IL_0136;
			IL_0136:
			num = 8;
			goto IL_000c;
			IL_000c:
			AttackComponent attackComponent = default;
			HurtComponent hurtComponent = default;
			List<EActionTag> list5 = default;
			NumericComponent numericComponent3 = default;
			FP fP3 = default;
			TeamEntity teamEntity = default;
			BattleScriptComponent battleScriptComponent = default;
			List<EActionTag> list4 = default;
			List<EActionTag> list3 = default;
			BattleComponent battleComponent = default;
			EAttackResult result2 = default;
			EBattleRoundTableDebugResultMask eBattleRoundTableDebugResultMask = default;
			int num3 = default;
			FP fP = default;
			CombatGroupProbabilities combatGroupProbabilities = default;
			int num8 = default;
			FP fP16 = default;
			CombatGroupProbabilities combatGroupProbabilities2 = default;
			CombatRoundTableSettings combatRoundTableSettings = default;
			NumericComponent numericComponent2 = default;
			NumericComponent numericComponent4 = default;
			CombatRoundTableResult combatRoundTableResult = default;
			(EAttackResult, ENumericId, FP) tuple2 = default;
			TSRandom tSRandom2 = default;
			(EAttackResult, ENumericId, FP) tuple = default;
			EAttackResultGroup eAttackResultGroup = default;
			int num6 = default;
			EAttackResult eAttackResult = default;
			while (true)
			{
				List<EActionTag> list6;
				NumericComponent numericComponent;
				FP fP2;
				List<EActionTag> list;
				List<EActionTag> list2;
				int num4;
				int num5;
				switch (num)
				{
				case 8:
				{
					attacker = ((Unit)(attacker)).RootUnit;
					attackComponent = ((Entity)(attacker)).GetComponent<AttackComponent>();
					hurtComponent = ((Entity)(defender)).GetComponent<HurtComponent>();
					BattleTestSession.AttackId((Unit)(attacker), (((byte)(0))) != 0);
					AttackComponent attackComponent2 = attackComponent;
					int num7 = ((AttackComponent)(attackComponent2)).AttackSessionId;
					((AttackComponent)(attackComponent2)).AttackSessionId = (num7 + (1));
					list6 = ((AttackComponent)(attackComponent)).curResultActionTag;
					if (TraceRt.On)
					{
						list5 = list6;
						num = 27;
						continue;
					}
					goto IL_0b09;
				}
				case 27:
					list6 = list5;
					TraceRt.WS((285389278));
					goto IL_0b09;
				case 12:
					numericComponent = numericComponent3;
					fP2 = __TraceHelpers.W_FP((fP3), (248576314));
					goto IL_0b55;
				case 14:
					eAttackResult = (EAttackResult)ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02e0;
				case 25:
					((BuffViewComponent)(((Entity)(attacker)).GetComponent<BuffViewComponent>())).UseToken((ETokenType)(9), (1), (PassiveSkillInstance)(null));
					((BuffViewComponent)(((Entity)(attacker)).GetComponent<BuffViewComponent>())).UseToken((ETokenType)(7), (ExprUtility.Xor((-2097817526), (-2097817525))), (PassiveSkillInstance)(null));
					((BuffViewComponent)(((Entity)(defender)).GetComponent<BuffViewComponent>())).UseToken((ETokenType)(ExprUtility.Add((-201418147), (201418157))), (1), (PassiveSkillInstance)(null));
					((BuffViewComponent)(((Entity)(defender)).GetComponent<BuffViewComponent>())).UseToken((ETokenType)(8), (1), (PassiveSkillInstance)(null));
					((AttackComponent)(attackComponent)).AttackResult = (EAttackResult)(ExprUtility.Multiply((-1691519837), (0)));
					num = (isUnAvoid ? 4 : 22);
					continue;
				case 19:
					teamEntity = ((BattleScriptComponent)(battleScriptComponent)).GetTeam((Unit)(attacker));
					if (((TeamEntity)(teamEntity)).HasFakeAtkResult())
					{
						num = 17;
						continue;
					}
					goto IL_0ade;
				case 20:
					num = ((((HurtComponent)(hurtComponent)).overrideAtkResult == EAttackResult.None) ? 21 : 18);
					continue;
				case 6:
					list = list4;
					list2 = list3;
					TraceRt.WS((73366114));
					goto IL_0b27;
				case 22:
					battleComponent = ((Entity)(attacker)).GetBattleComponent();
					if (((BattleComponent)(battleComponent)).TryApplyRoundTableDebugResult((Unit)(attacker), (Unit)(defender), (AttackComponent)(attackComponent), out *(EAttackResult*)((UIntPtr)(&result2)), out *(EBattleRoundTableDebugResultMask*)((UIntPtr)(&eBattleRoundTableDebugResultMask))))
					{
						return result2;
					}
					num = 2;
					continue;
				case 18:
				{
					EAttackResult result;
					((AttackComponent)(attackComponent)).AttackResult = (EAttackResult)((int)(result = ((HurtComponent)(hurtComponent)).overrideAtkResult));
					return result;
				}
				case 24:
					eAttackResult = (EAttackResult)num3;
					Log.LogStateAppend((string)("\n特殊防守优势权重:"), (fP), (string)(" 闪避:"), (combatGroupProbabilities.FirstProbability), (string)(" 格挡:"), (combatGroupProbabilities.SecondProbability));
					goto IL_02e0;
				case 11:
					eAttackResult = (EAttackResult)num8;
					Log.LogStateAppend((string)("\n特殊攻击优势权重:"), (fP16), (string)(" 会心:"), (combatGroupProbabilities2.FirstProbability), (string)(" 破招:"), (combatGroupProbabilities2.SecondProbability));
					goto IL_02e0;
				case 7:
				{
					fP16 = CombatRoundTableCalculator.CalculateAdvantageRate((combatRoundTableSettings), (((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(179))), (((NumericComponent)(numericComponent4)).GetFinalValue((ENumericId)(ExprUtility.Add((354374857), (-354374675))))));
					combatGroupProbabilities2 = CombatRoundTableCalculator.ApplyAdvantageWeight((combatRoundTableResult.FocusProbability), (combatRoundTableResult.CrushProbability), (((tuple2.Item1 == (EAttackResult)(4)) ? ((byte)1) : ((byte)0))) != 0, (((tuple2.Item1 == (EAttackResult)5) ? ((byte)1) : ((byte)0))) != 0, (fP16));
					TSRandom tSRandom4 = tSRandom2;
					TraceRt.Rand((57379735));
					if (CombatRoundTableCalculator.ChooseWeightedIndex((((TSRandom)(tSRandom4)).NextFP()), (combatGroupProbabilities2.FirstProbability), (combatGroupProbabilities2.SecondProbability)) == 0)
					{
						num = 16;
						continue;
					}
					num4 = 5;
					goto IL_0b65;
				}
				case 2:
				{
					tuple2 = ((Unit)(attacker)).GetHighestValue();
					tuple = ((Unit)(defender)).GetHighestValue();
					numericComponent2 = ((Entity)(attacker)).GetComponent<NumericComponent>();
					numericComponent4 = ((Entity)(defender)).GetComponent<NumericComponent>();
					tSRandom2 = ((EngineRuntime)(((BattleComponent)(battleComponent)).Engine)).random;
					combatRoundTableSettings = Formula.GetCombatRoundTableSettings();
					FP fP4 = NumericComponentSystem.CalcExpression((EExpression)(ExprUtility.Multiply((-1698596379), (-1555418321))), (Unit)(attacker));
					FP fP5 = NumericComponentSystem.CalcExpression((EExpression)(ExprUtility.Xor((-2121671537), (-2121671549))), (Unit)(attacker));
					FP fP6 = NumericComponentSystem.CalcExpression((EExpression)(8), (Unit)(defender));
					FP fP7 = NumericComponentSystem.CalcExpression((EExpression)(9), (Unit)(defender));
					BattleRoundTableDebugSystem.ApplySuppressedProbabilities((EBattleRoundTableDebugResultMask)(((byte)eBattleRoundTableDebugResultMask)), ref *(FP*)((UIntPtr)(&fP4)), ref *(FP*)((UIntPtr)(&fP5)), ref *(FP*)((UIntPtr)(&fP6)), ref *(FP*)((UIntPtr)(&fP7)));
					Log.LogState((LogKey.DamageKey), (((byte)(0))) != 0, (string)("\nAtk:"), (((Unit)(attacker)).Id), (tuple2), (string)(" Def:"), (((Unit)(defender)).Id), (tuple));
					FP fP8 = ((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(110));
					FP fP9 = ((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(116));
					FP fP10 = ((NumericComponent)(numericComponent4)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-1283068237), (-1515113008))));
					FP fP11 = ((NumericComponent)(numericComponent4)).GetFinalValue((ENumericId)(114));
					FP fP12 = (TSMath.Clamp01((fP4))) - (CombatRoundTableCalculator.ValueToProbability((fP8), (combatRoundTableSettings)));
					FP fP13 = (TSMath.Clamp01((fP5))) - (CombatRoundTableCalculator.ValueToProbability((fP9), (combatRoundTableSettings)));
					FP fP14 = (TSMath.Clamp01((fP6))) - (CombatRoundTableCalculator.ValueToProbability((fP10), (combatRoundTableSettings)));
					FP fP15 = (TSMath.Clamp01((fP7))) - (CombatRoundTableCalculator.ValueToProbability((fP11), (combatRoundTableSettings)));
					combatRoundTableResult = CombatRoundTableCalculator.Calculate((combatRoundTableSettings), (fP8), (fP9), (fP10), (fP11), (fP12), (fP13), (fP14), (fP15));
					Log.LogStateAppend((string)("\n有效值 会心:"), (combatRoundTableResult.EffectiveFocusValue), (string)(" 破招:"), (combatRoundTableResult.EffectiveCrushValue), (string)(" 闪避:"), (combatRoundTableResult.EffectiveDodgeValue), (string)(" 格挡:"), (combatRoundTableResult.EffectiveBlockValue));
					Log.LogStateAppend((string)("\n圆桌率 会心:"), (combatRoundTableResult.FocusProbability), (string)(" 破招:"), (combatRoundTableResult.CrushProbability), (string)(" 闪避:"), (combatRoundTableResult.DodgeProbability), (string)(" 格挡:"), (combatRoundTableResult.BlockProbability));
					Log.LogStateAppend((string)(" 普通:"), (((CombatRoundTableResult*)((nint)(&combatRoundTableResult)))->HitProbability));
					CombatFirstRollProbabilities combatFirstRollProbabilities = CombatRoundTableCalculator.ApplySpecialDebt((((CombatRoundTableResult*)((nint)(&combatRoundTableResult)))->AttackProbability), (((CombatRoundTableResult*)((nint)(&combatRoundTableResult)))->DefenseProbability), (numericComponent2.RoundTableSpecialDebt), (combatRoundTableSettings));
					Log.LogStateAppend((string)("\n首次Roll欠账:"), (numericComponent2.RoundTableSpecialDebt), (string)(" 普通:"), (combatFirstRollProbabilities.HitProbability), (string)(" 特殊攻击:"), (combatFirstRollProbabilities.AttackProbability), (string)(" 特殊防守:"), (combatFirstRollProbabilities.DefenseProbability));
					TSRandom tSRandom3 = tSRandom2;
					TraceRt.Rand((ExprUtility.Add((349228882), (-236044457))));
					eAttackResultGroup = (EAttackResultGroup)CombatRoundTableCalculator.ChooseWeightedIndex((((TSRandom)(tSRandom3)).NextFP()), (combatFirstRollProbabilities.HitProbability), (combatFirstRollProbabilities.AttackProbability), (combatFirstRollProbabilities.DefenseProbability));
					num = ((eAttackResultGroup == (EAttackResultGroup)(1)) ? 1 : 23);
					continue;
				}
				case 23:
					num5 = ((eAttackResultGroup == (EAttackResultGroup)2) ? 1 : 0);
					goto IL_0b37;
				case 28:
					list5.Clear();
					if (actionTags != null)
					{
						num = 15;
						continue;
					}
					goto IL_0a7d;
				case 26:
					if (((BattleScriptComponent)(battleScriptComponent)).bFake)
					{
						num = 19;
						continue;
					}
					goto IL_0ade;
				case 5:
					numericComponent3.RoundTableSpecialDebt = fP3;
					Log.LogStateAppend((string)(" 更新后欠账:"), (numericComponent2.RoundTableSpecialDebt));
					num = ((eAttackResultGroup == (EAttackResultGroup)(1)) ? 7 : 10);
					continue;
				case 9:
				{
					fP = CombatRoundTableCalculator.CalculateAdvantageRate((combatRoundTableSettings), (((NumericComponent)(numericComponent4)).GetFinalValue((ENumericId)(179))), (((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(182))));
					combatGroupProbabilities = CombatRoundTableCalculator.ApplyAdvantageWeight((combatRoundTableResult.DodgeProbability), (combatRoundTableResult.BlockProbability), (((tuple.Item1 == (EAttackResult)2) ? ((byte)1) : ((byte)0))) != 0, (((tuple.Item1 == (EAttackResult)3) ? ((byte)1) : ((byte)0))) != 0, (fP));
					TSRandom tSRandom = tSRandom2;
					TraceRt.Rand((302857841));
					num3 = ((CombatRoundTableCalculator.ChooseWeightedIndex((((TSRandom)(tSRandom)).NextFP()), (combatGroupProbabilities.FirstProbability), (combatGroupProbabilities.SecondProbability)) != 0) ? 3 : 2);
					num = 24;
					continue;
				}
				case 0:
					list4.AddRange(list3);
					goto IL_0a7d;
				case 13:
				{
					bool flag = (byte)num6 != 0;
					numericComponent = numericComponent2;
					fP2 = CombatRoundTableCalculator.UpdateSpecialDebt((numericComponent2.RoundTableSpecialDebt), (((CombatRoundTableResult*)((nint)(&combatRoundTableResult)))->SpecialProbability), ((flag ? ((byte)1) : ((byte)0))) != 0);
					if (TraceRt.On)
					{
						fP3 = fP2;
						numericComponent3 = numericComponent;
						num = 12;
						continue;
					}
					goto IL_0b55;
				}
				case 1:
					num5 = 1;
					goto IL_0b37;
				case 21:
					battleScriptComponent = ((Entity)(((Entity)(defender)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 26;
						continue;
					}
					goto IL_0ade;
				case 17:
				{
					EAttackResult result;
					((AttackComponent)(attackComponent)).AttackResult = (EAttackResult)((int)(result = ((TeamEntity)(teamEntity)).ResolveFakeAttackResult()));
					return result;
				}
				case 15:
					list = ((AttackComponent)(attackComponent)).curResultActionTag;
					list2 = actionTags;
					if (TraceRt.On)
					{
						list3 = list2;
						list4 = list;
						num = 6;
						continue;
					}
					goto IL_0b27;
				case 16:
					num4 = 4;
					goto IL_0b65;
				case 4:
				{
					Log.LogState((LogKey.DamageKey), (((byte)(0))) != 0, (string)("\nAtk:"), (((Unit)(attacker)).Id), (string)(" Def:"), (((Unit)(defender)).Id), (string)("直伤"));
					EAttackResult result;
					((AttackComponent)(attackComponent)).AttackResult = (EAttackResult)((int)(result = (EAttackResult)6));
					return result;
				}
				case 10:
					num = ((eAttackResultGroup == (EAttackResultGroup)2) ? 9 : 14);
					continue;
				case 3:
					{
						eAttackResult = BattleTestSession.Result((Unit)(attacker), (Unit)(defender), (EAttackResult)((int)eAttackResult));
						EAttackResult eAttackResult2 = eAttackResult;
						Entity entity = attacker;
						long num2 = BattleTestSession.AttackId((Unit)(attacker), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						string text = eAttackResult.ToString();
						BattleTestSession.Emit((Entity)(defender), (string)("combat.result"), ((int)eAttackResult2), (default), (Entity)(entity), (ExprUtility.Multiply((-1691519837), (0))), (num2), (default), (default), (string)(text));
						NumericComponentSystem.SetExpressionResult((EExpression)(11), (Unit)(attacker), (((eAttackResult == (EAttackResult)(4)) ? ((byte)1) : ((byte)0))) != 0);
						NumericComponentSystem.SetExpressionResult((EExpression)(12), (Unit)(attacker), (((eAttackResult == (EAttackResult)5) ? ((byte)1) : ((byte)0))) != 0);
						NumericComponentSystem.SetExpressionResult((EExpression)(8), (Unit)(defender), (((eAttackResult == (EAttackResult)2) ? ((byte)1) : ((byte)0))) != 0);
						NumericComponentSystem.SetExpressionResult((EExpression)(9), (Unit)(defender), (((eAttackResult == (EAttackResult)3) ? ((byte)1) : ((byte)0))) != 0);
						Log.LogStateAppend((string)("result:"), (EAttackResult)((int)eAttackResult), (string)("\n"));
						Log.LogBattleInfo((BattleLogTag)(ExprUtility.Add((-225272162), (225272183))), (string)(Log.GetLogState((LogKey.DamageKey))));
						EAttackResult result;
						((AttackComponent)(attackComponent)).AttackResult = (EAttackResult)((int)(result = eAttackResult));
						return result;
					}
					IL_02e0:
					num = 3;
					continue;
					IL_0b27:
					list3 = list2;
					list4 = list;
					num = 0;
					continue;
					IL_0b55:
					fP3 = fP2;
					numericComponent3 = numericComponent;
					num = 5;
					continue;
					IL_0a7d:
					num = 20;
					continue;
					IL_0b37:
					num6 = num5;
					num = 13;
					continue;
					IL_0ade:
					num = 25;
					continue;
					IL_0b65:
					num8 = num4;
					num = 11;
					continue;
					IL_0b09:
					list5 = list6;
					num = 28;
					continue;
				}
				break;
			}
			TraceRt.E1((328056733), (isUnAvoid ? 1 : 0));
			goto IL_0136;
		}

		public unsafe static bool TryApplyRoundTableDebugResult(this BattleComponent self, Unit attacker, Unit defender, AttackComponent attackComp, out EAttackResult result, out EBattleRoundTableDebugResultMask suppressedResults)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0212;
			IL_0212:
			num = 10;
			goto IL_000c;
			IL_000c:
			bool flag5 = default;
			int num6 = default;
			TeamEntity teamEntity = default;
			TeamEntity teamEntity2 = default;
			int num4 = default;
			EAttackResult eAttackResult = default;
			bool flag = default;
			bool flag2 = default;
			bool flag3 = default;
			bool flag4 = default;
			int num5 = default;
			BattleTestSession battleTestSession = default;
			while (true)
			{
				int num2;
				int num7;
				int num3;
				switch (num)
				{
				case 1:
					flag5 = (byte)num6 != 0;
					num = ((teamEntity == null) ? 15 : 6);
					continue;
				case 6:
					num2 = (((TeamEntity)(teamEntity)).IsHumanTeam() ? 1 : 0);
					goto IL_02d0;
				case 2:
					return (byte)(0) != 0;
				case 13:
					teamEntity2 = ((Entity)(attacker)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
					teamEntity = ((Entity)(defender)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
					num = ((teamEntity2 == null) ? 7 : 8);
					continue;
				case 14:
				{
					bool flag6 = (byte)num4 != 0;
					suppressedResults = ((BattleRoundTableDebugState)(self.RoundTableDebug)).GetApplicableSuppressedResults(((flag5 ? ((byte)1) : ((byte)0))) != 0, ((flag6 ? ((byte)1) : ((byte)0))) != 0);
					eAttackResult = ((AttackComponent)(attackComp)).AttackResult;
					num = ((!BattleRoundTableDebugSystem.TryApplyResult(in *(BattleRoundTableDebugState*)((UIntPtr)Unsafe.AsPointer(ref self.RoundTableDebug)), ((flag5 ? ((byte)1) : ((byte)0))) != 0, ((flag6 ? ((byte)1) : ((byte)0))) != 0, ref *(EAttackResult*)((UIntPtr)(&eAttackResult)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag4)))) ? 4 : 9);
					continue;
				}
				case 8:
					num7 = (((TeamEntity)(teamEntity2)).IsHumanTeam() ? 1 : 0);
					goto IL_02c2;
				case 5:
					num3 = 0;
					goto IL_02b4;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02c2;
				case 0:
					if (num5 == 0)
					{
						num = 3;
						continue;
					}
					goto IL_006c;
				case 15:
					num2 = 0;
					goto IL_02d0;
				case 10:
				{
					result = (EAttackResult)ExprUtility.Multiply((-1691519837), (0));
					suppressedResults = (EBattleRoundTableDebugResultMask)(0);
					BattleTestSession battleTestSession2 = BattleTestSession.Current;
					if (battleTestSession2 == null)
					{
						battleTestSession = battleTestSession2;
						num = 5;
					}
					else
					{
						battleTestSession = battleTestSession2;
						num = 11;
					}
					continue;
				}
				case 11:
					num3 = (((BattleTestSession)(battleTestSession)).Owns((Entity)(attacker)) ? 1 : 0);
					goto IL_02b4;
				case 3:
					if (((BattleRoundTableDebugState)(self.RoundTableDebug)).HasOverride)
					{
						num = 13;
						continue;
					}
					goto IL_006c;
				case 9:
					{
						result = eAttackResult;
						((AttackComponent)(attackComp)).AttackResult = (EAttackResult)((int)result);
						NumericComponentSystem.SetExpressionResult((EExpression)(ExprUtility.Multiply((-1698596379), (-1555418321))), (Unit)(attacker), ((flag ? ((byte)1) : ((byte)0))) != 0);
						NumericComponentSystem.SetExpressionResult((EExpression)(12), (Unit)(attacker), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
						NumericComponentSystem.SetExpressionResult((EExpression)(8), (Unit)(defender), ((flag3 ? ((byte)1) : ((byte)0))) != 0);
						NumericComponentSystem.SetExpressionResult((EExpression)(9), (Unit)(defender), ((flag4 ? ((byte)1) : ((byte)0))) != 0);
						return (byte)(1) != 0;
					}
					IL_02d0:
					num4 = num2;
					num = 14;
					continue;
					IL_006c:
					num = 2;
					continue;
					IL_02b4:
					num5 = num3;
					num = 0;
					continue;
					IL_02c2:
					num6 = num7;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((377924671));
			goto IL_0212;
		}

		public static void ProcessAttackTest(this BattleComponent self, List<Unit> units)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				List<Unit>.Enumerator enumerator = units.GetEnumerator();
				try
				{
					Unit current2 = default;
					Unit current = default;
					FSMComponent fSMComponent = default;
					bool flag = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!((Entity)(current2)).IsDisposed)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (((Unit)(current2)).Group != 0)
								{
									num = 1;
									continue;
								}
								break;
							default:
								current2 = enumerator.Current;
								if (current2 != null)
								{
									num = 3;
									continue;
								}
								break;
							case 1:
								if (!((Unit)(current2)).Pause)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
							{
								List<Unit>.Enumerator enumerator2 = units.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0227:
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 9:
												if (((Unit)(current)).Type != (EEntityType)3)
												{
													num = 0;
													continue;
												}
												break;
											case 2:
												if (((Unit)(current)).Group != 0)
												{
													num = 7;
													continue;
												}
												break;
											case 1:
												fSMComponent = ((Entity)(current)).GetComponent<FSMComponent>();
												flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
												if (fSMComponent != null)
												{
													num = 5;
													continue;
												}
												goto IL_0266;
											case 7:
												if (((Unit)(current)).Group != ((Unit)(current2)).Group)
												{
													num = 1;
													continue;
												}
												break;
											case 10:
												if (!((Unit)(current)).Pause)
												{
													num = 2;
													continue;
												}
												break;
											case 13:
												if (!((Entity)(current)).IsDisposed)
												{
													num = 8;
													continue;
												}
												break;
											case 12:
												((BattleComponent)(self)).ProcessAttack((Unit)(current2), (Unit)(current), ((flag ? ((byte)1) : ((byte)0))) != 0);
												break;
											case 3:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_0108;
												}
												num = 4;
												continue;
											case 8:
												if (((Unit)(current)).Group != 0)
												{
													num = 10;
													continue;
												}
												break;
											case 6:
												flag = (byte)(0) != 0;
												goto IL_0266;
											case 11:
												if (!BattleUtil.CanAttack((Unit)(current2)))
												{
													num = 6;
													continue;
												}
												goto IL_0266;
											default:
												current = enumerator2.Current;
												if (current2 != current)
												{
													num = 9;
													continue;
												}
												break;
											case 5:
												if (!((FSMComponent)(fSMComponent)).CantBreak)
												{
													num = 11;
													continue;
												}
												goto IL_0266;
											case 0:
												{
													if (((Unit)(current)).Type != (EEntityType)2 && current != null)
													{
														num = 13;
														continue;
													}
													break;
												}
												IL_0266:
												num = 12;
												continue;
											}
											goto IL_0227;
											continue;
											end_IL_0108:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								break;
							}
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((1329260714 ^ 0x44B418CB));
			goto IL_0023;
		}

		public unsafe static void ProcessAttack(this BattleComponent self, Unit attacker, Unit defender, bool bCanAttack)
		{
			int num;
			if (TraceRt.On)
			{
				num = 22;
				goto IL_000c;
			}
			goto IL_057e;
			IL_057e:
			num = 31;
			goto IL_000c;
			IL_000c:
			BattleComponent.CachedParams cachedParams13 = default;
			AttackComponent attackComponent2 = default;
			BattleComponent.CachedParams cachedParams14 = default;
			Unit unit4 = default;
			int num7 = default;
			bool flag6 = default;
			bool flag5 = default;
			bool flag2 = default;
			EInputKey eInputKey = default;
			bool flag = default;
			bool flag3 = default;
			bool flag7 = default;
			bool flag8 = default;
			TeamEntity teamEntity = default;
			int num3 = default;
			int num2 = default;
			ColliderComponent colliderComponent = default;
			ColliderComponent colliderComponent2 = default;
			BattleComponent.CachedParams cachedParams21 = default;
			int num10 = default;
			int num18 = default;
			bool flag4 = default;
			CSubSkillParam cSubSkillParam = default;
			int num5 = default;
			Unit unit = default;
			BattleComponent.CachedParams cachedParams = default;
			BattleComponent.CachedParams cachedParams9 = default;
			CSubSkill cSubSkill2 = default;
			FSMComponent fSMComponent3 = default;
			BattleComponent.CachedParams cachedParams11 = default;
			FP fP2 = default;
			FP fP4 = default;
			int num19 = default;
			int num14 = default;
			SkillComponent skillComponent = default;
			SkillGraph skillGraph2 = default;
			BattleComponent.CachedParams cachedParams17 = default;
			BattleComponent.CachedParams cachedParams6 = default;
			HurtComponent hurtComponent2 = default;
			NumericComponent numericComponent = default;
			BattleComponent.CachedParams cachedParams4 = default;
			BattleComponent.CachedParams cachedParams19 = default;
			int num12 = default;
			BattleComponent.CachedParams cachedParams3 = default;
			Unit unit3 = default;
			while (true)
			{
				BattleComponent.CachedParams cachedParams12;
				AttackComponent attackComponent;
				BattleComponent.CachedParams cachedParams20;
				Unit unit6;
				int num6;
				int num4;
				int num15;
				BattleComponent.CachedParams cachedParams22;
				ColliderComponent colliderComponent3;
				int num17;
				int num8;
				BattleComponent.CachedParams cachedParams15;
				Unit unit5;
				int num9;
				BattleComponent.CachedParams cachedParams10;
				FSMComponent fSMComponent2;
				FP fP3;
				int num16;
				int num13;
				BattleComponent.CachedParams cachedParams16;
				SkillGraph skillGraph;
				BattleComponent.CachedParams cachedParams7;
				NumericComponent numericComponent2;
				BattleComponent.CachedParams cachedParams18;
				int num11;
				BattleComponent.CachedParams cachedParams5;
				HurtComponent hurtComponent;
				BattleComponent.CachedParams cachedParams8;
				CSubSkill cSubSkill;
				BattleComponent.CachedParams cachedParams2;
				Unit unit2;
				switch (num)
				{
				case 43:
					cachedParams12 = cachedParams13;
					attackComponent = attackComponent2;
					TraceRt.WO((attackComponent), (447260016));
					goto IL_09fb;
				case 53:
					cachedParams20 = cachedParams14;
					unit6 = unit4;
					TraceRt.WO((unit6), (351457712));
					goto IL_099b;
				case 9:
					num6 = num7;
					flag6 = ((BattleComponent)(self)).ProcessHit(((flag5 ? ((byte)1) : ((byte)0))) != 0, ref *(bool*)((UIntPtr)(&flag2)), ref *(EInputKey*)((UIntPtr)(&eInputKey)), ref *(bool*)((UIntPtr)(&flag)), ((flag3 ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0b95;
				case 49:
					flag7 = (byte)(0) != 0;
					flag8 = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					flag6 = (byte)(0) != 0;
					num4 = (((BattleComponent)(self)).ProcessFakeAttack(ref *(bool*)((UIntPtr)(&flag2)), ref *(EInputKey*)((UIntPtr)(&eInputKey))) ? 1 : 0);
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(self.CP.defender));
					if (bCanAttack)
					{
						num3 = num4;
						num = 41;
						continue;
					}
					goto IL_0b6b;
				case 11:
					num15 = num2;
					((ColliderComponent)(colliderComponent)).SetLastCollideHitResult((EColliderCheckType)(0), (((byte)(1))) != 0);
					goto IL_0c05;
				case 30:
					cachedParams13.attackComp = attackComponent2;
					cachedParams22 = self.CP;
					colliderComponent3 = ((Entity)(self.CP.attacker)).GetComponent<ColliderComponent>();
					if (TraceRt.On)
					{
						colliderComponent2 = colliderComponent3;
						cachedParams21 = cachedParams22;
						num = 2;
						continue;
					}
					goto IL_0a1b;
				case 42:
					num17 = num10;
					if (flag7)
					{
						num18 = num17;
						num = 38;
						continue;
					}
					goto IL_0bcd;
				case 15:
					num8 = num3;
					flag4 = flag5;
					cSubSkillParam = ((CSubSkill)(self.CP.subskillConfig)).Param2;
					if (cSubSkillParam != null)
					{
						num5 = num8;
						num = 51;
						continue;
					}
					goto IL_0b5d;
				case 28:
					if (((AttackComponent)(self.CP.attackComp)).AttackResult != (EAttackResult)3)
					{
						return;
					}
					goto IL_0723;
				case 41:
					num4 = num3;
					flag7 = ((BattleComponent)(self)).ProcessPerform(ref *(bool*)((UIntPtr)(&flag2)), ref *(EInputKey*)((UIntPtr)(&eInputKey)));
					if (!flag7)
					{
						num3 = num4;
						num = 13;
						continue;
					}
					goto IL_0b6b;
				case 52:
					cachedParams14.attacker = unit4;
					cachedParams15 = self.CP;
					unit5 = defender;
					if (TraceRt.On)
					{
						unit = unit5;
						cachedParams = cachedParams15;
						num = 39;
						continue;
					}
					goto IL_09bb;
				case 20:
					if (num2 != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0717;
				case 35:
					((TeamEntity)(teamEntity)).DefStart((((AttackComponent)(self.CP.attackComp)).Turn));
					goto IL_0566;
				case 44:
					num9 = num7;
					colliderComponent = ((Entity)(self.CP.attacker)).GetComponent<ColliderComponent>();
					if (flag3)
					{
						num10 = num9;
						num = 1;
						continue;
					}
					goto IL_0bb1;
				case 18:
					((ColliderComponent)(colliderComponent)).SetLastCollideHitResult((EColliderCheckType)(4), (((byte)(1))) != 0);
					goto IL_0717;
				case 32:
					cachedParams9.subskillConfig = cSubSkill2;
					cachedParams10 = self.CP;
					fSMComponent2 = ((Entity)(defender)).GetComponent<FSMComponent>();
					if (TraceRt.On)
					{
						fSMComponent3 = fSMComponent2;
						cachedParams11 = cachedParams10;
						num = 26;
						continue;
					}
					goto IL_0a9b;
				case 34:
					fP3 = fP2;
					num16 = 90;
					goto IL_0b07;
				case 10:
					if (ExprUtility.Or(((flag3 | flag7 | flag8) ? 1 : 0), (flag6 ? 1 : 0)) != 0 && teamEntity != null)
					{
						num = 35;
						continue;
					}
					goto IL_0566;
				case 21:
					flag5 = (fP4) < ((num19));
					if (!bCanAttack)
					{
						num = 28;
						continue;
					}
					goto IL_0723;
				case 8:
					num6 = num3;
					if (!flag8)
					{
						num7 = num6;
						num = 46;
						continue;
					}
					goto IL_0b95;
				case 13:
					num4 = num3;
					flag8 = ((BattleComponent)(self)).ProcessDodge(ref *(bool*)((UIntPtr)(&flag2)), ref *(EInputKey*)((UIntPtr)(&eInputKey)));
					if (!flag8)
					{
						num3 = num4;
						num = 15;
						continue;
					}
					goto IL_0b6b;
				case 31:
					flag2 = (byte)(0) != 0;
					eInputKey = (EInputKey)(20000);
					flag = (bCanAttack ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					cachedParams20 = self.CP;
					unit6 = attacker;
					if (TraceRt.On)
					{
						unit4 = unit6;
						cachedParams14 = cachedParams20;
						num = 53;
						continue;
					}
					goto IL_099b;
				case 2:
					cachedParams22 = cachedParams21;
					colliderComponent3 = colliderComponent2;
					TraceRt.WO((colliderComponent3), (114698659));
					goto IL_0a1b;
				case 48:
					num13 = num18;
					if (flag8)
					{
						num14 = num13;
						num = 3;
						continue;
					}
					goto IL_0be9;
				case 5:
					cachedParams21.colliderComp = colliderComponent2;
					skillComponent = ((Entity)(self.CP.attacker)).GetComponent<SkillComponent>();
					cachedParams16 = self.CP;
					skillGraph = ((SkillComponent)(skillComponent)).CurrentSkill;
					if (TraceRt.On)
					{
						skillGraph2 = skillGraph;
						cachedParams17 = cachedParams16;
						num = 27;
						continue;
					}
					goto IL_0a3b;
				case 38:
					num17 = num18;
					((BattleScriptComponent)(((Entity)(((Entity)(self.CP.defender)).Domain)).GetComponent<BattleScriptComponent>())).FreshAgainstMidPoint((Unit)(attacker), (Unit)(defender));
					((ColliderComponent)(colliderComponent)).SetLastCollideHitResult((EColliderCheckType)(3), (((byte)(1))) != 0);
					goto IL_0bcd;
				case 17:
					fP3 = fP2;
					num16 = 75;
					goto IL_0b07;
				case 29:
					num15 = num14;
					if (flag6)
					{
						num2 = num15;
						num = 11;
						continue;
					}
					goto IL_0c05;
				case 0:
					cachedParams6.defenderHurtComp = hurtComponent2;
					cachedParams7 = self.CP;
					numericComponent2 = ((Entity)(defender)).GetComponent<NumericComponent>();
					if (TraceRt.On)
					{
						numericComponent = numericComponent2;
						cachedParams4 = cachedParams7;
						num = 45;
						continue;
					}
					goto IL_0adb;
				case 3:
					num13 = num14;
					((ColliderComponent)(colliderComponent)).SetLastCollideHitResult((EColliderCheckType)(2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0be9;
				case 47:
					cachedParams18 = cachedParams19;
					num11 = TraceRt.WI((num12), (95385412));
					goto IL_0a5b;
				case 19:
					if (self.CP.defenderHurtComp == null)
					{
						return;
					}
					num = 49;
					continue;
				case 12:
					cachedParams11.defenderFSMComp = fSMComponent3;
					cachedParams5 = self.CP;
					hurtComponent = ((Entity)(defender)).GetComponent<HurtComponent>();
					if (TraceRt.On)
					{
						hurtComponent2 = hurtComponent;
						cachedParams6 = cachedParams5;
						num = 40;
						continue;
					}
					goto IL_0abb;
				case 25:
					num8 = num5;
					flag4 = (flag5 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					goto IL_0b5d;
				case 7:
					cachedParams19.attackerCurrentSkillIndex = num12;
					cachedParams8 = self.CP;
					cSubSkill = ((SkillComponent)(skillComponent)).SubSkillConfigClone;
					if (TraceRt.On)
					{
						cSubSkill2 = cSubSkill;
						cachedParams9 = cachedParams8;
						num = 50;
						continue;
					}
					goto IL_0a7b;
				case 37:
					HurtSystem.HurtMoveAndFreeze((Unit)(self.CP.attacker), (Unit)(self.CP.defender), (CSubSkill)(self.CP.subskillConfig));
					return;
				case 24:
					cachedParams17.attackerCurrentSkill = skillGraph2;
					cachedParams18 = self.CP;
					num11 = ((SkillComponent)(skillComponent)).CurrentSubSkillIndex;
					if (TraceRt.On)
					{
						num12 = num11;
						cachedParams19 = cachedParams18;
						num = 47;
						continue;
					}
					goto IL_0a5b;
				case 1:
					num9 = num10;
					((ColliderComponent)(colliderComponent)).SetLastCollideHitResult((EColliderCheckType)(1), (((byte)(1))) != 0);
					goto IL_0bb1;
				case 39:
					cachedParams15 = cachedParams;
					unit5 = unit;
					TraceRt.WO((unit5), (0x689DF4BD ^ 1899079383));
					goto IL_09bb;
				case 46:
					num6 = num7;
					if (((AttackComponent)(self.CP.attackComp)).AttackResult != (EAttackResult)2)
					{
						num7 = num6;
						num = 9;
						continue;
					}
					goto IL_0b95;
				case 6:
					cachedParams2 = cachedParams3;
					unit2 = unit3;
					TraceRt.WO((unit2), (394901669));
					goto IL_09db;
				case 51:
					num8 = num5;
					if ((((CSubSkillParam)(cSubSkillParam)).PowerXz) < ((0)))
					{
						num5 = num8;
						num = 25;
						continue;
					}
					goto IL_0b5d;
				case 27:
					cachedParams16 = cachedParams17;
					skillGraph = skillGraph2;
					TraceRt.WO((skillGraph), (296047539));
					goto IL_0a3b;
				case 16:
					((BattleComponent)(self)).ChangeFSMState((CSubSkill)(self.CP.subskillConfig), (EInputKey)((int)eInputKey), ((flag5 ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0414;
				case 33:
					cachedParams3.parentAttacker = unit3;
					cachedParams12 = self.CP;
					attackComponent = ((Entity)(self.CP.parentAttacker)).GetComponent<AttackComponent>();
					if (TraceRt.On)
					{
						attackComponent2 = attackComponent;
						cachedParams13 = cachedParams12;
						num = 43;
						continue;
					}
					goto IL_09fb;
				case 26:
					cachedParams10 = cachedParams11;
					fSMComponent2 = fSMComponent3;
					TraceRt.WO((fSMComponent2), (ExprUtility.Add((1397172634), (-1106018025))));
					goto IL_0a9b;
				case 36:
					num4 = num5;
					flag3 = ((BattleComponent)(self)).ProcessParry(((flag4 ? ((byte)1) : ((byte)0))) != 0, ref *(bool*)((UIntPtr)(&flag2)), ref *(EInputKey*)((UIntPtr)(&eInputKey)));
					goto IL_0b6b;
				case 50:
					cachedParams8 = cachedParams9;
					cSubSkill = cSubSkill2;
					TraceRt.WO((cSubSkill), (399061769));
					goto IL_0a7b;
				case 45:
					cachedParams7 = cachedParams4;
					numericComponent2 = numericComponent;
					TraceRt.WO((numericComponent2), (533282929));
					goto IL_0adb;
				case 40:
					cachedParams5 = cachedParams6;
					hurtComponent = hurtComponent2;
					TraceRt.WO((hurtComponent), (209954579));
					goto IL_0abb;
				case 23:
				{
					cachedParams4.defenderNumericComp = numericComponent;
					FP fP = TSVector.Angle((((Unit)(self.CP.defender)).Forward), (((Unit)(self.CP.attacker)).Forward));
					FSMComponent fSMComponent = ((Entity)(self.CP.defender)).GetComponent<FSMComponent>();
					if (((FSMComponent)(fSMComponent)).CurrentLeafStateTag() != (cfg.action.EActionType)13)
					{
						fP2 = fP;
						num = 34;
					}
					else
					{
						fP2 = fP;
						num = 17;
					}
					continue;
				}
				case 14:
					cachedParams.defender = unit;
					cachedParams2 = self.CP;
					unit2 = ((Unit)(attacker)).RootUnit;
					if (TraceRt.On)
					{
						unit3 = unit2;
						cachedParams3 = cachedParams2;
						num = 6;
						continue;
					}
					goto IL_09db;
				case 4:
					{
						if (((flag ? 1 : 0) == 0) & flag2)
						{
							num = 16;
							continue;
						}
						goto IL_0414;
					}
					IL_0566:
					num = 4;
					continue;
					IL_0b6b:
					num3 = num4;
					num = 8;
					continue;
					IL_0717:
					num = 10;
					continue;
					IL_0414:
					if (flag6)
					{
						num = 37;
						continue;
					}
					return;
					IL_09bb:
					unit = unit5;
					cachedParams = cachedParams15;
					num = 14;
					continue;
					IL_09db:
					unit3 = unit2;
					cachedParams3 = cachedParams2;
					num = 33;
					continue;
					IL_0b95:
					num7 = num6;
					num = 44;
					continue;
					IL_0a7b:
					cSubSkill2 = cSubSkill;
					cachedParams9 = cachedParams8;
					num = 32;
					continue;
					IL_0723:
					num = 19;
					continue;
					IL_0abb:
					hurtComponent2 = hurtComponent;
					cachedParams6 = cachedParams5;
					num = 0;
					continue;
					IL_0a5b:
					num12 = num11;
					cachedParams19 = cachedParams18;
					num = 7;
					continue;
					IL_0adb:
					numericComponent = numericComponent2;
					cachedParams4 = cachedParams7;
					num = 23;
					continue;
					IL_0b5d:
					num5 = num8;
					num = 36;
					continue;
					IL_0a3b:
					skillGraph2 = skillGraph;
					cachedParams17 = cachedParams16;
					num = 24;
					continue;
					IL_099b:
					unit4 = unit6;
					cachedParams14 = cachedParams20;
					num = 52;
					continue;
					IL_0be9:
					num14 = num13;
					num = 29;
					continue;
					IL_0bcd:
					num18 = num17;
					num = 48;
					continue;
					IL_0a1b:
					colliderComponent2 = colliderComponent3;
					cachedParams21 = cachedParams22;
					num = 5;
					continue;
					IL_0c05:
					num2 = num15;
					num = 20;
					continue;
					IL_0b07:
					num19 = num16;
					fP4 = fP3;
					num = 21;
					continue;
					IL_0a9b:
					fSMComponent3 = fSMComponent2;
					cachedParams11 = cachedParams10;
					num = 12;
					continue;
					IL_09fb:
					attackComponent2 = attackComponent;
					cachedParams13 = cachedParams12;
					num = 30;
					continue;
					IL_0bb1:
					num10 = num9;
					num = 42;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((-290941706), (-338778533))), (bCanAttack ? 1 : 0));
			goto IL_057e;
		}

		public static bool ProcessPerform(this BattleComponent self, ref bool changeState, ref EInputKey stateEventName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 20;
				goto IL_000b;
			}
			goto IL_011e;
			IL_011e:
			num = 13;
			goto IL_000b;
			IL_000b:
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_ColliderHit reference4 = default;
			Unit unit3 = default;
			EventDispatcherComponent eventDispatcherComponent9 = default;
			ref Evt_ColliderHit reference9 = default;
			Unit unit4 = default;
			List<Unit> list2 = default;
			Unit unit6 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			ref Evt_ColliderHit reference5 = default;
			int defenderId = default;
			Evt_ColliderHit evt_ColliderHit = default;
			Unit unit2 = default;
			ref Evt_ColliderHit reference7 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			BattleScriptComponent battleScriptComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent16 = default;
			ref Evt_ColliderHit reference12 = default;
			int defenderId2 = default;
			EventDispatcherComponent eventDispatcherComponent14 = default;
			ref Evt_ColliderHit reference11 = default;
			int attackerId2 = default;
			EventDispatcherComponent eventDispatcherComponent13 = default;
			ref Evt_ColliderHit reference10 = default;
			int attackerId = default;
			Unit unit = default;
			ref Evt_ColliderHit reference2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent3;
				ref Evt_ColliderHit reference3;
				int num3;
				EventDispatcherComponent eventDispatcherComponent8;
				ref Evt_ColliderHit reference8;
				int num5;
				List<Unit> list;
				Unit unit5;
				EventDispatcherComponent eventDispatcherComponent6;
				ref Evt_ColliderHit reference6;
				int num4;
				EventDispatcherComponent eventDispatcherComponent;
				ref Evt_ColliderHit reference;
				int num2;
				switch (num)
				{
				case 17:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference3 = ref reference4;
					num3 = ((Unit)(unit3)).LogicId;
					goto IL_0532;
				case 16:
					eventDispatcherComponent8 = eventDispatcherComponent9;
					reference8 = ref reference9;
					num5 = ((Unit)(unit4)).LogicId;
					goto IL_0499;
				case 12:
					list = list2;
					unit5 = unit6;
					TraceRt.WS((261294086));
					goto IL_0450;
				case 6:
					changeState = (byte)(1) != 0;
					stateEventName = (EInputKey)ExprUtility.Xor((886044102), (886044123));
					list = ((ColliderComponent)(self.CP.colliderComp)).ParryAttackedEnemies;
					unit5 = self.CP.defender;
					if (TraceRt.On)
					{
						unit6 = unit5;
						list2 = list;
						num = 12;
						continue;
					}
					goto IL_0450;
				case 10:
					num = 19;
					continue;
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent10 = eventDispatcherComponent5;
					reference5.DefenderId = defenderId;
					((EventDispatcherComponent)(eventDispatcherComponent10)).FireEvent((evt_ColliderHit));
					EventDispatcherComponent eventDispatcherComponent11 = ((Entity)(self.CP.defender)).GetComponent<EventDispatcherComponent>();
					evt_ColliderHit = new Evt_ColliderHit
					{
						ColliderCheckType = (EColliderCheckType)3,
						Attacker = self.CP.attacker
					};
					Unit attacker = self.CP.attacker;
					if (attacker == null)
					{
						unit2 = attacker;
						reference7 = ref evt_ColliderHit;
						eventDispatcherComponent7 = eventDispatcherComponent11;
						num = 4;
					}
					else
					{
						unit2 = attacker;
						reference7 = ref evt_ColliderHit;
						eventDispatcherComponent7 = eventDispatcherComponent11;
						num = 1;
					}
					continue;
				}
				case 15:
					eventDispatcherComponent8 = eventDispatcherComponent9;
					reference8 = ref reference9;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0499;
				case 8:
					((BattleScriptComponent)(battleScriptComponent2)).RecordAgainstHit((((AttackComponent)(self.CP.attackComp)).Turn), (Unit)(self.CP.parentAttacker), (Unit)(((Unit)(self.CP.defender)).RootUnit));
					goto case 10;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent18 = eventDispatcherComponent16;
					reference12.DefenderId = defenderId2;
					((EventDispatcherComponent)(eventDispatcherComponent18)).FireEvent((evt_ColliderHit));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				case 7:
				{
					EventDispatcherComponent eventDispatcherComponent17 = eventDispatcherComponent14;
					reference11.AttackerId = attackerId2;
					evt_ColliderHit.Defender = self.CP.defender;
					Unit defender2 = self.CP.defender;
					if (defender2 == null)
					{
						unit3 = defender2;
						reference4 = ref evt_ColliderHit;
						eventDispatcherComponent4 = eventDispatcherComponent17;
						num = 9;
					}
					else
					{
						unit3 = defender2;
						reference4 = ref evt_ColliderHit;
						eventDispatcherComponent4 = eventDispatcherComponent17;
						num = 17;
					}
					continue;
				}
				case 5:
				{
					list2.Add(unit6);
					BattleScriptComponent battleScriptComponent = ((Entity)(self.CP.parentAttacker)).GetBattleScriptComponent();
					if (battleScriptComponent == null)
					{
						battleScriptComponent2 = battleScriptComponent;
						num = 10;
					}
					else
					{
						battleScriptComponent2 = battleScriptComponent;
						num = 8;
					}
					continue;
				}
				case 19:
				{
					Log.Info((string)(ZString.Format((string)("{0}{1} perform attack {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					EventDispatcherComponent eventDispatcherComponent15 = ((Entity)(self.CP.attacker)).GetComponent<EventDispatcherComponent>();
					evt_ColliderHit = new Evt_ColliderHit
					{
						ColliderCheckType = (EColliderCheckType)3,
						Attacker = self.CP.attacker
					};
					Unit attacker2 = self.CP.attacker;
					if (attacker2 == null)
					{
						unit4 = attacker2;
						reference9 = ref evt_ColliderHit;
						eventDispatcherComponent9 = eventDispatcherComponent15;
						num = 15;
					}
					else
					{
						unit4 = attacker2;
						reference9 = ref evt_ColliderHit;
						eventDispatcherComponent9 = eventDispatcherComponent15;
						num = 16;
					}
					continue;
				}
				case 1:
					eventDispatcherComponent6 = eventDispatcherComponent7;
					reference6 = ref reference7;
					num4 = ((Unit)(unit2)).LogicId;
					goto IL_04ff;
				case 18:
				{
					EventDispatcherComponent eventDispatcherComponent12 = eventDispatcherComponent13;
					reference10.AttackerId = attackerId;
					evt_ColliderHit.Defender = self.CP.defender;
					Unit defender = self.CP.defender;
					if (defender == null)
					{
						unit = defender;
						reference2 = ref evt_ColliderHit;
						eventDispatcherComponent2 = eventDispatcherComponent12;
						num = 0;
					}
					else
					{
						unit = defender;
						reference2 = ref evt_ColliderHit;
						eventDispatcherComponent2 = eventDispatcherComponent12;
						num = 11;
					}
					continue;
				}
				case 13:
					num = ((!((ColliderComponent)(self.CP.colliderComp)).CanPerformAttack((Unit)(self.CP.defender))) ? 14 : 6);
					continue;
				case 4:
					eventDispatcherComponent6 = eventDispatcherComponent7;
					reference6 = ref reference7;
					num4 = 0;
					goto IL_04ff;
				case 0:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference = ref reference2;
					num2 = 0;
					goto IL_04cc;
				case 9:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference3 = ref reference4;
					num3 = 0;
					goto IL_0532;
				case 11:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference = ref reference2;
					num2 = ((Unit)(unit)).LogicId;
					goto IL_04cc;
				case 14:
					{
						return (byte)(0) != 0;
					}
					IL_04cc:
					defenderId = num2;
					reference5 = ref reference;
					eventDispatcherComponent5 = eventDispatcherComponent;
					num = 2;
					continue;
					IL_0499:
					attackerId = num5;
					reference10 = ref reference8;
					eventDispatcherComponent13 = eventDispatcherComponent8;
					num = 18;
					continue;
					IL_04ff:
					attackerId2 = num4;
					reference11 = ref reference6;
					eventDispatcherComponent14 = eventDispatcherComponent6;
					num = 7;
					continue;
					IL_0532:
					defenderId2 = num3;
					reference12 = ref reference3;
					eventDispatcherComponent16 = eventDispatcherComponent3;
					num = 3;
					continue;
					IL_0450:
					unit6 = unit5;
					list2 = list;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((518650195));
			goto IL_011e;
		}

		public static bool ProcessFakeAttack(this BattleComponent self, ref bool changeState, ref EInputKey stateEventName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0363;
			IL_0363:
			num = 2;
			goto IL_000b;
			IL_000b:
			EventDispatcherComponent eventDispatcherComponent3 = default;
			ref Evt_ColliderHit reference3 = default;
			int attackerId = default;
			Evt_ColliderHit evt_ColliderHit = default;
			Unit unit6 = default;
			ref Evt_ColliderHit reference6 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			ref Evt_ColliderHit reference7 = default;
			List<Unit> list2 = default;
			Unit unit2 = default;
			Unit unit3 = default;
			EventDispatcherComponent eventDispatcherComponent16 = default;
			ref Evt_ColliderHit reference12 = default;
			int defenderId2 = default;
			Unit unit4 = default;
			ref Evt_ColliderHit reference2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent10 = default;
			ref Evt_ColliderHit reference9 = default;
			Unit unit5 = default;
			EventDispatcherComponent eventDispatcherComponent13 = default;
			ref Evt_ColliderHit reference10 = default;
			int defenderId = default;
			EventDispatcherComponent eventDispatcherComponent8 = default;
			ref Evt_ColliderHit reference8 = default;
			int attackerId2 = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent4;
				ref Evt_ColliderHit reference4;
				int num3;
				EventDispatcherComponent eventDispatcherComponent5;
				ref Evt_ColliderHit reference5;
				int num4;
				List<Unit> list;
				Unit unit;
				EventDispatcherComponent eventDispatcherComponent14;
				ref Evt_ColliderHit reference11;
				int num5;
				EventDispatcherComponent eventDispatcherComponent;
				ref Evt_ColliderHit reference;
				int num2;
				switch (num)
				{
				case 10:
				{
					EventDispatcherComponent eventDispatcherComponent11 = eventDispatcherComponent3;
					reference3.AttackerId = attackerId;
					evt_ColliderHit.Defender = self.CP.defender;
					Unit defender2 = self.CP.defender;
					if (defender2 == null)
					{
						unit6 = defender2;
						reference6 = ref evt_ColliderHit;
						eventDispatcherComponent6 = eventDispatcherComponent11;
						num = 14;
					}
					else
					{
						unit6 = defender2;
						reference6 = ref evt_ColliderHit;
						eventDispatcherComponent6 = eventDispatcherComponent11;
						num = 13;
					}
					continue;
				}
				case 7:
					eventDispatcherComponent4 = eventDispatcherComponent7;
					reference4 = ref reference7;
					num3 = 0;
					goto IL_03e6;
				case 13:
					eventDispatcherComponent5 = eventDispatcherComponent6;
					reference5 = ref reference6;
					num4 = ((Unit)(unit6)).LogicId;
					goto IL_0419;
				case 15:
					list = list2;
					unit = unit2;
					TraceRt.WS((ExprUtility.Multiply((-740357875), (1668468546))));
					goto IL_03b7;
				case 12:
				{
					list2.Add(unit2);
					Log.Info((string)(ZString.Format((string)("{0}{1} fake attack {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					EventDispatcherComponent eventDispatcherComponent18 = ((Entity)(self.CP.attacker)).GetComponent<EventDispatcherComponent>();
					evt_ColliderHit = new Evt_ColliderHit
					{
						ColliderCheckType = (EColliderCheckType)(4),
						Attacker = self.CP.attacker
					};
					Unit attacker2 = self.CP.attacker;
					if (attacker2 == null)
					{
						unit3 = attacker2;
						reference7 = ref evt_ColliderHit;
						eventDispatcherComponent7 = eventDispatcherComponent18;
						num = 7;
					}
					else
					{
						unit3 = attacker2;
						reference7 = ref evt_ColliderHit;
						eventDispatcherComponent7 = eventDispatcherComponent18;
						num = 11;
					}
					continue;
				}
				case 6:
				{
					EventDispatcherComponent eventDispatcherComponent15 = eventDispatcherComponent16;
					reference12.DefenderId = defenderId2;
					((EventDispatcherComponent)(eventDispatcherComponent15)).FireEvent((evt_ColliderHit));
					EventDispatcherComponent eventDispatcherComponent17 = ((Entity)(self.CP.defender)).GetComponent<EventDispatcherComponent>();
					evt_ColliderHit = new Evt_ColliderHit
					{
						ColliderCheckType = (EColliderCheckType)(4),
						Attacker = self.CP.attacker
					};
					Unit attacker = self.CP.attacker;
					if (attacker == null)
					{
						unit4 = attacker;
						reference2 = ref evt_ColliderHit;
						eventDispatcherComponent2 = eventDispatcherComponent17;
						num = 1;
					}
					else
					{
						unit4 = attacker;
						reference2 = ref evt_ColliderHit;
						eventDispatcherComponent2 = eventDispatcherComponent17;
						num = 9;
					}
					continue;
				}
				case 17:
					eventDispatcherComponent14 = eventDispatcherComponent10;
					reference11 = ref reference9;
					num5 = 0;
					goto IL_047f;
				case 8:
					eventDispatcherComponent14 = eventDispatcherComponent10;
					reference11 = ref reference9;
					num5 = ((Unit)(unit5)).LogicId;
					goto IL_047f;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent12 = eventDispatcherComponent13;
					reference10.DefenderId = defenderId;
					((EventDispatcherComponent)(eventDispatcherComponent12)).FireEvent((evt_ColliderHit));
					return (byte)(1) != 0;
				}
				case 2:
					num = ((!((ColliderComponent)(self.CP.colliderComp)).CanFakeAttack((Unit)(self.CP.defender))) ? 4 : 5);
					continue;
				case 16:
				{
					EventDispatcherComponent eventDispatcherComponent9 = eventDispatcherComponent8;
					reference8.AttackerId = attackerId2;
					evt_ColliderHit.Defender = self.CP.defender;
					Unit defender = self.CP.defender;
					if (defender == null)
					{
						unit5 = defender;
						reference9 = ref evt_ColliderHit;
						eventDispatcherComponent10 = eventDispatcherComponent9;
						num = 17;
					}
					else
					{
						unit5 = defender;
						reference9 = ref evt_ColliderHit;
						eventDispatcherComponent10 = eventDispatcherComponent9;
						num = 8;
					}
					continue;
				}
				case 9:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference = ref reference2;
					num2 = ((Unit)(unit4)).LogicId;
					goto IL_044c;
				case 11:
					eventDispatcherComponent4 = eventDispatcherComponent7;
					reference4 = ref reference7;
					num3 = ((Unit)(unit3)).LogicId;
					goto IL_03e6;
				case 14:
					eventDispatcherComponent5 = eventDispatcherComponent6;
					reference5 = ref reference6;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0419;
				case 5:
					list = ((ColliderComponent)(self.CP.colliderComp)).FakeAttackedEnemies;
					unit = self.CP.defender;
					if (TraceRt.On)
					{
						unit2 = unit;
						list2 = list;
						num = 15;
						continue;
					}
					goto IL_03b7;
				case 1:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference = ref reference2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_044c;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_03e6:
					attackerId = num3;
					reference3 = ref reference4;
					eventDispatcherComponent3 = eventDispatcherComponent4;
					num = 10;
					continue;
					IL_044c:
					attackerId2 = num2;
					reference8 = ref reference;
					eventDispatcherComponent8 = eventDispatcherComponent;
					num = 16;
					continue;
					IL_03b7:
					unit2 = unit;
					list2 = list;
					num = 12;
					continue;
					IL_047f:
					defenderId = num5;
					reference10 = ref reference11;
					eventDispatcherComponent13 = eventDispatcherComponent14;
					num = 0;
					continue;
					IL_0419:
					defenderId2 = num4;
					reference12 = ref reference5;
					eventDispatcherComponent16 = eventDispatcherComponent5;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((7319417));
			goto IL_0363;
		}

		public static bool CanEnterDodge(this BattleComponent self, Unit atker, Unit target)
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
				return (((NumericComponent)(((Entity)(target)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(104))) > ((ExprUtility.Multiply((-1691519837), (0))));
			}
			TraceRt.E0((244796938));
			goto IL_0029;
		}

		public unsafe static bool ProcessDodge(this BattleComponent self, ref bool changeState, ref EInputKey stateEventName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 18;
				goto IL_000c;
			}
			goto IL_0635;
			IL_0635:
			num = 27;
			goto IL_000c;
			IL_000c:
			ref Evt_HurtHitEffect reference5 = default;
			Unit unit18 = default;
			Unit unit16 = default;
			Unit unit15 = default;
			int num7 = default;
			Evt_HurtHitEffect evt_HurtHitEffect2 = default;
			ref Evt_HurtHitEffect reference11 = default;
			int defenderId = default;
			Evt_HurtHitEffect evt_HurtHitEffect = default;
			AttackComponent attackComponent = default;
			Unit unit10 = default;
			Unit unit8 = default;
			EventDispatcherComponent eventDispatcherComponent9 = default;
			ref Evt_ColliderHit reference10 = default;
			Unit unit12 = default;
			List<Unit> list3 = default;
			Unit unit3 = default;
			Evt_ColliderHit evt_ColliderHit = default;
			Unit unit13 = default;
			Unit unit6 = default;
			List<Unit> list5 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			ref Evt_ColliderHit reference9 = default;
			Unit unit11 = default;
			bool flag = default;
			List<Unit> list6 = default;
			Unit unit14 = default;
			object obj = default;
			Unit unit4 = default;
			ref Evt_HurtHitEffect reference = default;
			Unit unit = default;
			List<Unit> list = default;
			EventDispatcherComponent eventDispatcherComponent10 = default;
			ref Evt_ColliderHit reference12 = default;
			int defenderId2 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_ColliderHit reference7 = default;
			Unit unit20 = default;
			EventDispatcherComponent eventDispatcherComponent17 = default;
			ref Evt_ColliderHit reference18 = default;
			int attackerId3 = default;
			Unit unit17 = default;
			ref Evt_ColliderHit reference3 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent13 = default;
			ref Evt_ColliderHit reference16 = default;
			int defenderId3 = default;
			BattleScriptComponent battleScriptComponent = default;
			ref Evt_HurtHitEffect reference13 = default;
			int attackerId2 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			ref Evt_ColliderHit reference8 = default;
			int attackerId = default;
			while (true)
			{
				ref Evt_HurtHitEffect reference4;
				int num3;
				EventDispatcherComponent eventDispatcherComponent15;
				ref Evt_ColliderHit reference17;
				int num10;
				Unit unit22;
				List<Unit> list4;
				Unit unit5;
				EventDispatcherComponent eventDispatcherComponent11;
				ref Evt_ColliderHit reference15;
				int num9;
				List<Unit> list7;
				Unit unit19;
				List<Unit> list8;
				Unit unit21;
				object obj2;
				EventDispatcherComponent eventDispatcherComponent3;
				ref Evt_ColliderHit reference6;
				int num5;
				ref Evt_HurtHitEffect reference14;
				int num8;
				List<Unit> list2;
				Unit unit2;
				EventDispatcherComponent eventDispatcherComponent;
				ref Evt_ColliderHit reference2;
				int num2;
				Unit unit7;
				Unit unit9;
				int num4;
				switch (num)
				{
				case 38:
					reference4 = ref reference5;
					num3 = ((Unit)(unit18)).LogicId;
					goto IL_09f6;
				case 16:
					HurtSystem.FillHurtHitEffect((Unit)(unit16), (Unit)(unit15), (EAttackResult)(num7), ref *(Evt_HurtHitEffect*)((UIntPtr)(&evt_HurtHitEffect2)));
					((EventSystem)(Singleton<EventSystem>.Instance)).PublishPresentation((Scene)(((Entity)(self)).DomainScene()), in *(Evt_HurtHitEffect*)((UIntPtr)(&evt_HurtHitEffect2)));
					return (byte)(1) != 0;
				case 4:
				{
					reference11.DefenderId = defenderId;
					evt_HurtHitEffect.jumpTextType = (JumpTextType)5;
					evt_HurtHitEffect2 = evt_HurtHitEffect;
					Unit attacker4 = self.CP.attacker;
					Unit defender4 = self.CP.defender;
					if (attackComponent == null)
					{
						unit10 = defender4;
						unit8 = attacker4;
						num = 15;
					}
					else
					{
						unit10 = defender4;
						unit8 = attacker4;
						num = 41;
					}
					continue;
				}
				case 45:
					eventDispatcherComponent15 = eventDispatcherComponent9;
					reference17 = ref reference10;
					num10 = ((Unit)(unit12)).LogicId;
					goto IL_08c8;
				case 1:
				{
					list3.Add(unit3);
					changeState = (byte)(1) != 0;
					stateEventName = (EInputKey)ExprUtility.Xor((1715253908), (1715253903));
					BattleTestHooks.CombatResolved((Unit)(self.CP.attacker), (Unit)(self.CP.defender), (EAttackResult)(2));
					Log.Info((string)(ZString.Format((string)("{0} dodge attack {1}"), (string)(((Unit)(self.CP.attacker)).Name()), (string)(((Unit)(self.CP.defender)).Name()))));
					EventDispatcherComponent eventDispatcherComponent8 = ((Entity)(self.CP.attacker)).GetComponent<EventDispatcherComponent>();
					evt_ColliderHit = new Evt_ColliderHit
					{
						ColliderCheckType = (EColliderCheckType)2,
						Attacker = self.CP.attacker
					};
					Unit attacker2 = self.CP.attacker;
					if (attacker2 == null)
					{
						unit12 = attacker2;
						reference10 = ref evt_ColliderHit;
						eventDispatcherComponent9 = eventDispatcherComponent8;
						num = 21;
					}
					else
					{
						unit12 = attacker2;
						reference10 = ref evt_ColliderHit;
						eventDispatcherComponent9 = eventDispatcherComponent8;
						num = 45;
					}
					continue;
				}
				case 8:
					unit22 = ((Unit)(self.CP.attacker)).RootUnit;
					if (unit22 == null)
					{
						unit13 = unit22;
						num = 22;
						continue;
					}
					goto IL_098a;
				case 29:
					list4 = ((ColliderComponent)(self.CP.colliderComp)).DodgeAttackedEnemies;
					unit5 = self.CP.defender;
					if (TraceRt.On)
					{
						unit6 = unit5;
						list5 = list4;
						num = 31;
						continue;
					}
					goto IL_0a48;
				case 2:
					eventDispatcherComponent11 = eventDispatcherComponent7;
					reference15 = ref reference9;
					num9 = ((Unit)(unit11)).LogicId;
					goto IL_08fe;
				case 21:
					eventDispatcherComponent15 = eventDispatcherComponent9;
					reference17 = ref reference10;
					num10 = 0;
					goto IL_08c8;
				case 7:
					flag = (byte)(0) != 0;
					goto IL_0762;
				case 35:
					list6.Add(unit14);
					goto IL_0838;
				case 19:
				{
					attackComponent = (AttackComponent)obj;
					evt_HurtHitEffect = default;
					Unit attacker = self.CP.attacker;
					if (attacker == null)
					{
						unit4 = attacker;
						reference = ref evt_HurtHitEffect;
						num = 14;
					}
					else
					{
						unit4 = attacker;
						reference = ref evt_HurtHitEffect;
						num = 32;
					}
					continue;
				}
				case 22:
					unit22 = self.CP.attacker;
					goto IL_098a;
				case 40:
					list7 = ((ColliderComponent)(self.CP.colliderComp)).ParryAttackedEnemies;
					unit19 = self.CP.defender;
					if (TraceRt.On)
					{
						unit = unit19;
						list = list7;
						num = 42;
						continue;
					}
					goto IL_0874;
				case 43:
					list8 = list6;
					unit21 = unit14;
					TraceRt.WS((57381927));
					goto IL_0854;
				case 25:
				{
					EventDispatcherComponent eventDispatcherComponent18 = eventDispatcherComponent10;
					reference12.DefenderId = defenderId2;
					((EventDispatcherComponent)(eventDispatcherComponent18)).FireEvent((evt_ColliderHit));
					if (self.CP.attacker != null)
					{
						num = 8;
						continue;
					}
					obj2 = null;
					goto IL_0998;
				}
				case 6:
					list8 = ((ColliderComponent)(self.CP.colliderComp)).DodgeAttackedEnemies;
					unit21 = self.CP.defender;
					if (TraceRt.On)
					{
						unit14 = unit21;
						list6 = list8;
						num = 43;
						continue;
					}
					goto IL_0854;
				case 34:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference6 = ref reference7;
					num5 = ((Unit)(unit20)).LogicId;
					goto IL_0934;
				case 32:
					reference14 = ref reference;
					num8 = ((Unit)(unit4)).LogicId;
					goto IL_09c6;
				case 44:
				{
					EventDispatcherComponent eventDispatcherComponent16 = eventDispatcherComponent17;
					reference18.AttackerId = attackerId3;
					evt_ColliderHit.Defender = self.CP.defender;
					Unit defender3 = self.CP.defender;
					if (defender3 == null)
					{
						unit17 = defender3;
						reference3 = ref evt_ColliderHit;
						eventDispatcherComponent2 = eventDispatcherComponent16;
						num = 0;
					}
					else
					{
						unit17 = defender3;
						reference3 = ref evt_ColliderHit;
						eventDispatcherComponent2 = eventDispatcherComponent16;
						num = 33;
					}
					continue;
				}
				case 30:
					if (!((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(self.CP.defender)))).IsAlive())
					{
						num = 7;
						continue;
					}
					goto IL_0762;
				case 27:
					num = ((!((BattleComponent)(self)).CanEnterDodge((Unit)(self.CP.attacker), (Unit)(self.CP.defender))) ? 17 : 12);
					continue;
				case 37:
				{
					EventDispatcherComponent eventDispatcherComponent12 = eventDispatcherComponent13;
					reference16.DefenderId = defenderId3;
					((EventDispatcherComponent)(eventDispatcherComponent12)).FireEvent((evt_ColliderHit));
					EventDispatcherComponent eventDispatcherComponent14 = ((Entity)(self.CP.defender)).GetComponent<EventDispatcherComponent>();
					evt_ColliderHit = new Evt_ColliderHit
					{
						ColliderCheckType = (EColliderCheckType)2,
						Attacker = self.CP.attacker
					};
					Unit attacker3 = self.CP.attacker;
					if (attacker3 == null)
					{
						unit20 = attacker3;
						reference7 = ref evt_ColliderHit;
						eventDispatcherComponent4 = eventDispatcherComponent14;
						num = 36;
					}
					else
					{
						unit20 = attacker3;
						reference7 = ref evt_ColliderHit;
						eventDispatcherComponent4 = eventDispatcherComponent14;
						num = 34;
					}
					continue;
				}
				case 5:
					eventDispatcherComponent11 = eventDispatcherComponent7;
					reference15 = ref reference9;
					num9 = 0;
					goto IL_08fe;
				case 24:
					if (((BattleScriptComponent)(battleScriptComponent)).IsBattleEnd())
					{
						goto IL_017e;
					}
					goto IL_0762;
				case 28:
					list2 = list3;
					unit2 = unit3;
					TraceRt.WS((395078877));
					goto IL_0894;
				case 42:
					list7 = list;
					unit19 = unit;
					TraceRt.WS((427910488));
					goto IL_0874;
				case 14:
					reference14 = ref reference;
					num8 = 0;
					goto IL_09c6;
				case 9:
				{
					reference13.AttackerId = attackerId2;
					Unit defender2 = self.CP.defender;
					if (defender2 == null)
					{
						unit18 = defender2;
						reference5 = ref evt_HurtHitEffect;
						num = 26;
					}
					else
					{
						unit18 = defender2;
						reference5 = ref evt_HurtHitEffect;
						num = 38;
					}
					continue;
				}
				case 33:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference2 = ref reference3;
					num2 = ((Unit)(unit17)).LogicId;
					goto IL_096a;
				case 13:
					list5.Add(unit6);
					return (byte)(0) != 0;
				case 23:
					battleScriptComponent = ((Entity)(((Entity)(self.CP.defender)).Domain)).GetComponent<BattleScriptComponent>();
					flag = (byte)(1) != 0;
					if (battleScriptComponent != null)
					{
						num = 24;
						continue;
					}
					goto IL_017e;
				case 41:
					unit7 = unit8;
					unit9 = unit10;
					num4 = (int)((AttackComponent)(attackComponent)).AttackResult;
					goto IL_0a26;
				case 12:
				{
					ColliderInfo colliderInfo = null;
					int num6 = ((ColliderComponent)(self.CP.colliderComp)).CanPreDodgeAttack((Unit)(self.CP.defender), out *(ColliderInfo*)((UIntPtr)(&colliderInfo)));
					if (num6 != 2)
					{
						if (num6 == 0)
						{
							num = 23;
							continue;
						}
						goto IL_0838;
					}
					num = 6;
					continue;
				}
				case 20:
					obj2 = ((Entity)(unit13)).GetComponent<AttackComponent>();
					goto IL_0998;
				case 39:
					flag = ((Unit)(self.CP.attacker)).GetAttackResult() == (EAttackResult)2;
					goto IL_06c0;
				case 10:
				{
					EventDispatcherComponent eventDispatcherComponent5 = eventDispatcherComponent6;
					reference8.AttackerId = attackerId;
					evt_ColliderHit.Defender = self.CP.defender;
					Unit defender = self.CP.defender;
					if (defender == null)
					{
						unit11 = defender;
						reference9 = ref evt_ColliderHit;
						eventDispatcherComponent7 = eventDispatcherComponent5;
						num = 5;
					}
					else
					{
						unit11 = defender;
						reference9 = ref evt_ColliderHit;
						eventDispatcherComponent7 = eventDispatcherComponent5;
						num = 2;
					}
					continue;
				}
				case 36:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference6 = ref reference7;
					num5 = 0;
					goto IL_0934;
				case 15:
					unit7 = unit8;
					unit9 = unit10;
					num4 = 0;
					goto IL_0a26;
				case 26:
					reference4 = ref reference5;
					num3 = 0;
					goto IL_09f6;
				case 17:
					return (byte)(0) != 0;
				case 0:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference2 = ref reference3;
					num2 = 0;
					goto IL_096a;
				case 31:
					list4 = list5;
					unit5 = unit6;
					TraceRt.WS((245299220));
					goto IL_0a48;
				case 11:
					list.Add(unit);
					list2 = ((ColliderComponent)(self.CP.colliderComp)).DodgeAttackedEnemies;
					unit2 = self.CP.defender;
					if (TraceRt.On)
					{
						unit3 = unit2;
						list3 = list2;
						num = 28;
						continue;
					}
					goto IL_0894;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_09f6:
					defenderId = num3;
					reference11 = ref reference4;
					num = 4;
					continue;
					IL_0838:
					num = 3;
					continue;
					IL_0a26:
					num7 = num4;
					unit15 = unit9;
					unit16 = unit7;
					num = 16;
					continue;
					IL_0762:
					if (flag)
					{
						num = 39;
						continue;
					}
					goto IL_06c0;
					IL_096a:
					defenderId2 = num2;
					reference12 = ref reference2;
					eventDispatcherComponent10 = eventDispatcherComponent;
					num = 25;
					continue;
					IL_06c0:
					num = ((!flag) ? 29 : 40);
					continue;
					IL_0894:
					unit3 = unit2;
					list3 = list2;
					num = 1;
					continue;
					IL_017e:
					num = 30;
					continue;
					IL_08c8:
					attackerId = num10;
					reference8 = ref reference17;
					eventDispatcherComponent6 = eventDispatcherComponent15;
					num = 10;
					continue;
					IL_08fe:
					defenderId3 = num9;
					reference16 = ref reference15;
					eventDispatcherComponent13 = eventDispatcherComponent11;
					num = 37;
					continue;
					IL_09c6:
					attackerId2 = num8;
					reference13 = ref reference14;
					num = 9;
					continue;
					IL_0934:
					attackerId3 = num5;
					reference18 = ref reference6;
					eventDispatcherComponent17 = eventDispatcherComponent3;
					num = 44;
					continue;
					IL_0a48:
					unit6 = unit5;
					list5 = list4;
					num = 13;
					continue;
					IL_0998:
					obj = obj2;
					num = 19;
					continue;
					IL_0854:
					unit14 = unit21;
					list6 = list8;
					num = 35;
					continue;
					IL_098a:
					unit13 = unit22;
					num = 20;
					continue;
					IL_0874:
					unit = unit19;
					list = list7;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((151912013));
			goto IL_0635;
		}

		public static bool CanEnterParry(this BattleComponent self, Unit atker, Unit target)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return (((NumericComponent)(((Entity)(target)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(105))) > ((ExprUtility.Multiply((-1691519837), (0))));
			}
			TraceRt.E0((9776155));
			goto IL_0037;
		}

		public static bool ProcessParry(this BattleComponent self, bool IsBackHit, ref bool changeState, ref EInputKey stateEventName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 18;
				goto IL_000b;
			}
			goto IL_0639;
			IL_0639:
			num = 15;
			goto IL_000b;
			IL_000b:
			EventDispatcherComponent eventDispatcherComponent5 = default;
			ref Evt_ColliderHit reference4 = default;
			EventDispatcherComponent eventDispatcherComponent15 = default;
			ref Evt_ColliderHit reference11 = default;
			int defenderId2 = default;
			Evt_ColliderHit evt_ColliderHit = default;
			List<Unit> list2 = default;
			Unit unit3 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			ref Evt_ColliderHit reference2 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			ref Evt_ColliderHit reference6 = default;
			EventDispatcherComponent eventDispatcherComponent17 = default;
			ref Evt_ColliderHit reference12 = default;
			int attackerId2 = default;
			Unit unit5 = default;
			EventDispatcherComponent eventDispatcherComponent9 = default;
			ref Evt_ColliderHit reference8 = default;
			Unit unit6 = default;
			EventDispatcherComponent eventDispatcherComponent12 = default;
			ref Evt_ColliderHit reference10 = default;
			int defenderId = default;
			Unit unit4 = default;
			Unit unit = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_ColliderHit reference = default;
			int attackerId = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent4;
				ref Evt_ColliderHit reference3;
				int num2;
				List<Unit> list;
				Unit unit2;
				EventDispatcherComponent eventDispatcherComponent10;
				ref Evt_ColliderHit reference9;
				int num5;
				EventDispatcherComponent eventDispatcherComponent6;
				ref Evt_ColliderHit reference5;
				int num3;
				EventDispatcherComponent eventDispatcherComponent8;
				ref Evt_ColliderHit reference7;
				int num4;
				switch (num)
				{
				case 6:
					stateEventName = (EInputKey)36;
					Log.Info((string)(ZString.Format((string)("{0}{1} crush attack {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					goto IL_0100;
				case 10:
					eventDispatcherComponent4 = eventDispatcherComponent5;
					reference3 = ref reference4;
					num2 = 0;
					goto IL_071d;
				case 7:
				{
					EventDispatcherComponent eventDispatcherComponent14 = eventDispatcherComponent15;
					reference11.DefenderId = defenderId2;
					((EventDispatcherComponent)(eventDispatcherComponent14)).FireEvent((evt_ColliderHit));
					return (byte)(1) != 0;
				}
				case 21:
					list = list2;
					unit2 = unit3;
					TraceRt.WS((83950544));
					goto IL_0687;
				case 23:
					num = ((!((ColliderComponent)(self.CP.colliderComp)).CanPreParryAttack((Unit)(self.CP.defender))) ? 22 : 12);
					continue;
				case 8:
					eventDispatcherComponent10 = eventDispatcherComponent3;
					reference9 = ref reference2;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0750;
				case 19:
					eventDispatcherComponent6 = eventDispatcherComponent7;
					reference5 = ref reference6;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06ea;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent16 = eventDispatcherComponent17;
					reference12.AttackerId = attackerId2;
					evt_ColliderHit.Defender = self.CP.defender;
					Unit defender2 = self.CP.defender;
					if (defender2 == null)
					{
						unit5 = defender2;
						reference6 = ref evt_ColliderHit;
						eventDispatcherComponent7 = eventDispatcherComponent16;
						num = 19;
					}
					else
					{
						unit5 = defender2;
						reference6 = ref evt_ColliderHit;
						eventDispatcherComponent7 = eventDispatcherComponent16;
						num = 26;
					}
					continue;
				}
				case 12:
				{
					changeState = (byte)(1) != 0;
					bool flag = (byte)(1) != 0;
					bool flag2 = ((Unit)(self.CP.attacker)).GetAttackResult() == (EAttackResult)5;
					flag = ((Unit)(self.CP.attacker)).GetAttackResult() == (EAttackResult)3;
					if (flag2 && !IsBackHit)
					{
						num = 6;
					}
					else
					{
						num = (flag ? 17 : 2);
					}
					continue;
				}
				case 15:
					num = ((!((BattleComponent)(self)).CanEnterParry((Unit)(self.CP.attacker), (Unit)(self.CP.defender))) ? 13 : 23);
					continue;
				case 2:
					if ((((NumericComponent)(self.CP.defenderNumericComp)).GetFinalValue((ENumericId)(2))) > ((0)) && !IsBackHit)
					{
						num = 11;
						continue;
					}
					goto IL_050b;
				case 14:
					eventDispatcherComponent8 = eventDispatcherComponent9;
					reference7 = ref reference8;
					num4 = ((Unit)(unit6)).LogicId;
					goto IL_06b7;
				case 17:
					stateEventName = (EInputKey)34;
					Log.Info((string)(ZString.Format((string)("{0}{1} sword play attack {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					goto IL_0100;
				case 11:
					if (((CSubSkillParam)(((CSubSkill)(self.CP.subskillConfig)).Param1)).AttackType != (EAttackType)3)
					{
						num = 20;
						continue;
					}
					goto IL_050b;
				case 0:
				{
					list2.Add(unit3);
					EventDispatcherComponent eventDispatcherComponent18 = ((Entity)(self.CP.attacker)).GetComponent<EventDispatcherComponent>();
					evt_ColliderHit = new Evt_ColliderHit
					{
						ColliderCheckType = (EColliderCheckType)(1),
						Attacker = self.CP.attacker
					};
					Unit attacker2 = self.CP.attacker;
					if (attacker2 == null)
					{
						unit6 = attacker2;
						reference8 = ref evt_ColliderHit;
						eventDispatcherComponent9 = eventDispatcherComponent18;
						num = 25;
					}
					else
					{
						unit6 = attacker2;
						reference8 = ref evt_ColliderHit;
						eventDispatcherComponent9 = eventDispatcherComponent18;
						num = 14;
					}
					continue;
				}
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent11 = eventDispatcherComponent12;
					reference10.DefenderId = defenderId;
					((EventDispatcherComponent)(eventDispatcherComponent11)).FireEvent((evt_ColliderHit));
					EventDispatcherComponent eventDispatcherComponent13 = ((Entity)(self.CP.defender)).GetComponent<EventDispatcherComponent>();
					evt_ColliderHit = new Evt_ColliderHit
					{
						ColliderCheckType = (EColliderCheckType)ExprUtility.Xor((-2097817526), (-2097817525)),
						Attacker = self.CP.attacker
					};
					Unit attacker = self.CP.attacker;
					if (attacker == null)
					{
						unit4 = attacker;
						reference4 = ref evt_ColliderHit;
						eventDispatcherComponent5 = eventDispatcherComponent13;
						num = 10;
					}
					else
					{
						unit4 = attacker;
						reference4 = ref evt_ColliderHit;
						eventDispatcherComponent5 = eventDispatcherComponent13;
						num = 9;
					}
					continue;
				}
				case 4:
					eventDispatcherComponent10 = eventDispatcherComponent3;
					reference9 = ref reference2;
					num5 = ((Unit)(unit)).LogicId;
					goto IL_0750;
				case 16:
					changeState = (byte)(0) != 0;
					Log.Info((string)("破防耐力为0 或者 背击了，无法进入格挡"));
					return (byte)(0) != 0;
				case 25:
					eventDispatcherComponent8 = eventDispatcherComponent9;
					reference7 = ref reference8;
					num4 = 0;
					goto IL_06b7;
				case 26:
					eventDispatcherComponent6 = eventDispatcherComponent7;
					reference5 = ref reference6;
					num3 = ((Unit)(unit5)).LogicId;
					goto IL_06ea;
				case 13:
					return (byte)(0) != 0;
				case 24:
					list = ((ColliderComponent)(self.CP.colliderComp)).ParryAttackedEnemies;
					unit2 = self.CP.defender;
					if (TraceRt.On)
					{
						unit3 = unit2;
						list2 = list;
						num = 21;
						continue;
					}
					goto IL_0687;
				case 9:
					eventDispatcherComponent4 = eventDispatcherComponent5;
					reference3 = ref reference4;
					num2 = ((Unit)(unit4)).LogicId;
					goto IL_071d;
				case 20:
					stateEventName = (EInputKey)(26);
					Log.Info((string)(ZString.Format((string)("{0}{1} parry attack {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					goto IL_0100;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
					reference.AttackerId = attackerId;
					evt_ColliderHit.Defender = self.CP.defender;
					Unit defender = self.CP.defender;
					if (defender == null)
					{
						unit = defender;
						reference2 = ref evt_ColliderHit;
						eventDispatcherComponent3 = eventDispatcherComponent;
						num = 8;
					}
					else
					{
						unit = defender;
						reference2 = ref evt_ColliderHit;
						eventDispatcherComponent3 = eventDispatcherComponent;
						num = 4;
					}
					continue;
				}
				case 22:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0687:
					unit3 = unit2;
					list2 = list;
					num = 0;
					continue;
					IL_071d:
					attackerId = num2;
					reference = ref reference3;
					eventDispatcherComponent2 = eventDispatcherComponent4;
					num = 5;
					continue;
					IL_06b7:
					attackerId2 = num4;
					reference12 = ref reference7;
					eventDispatcherComponent17 = eventDispatcherComponent8;
					num = 3;
					continue;
					IL_06ea:
					defenderId = num3;
					reference10 = ref reference5;
					eventDispatcherComponent12 = eventDispatcherComponent6;
					num = 1;
					continue;
					IL_050b:
					num = 16;
					continue;
					IL_0750:
					defenderId2 = num5;
					reference11 = ref reference9;
					eventDispatcherComponent15 = eventDispatcherComponent10;
					num = 7;
					continue;
					IL_0100:
					num = 24;
					continue;
				}
				break;
			}
			TraceRt.E1((191679671), (IsBackHit ? 1 : 0));
			goto IL_0639;
		}

		public unsafe static bool ProcessHit(this BattleComponent self, bool bBackHit, ref bool changeState, ref EInputKey stateEventName, ref bool onlyDamage, bool parryHit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 37;
				goto IL_000c;
			}
			goto IL_0e76;
			IL_0e76:
			num = 25;
			goto IL_000c;
			IL_000c:
			EventDispatcherComponent eventDispatcherComponent12 = default;
			ref Evt_ColliderHit reference9 = default;
			int defenderId2 = default;
			Evt_ColliderHit evt_ColliderHit = default;
			cfg.action.EActionType eActionType = default;
			bool flag2 = default;
			EventDispatcherComponent eventDispatcherComponent11 = default;
			ref Evt_ColliderHit reference8 = default;
			Unit unit3 = default;
			ColliderInfo colliderInfo = default;
			Unit unit6 = default;
			ref Evt_ColliderHit reference12 = default;
			EventDispatcherComponent eventDispatcherComponent16 = default;
			bool flag3 = default;
			BattleScriptComponent battleScriptComponent = default;
			AttackInfo attackInfo3 = default;
			int num11 = default;
			EAttackResult eAttackResult = default;
			CSubSkillParam curSkillParam = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_ColliderHit reference2 = default;
			Unit unit = default;
			int num4 = default;
			SkillGraph skillGraph = default;
			List<Unit> list2 = default;
			Unit unit5 = default;
			HurtComponent hurtComponent = default;
			bool flag4 = default;
			EventDispatcherComponent eventDispatcherComponent14 = default;
			ref Evt_ColliderHit reference10 = default;
			int attackerId2 = default;
			int num7 = default;
			int? num6 = default;
			int num14 = default;
			AttackInfo attackInfo = default;
			int num2 = default;
			EventDispatcherComponent eventDispatcherComponent8 = default;
			ref Evt_ColliderHit reference6 = default;
			Unit unit2 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			ref Evt_ColliderHit reference4 = default;
			int attackerId = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_ColliderHit reference = default;
			int defenderId = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent10;
				ref Evt_ColliderHit reference7;
				int num13;
				EventDispatcherComponent eventDispatcherComponent5;
				ref Evt_ColliderHit reference3;
				int num8;
				int num3;
				int? num5;
				List<Unit> list;
				Unit unit4;
				int num15;
				EventDispatcherComponent eventDispatcherComponent15;
				ref Evt_ColliderHit reference11;
				int num16;
				AttackInfo attackInfo2;
				int num10;
				AttackInfo attackInfo4;
				int num12;
				EventDispatcherComponent eventDispatcherComponent7;
				ref Evt_ColliderHit reference5;
				int num9;
				bool flag;
				switch (num)
				{
				case 19:
					if (((Unit)(self.CP.attacker)).GetAttackResult() != (EAttackResult)3)
					{
						num = 61;
						continue;
					}
					goto IL_06cb;
				case 30:
					Log.Info((string)(ZString.Format((string)("{0}{1} 格挡下被再次命中，不跳出格挡 {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					goto IL_03f9;
				case 26:
					if (((Unit)(self.CP.attacker)).GetAttackResult() != (EAttackResult)6)
					{
						num = 48;
						continue;
					}
					goto IL_0f13;
				case 18:
				{
					EventDispatcherComponent eventDispatcherComponent17 = eventDispatcherComponent12;
					reference9.DefenderId = defenderId2;
					((EventDispatcherComponent)(eventDispatcherComponent17)).FireEvent((evt_ColliderHit));
					goto IL_0dc1;
				}
				case 28:
					if (eActionType == (cfg.action.EActionType)(10))
					{
						num = 51;
						continue;
					}
					if (!flag2)
					{
						num = 45;
						continue;
					}
					goto IL_03f9;
				case 22:
					Log.Info((string)(ZString.Format((string)("{0}{1} 破招受击状态下被击飞，跳出破招受击进入受击 {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					changeState = (byte)(1) != 0;
					stateEventName = (EInputKey)(39);
					goto IL_03f9;
				case 35:
					eventDispatcherComponent10 = eventDispatcherComponent11;
					reference7 = ref reference8;
					num13 = ((Unit)(unit3)).LogicId;
					goto IL_11c7;
				case 25:
				{
					ColliderInfo colliderInfo2 = null;
					colliderInfo = null;
					num = ((!((ColliderComponent)(self.CP.colliderComp)).CanAttack((Unit)(self.CP.defender), out *(ColliderInfo*)((UIntPtr)(&colliderInfo2)), out *(ColliderInfo*)((UIntPtr)(&colliderInfo)))) ? 20 : 13);
					continue;
				}
				case 23:
				{
					EventDispatcherComponent eventDispatcherComponent18 = ((Entity)(self.CP.attacker)).GetComponent<EventDispatcherComponent>();
					evt_ColliderHit = new Evt_ColliderHit
					{
						ColliderCheckType = (EColliderCheckType)ExprUtility.Multiply((-1691519837), (0)),
						Attacker = self.CP.attacker
					};
					Unit attacker2 = self.CP.attacker;
					if (attacker2 == null)
					{
						unit6 = attacker2;
						reference12 = ref evt_ColliderHit;
						eventDispatcherComponent16 = eventDispatcherComponent18;
						num = 33;
					}
					else
					{
						unit6 = attacker2;
						reference12 = ref evt_ColliderHit;
						eventDispatcherComponent16 = eventDispatcherComponent18;
						num = 24;
					}
					continue;
				}
				case 58:
					changeState = (byte)(1) != 0;
					stateEventName = (EInputKey)(39);
					flag3 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0b09;
				case 7:
					if (((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetTeam((Unit)(self.CP.attacker)))).IsFakeAtkBreak())
					{
						num = 38;
						continue;
					}
					goto IL_0138;
				case 51:
					num = ((((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo.ParryHitTimes <= ((CSubSkill)(self.CP.subskillConfig)).BreakParryHitTimes && flag2) ? 30 : 40);
					continue;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 41:
					attackInfo3.ParryHitTimes = num11;
					flag2 = (((NumericComponent)(self.CP.defenderNumericComp)).GetFinalValue((ENumericId)(2))) > ((0));
					if (eAttackResult != (EAttackResult)3)
					{
						num = 59;
						continue;
					}
					goto IL_03f9;
				case 65:
					Log.Info((string)(ZString.Format((string)("{0}{1} 表演 {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					goto IL_03f9;
				case 52:
					((BattleComponent)(self)).SyncAttackInfo((CSubSkill)(self.CP.subskillConfig), ((bBackHit ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.And((((onlyDamage ? 1 : 0) == 0) ? 1 : 0), (changeState ? 1 : 0)))) != 0, (EInputKey)((int)stateEventName));
					BattleComponentSystem.FireHurtHit((BattleComponent)(self), (ColliderInfo)(colliderInfo));
					curSkillParam = ((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo.curSkillParam;
					if (curSkillParam != null)
					{
						num = 62;
						continue;
					}
					goto IL_0cd9;
				case 57:
					BattleComponentSystem.FireHurtDamage((BattleComponent)(self));
					flag3 = (byte)(0) != 0;
					eAttackResult = ((Unit)(self.CP.attacker)).GetAttackResult();
					if (((FSMComponent)(self.CP.defenderFSMComp)).DoBreakDefense)
					{
						num = 19;
						continue;
					}
					goto IL_06cb;
				case 38:
					((NumericComponent)(self.CP.defenderNumericComp)).SetPart((ENumericId)(2), (ENumericPart)(1), ((0)));
					goto IL_0138;
				case 29:
					eventDispatcherComponent5 = eventDispatcherComponent4;
					reference3 = ref reference2;
					num8 = ((Unit)(unit)).LogicId;
					goto IL_11fd;
				case 21:
					num3 = num4;
					num5 = ((Graph)(skillGraph)).graphId;
					goto IL_112f;
				case 16:
					num3 = num4;
					num5 = null;
					goto IL_112f;
				case 36:
					list2.Add(unit5);
					hurtComponent = ((Entity)(self.CP.defender)).GetComponent<HurtComponent>();
					eActionType = ((FSMComponent)(self.CP.defenderFSMComp)).CurrentLeafStateTag();
					battleScriptComponent = ((Entity)(((Entity)(self.CP.defender)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 50;
						continue;
					}
					goto IL_0138;
				case 17:
					list = list2;
					unit4 = unit5;
					TraceRt.WS((0x624CC3F3 ^ 1782553155));
					goto IL_10df;
				case 2:
					eventDispatcherComponent10 = eventDispatcherComponent11;
					reference7 = ref reference8;
					num13 = 0;
					goto IL_11c7;
				case 34:
					Log.Warning((string)(ZString.Format((string)("Only Damage {0} - skillGraph:{1}[{2}]"), (string)(((Unit)(self.CP.attacker)).Name()), (((Graph)(self.CP.attackerCurrentSkill)).graphId), (self.CP.attackerCurrentSkillIndex))));
					onlyDamage = (byte)(1) != 0;
					goto IL_04a8;
				case 14:
				{
					int skillId = ((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo.SkillId;
					SkillGraph attackerCurrentSkill = self.CP.attackerCurrentSkill;
					if (attackerCurrentSkill == null)
					{
						skillGraph = attackerCurrentSkill;
						num4 = skillId;
						num = 16;
					}
					else
					{
						skillGraph = attackerCurrentSkill;
						num4 = skillId;
						num = 21;
					}
					continue;
				}
				case 40:
					Log.Info((string)(ZString.Format((string)("{0}{1} 格挡状态下受到了不同的攻击技能，跳出格挡进入受击 {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					changeState = (byte)(1) != 0;
					stateEventName = (EInputKey)(39);
					goto IL_03f9;
				case 39:
					num15 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_113f;
				case 24:
					eventDispatcherComponent15 = eventDispatcherComponent16;
					reference11 = ref reference12;
					num16 = ((Unit)(unit6)).LogicId;
					goto IL_1191;
				case 32:
					if (eActionType != (cfg.action.EActionType)23)
					{
						num = 43;
						continue;
					}
					goto IL_0d92;
				case 4:
					if (eActionType != (cfg.action.EActionType)(21))
					{
						num = 31;
						continue;
					}
					goto IL_0d92;
				case 49:
					if (eActionType != (cfg.action.EActionType)(10))
					{
						num = 4;
						continue;
					}
					goto IL_0d92;
				case 15:
					if (eActionType != (cfg.action.EActionType)13)
					{
						num = 28;
						continue;
					}
					if (!flag4)
					{
						num = 1;
						continue;
					}
					goto IL_08e7;
				case 33:
					eventDispatcherComponent15 = eventDispatcherComponent16;
					reference11 = ref reference12;
					num16 = 0;
					goto IL_1191;
				case 54:
					eventDispatcherComponent5 = eventDispatcherComponent4;
					reference3 = ref reference2;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_11fd;
				case 63:
					num15 = ((((((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo.SubSkillIndex == self.CP.attackerCurrentSkillIndex) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_113f;
				case 44:
					if (((CSubSkillParam)(curSkillParam)).AttackType == (EAttackType)(26))
					{
						num = 34;
						continue;
					}
					goto IL_04a8;
				case 8:
				{
					EventDispatcherComponent eventDispatcherComponent13 = eventDispatcherComponent14;
					reference10.AttackerId = attackerId2;
					evt_ColliderHit.Defender = self.CP.defender;
					Unit defender2 = self.CP.defender;
					if (defender2 == null)
					{
						unit3 = defender2;
						reference8 = ref evt_ColliderHit;
						eventDispatcherComponent11 = eventDispatcherComponent13;
						num = 2;
					}
					else
					{
						unit3 = defender2;
						reference8 = ref evt_ColliderHit;
						eventDispatcherComponent11 = eventDispatcherComponent13;
						num = 35;
					}
					continue;
				}
				case 31:
					if (eActionType != (cfg.action.EActionType)13)
					{
						num = 32;
						continue;
					}
					goto IL_0d92;
				case 11:
					num = ((num7 != num6) ? 39 : 63);
					continue;
				case 1:
					if (((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo.ParryHitTimes > ((CSubSkill)(self.CP.subskillConfig)).BreakParryHitTimes)
					{
						goto IL_08e7;
					}
					num = 65;
					continue;
				case 42:
					flag4 = (byte)num14 != 0;
					attackInfo2 = ((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo;
					num10 = attackInfo2.ParryHitTimes + (1);
					if (TraceRt.On)
					{
						num11 = num10;
						attackInfo3 = attackInfo2;
						num = 46;
						continue;
					}
					goto IL_115d;
				case 55:
					attackInfo4 = attackInfo;
					num12 = TraceRt.WI((num2), (77906046));
					goto IL_10ff;
				case 61:
					BattleComponentSystem.RealBreakDefence((BattleComponent)(self), (Unit)(self.CP.defender));
					goto IL_0b09;
				case 45:
					Log.Info((string)(ZString.Format((string)("{0}{1} 格挡以外的状态下受到了攻击技能且无耐力，跳出进入受击 {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					changeState = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					stateEventName = (EInputKey)(39);
					goto IL_03f9;
				case 3:
					if (((FSMComponent)(self.CP.defenderFSMComp)).CantBreak)
					{
						num = 26;
						continue;
					}
					goto IL_0f13;
				case 0:
					eventDispatcherComponent7 = eventDispatcherComponent8;
					reference5 = ref reference6;
					num9 = ((Unit)(unit2)).LogicId;
					goto IL_1233;
				case 13:
					list = ((ColliderComponent)(self.CP.colliderComp)).AttackedEnemies;
					unit4 = self.CP.defender;
					if (TraceRt.On)
					{
						unit5 = unit4;
						list2 = list;
						num = 17;
						continue;
					}
					goto IL_10df;
				case 50:
					if (((BattleScriptComponent)(battleScriptComponent)).bFake && !parryHit)
					{
						num = 7;
						continue;
					}
					goto IL_0138;
				case 59:
					num = ((eAttackResult == (EAttackResult)5) ? 10 : 15);
					continue;
				case 60:
					attackInfo4 = ((HurtComponent)(hurtComponent)).AttackInfo;
					num12 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num12;
						attackInfo = attackInfo4;
						num = 55;
						continue;
					}
					goto IL_10ff;
				case 64:
				{
					EventDispatcherComponent eventDispatcherComponent9 = eventDispatcherComponent6;
					reference4.AttackerId = attackerId;
					evt_ColliderHit.Defender = self.CP.defender;
					Unit defender = self.CP.defender;
					if (defender == null)
					{
						unit2 = defender;
						reference6 = ref evt_ColliderHit;
						eventDispatcherComponent8 = eventDispatcherComponent9;
						num = 47;
					}
					else
					{
						unit2 = defender;
						reference6 = ref evt_ColliderHit;
						eventDispatcherComponent8 = eventDispatcherComponent9;
						num = 0;
					}
					continue;
				}
				case 46:
					attackInfo2 = attackInfo3;
					num10 = TraceRt.WI((num11), (21691293));
					goto IL_115d;
				case 53:
					flag = (((CSubSkillParam)(((CSubSkill)(((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo.SubSkillConfigClone)).Param1)).PowerY) > ((0));
					goto IL_1038;
				case 47:
					eventDispatcherComponent7 = eventDispatcherComponent8;
					reference5 = ref reference6;
					num9 = 0;
					goto IL_1233;
				case 27:
				{
					EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
					reference.DefenderId = defenderId;
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_ColliderHit));
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(self.CP.defender)).GetComponent<EventDispatcherComponent>();
					evt_ColliderHit = new Evt_ColliderHit
					{
						ColliderCheckType = (EColliderCheckType)ExprUtility.Multiply((-1691519837), (0)),
						Attacker = self.CP.attacker
					};
					Unit attacker = self.CP.attacker;
					if (attacker == null)
					{
						unit = attacker;
						reference2 = ref evt_ColliderHit;
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 54;
					}
					else
					{
						unit = attacker;
						reference2 = ref evt_ColliderHit;
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 29;
					}
					continue;
				}
				case 43:
					Log.Info((string)(ZString.Format((string)("{0}{1} attack {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					num = ((!parryHit) ? 58 : 60);
					continue;
				case 12:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).DomainScene();
					Evt_CameraShake evt_CameraShake = new Evt_CameraShake
					{
						ShakeId = ((CSubSkillParam)(curSkillParam)).CameraShakeId
					};
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_CameraShake*)((UIntPtr)(&evt_CameraShake)));
					goto IL_0cd9;
				}
				case 62:
					if (((CSubSkillParam)(curSkillParam)).CameraShakeId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0cd9;
				case 56:
					attackInfo.Hit = (byte)num2 != 0;
					goto IL_0b09;
				case 9:
					Log.Info((string)(ZString.Format((string)("{0}{1} 表演受击状态下受到了不同的攻击技能，跳出表演受击进入受击 {2}{3}"), (string)(((Unit)(self.CP.attacker)).Name()), (((Unit)(self.CP.attacker)).Id), (string)(((Unit)(self.CP.defender)).Name()), (((Unit)(self.CP.defender)).Id))));
					changeState = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					stateEventName = (EInputKey)(39);
					goto IL_03f9;
				case 48:
					onlyDamage = (byte)(1) != 0;
					goto IL_0f13;
				case 6:
					flag3 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0b09;
				case 10:
					flag = (((CSubSkillParam)(((CSubSkill)(((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo.SubSkillConfigClone)).Param0)).PowerY) > ((ExprUtility.Multiply((-1691519837), (0))));
					if (flag2)
					{
						num = 53;
						continue;
					}
					goto IL_1038;
				case 20:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_06cb:
					num = 3;
					continue;
					IL_112f:
					num6 = num5;
					num7 = num3;
					num = 11;
					continue;
					IL_11fd:
					attackerId = num8;
					reference4 = ref reference3;
					eventDispatcherComponent6 = eventDispatcherComponent5;
					num = 64;
					continue;
					IL_1038:
					if (flag)
					{
						num = 22;
						continue;
					}
					goto IL_03f9;
					IL_0f13:
					num = 49;
					continue;
					IL_0cd9:
					if (curSkillParam != null)
					{
						num = 44;
						continue;
					}
					goto IL_04a8;
					IL_11c7:
					defenderId = num13;
					reference = ref reference7;
					eventDispatcherComponent2 = eventDispatcherComponent10;
					num = 27;
					continue;
					IL_04a8:
					if (flag3)
					{
						num = 23;
						continue;
					}
					goto IL_0dc1;
					IL_1233:
					defenderId2 = num9;
					reference9 = ref reference5;
					eventDispatcherComponent12 = eventDispatcherComponent7;
					num = 18;
					continue;
					IL_10ff:
					num2 = num12;
					attackInfo = attackInfo4;
					num = 56;
					continue;
					IL_115d:
					num11 = num10;
					attackInfo3 = attackInfo2;
					num = 41;
					continue;
					IL_03f9:
					num = 6;
					continue;
					IL_08e7:
					num = 9;
					continue;
					IL_0138:
					num = 57;
					continue;
					IL_0b09:
					num = 52;
					continue;
					IL_0dc1:
					num = 5;
					continue;
					IL_0d92:
					num = 14;
					continue;
					IL_1191:
					attackerId2 = num16;
					reference10 = ref reference11;
					eventDispatcherComponent14 = eventDispatcherComponent15;
					num = 8;
					continue;
					IL_113f:
					num14 = num15;
					num = 42;
					continue;
					IL_10df:
					unit5 = unit4;
					list2 = list;
					num = 36;
					continue;
				}
				break;
			}
			TraceRt.E2((12983926), (bBackHit ? 1 : 0), (parryHit ? 1 : 0));
			goto IL_0e76;
		}

		private static void ProcessAttackResult(this BattleComponent self, Unit atker, Unit defer, EAttackResult result, CSubSkill subskillConfig)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0157;
			IL_0157:
			num = 10;
			goto IL_000c;
			IL_000c:
			Unit unit12 = default;
			ref Evt_PointEvent reference13 = default;
			Unit unit5 = default;
			ref Evt_PointEvent reference4 = default;
			TeamEntity teamEntity2 = default;
			TeamEntity teamEntity = default;
			Unit unit = default;
			int num2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_AttackHitPost reference6 = default;
			Unit unit14 = default;
			ref Evt_PointEvent reference17 = default;
			int teamId = default;
			Evt_PointEvent evt_PointEvent = default;
			int eventID = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			ref Evt_AttackHitPost reference15 = default;
			BattleTurnInfo battleTurnInfo = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			ref Evt_AttackHitPost reference16 = default;
			int attackerId = default;
			Evt_AttackHitPost evt_AttackHitPost = default;
			bool flag = default;
			Unit unit6 = default;
			ref Evt_PointEvent reference8 = default;
			int unitId = default;
			ref Evt_PointEvent reference11 = default;
			Unit unit9 = default;
			Unit unit15 = default;
			ref Evt_PointEvent reference18 = default;
			int teamId2 = default;
			AttackComponent attackComponent = default;
			BattleScriptComponent battleScriptComponent = default;
			ref Evt_PointEvent reference2 = default;
			Unit unit3 = default;
			Unit unit11 = default;
			ref Evt_PointEvent reference12 = default;
			int unitId2 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_AttackHitPost reference7 = default;
			int defenderId = default;
			while (true)
			{
				Unit unit7;
				ref Evt_PointEvent reference9;
				int num7;
				Unit unit4;
				ref Evt_PointEvent reference3;
				int num4;
				EventDispatcherComponent eventDispatcherComponent;
				ref Evt_AttackHitPost reference5;
				int num5;
				EventDispatcherComponent eventDispatcherComponent5;
				ref Evt_AttackHitPost reference14;
				int num9;
				Unit unit8;
				ref Evt_PointEvent reference10;
				int num8;
				Unit unit2;
				ref Evt_PointEvent reference;
				int num3;
				switch (num)
				{
				case 17:
					unit7 = unit12;
					reference9 = ref reference13;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0776;
				case 27:
					unit4 = unit5;
					reference3 = ref reference4;
					num4 = ((TeamEntity)(teamEntity2)).TeamId;
					goto IL_0744;
				case 34:
					if (((Unit)(atker)).RootUnit == ((TeamEntity)(teamEntity)).GetCurMainMember())
					{
						num = 22;
						continue;
					}
					goto IL_04bf;
				case 19:
					((TeamEntity)(teamEntity)).DefaultRecoverMana((Unit)(unit), (((byte)(0))) != 0);
					goto IL_00c9;
				case 6:
					if (num2 >= ((TeamEntity)(teamEntity)).TeamMember.Count)
					{
						return;
					}
					num = 35;
					continue;
				case 5:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference5 = ref reference6;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_080c;
				case 16:
				{
					Unit unit13 = unit14;
					reference17.TeamId = teamId;
					evt_PointEvent.EventID = eventID;
					((Entity)(unit13)).FireBattlePoint((evt_PointEvent));
					if (result != (EAttackResult)3)
					{
						num = 13;
						continue;
					}
					goto IL_0672;
				}
				case 8:
					eventDispatcherComponent5 = eventDispatcherComponent6;
					reference14 = ref reference15;
					num9 = ((Unit)(atker)).LogicId;
					goto IL_07da;
				case 26:
					if (!((BattleTurnInfo)(battleTurnInfo)).bPerform)
					{
						num = 34;
						continue;
					}
					goto IL_04bf;
				case 35:
					unit = ((TeamEntity)(teamEntity)).TeamMember[num2];
					num = (((BattleTurnInfo)(battleTurnInfo)).bPerform ? 31 : 19);
					continue;
				case 24:
				{
					EventDispatcherComponent eventDispatcherComponent9 = eventDispatcherComponent7;
					reference16.AttackerId = attackerId;
					evt_AttackHitPost.Defender = defer;
					if (defer == null)
					{
						reference6 = ref evt_AttackHitPost;
						eventDispatcherComponent2 = eventDispatcherComponent9;
						num = 5;
					}
					else
					{
						reference6 = ref evt_AttackHitPost;
						eventDispatcherComponent2 = eventDispatcherComponent9;
						num = 30;
					}
					continue;
				}
				case 33:
					num2 += 1;
					goto IL_047f;
				case 9:
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = atker
					};
					if (atker == null)
					{
						reference13 = ref evt_PointEvent;
						unit12 = defer;
						num = 17;
					}
					else
					{
						reference13 = ref evt_PointEvent;
						unit12 = defer;
						num = 14;
					}
					continue;
				case 18:
					flag = (((CSubSkillParam)(((CSubSkill)(subskillConfig)).Param1)).PowerY) > ((0));
					goto IL_03a2;
				case 3:
				{
					Unit unit17 = unit6;
					reference8.UnitId = unitId;
					evt_PointEvent.Team = teamEntity;
					if (atker == null)
					{
						reference11 = ref evt_PointEvent;
						unit9 = unit17;
						num = 25;
					}
					else
					{
						reference11 = ref evt_PointEvent;
						unit9 = unit17;
						num = 4;
					}
					continue;
				}
				case 13:
					if (result != (EAttackResult)2)
					{
						num = 9;
						continue;
					}
					goto IL_0672;
				case 1:
					eventDispatcherComponent5 = eventDispatcherComponent6;
					reference14 = ref reference15;
					num9 = 0;
					goto IL_07da;
				case 0:
				{
					Unit unit16 = unit15;
					reference18.TeamId = teamId2;
					evt_PointEvent.EventID = BPDef.AttackHit;
					((Entity)(unit16)).FireBattlePoint((evt_PointEvent));
					goto IL_0672;
				}
				case 25:
					unit8 = unit9;
					reference10 = ref reference11;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07a8;
				case 15:
				{
					((AttackComponent)(attackComponent)).BTriggerAttackPostFunc = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					EventDispatcherComponent eventDispatcherComponent8 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					evt_AttackHitPost = new Evt_AttackHitPost
					{
						Attacker = atker
					};
					if (atker == null)
					{
						reference15 = ref evt_AttackHitPost;
						eventDispatcherComponent6 = eventDispatcherComponent8;
						num = 1;
					}
					else
					{
						reference15 = ref evt_AttackHitPost;
						eventDispatcherComponent6 = eventDispatcherComponent8;
						num = 8;
					}
					continue;
				}
				case 36:
					if (!((AttackComponent)(attackComponent)).BTriggerAttackPostFunc)
					{
						num = 15;
						continue;
					}
					return;
				case 23:
					attackComponent = ((Entity)(((Unit)(atker)).RootUnit)).GetComponent<AttackComponent>();
					battleScriptComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 36;
						continue;
					}
					return;
				case 28:
					eventID = HurtSystem.GetHurtBp((Unit)(defer), (CSubSkill)(subskillConfig), (EAttackResult)((int)result), ((flag ? ((byte)1) : ((byte)0))) != 0);
					((NumericComponent)(((Entity)(atker)).GetComponent<NumericComponent>())).ActiveAtkModify((Unit)(defer));
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = defer
					};
					if (defer == null)
					{
						reference2 = ref evt_PointEvent;
						unit3 = defer;
						num = 20;
					}
					else
					{
						reference2 = ref evt_PointEvent;
						unit3 = defer;
						num = 21;
					}
					continue;
				case 20:
					unit2 = unit3;
					reference = ref reference2;
					num3 = 0;
					goto IL_0712;
				case 14:
					unit7 = unit12;
					reference9 = ref reference13;
					num7 = ((Unit)(atker)).LogicId;
					goto IL_0776;
				case 32:
				{
					Unit unit10 = unit11;
					reference12.UnitId = unitId2;
					evt_PointEvent.Team = teamEntity2;
					if (teamEntity2 == null)
					{
						reference4 = ref evt_PointEvent;
						unit5 = unit10;
						num = 29;
					}
					else
					{
						reference4 = ref evt_PointEvent;
						unit5 = unit10;
						num = 27;
					}
					continue;
				}
				case 4:
					unit8 = unit9;
					reference10 = ref reference11;
					num8 = ((Unit)(atker)).Group;
					goto IL_07a8;
				case 11:
				{
					EventDispatcherComponent eventDispatcherComponent3 = eventDispatcherComponent4;
					reference7.DefenderId = defenderId;
					evt_AttackHitPost.AttackResult = result;
					((EventDispatcherComponent)(eventDispatcherComponent3)).FireLogicAndViewEvent((evt_AttackHitPost));
					int num6 = ((TeamEntity)(teamEntity)).atkTurn;
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((num6));
					if (battleTurnInfo != null)
					{
						num = 26;
						continue;
					}
					return;
				}
				case 10:
				{
					flag = (((CSubSkillParam)(((CSubSkill)(subskillConfig)).Param0)).PowerY) > ((ExprUtility.Multiply((-1691519837), (0))));
					TeamComponent teamComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<TeamComponent>();
					teamEntity = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(atker));
					teamEntity2 = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(defer));
					if ((((NumericComponent)(((Entity)(defer)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(2))) > ((0)))
					{
						num = 18;
						continue;
					}
					goto IL_03a2;
				}
				case 30:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference5 = ref reference6;
					num5 = ((Unit)(defer)).LogicId;
					goto IL_080c;
				case 22:
					((TeamEntity)(teamEntity)).DefaultUsePP((Unit)(((Unit)(atker)).RootUnit), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (default));
					goto IL_04bf;
				case 29:
					unit4 = unit5;
					reference3 = ref reference4;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0744;
				case 21:
					unit2 = unit3;
					reference = ref reference2;
					num3 = ((Unit)(defer)).LogicId;
					goto IL_0712;
				case 7:
					((TeamEntity)(teamEntity)).DefaultRecoverMana((Unit)(unit), (((byte)(1))) != 0);
					goto IL_00c9;
				case 31:
					if (result == (EAttackResult)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 7;
						continue;
					}
					goto IL_00c9;
				case 2:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_047f;
					}
					IL_0776:
					unitId = num7;
					reference8 = ref reference9;
					unit6 = unit7;
					num = 3;
					continue;
					IL_04bf:
					num = 2;
					continue;
					IL_0712:
					unitId2 = num3;
					reference12 = ref reference;
					unit11 = unit2;
					num = 32;
					continue;
					IL_07da:
					attackerId = num9;
					reference16 = ref reference14;
					eventDispatcherComponent7 = eventDispatcherComponent5;
					num = 24;
					continue;
					IL_0744:
					teamId = num4;
					reference17 = ref reference3;
					unit14 = unit4;
					num = 16;
					continue;
					IL_0672:
					num = 23;
					continue;
					IL_07a8:
					teamId2 = num8;
					reference18 = ref reference10;
					unit15 = unit8;
					num = 0;
					continue;
					IL_080c:
					defenderId = num5;
					reference7 = ref reference5;
					eventDispatcherComponent4 = eventDispatcherComponent;
					num = 11;
					continue;
					IL_03a2:
					num = 28;
					continue;
					IL_047f:
					num = 6;
					continue;
					IL_00c9:
					num = 33;
					continue;
				}
				break;
			}
			TraceRt.E0((269895347));
			goto IL_0157;
		}

		private static void FireHurtDamage(this BattleComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00c0;
			IL_00c0:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((AttackComponent)(self.CP.attackComp)).AttackResult != (EAttackResult)2)
					{
						num = 1;
						continue;
					}
					goto IL_0023;
				case 1:
					BattleComponentSystem.ProcessAttackResult((BattleComponent)(self), (Unit)(self.CP.attacker), (Unit)(self.CP.defender), (EAttackResult)((int)((AttackComponent)(self.CP.attackComp)).AttackResult), (CSubSkill)(self.CP.subskillConfig));
					goto IL_0023;
				case 2:
					{
						HurtSystem.AttackDamage((Unit)(self.CP.attacker), (Unit)(self.CP.defender));
						return;
					}
					IL_0023:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((492764531));
			goto IL_00c0;
		}

		private unsafe static void FireHurtHit(this BattleComponent self, ColliderInfo hitCollider)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0114;
			IL_0114:
			num = 2;
			goto IL_000b;
			IL_000b:
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_HurtHit reference3 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			ref Evt_HurtHit reference5 = default;
			Unit unit2 = default;
			EventDispatcherComponent eventDispatcherComponent9 = default;
			ref Evt_HurtHit reference6 = default;
			int attackerId = default;
			Evt_HurtHit evt_HurtHit = default;
			Unit unit = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_HurtHit reference = default;
			int defenderId = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent3;
				ref Evt_HurtHit reference2;
				int num2;
				EventDispatcherComponent eventDispatcherComponent6;
				ref Evt_HurtHit reference4;
				int num3;
				switch (num)
				{
				case 1:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					num2 = 0;
					goto IL_0150;
				case 6:
					eventDispatcherComponent6 = eventDispatcherComponent7;
					reference4 = ref reference5;
					num3 = ((Unit)(unit2)).LogicId;
					goto IL_0183;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent8 = eventDispatcherComponent9;
					reference6.AttackerId = attackerId;
					evt_HurtHit.Defender = self.CP.defender;
					Unit defender = self.CP.defender;
					if (defender == null)
					{
						unit2 = defender;
						reference5 = ref evt_HurtHit;
						eventDispatcherComponent7 = eventDispatcherComponent8;
						num = 3;
					}
					else
					{
						unit2 = defender;
						reference5 = ref evt_HurtHit;
						eventDispatcherComponent7 = eventDispatcherComponent8;
						num = 6;
					}
					continue;
				}
				case 3:
					eventDispatcherComponent6 = eventDispatcherComponent7;
					reference4 = ref reference5;
					num3 = 0;
					goto IL_0183;
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent5 = ((Entity)(self.CP.defender)).GetComponent<EventDispatcherComponent>();
					evt_HurtHit = new Evt_HurtHit
					{
						Attacker = self.CP.attacker
					};
					Unit attacker = self.CP.attacker;
					if (attacker == null)
					{
						unit = attacker;
						reference3 = ref evt_HurtHit;
						eventDispatcherComponent4 = eventDispatcherComponent5;
						num = 1;
					}
					else
					{
						unit = attacker;
						reference3 = ref evt_HurtHit;
						eventDispatcherComponent4 = eventDispatcherComponent5;
						num = 7;
					}
					continue;
				}
				case 7:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					num2 = ((Unit)(unit)).LogicId;
					goto IL_0150;
				case 4:
					{
						EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
						reference.DefenderId = defenderId;
						evt_HurtHit.HurtCollider = hitCollider;
						evt_HurtHit.SubSkill = self.CP.subskillConfig;
						Evt_HurtHit evt_HurtHit2 = evt_HurtHit;
						HurtSystem.FillHurtHit((Unit)(self.CP.attacker), (Unit)(self.CP.defender), (ColliderInfo)(hitCollider), ref *(Evt_HurtHit*)((UIntPtr)(&evt_HurtHit2)));
						((EventSystem)(Singleton<EventSystem>.Instance)).PublishPresentation((Scene)(((Entity)(self)).DomainScene()), in *(Evt_HurtHit*)((UIntPtr)(&evt_HurtHit2)));
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_HurtHit2));
						return;
					}
					IL_0183:
					defenderId = num3;
					reference = ref reference4;
					eventDispatcherComponent2 = eventDispatcherComponent6;
					num = 4;
					continue;
					IL_0150:
					attackerId = num2;
					reference6 = ref reference2;
					eventDispatcherComponent9 = eventDispatcherComponent3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((305232188));
			goto IL_0114;
		}

		public unsafe static void SyncAttackInfo(this BattleComponent self, CSubSkill subskillConfig, bool IsBackHit, bool changeState, EInputKey stateEventName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0009;
			}
			goto IL_017e;
			IL_017e:
			num = 7;
			goto IL_0009;
			IL_0009:
			AttackInfo attackInfo10 = default;
			int num6 = default;
			AttackInfo attackInfo = default;
			CSubSkillParam cSubSkillParam = default;
			AttackInfo attackInfo6 = default;
			int num5 = default;
			AttackInfo attackInfo3 = default;
			int num3 = default;
			TSVector tSVector3 = default;
			CSubSkillParam cSubSkillParam3 = default;
			AttackInfo attackInfo7 = default;
			Unit unit = default;
			AttackInfo attackInfo4 = default;
			TSVector tSVector = default;
			while (true)
			{
				AttackInfo attackInfo12;
				int num7;
				AttackInfo attackInfo9;
				CSubSkillParam cSubSkillParam2;
				AttackInfo attackInfo2;
				int num2;
				AttackInfo attackInfo5;
				int num4;
				AttackInfo attackInfo11;
				Unit unit2;
				AttackInfo attackInfo8;
				TSVector tSVector2;
				switch (num)
				{
				case 9:
					attackInfo12 = attackInfo10;
					num7 = TraceRt.WI((num6), (ExprUtility.Add((1077085767), (-767837763))));
					goto IL_046b;
				case 3:
					attackInfo9 = attackInfo;
					cSubSkillParam2 = cSubSkillParam;
					TraceRt.WO((cSubSkillParam2), (309795003));
					goto IL_04eb;
				case 13:
					attackInfo6.IsBackHit = (byte)num5 != 0;
					attackInfo9 = ((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo;
					cSubSkillParam2 = cSubSkillParam3;
					if (TraceRt.On)
					{
						cSubSkillParam = cSubSkillParam2;
						attackInfo = attackInfo9;
						num = 3;
						continue;
					}
					goto IL_04eb;
				case 8:
					attackInfo2 = attackInfo3;
					num2 = TraceRt.WI((num3), (237911470));
					goto IL_044b;
				case 11:
					attackInfo3.SkillId = num3;
					attackInfo12 = ((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo;
					num7 = self.CP.attackerCurrentSkillIndex;
					if (TraceRt.On)
					{
						num6 = num7;
						attackInfo10 = attackInfo12;
						num = 9;
						continue;
					}
					goto IL_046b;
				case 4:
					attackInfo5 = attackInfo6;
					num4 = TraceRt.WI((num5), (ExprUtility.Multiply((491059849), (902500166))));
					goto IL_04cb;
				case 12:
					if ((((CSubSkillParam)(cSubSkillParam3)).PowerXz) < ((0)))
					{
						num = 2;
						continue;
					}
					goto IL_02de;
				case 7:
				{
					tSVector3 = ((Unit)(self.CP.attacker)).Forward;
					tSVector3.y = (0);
					tSVector3 = ((TSVector*)((nint)(&tSVector3)))->normalized;
					_ = self.CP.defenderFSMComp;
					bool flag = (((NumericComponent)(self.CP.defenderNumericComp)).GetFinalValue((ENumericId)(2))) > ((ExprUtility.Multiply((-1691519837), (0))));
					cSubSkillParam3 = ((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo.curSkillParam;
					bool flag2 = ((FSMComponent)(self.CP.defenderFSMComp)).CurrentLeafStateTag() == (cfg.action.EActionType)13;
					cSubSkillParam3 = ((CSubSkill)(subskillConfig)).GetSubSkillParam((EAttackResult)((int)((Unit)(self.CP.attacker)).GetAttackResult()), ((flag ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((changeState ? ((byte)1) : ((byte)0))) != 0, (EInputKey)((int)stateEventName));
					if (cSubSkillParam3 != null)
					{
						num = 12;
						continue;
					}
					goto IL_02de;
				}
				case 0:
					attackInfo11 = attackInfo7;
					unit2 = unit;
					TraceRt.WO((unit2), (488889692));
					goto IL_048b;
				case 15:
					attackInfo10.SubSkillIndex = num6;
					((CSubSkill)(((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo.SubSkillConfigClone)).Copy((CSubSkill)(subskillConfig));
					attackInfo11 = ((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo;
					unit2 = self.CP.attacker;
					if (TraceRt.On)
					{
						unit = unit2;
						attackInfo7 = attackInfo11;
						num = 0;
						continue;
					}
					goto IL_048b;
				case 5:
					attackInfo8 = attackInfo4;
					tSVector2 = __TraceHelpers.W_TSVector((tSVector), (ExprUtility.Xor((-811272880), (-569978841))));
					goto IL_04ab;
				case 2:
					tSVector3 = ((-1)) * (tSVector3);
					IsBackHit = (IsBackHit ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					goto IL_02de;
				case 16:
					attackInfo7.Attacker = unit;
					attackInfo8 = ((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo;
					tSVector2 = tSVector3;
					if (TraceRt.On)
					{
						tSVector = tSVector2;
						attackInfo4 = attackInfo8;
						num = 5;
						continue;
					}
					goto IL_04ab;
				case 6:
					attackInfo4.AttackDirection = tSVector;
					attackInfo5 = ((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo;
					num4 = (IsBackHit ? 1 : 0);
					if (TraceRt.On)
					{
						num5 = num4;
						attackInfo6 = attackInfo5;
						num = 4;
						continue;
					}
					goto IL_04cb;
				case 14:
					attackInfo2 = ((HurtComponent)(self.CP.defenderHurtComp)).AttackInfo;
					num2 = ((CCommonSkill)(self.CP.attackerCurrentSkill.SkillConfig)).Id;
					if (TraceRt.On)
					{
						num3 = num2;
						attackInfo3 = attackInfo2;
						num = 8;
						continue;
					}
					goto IL_044b;
				case 1:
					{
						attackInfo.curSkillParam = cSubSkillParam;
						((HurtComponent)(self.CP.defenderHurtComp)).SetLastAtker((Unit)(self.CP.attacker));
						return;
					}
					IL_044b:
					num3 = num2;
					attackInfo3 = attackInfo2;
					num = 11;
					continue;
					IL_04ab:
					tSVector = tSVector2;
					attackInfo4 = attackInfo8;
					num = 6;
					continue;
					IL_046b:
					num6 = num7;
					attackInfo10 = attackInfo12;
					num = 15;
					continue;
					IL_048b:
					unit = unit2;
					attackInfo7 = attackInfo11;
					num = 16;
					continue;
					IL_04eb:
					cSubSkillParam = cSubSkillParam2;
					attackInfo = attackInfo9;
					num = 1;
					continue;
					IL_02de:
					num = 14;
					continue;
					IL_04cb:
					num5 = num4;
					attackInfo6 = attackInfo5;
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E2((93000952), (IsBackHit ? 1 : 0), (changeState ? 1 : 0));
			goto IL_017e;
		}

		public static void ChangeFSMState(this BattleComponent self, CSubSkill subskillConfig, EInputKey stateEventName, bool bBackHit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_007d;
			IL_007d:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					BattleComponentSystem.ProcessAttackResult((BattleComponent)(self), (Unit)(self.CP.attacker), (Unit)(self.CP.defender), (EAttackResult)((int)((AttackComponent)(self.CP.attackComp)).AttackResult), (CSubSkill)(subskillConfig));
					return;
				case 1:
					Log.Info((string)(ZString.Format((string)("角色{0} 跳转: {1}"), (((Unit)(self.CP.defender)).Id), (EInputKey)((int)stateEventName))));
					((BattleComponent)(self)).SyncAttackInfo((CSubSkill)(subskillConfig), ((bBackHit ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, (EInputKey)((int)stateEventName));
					((FSMComponent)(self.CP.defenderFSMComp)).AddVariable((string)("Target"), (Unit)(self.CP.attacker));
					((FSMComponent)(self.CP.defenderFSMComp)).TryManualCondition((EInputKey)((int)stateEventName));
					((FSMComponent)(self.CP.defenderFSMComp)).CheckAnyState();
					if (((AttackComponent)(self.CP.attackComp)).AttackResult == (EAttackResult)2)
					{
						goto IL_001f;
					}
					return;
				}
				break;
				IL_001f:
				num = 0;
			}
			TraceRt.E1((317239917), (bBackHit ? 1 : 0));
			goto IL_007d;
		}

		public unsafe static void Pause(this BattleComponent self)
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
			{
				((Entity)(self)).SetBattlePaused((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				Scene scene = ((Entity)(self)).DomainScene();
				Evt_PauseBattle evt_PauseBattle = default;
				((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_PauseBattle*)((UIntPtr)(&evt_PauseBattle)));
				return;
			}
			}
			TraceRt.E0((ExprUtility.Xor((1541149658), (1394002219))));
			goto IL_0021;
		}

		public unsafe static void Resume(this BattleComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				((Entity)(self)).SetBattlePaused((((byte)(0))) != 0);
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				Scene scene = ((Entity)(self)).DomainScene();
				Evt_ResumeBattle evt_ResumeBattle = default;
				((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_ResumeBattle*)((UIntPtr)(&evt_ResumeBattle)));
				return;
			}
			}
			TraceRt.E0((458994920));
			goto IL_0020;
		}

		public static void PreEnterFrame(this BattleComponent self, FP fixedDeltaTime, List<Unit> units)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<Unit>.Enumerator enumerator = units.GetEnumerator();
				try
				{
					Unit current = default;
					TimelineComponent timelineComponent = default;
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								num = (((Unit)(current)).WillFreeze ? 4 : 2);
								continue;
							case 4:
								((Unit)(current)).FreezeFrames = (((Unit)(current)).WillFreezeFrames);
								((Unit)(current)).WillFreeze = (((byte)(0))) != 0;
								((Unit)(current)).WillFreezeFrames = (0);
								break;
							case 3:
								break;
							case 1:
							{
								((UnitTimeComponent)(((Entity)(current)).GetComponent<UnitTimeComponent>())).EnterFrame((fixedDeltaTime));
								TimelineComponent timelineComponent2 = ((Entity)(current)).GetComponent<TimelineComponent>();
								if (timelineComponent2 == null)
								{
									timelineComponent = timelineComponent2;
									num = 3;
								}
								else
								{
									timelineComponent = timelineComponent2;
									num = 6;
								}
								continue;
							}
							case 6:
								((TimelineComponent)(timelineComponent)).PreEnterFrame((fixedDeltaTime));
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								return;
							case 2:
								if (!((Unit)(current)).Freeze)
								{
									num = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			int num2 = 0x44CB89E ^ 54061707;
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_0020;
		}

		public static void EnterFrame1(this BattleComponent self, FP fixedDeltaTime, List<Unit> units)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				BattleComponentSystem.SkillTick((BattleComponent)(self), (fixedDeltaTime), (List<Unit>)(units));
				return;
			}
			int num2 = 31597269;
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0020;
		}

		public static void EnterFrame2(this BattleComponent self, FP fixedDeltaTime, List<Unit> units)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0095;
			IL_0095:
			num = 0;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_002b;
				case 1:
					if (((BattleScriptComponent)(battleScriptComponent)).bInBattleSettle)
					{
						return;
					}
					goto IL_002b;
				case 3:
					{
						((PassiveSkillMgrComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<PassiveSkillMgrComponent>())).Tick();
						BattleComponentSystem.TickBT((BattleComponent)(self), (fixedDeltaTime));
						BattleComponentSystem.CheckPuppetEvent((BattleComponent)(self));
						((BattleComponent)(self)).ProcessAttackTest((List<Unit>)(units));
						BattleComponentSystem.RefreshNumeric((BattleComponent)(self), (List<Unit>)(units));
						BattleComponentSystem.CheckDelayDeadAndBreakDefence((BattleComponent)(self));
						return;
					}
					IL_002b:
					num = 3;
					continue;
				}
				break;
			}
			int num2 = 0x60025559 ^ 2060644351;
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0095;
		}

		public static void LateEnterFrame(this BattleComponent self, FP fixedDeltaTime, List<Unit> units)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004f;
			IL_004f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<Unit>.Enumerator enumerator = units.GetEnumerator();
				try
				{
					ColliderComponent colliderComponent2 = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								ColliderComponent colliderComponent = ((Entity)(enumerator.Current)).GetComponent<ColliderComponent>();
								if (colliderComponent == null)
								{
									colliderComponent2 = colliderComponent;
									num = 0;
								}
								else
								{
									colliderComponent2 = colliderComponent;
									num = 3;
								}
								continue;
							}
							case 0:
								break;
							case 3:
								((ColliderComponent)(colliderComponent2)).LateFixedUpdate();
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			int num2 = 74903730;
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_004f;
		}

		private static void SkillTick(this BattleComponent self, FP fixedDeltaTime, List<Unit> units)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<Unit>.Enumerator enumerator = units.GetEnumerator();
				try
				{
					HurtComponent hurtComponent = default;
					Unit current = default;
					int num2 = default;
					AttackInfo attackInfo = default;
					while (true)
					{
						num = 5;
						while (true)
						{
							AttackInfo attackInfo2;
							int num3;
							switch (num)
							{
							case 2:
								hurtComponent = ((Entity)(current)).GetComponent<HurtComponent>();
								if (hurtComponent != null)
								{
									num = 3;
									continue;
								}
								break;
							case 3:
								attackInfo2 = ((HurtComponent)(hurtComponent)).AttackInfo;
								num3 = 0;
								if (TraceRt.On)
								{
									num2 = num3;
									attackInfo = attackInfo2;
									num = 6;
									continue;
								}
								goto IL_018f;
							case 1:
								((SkillComponent)(((Entity)(current)).GetComponent<SkillComponent>())).EnterFrame((fixedDeltaTime));
								((TimelineComponent)(((Entity)(current)).GetComponent<TimelineComponent>())).EnterFrame((fixedDeltaTime));
								if (!((Entity)(current)).IsDisposed)
								{
									num = 2;
									continue;
								}
								break;
							case 5:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 6:
								attackInfo2 = attackInfo;
								num3 = TraceRt.WI((num2), (376674074));
								goto IL_018f;
							default:
								current = enumerator.Current;
								if (!((Unit)(current)).Freeze)
								{
									num = 1;
									continue;
								}
								break;
							case 4:
								{
									attackInfo.Hit = (byte)num2 != 0;
									break;
								}
								IL_018f:
								num2 = num3;
								attackInfo = attackInfo2;
								num = 4;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			int num4 = 57604979;
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E1((num4), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0040;
		}

		private static void RefreshNumeric(this BattleComponent self, List<Unit> units)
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
			{
				List<TeamEntity>.Enumerator enumerator = ((TeamComponent)(((Entity)(((Entity)(self)).Domain)).GetComponent<TeamComponent>())).GetAllTeam().GetEnumerator();
				try
				{
					NumericComponent numericComponent = default;
					while (true)
					{
						IL_00a6:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								((NumericComponent)(numericComponent)).RefreshNumeric((((byte)(0))) != 0);
								break;
							case 2:
								break;
							default:
							{
								NumericComponent numericComponent2 = ((Entity)(enumerator.Current)).GetComponent<NumericComponent>();
								if (numericComponent2 == null)
								{
									numericComponent = numericComponent2;
									num = 2;
								}
								else
								{
									numericComponent = numericComponent2;
									num = 0;
								}
								continue;
							}
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0070;
							}
							goto IL_00a6;
							continue;
							end_IL_0070:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
				{
					List<Unit>.Enumerator enumerator2 = units.GetEnumerator();
					try
					{
						NumericComponent numericComponent3 = default;
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									break;
								case 2:
									if (!enumerator2.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								default:
								{
									NumericComponent numericComponent4 = ((Entity)(enumerator2.Current)).GetComponent<NumericComponent>();
									if (numericComponent4 == null)
									{
										numericComponent3 = numericComponent4;
										num = 0;
									}
									else
									{
										numericComponent3 = numericComponent4;
										num = 1;
									}
									continue;
								}
								case 1:
									((NumericComponent)(numericComponent3)).RefreshNumeric((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
									break;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
			TraceRt.E0((222067532));
			goto IL_0021;
		}

		private static void CheckDelayDeadAndBreakDefence(this BattleComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_002c;
			IL_002c:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				List<TeamEntity>.Enumerator enumerator = ((TeamComponent)(((Entity)(((Entity)(self)).Domain)).GetComponent<TeamComponent>())).GetAllTeam().GetEnumerator();
				try
				{
					TeamEntity current = default;
					Unit unit = default;
					FSMComponent fSMComponent = default;
					SkillComponent skillComponent = default;
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								unit = ((TeamEntity)(current)).GetCurMainMember();
								fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
								skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
								num = ((!((TeamEntity)(current)).DoDead) ? 4 : 1);
								continue;
							case 5:
								if (skillComponent.bDelayBreakDefense)
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								((TeamEntity)(current)).TryDead((((byte)(0))) != 0);
								break;
							case 2:
								BattleComponentSystem.RealBreakDefence((BattleComponent)(self), (Unit)(unit));
								break;
							case 4:
								if (((FSMComponent)(fSMComponent)).DoBreakDefense)
								{
									num = 5;
									continue;
								}
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((ExprUtility.Add((260729919), (124062173))));
			goto IL_002c;
		}

		private static void RealBreakDefence(this BattleComponent self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00cf;
			IL_00cf:
			num = 2;
			goto IL_000b;
			IL_000b:
			FSMComponent fSMComponent2 = default;
			SkillComponent skillComponent3 = default;
			int num4 = default;
			Evt_PointEvent evt_PointEvent = default;
			Unit unit6 = default;
			ref Evt_PointEvent reference3 = default;
			Unit unit5 = default;
			Unit unit3 = default;
			ref Evt_PointEvent reference = default;
			int unitId = default;
			while (true)
			{
				FSMComponent fSMComponent;
				SkillComponent skillComponent2;
				int num3;
				Unit unit4;
				ref Evt_PointEvent reference2;
				int num2;
				switch (num)
				{
				case 0:
					fSMComponent = fSMComponent2;
					skillComponent2 = skillComponent3;
					num3 = TraceRt.WI((num4), (ExprUtility.Xor((-821325673), (-650566365))));
					goto IL_01f9;
				case 4:
				{
					FSMComponent fSMComponent3 = fSMComponent2;
					skillComponent3.bDelayBreakDefense = (byte)num4 != 0;
					((FSMComponent)(fSMComponent3)).TryManualCondition((EInputKey)(28));
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = ((Unit)(unit)).RootUnit
					};
					Unit unit7 = ((Unit)(unit)).RootUnit;
					if (unit7 == null)
					{
						unit6 = unit7;
						reference3 = ref evt_PointEvent;
						unit5 = unit;
						num = 5;
					}
					else
					{
						unit6 = unit7;
						reference3 = ref evt_PointEvent;
						unit5 = unit;
						num = 3;
					}
					continue;
				}
				case 3:
					unit4 = unit5;
					reference2 = ref reference3;
					num2 = ((Unit)(unit6)).LogicId;
					goto IL_022c;
				case 2:
				{
					fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					SkillComponent skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					NumericComponent numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).BattleInfo((EBattleInfoType)(5), (string)(ZString.Format((string)("BattleLog: Batlle {0} breakDefence {1}"), (string)(((Unit)(unit)).Name()), (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(21))))));
					((NumericComponent)(numericComponent)).Modify((ENumericId)(21), ((1)));
					((FSMComponent)(fSMComponent)).DoBreakDefense = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					skillComponent2 = skillComponent;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num4 = num3;
						skillComponent3 = skillComponent2;
						fSMComponent2 = fSMComponent;
						num = 0;
						continue;
					}
					goto IL_01f9;
				}
				case 5:
					unit4 = unit5;
					reference2 = ref reference3;
					num2 = 0;
					goto IL_022c;
				case 1:
					{
						Unit unit2 = unit3;
						reference.UnitId = unitId;
						evt_PointEvent.Team = ((Entity)(unit)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
						evt_PointEvent.TeamId = ((Entity)(unit)).BelongTeamId();
						evt_PointEvent.EventID = BPDef.BreakDefense;
						((Entity)(unit2)).FireBattlePoint((evt_PointEvent));
						return;
					}
					IL_01f9:
					num4 = num3;
					skillComponent3 = skillComponent2;
					fSMComponent2 = fSMComponent;
					num = 4;
					continue;
					IL_022c:
					unitId = num2;
					reference = ref reference2;
					unit3 = unit4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((433998217));
			goto IL_00cf;
		}

		private unsafe static void TickBT(this BattleComponent self, FP fixedDeltaTime)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_003d;
			IL_003d:
			num = 2;
			goto IL_0009;
			IL_0009:
			BattleScriptComponent battleScriptComponent = default;
			List<TeamEntity> list = default;
			List<TeamEntity> list6 = default;
			TeamEntity teamEntity6 = default;
			TeamEntity teamEntity3 = default;
			int num4 = default;
			List<TeamEntity> list4 = default;
			List<TeamEntity> list2 = default;
			int num2 = default;
			TeamEntity teamEntity = default;
			BattleTurnInfo battleTurnInfo = default;
			BTComponent bTComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					battleScriptComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((BattleScriptComponent)(battleScriptComponent)).Tick();
					if (((BattleScriptComponent)(battleScriptComponent)).IsRealStartBattle())
					{
						num = 3;
						continue;
					}
					goto IL_03ca;
				case 3:
					{
						PooledObject<List<TeamEntity>> pooledObject = ListPool<TeamEntity>.Get(out *(List<TeamEntity>*)((UIntPtr)(&list)));
						try
						{
							num = 7;
							while (true)
							{
								List<TeamEntity> list3;
								int num3;
								TeamEntity teamEntity2;
								List<TeamEntity> list5;
								int num5;
								TeamEntity teamEntity4;
								switch (num)
								{
								case 4:
								{
									list3 = list;
									list6 = list;
									TeamEntity teamEntity7 = list[ExprUtility.Xor((-2097817526), (-2097817525))];
									teamEntity6 = list[0];
									num3 = 0;
									TeamEntity teamEntity5;
									teamEntity2 = (teamEntity5 = teamEntity7);
									if (TraceRt.On)
									{
										teamEntity3 = teamEntity2;
										num4 = num3;
										list4 = list3;
										num = 2;
										continue;
									}
									goto IL_0282;
								}
								case 5:
									list2[num2] = teamEntity;
									goto IL_0213;
								case 6:
									list5 = list2;
									num5 = num2;
									teamEntity4 = teamEntity;
									TraceRt.WS((338635120));
									goto IL_02a6;
								case 8:
									battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
									if (battleTurnInfo != null)
									{
										num = 1;
										continue;
									}
									goto IL_0213;
								case 0:
								{
									list4[num4] = teamEntity3;
									list5 = list6;
									num5 = ExprUtility.Xor((-2097817526), (-2097817525));
									TeamEntity teamEntity5;
									teamEntity4 = (teamEntity5 = teamEntity6);
									if (TraceRt.On)
									{
										teamEntity = teamEntity4;
										num2 = num5;
										list2 = list5;
										num = 6;
										continue;
									}
									goto IL_02a6;
								}
								default:
									((TeamComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<TeamComponent>())).GetAllTeam((List<TeamEntity>)(list));
									if (list.Count >= 2)
									{
										num = 8;
										continue;
									}
									goto IL_0213;
								case 2:
									list3 = list4;
									num3 = num4;
									teamEntity2 = teamEntity3;
									TraceRt.WS((388967977));
									goto IL_0282;
								case 1:
									if (battleTurnInfo.AttackerTeamID == ((TeamEntity)(list[1])).TeamId)
									{
										num = 4;
										continue;
									}
									goto IL_0213;
								case 3:
									{
										List<TeamEntity>.Enumerator enumerator = list.GetEnumerator();
										try
										{
											while (true)
											{
												IL_02e9:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 0:
														if (!enumerator.MoveNext())
														{
															goto end_IL_02c9;
														}
														num = 1;
														continue;
													case 2:
														((Graph)(((BTComponent)(bTComponent)).BT)).UpdateGraph((fixedDeltaTime));
														break;
													default:
														bTComponent = ((Entity)(enumerator.Current)).GetComponent<BTComponent>();
														if (bTComponent != null)
														{
															num = 2;
															continue;
														}
														break;
													}
													goto IL_02e9;
													continue;
													end_IL_02c9:
													break;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									IL_0213:
									num = 3;
									continue;
									IL_0282:
									teamEntity3 = teamEntity2;
									num4 = num3;
									list4 = list3;
									num = 0;
									continue;
									IL_02a6:
									teamEntity = teamEntity4;
									num2 = num5;
									list2 = list5;
									num = 5;
									continue;
								}
								break;
							}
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
						goto IL_03ca;
					}
					IL_03ca:
					switch (0)
					{
					}
					((BattleScriptComponent)(battleScriptComponent)).ClearInputEvent();
					BattleExternalCalls.TickFrameLog((BattleScriptComponent)(battleScriptComponent));
					((BattleScriptComponent)(battleScriptComponent)).TickCurFrame();
					return;
				}
				break;
			}
			int num6 = 469490499;
			long serializedValue = fixedDeltaTime._serializedValue;
			TraceRt.E1((num6), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_003d;
		}

		private static void CheckInput(this BattleComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<TeamEntity>.Enumerator enumerator = ((TeamComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<TeamComponent>())).GetAllTeam().GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						List<Unit>.Enumerator enumerator2 = ((TeamEntity)(enumerator.Current)).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00be:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator2.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00ae;
									}
									((EventDispatcherComponent)(((Entity)(enumerator2.Current)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
									goto IL_00be;
									continue;
									end_IL_00ae:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((75318535));
			goto IL_0040;
		}

		private static void CheckPuppetEvent(this BattleComponent self)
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
			{
				List<TeamEntity>.Enumerator enumerator = ((TeamComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<TeamComponent>())).GetAllTeam().GetEnumerator();
				try
				{
					PuppetOwnerComponent puppetOwnerComponent = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						List<Unit>.Enumerator enumerator2 = ((TeamEntity)(enumerator.Current)).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00f3:
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										puppetOwnerComponent = ((Entity)(enumerator2.Current)).GetComponent<PuppetOwnerComponent>();
										if (puppetOwnerComponent != null)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										((PuppetOwnerComponent)(puppetOwnerComponent)).FirePuppetEvent();
										break;
									case 1:
										if (enumerator2.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_00a8;
									}
									goto IL_00f3;
									continue;
									end_IL_00a8:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((375532665));
			goto IL_0029;
		}
	}
}
