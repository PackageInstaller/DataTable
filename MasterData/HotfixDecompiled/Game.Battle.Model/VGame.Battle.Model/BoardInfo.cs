namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class BoardInfo : IMemoryPackable<BoardInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BoardInfoFormatter : MemoryPackFormatter<BoardInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BoardInfo value)
			{
				BoardInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BoardInfo value)
			{
				BoardInfo.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("id")]
		public int boardID;

		[MemoryPackOrder(1)]
		[fsSerializeAs("ChessData")]
		public List<ChessBoardData> ChessData = new List<ChessBoardData>();

		[MemoryPackOrder(2)]
		[fsSerializeAs("ReleaseList")]
		public List<Vector2_Int> ReleaseList = new List<Vector2_Int>();

		public int InstanceID;

		[MemoryPackOrder(3)]
		[fsSerializeAs("cbd")]
		public Dictionary<int, CharacterBuildInfo> characterBuildData = new Dictionary<int, CharacterBuildInfo>();

		[MemoryPackOrder(4)]
		[fsSerializeAs("FeatureList")]
		public List<int> FeatureList = new List<int>();

		[MemoryPackOrder(5)]
		[fsSerializeAs("TacticList")]
		public List<int> TacticList = new List<int>();

		public void CopyFrom(BoardInfo orignal)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_010f;
			IL_010f:
			num = 14;
			goto IL_000c;
			IL_000c:
			List<int> list6 = default;
			List<ChessBoardData> list21 = default;
			List<ChessBoardData> list16 = default;
			List<int> list12 = default;
			List<int> list14 = default;
			BoardInfo boardInfo2 = default;
			int num7 = default;
			List<Vector2_Int> list20 = default;
			List<Vector2_Int> list19 = default;
			List<int> list2 = default;
			List<int> list = default;
			List<int> list8 = default;
			BoardInfo boardInfo4 = default;
			int num9 = default;
			ChessBoardData chessBoardData6 = default;
			ChessSaveInfo chessSaveInfo2 = default;
			ChessBoardData chessBoardData = default;
			int num2 = default;
			ChessBoardData chessBoardData3 = default;
			ChessBoardData current = default;
			Vector2_Int vector2_Int2 = default;
			ChessBoardData chessBoardData4 = default;
			List<ChessBoardData> list4 = default;
			ChessBoardData chessBoardData8 = default;
			Dictionary<int, CharacterBuildInfo> dictionary = default;
			Dictionary<int, CharacterBuildInfo> dictionary3 = default;
			int num5 = default;
			CharacterBuildInfo characterBuildInfo2 = default;
			while (true)
			{
				List<int> list5;
				List<ChessBoardData> list22;
				List<ChessBoardData> list15;
				BoardInfo boardInfo;
				int num6;
				List<Vector2_Int> list17;
				List<Vector2_Int> list18;
				List<int> list9;
				List<int> list10;
				List<int> list11;
				List<int> list13;
				List<int> list7;
				BoardInfo boardInfo3;
				int num8;
				switch (num)
				{
				case 5:
					list5 = list6;
					TraceRt.WS((351379439));
					goto IL_0397;
				case 12:
					list22 = list21;
					TraceRt.WS((ExprUtility.Xor((-765264313), (-1021823421))));
					goto IL_033f;
				case 4:
					list15 = list16;
					TraceRt.WS((315897546));
					goto IL_02e3;
				case 16:
					list12.AddRange(list14);
					list5 = TacticList;
					if (TraceRt.On)
					{
						list6 = list5;
						num = 5;
						continue;
					}
					goto IL_0397;
				case 2:
					boardInfo = boardInfo2;
					num6 = TraceRt.WI((num7), (ExprUtility.Multiply((909780963), (283580352))));
					goto IL_0321;
				case 3:
					boardInfo2.InstanceID = num7;
					list22 = ChessData;
					if (TraceRt.On)
					{
						list21 = list22;
						num = 12;
						continue;
					}
					goto IL_033f;
				case 13:
					list17 = list20;
					list18 = list19;
					TraceRt.WS((123651763));
					goto IL_0301;
				case 17:
					list20.AddRange(list19);
					boardInfo = this;
					num6 = orignal.InstanceID;
					if (TraceRt.On)
					{
						num7 = num6;
						boardInfo2 = boardInfo;
						num = 2;
						continue;
					}
					goto IL_0321;
				case 15:
					list6.Clear();
					list9 = TacticList;
					list10 = orignal.TacticList;
					if (TraceRt.On)
					{
						list2 = list10;
						list = list9;
						num = 19;
						continue;
					}
					goto IL_03b5;
				case 18:
					list8.Clear();
					list11 = FeatureList;
					list13 = orignal.FeatureList;
					if (TraceRt.On)
					{
						list14 = list13;
						list12 = list11;
						num = 10;
						continue;
					}
					goto IL_0379;
				case 8:
					list21.Clear();
					list7 = FeatureList;
					if (TraceRt.On)
					{
						list8 = list7;
						num = 9;
						continue;
					}
					goto IL_035b;
				case 1:
					list16.Clear();
					list17 = ReleaseList;
					list18 = orignal.ReleaseList;
					if (TraceRt.On)
					{
						list19 = list18;
						list20 = list17;
						num = 13;
						continue;
					}
					goto IL_0301;
				case 6:
					boardInfo4.boardID = num9;
					list15 = ChessData;
					if (TraceRt.On)
					{
						list16 = list15;
						num = 4;
						continue;
					}
					goto IL_02e3;
				case 14:
					boardInfo3 = this;
					num8 = orignal.boardID;
					if (TraceRt.On)
					{
						num9 = num8;
						boardInfo4 = boardInfo3;
						num = 7;
						continue;
					}
					goto IL_02c5;
				case 10:
					list11 = list12;
					list13 = list14;
					TraceRt.WS((480716119));
					goto IL_0379;
				case 19:
					list9 = list;
					list10 = list2;
					TraceRt.WS((ExprUtility.Add((-706444902), (978538775))));
					goto IL_03b5;
				case 9:
					list7 = list8;
					TraceRt.WS((275471101));
					goto IL_035b;
				case 7:
					boardInfo3 = boardInfo4;
					num8 = TraceRt.WI((num9), (0x3FBF33BE ^ 573117835));
					goto IL_02c5;
				case 11:
					{
						list.AddRange(list2);
						List<ChessBoardData>.Enumerator enumerator = orignal.ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_051c:
								num = 7;
								while (true)
								{
									ChessBoardData chessBoardData5;
									ChessSaveInfo chessSaveInfo;
									ChessBoardData chessBoardData2;
									Vector2_Int vector2_Int;
									ChessBoardData chessBoardData9;
									int num3;
									List<ChessBoardData> list3;
									ChessBoardData chessBoardData7;
									switch (num)
									{
									case 3:
										chessBoardData5 = chessBoardData6;
										chessSaveInfo = chessSaveInfo2;
										TraceRt.WS((341666422));
										goto IL_0538;
									case 4:
										chessBoardData.idx = num2;
										chessBoardData2 = chessBoardData3;
										vector2_Int = current.pos;
										if (TraceRt.On)
										{
											vector2_Int2 = vector2_Int;
											chessBoardData4 = chessBoardData2;
											num = 6;
											continue;
										}
										goto IL_0578;
									case 5:
										chessBoardData6.info = chessSaveInfo2;
										chessBoardData9 = chessBoardData3;
										num3 = current.idx;
										if (TraceRt.On)
										{
											num2 = num3;
											chessBoardData = chessBoardData9;
											num = 2;
											continue;
										}
										goto IL_0558;
									case 1:
										list3 = list4;
										chessBoardData7 = chessBoardData8;
										TraceRt.WS((114477792));
										break;
									case 2:
										chessBoardData9 = chessBoardData;
										num3 = TraceRt.WI((num2), (394889650));
										goto IL_0558;
									case 6:
										chessBoardData2 = chessBoardData4;
										vector2_Int = vector2_Int2;
										TraceRt.WS((180739004));
										goto IL_0578;
									case 9:
										chessBoardData4.pos = vector2_Int2;
										list3 = ChessData;
										chessBoardData7 = chessBoardData3;
										if (TraceRt.On)
										{
											chessBoardData8 = chessBoardData7;
											list4 = list3;
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										chessBoardData3 = new ChessBoardData();
										chessBoardData5 = chessBoardData3;
										chessSaveInfo = current.info;
										if (TraceRt.On)
										{
											chessSaveInfo2 = chessSaveInfo;
											chessBoardData6 = chessBoardData5;
											num = 3;
											continue;
										}
										goto IL_0538;
									case 7:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_03e3;
									case 8:
										goto IL_0511;
										IL_0538:
										chessSaveInfo2 = chessSaveInfo;
										chessBoardData6 = chessBoardData5;
										num = 5;
										continue;
										IL_0578:
										vector2_Int2 = vector2_Int;
										chessBoardData4 = chessBoardData2;
										num = 9;
										continue;
										IL_0558:
										num2 = num3;
										chessBoardData = chessBoardData9;
										num = 4;
										continue;
									}
									chessBoardData8 = chessBoardData7;
									list4 = list3;
									num = 8;
									continue;
									IL_0511:
									list4.Add(chessBoardData8);
									goto IL_051c;
									continue;
									end_IL_03e3:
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
							Dictionary<int, CharacterBuildInfo> dictionary4;
							switch (num)
							{
							case 2:
								dictionary4 = dictionary;
								TraceRt.WS((ExprUtility.Add((1582477674), (-1383345993))));
								goto IL_0636;
							default:
								dictionary4 = characterBuildData;
								if (TraceRt.On)
								{
									dictionary = dictionary4;
									num = 2;
									break;
								}
								goto IL_0636;
							case 1:
								{
									dictionary.Clear();
									Dictionary<int, CharacterBuildInfo>.Enumerator enumerator2 = orignal.characterBuildData.GetEnumerator();
									try
									{
										while (true)
										{
											num = 1;
											while (true)
											{
												Dictionary<int, CharacterBuildInfo> dictionary2;
												int num4;
												CharacterBuildInfo characterBuildInfo;
												switch (num)
												{
												case 2:
													dictionary2 = dictionary3;
													num4 = num5;
													characterBuildInfo = characterBuildInfo2;
													TraceRt.WS((382580825));
													break;
												default:
												{
													KeyValuePair<int, CharacterBuildInfo> current2 = enumerator2.Current;
													int key = current2.Key;
													CharacterBuildInfo value = current2.Value;
													CharacterBuildInfo characterBuildInfo3 = new CharacterBuildInfo();
													((CharacterBuildInfo)(characterBuildInfo3)).CopyFrom((CharacterBuildInfo)(value));
													dictionary2 = characterBuildData;
													num4 = key;
													characterBuildInfo = characterBuildInfo3;
													if (TraceRt.On)
													{
														characterBuildInfo2 = characterBuildInfo;
														num5 = num4;
														dictionary3 = dictionary2;
														num = 2;
														continue;
													}
													break;
												}
												case 1:
													if (enumerator2.MoveNext())
													{
														num = 3;
														continue;
													}
													return;
												case 0:
													goto end_IL_0660;
												}
												characterBuildInfo2 = characterBuildInfo;
												num5 = num4;
												dictionary3 = dictionary2;
												num = 0;
												continue;
												end_IL_0660:
												break;
											}
											dictionary3.Add(num5, characterBuildInfo2);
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
								IL_0636:
								dictionary = dictionary4;
								num = 1;
								break;
							}
						}
					}
					IL_0321:
					num7 = num6;
					boardInfo2 = boardInfo;
					num = 3;
					continue;
					IL_02c5:
					num9 = num8;
					boardInfo4 = boardInfo3;
					num = 6;
					continue;
					IL_0397:
					list6 = list5;
					num = 15;
					continue;
					IL_035b:
					list8 = list7;
					num = 18;
					continue;
					IL_02e3:
					list16 = list15;
					num = 1;
					continue;
					IL_0379:
					list14 = list13;
					list12 = list11;
					num = 16;
					continue;
					IL_03b5:
					list2 = list10;
					list = list9;
					num = 11;
					continue;
					IL_033f:
					list21 = list22;
					num = 8;
					continue;
					IL_0301:
					list19 = list18;
					list20 = list17;
					num = 17;
					continue;
				}
				break;
			}
			TraceRt.E0((332265808));
			goto IL_010f;
		}

		public bool HasChange(BoardData data, bool includeFeature)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_003a;
			IL_003a:
			num = 2;
			goto IL_0009;
			IL_0009:
			int num3 = default;
			int num2 = default;
			ChessBoardData current3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((ReleaseList.Count == data.ReleaseList.Count) ? 0 : 3);
					continue;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
				{
					List<Vector2_Int>.Enumerator enumerator = ReleaseList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c4:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									return (byte)(1) != 0;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_00af;
								}
								Vector2_Int current = enumerator.Current;
								if (!data.ReleaseList.Contains(current))
								{
									num = 1;
									continue;
								}
								goto IL_00c4;
								continue;
								end_IL_00af:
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
						switch (num)
						{
						case 14:
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						case 7:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02e6;
						case 11:
							return (byte)(1) != 0;
						case 15:
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						default:
							num = ((TacticList.Count == data.TacticList.Count) ? 2 : 5);
							break;
						case 0:
							num = (data.FeatureList.Contains(FeatureList[num3]) ? 13 : 14);
							break;
						case 13:
							num3 += 1;
							goto IL_02e6;
						case 12:
							num = ((ChessData.Count != data.ChessData.Count) ? 11 : 10);
							break;
						case 5:
							return (byte)(1) != 0;
						case 4:
							if (num2 >= TacticList.Count)
							{
								if (includeFeature)
								{
									num = 6;
									break;
								}
								goto IL_01f3;
							}
							num = 9;
							break;
						case 16:
							if (num3 < FeatureList.Count)
							{
								num = 0;
								break;
							}
							goto IL_01f3;
						case 2:
							num2 = 0;
							goto IL_0391;
						case 6:
							num = ((FeatureList.Count == data.FeatureList.Count) ? 7 : 3);
							break;
						case 8:
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0391;
						case 3:
							return (byte)(1) != 0;
						case 9:
							num = ((TacticList[num2] == data.TacticList[num2]) ? 8 : 15);
							break;
						case 10:
							{
								List<ChessBoardData>.Enumerator enumerator2 = ChessData.GetEnumerator();
								try
								{
									while (true)
									{
										IL_056f:
										num = 0;
										while (true)
										{
											switch (num)
											{
											default:
												return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											case 0:
												if (!enumerator2.MoveNext())
												{
													break;
												}
												switch (0)
												{
												default:
												{
													ChessBoardData current2 = enumerator2.Current;
													bool flag = (byte)(0) != 0;
													List<ChessBoardData>.Enumerator enumerator3 = data.ChessData.GetEnumerator();
													try
													{
														while (true)
														{
															IL_045d:
															num = 2;
															while (true)
															{
																switch (num)
																{
																case 5:
																	return (byte)(1) != 0;
																case 0:
																	if (current3.idx == current2.idx)
																	{
																		num = 1;
																		continue;
																	}
																	goto IL_04f7;
																case 1:
																	if ((current3.pos) == (current2.pos))
																	{
																		num = 3;
																		continue;
																	}
																	goto IL_04f7;
																case 3:
																	flag = (byte)(1) != 0;
																	goto end_IL_042b;
																case 2:
																	{
																		if (enumerator3.MoveNext())
																		{
																			num = 4;
																			continue;
																		}
																		goto end_IL_042b;
																	}
																	IL_04f7:
																	num = 5;
																	continue;
																}
																current3 = enumerator3.Current;
																if ((current3.info) == (current2.info))
																{
																	num = 0;
																	continue;
																}
																goto IL_045d;
																continue;
																end_IL_042b:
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
													if (!flag)
													{
														num = 1;
														continue;
													}
													break;
												}
												}
												goto IL_056f;
											}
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
								return 0 switch
								{
									_ => (byte)(0) != 0, 
								};
							}
							IL_0391:
							num = 4;
							break;
							IL_02e6:
							num = 16;
							break;
							IL_01f3:
							num = 12;
							break;
						}
					}
				}
				}
				break;
			}
			TraceRt.E1((229237340), (includeFeature ? 1 : 0));
			goto IL_003a;
		}

		public bool HasDiff(BoardInfo other, bool bIncludeFeature)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0099;
			IL_0099:
			num = 6;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			int num3 = default;
			ChessBoardData current3 = default;
			int key = default;
			CharacterBuildInfo value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					if (boardID == other.boardID)
					{
						num = 5;
						continue;
					}
					goto IL_00b1;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((ReleaseList.Count == other.ReleaseList.Count) ? 1 : 3);
					continue;
				case 5:
					if (InstanceID == other.InstanceID)
					{
						num = 2;
						continue;
					}
					goto IL_00b1;
				case 1:
					{
						List<Vector2_Int>.Enumerator enumerator = ReleaseList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0153:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_011d;
									case 1:
										return (byte)(1) != 0;
									}
									Vector2_Int current = enumerator.Current;
									if (!other.ReleaseList.Contains(current))
									{
										num = 1;
										continue;
									}
									goto IL_0153;
									continue;
									end_IL_011d:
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
						num = 13;
						while (true)
						{
							switch (num)
							{
							case 16:
								num2 = ExprUtility.Add((num2), (1));
								goto IL_041f;
							case 11:
								num = ((TacticList[num2] == other.TacticList[num2]) ? 16 : 9);
								break;
							case 9:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 5:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0352;
							case 15:
								if (num3 < FeatureList.Count)
								{
									num = 14;
									break;
								}
								goto IL_02ce;
							case 0:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 6:
								num3 += 1;
								goto IL_0352;
							case 7:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 14:
								num = ((!other.FeatureList.Contains(FeatureList[num3])) ? 0 : 6);
								break;
							case 1:
								if (num2 < TacticList.Count)
								{
									num = 11;
									break;
								}
								if (bIncludeFeature)
								{
									num = 10;
									break;
								}
								goto IL_02ce;
							case 10:
								num = ((FeatureList.Count == other.FeatureList.Count) ? 5 : 2);
								break;
							default:
								num = ((TacticList.Count == other.TacticList.Count) ? 12 : 7);
								break;
							case 3:
								return (byte)(1) != 0;
							case 12:
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_041f;
							case 2:
								return (byte)(1) != 0;
							case 8:
								num = ((ChessData.Count == other.ChessData.Count) ? 4 : 3);
								break;
							case 4:
								{
									List<ChessBoardData>.Enumerator enumerator2 = ChessData.GetEnumerator();
									try
									{
										while (true)
										{
											IL_05fb:
											num = 1;
											while (true)
											{
												switch (num)
												{
												default:
													return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
												case 1:
													if (!enumerator2.MoveNext())
													{
														break;
													}
													switch (0)
													{
													default:
													{
														ChessBoardData current2 = enumerator2.Current;
														bool flag = (byte)(0) != 0;
														List<ChessBoardData>.Enumerator enumerator3 = other.ChessData.GetEnumerator();
														try
														{
															while (true)
															{
																IL_056b:
																num = 2;
																while (true)
																{
																	switch (num)
																	{
																	case 2:
																		if (!enumerator3.MoveNext())
																		{
																			goto end_IL_04a5;
																		}
																		num = 3;
																		continue;
																	case 5:
																		if ((current3.pos) == (current2.pos))
																		{
																			num = 0;
																			continue;
																		}
																		break;
																	case 4:
																		return (byte)(1) != 0;
																	default:
																		goto IL_0513;
																	case 0:
																		flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
																		goto end_IL_04a5;
																	case 1:
																		if (current3.idx == current2.idx)
																		{
																			num = 5;
																			continue;
																		}
																		break;
																	}
																	num = 4;
																	continue;
																	IL_0513:
																	current3 = enumerator3.Current;
																	if ((current3.info) == (current2.info))
																	{
																		num = 1;
																		continue;
																	}
																	goto IL_056b;
																	continue;
																	end_IL_04a5:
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
														if (!flag)
														{
															num = 0;
															continue;
														}
														break;
													}
													}
													goto IL_05fb;
												}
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
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 1:
											return (byte)(1) != 0;
										default:
											num = ((characterBuildData.Count == other.characterBuildData.Count) ? 2 : 1);
											break;
										case 2:
										{
											Dictionary<int, CharacterBuildInfo>.Enumerator enumerator4 = characterBuildData.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0787:
													num = 1;
													while (true)
													{
														switch (num)
														{
														default:
														{
															KeyValuePair<int, CharacterBuildInfo> current4 = enumerator4.Current;
															key = current4.Key;
															value = current4.Value;
															num = ((!other.characterBuildData.ContainsKey(key)) ? 0 : 2);
															continue;
														}
														case 4:
															return (byte)(1) != 0;
														case 2:
															break;
														case 0:
															return (byte)(1) != 0;
														case 1:
															if (enumerator4.MoveNext())
															{
																num = 3;
																continue;
															}
															goto end_IL_06c4;
														}
														CharacterBuildInfo characterBuildInfo = other.characterBuildData[key];
														if (((CharacterBuildInfo)(value)).HasDiff((CharacterBuildInfo)(characterBuildInfo)))
														{
															num = 4;
															continue;
														}
														goto IL_0787;
														continue;
														end_IL_06c4:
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
													((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											return 0 switch
											{
												_ => (byte)(0) != 0, 
											};
										}
										}
									}
								}
								IL_02ce:
								num = 8;
								break;
								IL_041f:
								num = 1;
								break;
								IL_0352:
								num = 15;
								break;
							}
						}
					}
					IL_00b1:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((322938181), (bIncludeFeature ? 1 : 0));
			goto IL_0099;
		}

		public bool CanAddFeatureChessOnBoard(ChessSaveInfo chessInfo)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_002a;
			IL_002a:
			num = 2;
			goto IL_0009;
			IL_0009:
			cfg.Board.CChess cChess = default;
			Vector2_Int vector2_Int = default;
			cfg.Board.CBoard cBoard = default;
			BoardData boardData = default;
			int num2 = default;
			int num3 = default;
			int num6 = default;
			int num5 = default;
			int num4 = default;
			bool flag = default;
			ChessBoardData current = default;
			Vector2_Int vector2_Int2 = default;
			int num8 = default;
			int num7 = default;
			while (true)
			{
				List<ChessBoardData>.Enumerator enumerator;
				switch (num)
				{
				case 2:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessInfo.id));
					vector2_Int = new Vector2_Int(((cfg.Board.CChess)(cChess)).SizeX, ((cfg.Board.CChess)(cChess)).SizeY);
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardID));
					if (cBoard != null)
					{
						goto IL_00ac;
					}
					goto IL_06e0;
				case 1:
					{
						boardData = BoardData.LoadData((string)(((cfg.Board.CBoard)(cBoard)).FileName));
						enumerator = ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0130:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										return (byte)(0) != 0;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0107;
									}
									if ((enumerator.Current.info) == (chessInfo))
									{
										num = 1;
										continue;
									}
									goto IL_0130;
									continue;
									end_IL_0107:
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
						goto IL_01a8;
					}
					IL_03c9:
					num2 = 0;
					goto IL_06d1;
					IL_06e0:
					num = 2;
					goto IL_06a4;
					IL_06a4:
					while (true)
					{
						switch (num)
						{
						default:
							return (byte)(1) != 0;
						case 0:
							break;
						case 4:
							goto IL_070d;
						case 1:
							goto IL_0721;
						case 2:
							return (byte)(0) != 0;
						case 5:
							goto IL_0769;
						}
						break;
						IL_070d:
						if (num2 >= boardData.size.y)
						{
							num = 1;
							continue;
						}
						goto IL_037e;
					}
					num2 += 1;
					goto IL_06d1;
					IL_0769:
					if (num3 < boardData.size.x)
					{
						num = 9;
						goto IL_01a8;
					}
					goto IL_06e0;
					IL_0751:
					num = 5;
					goto IL_06a4;
					IL_0721:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0751;
					IL_037e:
					num = 11;
					goto IL_01a8;
					IL_01a8:
					while (true)
					{
						switch (num)
						{
						case 14:
							num6 = boardData.data[num3].elements[num2].group;
							num5 = num3;
							goto IL_02c4;
						case 10:
							goto IL_025e;
						case 13:
							goto IL_026d;
						case 0:
							num4 = ExprUtility.Add((num4), (1));
							goto IL_02eb;
						case 12:
							num5 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_02c4;
						case 4:
							goto IL_031e;
						case 11:
							goto IL_0345;
						case 7:
							num4 = num2;
							goto IL_02eb;
						case 1:
							goto IL_038a;
						case 6:
							goto IL_03b7;
						case 9:
							goto IL_03c9;
						case 3:
							goto IL_03e7;
						case 8:
							goto IL_041e;
						case 5:
							goto IL_0435;
							IL_02eb:
							num = 1;
							continue;
							IL_02c4:
							num = 10;
							continue;
						}
						break;
						IL_041e:
						if (num2 >= 0)
						{
							num = 4;
							continue;
						}
						goto IL_0704;
						IL_0345:
						flag = (byte)(1) != 0;
						if (num3 >= 0)
						{
							num = 8;
							continue;
						}
						goto IL_0704;
						IL_03e7:
						num = (BoardUtil.CanSetChess((List<RowData>)(boardData.data), (List<Vector2_Int>)(ReleaseList), (num5), (num4), (cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type), (num6)) ? 0 : 6);
						continue;
						IL_0234:
						if (flag)
						{
							num = 5;
							continue;
						}
						goto IL_0704;
						IL_031e:
						if (num3 + vector2_Int.x - (1) < boardData.size.x)
						{
							num = 13;
							continue;
						}
						goto IL_0704;
						IL_03b7:
						flag = (byte)(0) != 0;
						goto IL_0258;
						IL_038a:
						if (num4 < num2 + vector2_Int.y)
						{
							num = 3;
							continue;
						}
						goto IL_0258;
						IL_0258:
						if (flag)
						{
							num = 12;
							continue;
						}
						goto IL_0234;
						IL_026d:
						if (ExprUtility.Subtract((num2 + vector2_Int.y), (1)) < boardData.size.y)
						{
							num = 14;
							continue;
						}
						goto IL_0704;
						IL_025e:
						if (num5 < num3 + vector2_Int.x)
						{
							num = 7;
							continue;
						}
						goto IL_0234;
					}
					num3 = 0;
					goto IL_0751;
					IL_0435:
					enumerator = ChessData.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0639:
							num = 7;
							while (true)
							{
								switch (num)
								{
								default:
								{
									current = enumerator.Current;
									cfg.Board.CChess cChess2 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current)).id));
									vector2_Int2 = new Vector2_Int(((cfg.Board.CChess)(cChess2)).SizeX, ((cfg.Board.CChess)(cChess2)).SizeY);
									num8 = num3;
									goto IL_04f6;
								}
								case 2:
									flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									goto IL_051a;
								case 4:
									if (num8 < current.pos.x + vector2_Int2.x)
									{
										num = 1;
										continue;
									}
									goto IL_051a;
								case 11:
									num = ((num7 >= num2 + vector2_Int.y) ? 0 : 9);
									continue;
								case 8:
									num7 += 1;
									goto IL_05c6;
								case 5:
									if (num7 >= current.pos.y)
									{
										num = 4;
										continue;
									}
									goto IL_051a;
								case 10:
									if (num8 >= num3 + vector2_Int.x)
									{
										if (flag)
										{
											break;
										}
										goto end_IL_044e;
									}
									num = 6;
									continue;
								case 0:
									num8 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_04f6;
								case 9:
									if (num8 >= current.pos.x)
									{
										num = 5;
										continue;
									}
									goto IL_051a;
								case 7:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_044e;
								case 1:
									if (num7 < current.pos.y + vector2_Int2.y)
									{
										num = 2;
										continue;
									}
									goto IL_051a;
								case 6:
									{
										num7 = num2;
										goto IL_05c6;
									}
									IL_051a:
									num = 8;
									continue;
									IL_04f6:
									num = 10;
									continue;
									IL_05c6:
									num = 11;
									continue;
								}
								goto IL_0639;
								continue;
								end_IL_044e:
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
					if (flag)
					{
						num = 3;
						goto IL_06a4;
					}
					goto IL_0704;
					IL_0704:
					num = 0;
					goto IL_06a4;
					IL_06d1:
					num = 4;
					goto IL_06a4;
				}
				break;
				IL_00ac:
				num = 1;
			}
			TraceRt.E0((ExprUtility.Xor((1046899591), (733125571))));
			goto IL_002a;
		}

		public unsafe bool TryAddChessOnBoard(ChessSaveInfo chessInfo)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_00b7;
			IL_00b7:
			num = 0;
			goto IL_0009;
			IL_0009:
			cfg.Board.CChess cChess = default;
			Vector2_Int vector2_Int2 = default;
			cfg.Board.CBoard cBoard = default;
			HashSet<int> hashSet = default;
			int num28 = default;
			HashSet<int> hashSet5 = default;
			int num30 = default;
			ChessBoardData current = default;
			int num2 = default;
			HashSet<int> hashSet2 = default;
			int num9 = default;
			int num7 = default;
			int num8 = default;
			int num10 = default;
			int num5 = default;
			bool flag = default;
			int num11 = default;
			int num6 = default;
			int num4 = default;
			ChessBoardData current2 = default;
			Vector2_Int vector2_Int = default;
			List<ChessBoardData> list3 = default;
			ChessBoardData chessBoardData6 = default;
			ChessBoardData chessBoardData5 = default;
			ChessSaveInfo chessSaveInfo2 = default;
			ChessBoardData chessBoardData14 = default;
			List<ChessBoardData> list8 = default;
			List<ChessBoardData> list6 = default;
			ChessBoardData chessBoardData10 = default;
			ChessBoardData chessBoardData12 = default;
			int num18 = default;
			Vector2_Int vector2_Int3 = default;
			ChessBoardData chessBoardData3 = default;
			ChessBoardData chessBoardData2 = default;
			List<ChessBoardData> list2 = default;
			int num15 = default;
			int num16 = default;
			int num14 = default;
			int num12 = default;
			int num13 = default;
			int num19 = default;
			ChessBoardData current3 = default;
			Vector2_Int vector2_Int5 = default;
			cfg.Board.CChess cChess3 = default;
			int num20 = default;
			bool flag2 = default;
			int num27 = default;
			ChessBoardData chessBoardData29 = default;
			int num21 = default;
			int num26 = default;
			ChessBoardData chessBoardData28 = default;
			ChessBoardData chessBoardData26 = default;
			List<ChessBoardData> list18 = default;
			List<ChessBoardData> list16 = default;
			ChessBoardData chessBoardData22 = default;
			ChessBoardData chessBoardData24 = default;
			ChessSaveInfo chessSaveInfo4 = default;
			ChessBoardData chessBoardData19 = default;
			List<ChessBoardData> list13 = default;
			Vector2_Int vector2_Int8 = default;
			int num24 = default;
			Vector2_Int vector2_Int7 = default;
			ChessBoardData chessBoardData18 = default;
			ChessBoardData chessBoardData16 = default;
			List<ChessBoardData> list10 = default;
			bool flag3 = default;
			cfg.Board.CChess cChess4 = default;
			int num23 = default;
			List<ChessBoardData> list12 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessInfo.id));
					vector2_Int2 = new Vector2_Int(((cfg.Board.CChess)(cChess)).SizeX, ((cfg.Board.CChess)(cChess)).SizeY);
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardID));
					if (cBoard != null)
					{
						goto IL_00c3;
					}
					goto IL_1813;
				case 2:
					{
						BoardData boardData = BoardData.LoadData((string)(((cfg.Board.CBoard)(cBoard)).FileName));
						PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out hashSet);
						try
						{
							num = 1;
							while (true)
							{
								HashSet<int> hashSet4;
								int num29;
								switch (num)
								{
								case 0:
									num = ((num28 <= ((cfg.Board.CBoard)(cBoard)).MaxMember) ? 3 : 2);
									continue;
								default:
									num28 = 1;
									goto IL_011b;
								case 5:
									hashSet4 = hashSet5;
									num29 = num30;
									TraceRt.WS((506922570));
									goto IL_01be;
								case 4:
									((HashSet<int>)(hashSet5)).Add((num30));
									num28 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_011b;
								case 3:
									hashSet4 = hashSet;
									num29 = num28;
									if (TraceRt.On)
									{
										num30 = num29;
										hashSet5 = hashSet4;
										num = 5;
										continue;
									}
									goto IL_01be;
								case 2:
									{
										List<ChessBoardData>.Enumerator enumerator = ChessData.GetEnumerator();
										try
										{
											while (true)
											{
												IL_02d8:
												num = 4;
												while (true)
												{
													HashSet<int> hashSet3;
													int num3;
													switch (num)
													{
													default:
														current = enumerator.Current;
														num = ((!(current.info) == (chessInfo)) ? 0 : 3);
														continue;
													case 4:
														if (enumerator.MoveNext())
														{
															num = 6;
															continue;
														}
														goto end_IL_01e7;
													case 0:
														if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current)).id)))).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
														{
															num = 7;
															continue;
														}
														break;
													case 3:
														return (byte)(1) != 0;
													case 2:
														hashSet3 = hashSet;
														num3 = current.idx;
														if (TraceRt.On)
														{
															num2 = num3;
															hashSet2 = hashSet3;
															num = 5;
															continue;
														}
														goto IL_0364;
													case 5:
														hashSet3 = hashSet2;
														num3 = num2;
														TraceRt.WS((125561538));
														goto IL_0364;
													case 1:
														((HashSet<int>)(hashSet2)).Remove((num2));
														break;
													case 7:
														{
															if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1))
															{
																num = 2;
																continue;
															}
															break;
														}
														IL_0364:
														num2 = num3;
														hashSet2 = hashSet3;
														num = 1;
														continue;
													}
													goto IL_02d8;
													continue;
													end_IL_01e7:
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
											switch (num)
											{
											case 2:
												if (num9 >= num7 + vector2_Int2.y)
												{
													goto IL_06ba;
												}
												num = 19;
												break;
											case 19:
												num = (BoardUtil.CanSetChess((List<RowData>)(boardData.data), (List<Vector2_Int>)(ReleaseList), (num8), (num9), (cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type), (num10)) ? 16 : 15);
												break;
											case 18:
												num7 = 0;
												goto IL_0aed;
											case 3:
												return (byte)(0) != 0;
											case 4:
												if (num5 + vector2_Int2.x - (1) < boardData.size.x)
												{
													num = 9;
													break;
												}
												goto IL_0db7;
											case 15:
												flag = (byte)(0) != 0;
												goto IL_06ba;
											case 14:
												num10 = boardData.data[num5].elements[num7].group;
												num8 = num5;
												goto IL_06ae;
											case 5:
												if (num8 < ExprUtility.Add((num5), (vector2_Int2.x)))
												{
													num = 20;
													break;
												}
												goto IL_068a;
											case 11:
												if (num7 >= ExprUtility.Multiply((-1691519837), (0)))
												{
													num = 4;
													break;
												}
												goto IL_0db7;
											case 9:
												if (num7 + vector2_Int2.y - (1) < boardData.size.y)
												{
													num = 14;
													break;
												}
												goto IL_0db7;
											default:
												num11 = 0;
												if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
												{
													num = 13;
													break;
												}
												goto IL_0429;
											case 1:
												flag = (byte)(1) != 0;
												if (num5 >= ExprUtility.Multiply((-1691519837), (0)))
												{
													num = 11;
													break;
												}
												goto IL_0db7;
											case 16:
												num9 = ExprUtility.Add((num9), (1));
												goto IL_060c;
											case 20:
												num9 = num7;
												goto IL_060c;
											case 8:
												if (!((HashSet<int>)(hashSet)).Contains((num11)))
												{
													num = 10;
													break;
												}
												goto IL_0429;
											case 6:
												num11 = 1;
												goto IL_0435;
											case 17:
												num8 += 1;
												goto IL_06ae;
											case 10:
												num11 = ExprUtility.Add((num11), (ExprUtility.Xor((-2097817526), (-2097817525))));
												goto IL_0435;
											case 13:
												num = ((((HashSet<int>)(hashSet)).Count != 0) ? 6 : 3);
												break;
											case 7:
												num5 = 0;
												goto IL_0ddb;
											case 12:
												{
													enumerator = ChessData.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0909:
															num = 4;
															while (true)
															{
																switch (num)
																{
																case 5:
																	num = ((num6 >= ExprUtility.Add((num7), (vector2_Int2.y))) ? 11 : 8);
																	continue;
																case 1:
																	flag = (byte)(0) != 0;
																	goto IL_088b;
																case 2:
																	num6 += ExprUtility.Xor((-2097817526), (-2097817525));
																	goto IL_0927;
																case 4:
																	if (!enumerator.MoveNext())
																	{
																		goto end_IL_0779;
																	}
																	num = 0;
																	continue;
																case 7:
																	if (num4 < current2.pos.x + vector2_Int.x)
																	{
																		num = 6;
																		continue;
																	}
																	goto IL_088b;
																case 6:
																	if (num6 < current2.pos.y + vector2_Int.y)
																	{
																		num = 1;
																		continue;
																	}
																	goto IL_088b;
																case 10:
																	if (num6 >= current2.pos.y)
																	{
																		num = 7;
																		continue;
																	}
																	goto IL_088b;
																case 8:
																	if (num4 >= current2.pos.x)
																	{
																		num = 10;
																		continue;
																	}
																	goto IL_088b;
																case 11:
																	num4 += 1;
																	goto IL_0915;
																case 3:
																	if (num4 >= num5 + vector2_Int2.x)
																	{
																		if (flag)
																		{
																			break;
																		}
																		goto end_IL_0779;
																	}
																	num = 9;
																	continue;
																case 9:
																	num6 = num7;
																	goto IL_0927;
																default:
																	{
																		current2 = enumerator.Current;
																		cfg.Board.CChess cChess2 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current2)).id));
																		vector2_Int = new Vector2_Int(((cfg.Board.CChess)(cChess2)).SizeX, ((cfg.Board.CChess)(cChess2)).SizeY);
																		num4 = num5;
																		goto IL_0915;
																	}
																	IL_0915:
																	num = 3;
																	continue;
																	IL_0927:
																	num = 5;
																	continue;
																	IL_088b:
																	num = 2;
																	continue;
																}
																goto IL_0909;
																continue;
																end_IL_0779:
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
													if (flag)
													{
														num = 9;
														goto IL_09c9;
													}
													goto IL_0db7;
												}
												IL_0aed:
												num = 7;
												goto IL_09c9;
												IL_06f0:
												num = 1;
												break;
												IL_0435:
												num = 8;
												break;
												IL_06ba:
												if (flag)
												{
													num = 17;
													break;
												}
												goto IL_068a;
												IL_060c:
												num = 2;
												break;
												IL_0ddb:
												num = 22;
												goto IL_09c9;
												IL_068a:
												if (flag)
												{
													num = 12;
													break;
												}
												goto IL_0db7;
												IL_0429:
												num = 7;
												break;
												IL_044d:
												num = 18;
												break;
												IL_0db7:
												num = 23;
												goto IL_09c9;
												IL_09c9:
												while (true)
												{
													List<ChessBoardData> list7;
													ChessBoardData chessBoardData13;
													List<ChessBoardData> list4;
													ChessBoardData chessBoardData8;
													ChessBoardData chessBoardData7;
													Vector2_Int vector2_Int4;
													List<ChessBoardData> list5;
													ChessBoardData chessBoardData9;
													ChessBoardData chessBoardData11;
													int num17;
													List<ChessBoardData> list;
													ChessBoardData chessBoardData;
													ChessBoardData chessBoardData4;
													ChessSaveInfo chessSaveInfo;
													switch (num)
													{
													case 0:
														list7 = list3;
														chessBoardData13 = chessBoardData6;
														chessBoardData5.info = chessSaveInfo2;
														if (TraceRt.On)
														{
															chessBoardData14 = chessBoardData13;
															list8 = list7;
															num = 17;
															continue;
														}
														goto IL_0f10;
													case 1:
														list4 = list6;
														chessBoardData8 = chessBoardData10;
														chessBoardData12.idx = num18;
														chessBoardData7 = chessBoardData8;
														vector2_Int4 = new Vector2_Int(num5, num7);
														if (TraceRt.On)
														{
															vector2_Int3 = vector2_Int4;
															chessBoardData3 = chessBoardData7;
															chessBoardData2 = chessBoardData8;
															list2 = list4;
															num = 27;
															continue;
														}
														goto IL_0ec4;
													case 14:
														break;
													case 15:
														list8.Add(chessBoardData14);
														return (byte)(1) != 0;
													case 20:
														goto IL_0af9;
													default:
														list5 = ChessData;
														chessBoardData9 = new ChessBoardData();
														chessBoardData11 = chessBoardData9;
														num17 = num11;
														if (TraceRt.On)
														{
															num18 = num17;
															chessBoardData12 = chessBoardData11;
															chessBoardData10 = chessBoardData9;
															list6 = list5;
															num = 18;
															continue;
														}
														goto IL_0e9c;
													case 11:
														goto IL_0b40;
													case 3:
														num15 += 1;
														goto IL_0d78;
													case 22:
														goto IL_0b6a;
													case 17:
														list7 = list8;
														chessBoardData13 = chessBoardData14;
														TraceRt.WS((500876819));
														goto IL_0f10;
													case 27:
														list4 = list2;
														chessBoardData8 = chessBoardData2;
														chessBoardData7 = chessBoardData3;
														vector2_Int4 = vector2_Int3;
														TraceRt.WS((ExprUtility.Xor((-1307210783), (-1082542097))));
														goto IL_0ec4;
													case 2:
														list = list3;
														chessBoardData = chessBoardData6;
														chessBoardData4 = chessBoardData5;
														chessSaveInfo = chessSaveInfo2;
														TraceRt.WS((356039154));
														goto IL_0eec;
													case 8:
														goto IL_0bf8;
													case 4:
														goto IL_0c32;
													case 18:
														list5 = list6;
														chessBoardData9 = chessBoardData10;
														chessBoardData11 = chessBoardData12;
														num17 = TraceRt.WI((num18), (ExprUtility.Xor((-12088588), (-514192497))));
														goto IL_0e9c;
													case 10:
														goto IL_0cb7;
													case 5:
														list = list2;
														chessBoardData = chessBoardData2;
														chessBoardData3.pos = vector2_Int3;
														chessBoardData4 = chessBoardData;
														chessSaveInfo = chessInfo;
														if (TraceRt.On)
														{
															chessSaveInfo2 = chessSaveInfo;
															chessBoardData5 = chessBoardData4;
															chessBoardData6 = chessBoardData;
															list3 = list;
															num = 2;
															continue;
														}
														goto IL_0eec;
													case 25:
														goto end_IL_09c9;
													case 19:
														goto IL_0d3b;
													case 6:
														goto IL_0d4d;
													case 7:
														goto IL_0d64;
													case 23:
														goto IL_0d84;
													case 13:
														num16 = num14;
														goto IL_0ae1;
													case 21:
														num16 += 1;
														goto IL_0ae1;
													case 16:
														goto IL_0de7;
													case 26:
														num12 = boardData.data[num13].elements[num14].group;
														num15 = num13;
														goto IL_0d78;
													case 24:
														goto IL_0e52;
													case 12:
														goto IL_0f20;
														IL_0ae1:
														num = 11;
														continue;
														IL_0ec4:
														vector2_Int3 = vector2_Int4;
														chessBoardData3 = chessBoardData7;
														chessBoardData2 = chessBoardData8;
														list2 = list4;
														num = 5;
														continue;
														IL_0eec:
														chessSaveInfo2 = chessSaveInfo;
														chessBoardData5 = chessBoardData4;
														chessBoardData6 = chessBoardData;
														list3 = list;
														num = 0;
														continue;
														IL_0d78:
														num = 20;
														continue;
														IL_0e9c:
														num18 = num17;
														chessBoardData12 = chessBoardData11;
														chessBoardData10 = chessBoardData9;
														list6 = list5;
														num = 1;
														continue;
														IL_0f10:
														chessBoardData14 = chessBoardData13;
														list8 = list7;
														num = 15;
														continue;
													}
													if (num14 + vector2_Int2.y - ExprUtility.Xor((-2097817526), (-2097817525)) < boardData.size.y)
													{
														num = 26;
														continue;
													}
													goto IL_16c3;
													IL_0f20:
													enumerator = ChessData.GetEnumerator();
													try
													{
														while (true)
														{
															IL_10fe:
															num = 6;
															while (true)
															{
																switch (num)
																{
																case 7:
																	if (num19 < current3.pos.y + vector2_Int5.y)
																	{
																		num = 1;
																		continue;
																	}
																	goto IL_0fde;
																case 5:
																	num19 += 1;
																	goto IL_10d9;
																default:
																	current3 = enumerator.Current;
																	cChess3 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current3)).id));
																	if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess3)).Type)) == (cfg.Board.ECellType)(1))
																	{
																		num = 2;
																		continue;
																	}
																	goto IL_0fa5;
																case 12:
																	if (num20 < current3.pos.x + vector2_Int5.x)
																	{
																		num = 7;
																		continue;
																	}
																	goto IL_0fde;
																case 9:
																	num = ((num19 < num14 + vector2_Int2.y) ? 4 : 0);
																	continue;
																case 4:
																	if (num20 >= current3.pos.x)
																	{
																		num = 11;
																		continue;
																	}
																	goto IL_0fde;
																case 10:
																	if (num20 >= num13 + vector2_Int2.x)
																	{
																		goto IL_0fa5;
																	}
																	num = 8;
																	continue;
																case 0:
																	num20 += ExprUtility.Xor((-2097817526), (-2097817525));
																	goto IL_0fd2;
																case 8:
																	num19 = num14;
																	goto IL_10d9;
																case 11:
																	if (num19 >= current3.pos.y)
																	{
																		num = 12;
																		continue;
																	}
																	goto IL_0fde;
																case 2:
																	vector2_Int5 = new Vector2_Int(((cfg.Board.CChess)(cChess3)).SizeX, ((cfg.Board.CChess)(cChess3)).SizeY);
																	num20 = num13;
																	goto IL_0fd2;
																case 6:
																	if (enumerator.MoveNext())
																	{
																		num = 3;
																		continue;
																	}
																	goto end_IL_0f39;
																case 1:
																	{
																		flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
																		goto IL_0fde;
																	}
																	IL_0fd2:
																	num = 10;
																	continue;
																	IL_0fde:
																	num = 5;
																	continue;
																	IL_0fa5:
																	if (flag2)
																	{
																		break;
																	}
																	goto end_IL_0f39;
																	IL_10d9:
																	num = 9;
																	continue;
																}
																goto IL_10fe;
																continue;
																end_IL_0f39:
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
													if (flag2)
													{
														num = 8;
														goto IL_11d0;
													}
													goto IL_16c3;
													IL_0af9:
													if (num15 < num13 + vector2_Int2.x)
													{
														num = 13;
														continue;
													}
													goto IL_0e46;
													IL_0e46:
													if (flag2)
													{
														num = 12;
														continue;
													}
													goto IL_16c3;
													IL_0e52:
													flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
													if (num13 >= ExprUtility.Multiply((-1691519837), (0)))
													{
														num = 6;
														continue;
													}
													goto IL_16c3;
													IL_14e5:
													num = 20;
													goto IL_11d0;
													IL_0de7:
													flag2 = (byte)(0) != 0;
													goto IL_0c96;
													IL_0d64:
													if (num7 >= boardData.size.y)
													{
														num = 25;
														continue;
													}
													goto IL_06f0;
													IL_1282:
													num13 += 1;
													goto IL_14e5;
													IL_0d4d:
													if (num14 >= 0)
													{
														num = 4;
														continue;
													}
													goto IL_16c3;
													IL_0c9f:
													num = 24;
													continue;
													IL_0d3b:
													num14 = 0;
													goto IL_14d9;
													IL_0cb7:
													num13 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_14e5;
													IL_0c32:
													if (ExprUtility.Add((num13), (vector2_Int2.x)) - ExprUtility.Xor((-2097817526), (-2097817525)) < boardData.size.x)
													{
														num = 14;
														continue;
													}
													goto IL_16c3;
													IL_14d9:
													num = 5;
													goto IL_11d0;
													IL_0bf8:
													num = (BoardUtil.CanSetChess((List<RowData>)(boardData.data), (List<Vector2_Int>)(ReleaseList), (num15), (num16), (cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type), (num12)) ? 21 : 16);
													continue;
													IL_16c3:
													num = 7;
													goto IL_11d0;
													IL_11d0:
													while (true)
													{
														List<ChessBoardData> list17;
														ChessBoardData chessBoardData25;
														ChessBoardData chessBoardData27;
														int num25;
														List<ChessBoardData> list14;
														ChessBoardData chessBoardData20;
														List<ChessBoardData> list9;
														ChessBoardData chessBoardData15;
														ChessBoardData chessBoardData17;
														Vector2_Int vector2_Int6;
														List<ChessBoardData> list15;
														ChessBoardData chessBoardData21;
														ChessBoardData chessBoardData23;
														ChessSaveInfo chessSaveInfo3;
														List<ChessBoardData> list11;
														int num22;
														switch (num)
														{
														case 7:
															break;
														case 17:
															goto IL_1282;
														case 5:
															goto IL_12a3;
														case 10:
															if (num27 >= chessBoardData29.pos.y)
															{
																num = 1;
																continue;
															}
															goto IL_13ca;
														case 29:
															goto IL_12de;
														case 22:
															num21 = ExprUtility.Subtract((num21), (ExprUtility.Xor((-2097817526), (-2097817525))));
															goto IL_12ba;
														case 6:
															list17 = ChessData;
															chessBoardData25 = new ChessBoardData();
															chessBoardData27 = chessBoardData25;
															num25 = num11;
															if (TraceRt.On)
															{
																num26 = num25;
																chessBoardData28 = chessBoardData27;
																chessBoardData26 = chessBoardData25;
																list18 = list17;
																num = 16;
																continue;
															}
															goto IL_174e;
														case 13:
															list14 = list16;
															chessBoardData20 = chessBoardData22;
															chessBoardData24.info = chessSaveInfo4;
															if (TraceRt.On)
															{
																chessBoardData19 = chessBoardData20;
																list13 = list14;
																num = 3;
																continue;
															}
															goto IL_17c2;
														case 3:
															list14 = list13;
															chessBoardData20 = chessBoardData19;
															TraceRt.WS((ExprUtility.Multiply((1716570625), (384600519))));
															goto IL_17c2;
														case 25:
															if (num27 < ExprUtility.Add((chessBoardData29.pos.y), (vector2_Int8.y)))
															{
																num = 11;
																continue;
															}
															goto IL_13ca;
														case 28:
															num27 = ExprUtility.Add((num27), (ExprUtility.Xor((-2097817526), (-2097817525))));
															goto IL_1320;
														case 23:
															goto IL_1415;
														case 1:
															if (num24 < chessBoardData29.pos.x + vector2_Int8.x)
															{
																num = 25;
																continue;
															}
															goto IL_13ca;
														case 18:
															list9 = list18;
															chessBoardData15 = chessBoardData26;
															chessBoardData28.idx = num26;
															chessBoardData17 = chessBoardData15;
															vector2_Int6 = new Vector2_Int(num13, num14);
															if (TraceRt.On)
															{
																vector2_Int7 = vector2_Int6;
																chessBoardData18 = chessBoardData17;
																chessBoardData16 = chessBoardData15;
																list10 = list9;
																num = 4;
																continue;
															}
															goto IL_1776;
														case 27:
															goto IL_146f;
														case 15:
															flag3 = (byte)(0) != 0;
															vector2_Int8 = new Vector2_Int(((cfg.Board.CChess)(cChess4)).SizeX, ((cfg.Board.CChess)(cChess4)).SizeY);
															num24 = num13;
															goto IL_1463;
														case 20:
															goto IL_14c2;
														case 14:
															goto IL_14fd;
														case 26:
															if (num24 >= chessBoardData29.pos.x)
															{
																num = 10;
																continue;
															}
															goto IL_13ca;
														case 11:
															flag3 = (byte)(1) != 0;
															goto IL_13ca;
														case 9:
															list13.Add(chessBoardData19);
															return (byte)(1) != 0;
														case 30:
															list15 = list10;
															chessBoardData21 = chessBoardData16;
															chessBoardData18.pos = vector2_Int7;
															chessBoardData23 = chessBoardData21;
															chessSaveInfo3 = chessInfo;
															if (TraceRt.On)
															{
																chessSaveInfo4 = chessSaveInfo3;
																chessBoardData24 = chessBoardData23;
																chessBoardData22 = chessBoardData21;
																list16 = list15;
																num = 12;
																continue;
															}
															goto IL_179e;
														case 0:
															num27 = num14;
															goto IL_1320;
														case 16:
															list17 = list18;
															chessBoardData25 = chessBoardData26;
															chessBoardData27 = chessBoardData28;
															num25 = TraceRt.WI((num26), (ExprUtility.Multiply((-1360261295), (-164855737))));
															goto IL_174e;
														case 12:
															list15 = list16;
															chessBoardData21 = chessBoardData22;
															chessBoardData23 = chessBoardData24;
															chessSaveInfo3 = chessSaveInfo4;
															TraceRt.WS((487208678));
															goto IL_179e;
														case 19:
															goto IL_15eb;
														case 24:
															num24 += ExprUtility.Xor((-2097817526), (-2097817525));
															goto IL_1463;
														case 21:
															list11 = ChessData;
															num22 = num21;
															if (TraceRt.On)
															{
																num23 = num22;
																list12 = list11;
																num = 2;
																continue;
															}
															goto IL_172a;
														case 2:
															list11 = list12;
															num22 = num23;
															TraceRt.WS((169147516));
															goto IL_172a;
														case 4:
															list9 = list10;
															chessBoardData15 = chessBoardData16;
															chessBoardData17 = chessBoardData18;
															vector2_Int6 = vector2_Int7;
															TraceRt.WS((57404634));
															goto IL_1776;
														default:
															{
																num21 = ChessData.Count - ExprUtility.Xor((-2097817526), (-2097817525));
																goto IL_12ba;
															}
															IL_17c2:
															chessBoardData19 = chessBoardData20;
															list13 = list14;
															num = 9;
															continue;
															IL_172a:
															num23 = num22;
															list12 = list11;
															num = 23;
															continue;
															IL_179e:
															chessSaveInfo4 = chessSaveInfo3;
															chessBoardData24 = chessBoardData23;
															chessBoardData22 = chessBoardData21;
															list16 = list15;
															num = 13;
															continue;
															IL_13ca:
															num = 28;
															continue;
															IL_1463:
															num = 27;
															continue;
															IL_174e:
															num26 = num25;
															chessBoardData28 = chessBoardData27;
															chessBoardData26 = chessBoardData25;
															list18 = list17;
															num = 18;
															continue;
															IL_1776:
															vector2_Int7 = vector2_Int6;
															chessBoardData18 = chessBoardData17;
															chessBoardData16 = chessBoardData15;
															list10 = list9;
															num = 30;
															continue;
															IL_1320:
															num = 29;
															continue;
															IL_12ba:
															num = 14;
															continue;
														}
														break;
														IL_15eb:
														chessBoardData29 = ChessData[num21];
														cChess4 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(chessBoardData29)).id));
														if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess4)).Type)) != (cfg.Board.ECellType)(1))
														{
															num = 15;
															continue;
														}
														goto IL_15d3;
														IL_12a3:
														if (num14 >= boardData.size.y)
														{
															num = 17;
															continue;
														}
														goto IL_0c9f;
														IL_14fd:
														num = ((num21 >= 0) ? 19 : 6);
														continue;
														IL_12de:
														num = ((num27 < num14 + vector2_Int2.y) ? 26 : 24);
														continue;
														IL_1415:
														list12.RemoveAt(num23);
														goto IL_15d3;
														IL_146f:
														if (num24 >= num13 + vector2_Int2.x)
														{
															if (flag3)
															{
																num = 21;
																continue;
															}
															goto IL_15d3;
														}
														num = 0;
														continue;
														IL_15d3:
														num = 22;
													}
													num14 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_14d9;
													IL_0b6a:
													if (num5 >= boardData.size.x)
													{
														num = 10;
														continue;
													}
													goto IL_044d;
													IL_14c2:
													if (num13 < boardData.size.x)
													{
														num = 19;
														continue;
													}
													goto end_IL_03ab;
													IL_0b40:
													if (num16 >= num14 + vector2_Int2.y)
													{
														goto IL_0c96;
													}
													num = 8;
													continue;
													IL_0c96:
													if (flag2)
													{
														num = 3;
														continue;
													}
													goto IL_0e46;
													continue;
													end_IL_09c9:
													break;
												}
												num5 = ExprUtility.Add((num5), (1));
												goto IL_0ddb;
												IL_06ae:
												num = 5;
												break;
												IL_0d84:
												num7 += 1;
												goto IL_0aed;
											}
											continue;
											end_IL_03ab:
											break;
										}
										break;
									}
									IL_011b:
									num = 0;
									continue;
									IL_01be:
									num30 = num29;
									hashSet5 = hashSet4;
									num = 4;
									continue;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_1813;
					}
					IL_1813:
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				break;
				IL_00c3:
				num = 2;
			}
			TraceRt.E0((29185255));
			goto IL_00b7;
		}

		static BoardInfo()
		{
			BoardInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2479_default;
			__obf_state_2479_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BoardInfo[]>)(new ArrayFormatter<BoardInfo>()));
				goto IL_00ac;
			__obf_state_2479_10:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2479_9;
				}
				return;
			__obf_state_2479_11:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, CharacterBuildInfo>>())
				{
					goto __obf_state_2479_8;
				}
				goto IL_0181;
			__obf_state_2479_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2479_default:
				if (!MemoryPackFormatterProvider.IsRegistered<BoardInfo>())
				{
					goto __obf_state_2479_5;
				}
				goto IL_0122;
			__obf_state_2479_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, CharacterBuildInfo>>)(new DictionaryFormatter<int, CharacterBuildInfo>()));
				goto IL_0181;
			__obf_state_2479_3:
				if (!MemoryPackFormatterProvider.IsRegistered<BoardInfo[]>())
				{
					goto __obf_state_2479_1;
				}
				goto IL_00ac;
			__obf_state_2479_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<Vector2_Int>>)(new ListFormatter<Vector2_Int>()));
				goto IL_0096;
			__obf_state_2479_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ChessBoardData>>)(new ListFormatter<ChessBoardData>()));
				goto IL_00a1;
			__obf_state_2479_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<Vector2_Int>>())
				{
					goto __obf_state_2479_4;
				}
				goto IL_0096;
			__obf_state_2479_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BoardInfo>)(new BoardInfoFormatter()));
				goto IL_0122;
			__obf_state_2479_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<ChessBoardData>>())
					{
						goto __obf_state_2479_7;
					}
					goto IL_00a1;
				}
			IL_0181:
				goto __obf_state_2479_10;
			IL_00a1:
				goto __obf_state_2479_6;
			IL_0096:
				goto __obf_state_2479_11;
			IL_00ac:
				goto __obf_state_2479_2;
			IL_0122:
				goto __obf_state_2479_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BoardInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.boardID);
			ListFormatter.SerializePackable(ref writer, value.ChessData);
			ListFormatter.SerializePackable(ref writer, value.ReleaseList);
			writer.WriteValue(in value.characterBuildData);
			writer.WriteValue(in value.FeatureList);
			writer.WriteValue(in value.TacticList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BoardInfo? value)
		{
			int num = 7;
			int num3 = default;
			List<ChessBoardData> chessData = default;
			List<Vector2_Int> releaseList = default;
			Dictionary<int, CharacterBuildInfo> dictionary = default;
			List<int> featureList = default;
			List<int> tacticList = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					num = ((value == null) ? 11 : 38);
					break;
				case 38:
					num3 = value.boardID;
					chessData = value.ChessData;
					releaseList = value.ReleaseList;
					dictionary = value.characterBuildData;
					featureList = value.FeatureList;
					tacticList = value.TacticList;
					goto IL_01f3;
				case 4:
					value.boardID = num3;
					value.ChessData = chessData;
					value.ReleaseList = releaseList;
					value.characterBuildData = dictionary;
					value.FeatureList = featureList;
					value.TacticList = tacticList;
					return;
				case 41:
					value.TacticList = tacticList;
					return;
				case 20:
					value.boardID = num3;
					goto IL_054c;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref tacticList);
					_ = 6;
					goto IL_049c;
				case 45:
					value.ChessData = chessData;
					goto IL_03ed;
				case 5:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_06f2;
				case 23:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 36:
					value.characterBuildData = dictionary;
					goto IL_04db;
				case 24:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 1:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_04b4;
				case 11:
					num3 = 0;
					chessData = null;
					releaseList = null;
					dictionary = null;
					featureList = null;
					tacticList = null;
					goto IL_01f3;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					chessData = ListFormatter.DeserializePackable<ChessBoardData>(ref reader);
					releaseList = ListFormatter.DeserializePackable<Vector2_Int>(ref reader);
					dictionary = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, CharacterBuildInfo>>();
					featureList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					tacticList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_0666;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						break;
					}
					goto IL_049c;
				case 6:
					value.FeatureList = featureList;
					goto IL_06c4;
				case 43:
					value.TacticList = tacticList;
					return;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(BoardInfo)), ((b2)), ((b)));
					return;
				case 2:
					b2 = (byte)num2;
					num = ((b == b2) ? 33 : 32);
					break;
				case 12:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0169;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_049c;
				case 19:
					value.characterBuildData = dictionary;
					goto IL_0254;
				case 32:
					num = ((b > b2) ? 42 : 39);
					break;
				case 31:
					value.ChessData = chessData;
					goto IL_04b4;
				case 47:
					value.ReleaseList = releaseList;
					goto IL_026c;
				case 16:
					if (value != null)
					{
						goto IL_0431;
					}
					goto IL_0666;
				case 33:
					num = ((value != null) ? 26 : 48);
					break;
				case 21:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0462;
				case 27:
					value = null;
					return;
				case 49:
					value = new BoardInfo();
					num = ((!MemoryPackSerializer.release) ? 12 : 8);
					break;
				case 3:
					value.FeatureList = featureList;
					goto IL_06f2;
				case 26:
					num3 = value.boardID;
					chessData = value.ChessData;
					releaseList = value.ReleaseList;
					dictionary = value.characterBuildData;
					featureList = value.FeatureList;
					tacticList = value.TacticList;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					ListFormatter.DeserializePackable(ref reader, ref chessData);
					ListFormatter.DeserializePackable(ref reader, ref releaseList);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref featureList);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref tacticList);
					goto IL_0431;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref featureList);
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_049c;
				case 10:
					value.boardID = num3;
					goto IL_0169;
				case 15:
					ListFormatter.DeserializePackable(ref reader, ref releaseList);
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_049c;
				case 9:
					ListFormatter.DeserializePackable(ref reader, ref chessData);
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_049c;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref featureList);
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_049c;
				case 22:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_06c4;
				case 30:
					value.ReleaseList = releaseList;
					goto IL_0462;
				case 14:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0254;
				case 18:
					ListFormatter.DeserializePackable(ref reader, ref chessData);
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_049c;
				case 8:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_054c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 2;
					}
					else
					{
						num = 27;
					}
					break;
				case 34:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_04db;
				case 28:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_026c;
				case 13:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_03ed;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref tacticList);
					if (b != 6)
					{
					}
					goto IL_049c;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_049c;
				case 29:
					ListFormatter.DeserializePackable(ref reader, ref releaseList);
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_049c;
				case 35:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
						if (b != 4)
						{
							num = 17;
							break;
						}
						goto IL_049c;
					}
					IL_054c:
					num = 13;
					break;
					IL_06c4:
					num = 24;
					break;
					IL_0666:
					num = 49;
					break;
					IL_04b4:
					num = 21;
					break;
					IL_01f3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 0 : 25);
						break;
					}
					goto IL_049c;
					IL_04db:
					num = 22;
					break;
					IL_0462:
					num = 14;
					break;
					IL_049c:
					num = 16;
					break;
					IL_06f2:
					num = 23;
					break;
					IL_0431:
					num = 4;
					break;
					IL_026c:
					num = 34;
					break;
					IL_03ed:
					num = 28;
					break;
					IL_0254:
					num = 5;
					break;
					IL_0169:
					num = 1;
					break;
				}
			}
		}
	}
}
