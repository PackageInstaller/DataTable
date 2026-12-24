namespace VGame.UniScript.Impl
{
	public static class GS_OnCharacterOnStageSystem
	{
		public static void OnBattleEvent(this GS_OnCharacterOnStage self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 24;
				goto IL_000c;
			}
			goto IL_0446;
			IL_0446:
			num = 17;
			goto IL_000c;
			IL_000c:
			GS_OnCharacterOnStage gS_OnCharacterOnStage6 = default;
			int num7 = default;
			Entity entity4 = default;
			int num4 = default;
			GS_OnCharacterOnStage gS_OnCharacterOnStage3 = default;
			TeamEntity teamEntity2 = default;
			Entity entity7 = default;
			TeamEntity teamEntity = default;
			object obj4 = default;
			Entity entity = default;
			GS_OnCharacterOnStage gS_OnCharacterOnStage8 = default;
			int num9 = default;
			int num3 = default;
			GS_OnCharacterOnStage gS_OnCharacterOnStage2 = default;
			object obj3 = default;
			CBattlePoint cBattlePoint = default;
			Entity entity3 = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				Entity entity5;
				object obj2;
				object obj;
				GS_OnCharacterOnStage gS_OnCharacterOnStage4;
				int num5;
				GS_OnCharacterOnStage gS_OnCharacterOnStage7;
				int num8;
				GS_OnCharacterOnStage gS_OnCharacterOnStage;
				int num2;
				GS_OnCharacterOnStage gS_OnCharacterOnStage5;
				int num6;
				switch (num)
				{
				case 7:
					gS_OnCharacterOnStage6.atkAfterResultActive = (byte)num7 != 0;
					return;
				case 19:
					entity5 = entity4;
					obj2 = null;
					goto IL_04b5;
				case 9:
					obj = null;
					goto IL_04e1;
				case 3:
					gS_OnCharacterOnStage4 = self;
					num5 = 0;
					if (TraceRt.On)
					{
						num4 = num5;
						gS_OnCharacterOnStage3 = gS_OnCharacterOnStage4;
						num = 12;
						continue;
					}
					goto IL_055f;
				case 8:
					if (argv.Team == teamEntity2)
					{
						num = 14;
						continue;
					}
					goto IL_03c0;
				case 13:
				{
					Entity entity6 = entity7;
					teamEntity = obj4 as TeamEntity;
					if (entity6 == null)
					{
						entity = entity6;
						num = 9;
					}
					else
					{
						entity = entity6;
						num = 26;
					}
					continue;
				}
				case 23:
					if (argv.Team == teamEntity)
					{
						num = 11;
						continue;
					}
					return;
				case 26:
					obj = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
					goto IL_04e1;
				case 0:
					gS_OnCharacterOnStage7 = gS_OnCharacterOnStage8;
					num8 = TraceRt.WI((num9), (204519338));
					goto IL_051f;
				case 10:
					gS_OnCharacterOnStage = self;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						gS_OnCharacterOnStage2 = gS_OnCharacterOnStage;
						num = 27;
						continue;
					}
					goto IL_053f;
				case 16:
					if (((ValueInput<bool>)(self.ignoreFirstRound)).value)
					{
						num = 4;
						continue;
					}
					goto IL_0383;
				case 6:
				{
					teamEntity2 = obj3 as TeamEntity;
					bool flag = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)1027);
					bool flag2 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(42));
					bool flag3 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(43));
					bool flag4 = ((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)(35));
					if (!flag)
					{
						if (!flag2)
						{
							if (!flag3)
							{
								if (!flag4)
								{
									return;
								}
								num = 8;
							}
							else
							{
								num = 1;
							}
						}
						else
						{
							num = 15;
						}
					}
					else
					{
						num = 16;
					}
					continue;
				}
				case 27:
					gS_OnCharacterOnStage = gS_OnCharacterOnStage2;
					num2 = TraceRt.WI((num3), (20461883));
					goto IL_053f;
				case 12:
					gS_OnCharacterOnStage4 = gS_OnCharacterOnStage3;
					num5 = TraceRt.WI((num4), (909126594 ^ 0x2536D47B));
					goto IL_055f;
				case 2:
					GS_OnCharacterOnStageSystem.TriggerOutput((GS_OnCharacterOnStage)(self), (TeamEntity)(teamEntity));
					return;
				case 28:
					gS_OnCharacterOnStage8.defAfterResultActive = (byte)num9 != 0;
					return;
				case 21:
					entity5 = entity4;
					obj2 = ((Entity)(entity3)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_04b5;
				case 18:
					gS_OnCharacterOnStage2.atkAfterResultActive = (byte)num3 != 0;
					GS_OnCharacterOnStageSystem.TriggerOutput((GS_OnCharacterOnStage)(self), (TeamEntity)(teamEntity2));
					return;
				case 5:
				{
					Entity entity2 = ((Node)(self)).GraphAgent<Entity>();
					if (entity2 == null)
					{
						entity3 = entity2;
						entity4 = entity2;
						num = 19;
					}
					else
					{
						entity3 = entity2;
						entity4 = entity2;
						num = 21;
					}
					continue;
				}
				case 25:
					gS_OnCharacterOnStage3.defAfterResultActive = (byte)num4 != 0;
					GS_OnCharacterOnStageSystem.TriggerOutput((GS_OnCharacterOnStage)(self), (TeamEntity)(teamEntity));
					return;
				case 1:
					gS_OnCharacterOnStage7 = self;
					num8 = 1;
					if (TraceRt.On)
					{
						num9 = num8;
						gS_OnCharacterOnStage8 = gS_OnCharacterOnStage7;
						num = 0;
						continue;
					}
					goto IL_051f;
				case 15:
					gS_OnCharacterOnStage5 = self;
					num6 = 1;
					if (TraceRt.On)
					{
						num7 = num6;
						gS_OnCharacterOnStage6 = gS_OnCharacterOnStage5;
						num = 22;
						continue;
					}
					goto IL_04ff;
				case 11:
					if (self.defAfterResultActive)
					{
						num = 3;
						continue;
					}
					return;
				case 22:
					gS_OnCharacterOnStage5 = gS_OnCharacterOnStage6;
					num6 = TraceRt.WI((num7), (332413833));
					goto IL_04ff;
				case 14:
					if (self.atkAfterResultActive)
					{
						num = 10;
						continue;
					}
					goto IL_03c0;
				case 20:
					if (((BattleScriptComponent)(battleScriptComponent)).CurRound <= (1))
					{
						return;
					}
					goto IL_0383;
				case 17:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((argv.EventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 5;
					continue;
				case 4:
					{
						battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(self)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
						if (battleScriptComponent != null)
						{
							num = 20;
							continue;
						}
						goto IL_0383;
					}
					IL_055f:
					num4 = num5;
					gS_OnCharacterOnStage3 = gS_OnCharacterOnStage4;
					num = 25;
					continue;
					IL_053f:
					num3 = num2;
					gS_OnCharacterOnStage2 = gS_OnCharacterOnStage;
					num = 18;
					continue;
					IL_051f:
					num9 = num8;
					gS_OnCharacterOnStage8 = gS_OnCharacterOnStage7;
					num = 28;
					continue;
					IL_04ff:
					num7 = num6;
					gS_OnCharacterOnStage6 = gS_OnCharacterOnStage5;
					num = 7;
					continue;
					IL_04e1:
					obj3 = obj;
					num = 6;
					continue;
					IL_04b5:
					obj4 = obj2;
					entity7 = entity5;
					num = 13;
					continue;
					IL_03c0:
					num = 23;
					continue;
					IL_0383:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((291895427));
			goto IL_0446;
		}

		private static void TriggerOutput(GS_OnCharacterOnStage self, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_013e;
			IL_013e:
			num = 8;
			goto IL_000b;
			IL_000b:
			GS_OnCharacterOnStage gS_OnCharacterOnStage13 = default;
			GS_OnCharacterOnStage gS_OnCharacterOnStage6 = default;
			GS_OnCharacterOnStage gS_OnCharacterOnStage9 = default;
			object obj4 = default;
			Unit unit = default;
			GS_OnCharacterOnStage gS_OnCharacterOnStage10 = default;
			GS_OnCharacterOnStage gS_OnCharacterOnStage4 = default;
			object obj2 = default;
			object obj6 = default;
			GS_OnCharacterOnStage gS_OnCharacterOnStage = default;
			int num2 = default;
			GS_OnCharacterOnStage gS_OnCharacterOnStage7 = default;
			int num3 = default;
			GS_OnCharacterOnStage gS_OnCharacterOnStage3 = default;
			while (true)
			{
				GS_OnCharacterOnStage gS_OnCharacterOnStage12;
				object obj5;
				GS_OnCharacterOnStage gS_OnCharacterOnStage8;
				int num4;
				GS_OnCharacterOnStage gS_OnCharacterOnStage5;
				object obj3;
				GS_OnCharacterOnStage gS_OnCharacterOnStage11;
				int num5;
				GS_OnCharacterOnStage gS_OnCharacterOnStage2;
				object obj;
				switch (num)
				{
				case 15:
				{
					GS_OnCharacterOnStage gS_OnCharacterOnStage14 = gS_OnCharacterOnStage13;
					if (team == null)
					{
						gS_OnCharacterOnStage6 = gS_OnCharacterOnStage14;
						num = 6;
					}
					else
					{
						gS_OnCharacterOnStage6 = gS_OnCharacterOnStage14;
						num = 2;
					}
					continue;
				}
				case 14:
					gS_OnCharacterOnStage12 = gS_OnCharacterOnStage9;
					obj5 = obj4;
					TraceRt.WO((obj5), (195665627));
					goto IL_01f3;
				case 11:
				{
					gS_OnCharacterOnStage9.currentMain = (Unit)obj4;
					Unit currentMain = self.currentMain;
					if (currentMain == null)
					{
						unit = currentMain;
						gS_OnCharacterOnStage10 = self;
						num = 7;
					}
					else
					{
						unit = currentMain;
						gS_OnCharacterOnStage10 = self;
						num = 1;
					}
					continue;
				}
				case 1:
					gS_OnCharacterOnStage8 = gS_OnCharacterOnStage10;
					num4 = ((Unit)(unit)).ConfigId;
					goto IL_0220;
				case 7:
					gS_OnCharacterOnStage8 = gS_OnCharacterOnStage10;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0220;
				case 13:
					gS_OnCharacterOnStage5 = gS_OnCharacterOnStage4;
					obj3 = obj2;
					if (obj3 == null)
					{
						obj6 = obj3;
						gS_OnCharacterOnStage13 = gS_OnCharacterOnStage5;
						num = 15;
						continue;
					}
					goto IL_01d5;
				case 4:
					gS_OnCharacterOnStage12 = gS_OnCharacterOnStage13;
					obj5 = obj6;
					if (TraceRt.On)
					{
						obj4 = obj5;
						gS_OnCharacterOnStage9 = gS_OnCharacterOnStage12;
						num = 14;
						continue;
					}
					goto IL_01f3;
				case 10:
					gS_OnCharacterOnStage11 = gS_OnCharacterOnStage;
					num5 = TraceRt.WI((num2), (149346816));
					goto IL_023e;
				case 12:
					gS_OnCharacterOnStage11 = gS_OnCharacterOnStage7;
					num5 = num3;
					if (TraceRt.On)
					{
						num2 = num5;
						gS_OnCharacterOnStage = gS_OnCharacterOnStage11;
						num = 10;
						continue;
					}
					goto IL_023e;
				case 8:
					if (team == null)
					{
						gS_OnCharacterOnStage3 = self;
						num = 5;
					}
					else
					{
						gS_OnCharacterOnStage3 = self;
						num = 9;
					}
					continue;
				case 2:
					gS_OnCharacterOnStage5 = gS_OnCharacterOnStage6;
					obj3 = ((TeamEntity)(team)).GetCurMainMember();
					goto IL_01d5;
				case 6:
					gS_OnCharacterOnStage5 = gS_OnCharacterOnStage6;
					obj3 = null;
					goto IL_01d5;
				case 9:
					gS_OnCharacterOnStage2 = gS_OnCharacterOnStage3;
					obj = ((TeamEntity)(team)).changeSkillNewMember;
					goto IL_019e;
				case 5:
					gS_OnCharacterOnStage2 = gS_OnCharacterOnStage3;
					obj = null;
					goto IL_019e;
				case 3:
					{
						gS_OnCharacterOnStage.characterId = num2;
						((FlowOutput)(self.trigger)).Call((default));
						return;
					}
					IL_019e:
					obj2 = obj;
					gS_OnCharacterOnStage4 = gS_OnCharacterOnStage2;
					num = 13;
					continue;
					IL_0220:
					num3 = num4;
					gS_OnCharacterOnStage7 = gS_OnCharacterOnStage8;
					num = 12;
					continue;
					IL_01f3:
					obj4 = obj5;
					gS_OnCharacterOnStage9 = gS_OnCharacterOnStage12;
					num = 11;
					continue;
					IL_023e:
					num2 = num5;
					gS_OnCharacterOnStage = gS_OnCharacterOnStage11;
					num = 3;
					continue;
					IL_01d5:
					obj6 = obj3;
					gS_OnCharacterOnStage13 = gS_OnCharacterOnStage5;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((142983738));
			goto IL_013e;
		}
	}
}
