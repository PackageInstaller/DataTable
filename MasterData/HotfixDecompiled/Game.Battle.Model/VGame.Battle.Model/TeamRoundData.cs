namespace VGame.Battle.Model
{
	public class TeamRoundData
	{
		public Dictionary<int, int> tacticTime = new Dictionary<int, int>();

		public int pauseTime;

		public bool bWinAgainst;

		public List<List<int>> Operates = new List<List<int>>();

		public TeamRoundData Clone()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00bb;
			IL_00bb:
			num = 5;
			goto IL_000b;
			IL_000b:
			TeamRoundData teamRoundData4 = default;
			Dictionary<int, int> dictionary = default;
			TeamRoundData teamRoundData2 = default;
			List<List<int>> list = default;
			TeamRoundData teamRoundData = default;
			List<List<int>> list5 = default;
			List<int> list4 = default;
			while (true)
			{
				TeamRoundData teamRoundData5;
				Dictionary<int, int> dictionary2;
				TeamRoundData teamRoundData3;
				List<List<int>> list6;
				switch (num)
				{
				case 1:
					teamRoundData5 = teamRoundData4;
					dictionary2 = dictionary;
					TraceRt.WO((dictionary2), (149507715));
					goto IL_00de;
				case 5:
					teamRoundData2 = (TeamRoundData)MemberwiseClone();
					teamRoundData5 = teamRoundData2;
					dictionary2 = new Dictionary<int, int>(tacticTime);
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						teamRoundData4 = teamRoundData5;
						num = 1;
						continue;
					}
					goto IL_00de;
				case 3:
					teamRoundData4.tacticTime = dictionary;
					teamRoundData3 = teamRoundData2;
					list6 = new List<List<int>>(Operates.Count);
					if (TraceRt.On)
					{
						list = list6;
						teamRoundData = teamRoundData3;
						num = 2;
						continue;
					}
					goto IL_00fc;
				case 2:
					teamRoundData3 = teamRoundData;
					list6 = list;
					TraceRt.WO((list6), (196060964));
					goto IL_00fc;
				case 0:
					{
						teamRoundData.Operates = list;
						List<List<int>>.Enumerator enumerator = Operates.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									List<List<int>> list2;
									List<int> list3;
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return teamRoundData2;
									case 3:
										goto end_IL_0128;
									case 1:
										list2 = list5;
										list3 = list4;
										TraceRt.WS((158468586));
										break;
									default:
									{
										List<int> current = enumerator.Current;
										list2 = teamRoundData2.Operates;
										list3 = new List<int>(current);
										if (TraceRt.On)
										{
											list4 = list3;
											list5 = list2;
											num = 1;
											continue;
										}
										break;
									}
									}
									list4 = list3;
									list5 = list2;
									num = 3;
									continue;
									end_IL_0128:
									break;
								}
								list5.Add(list4);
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
					}
					IL_00fc:
					list = list6;
					teamRoundData = teamRoundData3;
					num = 0;
					continue;
					IL_00de:
					dictionary = dictionary2;
					teamRoundData4 = teamRoundData5;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((284883575));
			goto IL_00bb;
		}
	}
}
