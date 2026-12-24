namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	public class InputSkillHandler : ABTActionTaskHandler<InputSkill>
	{
		protected override void OnExecute(InputSkill task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 47;
				goto IL_000c;
			}
			goto IL_08f3;
			IL_08f3:
			num = 19;
			goto IL_000c;
			IL_000c:
			int num10 = default;
			InputSkill inputSkill25 = default;
			InputSkill inputSkill39 = default;
			int num21 = default;
			BattleTurnInfo battleTurnInfo = default;
			object obj2 = default;
			InputSkill inputSkill4 = default;
			InputSkill inputSkill24 = default;
			List<int> list = default;
			InputSkill inputSkill18 = default;
			object obj7 = default;
			InputSkill inputSkill42 = default;
			int num24 = default;
			InputSkill inputSkill26 = default;
			int num11 = default;
			InputSkill inputSkill38 = default;
			int num20 = default;
			InputSkill inputSkill15 = default;
			int num7 = default;
			CAttackCombo comboInfo2 = default;
			InputSkill inputSkill8 = default;
			int num5 = default;
			int num19 = default;
			InputSkill inputSkill37 = default;
			InputSkill inputSkill2 = default;
			int num3 = default;
			Unit unit4 = default;
			InputSkill inputSkill21 = default;
			CAttackCombo comboInfo = default;
			object obj6 = default;
			InputSkill inputSkill17 = default;
			InputSkill inputSkill13 = default;
			object obj4 = default;
			InputSkill inputSkill6 = default;
			BattleScriptComponent battleScriptComponent2 = default;
			InputSkill inputSkill9 = default;
			TeamEntity teamEntity = default;
			int num17 = default;
			InputSkill inputSkill35 = default;
			List<int> list3 = default;
			InputSkill inputSkill29 = default;
			InputSkill inputSkill23 = default;
			int num9 = default;
			InputSkill inputSkill11 = default;
			Unit unit2 = default;
			InputSkill inputSkill31 = default;
			int num14 = default;
			while (true)
			{
				InputSkill inputSkill33;
				int num15;
				InputSkill inputSkill3;
				object obj;
				InputSkill inputSkill19;
				object obj8;
				InputSkill inputSkill41;
				int num23;
				InputSkill inputSkill27;
				int num12;
				InputSkill inputSkill43;
				int num25;
				InputSkill inputSkill36;
				int num18;
				InputSkill inputSkill7;
				int num4;
				InputSkill inputSkill20;
				Unit unit3;
				InputSkill inputSkill16;
				object obj5;
				InputSkill inputSkill12;
				object obj3;
				InputSkill inputSkill5;
				BattleScriptComponent battleScriptComponent;
				InputSkill inputSkill44;
				TeamEntity teamEntity3;
				InputSkill inputSkill40;
				int num22;
				InputSkill inputSkill34;
				int num16;
				InputSkill inputSkill28;
				List<int> list2;
				InputSkill inputSkill32;
				List<int> list4;
				InputSkill inputSkill10;
				Unit unit;
				InputSkill inputSkill30;
				int num13;
				InputSkill inputSkill22;
				int num8;
				InputSkill inputSkill;
				int num2;
				InputSkill inputSkill14;
				int num6;
				switch (num)
				{
				case 7:
					inputSkill33 = task;
					num15 = 1;
					if (TraceRt.On)
					{
						num10 = num15;
						inputSkill25 = inputSkill33;
						num = 28;
						continue;
					}
					goto IL_0cc3;
				case 17:
					inputSkill39.role = (ESkillInputRole)num21;
					inputSkill3 = task;
					obj = ((CPerformAction)(battleTurnInfo.performAtkInfo)).InputList;
					if (TraceRt.On)
					{
						obj2 = obj;
						inputSkill4 = inputSkill3;
						num = 46;
						continue;
					}
					goto IL_0d63;
				case 29:
					inputSkill24.ChangeList = list;
					Log.LogBattleInfo((BattleLogTag)(3), (string)("PAS [Atk]"), (((Unit)(((TeamEntity)(task.team)).GetCurMainMember())).Id), (EPerformType)((int)((CPerform)(battleTurnInfo.PerformInfo)).Type), (string)("["), (string)(task.AttackInput), (string)("]"), (((BattleScriptComponent)(task.battleSpt)).GetAttackDistance()));
					goto IL_0e34;
				case 39:
					inputSkill19 = inputSkill18;
					obj8 = obj7;
					TraceRt.WO((obj8), (148778381));
					goto IL_0de3;
				case 0:
					inputSkill41 = inputSkill42;
					num23 = TraceRt.WI((num24), (418976380));
					goto IL_0e03;
				case 16:
					inputSkill27 = inputSkill26;
					num12 = TraceRt.WI((num11), (171679160));
					goto IL_0b83;
				case 60:
					inputSkill43 = inputSkill38;
					num25 = TraceRt.WI((num20), (0x42C69185 ^ 1545475735));
					goto IL_0c63;
				case 63:
					inputSkill15.inputType = (EInputType)num7;
					Log.LogBattleInfo((BattleLogTag)(3), (string)("AS [Def]"), (((Unit)(((TeamEntity)(task.team)).GetCurMainMember())).Id), (((CAttackCombo)(comboInfo2)).Id), (string)("["), (string)(((CAttackCombo)(comboInfo2)).InputList), (string)("]"), (((BattleScriptComponent)(task.battleSpt)).GetAttackDistance()));
					goto IL_0e34;
				case 13:
					inputSkill18.AttackInput = (string)obj7;
					inputSkill41 = task;
					num23 = (int)((CPerformAction)(battleTurnInfo.performDefInfo)).InputType;
					if (TraceRt.On)
					{
						num24 = num23;
						inputSkill42 = inputSkill41;
						num = 0;
						continue;
					}
					goto IL_0e03;
				case 20:
					inputSkill8.bNeedAttackEnd = (byte)num5 != 0;
					inputSkill36 = task;
					num18 = 0;
					if (TraceRt.On)
					{
						num19 = num18;
						inputSkill37 = inputSkill36;
						num = 21;
						continue;
					}
					goto IL_0be3;
				case 34:
					inputSkill2.bInputing = (byte)num3 != 0;
					inputSkill7 = task;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num5 = num4;
						inputSkill8 = inputSkill7;
						num = 27;
						continue;
					}
					goto IL_0bc3;
				case 42:
					inputSkill25.role = (ESkillInputRole)num10;
					comboInfo2 = battleTurnInfo.comboInfo;
					num = ((comboInfo2 != null) ? 18 : 6);
					continue;
				case 31:
					inputSkill20 = task;
					unit3 = battleTurnInfo.PerformAtker;
					if (TraceRt.On)
					{
						unit4 = unit3;
						inputSkill21 = inputSkill20;
						num = 61;
						continue;
					}
					goto IL_0d23;
				case 23:
					inputSkill16 = task;
					obj5 = ((CAttackCombo)(comboInfo)).InputList;
					if (TraceRt.On)
					{
						obj6 = obj5;
						inputSkill17 = inputSkill16;
						num = 56;
						continue;
					}
					goto IL_0c83;
				case 44:
					inputSkill12 = inputSkill13;
					obj3 = obj4;
					TraceRt.WO((obj3), (525865914));
					goto IL_0ce3;
				case 6:
					Log.Error((string)("No Skill"));
					((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)(1))) != 0);
					return;
				case 41:
					inputSkill5 = inputSkill6;
					battleScriptComponent = battleScriptComponent2;
					TraceRt.WO((battleScriptComponent), (ExprUtility.Add((29611092), (300935303))));
					goto IL_0c43;
				case 48:
					inputSkill44 = inputSkill9;
					teamEntity3 = teamEntity;
					TraceRt.WO((teamEntity3), (271654383));
					goto IL_0c03;
				case 52:
					inputSkill21.SkillOwner = unit4;
					inputSkill40 = task;
					num22 = 2;
					if (TraceRt.On)
					{
						num21 = num22;
						inputSkill39 = inputSkill40;
						num = 53;
						continue;
					}
					goto IL_0d43;
				case 40:
					inputSkill34 = task;
					num16 = 3;
					if (TraceRt.On)
					{
						num17 = num16;
						inputSkill35 = inputSkill34;
						num = 24;
						continue;
					}
					goto IL_0dc3;
				case 18:
					inputSkill12 = task;
					obj3 = ((CAttackCombo)(comboInfo2)).EnemyInputList;
					if (TraceRt.On)
					{
						obj4 = obj3;
						inputSkill13 = inputSkill12;
						num = 44;
						continue;
					}
					goto IL_0ce3;
				case 35:
					inputSkill43 = task;
					num25 = 0;
					if (TraceRt.On)
					{
						num20 = num25;
						inputSkill38 = inputSkill43;
						num = 60;
						continue;
					}
					goto IL_0c63;
				case 15:
					inputSkill42.inputType = (EInputType)num24;
					inputSkill28 = task;
					list2 = new List<int>(((CPerformAction)(battleTurnInfo.performDefInfo)).AttackChangeList);
					if (TraceRt.On)
					{
						list3 = list2;
						inputSkill29 = inputSkill28;
						num = 9;
						continue;
					}
					goto IL_0e23;
				case 10:
					inputSkill37.curKey = (EInputKey)num19;
					inputSkill44 = task;
					teamEntity3 = ((Entity)(((Task)(task)).Agent<Entity>())).GetParent<TeamEntity>();
					if (TraceRt.On)
					{
						teamEntity = teamEntity3;
						inputSkill9 = inputSkill44;
						num = 48;
						continue;
					}
					goto IL_0c03;
				case 43:
					battleTurnInfo = ((BattleScriptComponent)(task.battleSpt)).GetTurnInfo();
					num = (battleTurnInfo.bEnd ? 51 : 57);
					continue;
				case 49:
					inputSkill23.inputType = (EInputType)num9;
					inputSkill32 = task;
					list4 = new List<int>(((CPerformAction)(battleTurnInfo.performAtkInfo)).AttackChangeList);
					if (TraceRt.On)
					{
						list = list4;
						inputSkill24 = inputSkill32;
						num = 55;
						continue;
					}
					goto IL_0da3;
				case 38:
					inputSkill6.battleSpt = battleScriptComponent2;
					((TeamEntity)(task.team)).bHasRestInput = (((byte)(0))) != 0;
					((TeamEntity)(task.team)).ClearSkillOwner();
					if (task.battleSpt != null)
					{
						num = 4;
						continue;
					}
					goto IL_0635;
				case 8:
					inputSkill29.ChangeList = list3;
					Log.LogBattleInfo((BattleLogTag)(3), (string)("PAS [Def]"), (((Unit)(((TeamEntity)(task.team)).GetCurMainMember())).Id), (EPerformType)((int)((CPerform)(battleTurnInfo.PerformInfo)).Type), (string)("["), (string)(task.AttackInput), (string)("]"), (((BattleScriptComponent)(task.battleSpt)).GetAttackDistance()));
					goto IL_0e34;
				case 28:
					inputSkill33 = inputSkill25;
					num15 = TraceRt.WI((num10), (29336558));
					goto IL_0cc3;
				case 53:
					inputSkill40 = inputSkill39;
					num22 = TraceRt.WI((num21), (54755862));
					goto IL_0d43;
				case 59:
					inputSkill38.role = (ESkillInputRole)num20;
					comboInfo = battleTurnInfo.comboInfo;
					num = ((comboInfo == null) ? 33 : 23);
					continue;
				case 11:
					inputSkill10 = inputSkill11;
					unit = unit2;
					TraceRt.WO((unit), (60920727));
					goto IL_0c23;
				case 12:
					inputSkill35.role = (ESkillInputRole)num17;
					inputSkill19 = task;
					obj8 = ((CPerformAction)(battleTurnInfo.performDefInfo)).InputList;
					if (TraceRt.On)
					{
						obj7 = obj8;
						inputSkill18 = inputSkill19;
						num = 39;
						continue;
					}
					goto IL_0de3;
				case 32:
					inputSkill30 = inputSkill31;
					num13 = TraceRt.WI((num14), (275123425));
					goto IL_0ca3;
				case 21:
					inputSkill36 = inputSkill37;
					num18 = TraceRt.WI((num19), (424850824));
					goto IL_0be3;
				case 24:
					inputSkill34 = inputSkill35;
					num16 = TraceRt.WI((num17), (ExprUtility.Xor((-340919700), (-155800001))));
					goto IL_0dc3;
				case 50:
					inputSkill31.inputType = (EInputType)num14;
					Log.LogBattleInfo((BattleLogTag)(3), (string)("AS [Atk]"), (((Unit)(((TeamEntity)(task.team)).GetCurMainMember())).Id), (((CAttackCombo)(comboInfo)).Id), (string)("["), (string)(((CAttackCombo)(comboInfo)).InputList), (string)("]"), (((BattleScriptComponent)(task.battleSpt)).GetAttackDistance()));
					goto IL_0e34;
				case 22:
					num = ((battleTurnInfo.AttackerTeamID != ((TeamEntity)(task.team)).TeamId) ? 7 : 35);
					continue;
				case 56:
					inputSkill16 = inputSkill17;
					obj5 = obj6;
					TraceRt.WO((obj5), (470454650));
					goto IL_0c83;
				case 61:
					inputSkill20 = inputSkill21;
					unit3 = unit4;
					TraceRt.WO((unit3), (361786471));
					goto IL_0d23;
				case 51:
					((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 55:
					inputSkill32 = inputSkill24;
					list4 = list;
					TraceRt.WO((list4), (377100279));
					goto IL_0da3;
				case 37:
					inputSkill22 = inputSkill23;
					num8 = TraceRt.WI((num9), (404017494));
					goto IL_0d83;
				case 45:
					inputSkill17.AttackInput = (string)obj6;
					inputSkill30 = task;
					num13 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num14 = num13;
						inputSkill31 = inputSkill30;
						num = 32;
						continue;
					}
					goto IL_0ca3;
				case 9:
					inputSkill28 = inputSkill29;
					list2 = list3;
					TraceRt.WO((list2), (ExprUtility.Xor((-1010775784), (-1051963673))));
					goto IL_0e23;
				case 36:
					((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)(1))) != 0);
					return;
				case 26:
					inputSkill27 = task;
					num12 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num11 = num12;
						inputSkill26 = inputSkill27;
						num = 16;
						continue;
					}
					goto IL_0b83;
				case 30:
					inputSkill26.bAttackStart = (byte)num11 != 0;
					inputSkill = task;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						inputSkill2 = inputSkill;
						num = 3;
						continue;
					}
					goto IL_0ba3;
				case 14:
					inputSkill13.AttackInput = (string)obj4;
					inputSkill14 = task;
					num6 = (int)((CAttackCombo)(comboInfo2)).EnemyInputType;
					if (TraceRt.On)
					{
						num7 = num6;
						inputSkill15 = inputSkill14;
						num = 25;
						continue;
					}
					goto IL_0d03;
				case 19:
					if (((Task)(task)).agent != null)
					{
						num = 26;
						continue;
					}
					return;
				case 33:
					Log.Error((string)("No Skill"));
					((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)(1))) != 0);
					return;
				case 58:
					inputSkill4.AttackInput = (string)obj2;
					inputSkill22 = task;
					num8 = (int)((CPerformAction)(battleTurnInfo.performAtkInfo)).InputType;
					if (TraceRt.On)
					{
						num9 = num8;
						inputSkill23 = inputSkill22;
						num = 37;
						continue;
					}
					goto IL_0d83;
				case 4:
					if (!((BattleScriptComponent)(task.battleSpt)).IsInBattle())
					{
						goto IL_0635;
					}
					num = 43;
					continue;
				case 2:
					num = ((battleTurnInfo.AttackerTeamID != ((TeamEntity)(task.team)).TeamId) ? 1 : 31);
					continue;
				case 57:
					num = ((!((BattleTurnInfo)(battleTurnInfo)).bPerform) ? 22 : 2);
					continue;
				case 25:
					inputSkill14 = inputSkill15;
					num6 = TraceRt.WI((num7), (423690917));
					goto IL_0d03;
				case 62:
					inputSkill11.SkillOwner = unit2;
					inputSkill5 = task;
					battleScriptComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (TraceRt.On)
					{
						battleScriptComponent2 = battleScriptComponent;
						inputSkill6 = inputSkill5;
						num = 41;
						continue;
					}
					goto IL_0c43;
				case 5:
					((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)(1))) != 0);
					return;
				case 54:
					inputSkill9.team = teamEntity;
					((TeamEntity)(task.team)).SetAIState((EAIStateType)(4));
					inputSkill10 = task;
					unit = ((TeamEntity)(task.team)).GetCurMainMember();
					if (TraceRt.On)
					{
						unit2 = unit;
						inputSkill11 = inputSkill10;
						num = 11;
						continue;
					}
					goto IL_0c23;
				case 27:
					inputSkill7 = inputSkill8;
					num4 = TraceRt.WI((num5), (63725335));
					goto IL_0bc3;
				case 1:
					num = ((battleTurnInfo.performDefInfo != null) ? 40 : 36);
					continue;
				case 46:
					inputSkill3 = inputSkill4;
					obj = obj2;
					TraceRt.WO((obj), (501751909));
					goto IL_0d63;
				case 3:
					{
						inputSkill = inputSkill2;
						num2 = TraceRt.WI((num3), (403327561));
						goto IL_0ba3;
					}
					IL_0c43:
					battleScriptComponent2 = battleScriptComponent;
					inputSkill6 = inputSkill5;
					num = 38;
					continue;
					IL_0ce3:
					obj4 = obj3;
					inputSkill13 = inputSkill12;
					num = 14;
					continue;
					IL_0de3:
					obj7 = obj8;
					inputSkill18 = inputSkill19;
					num = 13;
					continue;
					IL_0c83:
					obj6 = obj5;
					inputSkill17 = inputSkill16;
					num = 45;
					continue;
					IL_0d23:
					unit4 = unit3;
					inputSkill21 = inputSkill20;
					num = 52;
					continue;
					IL_0d03:
					num7 = num6;
					inputSkill15 = inputSkill14;
					num = 63;
					continue;
					IL_0e34:
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 4:
								num = ((battleTurnInfo.TurnType != ETurnType.Normal) ? 3 : 1);
								continue;
							default:
								if (task.role != ESkillInputRole.NormalAtker)
								{
									num = 2;
									continue;
								}
								goto IL_0f2c;
							case 3:
							{
								Unit performAtker = battleTurnInfo.PerformAtker;
								Unit unit5 = ((TeamEntity)(((BattleScriptComponent)(task.battleSpt)).GetOtherTeam((battleTurnInfo.AttackerTeamID)))).GetCurMainMember();
								Log.Info((string)(ZString.Format((string)("技能阶段 回合{4}\n表演回合\n攻击方：{0} {1}\n受击方：{2} {3}"), (string)(((Unit)(performAtker)).Name()), (string)(((BattleScriptComponent)(task.battleSpt)).GetPerformStr((CPerformAction)(battleTurnInfo.performAtkInfo))), (string)(((Unit)(unit5)).Name()), (string)(((BattleScriptComponent)(task.battleSpt)).GetPerformStr((CPerformAction)(battleTurnInfo.performDefInfo))), (((BattleScriptComponent)(task.battleSpt)).GetCurTurn()))));
								break;
							}
							case 1:
							{
								TeamEntity teamEntity2 = ((BattleScriptComponent)(task.battleSpt)).GetTeam((battleTurnInfo.AttackerTeamID));
								Log.Info((string)(ZString.Format((string)("技能阶段 回合{3}\n普通回合\n{0} {1}-{2} "), (string)(((Unit)(((TeamEntity)(teamEntity2)).GetCurMainMember())).Name()), (((CAttackCombo)(battleTurnInfo.comboInfo)).OwnerId), (((CAttackCombo)(battleTurnInfo.comboInfo)).Id), (((BattleScriptComponent)(task.battleSpt)).GetCurTurn()))));
								break;
							}
							case 2:
								{
									if (task.role == (ESkillInputRole)2)
									{
										goto IL_0f2c;
									}
									break;
								}
								IL_0f2c:
								num = 4;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
							Log.Error((Exception)(ex));
							break;
						}
					}
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 0:
							((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)(1))) != 0);
							return;
						case 1:
							((TeamEntity)(task.team)).bHasRestInput = (((byte)(1))) != 0;
							((InputSkillHandler)(this)).FreshInputKey((InputSkill)(task));
							return;
						default:
							num = ((task.AttackInput.Length <= 0) ? 0 : 1);
							break;
						}
					}
					IL_0ba3:
					num3 = num2;
					inputSkill2 = inputSkill;
					num = 34;
					continue;
					IL_0d63:
					obj2 = obj;
					inputSkill4 = inputSkill3;
					num = 58;
					continue;
					IL_0d83:
					num9 = num8;
					inputSkill23 = inputSkill22;
					num = 49;
					continue;
					IL_0bc3:
					num5 = num4;
					inputSkill8 = inputSkill7;
					num = 20;
					continue;
					IL_0ca3:
					num14 = num13;
					inputSkill31 = inputSkill30;
					num = 50;
					continue;
					IL_0c23:
					unit2 = unit;
					inputSkill11 = inputSkill10;
					num = 62;
					continue;
					IL_0be3:
					num19 = num18;
					inputSkill37 = inputSkill36;
					num = 10;
					continue;
					IL_0635:
					num = 5;
					continue;
					IL_0cc3:
					num10 = num15;
					inputSkill25 = inputSkill33;
					num = 42;
					continue;
					IL_0da3:
					list = list4;
					inputSkill24 = inputSkill32;
					num = 29;
					continue;
					IL_0c63:
					num20 = num25;
					inputSkill38 = inputSkill43;
					num = 59;
					continue;
					IL_0e23:
					list3 = list2;
					inputSkill29 = inputSkill28;
					num = 8;
					continue;
					IL_0b83:
					num11 = num12;
					inputSkill26 = inputSkill27;
					num = 30;
					continue;
					IL_0e03:
					num24 = num23;
					inputSkill42 = inputSkill41;
					num = 15;
					continue;
					IL_0dc3:
					num17 = num16;
					inputSkill35 = inputSkill34;
					num = 12;
					continue;
					IL_0d43:
					num21 = num22;
					inputSkill39 = inputSkill40;
					num = 17;
					continue;
					IL_0c03:
					teamEntity = teamEntity3;
					inputSkill9 = inputSkill44;
					num = 54;
					continue;
				}
				break;
			}
			TraceRt.E0((114394239));
			goto IL_08f3;
		}

		protected override void OnStop(InputSkill task, bool interrupted)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002a;
			IL_002a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E1((26447971), (interrupted ? 1 : 0));
			goto IL_002a;
		}

		protected void FinishTask(InputSkill task, bool bEndAction = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0161;
			IL_0161:
			num = 1;
			goto IL_0008;
			IL_0008:
			InputSkill inputSkill = default;
			int num2 = default;
			InputSkill inputSkill3 = default;
			int num4 = default;
			while (true)
			{
				InputSkill inputSkill2;
				int num3;
				InputSkill inputSkill4;
				int num5;
				switch (num)
				{
				case 4:
					inputSkill.curKey = (EInputKey)num2;
					goto IL_0081;
				case 6:
					inputSkill2 = inputSkill;
					num3 = TraceRt.WI((num2), (405254421));
					goto IL_01db;
				case 5:
					inputSkill4 = inputSkill3;
					num5 = TraceRt.WI((num4), (532816377));
					goto IL_01c0;
				case 3:
					((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)((int)task.curKey), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (TeamEntity)(task.team), (((byte)(0))) != 0, (((byte)(0))) != 0);
					inputSkill4 = task;
					num5 = 0;
					if (TraceRt.On)
					{
						num4 = num5;
						inputSkill3 = inputSkill4;
						num = 5;
						continue;
					}
					goto IL_01c0;
				case 0:
					inputSkill3.bInputing = (byte)num4 != 0;
					inputSkill2 = task;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						inputSkill = inputSkill2;
						num = 6;
						continue;
					}
					goto IL_01db;
				case 7:
					((ActionTask)(task)).EndAction((((byte)(1))) != 0);
					return;
				case 1:
					{
						((TeamEntity)(task.team)).bHasRestInput = (((byte)(0))) != 0;
						((TeamEntity)(task.team)).SetAIState((EAIStateType)(0));
						if (task.curKey != EInputKey.None)
						{
							num = 3;
							continue;
						}
						goto IL_0081;
					}
					IL_01db:
					num2 = num3;
					inputSkill = inputSkill2;
					num = 4;
					continue;
					IL_0081:
					if (bEndAction)
					{
						num = 7;
						continue;
					}
					return;
					IL_01c0:
					num4 = num5;
					inputSkill3 = inputSkill4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((101658632), (bEndAction ? 1 : 0));
			goto IL_0161;
		}

		protected override void OnUpdate(InputSkill task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_0090;
			IL_0090:
			num = 8;
			goto IL_000c;
			IL_000c:
			BattleTurnInfo battleTurnInfo = default;
			Unit unit = default;
			SkillComponent skillComponent = default;
			FSMComponent fSMComponent2 = default;
			bool flag2 = default;
			bool flag3 = default;
			int num15 = default;
			VirtualInputComponent virtualInputComponent = default;
			FSMComponent fSMComponent = default;
			Unit current = default;
			InputSkill inputSkill8 = default;
			int num10 = default;
			int num13 = default;
			InputSkill inputSkill11 = default;
			InputSkill inputSkill2 = default;
			int num4 = default;
			InputSkill inputSkill3 = default;
			int num5 = default;
			InputSkill inputSkill4 = default;
			int num6 = default;
			int num8 = default;
			InputSkill inputSkill6 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 15:
					if (!((TeamEntity)(task.team)).bHasRestInput)
					{
						num = 5;
						continue;
					}
					goto IL_0aac;
				case 8:
					if (task.battleSpt != null)
					{
						num = 3;
						continue;
					}
					goto IL_020e;
				case 11:
					battleTurnInfo = ((BattleScriptComponent)(task.battleSpt)).GetTurnInfo();
					if (battleTurnInfo != null)
					{
						num = 9;
						continue;
					}
					goto IL_0232;
				case 1:
					unit = ((TeamEntity)(task.team)).GetCurMainMember();
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					fSMComponent2 = ((Entity)(unit)).GetComponent<FSMComponent>();
					if (((FSMComponent)(fSMComponent2)).HasManualCondition())
					{
						return;
					}
					num = 7;
					continue;
				case 3:
					if (((BattleScriptComponent)(task.battleSpt)).IsInBattle())
					{
						num = 11;
						continue;
					}
					goto IL_020e;
				case 10:
					num2 = 1;
					goto IL_02d1;
				case 2:
					if (ExprUtility.Or((flag2 ? 1 : 0), (flag3 ? 1 : 0)) != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0aac;
				case 0:
					flag2 = (byte)num15 != 0;
					flag3 = ((FSM)(((FSMComponent)(fSMComponent2)).Fsm)).currentState.tag == ExprUtility.Add((1343776737), (-1343776723));
					if (task.curKey == EInputKey.None)
					{
						num = 2;
						continue;
					}
					goto IL_0aac;
				case 9:
					if (battleTurnInfo.bEnd)
					{
						goto IL_0232;
					}
					num = 1;
					continue;
				case 7:
					virtualInputComponent = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
					num = ((((FSM)(((FSMComponent)(fSMComponent2)).Fsm)).currentState.tag == (1)) ? 10 : 12);
					continue;
				case 6:
					((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)(1))) != 0);
					return;
				case 4:
					((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)(1))) != 0);
					return;
				case 5:
					if (task.bAttackStart)
					{
						num = 14;
						continue;
					}
					goto IL_0aac;
				case 12:
					num2 = ((((FSM)(((FSMComponent)(fSMComponent2)).Fsm)).currentState.tag == 2) ? 1 : 0);
					goto IL_02d1;
				case 14:
					{
						List<Unit> list = ((UnitComponent)(((Entity)(((Entity)(unit)).CurrentScene())).GetComponent<UnitComponent>())).GetActiveUnits();
						bool flag = (byte)(1) != 0;
						List<Unit>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0495:
								num = 7;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState != null)
										{
											num = 5;
											continue;
										}
										break;
									case 5:
										if (((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag != (1))
										{
											num = 8;
											continue;
										}
										break;
									case 8:
										if (((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag != 2)
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										num = ((((Unit)(current)).Type != (EEntityType)2) ? 4 : 0);
										continue;
									case 4:
										fSMComponent = ((Entity)(current)).GetComponent<FSMComponent>();
										if (fSMComponent != null)
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										flag = (byte)(0) != 0;
										goto end_IL_031e;
									case 1:
										if (((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag != 14)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										flag = (byte)(0) != 0;
										break;
									case 7:
										if (enumerator.MoveNext())
										{
											num = 6;
											continue;
										}
										goto end_IL_031e;
									}
									goto IL_0495;
									continue;
									end_IL_031e:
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
						if (flag)
						{
							num = 35;
							goto IL_04fa;
						}
						goto IL_0aac;
					}
					IL_020e:
					num = 4;
					continue;
					IL_04fa:
					while (true)
					{
						InputSkill inputSkill12;
						int num14;
						InputSkill inputSkill9;
						int num11;
						InputSkill inputSkill10;
						int num12;
						InputSkill inputSkill;
						int num3;
						InputSkill inputSkill5;
						int num7;
						InputSkill inputSkill7;
						int num9;
						switch (num)
						{
						case 58:
							inputSkill8.bCanInput = (byte)num10 != 0;
							goto IL_0a3c;
						default:
							num = (((TeamEntity)(task.team)).HasRestSkillOwner() ? 39 : 37);
							break;
						case 57:
							if (((TeamEntity)(task.team)).bChangeSkillTriggered)
							{
								goto IL_073c;
							}
							goto IL_0e05;
						case 34:
							((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)((int)task.curKey), (((byte)(0))) != 0, (TeamEntity)(task.team), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							inputSkill12 = task;
							num14 = 0;
							if (TraceRt.On)
							{
								num13 = num14;
								inputSkill11 = inputSkill12;
								num = 9;
								break;
							}
							goto IL_1184;
						case 10:
						{
							ref FP frame2 = ref task.curDelayInfo.frame;
							frame2 = (frame2) - (FP.One);
							goto IL_0c46;
						}
						case 28:
						{
							eInputDelayType type = task.curDelayInfo.type;
							switch (ExprUtility.Subtract(((int)type), (1)))
							{
							case 0:
								num = 38;
								goto end_IL_04fc;
							case 1:
								num = 2;
								goto end_IL_04fc;
							case 2:
								num = 60;
								goto end_IL_04fc;
							}
							goto IL_0a3c;
						}
						case 59:
							inputSkill2.bCanInput = (byte)num4 != 0;
							goto IL_0a3c;
						case 20:
							if (((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)task.curKey)))
							{
								goto IL_07d6;
							}
							return;
						case 0:
							if (task.curKey == (EInputKey)(19))
							{
								num = 43;
								break;
							}
							goto IL_0e05;
						case 15:
							if (task.role == (ESkillInputRole)2)
							{
								goto IL_0d89;
							}
							return;
						case 56:
							inputSkill9 = inputSkill3;
							num11 = TraceRt.WI((num5), (288034459));
							goto IL_11a4;
						case 7:
							if (!task.bCanInput)
							{
								num = 28;
								break;
							}
							goto IL_0de9;
						case 11:
						{
							ref FP frame = ref task.curDelayInfo.frame;
							frame = (frame) - (FP.One);
							goto IL_0878;
						}
						case 43:
							if (((TeamEntity)(task.team)).changeSkill != null)
							{
								num = 57;
								break;
							}
							goto IL_0e05;
						case 8:
							((TeamEntity)(task.team)).AttackStart((((BattleScriptComponent)(task.battleSpt)).GetCurTurn()));
							return;
						case 49:
							if (((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)(18)))
							{
								goto IL_0d3f;
							}
							goto IL_0f3b;
						case 37:
							if (battleTurnInfo.AttackerTeamID == ((TeamEntity)(task.team)).TeamId)
							{
								num = 32;
								break;
							}
							goto IL_0e53;
						case 25:
							if (task.bCanInput)
							{
								num = 5;
								break;
							}
							goto IL_0de9;
						case 46:
						{
							Unit performAtker = battleTurnInfo.PerformAtker;
							Unit unit2 = ((TeamEntity)(((BattleScriptComponent)(task.battleSpt)).GetOtherTeam((battleTurnInfo.AttackerTeamID)))).GetCurMainMember();
							Log.Error((string)(ZString.Format((string)("技能等待列表不为空但所有行为已结束\n表演回合\n攻击方：{0} {1}\n受击方：{2} {3}\n bAtker:{4} {5} "), (string)(((Unit)(performAtker)).Name()), (string)(((BattleScriptComponent)(task.battleSpt)).GetPerformStr((CPerformAction)(battleTurnInfo.performAtkInfo))), (string)(((Unit)(unit2)).Name()), (string)(((BattleScriptComponent)(task.battleSpt)).GetPerformStr((CPerformAction)(battleTurnInfo.performDefInfo))), (((battleTurnInfo.AttackerTeamID == ((TeamEntity)(task.team)).TeamId) ? ((byte)1) : ((byte)0))) != 0, (string)(((TeamEntity)(task.team)).GetRestSkillOwner()))));
							goto IL_0e53;
						}
						case 4:
							if (task.curKey == EInputKey.None)
							{
								if (!flag2)
								{
									num = 49;
									break;
								}
								goto IL_0d3f;
							}
							goto IL_0f3b;
						case 21:
							inputSkill10 = inputSkill4;
							num12 = TraceRt.WI((num6), (449652414));
							goto IL_1124;
						case 47:
						{
							TeamEntity teamEntity = ((BattleScriptComponent)(task.battleSpt)).GetTeam((battleTurnInfo.AttackerTeamID));
							Log.Error((string)(ZString.Format((string)("技能等待列表不为空但所有行为已结束\n普通回合\n{0} {1}\nbAtker:{2} {3} "), (string)(((Unit)(((TeamEntity)(teamEntity)).GetCurMainMember())).Name()), (string)(((BattleScriptComponent)(task.battleSpt)).GetComboStr((CAttackCombo)(battleTurnInfo.comboInfo))), (((teamEntity == task.team) ? ((byte)1) : ((byte)0))) != 0, (string)(((TeamEntity)(task.team)).GetRestSkillOwner()))));
							goto IL_0e53;
						}
						case 55:
							if (task.curKey != (EInputKey)(19) && !flag2)
							{
								num = 19;
								break;
							}
							return;
						case 39:
							num = ((battleTurnInfo.TurnType == ETurnType.Normal) ? 47 : 46);
							break;
						case 45:
							if (!((Unit)(unit)).WillFreeze)
							{
								num = 10;
								break;
							}
							goto IL_0c46;
						case 1:
							if (!((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)task.curKey)))
							{
								goto IL_0c46;
							}
							goto IL_0e2f;
						case 29:
							((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							return;
						case 6:
							if (!task.bNeedAttackEnd)
							{
								num = 4;
								break;
							}
							goto IL_0f3b;
						case 9:
							inputSkill12 = inputSkill11;
							num14 = TraceRt.WI((num13), (232332378));
							goto IL_1184;
						case 38:
							if ((task.curDelayInfo.frame) > ((0)))
							{
								num = 50;
								break;
							}
							goto IL_0878;
						case 30:
							if (!((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)task.curKey)))
							{
								num = 41;
								break;
							}
							goto IL_0de9;
						case 12:
							if (task.bCanInput)
							{
								num = 36;
								break;
							}
							return;
						case 14:
							inputSkill = inputSkill2;
							num3 = TraceRt.WI((num4), (ExprUtility.Add((-1231127165), (1475817053))));
							goto IL_1144;
						case 36:
							((BattleScriptComponent)(task.battleSpt)).KeyInput((EInputKey)((int)task.curKey), (((byte)(1))) != 0, (TeamEntity)(task.team), (((byte)(0))) != 0, (((byte)(0))) != 0);
							inputSkill5 = task;
							num7 = 1;
							if (TraceRt.On)
							{
								num8 = num7;
								inputSkill6 = inputSkill5;
								num = 40;
								break;
							}
							goto IL_1164;
						case 27:
							if (!((BattleScriptComponent)(task.battleSpt)).BWaitDerive)
							{
								num = 31;
								break;
							}
							return;
						case 50:
							if (!((Unit)(unit)).WillFreeze)
							{
								num = 11;
								break;
							}
							goto IL_0878;
						case 22:
							inputSkill11.bInputing = (byte)num13 != 0;
							((InputSkillHandler)(this)).FreshInputKey((InputSkill)(task));
							if (!task.bAttackStart)
							{
								num = 48;
								break;
							}
							return;
						case 17:
							inputSkill10 = task;
							num12 = 1;
							if (TraceRt.On)
							{
								num6 = num12;
								inputSkill4 = inputSkill10;
								num = 21;
								break;
							}
							goto IL_1124;
						case 13:
							if (!((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)task.curKey)))
							{
								num = 53;
								break;
							}
							goto IL_0de9;
						case 48:
							inputSkill9 = task;
							num11 = 1;
							if (TraceRt.On)
							{
								num5 = num11;
								inputSkill3 = inputSkill9;
								num = 56;
								break;
							}
							goto IL_11a4;
						case 2:
							if (!(task.curDelayInfo.frame) > ((0)))
							{
								goto IL_0c46;
							}
							if (!flag2)
							{
								num = 1;
								break;
							}
							goto IL_0e2f;
						case 24:
							inputSkill7 = task;
							num9 = 1;
							if (TraceRt.On)
							{
								num10 = num9;
								inputSkill8 = inputSkill7;
								num = 44;
								break;
							}
							goto IL_1104;
						case 16:
							if (task.bInputing)
							{
								num = 0;
								break;
							}
							if (!flag2)
							{
								num = 20;
								break;
							}
							goto IL_07d6;
						case 42:
							inputSkill6.bInputing = (byte)num8 != 0;
							if (!task.bAttackStart)
							{
								num = 8;
								break;
							}
							return;
						case 54:
							((BattleScriptComponent)(task.battleSpt)).AttackStart();
							goto IL_0d66;
						case 5:
							switch (task.inputType)
							{
							case EInputType.ForceInput:
								if (flag2)
								{
									break;
								}
								num = 30;
								goto end_IL_04fc;
							case EInputType.CanDispose:
								if (flag2)
								{
									break;
								}
								num = 13;
								goto end_IL_04fc;
							}
							goto IL_0de9;
						case 51:
							if (task.curKey != EInputKey.None)
							{
								num = 7;
								break;
							}
							return;
						case 44:
							inputSkill7 = inputSkill8;
							num9 = TraceRt.WI((num10), (46792945));
							goto IL_1104;
						case 40:
							inputSkill5 = inputSkill6;
							num7 = TraceRt.WI((num8), (29440155));
							goto IL_1164;
						case 33:
							((TeamEntity)(task.team)).SetSkillOwner((Unit)(task.SkillOwner));
							return;
						case 41:
							((VirtualInputComponent)(virtualInputComponent)).AddTemporaryInput((EInputKey)((int)task.curKey), (((byte)(1))) != 0);
							goto IL_0de9;
						case 18:
							if (task.role != ESkillInputRole.NormalAtker)
							{
								num = 15;
								break;
							}
							goto IL_0d89;
						case 31:
							((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)(1))) != 0);
							return;
						case 26:
							if ((task.curDelayInfo.frame) <= ((0)))
							{
								num = 24;
								break;
							}
							goto IL_0a3c;
						case 19:
							if (!((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)task.curKey)))
							{
								goto IL_073c;
							}
							return;
						case 3:
							inputSkill4.bCanInput = (byte)num6 != 0;
							goto IL_0a3c;
						case 23:
							inputSkill3.bAttackStart = (byte)num5 != 0;
							if (!battleTurnInfo.bAtkStart)
							{
								num = 54;
								break;
							}
							goto IL_0d66;
						case 52:
							if ((task.curDelayInfo.frame) <= ((0)))
							{
								num = 17;
								break;
							}
							goto IL_0a3c;
						case 60:
							inputSkill = task;
							num3 = (((BattleScriptComponent)(task.battleSpt)).HasInputEvent((string)(task.curDelayInfo.eventName)) ? 1 : 0);
							if (TraceRt.On)
							{
								num4 = num3;
								inputSkill2 = inputSkill;
								num = 14;
								break;
							}
							goto IL_1144;
						case 32:
							Log.Error((string)("技能等待列表为空但回合未结束"));
							goto IL_0e53;
						case 53:
							{
								((InputSkillHandler)(this)).FinishTask((InputSkill)(task), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								return;
							}
							IL_0e05:
							num = 55;
							break;
							IL_0e53:
							num = 29;
							break;
							IL_0d66:
							num = 18;
							break;
							IL_0d3f:
							num = 27;
							break;
							IL_0f3b:
							num = 51;
							break;
							IL_073c:
							num = 34;
							break;
							IL_1104:
							num10 = num9;
							inputSkill8 = inputSkill7;
							num = 58;
							break;
							IL_0878:
							num = 26;
							break;
							IL_0de9:
							num = 16;
							break;
							IL_11a4:
							num5 = num11;
							inputSkill3 = inputSkill9;
							num = 23;
							break;
							IL_0d89:
							num = 33;
							break;
							IL_1164:
							num8 = num7;
							inputSkill6 = inputSkill5;
							num = 42;
							break;
							IL_1144:
							num4 = num3;
							inputSkill2 = inputSkill;
							num = 59;
							break;
							IL_07d6:
							num = 12;
							break;
							IL_0e2f:
							num = 45;
							break;
							IL_0c46:
							num = 52;
							break;
							IL_1124:
							num6 = num12;
							inputSkill4 = inputSkill10;
							num = 3;
							break;
							IL_0a3c:
							num = 25;
							break;
							IL_1184:
							num13 = num14;
							inputSkill11 = inputSkill12;
							num = 22;
							break;
							end_IL_04fc:
							break;
						}
					}
					IL_0232:
					num = 6;
					continue;
					IL_0aac:
					num = 6;
					goto IL_04fa;
					IL_02d1:
					num15 = num2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((105508843));
			goto IL_0090;
		}

		protected unsafe void FreshInputKey(InputSkill task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_044f;
			IL_044f:
			num = 30;
			goto IL_000b;
			IL_000b:
			BattleTurnInfo battleTurnInfo = default;
			InputSkill inputSkill7 = default;
			int num10 = default;
			bool flag = default;
			int num30 = default;
			InputSkill inputSkill19 = default;
			int num31 = default;
			int num12 = default;
			InputSkill inputSkill9 = default;
			List<int> list4 = default;
			List<int> list2 = default;
			int num7 = default;
			int num24 = default;
			InputSkill inputSkill15 = default;
			int num3 = default;
			InputSkill inputSkill2 = default;
			InputSkill inputSkill11 = default;
			int num14 = default;
			int num18 = default;
			List<int> list6 = default;
			int num16 = default;
			InputSkill inputSkill23 = default;
			int num35 = default;
			InputSkill inputSkill17 = default;
			int num26 = default;
			int num21 = default;
			InputSkill inputSkill12 = default;
			int num8 = default;
			InputSkill inputSkill5 = default;
			List<int> list7 = default;
			int num19 = default;
			int num13 = default;
			InputSkill inputSkill10 = default;
			int num4 = default;
			InputSkill inputSkill3 = default;
			while (true)
			{
				InputSkill inputSkill6;
				int num9;
				int num28;
				InputSkill inputSkill18;
				int num29;
				InputSkill inputSkill8;
				int num11;
				List<int> list3;
				InputSkill inputSkill14;
				int num23;
				InputSkill inputSkill;
				int num2;
				InputSkill inputSkill24;
				int num36;
				int num15;
				List<int> list5;
				int num17;
				List<int> list;
				int num6;
				InputSkill inputSkill21;
				int num33;
				InputSkill inputSkill16;
				int num25;
				InputSkill inputSkill22;
				int num34;
				InputSkill inputSkill13;
				int num22;
				List<int> list8;
				int num27;
				InputSkill inputSkill20;
				int num32;
				InputSkill inputSkill4;
				int num5;
				switch (num)
				{
				case 48:
					Log.Error((string)(ZString.Concat((string)("表演受击方尝试换人 : "), (EPerformType)((int)((CPerform)(battleTurnInfo.PerformInfo)).Type), (string)(" "), (((CPerformAction)(battleTurnInfo.performDefInfo)).OwnerId), (string)("-"), (((CPerformAction)(battleTurnInfo.performDefInfo)).Id))));
					num = ((task.ChangeList.Count <= ExprUtility.Xor((-2097817526), (-2097817525))) ? 54 : 51);
					continue;
				case 53:
					if (task.curKey == (EInputKey)ExprUtility.Multiply((-1468429859), (1466438143)))
					{
						num = 29;
						continue;
					}
					goto IL_076c;
				case 1:
					inputSkill6 = inputSkill7;
					num9 = TraceRt.WI((num10), (362485607));
					goto IL_097a;
				case 26:
					num28 = (((BattleScriptComponent)(task.battleSpt)).SetChangeSkillByID((TeamEntity)(task.team), (Unit)(battleTurnInfo.PerformAtker), (task.ChangeList[0]), ref *(bool*)((UIntPtr)(&flag))) ? 1 : 0);
					inputSkill18 = task;
					num29 = 0;
					if (TraceRt.On)
					{
						num30 = num29;
						inputSkill19 = inputSkill18;
						num31 = num28;
						num = 33;
						continue;
					}
					goto IL_0a68;
				case 55:
					if (task.ChangeList.Count > 0)
					{
						num = 20;
						continue;
					}
					goto IL_076c;
				case 36:
					Log.Error((string)("Perform input change error"));
					num = ((task.ChangeList.Count > 0) ? 11 : 10);
					continue;
				case 10:
					inputSkill8 = task;
					num11 = 1;
					if (TraceRt.On)
					{
						num12 = num11;
						inputSkill9 = inputSkill8;
						num = 9;
						continue;
					}
					goto IL_0ac8;
				case 0:
					list3 = list4;
					TraceRt.WS((298837333));
					goto IL_0a0e;
				case 8:
					list2.RemoveAt(num7);
					goto IL_076c;
				case 54:
					inputSkill14 = task;
					num23 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num24 = num23;
						inputSkill15 = inputSkill14;
						num = 43;
						continue;
					}
					goto IL_09d4;
				case 15:
					inputSkill9.bCanInput = (byte)num12 != 0;
					inputSkill = task;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						inputSkill2 = inputSkill;
						num = 46;
						continue;
					}
					goto IL_0ae6;
				case 29:
					if (task.ChangeList != null)
					{
						num = 55;
						continue;
					}
					goto IL_076c;
				case 28:
					inputSkill2.curKey = (EInputKey)num3;
					return;
				case 45:
					inputSkill11.curKey = (EInputKey)num14;
					list3 = task.ChangeList;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 0;
						continue;
					}
					goto IL_0a0e;
				case 9:
					inputSkill8 = inputSkill9;
					num11 = TraceRt.WI((num12), (115081056));
					goto IL_0ac8;
				case 50:
					if (task.ChangeList.Count == 0)
					{
						goto IL_0374;
					}
					num = 26;
					continue;
				case 2:
					inputSkill24 = inputSkill11;
					num36 = TraceRt.WI((num14), (35039253));
					goto IL_09f2;
				case 13:
					((BattleScriptComponent)(task.battleSpt)).OnAtkInputOver((Unit)(task.SkillOwner));
					return;
				case 24:
					list4.Clear();
					return;
				case 42:
					if (task.ChangeList != null)
					{
						num = 50;
						continue;
					}
					goto IL_0374;
				case 31:
					num15 = num31;
					inputSkill19.bNeedAttackEnd = (byte)num30 != 0;
					list5 = task.ChangeList;
					num17 = 0;
					if (TraceRt.On)
					{
						num18 = num17;
						list6 = list5;
						num16 = num15;
						num = 34;
						continue;
					}
					goto IL_0a8a;
				case 19:
					inputSkill23.bNeedAttackEnd = (byte)num35 != 0;
					list = task.ChangeList;
					num6 = 0;
					if (TraceRt.On)
					{
						num7 = num6;
						list2 = list;
						num = 47;
						continue;
					}
					goto IL_0b22;
				case 12:
					inputSkill17.bCanInput = (byte)num26 != 0;
					inputSkill21 = task;
					num33 = 0;
					if (TraceRt.On)
					{
						num21 = num33;
						inputSkill12 = inputSkill21;
						num = 21;
						continue;
					}
					goto IL_0a48;
				case 27:
					inputSkill16 = inputSkill17;
					num25 = TraceRt.WI((num26), (295670173));
					goto IL_0a2a;
				case 14:
					inputSkill22 = inputSkill23;
					num34 = TraceRt.WI((num35), (28945256));
					goto IL_0b04;
				case 52:
					if (task.role != ESkillInputRole.NormalAtker)
					{
						num = 56;
						continue;
					}
					goto IL_076c;
				case 39:
					num = ((task.role != (ESkillInputRole)2) ? 48 : 42);
					continue;
				case 11:
					((InputSkillHandler)(this)).FreshInputKey((InputSkill)(task));
					return;
				case 56:
					num = ((task.curKey == (EInputKey)(19)) ? 39 : 53);
					continue;
				case 33:
					num28 = num31;
					inputSkill18 = inputSkill19;
					num29 = TraceRt.WI((num30), (27365072));
					goto IL_0a68;
				case 38:
					inputSkill13 = task;
					num22 = 0;
					if (TraceRt.On)
					{
						num8 = num22;
						inputSkill5 = inputSkill13;
						num = 25;
						continue;
					}
					goto IL_095d;
				case 22:
					inputSkill15.bCanInput = (byte)num24 != 0;
					inputSkill24 = task;
					num36 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num14 = num36;
						inputSkill11 = inputSkill24;
						num = 2;
						continue;
					}
					goto IL_09f2;
				case 16:
					inputSkill7.curKey = (EInputKey)num10;
					if (task.curDelayInfo.type == eInputDelayType.Nan)
					{
						num = 3;
						continue;
					}
					goto IL_03ba;
				case 4:
					list8 = list7;
					num27 = num19;
					TraceRt.WS((ExprUtility.Multiply((1428645477), (264917807))));
					goto IL_09b6;
				case 20:
					((TeamEntity)(task.team)).BonusSceneId = (task.ChangeList[ExprUtility.Multiply((-1691519837), (0))]);
					inputSkill22 = task;
					num34 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num35 = num34;
						inputSkill23 = inputSkill22;
						num = 14;
						continue;
					}
					goto IL_0b04;
				case 6:
					inputSkill20 = task;
					num32 = (flag ? 1 : 0);
					if (TraceRt.On)
					{
						num13 = num32;
						inputSkill10 = inputSkill20;
						num = 57;
						continue;
					}
					goto IL_0aaa;
				case 21:
					inputSkill21 = inputSkill12;
					num33 = TraceRt.WI((num21), (213832189));
					goto IL_0a48;
				case 57:
					inputSkill20 = inputSkill10;
					num32 = TraceRt.WI((num13), (410559911));
					goto IL_0aaa;
				case 23:
					if (task.curKey == EInputKey.None)
					{
						num = 44;
						continue;
					}
					return;
				case 51:
					list8 = task.ChangeList;
					num27 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num19 = num27;
						list7 = list8;
						num = 4;
						continue;
					}
					goto IL_09b6;
				case 32:
					inputSkill16 = task;
					num25 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num26 = num25;
						inputSkill17 = inputSkill16;
						num = 27;
						continue;
					}
					goto IL_0a2a;
				case 43:
					inputSkill14 = inputSkill15;
					num23 = TraceRt.WI((num24), (11346679));
					goto IL_09d4;
				case 25:
					inputSkill13 = inputSkill5;
					num22 = TraceRt.WI((num8), (93900434));
					goto IL_095d;
				case 49:
					inputSkill12.curKey = (EInputKey)num21;
					return;
				case 5:
				{
					int num20 = num16;
					list6.RemoveAt(num18);
					num = ((num20 == 0) ? 36 : 6);
					continue;
				}
				case 18:
					list7.RemoveAt(num19);
					((InputSkillHandler)(this)).FreshInputKey((InputSkill)(task));
					return;
				case 34:
					num15 = num16;
					list5 = list6;
					num17 = num18;
					TraceRt.WS((39630247));
					goto IL_0a8a;
				case 40:
					if (task.role == (ESkillInputRole)2)
					{
						goto IL_0444;
					}
					return;
				case 3:
					inputSkill4 = task;
					num5 = 1;
					if (TraceRt.On)
					{
						num4 = num5;
						inputSkill3 = inputSkill4;
						num = 35;
						continue;
					}
					goto IL_0998;
				case 17:
					inputSkill10.bNeedAttackEnd = (byte)num13 != 0;
					goto IL_076c;
				case 37:
					inputSkill5.bCanInput = (byte)num8 != 0;
					inputSkill6 = task;
					num9 = (int)BattleScriptComponentSystem.GetInputKey((string)(task.AttackInput), (((task.inputType == (EInputType)2) ? ((byte)1) : ((byte)0))) != 0, out *(string*)((UIntPtr)Unsafe.AsPointer(ref task.AttackInput)), out *(InputDelayInfo*)((UIntPtr)Unsafe.AsPointer(ref task.curDelayInfo))).Item1;
					if (TraceRt.On)
					{
						num10 = num9;
						inputSkill7 = inputSkill6;
						num = 1;
						continue;
					}
					goto IL_097a;
				case 47:
					list = list2;
					num6 = num7;
					TraceRt.WS((390624070));
					goto IL_0b22;
				case 35:
					inputSkill4 = inputSkill3;
					num5 = TraceRt.WI((num4), (ExprUtility.Add((-1354945797), (1531255933))));
					goto IL_0998;
				case 41:
					inputSkill3.bCanInput = (byte)num4 != 0;
					goto IL_03ba;
				case 46:
					inputSkill = inputSkill2;
					num2 = TraceRt.WI((num3), (335389768));
					goto IL_0ae6;
				case 30:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					battleTurnInfo = ((BattleScriptComponent)(task.battleSpt)).GetTurnInfo();
					if (!battleTurnInfo.bEnd)
					{
						num = 38;
						continue;
					}
					return;
				case 44:
					{
						((TeamEntity)(task.team)).bHasRestInput = (((byte)(0))) != 0;
						if (task.role != ESkillInputRole.NormalAtker)
						{
							num = 40;
							continue;
						}
						goto IL_0444;
					}
					IL_0374:
					num = 32;
					continue;
					IL_0998:
					num4 = num5;
					inputSkill3 = inputSkill4;
					num = 41;
					continue;
					IL_0444:
					num = 13;
					continue;
					IL_076c:
					num = 23;
					continue;
					IL_0aaa:
					num13 = num32;
					inputSkill10 = inputSkill20;
					num = 17;
					continue;
					IL_0ae6:
					num3 = num2;
					inputSkill2 = inputSkill;
					num = 28;
					continue;
					IL_09b6:
					num19 = num27;
					list7 = list8;
					num = 18;
					continue;
					IL_03ba:
					num = 52;
					continue;
					IL_0a68:
					num30 = num29;
					inputSkill19 = inputSkill18;
					num31 = num28;
					num = 31;
					continue;
					IL_09d4:
					num24 = num23;
					inputSkill15 = inputSkill14;
					num = 22;
					continue;
					IL_095d:
					num8 = num22;
					inputSkill5 = inputSkill13;
					num = 37;
					continue;
					IL_0a0e:
					list4 = list3;
					num = 24;
					continue;
					IL_0b04:
					num35 = num34;
					inputSkill23 = inputSkill22;
					num = 19;
					continue;
					IL_0a2a:
					num26 = num25;
					inputSkill17 = inputSkill16;
					num = 12;
					continue;
					IL_0ac8:
					num12 = num11;
					inputSkill9 = inputSkill8;
					num = 15;
					continue;
					IL_0a48:
					num21 = num33;
					inputSkill12 = inputSkill21;
					num = 49;
					continue;
					IL_0b22:
					num7 = num6;
					list2 = list;
					num = 8;
					continue;
					IL_097a:
					num10 = num9;
					inputSkill7 = inputSkill6;
					num = 16;
					continue;
					IL_0a8a:
					num18 = num17;
					list6 = list5;
					num16 = num15;
					num = 5;
					continue;
					IL_09f2:
					num14 = num36;
					inputSkill11 = inputSkill24;
					num = 45;
					continue;
				}
				break;
			}
			TraceRt.E0((391812070));
			goto IL_044f;
		}
	}
}
