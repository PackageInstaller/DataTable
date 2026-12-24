namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	public class InputMoveToHandler : ABTActionTaskHandler<InputMoveTo>
	{
		private static readonly FP RunEndOffset = (FP)(-690150853);

		protected override void OnExecute(InputMoveTo task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_02ac;
			IL_02ac:
			num = 7;
			goto IL_000b;
			IL_000b:
			InputMoveTo inputMoveTo10 = default;
			int num5 = default;
			InputMoveTo inputMoveTo13 = default;
			TeamEntity teamEntity3 = default;
			BattleTurnInfo battleTurnInfo = default;
			InputMoveTo inputMoveTo5 = default;
			int num3 = default;
			CMoveSkill cMoveSkill = default;
			InputMoveTo inputMoveTo12 = default;
			int num7 = default;
			int num9 = default;
			InputMoveTo inputMoveTo16 = default;
			InputMoveTo inputMoveTo3 = default;
			object obj = default;
			BattleScriptComponent battleScriptComponent2 = default;
			InputMoveTo inputMoveTo2 = default;
			InputMoveTo inputMoveTo6 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				InputMoveTo inputMoveTo9;
				int num4;
				InputMoveTo inputMoveTo14;
				TeamEntity teamEntity4;
				InputMoveTo inputMoveTo4;
				int num2;
				InputMoveTo inputMoveTo15;
				int num8;
				InputMoveTo inputMoveTo11;
				int num6;
				InputMoveTo inputMoveTo7;
				object obj2;
				InputMoveTo inputMoveTo;
				BattleScriptComponent battleScriptComponent;
				InputMoveTo inputMoveTo8;
				TeamEntity teamEntity2;
				switch (num)
				{
				case 22:
					inputMoveTo9 = inputMoveTo10;
					num4 = TraceRt.WI((num5), (198852967));
					goto IL_04d5;
				case 8:
					inputMoveTo14 = inputMoveTo13;
					teamEntity4 = teamEntity3;
					TraceRt.WO((teamEntity4), (0xDE5819E ^ 324759691));
					goto IL_0499;
				case 16:
					inputMoveTo10.bAttacker = (byte)num5 != 0;
					if (battleTurnInfo.bEnd)
					{
						num = 9;
						continue;
					}
					return;
				case 20:
					if (!((BattleScriptComponent)(task.battleSpt)).IsInBattle())
					{
						goto IL_0351;
					}
					num = 14;
					continue;
				case 24:
					battleTurnInfo = ((BattleScriptComponent)(task.battleSpt)).GetTurnInfo();
					inputMoveTo9 = task;
					num4 = ((battleTurnInfo.AttackerTeamID == ((TeamEntity)(task.team)).TeamId) ? 1 : 0);
					if (TraceRt.On)
					{
						num5 = num4;
						inputMoveTo10 = inputMoveTo9;
						num = 22;
						continue;
					}
					goto IL_04d5;
				case 4:
					inputMoveTo4 = inputMoveTo5;
					num2 = TraceRt.WI((num3), (45617705 ^ 0xF9A23F));
					goto IL_04b7;
				case 11:
					inputMoveTo13.target = teamEntity3;
					cMoveSkill = ((InputMoveToHandler)(this)).GetSpIdelSkill((InputMoveTo)(task));
					if (cMoveSkill != null)
					{
						num = 6;
						continue;
					}
					goto IL_0269;
				case 21:
					inputMoveTo12.bInputMoveSkill = (byte)num7 != 0;
					inputMoveTo15 = task;
					num8 = 0;
					if (TraceRt.On)
					{
						num9 = num8;
						inputMoveTo16 = inputMoveTo15;
						num = 23;
						continue;
					}
					goto IL_0421;
				case 15:
					inputMoveTo11 = inputMoveTo12;
					num6 = TraceRt.WI((num7), (352318085));
					goto IL_0404;
				case 2:
					((ActionTask)(task)).EndAction((((byte)(1))) != 0);
					return;
				case 17:
					inputMoveTo7 = inputMoveTo3;
					obj2 = obj;
					TraceRt.WO((obj2), (514210351));
					goto IL_047b;
				case 14:
					inputMoveTo14 = task;
					teamEntity4 = ((BattleScriptComponent)(task.battleSpt)).GetOtherTeam((TeamEntity)(task.team));
					if (TraceRt.On)
					{
						teamEntity3 = teamEntity4;
						inputMoveTo13 = inputMoveTo14;
						num = 8;
						continue;
					}
					goto IL_0499;
				case 6:
					inputMoveTo4 = task;
					num2 = (int)BattleScriptComponentSystem.GetInputKey((string)(((CMoveSkill)(cMoveSkill)).InputList));
					if (TraceRt.On)
					{
						num3 = num2;
						inputMoveTo5 = inputMoveTo4;
						num = 4;
						continue;
					}
					goto IL_04b7;
				case 13:
					inputMoveTo16.bInputMove = (byte)num9 != 0;
					inputMoveTo = task;
					battleScriptComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (TraceRt.On)
					{
						battleScriptComponent2 = battleScriptComponent;
						inputMoveTo2 = inputMoveTo;
						num = 18;
						continue;
					}
					goto IL_043f;
				case 7:
					if (((Task)(task)).agent != null)
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					inputMoveTo8 = inputMoveTo6;
					teamEntity2 = teamEntity;
					TraceRt.WO((teamEntity2), (362452656));
					goto IL_045d;
				case 9:
					((InputMoveToHandler)(this)).FinishTask((InputMoveTo)(task), (((byte)(1))) != 0);
					return;
				case 23:
					inputMoveTo15 = inputMoveTo16;
					num8 = TraceRt.WI((num9), (318504697));
					goto IL_0421;
				case 1:
					inputMoveTo11 = task;
					num6 = 0;
					if (TraceRt.On)
					{
						num7 = num6;
						inputMoveTo12 = inputMoveTo11;
						num = 15;
						continue;
					}
					goto IL_0404;
				case 19:
					inputMoveTo2.battleSpt = battleScriptComponent2;
					inputMoveTo8 = task;
					teamEntity2 = ((Entity)(((Task)(task)).Agent<Entity>())).GetParent<TeamEntity>();
					if (TraceRt.On)
					{
						teamEntity = teamEntity2;
						inputMoveTo6 = inputMoveTo8;
						num = 5;
						continue;
					}
					goto IL_045d;
				case 0:
					inputMoveTo6.team = teamEntity;
					((TeamEntity)(task.team)).SetAIState((EAIStateType)(2));
					inputMoveTo7 = task;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						inputMoveTo3 = inputMoveTo7;
						num = 17;
						continue;
					}
					goto IL_047b;
				case 3:
					inputMoveTo5.spIdleKey = (EInputKey)num3;
					goto IL_0269;
				case 10:
					inputMoveTo3.moveSkillOwner = (Unit)obj;
					if (task.battleSpt != null)
					{
						num = 20;
						continue;
					}
					goto IL_0351;
				case 18:
					{
						inputMoveTo = inputMoveTo2;
						battleScriptComponent = battleScriptComponent2;
						TraceRt.WO((battleScriptComponent), (307846057));
						goto IL_043f;
					}
					IL_04b7:
					num3 = num2;
					inputMoveTo5 = inputMoveTo4;
					num = 3;
					continue;
					IL_0499:
					teamEntity3 = teamEntity4;
					inputMoveTo13 = inputMoveTo14;
					num = 11;
					continue;
					IL_045d:
					teamEntity = teamEntity2;
					inputMoveTo6 = inputMoveTo8;
					num = 0;
					continue;
					IL_0351:
					num = 2;
					continue;
					IL_043f:
					battleScriptComponent2 = battleScriptComponent;
					inputMoveTo2 = inputMoveTo;
					num = 19;
					continue;
					IL_047b:
					obj = obj2;
					inputMoveTo3 = inputMoveTo7;
					num = 10;
					continue;
					IL_0404:
					num7 = num6;
					inputMoveTo12 = inputMoveTo11;
					num = 21;
					continue;
					IL_04d5:
					num5 = num4;
					inputMoveTo10 = inputMoveTo9;
					num = 16;
					continue;
					IL_0421:
					num9 = num8;
					inputMoveTo16 = inputMoveTo15;
					num = 13;
					continue;
					IL_0269:
					num = 24;
					continue;
				}
				break;
			}
			TraceRt.E0((493285533));
			goto IL_02ac;
		}

		protected CMoveSkill GetMoveSkill(InputMoveTo task, FP dis, FP rangeMin, FP rangeMax)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((rangeMax) >= (dis))
					{
						return null;
					}
					goto IL_0039;
				case 1:
					if ((rangeMin) <= (dis))
					{
						num = 2;
						continue;
					}
					goto IL_0039;
				case 0:
					{
						return ((BattleScriptComponent)(task.battleSpt)).GetMoveSkill((TeamEntity)(task.team), ((dis) - (rangeMin)), ((dis) - (rangeMax)));
					}
					IL_0039:
					num = 0;
					continue;
				}
				break;
			}
			int num2 = 177034260;
			long serializedValue = dis._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = rangeMin._serializedValue;
			int num4 = (int)(serializedValue2 ^ (serializedValue2 >> 32));
			long serializedValue3 = rangeMax._serializedValue;
			TraceRt.E3((num2), (num3), (num4), ((int)(serializedValue3 ^ (serializedValue3 >> 32))));
			goto IL_0041;
		}

		protected CMoveSkill GetSpIdelSkill(InputMoveTo task)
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
				return ((BattleScriptComponent)(task.battleSpt)).GetSpIdelSkill((TeamEntity)(task.team));
			}
			TraceRt.E0((221837005));
			goto IL_0020;
		}

		protected void TryReleaseMoveSkill(InputMoveTo task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00a3;
			IL_00a3:
			num = 5;
			goto IL_0008;
			IL_0008:
			InputMoveTo inputMoveTo4 = default;
			int num5 = default;
			InputMoveTo inputMoveTo2 = default;
			int num3 = default;
			while (true)
			{
				InputMoveTo inputMoveTo3;
				int num4;
				InputMoveTo inputMoveTo;
				int num2;
				switch (num)
				{
				case 3:
					inputMoveTo3 = inputMoveTo4;
					num4 = TraceRt.WI((num5), (270207855));
					goto IL_0176;
				case 2:
					inputMoveTo = inputMoveTo2;
					num2 = TraceRt.WI((num3), (166319096));
					goto IL_015b;
				case 6:
					inputMoveTo4.bInputMoveSkill = (byte)num5 != 0;
					return;
				case 0:
					inputMoveTo2.curSkillKey = (EInputKey)num3;
					inputMoveTo3 = task;
					num4 = 0;
					if (TraceRt.On)
					{
						num5 = num4;
						inputMoveTo4 = inputMoveTo3;
						num = 3;
						continue;
					}
					goto IL_0176;
				case 5:
					if (task.curSkillKey == EInputKey.None)
					{
						num = 4;
						continue;
					}
					goto IL_0098;
				case 7:
					((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)((int)task.curSkillKey), (((byte)(0))) != 0, (TeamEntity)(task.team), (((byte)(0))) != 0, (((byte)(0))) != 0);
					inputMoveTo = task;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						inputMoveTo2 = inputMoveTo;
						num = 2;
						continue;
					}
					goto IL_015b;
				case 4:
					{
						if (task.bInputMoveSkill)
						{
							goto IL_0098;
						}
						return;
					}
					IL_015b:
					num3 = num2;
					inputMoveTo2 = inputMoveTo;
					num = 0;
					continue;
					IL_0098:
					num = 7;
					continue;
					IL_0176:
					num5 = num4;
					inputMoveTo4 = inputMoveTo3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((310815701));
			goto IL_00a3;
		}

		protected void TryReleaseMove(InputMoveTo task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0086;
			IL_0086:
			num = 4;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			InputMoveTo inputMoveTo2 = default;
			while (true)
			{
				InputMoveTo inputMoveTo;
				int num2;
				switch (num)
				{
				case 2:
					((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)(18), (TSVector.zero), (TeamEntity)(task.team));
					inputMoveTo = task;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						inputMoveTo2 = inputMoveTo;
						num = 0;
						continue;
					}
					goto IL_00cb;
				case 4:
					if (task.bInputMove)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					inputMoveTo2.bInputMove = (byte)num3 != 0;
					return;
				case 0:
					{
						inputMoveTo = inputMoveTo2;
						num2 = TraceRt.WI((num3), (181138568));
						goto IL_00cb;
					}
					IL_00cb:
					num3 = num2;
					inputMoveTo2 = inputMoveTo;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((59735920));
			goto IL_0086;
		}

		protected void FinishTask(InputMoveTo task, bool bEndAction = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0154;
			IL_0154:
			num = 5;
			goto IL_0008;
			IL_0008:
			InputMoveTo inputMoveTo2 = default;
			int num3 = default;
			while (true)
			{
				InputMoveTo inputMoveTo;
				int num2;
				switch (num)
				{
				case 4:
					((ActionTask)(task)).EndAction((((byte)(1))) != 0);
					return;
				case 10:
					inputMoveTo = inputMoveTo2;
					num2 = TraceRt.WI((num3), (323085193));
					goto IL_01d9;
				case 8:
					((TeamEntity)(task.team)).SetAIState((EAIStateType)(0));
					if (bEndAction)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					inputMoveTo2.bInMoveSkill = (byte)num3 != 0;
					goto IL_010c;
				case 1:
					((SkillComponent)(((Entity)(task.moveSkillOwner)).GetComponent<SkillComponent>())).CurMoveSkillType = (EMoveSkillType)(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0117;
				case 0:
					if (task.bInMoveSkill)
					{
						num = 9;
						continue;
					}
					goto IL_010c;
				case 6:
					if (task.moveSkillOwner != ((TeamEntity)(task.team)).GetCurMainMember())
					{
						num = 7;
						continue;
					}
					goto IL_01c1;
				case 5:
					((InputMoveToHandler)(this)).TryReleaseMoveSkill((InputMoveTo)(task));
					((InputMoveToHandler)(this)).TryReleaseMove((InputMoveTo)(task));
					if (task.moveSkillOwner != null)
					{
						num = 6;
						continue;
					}
					goto IL_0117;
				case 7:
					Log.Error((string)("在AI移动阶段发生主控变化！"));
					goto IL_01c1;
				case 9:
					{
						inputMoveTo = task;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							inputMoveTo2 = inputMoveTo;
							num = 10;
							continue;
						}
						goto IL_01d9;
					}
					IL_01c1:
					num = 1;
					continue;
					IL_01d9:
					num3 = num2;
					inputMoveTo2 = inputMoveTo;
					num = 3;
					continue;
					IL_0117:
					num = 0;
					continue;
					IL_010c:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((-925549997), (-489784912))), (bEndAction ? 1 : 0));
			goto IL_0154;
		}

		protected override void OnStop(InputMoveTo task, bool interrupted)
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
				((InputMoveToHandler)(this)).FinishTask((InputMoveTo)(task), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			}
			TraceRt.E1((152822885), (interrupted ? 1 : 0));
			goto IL_0020;
		}

		protected unsafe override void OnUpdate(InputMoveTo task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 46;
				goto IL_000c;
			}
			goto IL_1189;
			IL_1189:
			num = 73;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			SkillComponent skillComponent = default;
			FSMComponent fSMComponent2 = default;
			InputMoveTo inputMoveTo5 = default;
			int num6 = default;
			SkillComponent skillComponent2 = default;
			InputMoveTo inputMoveTo23 = default;
			int num38 = default;
			int num35 = default;
			InputMoveTo inputMoveTo21 = default;
			InputMoveTo inputMoveTo16 = default;
			int num24 = default;
			FSMComponent fSMComponent = default;
			BattleTurnInfo battleTurnInfo = default;
			InputMoveTo inputMoveTo3 = default;
			int num4 = default;
			InputMoveTo inputMoveTo = default;
			int num2 = default;
			InputMoveTo inputMoveTo15 = default;
			Unit unit3 = default;
			bool flag7 = default;
			bool flag6 = default;
			TSVector tSVector = default;
			InputMoveTo inputMoveTo19 = default;
			InputMoveTo inputMoveTo13 = default;
			int num21 = default;
			int num14 = default;
			CAttackCombo comboInfo2 = default;
			FP fP = default;
			EInputKey eInputKey = default;
			bool flag5 = default;
			int num23 = default;
			CAttackCombo comboInfo = default;
			CMoveSkill cMoveSkill = default;
			int num19 = default;
			InputMoveTo inputMoveTo11 = default;
			FP fP2 = default;
			bool flag4 = default;
			InputMoveTo inputMoveTo10 = default;
			int num18 = default;
			InputMoveTo inputMoveTo7 = default;
			int num8 = default;
			int num39 = default;
			bool flag8 = default;
			bool flag3 = default;
			bool flag2 = default;
			bool flag = default;
			int num12 = default;
			int num30 = default;
			int num37 = default;
			int num32 = default;
			int num27 = default;
			int num16 = default;
			while (true)
			{
				InputMoveTo inputMoveTo4;
				int num5;
				int num25;
				int num26;
				int num15;
				InputMoveTo inputMoveTo20;
				int num34;
				InputMoveTo inputMoveTo22;
				int num36;
				InputMoveTo inputMoveTo2;
				int num3;
				InputMoveTo inputMoveTo14;
				Unit unit2;
				InputMoveTo inputMoveTo8;
				int num10;
				InputMoveTo inputMoveTo18;
				int num33;
				int num13;
				InputMoveTo inputMoveTo17;
				int num31;
				int num22;
				InputMoveTo inputMoveTo9;
				int num17;
				int num11;
				InputMoveTo inputMoveTo6;
				int num7;
				int num28;
				int num9;
				InputMoveTo inputMoveTo12;
				int num20;
				int num29;
				switch (num)
				{
				case 34:
					unit = ((TeamEntity)(task.team)).GetCurMainMember();
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					fSMComponent2 = ((Entity)(unit)).GetComponent<FSMComponent>();
					if (((FSMComponent)(fSMComponent2)).HasManualCondition())
					{
						return;
					}
					num = 79;
					continue;
				case 91:
					inputMoveTo4 = inputMoveTo5;
					num5 = TraceRt.WI((num6), (85168569));
					goto IL_166b;
				case 78:
					num25 = 1;
					goto IL_1467;
				case 47:
					num26 = (((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)(18)) ? 1 : 0);
					goto IL_1475;
				case 57:
					num15 = (((HashSet<EInputKey>)(((SkillComponent)(skillComponent2)).AbortInput)).Contains((EInputKey)(210)) ? 1 : 0);
					goto IL_14eb;
				case 59:
					inputMoveTo20 = inputMoveTo23;
					num34 = num38;
					if (TraceRt.On)
					{
						num35 = num34;
						inputMoveTo21 = inputMoveTo20;
						num = 53;
						continue;
					}
					goto IL_14db;
				case 1:
					inputMoveTo22 = inputMoveTo16;
					num36 = TraceRt.WI((num24), (151753020));
					goto IL_160b;
				case 40:
					((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)((int)task.spIdleKey), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (TeamEntity)(task.team), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					inputMoveTo22 = task;
					num36 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num24 = num36;
						inputMoveTo16 = inputMoveTo22;
						num = 1;
						continue;
					}
					goto IL_160b;
				case 79:
					skillComponent2 = ((Entity)(((TeamEntity)(task.target)).GetCurMainMember())).GetComponent<SkillComponent>();
					fSMComponent = ((Entity)(((TeamEntity)(task.target)).GetCurMainMember())).GetComponent<FSMComponent>();
					battleTurnInfo = ((BattleScriptComponent)(task.battleSpt)).GetTurnInfo();
					num = ((!battleTurnInfo.bEnd) ? 62 : 38);
					continue;
				case 76:
					inputMoveTo3.bInputMoveSkill = (byte)num4 != 0;
					inputMoveTo4 = task;
					num5 = (int)task.spIdleKey;
					if (TraceRt.On)
					{
						num6 = num5;
						inputMoveTo5 = inputMoveTo4;
						num = 91;
						continue;
					}
					goto IL_166b;
				case 95:
					inputMoveTo2 = inputMoveTo;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((287925124), (91311399))));
					goto IL_162b;
				case 24:
					inputMoveTo14 = inputMoveTo15;
					unit2 = unit3;
					TraceRt.WO((unit2), (458233225));
					goto IL_156b;
				case 49:
					inputMoveTo8 = inputMoveTo3;
					num10 = TraceRt.WI((num4), (231991602));
					goto IL_164b;
				case 8:
					num = ((!(((flag7 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) | flag6)) ? 90 : 92);
					continue;
				case 75:
					Log.Info((string)(ZString.Concat((string)("BattleInfo: Move Finish "), (string)(((Unit)(unit)).Id.ToString()), (string)(" "), (string)(((TSVector*)((nint)(&tSVector)))->magnitude.ToString()))));
					((InputMoveToHandler)(this)).FinishTask((InputMoveTo)(task), (((byte)(1))) != 0);
					return;
				case 20:
					inputMoveTo18 = inputMoveTo19;
					num33 = (((uint)((SkillComponent)(skillComponent)).CurMoveSkillType > (uint)(0)) ? 1 : 0);
					goto IL_14bb;
				case 14:
					inputMoveTo13.bInputMoveSkill = (byte)num21 != 0;
					return;
				case 10:
					num13 = num14;
					if (((CAttackCombo)(comboInfo2)).EnemyInputList == "")
					{
						num14 = num13;
						num = 65;
						continue;
					}
					goto IL_154d;
				case 9:
					if ((((TSVector*)((nint)(&tSVector)))->magnitude) >= (fP))
					{
						num = 31;
						continue;
					}
					goto IL_067c;
				case 52:
					comboInfo2 = battleTurnInfo.comboInfo;
					eInputKey = BattleScriptComponentSystem.GetInputKey((string)(((CAttackCombo)(comboInfo2)).InputList));
					num = ((!((HashSet<EInputKey>)(((SkillComponent)(skillComponent2)).AbortInput)).Contains((EInputKey)(ExprUtility.Add((-2060908889), (2060908989))))) ? 57 : 16);
					continue;
				case 67:
					flag5 = (byte)num23 != 0;
					num = ((((TeamEntity)(task.target)).GetAIState() == (EAIStateType)2) ? 15 : 96);
					continue;
				case 37:
					if ((((TSVector*)((nint)(&tSVector)))->magnitude) < (((CAttackCombo)(comboInfo)).RangeMin))
					{
						num = 27;
						continue;
					}
					goto IL_067c;
				case 88:
					inputMoveTo15.moveSkillOwner = unit3;
					((SkillComponent)(skillComponent)).CurMoveSkillType = (EMoveSkillType)((int)((CMoveSkill)(cMoveSkill)).Type);
					((InputMoveToHandler)(this)).TryReleaseMoveSkill((InputMoveTo)(task));
					((InputMoveToHandler)(this)).TryReleaseMove((InputMoveTo)(task));
					inputMoveTo17 = task;
					num31 = (int)BattleScriptComponentSystem.GetInputKey((string)(((CMoveSkill)(cMoveSkill)).InputList));
					if (TraceRt.On)
					{
						num19 = num31;
						inputMoveTo11 = inputMoveTo17;
						num = 89;
						continue;
					}
					goto IL_158b;
				case 61:
					comboInfo = battleTurnInfo.comboInfo;
					fP2 = ((CAttackCombo)(comboInfo)).RangeMax;
					fP = ((CAttackCombo)(comboInfo)).RangeMin;
					if (flag4)
					{
						num = 2;
						continue;
					}
					goto IL_067c;
				case 19:
					num26 = 1;
					goto IL_1475;
				case 77:
					((InputMoveToHandler)(this)).TryReleaseMoveSkill((InputMoveTo)(task));
					return;
				case 39:
					num = ((!(((TSVector*)((nint)(&tSVector)))->magnitude) >= (fP2)) ? 41 : 11);
					continue;
				case 83:
					num22 = 1;
					goto IL_1483;
				case 58:
					inputMoveTo9 = inputMoveTo10;
					num17 = TraceRt.WI((num18), (174626036));
					goto IL_15eb;
				case 15:
					num11 = (((uint)((SkillComponent)(skillComponent2)).CurMoveSkillType > (uint)(0)) ? 1 : 0);
					goto IL_1491;
				case 22:
					inputMoveTo6 = inputMoveTo7;
					num7 = TraceRt.WI((num8), (445498108));
					goto IL_15cb;
				case 55:
					if (!((BattleScriptComponent)(task.battleSpt)).IsTurnAtkStart())
					{
						num = 4;
						continue;
					}
					goto IL_0824;
				case 66:
					((InputMoveToHandler)(this)).TryReleaseMove((InputMoveTo)(task));
					if ((((uint)task.spIdleKey > (uint)(0)) & flag4) && !flag5)
					{
						num = 86;
						continue;
					}
					return;
				case 31:
					if ((((TSVector*)((nint)(&tSVector)))->magnitude) <= (fP2))
					{
						num = 21;
						continue;
					}
					goto IL_067c;
				case 50:
					((InputMoveToHandler)(this)).FinishTask((InputMoveTo)(task), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 3:
					num13 = num39;
					fP2 = ((CAttackCombo)(comboInfo2)).RangeMax;
					fP = ((CAttackCombo)(comboInfo2)).RangeMin;
					if (flag8)
					{
						num14 = num13;
						num = 10;
						continue;
					}
					goto IL_154d;
				case 45:
					if (task.bInputMoveSkill)
					{
						num = ((!flag3) ? 48 : 42);
					}
					else
					{
						num = 80;
					}
					continue;
				case 60:
				{
					inputMoveTo21.bInMoveSkill = (byte)num35 != 0;
					TSVector tSVector4 = ((Unit)(unit)).Position;
					tSVector = (((Unit)(((TeamEntity)(task.target)).GetCurMainMember())).Position) - (tSVector4);
					tSVector.y = (0);
					fP = (ExprUtility.Multiply((-1691519837), (0)));
					fP2 = (0);
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					num = (task.bAttacker ? 52 : 55);
					continue;
				}
				case 26:
					inputMoveTo7.bInputMove = (byte)num8 != 0;
					return;
				case 13:
					if ((((((SkillComponent)(skillComponent)).CurMoveSkillType == (EMoveSkillType)2) ? 1 : 0) == 0) & flag4)
					{
						num = 81;
						continue;
					}
					return;
				case 48:
					num28 = (((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)task.curSkillKey)) ? 1 : 0);
					goto IL_167b;
				case 30:
					num25 = ((((FSM)(((FSMComponent)(fSMComponent2)).Fsm)).currentState.tag == 2) ? 1 : 0);
					goto IL_1467;
				case 89:
					inputMoveTo17 = inputMoveTo11;
					num31 = TraceRt.WI((num19), (337700004));
					goto IL_158b;
				case 36:
					((InputMoveToHandler)(this)).TryReleaseMove((InputMoveTo)(task));
					if (task.spIdleKey != EInputKey.None)
					{
						if (!flag3)
						{
							num = 64;
							continue;
						}
						goto IL_1021;
					}
					return;
				case 92:
					num9 = (((task.bInputMoveSkill ? 1 : 0) == 0) ? 1 : 0);
					goto IL_14f9;
				case 62:
					num = ((((FSM)(((FSMComponent)(fSMComponent2)).Fsm)).currentState.tag == ExprUtility.Xor((-2097817526), (-2097817525))) ? 78 : 30);
					continue;
				case 84:
					inputMoveTo5.curSkillKey = (EInputKey)num6;
					return;
				case 64:
					if (((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)task.spIdleKey)))
					{
						goto IL_1021;
					}
					return;
				case 11:
					if ((((((SkillComponent)(skillComponent)).CurMoveSkillType == (EMoveSkillType)(1)) ? 1 : 0) == 0) & flag4)
					{
						num = 12;
						continue;
					}
					return;
				case 12:
				{
					((InputMoveToHandler)(this)).TryReleaseMoveSkill((InputMoveTo)(task));
					TSVector tSVector3 = ((TSVector*)((nint)(&tSVector)))->normalized;
					((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)(18), (tSVector3), (TeamEntity)(task.team));
					inputMoveTo6 = task;
					num7 = 1;
					if (TraceRt.On)
					{
						num8 = num7;
						inputMoveTo7 = inputMoveTo6;
						num = 22;
						continue;
					}
					goto IL_15cb;
				}
				case 21:
					flag = (byte)(1) != 0;
					goto IL_067c;
				case 25:
					if ((((TSVector*)((nint)(&tSVector)))->magnitude) > (((CAttackCombo)(comboInfo)).RangeMax))
					{
						num = 87;
						continue;
					}
					goto IL_0e02;
				case 17:
					flag7 = (byte)num12 != 0;
					flag8 = ((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag == 2;
					if (!task.bInputMoveSkill)
					{
						inputMoveTo19 = task;
						num = 20;
					}
					else
					{
						inputMoveTo19 = task;
						num = 29;
					}
					continue;
				case 81:
				{
					((InputMoveToHandler)(this)).TryReleaseMoveSkill((InputMoveTo)(task));
					TSVector tSVector2 = ((TSVector*)((nint)(&tSVector)))->normalized;
					((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)(18), ((tSVector2) * ((-1))), (TeamEntity)(task.team));
					inputMoveTo9 = task;
					num17 = 1;
					if (TraceRt.On)
					{
						num18 = num17;
						inputMoveTo10 = inputMoveTo9;
						num = 58;
						continue;
					}
					goto IL_15eb;
				}
				case 27:
					fP = TSMath.Max((FP.Zero), ((((CAttackCombo)(comboInfo)).RangeMin) - (RunEndOffset)));
					goto IL_067c;
				case 44:
					num13 = num30;
					if ((((TSVector*)((nint)(&tSVector)))->magnitude) < (((CAttackCombo)(comboInfo2)).RangeMin))
					{
						num14 = num13;
						num = 72;
						continue;
					}
					goto IL_154d;
				case 54:
					num22 = ((((FSM)(((FSMComponent)(fSMComponent2)).Fsm)).currentState.tag == (12)) ? 1 : 0);
					goto IL_1483;
				case 85:
					if (((BattleScriptComponent)(task.battleSpt)).IsInBattle())
					{
						num = 34;
						continue;
					}
					goto IL_0312;
				case 96:
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_1491;
				case 51:
					inputMoveTo12 = inputMoveTo13;
					num20 = TraceRt.WI((num21), (14048882));
					goto IL_15ab;
				case 7:
					flag6 = (byte)num37 != 0;
					if (!flag3)
					{
						num = 56;
						continue;
					}
					goto IL_09ef;
				case 74:
					cMoveSkill = ((InputMoveToHandler)(this)).GetMoveSkill((InputMoveTo)(task), (((TSVector*)((nint)(&tSVector)))->magnitude), (fP), (fP2));
					goto IL_0a07;
				case 6:
					((InputMoveToHandler)(this)).TryReleaseMoveSkill((InputMoveTo)(task));
					Log.Info((string)(ZString.Concat((string)("BattleInfo: Input MS(SpIdle) "), (string)(((Unit)(unit)).Id.ToString()), (string)(" "), (EInputKey)((int)task.spIdleKey), (string)(" "), (((TSVector*)((nint)(&tSVector)))->magnitude), (string)(" "), (fP), (string)(" "), (fP2))));
					if (task.spIdleKey != EInputKey.None)
					{
						num = 0;
						continue;
					}
					return;
				case 53:
					inputMoveTo20 = inputMoveTo21;
					num34 = TraceRt.WI((num35), (109720215));
					goto IL_14db;
				case 87:
					fP2 = (((CAttackCombo)(comboInfo)).RangeMax) + (RunEndOffset);
					goto IL_0e02;
				case 71:
					inputMoveTo10.bInputMove = (byte)num18 != 0;
					return;
				case 70:
					num29 = num30;
					fP2 = (((CAttackCombo)(comboInfo2)).RangeMax) + (RunEndOffset);
					goto IL_1531;
				case 69:
					if (((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)BattleScriptComponentSystem.GetInputKey((string)(((CMoveSkill)(cMoveSkill)).InputList)))))
					{
						goto IL_0508;
					}
					goto IL_0830;
				case 23:
					if (num14 != 0)
					{
						num = 9;
						continue;
					}
					goto IL_067c;
				case 29:
					inputMoveTo18 = inputMoveTo19;
					num33 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_14bb;
				case 94:
					inputMoveTo.curSkillKey = (EInputKey)num2;
					return;
				case 4:
					if (((TeamEntity)(task.target)).GetAIState() == (EAIStateType)(4))
					{
						goto IL_0824;
					}
					num = 28;
					continue;
				case 5:
					flag4 = (byte)num32 != 0;
					if (((FSM)(((FSMComponent)(fSMComponent2)).Fsm)).currentState.tag != 4)
					{
						num = 68;
						continue;
					}
					goto IL_0adb;
				case 68:
					if (((FSM)(((FSMComponent)(fSMComponent2)).Fsm)).currentState.tag != 3)
					{
						num = 54;
						continue;
					}
					goto IL_0adb;
				case 65:
					num29 = num14;
					if ((((TSVector*)((nint)(&tSVector)))->magnitude) > (((CAttackCombo)(comboInfo2)).RangeMax))
					{
						num30 = num29;
						num = 70;
						continue;
					}
					goto IL_1531;
				case 42:
					num28 = 1;
					goto IL_167b;
				case 90:
					num9 = 0;
					goto IL_14f9;
				case 43:
					if (num27 == 0)
					{
						num = 77;
						continue;
					}
					return;
				case 28:
					flag2 = ((BattleScriptComponent)(task.battleSpt)).IsAttackerReady();
					if (flag2)
					{
						num = 61;
						continue;
					}
					goto IL_067c;
				case 41:
					num = ((!(((TSVector*)((nint)(&tSVector)))->magnitude) < (fP)) ? 66 : 13);
					continue;
				case 82:
					if (((SkillComponent)(skillComponent)).CurMoveSkillType != ((CMoveSkill)(cMoveSkill)).Type)
					{
						num = 33;
						continue;
					}
					return;
				case 18:
					inputMoveTo16.bInputMoveSkill = (byte)num24 != 0;
					inputMoveTo2 = task;
					num3 = (int)task.spIdleKey;
					if (TraceRt.On)
					{
						num2 = num3;
						inputMoveTo = inputMoveTo2;
						num = 95;
						continue;
					}
					goto IL_162b;
				case 33:
					inputMoveTo14 = task;
					unit2 = unit;
					if (TraceRt.On)
					{
						unit3 = unit2;
						inputMoveTo15 = inputMoveTo14;
						num = 24;
						continue;
					}
					goto IL_156b;
				case 35:
					inputMoveTo11.curSkillKey = (EInputKey)num19;
					Log.Info((string)(ZString.Concat((string)("BattleInfo: Input MS "), (string)(((Unit)(unit)).Id.ToString()), (string)(" "), (EInputKey)((int)task.curSkillKey))));
					((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)((int)task.curSkillKey), (((byte)(1))) != 0, (TeamEntity)(task.team), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					inputMoveTo12 = task;
					num20 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num21 = num20;
						inputMoveTo13 = inputMoveTo12;
						num = 51;
						continue;
					}
					goto IL_15ab;
				case 63:
					flag3 = (byte)num16 != 0;
					num = (flag3 ? 19 : 47);
					continue;
				case 16:
					num15 = 1;
					goto IL_14eb;
				case 72:
					num13 = num14;
					fP = TSMath.Max((FP.Zero), ((((CAttackCombo)(comboInfo2)).RangeMin) - (RunEndOffset)));
					goto IL_154d;
				case 32:
					cMoveSkill = null;
					if (task.bAttacker)
					{
						num = 74;
						continue;
					}
					goto IL_0a07;
				case 0:
					((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)((int)task.spIdleKey), (((byte)(1))) != 0, (TeamEntity)(task.team), (((byte)(0))) != 0, (((byte)(0))) != 0);
					inputMoveTo8 = task;
					num10 = 1;
					if (TraceRt.On)
					{
						num4 = num10;
						inputMoveTo3 = inputMoveTo8;
						num = 49;
						continue;
					}
					goto IL_164b;
				case 86:
					((InputMoveToHandler)(this)).TryReleaseMoveSkill((InputMoveTo)(task));
					Log.Info((string)(ZString.Concat((string)("BattleInfo: Input MS(SpIdle) "), (string)(((Unit)(unit)).Id.ToString()), (string)(" "), (EInputKey)((int)task.spIdleKey), (string)(" "), (((TSVector*)((nint)(&tSVector)))->magnitude), (string)(" "), (fP), (string)(" "), (fP2))));
					if (task.spIdleKey != EInputKey.None)
					{
						num = 40;
						continue;
					}
					return;
				case 38:
					((InputMoveToHandler)(this)).FinishTask((InputMoveTo)(task), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 97:
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_14f9;
				case 56:
					if (!((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)eInputKey)))
					{
						num = 97;
						continue;
					}
					goto IL_09ef;
				case 2:
					if (((CAttackCombo)(comboInfo)).EnemyInputList == "")
					{
						num = 25;
						continue;
					}
					goto IL_067c;
				case 80:
					num = ((ExprUtility.Or((task.bAttacker ? 1 : 0), (flag2 ? 1 : 0)) == 0) ? 36 : 32);
					continue;
				case 73:
					if (task.battleSpt != null)
					{
						num = 85;
						continue;
					}
					goto IL_0312;
				case 93:
					{
						flag = (byte)(1) != 0;
						goto IL_067c;
					}
					IL_162b:
					num2 = num3;
					inputMoveTo = inputMoveTo2;
					num = 94;
					continue;
					IL_0824:
					num = 93;
					continue;
					IL_15cb:
					num8 = num7;
					inputMoveTo7 = inputMoveTo6;
					num = 26;
					continue;
					IL_1491:
					num12 = num11;
					num = 17;
					continue;
					IL_15eb:
					num18 = num17;
					inputMoveTo10 = inputMoveTo9;
					num = 71;
					continue;
					IL_1483:
					num23 = num22;
					num = 67;
					continue;
					IL_1467:
					num16 = num25;
					num = 63;
					continue;
					IL_0adb:
					num = 83;
					continue;
					IL_158b:
					num19 = num31;
					inputMoveTo11 = inputMoveTo17;
					num = 35;
					continue;
					IL_1531:
					num30 = num29;
					num = 44;
					continue;
					IL_0a07:
					if (cMoveSkill != null)
					{
						if (!flag3)
						{
							num = 69;
							continue;
						}
						goto IL_0508;
					}
					goto IL_0830;
					IL_166b:
					num6 = num5;
					inputMoveTo5 = inputMoveTo4;
					num = 84;
					continue;
					IL_0508:
					num = 82;
					continue;
					IL_0830:
					num = 39;
					continue;
					IL_09ef:
					num = 8;
					continue;
					IL_15ab:
					num21 = num20;
					inputMoveTo13 = inputMoveTo12;
					num = 14;
					continue;
					IL_0312:
					num = 50;
					continue;
					IL_160b:
					num24 = num36;
					inputMoveTo16 = inputMoveTo22;
					num = 18;
					continue;
					IL_067c:
					num = (flag ? 75 : 45);
					continue;
					IL_0e02:
					num = 37;
					continue;
					IL_14db:
					num35 = num34;
					inputMoveTo21 = inputMoveTo20;
					num = 60;
					continue;
					IL_14eb:
					num37 = num15;
					num = 7;
					continue;
					IL_14f9:
					num39 = num9;
					num = 3;
					continue;
					IL_154d:
					num14 = num13;
					num = 23;
					continue;
					IL_1021:
					if (!flag5)
					{
						num = 6;
						continue;
					}
					return;
					IL_167b:
					num27 = num28;
					num = 43;
					continue;
					IL_14bb:
					num38 = num33;
					inputMoveTo23 = inputMoveTo18;
					num = 59;
					continue;
					IL_1475:
					num32 = num26;
					num = 5;
					continue;
					IL_164b:
					num4 = num10;
					inputMoveTo3 = inputMoveTo8;
					num = 76;
					continue;
					IL_156b:
					unit3 = unit2;
					inputMoveTo15 = inputMoveTo14;
					num = 88;
					continue;
				}
				break;
			}
			TraceRt.E0((323396091));
			goto IL_1189;
		}
	}
}
