namespace VGame.Battle.Model
{
	public class TeamExtraBuildData_NetData
	{
		[fsSerializeAs("data")]
		public List<CharacterExtraBuildData_NetData> data = new List<CharacterExtraBuildData_NetData>();

		[fsSerializeAs("fans")]
		public int fans;

		[fsSerializeAs("teamName")]
		public string teamName = "";

		[fsSerializeAs("teamIcon")]
		public string teamIcon;

		[fsSerializeAs("rankNameTextID")]
		public int rankNameTextID;

		[fsSerializeAs("rankLevel")]
		public int rankLevel;

		[fsSerializeAs("score")]
		public int score;

		[fsSerializeAs("CellsData")]
		public List<CellBuff_NetData> CellsData = new List<CellBuff_NetData>();

		[fsSerializeAs("ExtraFeatures")]
		public List<int> ExtraFeatures = new List<int>();

		public void GetData(TeamExtraBuildData _data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0092;
			IL_0092:
			num = 9;
			goto IL_000c;
			IL_000c:
			TeamExtraBuildData_NetData teamExtraBuildData_NetData = default;
			int num2 = default;
			List<CellBuff_NetData> list = default;
			TeamExtraBuildData_NetData teamExtraBuildData_NetData9 = default;
			object obj4 = default;
			TeamExtraBuildData_NetData teamExtraBuildData_NetData7 = default;
			int num6 = default;
			object obj = default;
			TeamExtraBuildData_NetData teamExtraBuildData_NetData2 = default;
			TeamExtraBuildData_NetData teamExtraBuildData_NetData6 = default;
			int num5 = default;
			TeamExtraBuildData_NetData teamExtraBuildData_NetData4 = default;
			int num3 = default;
			List<CellBuff_NetData> list3 = default;
			CellBuff_NetData cellBuff_NetData2 = default;
			List<int> list11 = default;
			List<int> list5 = default;
			List<int> list4 = default;
			List<CharacterExtraBuildData_NetData> list7 = default;
			CharacterExtraBuildData_NetData characterExtraBuildData_NetData2 = default;
			while (true)
			{
				List<CellBuff_NetData> list12;
				TeamExtraBuildData_NetData teamExtraBuildData_NetData8;
				object obj3;
				TeamExtraBuildData_NetData teamExtraBuildData_NetData3;
				object obj2;
				TeamExtraBuildData_NetData teamExtraBuildData_NetData5;
				int num4;
				TeamExtraBuildData_NetData teamExtraBuildData_NetData12;
				int num9;
				TeamExtraBuildData_NetData teamExtraBuildData_NetData11;
				int num8;
				TeamExtraBuildData_NetData teamExtraBuildData_NetData10;
				int num7;
				switch (num)
				{
				case 0:
					teamExtraBuildData_NetData.score = num2;
					list12 = CellsData;
					if (TraceRt.On)
					{
						list = list12;
						num = 6;
						continue;
					}
					goto IL_02f4;
				case 8:
					teamExtraBuildData_NetData8 = teamExtraBuildData_NetData9;
					obj3 = obj4;
					TraceRt.WO((obj3), (965736491 ^ 0x394BDD63));
					goto IL_0256;
				case 7:
					teamExtraBuildData_NetData7.fans = num6;
					teamExtraBuildData_NetData8 = this;
					obj3 = _data.teamName;
					if (TraceRt.On)
					{
						obj4 = obj3;
						teamExtraBuildData_NetData9 = teamExtraBuildData_NetData8;
						num = 8;
						continue;
					}
					goto IL_0256;
				case 15:
					teamExtraBuildData_NetData9.teamName = (string)obj4;
					teamExtraBuildData_NetData3 = this;
					obj2 = _data.teamIcon;
					if (TraceRt.On)
					{
						obj = obj2;
						teamExtraBuildData_NetData2 = teamExtraBuildData_NetData3;
						num = 14;
						continue;
					}
					goto IL_0276;
				case 5:
					teamExtraBuildData_NetData5 = teamExtraBuildData_NetData6;
					num4 = TraceRt.WI((num5), (87007436));
					goto IL_02b6;
				case 9:
					teamExtraBuildData_NetData12 = this;
					num9 = _data.fans;
					if (TraceRt.On)
					{
						num6 = num9;
						teamExtraBuildData_NetData7 = teamExtraBuildData_NetData12;
						num = 11;
						continue;
					}
					goto IL_0236;
				case 13:
					teamExtraBuildData_NetData11 = teamExtraBuildData_NetData;
					num8 = TraceRt.WI((num2), (ExprUtility.Multiply((-606243543), (1888621079))));
					goto IL_02d6;
				case 10:
					teamExtraBuildData_NetData10 = teamExtraBuildData_NetData4;
					num7 = TraceRt.WI((num3), (399350659));
					goto IL_0296;
				case 11:
					teamExtraBuildData_NetData12 = teamExtraBuildData_NetData7;
					num9 = TraceRt.WI((num6), (301007163));
					goto IL_0236;
				case 3:
					teamExtraBuildData_NetData6.rankLevel = num5;
					teamExtraBuildData_NetData11 = this;
					num8 = _data.score;
					if (TraceRt.On)
					{
						num2 = num8;
						teamExtraBuildData_NetData = teamExtraBuildData_NetData11;
						num = 13;
						continue;
					}
					goto IL_02d6;
				case 2:
					teamExtraBuildData_NetData2.teamIcon = (string)obj;
					teamExtraBuildData_NetData10 = this;
					num7 = _data.rankNameTextID;
					if (TraceRt.On)
					{
						num3 = num7;
						teamExtraBuildData_NetData4 = teamExtraBuildData_NetData10;
						num = 10;
						continue;
					}
					goto IL_0296;
				case 6:
					list12 = list;
					TraceRt.WS((367604490));
					goto IL_02f4;
				case 1:
					teamExtraBuildData_NetData4.rankNameTextID = num3;
					teamExtraBuildData_NetData5 = this;
					num4 = (int)_data.rankLevel;
					if (TraceRt.On)
					{
						num5 = num4;
						teamExtraBuildData_NetData6 = teamExtraBuildData_NetData5;
						num = 5;
						continue;
					}
					goto IL_02b6;
				case 14:
					teamExtraBuildData_NetData3 = teamExtraBuildData_NetData2;
					obj2 = obj;
					TraceRt.WO((obj2), (413400615));
					goto IL_0276;
				case 12:
					{
						list.Clear();
						Dictionary<Vector2_Int, CellBuff>.ValueCollection.Enumerator enumerator = _data.CellsData.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_033e:
								num = 0;
								while (true)
								{
									List<CellBuff_NetData> list2;
									CellBuff_NetData cellBuff_NetData;
									switch (num)
									{
									case 3:
										list2 = list3;
										cellBuff_NetData = cellBuff_NetData2;
										TraceRt.WS((69626839));
										break;
									default:
									{
										CellBuff current = enumerator.Current;
										list2 = CellsData;
										cellBuff_NetData = new CellBuff_NetData(current);
										if (TraceRt.On)
										{
											cellBuff_NetData2 = cellBuff_NetData;
											list3 = list2;
											num = 3;
											continue;
										}
										break;
									}
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0323;
										}
										num = 2;
										continue;
									case 1:
										goto IL_0384;
									}
									cellBuff_NetData2 = cellBuff_NetData;
									list3 = list2;
									num = 1;
									continue;
									IL_0384:
									list3.Add(cellBuff_NetData2);
									goto IL_033e;
									continue;
									end_IL_0323:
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
						num = 0;
						while (true)
						{
							List<int> list8;
							List<int> list9;
							List<int> list10;
							switch (num)
							{
							case 3:
								list11.Clear();
								list8 = ExtraFeatures;
								list9 = _data.ExtraFeatures;
								if (TraceRt.On)
								{
									list5 = list9;
									list4 = list8;
									num = 1;
									break;
								}
								goto IL_04af;
							default:
								list10 = ExtraFeatures;
								if (TraceRt.On)
								{
									list11 = list10;
									num = 2;
									break;
								}
								goto IL_0491;
							case 2:
								list10 = list11;
								TraceRt.WS((ExprUtility.Multiply((-11862119), (401207511))));
								goto IL_0491;
							case 1:
								list8 = list4;
								list9 = list5;
								TraceRt.WS((155953749));
								goto IL_04af;
							case 4:
								{
									list4.AddRange(list5);
									Dictionary<int, CharacterExtraBuildData>.Enumerator enumerator2 = _data.data.GetEnumerator();
									try
									{
										while (true)
										{
											num = 0;
											while (true)
											{
												List<CharacterExtraBuildData_NetData> list6;
												CharacterExtraBuildData_NetData characterExtraBuildData_NetData;
												switch (num)
												{
												case 3:
													goto end_IL_04dd;
												case 2:
													list6 = list7;
													characterExtraBuildData_NetData = characterExtraBuildData_NetData2;
													TraceRt.WS((532090777));
													break;
												default:
												{
													CharacterExtraBuildData_NetData characterExtraBuildData_NetData3 = new CharacterExtraBuildData_NetData(enumerator2.Current.Value);
													list6 = data;
													characterExtraBuildData_NetData = characterExtraBuildData_NetData3;
													if (TraceRt.On)
													{
														characterExtraBuildData_NetData2 = characterExtraBuildData_NetData;
														list7 = list6;
														num = 2;
														continue;
													}
													break;
												}
												case 0:
													if (enumerator2.MoveNext())
													{
														num = 1;
														continue;
													}
													return;
												}
												characterExtraBuildData_NetData2 = characterExtraBuildData_NetData;
												list7 = list6;
												num = 3;
												continue;
												end_IL_04dd:
												break;
											}
											list7.Add(characterExtraBuildData_NetData2);
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								IL_04af:
								list5 = list9;
								list4 = list8;
								num = 4;
								break;
								IL_0491:
								list11 = list10;
								num = 3;
								break;
							}
						}
					}
					IL_0276:
					obj = obj2;
					teamExtraBuildData_NetData2 = teamExtraBuildData_NetData3;
					num = 2;
					continue;
					IL_02f4:
					list = list12;
					num = 12;
					continue;
					IL_0296:
					num3 = num7;
					teamExtraBuildData_NetData4 = teamExtraBuildData_NetData10;
					num = 1;
					continue;
					IL_02d6:
					num2 = num8;
					teamExtraBuildData_NetData = teamExtraBuildData_NetData11;
					num = 0;
					continue;
					IL_0256:
					obj4 = obj3;
					teamExtraBuildData_NetData9 = teamExtraBuildData_NetData8;
					num = 15;
					continue;
					IL_0236:
					num6 = num9;
					teamExtraBuildData_NetData7 = teamExtraBuildData_NetData12;
					num = 7;
					continue;
					IL_02b6:
					num5 = num4;
					teamExtraBuildData_NetData6 = teamExtraBuildData_NetData5;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1430408765), (1709880767))));
			goto IL_0092;
		}
	}
}
