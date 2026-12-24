namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	public class WaitMoveStartHandler : ABTActionTaskHandler<WaitMoveStart>
	{
		protected override void OnExecute(WaitMoveStart task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0255;
			IL_0255:
			num = 8;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			WaitMoveStart waitMoveStart5 = default;
			WaitMoveStart waitMoveStart4 = default;
			int num3 = default;
			BattleTurnInfo battleTurnInfo = default;
			TeamEntity teamEntity3 = default;
			TeamEntity teamEntity2 = default;
			WaitMoveStart waitMoveStart2 = default;
			while (true)
			{
				WaitMoveStart waitMoveStart6;
				BattleScriptComponent battleScriptComponent2;
				WaitMoveStart waitMoveStart3;
				int num2;
				WaitMoveStart waitMoveStart;
				TeamEntity teamEntity;
				switch (num)
				{
				case 11:
					waitMoveStart6 = task;
					battleScriptComponent2 = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (TraceRt.On)
					{
						battleScriptComponent = battleScriptComponent2;
						waitMoveStart5 = waitMoveStart6;
						num = 0;
						continue;
					}
					goto IL_0277;
				case 3:
					waitMoveStart5.battleSpt = battleScriptComponent;
					if (task.battleSpt != null)
					{
						num = 12;
						continue;
					}
					goto IL_01fd;
				case 5:
					waitMoveStart3 = waitMoveStart4;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((1162540867), (-1080237731))));
					goto IL_02b2;
				case 10:
					waitMoveStart4.bAttacker = (byte)num3 != 0;
					if (battleTurnInfo.bEnd)
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					teamEntity3 = ((Entity)(((Task)(task)).Agent<Entity>())).GetParent<TeamEntity>();
					waitMoveStart = task;
					teamEntity = ((BattleScriptComponent)(task.battleSpt)).GetOtherTeam((TeamEntity)(teamEntity3));
					if (TraceRt.On)
					{
						teamEntity2 = teamEntity;
						waitMoveStart2 = waitMoveStart;
						num = 1;
						continue;
					}
					goto IL_0294;
				case 12:
					if (((BattleScriptComponent)(task.battleSpt)).IsInBattle())
					{
						num = 7;
						continue;
					}
					goto IL_01fd;
				case 0:
					waitMoveStart6 = waitMoveStart5;
					battleScriptComponent2 = battleScriptComponent;
					TraceRt.WO((battleScriptComponent2), (ExprUtility.Multiply((1798326543), (-650199925))));
					goto IL_0277;
				case 4:
					((ActionTask)(task)).EndAction((((byte)(1))) != 0);
					return;
				case 8:
					if (((Task)(task)).agent != null)
					{
						num = 11;
						continue;
					}
					return;
				case 9:
					waitMoveStart2.target = teamEntity2;
					((TeamEntity)(teamEntity3)).SetAIState((EAIStateType)(1));
					battleTurnInfo = ((BattleScriptComponent)(task.battleSpt)).GetTurnInfo();
					waitMoveStart3 = task;
					num2 = ((battleTurnInfo.AttackerTeamID == ((TeamEntity)(teamEntity3)).TeamId) ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						waitMoveStart4 = waitMoveStart3;
						num = 5;
						continue;
					}
					goto IL_02b2;
				case 1:
					waitMoveStart = waitMoveStart2;
					teamEntity = teamEntity2;
					TraceRt.WO((teamEntity), (14413235));
					goto IL_0294;
				case 6:
					{
						((ActionTask)(task)).EndAction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_02b2:
					num3 = num2;
					waitMoveStart4 = waitMoveStart3;
					num = 10;
					continue;
					IL_0277:
					battleScriptComponent = battleScriptComponent2;
					waitMoveStart5 = waitMoveStart6;
					num = 3;
					continue;
					IL_01fd:
					num = 6;
					continue;
					IL_0294:
					teamEntity2 = teamEntity;
					waitMoveStart2 = waitMoveStart;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((15838429));
			goto IL_0255;
		}

		protected override void OnStop(WaitMoveStart task, bool interrupted)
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
				((TeamEntity)(((Entity)(((Task)(task)).Agent<Entity>())).GetParent<TeamEntity>())).SetAIState((EAIStateType)(0));
				return;
			}
			TraceRt.E1((10182141), (interrupted ? 1 : 0));
			goto IL_0041;
		}

		protected unsafe override void OnUpdate(WaitMoveStart task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_01ac;
			IL_01ac:
			num = 7;
			goto IL_000c;
			IL_000c:
			FSMComponent fSMComponent = default;
			BattleTurnInfo battleTurnInfo = default;
			SkillComponent skillComponent = default;
			TeamEntity teamEntity = default;
			bool flag2 = default;
			bool flag3 = default;
			BlackboardComponent blackboardComponent = default;
			BlackboardComponent blackboardComponent2 = default;
			SkillComponent skillComponent2 = default;
			int num5 = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				int num3;
				bool flag4;
				int num4;
				switch (num)
				{
				case 14:
					num = ((((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag != ExprUtility.Xor((-2097817526), (-2097817525))) ? 12 : 2);
					continue;
				case 11:
					if (battleTurnInfo.bEnd)
					{
						goto IL_03f7;
					}
					num = 14;
					continue;
				case 18:
					num = ((!((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)(18))) ? 4 : 19);
					continue;
				case 5:
				{
					TSVector tSVector = ((Unit)(((TeamEntity)(teamEntity)).GetCurMainMember())).Position;
					TSVector tSVector2 = (((Unit)(((TeamEntity)(task.target)).GetCurMainMember())).Position) - (tSVector);
					tSVector2.y = (0);
					flag2 = ((BattleScriptComponent)(task.battleSpt)).GenerateAttackCombo((TeamEntity)(teamEntity), (((TSVector*)((nint)(&tSVector2)))->magnitude), ((flag3 ? ((byte)1) : ((byte)0))) != 0);
					goto IL_04c2;
				}
				case 3:
					((ActionTask)(task)).EndAction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 7:
				{
					teamEntity = ((Entity)(((Task)(task)).Agent<Entity>())).GetParent<TeamEntity>();
					Unit unit = ((TeamEntity)(teamEntity)).GetCurMainMember();
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					blackboardComponent = ((Entity)(teamEntity)).GetComponent<BlackboardComponent>();
					blackboardComponent2 = ((Entity)(task.target)).GetComponent<BlackboardComponent>();
					skillComponent2 = ((Entity)(((TeamEntity)(task.target)).GetCurMainMember())).GetComponent<SkillComponent>();
					flag2 = (byte)(0) != 0;
					if (task.battleSpt != null)
					{
						num = 10;
						continue;
					}
					goto IL_01a0;
				}
				case 0:
				{
					bool flag6 = (byte)num5 != 0;
					flag3 = flag | flag6;
					if (!((SkillComponent)(skillComponent2)).bInDodge)
					{
						num = 9;
						continue;
					}
					goto IL_04c2;
				}
				case 4:
					num3 = (((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)(200)) ? 1 : 0);
					goto IL_04ed;
				case 9:
					num = (((BattleScriptComponent)(task.battleSpt)).bFake ? 6 : 5);
					continue;
				case 15:
					battleTurnInfo = ((BattleScriptComponent)(task.battleSpt)).GetTurnInfo();
					flag4 = (byte)(0) != 0;
					if (battleTurnInfo.comboInfo != null)
					{
						num = 1;
						continue;
					}
					goto IL_0397;
				case 16:
				{
					bool flag5 = ((BattleScriptComponent)(task.battleSpt)).IsAttackerReady();
					flag2 = flag | flag5;
					goto IL_04c2;
				}
				case 17:
					((ActionTask)(task)).EndAction((((byte)(1))) != 0);
					return;
				case 1:
					flag4 = ((TbChangeAtk)(((Tables)(CfgManager.tables)).TbChangeAtk)).Get((((CAttackCombo)(battleTurnInfo.comboInfo)).OwnerID), (((CAttackCombo)(battleTurnInfo.comboInfo)).Id)) != null;
					goto IL_0397;
				case 2:
					num4 = 1;
					goto IL_04df;
				case 6:
					flag2 = ((BattleScriptComponent)(task.battleSpt)).IsSkillCanInput((Unit)(((TeamEntity)(teamEntity)).GetCurMainMember()), (CAttackCombo)(battleTurnInfo.comboInfo)) | flag3;
					goto IL_04c2;
				case 10:
					if (((BattleScriptComponent)(task.battleSpt)).IsInBattle())
					{
						if (blackboardComponent == null || blackboardComponent2 == null)
						{
							return;
						}
						num = 15;
						continue;
					}
					goto IL_01a0;
				case 12:
					num4 = ((((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag == 2) ? 1 : 0);
					goto IL_04df;
				case 19:
					num3 = 1;
					goto IL_04ed;
				case 8:
					flag = (byte)num2 != 0;
					num = (task.bAttacker ? 18 : 16);
					continue;
				case 20:
					{
						((ActionTask)(task)).EndAction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_03f7:
					num = 17;
					continue;
					IL_01a0:
					num = 3;
					continue;
					IL_04df:
					num2 = num4;
					num = 8;
					continue;
					IL_0397:
					if (!flag4)
					{
						num = 11;
						continue;
					}
					goto IL_03f7;
					IL_04c2:
					if (flag2)
					{
						num = 20;
						continue;
					}
					return;
					IL_04ed:
					num5 = num3;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((102403343));
			goto IL_01ac;
		}
	}
}
