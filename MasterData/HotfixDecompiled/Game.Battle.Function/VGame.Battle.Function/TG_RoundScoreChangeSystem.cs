namespace VGame.Battle.Function
{
	public static class TG_RoundScoreChangeSystem
	{
		public static void OnFireEvent(this TG_RoundScoreChange self, Evt_RoundScoreChange argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_01ab;
			IL_01ab:
			num = 9;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			TeamEntity teamEntity = default;
			TG_RoundScoreChange tG_RoundScoreChange5 = default;
			int num4 = default;
			TG_RoundScoreChange tG_RoundScoreChange9 = default;
			int num8 = default;
			int num7 = default;
			TG_RoundScoreChange tG_RoundScoreChange8 = default;
			ETriggerTarget eTriggerTarget = default;
			Entity entity = default;
			TeamComponent teamComponent = default;
			TG_RoundScoreChange tG_RoundScoreChange3 = default;
			int num3 = default;
			TeamEntity teamEntity2 = default;
			TG_RoundScoreChange tG_RoundScoreChange = default;
			Unit unit = default;
			while (true)
			{
				TG_RoundScoreChange tG_RoundScoreChange6;
				int num5;
				TG_RoundScoreChange tG_RoundScoreChange10;
				int num9;
				TG_RoundScoreChange tG_RoundScoreChange7;
				int num6;
				TG_RoundScoreChange tG_RoundScoreChange2;
				int num2;
				TG_RoundScoreChange tG_RoundScoreChange4;
				TeamEntity teamEntity3;
				switch (num)
				{
				case 11:
					flag = teamEntity == argv.Team;
					goto IL_01d5;
				case 14:
					tG_RoundScoreChange6 = tG_RoundScoreChange5;
					num5 = TraceRt.WI((num4), (197435558));
					goto IL_03a3;
				case 2:
					tG_RoundScoreChange10 = tG_RoundScoreChange9;
					num9 = TraceRt.WI((num8), (177980934));
					goto IL_03e3;
				case 12:
					tG_RoundScoreChange5.newSource = num4;
					tG_RoundScoreChange7 = self;
					num6 = argv.addSource;
					if (TraceRt.On)
					{
						num7 = num6;
						tG_RoundScoreChange8 = tG_RoundScoreChange7;
						num = 0;
						continue;
					}
					goto IL_03c3;
				case 9:
					eTriggerTarget = ((ValueInput<ETriggerTarget>)(self.target)).value;
					entity = ((Graph)(((Node)(self)).rootGraph)).Agent<Entity>();
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					teamEntity = null;
					teamComponent = ((Entity)(((Entity)(entity)).CurrentScene())).GetComponent<TeamComponent>();
					num = ((!(entity is TeamEntity)) ? 8 : 16);
					continue;
				case 5:
					tG_RoundScoreChange2 = tG_RoundScoreChange3;
					num2 = TraceRt.WI((num3), (500124094));
					goto IL_0383;
				case 18:
					tG_RoundScoreChange4 = self;
					teamEntity3 = argv.Team;
					if (TraceRt.On)
					{
						teamEntity2 = teamEntity3;
						tG_RoundScoreChange = tG_RoundScoreChange4;
						num = 4;
						continue;
					}
					goto IL_0363;
				case 0:
					tG_RoundScoreChange7 = tG_RoundScoreChange8;
					num6 = TraceRt.WI((num7), (186953298));
					goto IL_03c3;
				case 6:
					tG_RoundScoreChange8.addSource = num7;
					tG_RoundScoreChange10 = self;
					num9 = argv.enemySource;
					if (TraceRt.On)
					{
						num8 = num9;
						tG_RoundScoreChange9 = tG_RoundScoreChange10;
						num = 2;
						continue;
					}
					goto IL_03e3;
				case 3:
					tG_RoundScoreChange3.oldSource = num3;
					tG_RoundScoreChange6 = self;
					num5 = argv.newSource;
					if (TraceRt.On)
					{
						num4 = num5;
						tG_RoundScoreChange5 = tG_RoundScoreChange6;
						num = 14;
						continue;
					}
					goto IL_03a3;
				case 15:
					tG_RoundScoreChange9.enemySource = num8;
					((FlowOutput)(self.exec)).Call((default));
					return;
				case 8:
					unit = entity as Unit;
					num = ((((Unit)(unit)).Type == (EEntityType)ExprUtility.Add((2018297415), (-2018297411))) ? 13 : 1);
					continue;
				case 1:
					teamEntity = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit));
					goto IL_00ce;
				case 4:
					tG_RoundScoreChange4 = tG_RoundScoreChange;
					teamEntity3 = teamEntity2;
					TraceRt.WO((teamEntity3), (24105546));
					goto IL_0363;
				case 17:
					tG_RoundScoreChange.Team = teamEntity2;
					tG_RoundScoreChange2 = self;
					num2 = argv.oldSource;
					if (TraceRt.On)
					{
						num3 = num2;
						tG_RoundScoreChange3 = tG_RoundScoreChange2;
						num = 5;
						continue;
					}
					goto IL_0383;
				case 16:
					teamEntity = entity as TeamEntity;
					goto IL_00ce;
				case 13:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_00ce;
				case 7:
					{
						flag = ((teamEntity == argv.Team) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
						goto IL_01d5;
					}
					IL_00ce:
					if (!flag)
					{
						num = ((eTriggerTarget == ETriggerTarget.Self) ? 11 : 7);
						continue;
					}
					goto IL_01d5;
					IL_03a3:
					num4 = num5;
					tG_RoundScoreChange5 = tG_RoundScoreChange6;
					num = 12;
					continue;
					IL_01d5:
					if (flag)
					{
						num = 18;
						continue;
					}
					return;
					IL_03c3:
					num7 = num6;
					tG_RoundScoreChange8 = tG_RoundScoreChange7;
					num = 6;
					continue;
					IL_03e3:
					num8 = num9;
					tG_RoundScoreChange9 = tG_RoundScoreChange10;
					num = 15;
					continue;
					IL_0363:
					teamEntity2 = teamEntity3;
					tG_RoundScoreChange = tG_RoundScoreChange4;
					num = 17;
					continue;
					IL_0383:
					num3 = num2;
					tG_RoundScoreChange3 = tG_RoundScoreChange2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((0x2EFC3DD3 ^ 932668739));
			goto IL_01ab;
		}
	}
}
