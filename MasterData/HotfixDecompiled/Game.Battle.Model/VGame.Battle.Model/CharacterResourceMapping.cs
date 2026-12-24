namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class CharacterResourceMapping : IMemoryPackable<CharacterResourceMapping>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CharacterResourceMappingFormatter : MemoryPackFormatter<CharacterResourceMapping>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterResourceMapping value)
			{
				CharacterResourceMapping.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterResourceMapping value)
			{
				CharacterResourceMapping.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("crms")]
		[MemoryPackOrder(0)]
		public List<OneCharacterResourceMapping> characterResourceMappingList = new List<OneCharacterResourceMapping>();

		[fsSerializeAs("prms")]
		[MemoryPackOrder(1)]
		public List<OnePSkillResourceMapping> pSkillResourceMappingList = new List<OnePSkillResourceMapping>();

		public Dictionary<int, OnePSkillResourceMapping> pSkillResourceMappingDic = new Dictionary<int, OnePSkillResourceMapping>();

		public HashSet<int> GenIDList = new HashSet<int>();

		[fsSerializeAs("grms")]
		[MemoryPackOrder(2)]
		public List<OneGraphResourceMapping> graphResourceMappingList = new List<OneGraphResourceMapping>();

		public Dictionary<EGraphType, Dictionary<int, OneGraphResourceMapping>> graphResourceMappingDic = new Dictionary<EGraphType, Dictionary<int, OneGraphResourceMapping>>();

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0064;
			IL_0064:
			num = 6;
			goto IL_000b;
			IL_000b:
			List<OneCharacterResourceMapping> list4 = default;
			Dictionary<int, OnePSkillResourceMapping> dictionary2 = default;
			List<OneGraphResourceMapping> list = default;
			while (true)
			{
				Dictionary<int, OnePSkillResourceMapping> dictionary;
				List<OneCharacterResourceMapping> list3;
				List<OneGraphResourceMapping> list2;
				switch (num)
				{
				case 5:
					list4.Clear();
					dictionary = pSkillResourceMappingDic;
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						num = 4;
						continue;
					}
					goto IL_011e;
				case 6:
					list3 = characterResourceMappingList;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 7;
						continue;
					}
					goto IL_0106;
				case 1:
					dictionary2.Clear();
					list2 = graphResourceMappingList;
					if (TraceRt.On)
					{
						list = list2;
						num = 0;
						continue;
					}
					goto IL_0136;
				case 7:
					list3 = list4;
					TraceRt.WS((406701411));
					goto IL_0106;
				case 0:
					list2 = list;
					TraceRt.WS((310829336));
					goto IL_0136;
				case 4:
					dictionary = dictionary2;
					TraceRt.WS((ExprUtility.Multiply((-1315695545), (1550411740))));
					goto IL_011e;
				case 3:
					{
						list.Clear();
						return;
					}
					IL_0136:
					list = list2;
					num = 3;
					continue;
					IL_011e:
					dictionary2 = dictionary;
					num = 1;
					continue;
					IL_0106:
					list4 = list3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((102370698));
			goto IL_0064;
		}

		public void ApplyGeneratedMappings(IEnumerable<CharacterResourceMapping> generatedMappings)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				Dictionary<int, OneCharacterResourceMapping> dictionary = new Dictionary<int, OneCharacterResourceMapping>(characterResourceMappingList.Count);
				List<OneCharacterResourceMapping>.Enumerator enumerator = characterResourceMappingList.GetEnumerator();
				try
				{
					OneCharacterResourceMapping oneCharacterResourceMapping2 = default;
					int num3 = default;
					Dictionary<int, OneCharacterResourceMapping> dictionary3 = default;
					while (true)
					{
						IL_0096:
						num = 1;
						while (true)
						{
							Dictionary<int, OneCharacterResourceMapping> dictionary2;
							int num2;
							OneCharacterResourceMapping oneCharacterResourceMapping;
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0074;
							default:
							{
								OneCharacterResourceMapping current = enumerator.Current;
								dictionary2 = dictionary;
								num2 = current.characterId;
								oneCharacterResourceMapping = current;
								if (TraceRt.On)
								{
									oneCharacterResourceMapping2 = oneCharacterResourceMapping;
									num3 = num2;
									dictionary3 = dictionary2;
									num = 2;
									continue;
								}
								break;
							}
							case 2:
								dictionary2 = dictionary3;
								num2 = num3;
								oneCharacterResourceMapping = oneCharacterResourceMapping2;
								TraceRt.WS((240113314));
								break;
							case 0:
								goto IL_00df;
							}
							oneCharacterResourceMapping2 = oneCharacterResourceMapping;
							num3 = num2;
							dictionary3 = dictionary2;
							num = 0;
							continue;
							IL_00df:
							dictionary3[num3] = oneCharacterResourceMapping2;
							goto IL_0096;
							continue;
							end_IL_0074:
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
				switch (0)
				{
				default:
				{
					Dictionary<int, OnePSkillResourceMapping> dictionary4 = new Dictionary<int, OnePSkillResourceMapping>(pSkillResourceMappingList.Count);
					List<OnePSkillResourceMapping>.Enumerator enumerator2 = pSkillResourceMappingList.GetEnumerator();
					try
					{
						Dictionary<int, OnePSkillResourceMapping> dictionary6 = default;
						int num5 = default;
						OnePSkillResourceMapping onePSkillResourceMapping2 = default;
						while (true)
						{
							IL_01de:
							num = 1;
							while (true)
							{
								Dictionary<int, OnePSkillResourceMapping> dictionary5;
								int num4;
								OnePSkillResourceMapping onePSkillResourceMapping;
								switch (num)
								{
								case 0:
									dictionary5 = dictionary6;
									num4 = num5;
									onePSkillResourceMapping = onePSkillResourceMapping2;
									TraceRt.WS((7169592));
									break;
								default:
								{
									OnePSkillResourceMapping current2 = enumerator2.Current;
									dictionary5 = dictionary4;
									num4 = current2.pSkillGraphId;
									onePSkillResourceMapping = current2;
									if (TraceRt.On)
									{
										onePSkillResourceMapping2 = onePSkillResourceMapping;
										num5 = num4;
										dictionary6 = dictionary5;
										num = 0;
										continue;
									}
									break;
								}
								case 2:
									goto IL_01e7;
								case 1:
									if (enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_0181;
								}
								onePSkillResourceMapping2 = onePSkillResourceMapping;
								num5 = num4;
								dictionary6 = dictionary5;
								num = 2;
								continue;
								IL_01e7:
								dictionary6[num5] = onePSkillResourceMapping2;
								goto IL_01de;
								continue;
								end_IL_0181:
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
					{
						Dictionary<(EGraphType, int), OneGraphResourceMapping> dictionary7 = new Dictionary<(EGraphType, int), OneGraphResourceMapping>(graphResourceMappingList.Count);
						List<OneGraphResourceMapping>.Enumerator enumerator3 = graphResourceMappingList.GetEnumerator();
						try
						{
							Dictionary<(EGraphType, int), OneGraphResourceMapping> dictionary9 = default;
							(EGraphType, int) tuple = default;
							OneGraphResourceMapping oneGraphResourceMapping2 = default;
							while (true)
							{
								IL_030a:
								num = 1;
								while (true)
								{
									Dictionary<(EGraphType, int), OneGraphResourceMapping> dictionary8;
									(EGraphType, int) valueTuple;
									OneGraphResourceMapping oneGraphResourceMapping;
									switch (num)
									{
									case 0:
										goto IL_02ad;
									case 2:
										dictionary8 = dictionary9;
										valueTuple = tuple;
										oneGraphResourceMapping = oneGraphResourceMapping2;
										TraceRt.WS((73309073));
										break;
									default:
									{
										OneGraphResourceMapping current3 = enumerator3.Current;
										dictionary8 = dictionary7;
										valueTuple = (current3.GraphType, current3.GraphId);
										oneGraphResourceMapping = current3;
										if (TraceRt.On)
										{
											oneGraphResourceMapping2 = oneGraphResourceMapping;
											tuple = valueTuple;
											dictionary9 = dictionary8;
											num = 2;
											continue;
										}
										break;
									}
									case 1:
										if (enumerator3.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0294;
									}
									oneGraphResourceMapping2 = oneGraphResourceMapping;
									tuple = valueTuple;
									dictionary9 = dictionary8;
									num = 0;
									continue;
									IL_02ad:
									dictionary9[tuple] = oneGraphResourceMapping2;
									goto IL_030a;
									continue;
									end_IL_0294:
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
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
						{
							HashSet<int> hashSet = new HashSet<int>();
							HashSet<int> hashSet2 = new HashSet<int>();
							HashSet<(EGraphType, int)> hashSet3 = new HashSet<(EGraphType, int)>();
							using (IEnumerator<CharacterResourceMapping> enumerator4 = generatedMappings.GetEnumerator())
							{
								CharacterResourceMapping current4 = default;
								OneCharacterResourceMapping current5 = default;
								OneCharacterResourceMapping oneCharacterResourceMapping3 = default;
								int num6 = default;
								Dictionary<int, OneCharacterResourceMapping> dictionary10 = default;
								int num8 = default;
								HashSet<int> hashSet5 = default;
								HashSet<int> hashSet7 = default;
								int num11 = default;
								Dictionary<int, OnePSkillResourceMapping> dictionary13 = default;
								int num13 = default;
								OnePSkillResourceMapping onePSkillResourceMapping4 = default;
								OnePSkillResourceMapping current6 = default;
								Dictionary<(EGraphType, int), OneGraphResourceMapping> dictionary14 = default;
								(EGraphType, int) tuple5 = default;
								OneGraphResourceMapping oneGraphResourceMapping3 = default;
								HashSet<(EGraphType, int)> hashSet9 = default;
								(EGraphType, int) tuple4 = default;
								(EGraphType, int) tuple2 = default;
								OneGraphResourceMapping current7 = default;
								while (true)
								{
									switch (0)
									{
									default:
										if (!enumerator4.MoveNext())
										{
											break;
										}
										num = 0;
										while (true)
										{
											switch (num)
											{
											default:
												current4 = enumerator4.Current;
												if (current4 != null)
												{
													goto IL_03e2;
												}
												break;
											case 1:
												enumerator = current4.characterResourceMappingList.GetEnumerator();
												try
												{
													while (true)
													{
														IL_04a8:
														num = 4;
														while (true)
														{
															Dictionary<int, OneCharacterResourceMapping> dictionary11;
															int num9;
															OneCharacterResourceMapping oneCharacterResourceMapping4;
															HashSet<int> hashSet4;
															int num7;
															switch (num)
															{
															case 4:
																if (!enumerator.MoveNext())
																{
																	goto end_IL_0405;
																}
																num = 5;
																continue;
															case 2:
																dictionary11 = dictionary;
																num9 = current5.characterId;
																oneCharacterResourceMapping4 = current5;
																if (TraceRt.On)
																{
																	oneCharacterResourceMapping3 = oneCharacterResourceMapping4;
																	num6 = num9;
																	dictionary10 = dictionary11;
																	num = 6;
																	continue;
																}
																goto IL_051a;
															default:
																current5 = enumerator.Current;
																hashSet4 = hashSet;
																num7 = current5.characterId;
																if (TraceRt.On)
																{
																	num8 = num7;
																	hashSet5 = hashSet4;
																	num = 3;
																	continue;
																}
																goto IL_04f8;
															case 6:
																dictionary11 = dictionary10;
																num9 = num6;
																oneCharacterResourceMapping4 = oneCharacterResourceMapping3;
																TraceRt.WS((275441796));
																goto IL_051a;
															case 0:
																if (((HashSet<int>)(hashSet5)).Add((num8)))
																{
																	num = 2;
																	continue;
																}
																break;
															case 3:
																hashSet4 = hashSet5;
																num7 = num8;
																TraceRt.WS((0x5191CB92 ^ 1307538555));
																goto IL_04f8;
															case 1:
																{
																	dictionary10[num6] = oneCharacterResourceMapping3;
																	break;
																}
																IL_051a:
																oneCharacterResourceMapping3 = oneCharacterResourceMapping4;
																num6 = num9;
																dictionary10 = dictionary11;
																num = 1;
																continue;
																IL_04f8:
																num8 = num7;
																hashSet5 = hashSet4;
																num = 0;
																continue;
															}
															goto IL_04a8;
															continue;
															end_IL_0405:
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
												switch (0)
												{
												default:
													enumerator2 = current4.pSkillResourceMappingList.GetEnumerator();
													try
													{
														while (true)
														{
															IL_062b:
															num = 5;
															while (true)
															{
																HashSet<int> hashSet6;
																int num10;
																Dictionary<int, OnePSkillResourceMapping> dictionary12;
																int num12;
																OnePSkillResourceMapping onePSkillResourceMapping3;
																switch (num)
																{
																case 5:
																	if (!enumerator2.MoveNext())
																	{
																		goto end_IL_058d;
																	}
																	num = 2;
																	continue;
																case 3:
																	hashSet6 = hashSet7;
																	num10 = num11;
																	TraceRt.WS((494624810));
																	goto IL_0681;
																case 4:
																	dictionary12 = dictionary13;
																	num12 = num13;
																	onePSkillResourceMapping3 = onePSkillResourceMapping4;
																	TraceRt.WS((458180892));
																	goto IL_06a3;
																case 1:
																	if (((HashSet<int>)(hashSet7)).Add((num11)))
																	{
																		num = 6;
																		continue;
																	}
																	break;
																case 0:
																	dictionary13[num13] = onePSkillResourceMapping4;
																	break;
																case 6:
																	dictionary12 = dictionary4;
																	num12 = current6.pSkillGraphId;
																	onePSkillResourceMapping3 = current6;
																	if (TraceRt.On)
																	{
																		onePSkillResourceMapping4 = onePSkillResourceMapping3;
																		num13 = num12;
																		dictionary13 = dictionary12;
																		num = 4;
																		continue;
																	}
																	goto IL_06a3;
																default:
																	{
																		current6 = enumerator2.Current;
																		hashSet6 = hashSet2;
																		num10 = current6.pSkillGraphId;
																		if (TraceRt.On)
																		{
																			num11 = num10;
																			hashSet7 = hashSet6;
																			num = 3;
																			continue;
																		}
																		goto IL_0681;
																	}
																	IL_0681:
																	num11 = num10;
																	hashSet7 = hashSet6;
																	num = 1;
																	continue;
																	IL_06a3:
																	onePSkillResourceMapping4 = onePSkillResourceMapping3;
																	num13 = num12;
																	dictionary13 = dictionary12;
																	num = 0;
																	continue;
																}
																goto IL_062b;
																continue;
																end_IL_058d:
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
															((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													switch (0)
													{
													default:
														enumerator3 = current4.graphResourceMappingList.GetEnumerator();
														try
														{
															while (true)
															{
																IL_07ed:
																num = 3;
																while (true)
																{
																	Dictionary<(EGraphType, int), OneGraphResourceMapping> dictionary15;
																	(EGraphType, int) tuple6;
																	OneGraphResourceMapping oneGraphResourceMapping4;
																	HashSet<(EGraphType, int)> hashSet8;
																	(EGraphType, int) tuple3;
																	switch (num)
																	{
																	case 2:
																		dictionary15 = dictionary14;
																		tuple6 = tuple5;
																		oneGraphResourceMapping4 = oneGraphResourceMapping3;
																		TraceRt.WS((362968564));
																		goto IL_082b;
																	case 0:
																		dictionary14[tuple5] = oneGraphResourceMapping3;
																		break;
																	case 3:
																		if (enumerator3.MoveNext())
																		{
																			num = 5;
																			continue;
																		}
																		goto end_IL_0716;
																	case 6:
																		if (((HashSet<(EGraphType, int)>)(hashSet9)).Add((tuple4)))
																		{
																			num = 4;
																			continue;
																		}
																		break;
																	case 1:
																		hashSet8 = hashSet9;
																		tuple3 = tuple4;
																		TraceRt.WS((241510706));
																		goto IL_0809;
																	case 4:
																		dictionary15 = dictionary7;
																		tuple6 = tuple2;
																		oneGraphResourceMapping4 = current7;
																		if (TraceRt.On)
																		{
																			oneGraphResourceMapping3 = oneGraphResourceMapping4;
																			tuple5 = tuple6;
																			dictionary14 = dictionary15;
																			num = 2;
																			continue;
																		}
																		goto IL_082b;
																	default:
																		{
																			current7 = enumerator3.Current;
																			tuple2 = (current7.GraphType, current7.GraphId);
																			hashSet8 = hashSet3;
																			tuple3 = tuple2;
																			if (TraceRt.On)
																			{
																				tuple4 = tuple3;
																				hashSet9 = hashSet8;
																				num = 1;
																				continue;
																			}
																			goto IL_0809;
																		}
																		IL_082b:
																		oneGraphResourceMapping3 = oneGraphResourceMapping4;
																		tuple5 = tuple6;
																		dictionary14 = dictionary15;
																		num = 0;
																		continue;
																		IL_0809:
																		tuple4 = tuple3;
																		hashSet9 = hashSet8;
																		num = 6;
																		continue;
																	}
																	goto IL_07ed;
																	continue;
																	end_IL_0716:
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
																((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														break;
													}
													break;
												}
												break;
											}
											break;
											IL_03e2:
											num = 1;
										}
										continue;
									}
									break;
								}
							}
							num = 2;
							CharacterResourceMapping characterResourceMapping6 = default;
							List<OneGraphResourceMapping> list6 = default;
							Dictionary<int, OnePSkillResourceMapping> dictionary19 = default;
							CharacterResourceMapping characterResourceMapping4 = default;
							List<OnePSkillResourceMapping> list4 = default;
							Dictionary<EGraphType, Dictionary<int, OneGraphResourceMapping>> dictionary16 = default;
							CharacterResourceMapping characterResourceMapping2 = default;
							List<OneCharacterResourceMapping> list2 = default;
							while (true)
							{
								Dictionary<int, OnePSkillResourceMapping> dictionary18;
								CharacterResourceMapping characterResourceMapping3;
								List<OnePSkillResourceMapping> list3;
								Dictionary<EGraphType, Dictionary<int, OneGraphResourceMapping>> dictionary17;
								CharacterResourceMapping characterResourceMapping;
								List<OneCharacterResourceMapping> list;
								CharacterResourceMapping characterResourceMapping5;
								List<OneGraphResourceMapping> list5;
								switch (num)
								{
								case 0:
									characterResourceMapping6.graphResourceMappingList = list6;
									dictionary18 = pSkillResourceMappingDic;
									if (TraceRt.On)
									{
										dictionary19 = dictionary18;
										num = 9;
										break;
									}
									goto IL_0a7a;
								case 7:
									characterResourceMapping3 = characterResourceMapping4;
									list3 = list4;
									TraceRt.WO((list3), (162963614));
									goto IL_0a3c;
								case 9:
									dictionary18 = dictionary19;
									TraceRt.WS((139825336));
									goto IL_0a7a;
								case 1:
									dictionary19.Clear();
									dictionary17 = graphResourceMappingDic;
									if (TraceRt.On)
									{
										dictionary16 = dictionary17;
										num = 10;
										break;
									}
									goto IL_0a96;
								case 4:
									characterResourceMapping = characterResourceMapping2;
									list = list2;
									TraceRt.WO((list), (ExprUtility.Multiply((-416266605), (844365843))));
									goto IL_0a1c;
								case 8:
									characterResourceMapping5 = characterResourceMapping6;
									list5 = list6;
									TraceRt.WO((list5), (54974746));
									goto IL_0a5c;
								case 5:
									characterResourceMapping4.pSkillResourceMappingList = list4;
									characterResourceMapping5 = this;
									list5 = new List<OneGraphResourceMapping>(dictionary7.Values);
									if (TraceRt.On)
									{
										list6 = list5;
										characterResourceMapping6 = characterResourceMapping5;
										num = 8;
										break;
									}
									goto IL_0a5c;
								case 6:
									characterResourceMapping2.characterResourceMappingList = list2;
									characterResourceMapping3 = this;
									list3 = new List<OnePSkillResourceMapping>(dictionary4.Values);
									if (TraceRt.On)
									{
										list4 = list3;
										characterResourceMapping4 = characterResourceMapping3;
										num = 7;
										break;
									}
									goto IL_0a3c;
								case 10:
									dictionary17 = dictionary16;
									TraceRt.WS((236512073));
									goto IL_0a96;
								default:
									characterResourceMapping = this;
									list = new List<OneCharacterResourceMapping>(dictionary.Values);
									if (TraceRt.On)
									{
										list2 = list;
										characterResourceMapping2 = characterResourceMapping;
										num = 4;
										break;
									}
									goto IL_0a1c;
								case 3:
									{
										dictionary16.Clear();
										return;
									}
									IL_0a3c:
									list4 = list3;
									characterResourceMapping4 = characterResourceMapping3;
									num = 5;
									break;
									IL_0a5c:
									list6 = list5;
									characterResourceMapping6 = characterResourceMapping5;
									num = 0;
									break;
									IL_0a1c:
									list2 = list;
									characterResourceMapping2 = characterResourceMapping;
									num = 6;
									break;
									IL_0a7a:
									dictionary19 = dictionary18;
									num = 1;
									break;
									IL_0a96:
									dictionary16 = dictionary17;
									num = 3;
									break;
								}
							}
						}
						}
					}
					}
				}
				}
			}
			}
			TraceRt.E0((405560094));
			goto IL_003a;
		}

		public OneCharacterResourceMapping GetCharacterResourceMapping(int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<OneCharacterResourceMapping>.Enumerator enumerator = characterResourceMappingList.GetEnumerator();
				try
				{
					OneCharacterResourceMapping current = default;
					while (true)
					{
						IL_007f:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0058;
								}
								num = 2;
								continue;
							case 1:
								return current;
							}
							current = enumerator.Current;
							if (current.characterId == id)
							{
								num = 1;
								continue;
							}
							goto IL_007f;
							continue;
							end_IL_0058:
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
				return null;
			}
			}
			TraceRt.E1((314831996), (id));
			goto IL_0033;
		}

		public void GenInit()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			HashSet<int> hashSet = default;
			while (true)
			{
				HashSet<int> hashSet2;
				switch (num)
				{
				case 3:
					hashSet2 = GenIDList;
					if (TraceRt.On)
					{
						hashSet = hashSet2;
						num = 1;
						continue;
					}
					goto IL_007b;
				case 1:
					hashSet2 = hashSet;
					TraceRt.WS((113556457));
					goto IL_007b;
				case 2:
					{
						((HashSet<int>)(hashSet)).Clear();
						return;
					}
					IL_007b:
					hashSet = hashSet2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((196174171));
			goto IL_0020;
		}

		public OnePSkillResourceMapping GetPSkillResourceMapping(int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 2;
			goto IL_0008;
			IL_0008:
			Dictionary<int, OnePSkillResourceMapping> dictionary2 = default;
			int num3 = default;
			OnePSkillResourceMapping onePSkillResourceMapping2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (pSkillResourceMappingDic.Count == 0)
					{
						num = 3;
						continue;
					}
					goto IL_0194;
				case 3:
					if (pSkillResourceMappingList.Count != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0194;
				case 0:
					{
						List<OnePSkillResourceMapping>.Enumerator enumerator = pSkillResourceMappingList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00fb:
								num = 2;
								while (true)
								{
									Dictionary<int, OnePSkillResourceMapping> dictionary;
									int num2;
									OnePSkillResourceMapping onePSkillResourceMapping;
									switch (num)
									{
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_009a;
									case 1:
										dictionary = dictionary2;
										num2 = num3;
										onePSkillResourceMapping = onePSkillResourceMapping2;
										TraceRt.WS((388483635));
										break;
									default:
									{
										OnePSkillResourceMapping current = enumerator.Current;
										dictionary = pSkillResourceMappingDic;
										num2 = current.pSkillGraphId;
										onePSkillResourceMapping = current;
										if (TraceRt.On)
										{
											onePSkillResourceMapping2 = onePSkillResourceMapping;
											num3 = num2;
											dictionary2 = dictionary;
											num = 1;
											continue;
										}
										break;
									}
									case 3:
										goto IL_0103;
									}
									onePSkillResourceMapping2 = onePSkillResourceMapping;
									num3 = num2;
									dictionary2 = dictionary;
									num = 3;
									continue;
									IL_0103:
									dictionary2.Add(num3, onePSkillResourceMapping2);
									goto IL_00fb;
									continue;
									end_IL_009a:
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
						goto IL_0194;
					}
					IL_0194:
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							if (pSkillResourceMappingDic.ContainsKey(id))
							{
								break;
							}
							return null;
						case 1:
							return pSkillResourceMappingDic[id];
						}
						num = 1;
					}
				}
				break;
			}
			TraceRt.E1((15837934), (id));
			goto IL_0033;
		}

		public OneGraphResourceMapping GetGraphResourceMapping(EGraphType type, int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0066;
			IL_0066:
			num = 1;
			goto IL_0008;
			IL_0008:
			Dictionary<EGraphType, Dictionary<int, OneGraphResourceMapping>> dictionary4 = default;
			int num3 = default;
			Dictionary<int, OneGraphResourceMapping> dictionary3 = default;
			OneGraphResourceMapping current = default;
			OneGraphResourceMapping oneGraphResourceMapping2 = default;
			int num5 = default;
			Dictionary<int, OneGraphResourceMapping> dictionary6 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (graphResourceMappingDic.Count == 0)
					{
						num = 0;
						continue;
					}
					goto IL_0229;
				case 0:
					if (graphResourceMappingList.Count != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0229;
				case 3:
					{
						List<OneGraphResourceMapping>.Enumerator enumerator = graphResourceMappingList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0111:
								num = 2;
								while (true)
								{
									Dictionary<EGraphType, Dictionary<int, OneGraphResourceMapping>> dictionary;
									int num2;
									Dictionary<int, OneGraphResourceMapping> dictionary2;
									Dictionary<int, OneGraphResourceMapping> dictionary5;
									int num4;
									OneGraphResourceMapping oneGraphResourceMapping;
									switch (num)
									{
									case 4:
										dictionary = dictionary4;
										num2 = num3;
										dictionary2 = dictionary3;
										TraceRt.WS((469861236));
										goto IL_018d;
									case 0:
										dictionary4.TryAdd((EGraphType)num3, dictionary3);
										dictionary5 = graphResourceMappingDic[current.GraphType];
										num4 = current.GraphId;
										oneGraphResourceMapping = current;
										if (TraceRt.On)
										{
											oneGraphResourceMapping2 = oneGraphResourceMapping;
											num5 = num4;
											dictionary6 = dictionary5;
											num = 3;
											continue;
										}
										break;
									case 3:
										dictionary5 = dictionary6;
										num4 = num5;
										oneGraphResourceMapping = oneGraphResourceMapping2;
										TraceRt.WS((1503329212 ^ 0x5AD674BF));
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_009d;
									case 5:
										goto IL_014e;
									default:
										{
											current = enumerator.Current;
											dictionary = graphResourceMappingDic;
											num2 = (int)current.GraphType;
											dictionary2 = new Dictionary<int, OneGraphResourceMapping>();
											if (TraceRt.On)
											{
												dictionary3 = dictionary2;
												num3 = num2;
												dictionary4 = dictionary;
												num = 4;
												continue;
											}
											goto IL_018d;
										}
										IL_018d:
										dictionary3 = dictionary2;
										num3 = num2;
										dictionary4 = dictionary;
										num = 0;
										continue;
									}
									oneGraphResourceMapping2 = oneGraphResourceMapping;
									num5 = num4;
									dictionary6 = dictionary5;
									num = 5;
									continue;
									IL_014e:
									dictionary6[num5] = oneGraphResourceMapping2;
									goto IL_0111;
									continue;
									end_IL_009d:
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
						goto IL_0229;
					}
					IL_0229:
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (graphResourceMappingDic[type].ContainsKey(id))
							{
								num = 2;
								continue;
							}
							break;
						default:
							if (graphResourceMappingDic.ContainsKey(type))
							{
								num = 1;
								continue;
							}
							break;
						case 2:
							return graphResourceMappingDic[type][id];
						}
						break;
					}
					return null;
				}
				break;
			}
			TraceRt.E1((0x1AEE916D ^ 282720471), (id));
			goto IL_0066;
		}

		static CharacterResourceMapping()
		{
			CharacterResourceMapping.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2435_default;
			__obf_state_2435_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<OneCharacterResourceMapping>>())
				{
					goto __obf_state_2435_2;
				}
				goto IL_0071;
			__obf_state_2435_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<OnePSkillResourceMapping>>)(new ListFormatter<OnePSkillResourceMapping>()));
				goto IL_0079;
			__obf_state_2435_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<OneCharacterResourceMapping>>)(new ListFormatter<OneCharacterResourceMapping>()));
				goto IL_0071;
			__obf_state_2435_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterResourceMapping>())
				{
					goto __obf_state_2435_3;
				}
				goto IL_00a8;
			__obf_state_2435_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<OnePSkillResourceMapping>>())
				{
					goto __obf_state_2435_6;
				}
				goto IL_0079;
			__obf_state_2435_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<OneGraphResourceMapping>>)(new ListFormatter<OneGraphResourceMapping>()));
				return;
			__obf_state_2435_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterResourceMapping[]>())
				{
					goto __obf_state_2435_5;
				}
				goto IL_0058;
			__obf_state_2435_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterResourceMapping[]>)(new ArrayFormatter<CharacterResourceMapping>()));
				goto IL_0058;
			__obf_state_2435_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<OneGraphResourceMapping>>())
				{
					goto __obf_state_2435_7;
				}
				return;
			__obf_state_2435_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterResourceMapping>)(new CharacterResourceMappingFormatter()));
					goto IL_00a8;
				}
			IL_0079:
				goto __obf_state_2435_4;
			IL_0058:
				goto __obf_state_2435_9;
			IL_0071:
				goto __obf_state_2435_1;
			IL_00a8:
				goto __obf_state_2435_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterResourceMapping? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value.characterResourceMappingList);
			ListFormatter.SerializePackable(ref writer, value.pSkillResourceMappingList);
			ListFormatter.SerializePackable(ref writer, value.graphResourceMappingList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterResourceMapping? value)
		{
			int num = 15;
			List<OneCharacterResourceMapping> list = default;
			byte b = default;
			List<OneGraphResourceMapping> list3 = default;
			List<OnePSkillResourceMapping> list2 = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					value.characterResourceMappingList = list;
					goto IL_04cc;
				case 7:
					num = ((value == null) ? 4 : 5);
					break;
				case 9:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_04cc;
				case 30:
					value = null;
					return;
				case 23:
					value.graphResourceMappingList = list3;
					return;
				case 28:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_0454;
				case 26:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					if (b != 3)
					{
					}
					goto IL_0454;
				case 19:
					value.pSkillResourceMappingList = list2;
					goto IL_02b4;
				case 3:
					value = new CharacterResourceMapping();
					num = (MemoryPackSerializer.release ? 9 : 6);
					break;
				case 14:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0253;
				case 0:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0454;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 30;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 24;
					break;
				case 13:
					value.graphResourceMappingList = list3;
					return;
				case 24:
					b2 = (byte)num2;
					num = ((b != b2) ? 20 : 7);
					break;
				case 21:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 2:
					value.characterResourceMappingList = list;
					goto IL_0190;
				case 22:
					list = value.characterResourceMappingList;
					list2 = value.pSkillResourceMappingList;
					list3 = value.graphResourceMappingList;
					goto IL_020c;
				case 6:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0190;
				case 4:
					list = ListFormatter.DeserializePackable<OneCharacterResourceMapping>(ref reader);
					list2 = ListFormatter.DeserializePackable<OnePSkillResourceMapping>(ref reader);
					list3 = ListFormatter.DeserializePackable<OneGraphResourceMapping>(ref reader);
					goto IL_0341;
				case 11:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 8:
					value.pSkillResourceMappingList = list2;
					goto IL_0253;
				case 1:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_02b4;
				case 5:
					list = value.characterResourceMappingList;
					list2 = value.pSkillResourceMappingList;
					list3 = value.graphResourceMappingList;
					ListFormatter.DeserializePackable(ref reader, ref list);
					ListFormatter.DeserializePackable(ref reader, ref list2);
					ListFormatter.DeserializePackable(ref reader, ref list3);
					goto IL_048f;
				case 27:
					value.characterResourceMappingList = list;
					value.pSkillResourceMappingList = list2;
					value.graphResourceMappingList = list3;
					return;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CharacterResourceMapping)), ((b2)), ((b)));
					return;
				case 20:
					num = ((b <= b2) ? 31 : 12);
					break;
				case 18:
					if (value == null)
					{
						goto IL_0341;
					}
					goto IL_048f;
				case 16:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto IL_0454;
				case 25:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					_ = 3;
					goto IL_0454;
				case 31:
					num = ((value == null) ? 10 : 22);
					break;
				case 17:
					ListFormatter.DeserializePackable(ref reader, ref list2);
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0454;
				case 10:
					{
						list = null;
						list2 = null;
						list3 = null;
						goto IL_020c;
					}
					IL_0454:
					num = 18;
					break;
					IL_048f:
					num = 27;
					break;
					IL_0341:
					num = 3;
					break;
					IL_020c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 16);
						break;
					}
					goto IL_0454;
					IL_0253:
					num = 11;
					break;
					IL_04cc:
					num = 14;
					break;
					IL_0190:
					num = 1;
					break;
					IL_02b4:
					num = 21;
					break;
				}
			}
		}
	}
}
