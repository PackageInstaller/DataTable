namespace VGame.Battle.Model
{
	public class TeamStatisticData
	{
		public List<TeamRoundData> RoundData = new List<TeamRoundData>();

		public Dictionary<int, CharacterStatisticData> CharacterData = new Dictionary<int, CharacterStatisticData>();

		public bool bWinner;

		public FP ResetHp;

		public FP MaxHp;

		public FP HpSufferre;

		public TeamStatisticData Clone()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0025;
			IL_0025:
			num = 3;
			goto IL_000c;
			IL_000c:
			TeamStatisticData teamStatisticData = default;
			List<TeamRoundData> list = default;
			TeamStatisticData teamStatisticData2 = default;
			List<TeamRoundData> list3 = default;
			TeamRoundData teamRoundData2 = default;
			TeamStatisticData teamStatisticData3 = default;
			Dictionary<int, CharacterStatisticData> dictionary = default;
			Dictionary<int, CharacterStatisticData> dictionary3 = default;
			int num3 = default;
			CharacterStatisticData characterStatisticData2 = default;
			while (true)
			{
				TeamStatisticData teamStatisticData5;
				List<TeamRoundData> list4;
				switch (num)
				{
				case 0:
					teamStatisticData5 = teamStatisticData;
					list4 = list;
					TraceRt.WO((list4), (457409288));
					goto IL_00ad;
				case 3:
					teamStatisticData2 = (TeamStatisticData)MemberwiseClone();
					teamStatisticData5 = teamStatisticData2;
					list4 = new List<TeamRoundData>(RoundData.Count);
					if (TraceRt.On)
					{
						list = list4;
						teamStatisticData = teamStatisticData5;
						num = 0;
						continue;
					}
					goto IL_00ad;
				case 1:
					{
						teamStatisticData.RoundData = list;
						List<TeamRoundData>.Enumerator enumerator = RoundData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_014a:
								num = 3;
								while (true)
								{
									List<TeamRoundData> list2;
									TeamRoundData teamRoundData;
									switch (num)
									{
									case 1:
										list2 = list3;
										teamRoundData = teamRoundData2;
										TraceRt.WS((178357643));
										break;
									case 0:
										goto IL_0112;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_00db;
									default:
									{
										TeamRoundData current = enumerator.Current;
										list2 = teamStatisticData2.RoundData;
										teamRoundData = ((TeamRoundData)(current)).Clone();
										if (TraceRt.On)
										{
											teamRoundData2 = teamRoundData;
											list3 = list2;
											num = 1;
											continue;
										}
										break;
									}
									}
									teamRoundData2 = teamRoundData;
									list3 = list2;
									num = 0;
									continue;
									IL_0112:
									list3.Add(teamRoundData2);
									goto IL_014a;
									continue;
									end_IL_00db:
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
						num = 2;
						while (true)
						{
							TeamStatisticData teamStatisticData4;
							Dictionary<int, CharacterStatisticData> dictionary4;
							switch (num)
							{
							case 1:
								teamStatisticData4 = teamStatisticData3;
								dictionary4 = dictionary;
								TraceRt.WO((dictionary4), (104132928));
								goto IL_0204;
							default:
								teamStatisticData4 = teamStatisticData2;
								dictionary4 = new Dictionary<int, CharacterStatisticData>(CharacterData.Count);
								if (TraceRt.On)
								{
									dictionary = dictionary4;
									teamStatisticData3 = teamStatisticData4;
									num = 1;
									break;
								}
								goto IL_0204;
							case 0:
								{
									teamStatisticData3.CharacterData = dictionary;
									Dictionary<int, CharacterStatisticData>.Enumerator enumerator2 = CharacterData.GetEnumerator();
									try
									{
										while (true)
										{
											num = 3;
											while (true)
											{
												Dictionary<int, CharacterStatisticData> dictionary2;
												int num2;
												CharacterStatisticData characterStatisticData;
												switch (num)
												{
												case 2:
													dictionary2 = dictionary3;
													num2 = num3;
													characterStatisticData = characterStatisticData2;
													TraceRt.WS((375007912));
													goto IL_02d0;
												case 3:
													if (enumerator2.MoveNext())
													{
														num = 0;
														continue;
													}
													return teamStatisticData2;
												default:
												{
													KeyValuePair<int, CharacterStatisticData> current2 = enumerator2.Current;
													dictionary2 = teamStatisticData2.CharacterData;
													num2 = current2.Key;
													characterStatisticData = ((CharacterStatisticData)(current2.Value)).Clone();
													if (TraceRt.On)
													{
														characterStatisticData2 = characterStatisticData;
														num3 = num2;
														dictionary3 = dictionary2;
														num = 2;
														continue;
													}
													goto IL_02d0;
												}
												case 1:
													break;
													IL_02d0:
													characterStatisticData2 = characterStatisticData;
													num3 = num2;
													dictionary3 = dictionary2;
													num = 1;
													continue;
												}
												break;
											}
											dictionary3.Add(num3, characterStatisticData2);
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
								IL_0204:
								dictionary = dictionary4;
								teamStatisticData3 = teamStatisticData4;
								num = 0;
								break;
							}
						}
					}
					IL_00ad:
					list = list4;
					teamStatisticData = teamStatisticData5;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((731141224), (867144583))));
			goto IL_0025;
		}
	}
}
