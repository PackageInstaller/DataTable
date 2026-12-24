namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	public class WaitBeHurtHandler : ABTActionTaskHandler<WaitBeHurt>
	{
		protected override void OnExecute(WaitBeHurt task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_01d0;
			IL_01d0:
			num = 11;
			goto IL_000b;
			IL_000b:
			WaitBeHurt waitBeHurt5 = default;
			BattleScriptComponent battleScriptComponent2 = default;
			WaitBeHurt waitBeHurt = default;
			TeamEntity teamEntity = default;
			int num3 = default;
			WaitBeHurt waitBeHurt8 = default;
			TeamEntity teamEntity3 = default;
			WaitBeHurt waitBeHurt3 = default;
			while (true)
			{
				WaitBeHurt waitBeHurt2;
				TeamEntity teamEntity2;
				WaitBeHurt waitBeHurt7;
				int num2;
				WaitBeHurt waitBeHurt4;
				BattleScriptComponent battleScriptComponent;
				WaitBeHurt waitBeHurt6;
				TeamEntity teamEntity4;
				switch (num)
				{
				case 6:
					if (!((BattleScriptComponent)(task.battleSpt)).IsInBattle())
					{
						goto IL_00ed;
					}
					num = 4;
					continue;
				case 11:
					if (((Task)(task)).agent != null)
					{
						num = 13;
						continue;
					}
					return;
				case 14:
					waitBeHurt5.battleSpt = battleScriptComponent2;
					if (task.battleSpt != null)
					{
						num = 6;
						continue;
					}
					goto IL_00ed;
				case 0:
					waitBeHurt2 = waitBeHurt;
					teamEntity2 = teamEntity;
					TraceRt.WO((teamEntity2), (300622562));
					goto IL_031d;
				case 13:
					waitBeHurt7 = task;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						waitBeHurt8 = waitBeHurt7;
						num = 9;
						continue;
					}
					goto IL_02c7;
				case 3:
					waitBeHurt4 = waitBeHurt5;
					battleScriptComponent = battleScriptComponent2;
					TraceRt.WO((battleScriptComponent), (411333586));
					goto IL_02ff;
				case 5:
					waitBeHurt8.bSpIdel = (byte)num3 != 0;
					waitBeHurt6 = task;
					teamEntity4 = ((Entity)(((Task)(task)).Agent<Entity>())).GetParent<TeamEntity>();
					if (TraceRt.On)
					{
						teamEntity3 = teamEntity4;
						waitBeHurt3 = waitBeHurt6;
						num = 8;
						continue;
					}
					goto IL_02e2;
				case 2:
					if (((BattleScriptComponent)(task.battleSpt)).GetTurnInfo().bEnd)
					{
						num = 12;
						continue;
					}
					return;
				case 9:
					waitBeHurt7 = waitBeHurt8;
					num2 = TraceRt.WI((num3), (ExprUtility.Multiply((968249355), (329922787))));
					goto IL_02c7;
				case 8:
					waitBeHurt6 = waitBeHurt3;
					teamEntity4 = teamEntity3;
					TraceRt.WO((teamEntity4), (188743374));
					goto IL_02e2;
				case 15:
					waitBeHurt3.team = teamEntity3;
					((TeamEntity)(task.team)).SetAIState((EAIStateType)(3));
					waitBeHurt4 = task;
					battleScriptComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (TraceRt.On)
					{
						battleScriptComponent2 = battleScriptComponent;
						waitBeHurt5 = waitBeHurt4;
						num = 3;
						continue;
					}
					goto IL_02ff;
				case 4:
					waitBeHurt2 = task;
					teamEntity2 = ((BattleScriptComponent)(task.battleSpt)).GetOtherTeam((TeamEntity)(task.team));
					if (TraceRt.On)
					{
						teamEntity = teamEntity2;
						waitBeHurt = waitBeHurt2;
						num = 0;
						continue;
					}
					goto IL_031d;
				case 7:
					((WaitBeHurtHandler)(this)).FinishTask((WaitBeHurt)(task), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 12:
					((WaitBeHurtHandler)(this)).FinishTask((WaitBeHurt)(task), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 10:
					{
						waitBeHurt.target = teamEntity;
						if (((Entity)(task.team)).GetComponent<BlackboardComponent>() != null)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_031d:
					teamEntity = teamEntity2;
					waitBeHurt = waitBeHurt2;
					num = 10;
					continue;
					IL_02e2:
					teamEntity3 = teamEntity4;
					waitBeHurt3 = waitBeHurt6;
					num = 15;
					continue;
					IL_02ff:
					battleScriptComponent2 = battleScriptComponent;
					waitBeHurt5 = waitBeHurt4;
					num = 14;
					continue;
					IL_00ed:
					num = 7;
					continue;
					IL_02c7:
					num3 = num2;
					waitBeHurt8 = waitBeHurt7;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((97037623));
			goto IL_01d0;
		}

		protected void GetFakeAtkSkill(WaitBeHurt task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_008a;
			IL_008a:
			num = 3;
			goto IL_000b;
			IL_000b:
			CFakeAttack cFakeAttack = default;
			WaitBeHurt waitBeHurt2 = default;
			int num3 = default;
			while (true)
			{
				WaitBeHurt waitBeHurt;
				int num2;
				switch (num)
				{
				case 3:
				{
					BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					BattleTurnInfo battleTurnInfo = ((BattleScriptComponent)(task.battleSpt)).GetTurnInfo();
					cFakeAttack = ((BattleScriptComponent)(battleScriptComponent)).GetFakeAtkSkill((TeamEntity)(task.team), (CAttackCombo)(battleTurnInfo.comboInfo));
					if (cFakeAttack != null)
					{
						num = 4;
						continue;
					}
					return;
				}
				case 0:
					waitBeHurt = waitBeHurt2;
					num2 = TraceRt.WI((num3), (325212669));
					goto IL_00fa;
				case 2:
					waitBeHurt2.fakeAtkKey = (EInputKey)num3;
					return;
				case 4:
					{
						waitBeHurt = task;
						num2 = (int)BattleScriptComponentSystem.GetInputKey((string)(((CFakeAttack)(cFakeAttack)).InputList));
						if (TraceRt.On)
						{
							num3 = num2;
							waitBeHurt2 = waitBeHurt;
							num = 0;
							continue;
						}
						goto IL_00fa;
					}
					IL_00fa:
					num3 = num2;
					waitBeHurt2 = waitBeHurt;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((206223945));
			goto IL_008a;
		}

		protected void TryReleaseSpIdel(WaitBeHurt task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00e2;
			IL_00e2:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			WaitBeHurt waitBeHurt = default;
			while (true)
			{
				WaitBeHurt waitBeHurt2;
				int num3;
				switch (num)
				{
				case 0:
					if (task.fakeAtkKey != EInputKey.None)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)((int)task.fakeAtkKey), (((byte)(0))) != 0, (TeamEntity)(task.team), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					waitBeHurt2 = task;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						waitBeHurt = waitBeHurt2;
						num = 3;
						continue;
					}
					goto IL_0119;
				case 3:
					waitBeHurt2 = waitBeHurt;
					num3 = TraceRt.WI((num2), (299525274));
					goto IL_0119;
				case 2:
					if (task.bSpIdel)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					{
						waitBeHurt.fakeAtkKey = (EInputKey)num2;
						return;
					}
					IL_0119:
					num2 = num3;
					waitBeHurt = waitBeHurt2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((0x77744983 ^ 2038707811));
			goto IL_00e2;
		}

		protected void FinishTask(WaitBeHurt task, bool bEndAction = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_007d;
			IL_007d:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((WaitBeHurtHandler)(this)).TryReleaseSpIdel((WaitBeHurt)(task));
					((TeamEntity)(task.team)).SetAIState((EAIStateType)(ExprUtility.Multiply((-1691519837), (0))));
					if (bEndAction)
					{
						goto IL_0063;
					}
					return;
				case 0:
					((ActionTask)(task)).EndAction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				break;
				IL_0063:
				num = 0;
			}
			TraceRt.E1((330383688), (bEndAction ? 1 : 0));
			goto IL_007d;
		}

		protected override void OnStop(WaitBeHurt task, bool interrupted)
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
				((WaitBeHurtHandler)(this)).FinishTask((WaitBeHurt)(task), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E1((465846499), (interrupted ? 1 : 0));
			goto IL_0038;
		}

		protected override void OnUpdate(WaitBeHurt task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 29;
				goto IL_000c;
			}
			goto IL_04c0;
			IL_04c0:
			num = 0;
			goto IL_000c;
			IL_000c:
			int num11 = default;
			WaitBeHurt waitBeHurt2 = default;
			int num8 = default;
			int num2 = default;
			SkillComponent skillComponent = default;
			bool flag2 = default;
			BattleTurnInfo battleTurnInfo = default;
			int num12 = default;
			FSMComponent fSMComponent = default;
			int num17 = default;
			Unit unit = default;
			int num5 = default;
			bool flag = default;
			int num3 = default;
			int num14 = default;
			int num15 = default;
			while (true)
			{
				int num6;
				int num4;
				WaitBeHurt waitBeHurt;
				int num7;
				int num9;
				int num13;
				int num16;
				int num18;
				int num10;
				switch (num)
				{
				case 15:
					num6 = num11;
					num4 = 1;
					goto IL_0660;
				case 7:
					if (!task.bSpIdel)
					{
						num = 14;
						continue;
					}
					return;
				case 4:
					waitBeHurt = waitBeHurt2;
					num7 = TraceRt.WI((num8), (ExprUtility.Add((1981716995), (-1930449571))));
					goto IL_06b8;
				case 26:
					num9 = num2;
					if (!((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)task.fakeAtkKey)))
					{
						num2 = num9;
						num = 28;
						continue;
					}
					goto IL_069a;
				case 5:
					if (task.fakeAtkKey != EInputKey.None)
					{
						if (!flag2)
						{
							num = 19;
							continue;
						}
						goto IL_02ec;
					}
					return;
				case 25:
					((WaitBeHurtHandler)(this)).FinishTask((WaitBeHurt)(task), (((byte)(1))) != 0);
					return;
				case 6:
					((WaitBeHurtHandler)(this)).FinishTask((WaitBeHurt)(task), (((byte)(1))) != 0);
					return;
				case 18:
					num = ((!battleTurnInfo.bEnd) ? 27 : 13);
					continue;
				case 10:
					if (((TeamEntity)(task.target)).IsInPreCast())
					{
						return;
					}
					num = 25;
					continue;
				case 31:
					waitBeHurt2.bSpIdel = (byte)num8 != 0;
					return;
				case 0:
					num = (((BattleScriptComponent)(task.battleSpt)).IsInBattle() ? 8 : 6);
					continue;
				case 11:
				{
					int num19 = num12;
					if (((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag != (1))
					{
						num17 = num19;
						num = 20;
					}
					else
					{
						num17 = num19;
						num = 12;
					}
					continue;
				}
				case 2:
					num9 = num2;
					if (task.fakeAtkKey != EInputKey.None)
					{
						num2 = num9;
						num = 26;
						continue;
					}
					goto IL_069a;
				case 19:
					if (((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)task.fakeAtkKey)))
					{
						goto IL_02ec;
					}
					return;
				case 8:
					unit = ((TeamEntity)(task.team)).GetCurMainMember();
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					if (((FSMComponent)(fSMComponent)).HasManualCondition())
					{
						return;
					}
					num = 3;
					continue;
				case 23:
					num13 = num11;
					if (((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag != 2)
					{
						num11 = num13;
						num = 21;
						continue;
					}
					goto IL_0652;
				case 28:
					num9 = num2;
					((WaitBeHurtHandler)(this)).TryReleaseSpIdel((WaitBeHurt)(task));
					goto IL_069a;
				case 12:
					num16 = num17;
					num18 = 1;
					goto IL_0626;
				case 17:
					if (!battleTurnInfo.bAtkStart)
					{
						return;
					}
					num = 10;
					continue;
				case 32:
					num9 = num5;
					flag = (byte)num3 != 0;
					if (task.bSpIdel)
					{
						num2 = num9;
						num = 2;
						continue;
					}
					goto IL_069a;
				case 27:
					num = ((((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag == 4) ? 1 : 33);
					continue;
				case 30:
					((WaitBeHurtHandler)(this)).FinishTask((WaitBeHurt)(task), (((byte)(1))) != 0);
					return;
				case 14:
					if (task.fakeAtkKey == EInputKey.None)
					{
						num = 24;
						continue;
					}
					goto IL_0195;
				case 24:
					((WaitBeHurtHandler)(this)).GetFakeAtkSkill((WaitBeHurt)(task));
					goto IL_0195;
				case 20:
					num16 = num17;
					num18 = ((((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag == 2) ? 1 : 0);
					goto IL_0626;
				case 22:
					num13 = num14;
					flag2 = (byte)num15 != 0;
					if (((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag != (1))
					{
						num11 = num13;
						num = 23;
						continue;
					}
					goto IL_0652;
				case 13:
					((WaitBeHurtHandler)(this)).FinishTask((WaitBeHurt)(task), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 3:
					battleTurnInfo = ((BattleScriptComponent)(task.battleSpt)).GetTurnInfo();
					num = ((task.battleSpt == null) ? 30 : 18);
					continue;
				case 1:
					num10 = (battleTurnInfo.bAtkStart ? 1 : 0);
					goto IL_05fc;
				case 21:
					num6 = num11;
					num4 = ((((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag == 11) ? 1 : 0);
					goto IL_0660;
				case 33:
					num10 = 0;
					goto IL_05fc;
				case 16:
					Log.Info((string)(ZString.Concat((string)("BattleInfo: WaitBeHurt "), (string)(((Unit)(unit)).Id.ToString()), (string)(" "), (string)(task.fakeAtkKey.ToString()))));
					((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)((int)task.fakeAtkKey), (((byte)(1))) != 0, (TeamEntity)(task.team), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					waitBeHurt = task;
					num7 = 1;
					if (TraceRt.On)
					{
						num8 = num7;
						waitBeHurt2 = waitBeHurt;
						num = 4;
						continue;
					}
					goto IL_06b8;
				case 9:
					{
						if (num2 != 0)
						{
							num = 17;
							continue;
						}
						if (flag)
						{
							num = 7;
							continue;
						}
						return;
					}
					IL_0660:
					num3 = num4;
					num5 = num6;
					num = 32;
					continue;
					IL_02ec:
					num = 16;
					continue;
					IL_05fc:
					num12 = num10;
					num = 11;
					continue;
					IL_069a:
					num2 = num9;
					num = 9;
					continue;
					IL_0195:
					num = 5;
					continue;
					IL_06b8:
					num8 = num7;
					waitBeHurt2 = waitBeHurt;
					num = 31;
					continue;
					IL_0626:
					num15 = num18;
					num14 = num16;
					num = 22;
					continue;
					IL_0652:
					num11 = num13;
					num = 15;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((763775020), (988898367))));
			goto IL_04c0;
		}
	}
}
