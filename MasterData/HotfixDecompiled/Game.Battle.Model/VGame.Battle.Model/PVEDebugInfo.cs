namespace VGame.Battle.Model
{
	public class PVEDebugInfo
	{
		public ePVEMode debugPVEMode;

		public int debugCharacterID;

		public int debugCharacterStyle;

		public List<int> debugCharacterSkills = new List<int>();

		public int debugCharacterFans;

		public Dictionary<int, int> debugCharacterAttrs = new Dictionary<int, int>();

		public int debugBattleID;

		public bool bUseFixedRSF;

		public List<int> debugRSF = new List<int>();

		public string debugPlayerTeamName = "";

		public string debugEnemyTeamName = "";

		public string recordFileName = "";

		public bool bAutoReplayOperations;

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 20;
				goto IL_000b;
			}
			goto IL_03a8;
			IL_03a8:
			num = 13;
			goto IL_000b;
			IL_000b:
			PVEDebugInfo pVEDebugInfo11 = default;
			int num11 = default;
			PVEDebugInfo pVEDebugInfo17 = default;
			object obj6 = default;
			object obj2 = default;
			PVEDebugInfo pVEDebugInfo12 = default;
			List<int> list = default;
			PVEDebugInfo pVEDebugInfo8 = default;
			int num9 = default;
			int num4 = default;
			PVEDebugInfo pVEDebugInfo3 = default;
			object obj = default;
			PVEDebugInfo pVEDebugInfo9 = default;
			List<int> list3 = default;
			int num12 = default;
			PVEDebugInfo pVEDebugInfo14 = default;
			PVEDebugInfo pVEDebugInfo = default;
			int num2 = default;
			PVEDebugInfo pVEDebugInfo5 = default;
			int num6 = default;
			PVEDebugInfo pVEDebugInfo7 = default;
			int num8 = default;
			Dictionary<int, int> dictionary2 = default;
			while (true)
			{
				PVEDebugInfo pVEDebugInfo10;
				int num10;
				PVEDebugInfo pVEDebugInfo13;
				object obj3;
				List<int> list4;
				PVEDebugInfo pVEDebugInfo2;
				int num3;
				PVEDebugInfo pVEDebugInfo19;
				int num14;
				PVEDebugInfo pVEDebugInfo15;
				object obj4;
				PVEDebugInfo pVEDebugInfo18;
				int num13;
				PVEDebugInfo pVEDebugInfo20;
				int num15;
				List<int> list2;
				PVEDebugInfo pVEDebugInfo16;
				object obj5;
				PVEDebugInfo pVEDebugInfo6;
				int num7;
				PVEDebugInfo pVEDebugInfo4;
				int num5;
				Dictionary<int, int> dictionary;
				switch (num)
				{
				case 22:
					pVEDebugInfo10 = pVEDebugInfo11;
					num10 = TraceRt.WI((num11), (185521467));
					goto IL_050a;
				case 1:
					pVEDebugInfo17.debugPlayerTeamName = (string)obj6;
					pVEDebugInfo13 = this;
					obj3 = "";
					if (TraceRt.On)
					{
						obj2 = obj3;
						pVEDebugInfo12 = pVEDebugInfo13;
						num = 12;
						continue;
					}
					goto IL_04ce;
				case 17:
					pVEDebugInfo11.bAutoReplayOperations = (byte)num11 != 0;
					list4 = debugRSF;
					if (TraceRt.On)
					{
						list = list4;
						num = 19;
						continue;
					}
					goto IL_0526;
				case 19:
					list4 = list;
					TraceRt.WS((535516312));
					goto IL_0526;
				case 27:
					pVEDebugInfo8.debugPVEMode = (ePVEMode)num9;
					pVEDebugInfo2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						pVEDebugInfo3 = pVEDebugInfo2;
						num = 26;
						continue;
					}
					goto IL_03e7;
				case 26:
					pVEDebugInfo2 = pVEDebugInfo3;
					num3 = TraceRt.WI((num4), (276397468));
					goto IL_03e7;
				case 13:
					pVEDebugInfo19 = this;
					num14 = 0;
					if (TraceRt.On)
					{
						num9 = num14;
						pVEDebugInfo8 = pVEDebugInfo19;
						num = 8;
						continue;
					}
					goto IL_03cc;
				case 15:
					pVEDebugInfo12.debugEnemyTeamName = (string)obj2;
					pVEDebugInfo15 = this;
					obj4 = "";
					if (TraceRt.On)
					{
						obj = obj4;
						pVEDebugInfo9 = pVEDebugInfo15;
						num = 3;
						continue;
					}
					goto IL_04ec;
				case 14:
					list3.Clear();
					pVEDebugInfo18 = this;
					num13 = 0;
					if (TraceRt.On)
					{
						num12 = num13;
						pVEDebugInfo14 = pVEDebugInfo18;
						num = 4;
						continue;
					}
					goto IL_043c;
				case 11:
					pVEDebugInfo20 = pVEDebugInfo;
					num15 = TraceRt.WI((num2), (419252773));
					goto IL_0404;
				case 12:
					pVEDebugInfo13 = pVEDebugInfo12;
					obj3 = obj2;
					TraceRt.WO((obj3), (428461002));
					goto IL_04ce;
				case 6:
					pVEDebugInfo3.debugCharacterID = num4;
					pVEDebugInfo20 = this;
					num15 = 0;
					if (TraceRt.On)
					{
						num2 = num15;
						pVEDebugInfo = pVEDebugInfo20;
						num = 11;
						continue;
					}
					goto IL_0404;
				case 10:
					list2 = list3;
					TraceRt.WS((338800623));
					goto IL_0420;
				case 8:
					pVEDebugInfo19 = pVEDebugInfo8;
					num14 = TraceRt.WI((num9), (382605593));
					goto IL_03cc;
				case 4:
					pVEDebugInfo18 = pVEDebugInfo14;
					num13 = TraceRt.WI((num12), (ExprUtility.Add((-300773336), (302937479))));
					goto IL_043c;
				case 7:
					pVEDebugInfo5.bUseFixedRSF = (byte)num6 != 0;
					pVEDebugInfo16 = this;
					obj5 = "";
					if (TraceRt.On)
					{
						obj6 = obj5;
						pVEDebugInfo17 = pVEDebugInfo16;
						num = 2;
						continue;
					}
					goto IL_04b0;
				case 18:
					pVEDebugInfo6 = pVEDebugInfo7;
					num7 = TraceRt.WI((num8), (532360082));
					goto IL_0474;
				case 2:
					pVEDebugInfo16 = pVEDebugInfo17;
					obj5 = obj6;
					TraceRt.WO((obj5), (131984464));
					goto IL_04b0;
				case 3:
					pVEDebugInfo15 = pVEDebugInfo9;
					obj4 = obj;
					TraceRt.WO((obj4), (417049124));
					goto IL_04ec;
				case 0:
					pVEDebugInfo7.debugBattleID = num8;
					pVEDebugInfo4 = this;
					num5 = 0;
					if (TraceRt.On)
					{
						num6 = num5;
						pVEDebugInfo5 = pVEDebugInfo4;
						num = 9;
						continue;
					}
					goto IL_0492;
				case 21:
					pVEDebugInfo14.debugCharacterFans = num12;
					dictionary = debugCharacterAttrs;
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						num = 25;
						continue;
					}
					goto IL_0458;
				case 24:
					pVEDebugInfo9.recordFileName = (string)obj;
					pVEDebugInfo10 = this;
					num10 = 0;
					if (TraceRt.On)
					{
						num11 = num10;
						pVEDebugInfo11 = pVEDebugInfo10;
						num = 22;
						continue;
					}
					goto IL_050a;
				case 16:
					dictionary2.Clear();
					pVEDebugInfo6 = this;
					num7 = 0;
					if (TraceRt.On)
					{
						num8 = num7;
						pVEDebugInfo7 = pVEDebugInfo6;
						num = 18;
						continue;
					}
					goto IL_0474;
				case 25:
					dictionary = dictionary2;
					TraceRt.WS((88507028));
					goto IL_0458;
				case 9:
					pVEDebugInfo4 = pVEDebugInfo5;
					num5 = TraceRt.WI((num6), (237397871));
					goto IL_0492;
				case 23:
					pVEDebugInfo.debugCharacterStyle = num2;
					list2 = debugCharacterSkills;
					if (TraceRt.On)
					{
						list3 = list2;
						num = 10;
						continue;
					}
					goto IL_0420;
				case 5:
					{
						list.Clear();
						return;
					}
					IL_04ce:
					obj2 = obj3;
					pVEDebugInfo12 = pVEDebugInfo13;
					num = 15;
					continue;
					IL_03e7:
					num4 = num3;
					pVEDebugInfo3 = pVEDebugInfo2;
					num = 6;
					continue;
					IL_0458:
					dictionary2 = dictionary;
					num = 16;
					continue;
					IL_0492:
					num6 = num5;
					pVEDebugInfo5 = pVEDebugInfo4;
					num = 7;
					continue;
					IL_0474:
					num8 = num7;
					pVEDebugInfo7 = pVEDebugInfo6;
					num = 0;
					continue;
					IL_04b0:
					obj6 = obj5;
					pVEDebugInfo17 = pVEDebugInfo16;
					num = 1;
					continue;
					IL_0420:
					list3 = list2;
					num = 14;
					continue;
					IL_0404:
					num2 = num15;
					pVEDebugInfo = pVEDebugInfo20;
					num = 23;
					continue;
					IL_0526:
					list = list4;
					num = 5;
					continue;
					IL_043c:
					num12 = num13;
					pVEDebugInfo14 = pVEDebugInfo18;
					num = 21;
					continue;
					IL_04ec:
					obj = obj4;
					pVEDebugInfo9 = pVEDebugInfo15;
					num = 24;
					continue;
					IL_050a:
					num11 = num10;
					pVEDebugInfo11 = pVEDebugInfo10;
					num = 17;
					continue;
					IL_03cc:
					num9 = num14;
					pVEDebugInfo8 = pVEDebugInfo19;
					num = 27;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1802701151), (1961257991))));
			goto IL_03a8;
		}

		public void GetData(PVEDebugInfo info)
		{
			int num;
			if (TraceRt.On)
			{
				num = 22;
				goto IL_000b;
			}
			goto IL_0384;
			IL_0384:
			num = 15;
			goto IL_000b;
			IL_000b:
			Dictionary<int, int> dictionary2 = default;
			List<int> list6 = default;
			PVEDebugInfo pVEDebugInfo20 = default;
			int num15 = default;
			PVEDebugInfo pVEDebugInfo15 = default;
			int num10 = default;
			int num8 = default;
			PVEDebugInfo pVEDebugInfo13 = default;
			List<int> list9 = default;
			List<int> list8 = default;
			PVEDebugInfo pVEDebugInfo6 = default;
			object obj4 = default;
			int num5 = default;
			PVEDebugInfo pVEDebugInfo8 = default;
			PVEDebugInfo pVEDebugInfo4 = default;
			object obj2 = default;
			object obj3 = default;
			PVEDebugInfo pVEDebugInfo5 = default;
			PVEDebugInfo pVEDebugInfo18 = default;
			int num13 = default;
			List<int> list = default;
			List<int> list2 = default;
			List<int> list3 = default;
			PVEDebugInfo pVEDebugInfo10 = default;
			int num7 = default;
			PVEDebugInfo pVEDebugInfo2 = default;
			int num3 = default;
			while (true)
			{
				Dictionary<int, int> dictionary;
				List<int> list7;
				PVEDebugInfo pVEDebugInfo19;
				int num14;
				PVEDebugInfo pVEDebugInfo16;
				int num11;
				List<int> list10;
				List<int> list11;
				PVEDebugInfo pVEDebugInfo7;
				int num4;
				PVEDebugInfo pVEDebugInfo12;
				object obj6;
				PVEDebugInfo pVEDebugInfo11;
				object obj5;
				List<int> list4;
				List<int> list5;
				List<int> list12;
				PVEDebugInfo pVEDebugInfo17;
				int num12;
				PVEDebugInfo pVEDebugInfo9;
				int num6;
				PVEDebugInfo pVEDebugInfo14;
				int num9;
				PVEDebugInfo pVEDebugInfo;
				int num2;
				PVEDebugInfo pVEDebugInfo3;
				object obj;
				switch (num)
				{
				case 21:
					dictionary = dictionary2;
					TraceRt.WS((532751375));
					goto IL_0519;
				case 17:
					list7 = list6;
					TraceRt.WS((23663794));
					goto IL_04c3;
				case 11:
					pVEDebugInfo19 = pVEDebugInfo20;
					num14 = TraceRt.WI((num15), (ExprUtility.Add((-687283476), (1130495207))));
					goto IL_0553;
				case 18:
					pVEDebugInfo15.debugCharacterID = num10;
					pVEDebugInfo16 = this;
					num11 = info.debugCharacterStyle;
					if (TraceRt.On)
					{
						num8 = num11;
						pVEDebugInfo13 = pVEDebugInfo16;
						num = 0;
						continue;
					}
					goto IL_04a7;
				case 7:
					list6.Clear();
					list10 = debugCharacterSkills;
					list11 = info.debugCharacterSkills;
					if (TraceRt.On)
					{
						list9 = list11;
						list8 = list10;
						num = 26;
						continue;
					}
					goto IL_04df;
				case 14:
					pVEDebugInfo6.recordFileName = (string)obj4;
					pVEDebugInfo7 = this;
					num4 = (info.bAutoReplayOperations ? 1 : 0);
					if (TraceRt.On)
					{
						num5 = num4;
						pVEDebugInfo8 = pVEDebugInfo7;
						num = 30;
						continue;
					}
					goto IL_05cb;
				case 9:
					pVEDebugInfo4.debugEnemyTeamName = (string)obj2;
					pVEDebugInfo12 = this;
					obj6 = info.recordFileName;
					if (TraceRt.On)
					{
						obj4 = obj6;
						pVEDebugInfo6 = pVEDebugInfo12;
						num = 29;
						continue;
					}
					goto IL_05ad;
				case 4:
					pVEDebugInfo20.bUseFixedRSF = (byte)num15 != 0;
					pVEDebugInfo11 = this;
					obj5 = info.debugPlayerTeamName;
					if (TraceRt.On)
					{
						obj3 = obj5;
						pVEDebugInfo5 = pVEDebugInfo11;
						num = 5;
						continue;
					}
					goto IL_0571;
				case 0:
					pVEDebugInfo16 = pVEDebugInfo13;
					num11 = TraceRt.WI((num8), (380393011));
					goto IL_04a7;
				case 27:
					pVEDebugInfo18.debugBattleID = num13;
					pVEDebugInfo19 = this;
					num14 = (info.bUseFixedRSF ? 1 : 0);
					if (TraceRt.On)
					{
						num15 = num14;
						pVEDebugInfo20 = pVEDebugInfo19;
						num = 11;
						continue;
					}
					goto IL_0553;
				case 31:
					list4 = list;
					list5 = list2;
					TraceRt.WS((327312202));
					goto IL_0603;
				case 3:
					pVEDebugInfo8.bAutoReplayOperations = (byte)num5 != 0;
					list12 = debugRSF;
					if (TraceRt.On)
					{
						list3 = list12;
						num = 2;
						continue;
					}
					goto IL_05e7;
				case 25:
					dictionary2.Clear();
					((ICollection<KeyValuePair<int, int>>)(debugCharacterAttrs)).AddRange((IEnumerable<KeyValuePair<int, int>>)(info.debugCharacterAttrs));
					pVEDebugInfo17 = this;
					num12 = info.debugBattleID;
					if (TraceRt.On)
					{
						num13 = num12;
						pVEDebugInfo18 = pVEDebugInfo17;
						num = 1;
						continue;
					}
					goto IL_0535;
				case 1:
					pVEDebugInfo17 = pVEDebugInfo18;
					num12 = TraceRt.WI((num13), (72033174));
					goto IL_0535;
				case 13:
					pVEDebugInfo9 = pVEDebugInfo10;
					num6 = TraceRt.WI((num7), (92640592));
					goto IL_04fd;
				case 20:
					pVEDebugInfo14 = pVEDebugInfo15;
					num9 = TraceRt.WI((num10), (ExprUtility.Multiply((-171495379), (-2065219422))));
					goto IL_048a;
				case 28:
					pVEDebugInfo2.debugPVEMode = (ePVEMode)num3;
					pVEDebugInfo14 = this;
					num9 = info.debugCharacterID;
					if (TraceRt.On)
					{
						num10 = num9;
						pVEDebugInfo15 = pVEDebugInfo14;
						num = 20;
						continue;
					}
					goto IL_048a;
				case 30:
					pVEDebugInfo7 = pVEDebugInfo8;
					num4 = TraceRt.WI((num5), (366642335));
					goto IL_05cb;
				case 26:
					list10 = list8;
					list11 = list9;
					TraceRt.WS((0x68F95693 ^ 2102916035));
					goto IL_04df;
				case 19:
					pVEDebugInfo13.debugCharacterStyle = num8;
					list7 = debugCharacterSkills;
					if (TraceRt.On)
					{
						list6 = list7;
						num = 17;
						continue;
					}
					goto IL_04c3;
				case 2:
					list12 = list3;
					TraceRt.WS((260098972));
					goto IL_05e7;
				case 29:
					pVEDebugInfo12 = pVEDebugInfo6;
					obj6 = obj4;
					TraceRt.WO((obj6), (402698072));
					goto IL_05ad;
				case 15:
					pVEDebugInfo = this;
					num2 = (int)info.debugPVEMode;
					if (TraceRt.On)
					{
						num3 = num2;
						pVEDebugInfo2 = pVEDebugInfo;
						num = 6;
						continue;
					}
					goto IL_046f;
				case 5:
					pVEDebugInfo11 = pVEDebugInfo5;
					obj5 = obj3;
					TraceRt.WO((obj5), (35998524));
					goto IL_0571;
				case 16:
					pVEDebugInfo10.debugCharacterFans = num7;
					dictionary = debugCharacterAttrs;
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						num = 21;
						continue;
					}
					goto IL_0519;
				case 12:
					list8.AddRange(list9);
					pVEDebugInfo9 = this;
					num6 = info.debugCharacterFans;
					if (TraceRt.On)
					{
						num7 = num6;
						pVEDebugInfo10 = pVEDebugInfo9;
						num = 13;
						continue;
					}
					goto IL_04fd;
				case 24:
					list3.Clear();
					list4 = debugRSF;
					list5 = info.debugRSF;
					if (TraceRt.On)
					{
						list2 = list5;
						list = list4;
						num = 31;
						continue;
					}
					goto IL_0603;
				case 8:
					pVEDebugInfo5.debugPlayerTeamName = (string)obj3;
					pVEDebugInfo3 = this;
					obj = info.debugEnemyTeamName;
					if (TraceRt.On)
					{
						obj2 = obj;
						pVEDebugInfo4 = pVEDebugInfo3;
						num = 10;
						continue;
					}
					goto IL_058f;
				case 10:
					pVEDebugInfo3 = pVEDebugInfo4;
					obj = obj2;
					TraceRt.WO((obj), (ExprUtility.Xor((1346361281), (1464601391))));
					goto IL_058f;
				case 6:
					pVEDebugInfo = pVEDebugInfo2;
					num2 = TraceRt.WI((num3), (259767831));
					goto IL_046f;
				case 23:
					{
						list.AddRange(list2);
						return;
					}
					IL_058f:
					obj2 = obj;
					pVEDebugInfo4 = pVEDebugInfo3;
					num = 9;
					continue;
					IL_04c3:
					list6 = list7;
					num = 7;
					continue;
					IL_05cb:
					num5 = num4;
					pVEDebugInfo8 = pVEDebugInfo7;
					num = 3;
					continue;
					IL_046f:
					num3 = num2;
					pVEDebugInfo2 = pVEDebugInfo;
					num = 28;
					continue;
					IL_04df:
					list9 = list11;
					list8 = list10;
					num = 12;
					continue;
					IL_048a:
					num10 = num9;
					pVEDebugInfo15 = pVEDebugInfo14;
					num = 18;
					continue;
					IL_04fd:
					num7 = num6;
					pVEDebugInfo10 = pVEDebugInfo9;
					num = 16;
					continue;
					IL_0519:
					dictionary2 = dictionary;
					num = 25;
					continue;
					IL_0535:
					num13 = num12;
					pVEDebugInfo18 = pVEDebugInfo17;
					num = 27;
					continue;
					IL_04a7:
					num8 = num11;
					pVEDebugInfo13 = pVEDebugInfo16;
					num = 19;
					continue;
					IL_05e7:
					list3 = list12;
					num = 24;
					continue;
					IL_0603:
					list2 = list5;
					list = list4;
					num = 23;
					continue;
					IL_0553:
					num15 = num14;
					pVEDebugInfo20 = pVEDebugInfo19;
					num = 4;
					continue;
					IL_0571:
					obj3 = obj5;
					pVEDebugInfo5 = pVEDebugInfo11;
					num = 8;
					continue;
					IL_05ad:
					obj4 = obj6;
					pVEDebugInfo6 = pVEDebugInfo12;
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E0((24132557));
			goto IL_0384;
		}
	}
}
