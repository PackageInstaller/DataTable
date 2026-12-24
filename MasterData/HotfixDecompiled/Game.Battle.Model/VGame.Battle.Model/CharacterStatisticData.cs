namespace VGame.Battle.Model
{
	public class CharacterStatisticData
	{
		public CharacterTotalData TotalData = new CharacterTotalData();

		public List<CharacterRoundData> RoundData = new List<CharacterRoundData>();

		public int StyleId;

		public bool SkillStatisticsFinished;

		public Dictionary<int, CharacterSkillStatisticData> Skills = new Dictionary<int, CharacterSkillStatisticData>();

		public void RecordOwnedSkill(int skillId, int numericSkillId, bool isPassive)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 4;
			goto IL_0008;
			IL_0008:
			Dictionary<int, CharacterSkillStatisticData> dictionary = default;
			int num5 = default;
			CharacterSkillStatisticData characterSkillStatisticData4 = default;
			CharacterSkillStatisticData characterSkillStatisticData3 = default;
			int num4 = default;
			CharacterSkillStatisticData value = default;
			CharacterSkillStatisticData characterSkillStatisticData = default;
			int num2 = default;
			while (true)
			{
				CharacterSkillStatisticData characterSkillStatisticData2;
				int num3;
				Dictionary<int, CharacterSkillStatisticData> dictionary2;
				int num6;
				CharacterSkillStatisticData characterSkillStatisticData5;
				CharacterSkillStatisticData characterSkillStatisticData6;
				int num7;
				switch (num)
				{
				case 0:
					dictionary.Add(num5, characterSkillStatisticData4);
					goto IL_010c;
				case 2:
					characterSkillStatisticData2 = characterSkillStatisticData3;
					num3 = TraceRt.WI((num4), (202449779));
					goto IL_018b;
				case 9:
					value = new CharacterSkillStatisticData();
					dictionary2 = Skills;
					num6 = skillId;
					characterSkillStatisticData5 = value;
					if (TraceRt.On)
					{
						characterSkillStatisticData4 = characterSkillStatisticData5;
						num5 = num6;
						dictionary = dictionary2;
						num = 6;
						continue;
					}
					goto IL_016d;
				case 6:
					dictionary2 = dictionary;
					num6 = num5;
					characterSkillStatisticData5 = characterSkillStatisticData4;
					TraceRt.WS((450851836));
					goto IL_016d;
				case 3:
					characterSkillStatisticData6 = characterSkillStatisticData;
					num7 = TraceRt.WI((num2), (312730704));
					goto IL_01a9;
				case 1:
					if (!Skills.TryGetValue(skillId, out value))
					{
						num = 9;
						continue;
					}
					goto IL_010c;
				case 4:
					if (!SkillStatisticsFinished)
					{
						num = 1;
						continue;
					}
					return;
				case 8:
					characterSkillStatisticData3.NumericSkillId = num4;
					characterSkillStatisticData6 = value;
					num7 = (isPassive ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num7;
						characterSkillStatisticData = characterSkillStatisticData6;
						num = 3;
						continue;
					}
					goto IL_01a9;
				case 7:
					characterSkillStatisticData2 = value;
					num3 = numericSkillId;
					if (TraceRt.On)
					{
						num4 = num3;
						characterSkillStatisticData3 = characterSkillStatisticData2;
						num = 2;
						continue;
					}
					goto IL_018b;
				case 5:
					{
						characterSkillStatisticData.IsPassive = (byte)num2 != 0;
						return;
					}
					IL_016d:
					characterSkillStatisticData4 = characterSkillStatisticData5;
					num5 = num6;
					dictionary = dictionary2;
					num = 0;
					continue;
					IL_018b:
					num4 = num3;
					characterSkillStatisticData3 = characterSkillStatisticData2;
					num = 8;
					continue;
					IL_01a9:
					num2 = num7;
					characterSkillStatisticData = characterSkillStatisticData6;
					num = 5;
					continue;
					IL_010c:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E3((297272471), (skillId), (numericSkillId), (isPassive ? 1 : 0));
			goto IL_0082;
		}

		public void RecordSkillUse(int skillId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0069;
			IL_0069:
			num = 6;
			goto IL_0008;
			IL_0008:
			CharacterSkillStatisticData value = default;
			int num2 = default;
			CharacterSkillStatisticData characterSkillStatisticData = default;
			while (true)
			{
				CharacterSkillStatisticData characterSkillStatisticData2;
				int num3;
				switch (num)
				{
				case 0:
					characterSkillStatisticData2 = value;
					num3 = characterSkillStatisticData2.UseCount + (1);
					if (TraceRt.On)
					{
						num2 = num3;
						characterSkillStatisticData = characterSkillStatisticData2;
						num = 2;
						continue;
					}
					goto IL_00f6;
				case 3:
					if (!value.IsPassive)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					characterSkillStatisticData.UseCount = num2;
					return;
				case 2:
					characterSkillStatisticData2 = characterSkillStatisticData;
					num3 = TraceRt.WI((num2), (0x5C57546A ^ 1232307019));
					goto IL_00f6;
				case 4:
					if (Skills.TryGetValue(skillId, out value))
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					{
						if (!SkillStatisticsFinished)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_00f6:
					num2 = num3;
					characterSkillStatisticData = characterSkillStatisticData2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((261702619), (skillId));
			goto IL_0069;
		}

		public int GetSkillUseCount(int skillId)
		{
			CharacterSkillStatisticData value = default;
						goto __obf_state_2515_default;
			__obf_state_2515_0:
				if (value.IsPassive)
				{
					goto IL_005e;
				}
				goto __obf_state_2515_3;
			__obf_state_2515_2:
				return 0;
			__obf_state_2515_default:
				if (Skills.TryGetValue(skillId, out value))
				{
					goto __obf_state_2515_0;
				}
				goto IL_005e;
			__obf_state_2515_3:
				{
					return value.UseCount;
				}
			IL_005e:
				goto __obf_state_2515_2;


		}

		public CharacterStatisticData Clone()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_00c9;
			IL_00c9:
			num = 4;
			goto IL_000c;
			IL_000c:
			CharacterStatisticData characterStatisticData2 = default;
			CharacterTotalData characterTotalData2 = default;
			CharacterStatisticData characterStatisticData6 = default;
			List<CharacterRoundData> list = default;
			CharacterStatisticData characterStatisticData = default;
			CharacterRoundData characterRoundData2 = default;
			List<CharacterRoundData> list3 = default;
			Dictionary<int, CharacterSkillStatisticData> dictionary = default;
			CharacterStatisticData characterStatisticData3 = default;
			CharacterSkillStatisticData characterSkillStatisticData2 = default;
			int num3 = default;
			Dictionary<int, CharacterSkillStatisticData> dictionary3 = default;
			while (true)
			{
				CharacterStatisticData characterStatisticData5;
				CharacterTotalData characterTotalData;
				CharacterStatisticData characterStatisticData7;
				List<CharacterRoundData> list4;
				switch (num)
				{
				case 4:
					characterStatisticData2 = (CharacterStatisticData)MemberwiseClone();
					characterStatisticData5 = characterStatisticData2;
					characterTotalData = ((CharacterTotalData)(TotalData)).Clone();
					if (TraceRt.On)
					{
						characterTotalData2 = characterTotalData;
						characterStatisticData6 = characterStatisticData5;
						num = 1;
						continue;
					}
					goto IL_00ee;
				case 1:
					characterStatisticData5 = characterStatisticData6;
					characterTotalData = characterTotalData2;
					TraceRt.WO((characterTotalData), (130164148));
					goto IL_00ee;
				case 3:
					characterStatisticData6.TotalData = characterTotalData2;
					characterStatisticData7 = characterStatisticData2;
					list4 = new List<CharacterRoundData>(RoundData.Count);
					if (TraceRt.On)
					{
						list = list4;
						characterStatisticData = characterStatisticData7;
						num = 0;
						continue;
					}
					goto IL_010e;
				case 0:
					characterStatisticData7 = characterStatisticData;
					list4 = list;
					TraceRt.WO((list4), (146817505));
					goto IL_010e;
				case 5:
					{
						characterStatisticData.RoundData = list;
						List<CharacterRoundData>.Enumerator enumerator = RoundData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_018d:
								num = 1;
								while (true)
								{
									List<CharacterRoundData> list2;
									CharacterRoundData characterRoundData;
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_013c;
										}
										num = 0;
										continue;
									case 3:
										goto IL_0160;
									default:
									{
										CharacterRoundData current = enumerator.Current;
										list2 = characterStatisticData2.RoundData;
										characterRoundData = ((CharacterRoundData)(current)).Clone();
										if (TraceRt.On)
										{
											characterRoundData2 = characterRoundData;
											list3 = list2;
											num = 2;
											continue;
										}
										break;
									}
									case 2:
										list2 = list3;
										characterRoundData = characterRoundData2;
										TraceRt.WS((332104787));
										break;
									}
									characterRoundData2 = characterRoundData;
									list3 = list2;
									num = 3;
									continue;
									IL_0160:
									list3.Add(characterRoundData2);
									goto IL_018d;
									continue;
									end_IL_013c:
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
						num = 1;
						while (true)
						{
							CharacterStatisticData characterStatisticData4;
							Dictionary<int, CharacterSkillStatisticData> dictionary4;
							switch (num)
							{
							default:
								characterStatisticData4 = characterStatisticData2;
								dictionary4 = new Dictionary<int, CharacterSkillStatisticData>(Skills.Count);
								if (TraceRt.On)
								{
									dictionary = dictionary4;
									characterStatisticData3 = characterStatisticData4;
									num = 0;
									break;
								}
								goto IL_0265;
							case 0:
								characterStatisticData4 = characterStatisticData3;
								dictionary4 = dictionary;
								TraceRt.WO((dictionary4), (394771529));
								goto IL_0265;
							case 2:
								{
									characterStatisticData3.Skills = dictionary;
									Dictionary<int, CharacterSkillStatisticData>.Enumerator enumerator2 = Skills.GetEnumerator();
									try
									{
										while (true)
										{
											num = 0;
											while (true)
											{
												Dictionary<int, CharacterSkillStatisticData> dictionary2;
												int num2;
												CharacterSkillStatisticData characterSkillStatisticData;
												switch (num)
												{
												default:
												{
													KeyValuePair<int, CharacterSkillStatisticData> current2 = enumerator2.Current;
													dictionary2 = characterStatisticData2.Skills;
													num2 = current2.Key;
													characterSkillStatisticData = ((CharacterSkillStatisticData)(current2.Value)).Clone();
													if (TraceRt.On)
													{
														characterSkillStatisticData2 = characterSkillStatisticData;
														num3 = num2;
														dictionary3 = dictionary2;
														num = 2;
														continue;
													}
													goto IL_033d;
												}
												case 0:
													if (enumerator2.MoveNext())
													{
														num = 3;
														continue;
													}
													return characterStatisticData2;
												case 1:
													break;
												case 2:
													{
														dictionary2 = dictionary3;
														num2 = num3;
														characterSkillStatisticData = characterSkillStatisticData2;
														TraceRt.WS((ExprUtility.Add((373805754), (132181527))));
														goto IL_033d;
													}
													IL_033d:
													characterSkillStatisticData2 = characterSkillStatisticData;
													num3 = num2;
													dictionary3 = dictionary2;
													num = 1;
													continue;
												}
												break;
											}
											dictionary3.Add(num3, characterSkillStatisticData2);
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
								IL_0265:
								dictionary = dictionary4;
								characterStatisticData3 = characterStatisticData4;
								num = 2;
								break;
							}
						}
					}
					IL_00ee:
					characterTotalData2 = characterTotalData;
					characterStatisticData6 = characterStatisticData5;
					num = 3;
					continue;
					IL_010e:
					list = list4;
					characterStatisticData = characterStatisticData7;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((63939319));
			goto IL_00c9;
		}
	}
}
