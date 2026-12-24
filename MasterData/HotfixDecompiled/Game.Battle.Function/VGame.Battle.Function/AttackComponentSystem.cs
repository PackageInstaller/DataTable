namespace VGame.Battle.Function
{
	[FriendOf(typeof(AttackComponent))]
	public static class AttackComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_AttackComponent_ResetSystem : ResetSystem<AttackComponent>
		{
			protected override void Reset(AttackComponent self)
			{
				AttackComponentSystem.Reset((AttackComponent)(self));
			}
		}

		[EntitySystem]
		private static void Reset(this AttackComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((AttackComponent)(self)).ReInit();
				return;
			}
			TraceRt.E0((ExprUtility.Add((279961355), (32073757))));
			goto IL_0038;
		}

		public static void ReInit(this AttackComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((AttackComponent)(self)).Turn = (0);
				((AttackComponent)(self)).AttackResult = (EAttackResult)(ExprUtility.Multiply((-1691519837), (0)));
				((AttackComponent)(self)).bHoldAttackResult = (((byte)(0))) != 0;
				((AttackComponent)(self)).AttackSessionId = (ExprUtility.Multiply((-1691519837), (0)));
				return;
			}
			TraceRt.E0((166746732));
			goto IL_002f;
		}

		public static void SetPrCorrection(this AttackComponent self, int timelineID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_015e;
			IL_015e:
			num = 6;
			goto IL_000b;
			IL_000b:
			AttackComponent attackComponent4 = default;
			int num5 = default;
			Unit unit = default;
			BattleScriptComponent battleScriptComponent = default;
			AttackComponent attackComponent2 = default;
			int num3 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				AttackComponent attackComponent3;
				int num4;
				AttackComponent attackComponent;
				int num2;
				switch (num)
				{
				case 3:
					attackComponent4.lastTimeline = num5;
					unit = ((Entity)(self)).GetParent<Unit>();
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				case 8:
					((BattleScriptComponent)(battleScriptComponent)).GetCurTurn();
					_ = ((BattleScriptComponent)(battleScriptComponent)).TurnList.Count;
					return;
				case 7:
					attackComponent2.lastTimeline = num3;
					((AttackComponent)(self)).Clear((timelineID));
					attackComponent3 = self;
					num4 = timelineID;
					if (TraceRt.On)
					{
						num5 = num4;
						attackComponent4 = attackComponent3;
						num = 2;
						continue;
					}
					goto IL_0245;
				case 9:
					teamEntity = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					if (((TeamEntity)(teamEntity)).IsManualInputTeam())
					{
						return;
					}
					num = 0;
					continue;
				case 10:
					attackComponent = attackComponent2;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((-874359693), (1223083197))));
					goto IL_0227;
				case 4:
					if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						num = 9;
						continue;
					}
					return;
				case 0:
					if (((Unit)(unit)).Type == (EEntityType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						continue;
					}
					goto IL_01cc;
				case 11:
					((AttackComponent)(self)).Turn = (((TeamEntity)(teamEntity)).atkTurn);
					goto IL_01cc;
				case 2:
					attackComponent3 = attackComponent4;
					num4 = TraceRt.WI((num5), (262424950));
					goto IL_0245;
				case 1:
					if (((Entity)(teamEntity)).GetComponent<BlackboardComponent>() != null)
					{
						num = 8;
						continue;
					}
					return;
				case 6:
					{
						attackComponent = self;
						num2 = timelineID;
						if (TraceRt.On)
						{
							num3 = num2;
							attackComponent2 = attackComponent;
							num = 10;
							continue;
						}
						goto IL_0227;
					}
					IL_01cc:
					num = 1;
					continue;
					IL_0245:
					num5 = num4;
					attackComponent4 = attackComponent3;
					num = 3;
					continue;
					IL_0227:
					num3 = num2;
					attackComponent2 = attackComponent;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E1((425044140), (timelineID));
			goto IL_015e;
		}

		public static void Clear(this AttackComponent self, int timelineID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00ca;
			IL_00ca:
			num = 8;
			goto IL_000b;
			IL_000b:
			List<EActionTag> list = default;
			List<EActionTag> list3 = default;
			int num3 = default;
			AttackComponent attackComponent2 = default;
			while (true)
			{
				List<EActionTag> list4;
				AttackComponent attackComponent;
				int num2;
				List<EActionTag> list2;
				switch (num)
				{
				case 0:
					list4 = list;
					TraceRt.WS((168235516));
					goto IL_013d;
				case 8:
					if (self.lastTimeline == timelineID)
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					list3.Clear();
					attackComponent = self;
					num2 = -1;
					if (TraceRt.On)
					{
						num3 = num2;
						attackComponent2 = attackComponent;
						num = 1;
						continue;
					}
					goto IL_016f;
				case 5:
					list2 = list3;
					TraceRt.WS((ExprUtility.Multiply((-737219895), (329342039))));
					goto IL_0155;
				case 7:
					attackComponent2.lastTimeline = num3;
					return;
				case 1:
					attackComponent = attackComponent2;
					num2 = TraceRt.WI((num3), (265500199));
					goto IL_016f;
				case 6:
					list4 = ((AttackComponent)(self)).curActionTag;
					if (TraceRt.On)
					{
						list = list4;
						num = 0;
						continue;
					}
					goto IL_013d;
				case 4:
					{
						list.Clear();
						list2 = ((AttackComponent)(self)).curResultActionTag;
						if (TraceRt.On)
						{
							list3 = list2;
							num = 5;
							continue;
						}
						goto IL_0155;
					}
					IL_013d:
					list = list4;
					num = 4;
					continue;
					IL_0155:
					list3 = list2;
					num = 2;
					continue;
					IL_016f:
					num3 = num2;
					attackComponent2 = attackComponent;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E1((470326417), (timelineID));
			goto IL_00ca;
		}

		public static void SetActionTags(this AttackComponent self, BattleTurnInfo info, bool bAttacker)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_0008;
			}
			goto IL_0067;
			IL_0067:
			num = 5;
			goto IL_0008;
			IL_0008:
			EActionTag[] array = default;
			List<EActionTag> list = default;
			List<EActionTag> list7 = default;
			EActionTag[] array3 = default;
			List<EActionTag> list5 = default;
			List<EActionTag> list10 = default;
			EActionTag[] array6 = default;
			int num3 = default;
			List<EActionTag> list3 = default;
			while (true)
			{
				List<EActionTag> list6;
				EActionTag[] array2;
				List<EActionTag> list8;
				EActionTag[] array4;
				List<EActionTag> list4;
				List<EActionTag> list9;
				EActionTag[] array5;
				List<EActionTag> list2;
				int num2;
				switch (num)
				{
				case 0:
					list6 = ((AttackComponent)(self)).curActionTag;
					array2 = ((CAttackCombo)(info.comboInfo)).ActionTag;
					if (TraceRt.On)
					{
						array = array2;
						list = list6;
						num = 2;
						continue;
					}
					goto IL_02dc;
				case 10:
					list8 = list7;
					array4 = array3;
					TraceRt.WS((505754557));
					goto IL_0316;
				case 2:
					list6 = list;
					array2 = array;
					TraceRt.WS((244254310));
					goto IL_02dc;
				case 14:
					list5.Clear();
					if (!((BattleTurnInfo)(info)).bPerform)
					{
						if (bAttacker)
						{
							num = 0;
							continue;
						}
						goto IL_00cd;
					}
					num = (bAttacker ? 17 : 6);
					continue;
				case 15:
					list10.AddRange(array6);
					return;
				case 8:
					list4 = list5;
					TraceRt.WS((50354741));
					goto IL_02c3;
				case 1:
					list7.AddRange(array3);
					return;
				case 17:
					list8 = ((AttackComponent)(self)).curActionTag;
					array4 = ((CPerformAction)(info.performAtkInfo)).ActionTag;
					if (TraceRt.On)
					{
						array3 = array4;
						list7 = list8;
						num = 10;
						continue;
					}
					goto IL_0316;
				case 11:
					list9 = list10;
					array5 = array6;
					TraceRt.WS((ExprUtility.Add((-1141241452), (1614959495))));
					goto IL_0334;
				case 16:
					list2 = ((AttackComponent)(self)).curActionTag;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						list3 = list2;
						num = 12;
						continue;
					}
					goto IL_02f8;
				case 3:
					if (!((AttackComponent)(self)).curActionTag.Contains((EActionTag)ExprUtility.Multiply((-1691519837), (0))))
					{
						num = 16;
						continue;
					}
					return;
				case 9:
					list9 = ((AttackComponent)(self)).curActionTag;
					array5 = ((CPerformAction)(info.performDefInfo)).ActionTag;
					if (TraceRt.On)
					{
						array6 = array5;
						list10 = list9;
						num = 11;
						continue;
					}
					goto IL_0334;
				case 6:
					if (info.performDefInfo != null)
					{
						num = 9;
						continue;
					}
					return;
				case 5:
					list4 = ((AttackComponent)(self)).curActionTag;
					if (TraceRt.On)
					{
						list5 = list4;
						num = 8;
						continue;
					}
					goto IL_02c3;
				case 4:
					list3.Add((EActionTag)num3);
					return;
				case 12:
					list2 = list3;
					num2 = num3;
					TraceRt.WS((403366550));
					goto IL_02f8;
				case 7:
					{
						list.AddRange(array);
						goto IL_00cd;
					}
					IL_0316:
					array3 = array4;
					list7 = list8;
					num = 1;
					continue;
					IL_00cd:
					num = 3;
					continue;
					IL_02f8:
					num3 = num2;
					list3 = list2;
					num = 4;
					continue;
					IL_0334:
					array6 = array5;
					list10 = list9;
					num = 15;
					continue;
					IL_02dc:
					array = array2;
					list = list6;
					num = 7;
					continue;
					IL_02c3:
					list5 = list4;
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E1((430147265), (bAttacker ? 1 : 0));
			goto IL_0067;
		}

		public static void SetDamageJumpTextInfo(this AttackComponent self, DamageJumpTextInfo info)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 3;
			goto IL_0008;
			IL_0008:
			AttackComponent attackComponent = default;
			DamageJumpTextInfo damageJumpTextInfo = default;
			while (true)
			{
				AttackComponent attackComponent2;
				DamageJumpTextInfo damageJumpTextInfo2;
				switch (num)
				{
				case 1:
					attackComponent2 = attackComponent;
					damageJumpTextInfo2 = damageJumpTextInfo;
					TraceRt.WS((ExprUtility.Xor((145539515), (284082051))));
					goto IL_0094;
				case 3:
					attackComponent2 = self;
					damageJumpTextInfo2 = info;
					if (TraceRt.On)
					{
						damageJumpTextInfo = damageJumpTextInfo2;
						attackComponent = attackComponent2;
						num = 1;
						continue;
					}
					goto IL_0094;
				case 2:
					{
						attackComponent.dmgJmpTxtInfo = damageJumpTextInfo;
						self.dmgJmpTxtInfo.bSet = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_0094:
					damageJumpTextInfo = damageJumpTextInfo2;
					attackComponent = attackComponent2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-95000467), (-593210014))));
			goto IL_004a;
		}

		public static void CancelDamageJumpTextInfo(this AttackComponent self)
		{
			self.dmgJmpTxtInfo.bSet = (byte)(0) != 0;
		}
	}
}
