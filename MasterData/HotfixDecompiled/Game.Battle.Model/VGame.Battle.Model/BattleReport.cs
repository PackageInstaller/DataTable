namespace VGame.Battle.Model
{
	[Serializable]
	public class BattleReport
	{
		public int day;

		public int dungeonID;

		public uint DungeonBattleID;

		public List<CharacterBattleReport> characterReports = new List<CharacterBattleReport>();

		public BattleReport Clone()
		{
			int num;
			if (TraceRt.On)
			{
				num = 23;
				goto IL_000b;
			}
			goto IL_0314;
			IL_0314:
			num = 20;
			goto IL_000b;
			IL_000b:
			BattleReport battleReport3 = default;
			BattleReport battleReport4 = default;
			int num8 = default;
			BattleReport battleReport9 = default;
			BattleReport battleReport10 = default;
			int num11 = default;
			BattleReport battleReport7 = default;
			BattleReport battleReport6 = default;
			int num10 = default;
			BattleReport battleReport15 = default;
			BattleReport battleReport16 = default;
			List<CharacterBattleReport> list13 = default;
			List<CharacterBattleReport> list5 = default;
			CharacterBattleReport characterBattleReport11 = default;
			CharacterBattleReport characterBattleReport10 = default;
			int num6 = default;
			CharacterBattleReport characterBattleReport9 = default;
			int num13 = default;
			CharacterBattleReport characterBattleReport14 = default;
			CharacterBattleReport characterBattleReport13 = default;
			List<CharacterBattleReport> list10 = default;
			int num7 = default;
			BattleReport battleReport = default;
			List<CharacterBattleReport> list7 = default;
			CharacterBattleReport characterBattleReport12 = default;
			List<CharacterBattleReport> list4 = default;
			CharacterBattleReport characterBattleReport6 = default;
			CharacterBattleReport characterBattleReport7 = default;
			int num4 = default;
			List<CharacterBattleReport> list17 = default;
			CharacterBattleReport characterBattleReport19 = default;
			CharacterBattleReport characterBattleReport20 = default;
			int num17 = default;
			List<CharacterBattleReport> list15 = default;
			int num3 = default;
			CharacterBattleReport characterBattleReport4 = default;
			CharacterBattleReport characterBattleReport2 = default;
			List<CharacterBattleReport> list2 = default;
			List<CharacterBattleReport> list8 = default;
			object obj2 = default;
			while (true)
			{
				BattleReport battleReport8;
				BattleReport battleReport11;
				int num12;
				BattleReport battleReport2;
				BattleReport battleReport5;
				int num9;
				BattleReport battleReport17;
				BattleReport battleReport18;
				List<CharacterBattleReport> list16;
				List<CharacterBattleReport> list12;
				CharacterBattleReport characterBattleReport17;
				CharacterBattleReport characterBattleReport18;
				int num15;
				List<CharacterBattleReport> list11;
				CharacterBattleReport characterBattleReport15;
				CharacterBattleReport characterBattleReport16;
				int num14;
				BattleReport battleReport12;
				BattleReport battleReport13;
				int num16;
				List<CharacterBattleReport> list3;
				CharacterBattleReport characterBattleReport5;
				CharacterBattleReport characterBattleReport8;
				int num5;
				List<CharacterBattleReport> list18;
				CharacterBattleReport characterBattleReport21;
				CharacterBattleReport characterBattleReport22;
				int num18;
				List<CharacterBattleReport> list9;
				object obj3;
				List<CharacterBattleReport> list;
				CharacterBattleReport characterBattleReport;
				CharacterBattleReport characterBattleReport3;
				int num2;
				List<CharacterBattleReport> list6;
				object obj;
				switch (num)
				{
				case 26:
					battleReport8 = battleReport3;
					battleReport11 = battleReport4;
					num12 = TraceRt.WI((num8), (322077004));
					goto IL_0404;
				case 18:
					battleReport8 = battleReport9;
					battleReport10.day = num11;
					battleReport11 = battleReport8;
					num12 = dungeonID;
					if (TraceRt.On)
					{
						num8 = num12;
						battleReport4 = battleReport11;
						battleReport3 = battleReport8;
						num = 26;
						continue;
					}
					goto IL_0404;
				case 19:
					battleReport2 = battleReport7;
					battleReport5 = battleReport6;
					num9 = TraceRt.WI((num10), (433521826));
					goto IL_0426;
				case 21:
					battleReport17 = battleReport15;
					battleReport18 = battleReport16;
					list16 = list13;
					TraceRt.WO((list16), (1121903710 ^ 0x46935C8B));
					goto IL_0448;
				case 12:
					list12 = list5;
					characterBattleReport17 = characterBattleReport11;
					characterBattleReport10.style = num6;
					characterBattleReport18 = characterBattleReport17;
					num15 = (characterBattleReport9.bOnStage ? 1 : 0);
					if (TraceRt.On)
					{
						num13 = num15;
						characterBattleReport14 = characterBattleReport18;
						characterBattleReport13 = characterBattleReport17;
						list10 = list12;
						num = 14;
						continue;
					}
					goto IL_0511;
				case 25:
					if (num7 < characterReports.Count)
					{
						num = 4;
						continue;
					}
					return battleReport;
				case 5:
					battleReport17 = battleReport7;
					battleReport6.DungeonBattleID = (uint)num10;
					battleReport18 = battleReport17;
					list16 = new List<CharacterBattleReport>(characterReports.Count);
					if (TraceRt.On)
					{
						list13 = list16;
						battleReport16 = battleReport18;
						battleReport15 = battleReport17;
						num = 21;
						continue;
					}
					goto IL_0448;
				case 6:
					list7.Add(characterBattleReport12);
					num7 += 1;
					goto IL_0230;
				case 14:
					list12 = list10;
					characterBattleReport17 = characterBattleReport13;
					characterBattleReport18 = characterBattleReport14;
					num15 = TraceRt.WI((num13), (465810216));
					goto IL_0511;
				case 2:
					list11 = list4;
					characterBattleReport15 = characterBattleReport6;
					characterBattleReport16 = characterBattleReport7;
					num14 = TraceRt.WI((num4), (58534985));
					goto IL_04c5;
				case 1:
					battleReport12 = battleReport9;
					battleReport13 = battleReport10;
					num16 = TraceRt.WI((num11), (416627581));
					goto IL_03e2;
				case 17:
					list3 = list5;
					characterBattleReport5 = characterBattleReport11;
					characterBattleReport8 = characterBattleReport10;
					num5 = TraceRt.WI((num6), (309529114));
					goto IL_04eb;
				case 10:
					list18 = list17;
					characterBattleReport21 = characterBattleReport19;
					characterBattleReport22 = characterBattleReport20;
					num18 = TraceRt.WI((num17), (72987439));
					goto IL_0479;
				case 0:
					list9 = list15;
					obj3 = null;
					goto IL_0531;
				case 22:
					list18 = list15;
					characterBattleReport21 = new CharacterBattleReport();
					characterBattleReport22 = characterBattleReport21;
					num18 = (int)characterBattleReport9.ipID;
					if (TraceRt.On)
					{
						num17 = num18;
						characterBattleReport20 = characterBattleReport22;
						characterBattleReport19 = characterBattleReport21;
						list17 = list18;
						num = 10;
						continue;
					}
					goto IL_0479;
				case 3:
					list = list17;
					characterBattleReport = characterBattleReport19;
					characterBattleReport20.ipID = (cfg.ip_character.IPCharacterEnum)num17;
					characterBattleReport3 = characterBattleReport;
					num2 = characterBattleReport9.teamIdx;
					if (TraceRt.On)
					{
						num3 = num2;
						characterBattleReport4 = characterBattleReport3;
						characterBattleReport2 = characterBattleReport;
						list2 = list;
						num = 8;
						continue;
					}
					goto IL_049f;
				case 4:
				{
					characterBattleReport9 = characterReports[num7];
					List<CharacterBattleReport> list14 = battleReport.characterReports;
					if (characterBattleReport9 != null)
					{
						list15 = list14;
						num = 22;
					}
					else
					{
						list15 = list14;
						num = 0;
					}
					continue;
				}
				case 11:
				{
					BattleReport battleReport14 = battleReport15;
					battleReport16.characterReports = list13;
					battleReport = battleReport14;
					num7 = 0;
					goto IL_0230;
				}
				case 20:
					battleReport12 = new BattleReport();
					battleReport13 = battleReport12;
					num16 = day;
					if (TraceRt.On)
					{
						num11 = num16;
						battleReport10 = battleReport13;
						battleReport9 = battleReport12;
						num = 1;
						continue;
					}
					goto IL_03e2;
				case 15:
					list11 = list2;
					characterBattleReport15 = characterBattleReport2;
					characterBattleReport4.teamIdx = num3;
					characterBattleReport16 = characterBattleReport15;
					num14 = characterBattleReport9.vType;
					if (TraceRt.On)
					{
						num4 = num14;
						characterBattleReport7 = characterBattleReport16;
						characterBattleReport6 = characterBattleReport15;
						list4 = list11;
						num = 2;
						continue;
					}
					goto IL_04c5;
				case 13:
					list9 = list10;
					obj3 = characterBattleReport13;
					characterBattleReport14.bOnStage = (byte)num13 != 0;
					goto IL_0531;
				case 9:
					list6 = list8;
					obj = obj2;
					if (TraceRt.On)
					{
						characterBattleReport12 = (CharacterBattleReport)obj;
						list7 = list6;
						num = 7;
						continue;
					}
					goto IL_054f;
				case 16:
					battleReport2 = battleReport3;
					battleReport4.dungeonID = num8;
					battleReport5 = battleReport2;
					num9 = (int)DungeonBattleID;
					if (TraceRt.On)
					{
						num10 = num9;
						battleReport6 = battleReport5;
						battleReport7 = battleReport2;
						num = 19;
						continue;
					}
					goto IL_0426;
				case 7:
					list6 = list7;
					obj = characterBattleReport12;
					TraceRt.WS((160658159));
					goto IL_054f;
				case 24:
					list3 = list4;
					characterBattleReport5 = characterBattleReport6;
					characterBattleReport7.vType = num4;
					characterBattleReport8 = characterBattleReport5;
					num5 = characterBattleReport9.style;
					if (TraceRt.On)
					{
						num6 = num5;
						characterBattleReport10 = characterBattleReport8;
						characterBattleReport11 = characterBattleReport5;
						list5 = list3;
						num = 17;
						continue;
					}
					goto IL_04eb;
				case 8:
					{
						list = list2;
						characterBattleReport = characterBattleReport2;
						characterBattleReport3 = characterBattleReport4;
						num2 = TraceRt.WI((num3), (ExprUtility.Add((265954988), (174862055))));
						goto IL_049f;
					}
					IL_0404:
					num8 = num12;
					battleReport4 = battleReport11;
					battleReport3 = battleReport8;
					num = 16;
					continue;
					IL_054f:
					characterBattleReport12 = (CharacterBattleReport)obj;
					list7 = list6;
					num = 6;
					continue;
					IL_0511:
					num13 = num15;
					characterBattleReport14 = characterBattleReport18;
					characterBattleReport13 = characterBattleReport17;
					list10 = list12;
					num = 13;
					continue;
					IL_0448:
					list13 = list16;
					battleReport16 = battleReport18;
					battleReport15 = battleReport17;
					num = 11;
					continue;
					IL_049f:
					num3 = num2;
					characterBattleReport4 = characterBattleReport3;
					characterBattleReport2 = characterBattleReport;
					list2 = list;
					num = 15;
					continue;
					IL_0531:
					obj2 = obj3;
					list8 = list9;
					num = 9;
					continue;
					IL_0479:
					num17 = num18;
					characterBattleReport20 = characterBattleReport22;
					characterBattleReport19 = characterBattleReport21;
					list17 = list18;
					num = 3;
					continue;
					IL_04eb:
					num6 = num5;
					characterBattleReport10 = characterBattleReport8;
					characterBattleReport11 = characterBattleReport5;
					list5 = list3;
					num = 12;
					continue;
					IL_03e2:
					num11 = num16;
					battleReport10 = battleReport13;
					battleReport9 = battleReport12;
					num = 18;
					continue;
					IL_04c5:
					num4 = num14;
					characterBattleReport7 = characterBattleReport16;
					characterBattleReport6 = characterBattleReport15;
					list4 = list11;
					num = 24;
					continue;
					IL_0230:
					num = 25;
					continue;
					IL_0426:
					num10 = num9;
					battleReport6 = battleReport5;
					battleReport7 = battleReport2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((513834991));
			goto IL_0314;
		}
	}
}
