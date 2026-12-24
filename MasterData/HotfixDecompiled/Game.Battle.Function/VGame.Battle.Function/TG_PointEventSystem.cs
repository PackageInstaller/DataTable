namespace VGame.Battle.Function
{
	public static class TG_PointEventSystem
	{
		public static void OnFireEvent(this TG_BattleEvent self, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_0108;
			IL_0108:
			num = 11;
			goto IL_000c;
			IL_000c:
			Entity entity = default;
			Scene scene = default;
			CBattlePoint cBattlePoint = default;
			bool flag5 = default;
			TeamEntity teamEntity = default;
			TeamComponent teamComponent = default;
			Unit unit3 = default;
			bool flag = default;
			TG_BattleEvent tG_BattleEvent4 = default;
			Unit unit2 = default;
			bool flag3 = default;
			bool flag2 = default;
			bool flag4 = default;
			Scene scene2 = default;
			object obj = default;
			object obj3 = default;
			TG_BattleEvent tG_BattleEvent2 = default;
			int num3 = default;
			int num4 = default;
			ETriggerTarget eTriggerTarget = default;
			while (true)
			{
				object obj2;
				object obj4;
				TG_BattleEvent tG_BattleEvent3;
				Unit unit;
				TG_BattleEvent tG_BattleEvent;
				int num2;
				int num5;
				switch (num)
				{
				case 17:
				{
					Scene scene4 = ((Entity)(entity)).DomainScene();
					if (scene4 == null)
					{
						scene = scene4;
						num = 40;
					}
					else
					{
						scene = scene4;
						num = 22;
					}
					continue;
				}
				case 15:
					if (!((TG_BattleEvent)(self)).HasTag((CBattlePoint)(cBattlePoint)))
					{
						return;
					}
					num = 39;
					continue;
				case 10:
					flag5 = (byte)(0) != 0;
					num = ((!(entity is TeamEntity)) ? 24 : 44);
					continue;
				case 14:
					teamEntity = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit3));
					goto IL_06ff;
				case 3:
					obj2 = null;
					goto IL_0793;
				case 2:
					if (((ValueInput<int>)(self.limitTime)).value >= 0)
					{
						num = 19;
						continue;
					}
					goto IL_0406;
				case 34:
					flag = ((argv.Team == teamEntity) ? 1 : 0) == 0;
					goto IL_011d;
				case 40:
					obj4 = null;
					goto IL_07cb;
				case 32:
					tG_BattleEvent3 = tG_BattleEvent4;
					unit = unit2;
					TraceRt.WO((unit), (421116825));
					goto IL_07f7;
				case 16:
				{
					teamEntity = null;
					unit3 = null;
					flag3 = (byte)(0) != 0;
					flag2 = ((ValueInput<bool>)(self.bTriggerInBackUp)).value;
					flag4 = ((ValueInput<bool>)(self.bListenOtherMember)).value;
					Scene scene3 = ((Entity)(entity)).CurrentScene();
					if (scene3 == null)
					{
						scene2 = scene3;
						num = 3;
					}
					else
					{
						scene2 = scene3;
						num = 33;
					}
					continue;
				}
				case 33:
					obj2 = ((Entity)(scene2)).GetComponent<TeamComponent>();
					goto IL_0793;
				case 36:
					obj4 = obj;
					if (obj4 == null)
					{
						obj3 = obj4;
						num = 17;
						continue;
					}
					goto IL_07cb;
				case 22:
					obj4 = ((Entity)(scene)).GetComponent<TeamComponent>();
					goto IL_07cb;
				case 4:
					tG_BattleEvent = tG_BattleEvent2;
					num2 = TraceRt.WI((num3), (243314323));
					goto IL_0817;
				case 42:
					tG_BattleEvent2.triggerTime = num3;
					((FlowOutput)(self.exec)).Call((default));
					return;
				case 24:
					unit3 = entity as Unit;
					num = ((((Unit)(unit3)).Type != (EEntityType)(4)) ? 14 : 8);
					continue;
				case 38:
					switch (((CBattlePoint)(cBattlePoint)).Type)
					{
					case EBPType.Global:
						goto IL_0252;
					case EBPType.Character:
						goto IL_03d8;
					case EBPType.Team:
						goto IL_0581;
					}
					goto IL_011d;
				case 19:
					if (self.triggerTime < ((ValueInput<int>)(self.limitTime)).value)
					{
						goto IL_0406;
					}
					return;
				case 27:
					flag = ((argv.Team == teamEntity) ? 1 : 0) == 0;
					goto IL_011d;
				case 35:
					num5 = ((argv.Team == teamEntity) ? 1 : 0);
					goto IL_07d9;
				case 43:
					if (((TeamEntity)(teamEntity)).GetCurMainMember() != unit3)
					{
						goto IL_011d;
					}
					goto IL_03cc;
				case 8:
					flag5 = (byte)(1) != 0;
					flag = (byte)(1) != 0;
					goto IL_06ff;
				case 12:
					flag = argv.Team == teamEntity;
					goto IL_011d;
				case 28:
					teamComponent = (TeamComponent)obj3;
					if (teamComponent == null)
					{
						num = 6;
						continue;
					}
					goto IL_0558;
				case 18:
					flag = ((argv.Team == teamEntity) ? 1 : 0) == 0;
					goto IL_011d;
				case 11:
					if (self.bStart)
					{
						num = 26;
						continue;
					}
					return;
				case 29:
					flag = argv.Team == teamEntity;
					goto IL_011d;
				case 7:
					num5 = 0;
					goto IL_07d9;
				case 30:
					if (((TeamEntity)(teamEntity)).GetCurMainMember() == unit3)
					{
						goto IL_00fc;
					}
					goto IL_011d;
				case 0:
					tG_BattleEvent4.EventOwner = unit2;
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 25:
					if (argv.Unit == unit3)
					{
						num = 41;
					}
					else
					{
						num = (flag4 ? 35 : 7);
					}
					continue;
				case 41:
					num5 = 1;
					goto IL_07d9;
				case 5:
					flag = ((argv.Team == teamEntity) ? 1 : 0) == 0;
					goto IL_011d;
				case 37:
					flag = argv.Team == teamEntity;
					goto IL_011d;
				case 20:
					if (((TeamEntity)(teamEntity)).GetCurMainMember() != entity)
					{
						goto IL_011d;
					}
					goto IL_0412;
				case 39:
					entity = ((Graph)(((Node)(self)).rootGraph)).Agent<Entity>();
					if (entity != null)
					{
						num = 16;
						continue;
					}
					return;
				case 44:
					teamEntity = entity as TeamEntity;
					unit3 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					flag3 = (byte)(1) != 0;
					goto IL_06ff;
				case 21:
					if (((TeamEntity)(teamEntity)).GetCurMainMember() != unit3)
					{
						goto IL_011d;
					}
					goto IL_025b;
				case 23:
					flag = (byte)num4 != 0;
					goto IL_011d;
				case 6:
					if (!(entity is TeamEntity))
					{
						return;
					}
					goto IL_0558;
				case 1:
					tG_BattleEvent3 = self;
					unit = argv.Unit;
					if (TraceRt.On)
					{
						unit2 = unit;
						tG_BattleEvent4 = tG_BattleEvent3;
						num = 32;
						continue;
					}
					goto IL_07f7;
				case 26:
				{
					flag = (byte)(0) != 0;
					int eventID = argv.EventID;
					eTriggerTarget = ((ValueInput<ETriggerTarget>)(self.target)).value;
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((eventID));
					if (cBattlePoint == null)
					{
						return;
					}
					num = 15;
					continue;
				}
				case 13:
					flag = (byte)(1) != 0;
					goto IL_011d;
				case 31:
					{
						tG_BattleEvent = self;
						num2 = tG_BattleEvent.triggerTime + (1);
						if (TraceRt.On)
						{
							num3 = num2;
							tG_BattleEvent2 = tG_BattleEvent;
							num = 4;
							continue;
						}
						goto IL_0817;
					}
					IL_0406:
					num = 31;
					continue;
					IL_0252:
					if (!flag2)
					{
						num = 21;
						continue;
					}
					goto IL_025b;
					IL_0793:
					obj = obj2;
					num = 36;
					continue;
					IL_025b:
					num = 13;
					continue;
					IL_06ff:
					if (!flag5)
					{
						num = 38;
						continue;
					}
					goto IL_011d;
					IL_0817:
					num3 = num2;
					tG_BattleEvent2 = tG_BattleEvent;
					num = 42;
					continue;
					IL_0558:
					num = 10;
					continue;
					IL_07d9:
					num4 = num5;
					num = 23;
					continue;
					IL_0581:
					if (eTriggerTarget != ETriggerTarget.Self)
					{
						if (flag3)
						{
							num = 34;
							continue;
						}
						if (!flag2)
						{
							num = 30;
							continue;
						}
						goto IL_00fc;
					}
					if (flag3)
					{
						num = 37;
						continue;
					}
					if (!flag2)
					{
						num = 20;
						continue;
					}
					goto IL_0412;
					IL_011d:
					num = 1;
					continue;
					IL_0412:
					num = 29;
					continue;
					IL_07f7:
					unit2 = unit;
					tG_BattleEvent4 = tG_BattleEvent3;
					num = 0;
					continue;
					IL_00fc:
					num = 27;
					continue;
					IL_03d8:
					if (eTriggerTarget == ETriggerTarget.Self)
					{
						num = (flag3 ? 12 : 25);
						continue;
					}
					if (!flag3)
					{
						if (!flag2)
						{
							num = 43;
							continue;
						}
						goto IL_03cc;
					}
					num = 18;
					continue;
					IL_07cb:
					obj3 = obj4;
					num = 28;
					continue;
					IL_03cc:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((18397746));
			goto IL_0108;
		}

		public static bool HasTag(this TG_BattleEvent self, CBattlePoint pointConf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00a9;
			IL_00a9:
			num = 3;
			goto IL_000b;
			IL_000b:
			bool flag = default;
			List<EBPTag> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((ValueInput<List<EBPTag>>)(self.tags)).value != null) ? 4 : 2);
					continue;
				case 5:
					flag &= ((CBattlePoint)(pointConf)).Tags.Contains(list[num2]);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_006e;
				case 1:
					if (num2 < list.Count)
					{
						num = 5;
						continue;
					}
					return flag;
				case 4:
					flag = (byte)(1) != 0;
					list = ((ValueInput<List<EBPTag>>)(self.tags)).value;
					num2 = 0;
					goto IL_006e;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_006e:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((402549588));
			goto IL_00a9;
		}
	}
}
