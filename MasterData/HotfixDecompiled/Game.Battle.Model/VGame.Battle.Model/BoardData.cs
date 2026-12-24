namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class BoardData : IMemoryPackable<BoardData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BoardDataFormatter : MemoryPackFormatter<BoardData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BoardData value)
			{
				BoardData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BoardData value)
			{
				BoardData.Deserialize(ref reader, ref value);
			}
		}

		public static string jsonRootPath;

		public static string NetWorkJsonRootPath;

		private static readonly Dictionary<string, BoardData> templates;

		[fsSerializeAs("size")]
		[MemoryPackOrder(0)]
		public Vector2_Int size;

		[fsSerializeAs("data")]
		[MemoryPackOrder(1)]
		public List<RowData> data;

		[NonSerialized]
		[MemoryPackIgnore]
		public int BoardID;

		[NonSerialized]
		[MemoryPackIgnore]
		public int BoardIdx;

		[NonSerialized]
		[MemoryPackIgnore]
		public List<Vector2_Int> ReleaseList;

		[NonSerialized]
		[MemoryPackIgnore]
		public List<ChessBoardData> ChessData;

		[NonSerialized]
		[MemoryPackIgnore]
		public Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> backUpChessList;

		[NonSerialized]
		[MemoryPackIgnore]
		public List<int> FeatureList;

		[NonSerialized]
		[MemoryPackIgnore]
		public List<int> TacticList;

		[NonSerialized]
		[MemoryPackIgnore]
		public TeamSaveData parent;

		[MemoryPackConstructor]
		public BoardData()
		{
			data = new List<RowData>();
			ReleaseList = new List<Vector2_Int>();
			ChessData = new List<ChessBoardData>();
			backUpChessList = new Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>>();
			FeatureList = new List<int>();
			TacticList = new List<int>();
			base..ctor();
		}

		public BoardData(BoardData other)
		{
			switch (0)
			{
			default:
			{
				data = new List<RowData>();
				ReleaseList = new List<Vector2_Int>();
				ChessData = new List<ChessBoardData>();
				backUpChessList = new Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>>();
				FeatureList = new List<int>();
				TacticList = new List<int>();
				base..ctor();
				size = other.size;
				List<RowData>.Enumerator enumerator = other.data.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						RowData current = enumerator.Current;
						data.Add(new RowData(current));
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
			}
		}

		public void DeepCopy(BoardData other)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_008e;
			IL_008e:
			num = 1;
			goto IL_0009;
			IL_0009:
			BoardData boardData7 = default;
			Vector2_Int vector2_Int = default;
			List<RowData> list = default;
			RowData rowData2 = default;
			List<RowData> list3 = default;
			BoardData boardData5 = default;
			int num6 = default;
			List<Vector2_Int> list26 = default;
			List<Vector2_Int> list29 = default;
			List<Vector2_Int> list30 = default;
			List<ChessBoardData> list4 = default;
			BoardData boardData3 = default;
			int num4 = default;
			ChessBoardData chessBoardData2 = default;
			List<ChessBoardData> list6 = default;
			Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary = default;
			Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary3 = default;
			int num3 = default;
			List<ChessSaveInfo> list12 = default;
			KeyValuePair<cfg.Board.ECellType, List<ChessSaveInfo>> current2 = default;
			List<ChessSaveInfo> list10 = default;
			List<ChessSaveInfo> list8 = default;
			List<int> list23 = default;
			List<int> list19 = default;
			List<int> list21 = default;
			List<int> list13 = default;
			List<int> list17 = default;
			List<int> list16 = default;
			TeamSaveData teamSaveData = default;
			BoardData boardData = default;
			while (true)
			{
				List<RowData> list32;
				BoardData boardData8;
				Vector2_Int vector2_Int2;
				switch (num)
				{
				case 2:
					boardData7.size = vector2_Int;
					list32 = data;
					if (TraceRt.On)
					{
						list = list32;
						num = 4;
						continue;
					}
					goto IL_00e7;
				case 1:
					boardData8 = this;
					vector2_Int2 = other.size;
					if (TraceRt.On)
					{
						vector2_Int = vector2_Int2;
						boardData7 = boardData8;
						num = 5;
						continue;
					}
					goto IL_00c9;
				case 5:
					boardData8 = boardData7;
					vector2_Int2 = vector2_Int;
					TraceRt.WS((291191419));
					goto IL_00c9;
				case 4:
					list32 = list;
					TraceRt.WS((480710474));
					goto IL_00e7;
				case 0:
					{
						list.Clear();
						List<RowData>.Enumerator enumerator = other.data.GetEnumerator();
						try
						{
							while (true)
							{
								IL_015d:
								num = 3;
								while (true)
								{
									List<RowData> list2;
									RowData rowData;
									switch (num)
									{
									default:
									{
										RowData current = enumerator.Current;
										list2 = data;
										rowData = new RowData(current);
										if (TraceRt.On)
										{
											rowData2 = rowData;
											list3 = list2;
											num = 2;
											continue;
										}
										break;
									}
									case 0:
										goto IL_0147;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0111;
										}
										num = 1;
										continue;
									case 2:
										list2 = list3;
										rowData = rowData2;
										TraceRt.WS((361563525));
										break;
									}
									rowData2 = rowData;
									list3 = list2;
									num = 0;
									continue;
									IL_0147:
									list3.Add(rowData2);
									goto IL_015d;
									continue;
									end_IL_0111:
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
							List<Vector2_Int> list25;
							List<Vector2_Int> list27;
							List<Vector2_Int> list28;
							List<ChessBoardData> list31;
							BoardData boardData6;
							int num7;
							BoardData boardData4;
							int num5;
							switch (num)
							{
							case 0:
								boardData5.BoardIdx = num6;
								list25 = ReleaseList;
								if (TraceRt.On)
								{
									list26 = list25;
									num = 5;
									break;
								}
								goto IL_038b;
							case 6:
								list26.Clear();
								list27 = ReleaseList;
								list28 = other.ReleaseList;
								if (TraceRt.On)
								{
									list29 = list28;
									list30 = list27;
									num = 9;
									break;
								}
								goto IL_03a9;
							case 5:
								list25 = list26;
								TraceRt.WS((67151777));
								goto IL_038b;
							case 8:
								list31 = list4;
								TraceRt.WS((ExprUtility.Xor((-2056410456), (-1879508601))));
								goto IL_03c7;
							case 3:
								boardData6 = boardData3;
								num7 = TraceRt.WI((num4), (384930224));
								goto IL_034d;
							default:
								boardData6 = this;
								num7 = other.BoardID;
								if (TraceRt.On)
								{
									num4 = num7;
									boardData3 = boardData6;
									num = 3;
									break;
								}
								goto IL_034d;
							case 4:
								boardData4 = boardData5;
								num5 = TraceRt.WI((num6), (365449474));
								goto IL_036d;
							case 1:
								boardData3.BoardID = num4;
								boardData4 = this;
								num5 = other.BoardIdx;
								if (TraceRt.On)
								{
									num6 = num5;
									boardData5 = boardData4;
									num = 4;
									break;
								}
								goto IL_036d;
							case 10:
								list30.AddRange(list29);
								list31 = ChessData;
								if (TraceRt.On)
								{
									list4 = list31;
									num = 8;
									break;
								}
								goto IL_03c7;
							case 9:
								list27 = list30;
								list28 = list29;
								TraceRt.WS((344479895));
								goto IL_03a9;
							case 7:
								{
									list4.Clear();
									List<ChessBoardData>.Enumerator enumerator2 = other.ChessData.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0432:
											num = 0;
											while (true)
											{
												List<ChessBoardData> list5;
												ChessBoardData chessBoardData;
												switch (num)
												{
												default:
												{
													ChessBoardData chessBoardData3 = new ChessBoardData(enumerator2.Current);
													list5 = ChessData;
													chessBoardData = chessBoardData3;
													if (TraceRt.On)
													{
														chessBoardData2 = chessBoardData;
														list6 = list5;
														num = 1;
														continue;
													}
													break;
												}
												case 0:
													if (enumerator2.MoveNext())
													{
														num = 3;
														continue;
													}
													goto end_IL_03f1;
												case 2:
													goto IL_0446;
												case 1:
													list5 = list6;
													chessBoardData = chessBoardData2;
													TraceRt.WS((127493250));
													break;
												}
												chessBoardData2 = chessBoardData;
												list6 = list5;
												num = 2;
												continue;
												IL_0446:
												list6.Add(chessBoardData2);
												goto IL_0432;
												continue;
												end_IL_03f1:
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
										Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary4;
										switch (num)
										{
										default:
											dictionary4 = backUpChessList;
											if (TraceRt.On)
											{
												dictionary = dictionary4;
												num = 1;
												break;
											}
											goto IL_050b;
										case 1:
											dictionary4 = dictionary;
											TraceRt.WS((61189338));
											goto IL_050b;
										case 2:
											{
												dictionary.Clear();
												Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>>.Enumerator enumerator3 = other.backUpChessList.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0554:
														num = 2;
														while (true)
														{
															List<ChessSaveInfo> list7;
															List<ChessSaveInfo> list9;
															Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary2;
															int num2;
															List<ChessSaveInfo> list11;
															switch (num)
															{
															case 0:
																dictionary3[(cfg.Board.ECellType)num3] = list12;
																list7 = backUpChessList[current2.Key];
																list9 = current2.Value;
																if (TraceRt.On)
																{
																	list10 = list9;
																	list8 = list7;
																	num = 5;
																	continue;
																}
																break;
															case 2:
																if (enumerator3.MoveNext())
																{
																	num = 4;
																	continue;
																}
																goto end_IL_0533;
															default:
																current2 = enumerator3.Current;
																dictionary2 = backUpChessList;
																num2 = (int)current2.Key;
																list11 = new List<ChessSaveInfo>();
																if (TraceRt.On)
																{
																	list12 = list11;
																	num3 = num2;
																	dictionary3 = dictionary2;
																	num = 3;
																	continue;
																}
																goto IL_0628;
															case 3:
																dictionary2 = dictionary3;
																num2 = num3;
																list11 = list12;
																TraceRt.WS((ExprUtility.Multiply((1523000391), (-2081556516))));
																goto IL_0628;
															case 1:
																goto IL_05f3;
															case 5:
																{
																	list7 = list8;
																	list9 = list10;
																	TraceRt.WS((76902328));
																	break;
																}
																IL_0628:
																list12 = list11;
																num3 = num2;
																dictionary3 = dictionary2;
																num = 0;
																continue;
															}
															list10 = list9;
															list8 = list7;
															num = 1;
															continue;
															IL_05f3:
															list8.AddRange(list10);
															goto IL_0554;
															continue;
															end_IL_0533:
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
												num = 8;
												while (true)
												{
													List<int> list24;
													List<int> list18;
													List<int> list20;
													List<int> list22;
													BoardData boardData2;
													TeamSaveData teamSaveData2;
													List<int> list14;
													List<int> list15;
													switch (num)
													{
													default:
														list24 = FeatureList;
														if (TraceRt.On)
														{
															list23 = list24;
															num = 5;
															break;
														}
														goto IL_0809;
													case 2:
														list18 = list19;
														list20 = list21;
														TraceRt.WS((169355021));
														goto IL_0827;
													case 5:
														list24 = list23;
														TraceRt.WS((ExprUtility.Add((-831407754), (1017407671))));
														goto IL_0809;
													case 0:
														list19.AddRange(list21);
														list22 = TacticList;
														if (TraceRt.On)
														{
															list13 = list22;
															num = 1;
															break;
														}
														goto IL_0845;
													case 7:
														list23.Clear();
														list18 = FeatureList;
														list20 = other.FeatureList;
														if (TraceRt.On)
														{
															list21 = list20;
															list19 = list18;
															num = 2;
															break;
														}
														goto IL_0827;
													case 6:
														list17.AddRange(list16);
														boardData2 = this;
														teamSaveData2 = other.parent;
														if (TraceRt.On)
														{
															teamSaveData = teamSaveData2;
															boardData = boardData2;
															num = 4;
															break;
														}
														goto IL_0883;
													case 1:
														list22 = list13;
														TraceRt.WS((530756855));
														goto IL_0845;
													case 4:
														boardData2 = boardData;
														teamSaveData2 = teamSaveData;
														TraceRt.WO((teamSaveData2), (199688999));
														goto IL_0883;
													case 3:
														list14 = list17;
														list15 = list16;
														TraceRt.WS((ExprUtility.Add((-656791352), (1025469319))));
														goto IL_0863;
													case 9:
														list13.Clear();
														list14 = TacticList;
														list15 = other.TacticList;
														if (TraceRt.On)
														{
															list16 = list15;
															list17 = list14;
															num = 3;
															break;
														}
														goto IL_0863;
													case 10:
														{
															boardData.parent = teamSaveData;
															return;
														}
														IL_0863:
														list16 = list15;
														list17 = list14;
														num = 6;
														break;
														IL_0827:
														list21 = list20;
														list19 = list18;
														num = 0;
														break;
														IL_0883:
														teamSaveData = teamSaveData2;
														boardData = boardData2;
														num = 10;
														break;
														IL_0809:
														list23 = list24;
														num = 7;
														break;
														IL_0845:
														list13 = list22;
														num = 9;
														break;
													}
												}
											}
											IL_050b:
											dictionary = dictionary4;
											num = 2;
											break;
										}
									}
								}
								IL_038b:
								list26 = list25;
								num = 6;
								break;
								IL_03a9:
								list29 = list28;
								list30 = list27;
								num = 10;
								break;
								IL_036d:
								num6 = num5;
								boardData5 = boardData4;
								num = 0;
								break;
								IL_034d:
								num4 = num7;
								boardData3 = boardData6;
								num = 1;
								break;
								IL_03c7:
								list4 = list31;
								num = 7;
								break;
							}
						}
					}
					IL_00c9:
					vector2_Int = vector2_Int2;
					boardData7 = boardData8;
					num = 2;
					continue;
					IL_00e7:
					list = list32;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((298848970));
			goto IL_008e;
		}

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00c3;
			IL_00c3:
			num = 7;
			goto IL_0008;
			IL_0008:
			List<ChessBoardData> list6 = default;
			Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary = default;
			List<RowData> list = default;
			List<Vector2_Int> list3 = default;
			while (true)
			{
				Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary2;
				List<RowData> list4;
				List<ChessBoardData> list5;
				List<Vector2_Int> list2;
				switch (num)
				{
				case 2:
					list6.Clear();
					dictionary2 = backUpChessList;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 0;
						continue;
					}
					goto IL_0176;
				case 1:
					list4 = list;
					TraceRt.WS((21415226));
					goto IL_012d;
				case 6:
					list5 = list6;
					TraceRt.WS((533728772));
					goto IL_015d;
				case 9:
					list2 = list3;
					TraceRt.WS((515940605));
					goto IL_0145;
				case 7:
					list4 = data;
					if (TraceRt.On)
					{
						list = list4;
						num = 1;
						continue;
					}
					goto IL_012d;
				case 5:
					list3.Clear();
					list5 = ChessData;
					if (TraceRt.On)
					{
						list6 = list5;
						num = 6;
						continue;
					}
					goto IL_015d;
				case 0:
					dictionary2 = dictionary;
					TraceRt.WS((492557394));
					goto IL_0176;
				case 8:
					list.Clear();
					list2 = ReleaseList;
					if (TraceRt.On)
					{
						list3 = list2;
						num = 9;
						continue;
					}
					goto IL_0145;
				case 4:
					{
						dictionary.Clear();
						return;
					}
					IL_012d:
					list = list4;
					num = 8;
					continue;
					IL_0176:
					dictionary = dictionary2;
					num = 4;
					continue;
					IL_0145:
					list3 = list2;
					num = 5;
					continue;
					IL_015d:
					list6 = list5;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((151383889));
			goto IL_00c3;
		}

		public void WriteToJson(string fileName)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((493272002));
			}
		}

		public static string GetConfLoadPath(string fileName)
		{
			return PathUtil.GetBoardPath((string)(fileName));
		}

		public static BoardData LoadData(string fileName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 4;
			goto IL_0008;
			IL_0008:
			BoardData value = default;
			BoardData boardData2 = default;
			object obj2 = default;
			Dictionary<string, BoardData> dictionary2 = default;
			while (true)
			{
				Dictionary<string, BoardData> dictionary;
				object obj;
				BoardData boardData;
				switch (num)
				{
				case 2:
					dictionary = templates;
					obj = fileName;
					boardData = value;
					if (TraceRt.On)
					{
						boardData2 = boardData;
						obj2 = obj;
						dictionary2 = dictionary;
						num = 1;
						continue;
					}
					goto IL_00ea;
				case 1:
					dictionary = dictionary2;
					obj = obj2;
					boardData = boardData2;
					TraceRt.WS((158732784));
					goto IL_00ea;
				case 4:
					if (!templates.TryGetValue(fileName, out value))
					{
						num = 5;
						continue;
					}
					goto IL_0087;
				case 3:
					dictionary2[(string)obj2] = boardData2;
					goto IL_0087;
				case 5:
					value = BoardData.LoadTemplate((string)(fileName));
					if (value != null)
					{
						num = 2;
						continue;
					}
					return null;
				case 0:
					{
						return new BoardData(value);
					}
					IL_00ea:
					boardData2 = boardData;
					obj2 = obj;
					dictionary2 = dictionary;
					num = 3;
					continue;
					IL_0087:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((223699280));
			goto IL_002c;
		}

		private static BoardData LoadTemplate(string fileName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return SerializeHelper.Deserialize<BoardData>((string)(BoardData.GetConfLoadPath((string)(fileName))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			}
			TraceRt.E0((311268830));
			goto IL_002f;
		}

		public void LoadDataToCurData(string fileName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0098;
			IL_0098:
			num = 6;
			goto IL_000b;
			IL_000b:
			List<RowData> list = default;
			List<RowData> list2 = default;
			BoardData boardData2 = default;
			BoardData boardData3 = default;
			Vector2_Int vector2_Int2 = default;
			while (true)
			{
				List<RowData> list4;
				List<RowData> list3;
				BoardData boardData;
				Vector2_Int vector2_Int;
				switch (num)
				{
				case 4:
					list4 = list;
					list3 = list2;
					TraceRt.WS((ExprUtility.Add((184396550), (192076119))));
					goto IL_011d;
				case 6:
					((BoardData)(this)).Clear();
					boardData2 = BoardData.LoadData((string)(fileName));
					if (boardData2 == null)
					{
						return;
					}
					num = 2;
					continue;
				case 5:
					boardData3.size = vector2_Int2;
					list4 = data;
					list3 = boardData2.data;
					if (TraceRt.On)
					{
						list2 = list3;
						list = list4;
						num = 4;
						continue;
					}
					goto IL_011d;
				case 3:
					boardData = boardData3;
					vector2_Int = vector2_Int2;
					TraceRt.WS((353756203));
					goto IL_0101;
				case 2:
					boardData = this;
					vector2_Int = boardData2.size;
					if (TraceRt.On)
					{
						vector2_Int2 = vector2_Int;
						boardData3 = boardData;
						num = 3;
						continue;
					}
					goto IL_0101;
				case 1:
					{
						list.AddRange(list2);
						return;
					}
					IL_011d:
					list2 = list3;
					list = list4;
					num = 1;
					continue;
					IL_0101:
					vector2_Int2 = vector2_Int;
					boardData3 = boardData;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((148587585));
			goto IL_0098;
		}

		[LogTrackIgnore]
		public static void GetAllFiles(List<string> ret)
		{
			string[] files = default;
			int num2 = default;
						goto __obf_state_2471_default;
			__obf_state_2471_0:
				{
					string path = files[num2];
					ret.Add(Path.GetFileNameWithoutExtension(path));
					num2 += 1;
					goto IL_0077;
				}
			__obf_state_2471_default:
				ret.Clear();
				files = Directory.GetFiles(jsonRootPath, "*.json");
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0077;
			__obf_state_2471_2:
				{
					if (num2 < files.Length)
					{
						goto __obf_state_2471_0;
					}
					return;
				}
			IL_0077:
				goto __obf_state_2471_2;


		}

		public void Set(List<RowData> Scr)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00cf;
			IL_00cf:
			num = 5;
			goto IL_000b;
			IL_000b:
			RowData rowData = default;
			List<CellData> list3 = default;
			int num2 = default;
			int num3 = default;
			RowData rowData2 = default;
			List<RowData> list7 = default;
			List<CellData> list2 = default;
			CellData cellData2 = default;
			List<RowData> list5 = default;
			while (true)
			{
				List<CellData> list6;
				List<RowData> list8;
				RowData rowData3;
				List<CellData> list;
				CellData cellData;
				List<RowData> list4;
				switch (num)
				{
				case 9:
					rowData = new RowData();
					list6 = rowData.elements;
					if (TraceRt.On)
					{
						list3 = list6;
						num = 11;
						continue;
					}
					goto IL_028a;
				case 11:
					list6 = list3;
					TraceRt.WS((159625076));
					goto IL_028a;
				case 4:
					num = ((num2 < Scr[num3].elements.Count) ? 2 : 0);
					continue;
				case 0:
					list8 = data;
					rowData3 = rowData;
					if (TraceRt.On)
					{
						rowData2 = rowData3;
						list7 = list8;
						num = 14;
						continue;
					}
					goto IL_02c4;
				case 14:
					list8 = list7;
					rowData3 = rowData2;
					TraceRt.WS((ExprUtility.Xor((-99988080), (-477243609))));
					goto IL_02c4;
				case 7:
					list2.Add(cellData2);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_014a;
				case 2:
					list = rowData.elements;
					cellData = Scr[num3].elements[num2];
					if (TraceRt.On)
					{
						cellData2 = cellData;
						list2 = list;
						num = 8;
						continue;
					}
					goto IL_02a6;
				case 10:
					list4 = list5;
					TraceRt.WS((ExprUtility.Add((1089807172), (-1079672793))));
					goto IL_0270;
				case 6:
					list7.Add(rowData2);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0211;
				case 13:
					list5.Clear();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0211;
				case 1:
					if (num3 >= Scr.Count)
					{
						return;
					}
					num = 9;
					continue;
				case 5:
					list4 = data;
					if (TraceRt.On)
					{
						list5 = list4;
						num = 10;
						continue;
					}
					goto IL_0270;
				case 12:
					list3.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014a;
				case 8:
					{
						list = list2;
						cellData = cellData2;
						TraceRt.WS((455586341));
						goto IL_02a6;
					}
					IL_0211:
					num = 1;
					continue;
					IL_0270:
					list5 = list4;
					num = 13;
					continue;
					IL_028a:
					list3 = list6;
					num = 12;
					continue;
					IL_02a6:
					cellData2 = cellData;
					list2 = list;
					num = 7;
					continue;
					IL_014a:
					num = 4;
					continue;
					IL_02c4:
					rowData2 = rowData3;
					list7 = list8;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((365080599));
			goto IL_00cf;
		}

		public void GetAllCharacterList(Dictionary<int, ChessSaveInfo> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			Dictionary<int, ChessSaveInfo> dictionary = default;
			ChessBoardData current = default;
			Dictionary<int, ChessSaveInfo> dictionary3 = default;
			int num3 = default;
			ChessSaveInfo chessSaveInfo2 = default;
			while (true)
			{
				Dictionary<int, ChessSaveInfo> dictionary4;
				switch (num)
				{
				case 2:
					dictionary4 = ret;
					if (TraceRt.On)
					{
						dictionary = dictionary4;
						num = 1;
						continue;
					}
					goto IL_007c;
				case 1:
					dictionary4 = dictionary;
					TraceRt.WS((37242660));
					goto IL_007c;
				case 3:
					{
						dictionary.Clear();
						List<ChessBoardData>.Enumerator enumerator = ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									Dictionary<int, ChessSaveInfo> dictionary2;
									int num2;
									ChessSaveInfo chessSaveInfo;
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current)).id)))).Type)) == (cfg.Board.ECellType)(1))
										{
											num = 4;
											continue;
										}
										break;
									case 0:
										dictionary3.Add(num3, chessSaveInfo2);
										break;
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 3;
										continue;
									case 4:
										dictionary2 = ret;
										num2 = current.idx;
										chessSaveInfo = current.info;
										if (TraceRt.On)
										{
											chessSaveInfo2 = chessSaveInfo;
											num3 = num2;
											dictionary3 = dictionary2;
											num = 2;
											continue;
										}
										goto IL_0188;
									case 2:
										{
											dictionary2 = dictionary3;
											num2 = num3;
											chessSaveInfo = chessSaveInfo2;
											TraceRt.WS((438065352));
											goto IL_0188;
										}
										IL_0188:
										chessSaveInfo2 = chessSaveInfo;
										num3 = num2;
										dictionary3 = dictionary2;
										num = 0;
										continue;
									}
									break;
								}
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
					IL_007c:
					dictionary = dictionary4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((222809266));
			goto IL_0020;
		}

		public int GetChessCntOnBoard()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				int num2 = 0;
				List<ChessBoardData>.Enumerator enumerator = ChessData.GetEnumerator();
				try
				{
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								num2 = ExprUtility.Add((num2), (1));
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return num2;
							default:
							{
								ChessBoardData current = enumerator.Current;
								if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current)).id)))).Type)) == (cfg.Board.ECellType)(1))
								{
									num = 1;
									continue;
								}
								break;
							}
							}
							break;
						}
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
			}
			TraceRt.E0((199199686));
			goto IL_003a;
		}

		public unsafe bool CheckCharactersForceOnStage(TeamExtraBuildData data, out cfg.ip_character.CIPCharacter missingRequiredCharacter)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				missingRequiredCharacter = null;
				HashSet<int> hashSet = default;
				PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out hashSet);
				try
				{
					switch (0)
					{
					default:
					{
						int num2 = 0;
						Dictionary<int, CharacterExtraBuildData>.ValueCollection.Enumerator enumerator = data.data.Values.GetEnumerator();
						try
						{
							int num3 = default;
							CharacterExtraBuildData current = default;
							bool flag = default;
							cfg.ip_character.CIPCharacter cIPCharacter = default;
							while (true)
							{
								IL_0224:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a3;
										}
										num = 6;
										continue;
									case 1:
										return (byte)(0) != 0;
									case 9:
										if (num3 >= ChessData.Count)
										{
											goto IL_0114;
										}
										num = 13;
										continue;
									case 14:
										if (current.OnStageState == (EOnStageState)2 && flag)
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current.OnStageState != (EOnStageState)ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 5;
											continue;
										}
										goto IL_01de;
									case 12:
										num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
										if (num2 <= 3 && !flag)
										{
											num = 4;
											continue;
										}
										break;
									case 5:
										if (current.OnStageState != (EOnStageState)2)
										{
											break;
										}
										goto IL_01de;
									case 3:
										flag = (byte)(1) != 0;
										goto IL_0114;
									case 10:
									{
										int ipid = current.ipid;
										cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(ipid));
										if (cIPCharacter != null)
										{
											num = 0;
											continue;
										}
										break;
									}
									case 13:
										num = ((((ChessBoardData)(ChessData[num3])).id != ((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID) ? 11 : 3);
										continue;
									case 0:
										if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID != 0)
										{
											num = 7;
											continue;
										}
										break;
									case 11:
										num3 = ExprUtility.Add((num3), (1));
										goto IL_011d;
									case 7:
										flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										num3 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_011d;
									case 4:
										missingRequiredCharacter = cIPCharacter;
										return (byte)(0) != 0;
									case 8:
										{
											num = ((current.OnStageState != (EOnStageState)(1)) ? 14 : 12);
											continue;
										}
										IL_011d:
										num = 9;
										continue;
										IL_0114:
										num = 8;
										continue;
										IL_01de:
										num = 10;
										continue;
									}
									goto IL_0224;
									continue;
									end_IL_00a3:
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
						return 0 switch
						{
							_ => (byte)(1) != 0, 
						};
					}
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
			}
			}
			TraceRt.E0((46661290));
			goto IL_0023;
		}

		public unsafe int GetChessCellSizeOnBoard(cfg.Board.ECellType type)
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
				HashSet<int> hashSet = default;
				PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out hashSet);
				try
				{
					switch (0)
					{
					default:
					{
						int num2 = 0;
						List<ChessBoardData>.Enumerator enumerator = ChessData.GetEnumerator();
						try
						{
							ChessBoardData current = default;
							while (true)
							{
								IL_00b9:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current)).id)))).Type == type)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
									{
										Vector2_Int vector2_Int = BoardUtil.GetChessSize((((ChessBoardData)(current)).id));
										num2 += vector2_Int.x * vector2_Int.y;
										break;
									}
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_009b;
									}
									goto IL_00b9;
									continue;
									end_IL_009b:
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
						return 0 switch
						{
							_ => num2, 
						};
					}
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
			}
			}
			TraceRt.E0((386174459));
			goto IL_003a;
		}

		public unsafe int GetChessSlotCntOnBoard(cfg.Board.ESlotType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				HashSet<int> hashSet = default;
				PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out hashSet);
				try
				{
					switch (0)
					{
					default:
					{
						int num2 = 0;
						List<RowData>.Enumerator enumerator = data.GetEnumerator();
						try
						{
							CellData current = default;
							HashSet<int> hashSet2 = default;
							int num3 = default;
							while (true)
							{
								switch (0)
								{
								default:
								{
									if (!enumerator.MoveNext())
									{
										break;
									}
									switch (0)
									{
									}
									List<CellData>.Enumerator enumerator2 = enumerator.Current.elements.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0176:
											num = 1;
											while (true)
											{
												HashSet<int> hashSet3;
												int num4;
												switch (num)
												{
												case 3:
													num = ((current.group == 0) ? 4 : 6);
													continue;
												case 1:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_00cf;
													}
													num = 5;
													continue;
												case 0:
													hashSet3 = hashSet2;
													num4 = num3;
													TraceRt.WS((ExprUtility.Xor((-151841738), (-153121573))));
													goto IL_01cc;
												case 4:
													num2 += 1;
													break;
												default:
													current = enumerator2.Current;
													if (current.type == (int)type)
													{
														num = 3;
														continue;
													}
													break;
												case 6:
													hashSet3 = hashSet;
													num4 = current.group;
													if (TraceRt.On)
													{
														num3 = num4;
														hashSet2 = hashSet3;
														num = 0;
														continue;
													}
													goto IL_01cc;
												case 2:
													{
														((HashSet<int>)(hashSet2)).Add((num3));
														break;
													}
													IL_01cc:
													num3 = num4;
													hashSet2 = hashSet3;
													num = 2;
													continue;
												}
												goto IL_0176;
												continue;
												end_IL_00cf:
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
									continue;
								}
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
						return 0 switch
						{
							_ => ExprUtility.Add((num2), (((HashSet<int>)(hashSet)).Count)), 
						};
					}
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
			}
			}
			TraceRt.E0((183825907));
			goto IL_0031;
		}

		public int GetFreeCellCnt()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				int num2 = 0;
				int num3 = 0;
				int num4 = ExprUtility.Multiply((-1691519837), (0));
				List<RowData>.Enumerator enumerator = data.GetEnumerator();
				try
				{
					CellData current2 = default;
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									switch (0)
									{
									}
									RowData current = enumerator.Current;
									num4 = ExprUtility.Multiply((-1691519837), (0));
									List<CellData>.Enumerator enumerator2 = current.elements.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0108:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 0:
													if (!current2.bHasLock)
													{
														num = 2;
														continue;
													}
													goto IL_012e;
												default:
													current2 = enumerator2.Current;
													if (current2.type != 0)
													{
														num = 0;
														continue;
													}
													goto IL_012e;
												case 3:
													break;
												case 2:
													num2 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_012e;
												case 1:
													{
														if (enumerator2.MoveNext())
														{
															num = 4;
															continue;
														}
														goto end_IL_00d5;
													}
													IL_012e:
													num = 3;
													continue;
												}
												num4 += 1;
												goto IL_0108;
												continue;
												end_IL_00d5:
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
									num = 1;
									continue;
								}
								return num2;
							}
							break;
						}
						num3 = ExprUtility.Add((num3), (1));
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
			}
			TraceRt.E0((193004701));
			goto IL_0023;
		}

		public int GetCellCnt()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0034;
			IL_0034:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				List<RowData>.Enumerator enumerator = data.GetEnumerator();
				try
				{
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									switch (0)
									{
									}
									RowData current = enumerator.Current;
									num4 = 0;
									List<CellData>.Enumerator enumerator2 = current.elements.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0124:
											num = 3;
											while (true)
											{
												switch (num)
												{
												case 0:
													break;
												case 3:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_00c3;
													}
													num = 2;
													continue;
												default:
													if (enumerator2.Current.type != 0)
													{
														num = 1;
														continue;
													}
													goto IL_00dc;
												case 1:
													{
														num2 += ExprUtility.Xor((-2097817526), (-2097817525));
														goto IL_00dc;
													}
													IL_00dc:
													num = 0;
													continue;
												}
												num4 += ExprUtility.Xor((-2097817526), (-2097817525));
												goto IL_0124;
												continue;
												end_IL_00c3:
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
									continue;
								}
								return num2;
							}
							break;
						}
						num3 += ExprUtility.Xor((-2097817526), (-2097817525));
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
			}
			TraceRt.E0((152392111));
			goto IL_0034;
		}

		public int GetRemainingLockedCellCnt()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return Math.Max(ExprUtility.Multiply((-1691519837), (0)), ((BoardData)(this)).GetCellCnt() - ((BoardData)(this)).GetFreeCellCnt() - ReleaseList.Count);
			}
			TraceRt.E0((399813991));
			goto IL_0018;
		}

		public void FixReleaseList()
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_005b;
			IL_005b:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num4 = default;
			int num2 = default;
			List<Vector2_Int> list = default;
			Vector2_Int vector2_Int = default;
			bool flag = default;
			while (true)
			{
				List<Vector2_Int> list2;
				int num3;
				switch (num)
				{
				case 8:
					list2 = ReleaseList;
					num3 = num4;
					if (TraceRt.On)
					{
						num2 = num3;
						list = list2;
						num = 13;
						continue;
					}
					goto IL_028e;
				case 9:
					if (vector2_Int.y >= 0)
					{
						num = 0;
						continue;
					}
					goto IL_01d0;
				case 5:
					if (data[vector2_Int.x].elements[vector2_Int.y].bHasLock)
					{
						num = 12;
						continue;
					}
					goto IL_01d0;
				case 6:
					if (num4 < 0)
					{
						return;
					}
					num = 10;
					continue;
				case 0:
					if (vector2_Int.x < size.x)
					{
						num = 4;
						continue;
					}
					goto IL_01d0;
				case 4:
					if (vector2_Int.y < size.y)
					{
						num = 2;
						continue;
					}
					goto IL_01d0;
				case 2:
					if (data[vector2_Int.x].elements[vector2_Int.y].type != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01d0;
				case 10:
					vector2_Int = ReleaseList[num4];
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (vector2_Int.x >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 9;
						continue;
					}
					goto IL_01d0;
				case 3:
					num4 -= 1;
					goto IL_0132;
				case 1:
					num4 = ExprUtility.Subtract((ReleaseList.Count), (1));
					goto IL_0132;
				case 12:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_01d0;
				case 13:
					list2 = list;
					num3 = num2;
					TraceRt.WS((0x22F5EFC5 ^ 778833047));
					goto IL_028e;
				case 7:
					{
						list.RemoveAt(num2);
						goto IL_0221;
					}
					IL_0132:
					num = 6;
					continue;
					IL_0221:
					num = 3;
					continue;
					IL_01d0:
					if (!flag)
					{
						num = 8;
						continue;
					}
					goto IL_0221;
					IL_028e:
					num2 = num3;
					list = list2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((111391874));
			goto IL_005b;
		}

		public int GetMaxCellCnt(int totalPerception)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0009;
			}
			goto IL_0118;
			IL_0118:
			num = 1;
			goto IL_0009;
			IL_0009:
			object obj3 = default;
			cfg.Board.CBoardUnlock cBoardUnlock = default;
			object obj4 = default;
			int num3 = default;
			int val = default;
			int num2 = default;
			cfg.Board.CBoard cBoard = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 2:
					if (obj3 != null)
					{
						num = 3;
						continue;
					}
					goto IL_0210;
				case 4:
					cBoardUnlock = (cfg.Board.CBoardUnlock)obj4;
					if (cBoardUnlock != null)
					{
						num = 0;
						continue;
					}
					obj = null;
					goto IL_0143;
				case 1:
					num3 = ((BoardData)(this)).GetFreeCellCnt();
					val = ((BoardData)(this)).GetCellCnt();
					num2 = 0;
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((BoardID));
					if (cBoard != null)
					{
						num = 5;
						continue;
					}
					obj2 = null;
					goto IL_0135;
				case 5:
					obj2 = ((cfg.Board.TbBoardUnlock)(((Tables)(CfgManager.tables)).TbBoardUnlock)).GetOrDefault((((cfg.Board.CBoard)(cBoard)).UnlockID));
					goto IL_0135;
				case 0:
					obj = ((cfg.Board.CBoardUnlock)(cBoardUnlock)).NeedPerception;
					goto IL_0143;
				case 3:
					{
						List<int>.Enumerator enumerator = ((cfg.Board.CBoardUnlock)(cBoardUnlock)).NeedPerception.GetEnumerator();
						try
						{
							while (true)
							{
								IL_019d:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										num2 += ExprUtility.Xor((-2097817526), (-2097817525));
										break;
									default:
										if (enumerator.Current <= totalPerception)
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_016d;
									}
									goto IL_019d;
									continue;
									end_IL_016d:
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
						goto IL_0210;
					}
					IL_0143:
					obj3 = obj;
					num = 2;
					continue;
					IL_0135:
					obj4 = obj2;
					num = 4;
					continue;
					IL_0210:
					return 0 switch
					{
						_ => Math.Min(ExprUtility.Add((num3), (num2)), val), 
					};
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((-951282635), (1484746221))), (totalPerception));
			goto IL_0118;
		}

		public int GetUnLockChessSlotCntOnBoard()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0043;
			IL_0043:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				int num2 = 0;
				int num3 = ExprUtility.Multiply((-1691519837), (0));
				int num4 = ExprUtility.Multiply((-1691519837), (0));
				List<RowData>.Enumerator enumerator = data.GetEnumerator();
				try
				{
					CellData current2 = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									switch (0)
									{
									}
									RowData current = enumerator.Current;
									num4 = 0;
									List<CellData>.Enumerator enumerator2 = current.elements.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0130:
											num = 5;
											while (true)
											{
												switch (num)
												{
												case 1:
													num2 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_0127;
												case 4:
													if (current2.bHasLock)
													{
														num = 3;
														continue;
													}
													goto IL_0105;
												case 0:
													break;
												case 5:
													if (enumerator2.MoveNext())
													{
														num = 2;
														continue;
													}
													goto end_IL_00db;
												default:
													current2 = enumerator2.Current;
													if (current2.type != 0)
													{
														num = 4;
														continue;
													}
													goto IL_0127;
												case 3:
													{
														if (ReleaseList.Contains(new Vector2_Int(num3, num4)))
														{
															goto IL_0105;
														}
														goto IL_0127;
													}
													IL_0105:
													num = 1;
													continue;
													IL_0127:
													num = 0;
													continue;
												}
												num4 = ExprUtility.Add((num4), (1));
												goto IL_0130;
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									num = 0;
									continue;
								}
								return num2;
							}
							break;
						}
						num3 += 1;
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
			}
			TraceRt.E0((5606882));
			goto IL_0043;
		}

		public void SetCharacterIdx(int characterChessID, int idx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 19;
				goto IL_000c;
			}
			goto IL_0170;
			IL_0170:
			num = 5;
			goto IL_000c;
			IL_000c:
			ChessBoardData chessBoardData = default;
			int num2 = default;
			ChessBoardData chessBoardData8 = default;
			int num8 = default;
			int num11 = default;
			int num6 = default;
			ChessBoardData chessBoardData5 = default;
			List<ChessBoardData> list4 = default;
			int num10 = default;
			ChessBoardData chessBoardData9 = default;
			int num4 = default;
			ChessBoardData chessBoardData3 = default;
			List<ChessBoardData> list2 = default;
			int num5 = default;
			ChessBoardData chessBoardData4 = default;
			while (true)
			{
				ChessBoardData chessBoardData10;
				int num12;
				ChessBoardData chessBoardData6;
				int num7;
				List<ChessBoardData> list3;
				int num9;
				ChessBoardData chessBoardData7;
				List<ChessBoardData> list;
				int num3;
				ChessBoardData chessBoardData2;
				switch (num)
				{
				case 13:
					chessBoardData10 = chessBoardData;
					num12 = TraceRt.WI((num2), (ExprUtility.Xor((1483510275), (1176870243))));
					goto IL_035c;
				case 12:
					chessBoardData8 = ChessData[num8];
					chessBoardData6 = chessBoardData8;
					num7 = num11;
					if (TraceRt.On)
					{
						num6 = num7;
						chessBoardData5 = chessBoardData6;
						num = 1;
						continue;
					}
					goto IL_03a0;
				case 7:
					list4[num10] = chessBoardData9;
					goto IL_01f4;
				case 11:
					chessBoardData5.idx = num6;
					list3 = ChessData;
					num9 = num8;
					chessBoardData7 = chessBoardData8;
					if (TraceRt.On)
					{
						chessBoardData9 = chessBoardData7;
						num10 = num9;
						list4 = list3;
						num = 4;
						continue;
					}
					goto IL_03c2;
				case 0:
					num11 = ChessData[num4].idx;
					chessBoardData3 = ChessData[num4];
					chessBoardData10 = chessBoardData3;
					num12 = idx;
					if (TraceRt.On)
					{
						num2 = num12;
						chessBoardData = chessBoardData10;
						num = 13;
						continue;
					}
					goto IL_035c;
				case 6:
					list = list2;
					num3 = num5;
					chessBoardData2 = chessBoardData4;
					TraceRt.WS((66508264));
					goto IL_037e;
				case 9:
					num8 = 0;
					goto IL_009f;
				case 14:
					num8 += 1;
					goto IL_009f;
				case 18:
					if (((ChessBoardData)(ChessData[num4])).id == characterChessID)
					{
						num = 0;
						continue;
					}
					goto IL_00db;
				case 8:
					if (((ChessBoardData)(ChessData[num8])).id != characterChessID)
					{
						num = 17;
						continue;
					}
					goto IL_01f4;
				case 3:
					num4 += 1;
					goto IL_01e8;
				case 1:
					chessBoardData6 = chessBoardData5;
					num7 = TraceRt.WI((num6), (ExprUtility.Xor((-11236378), (-349570341))));
					goto IL_03a0;
				case 16:
					if (num11 != -1)
					{
						num = 9;
						continue;
					}
					return;
				case 10:
					if (num8 < ChessData.Count)
					{
						num = 8;
						continue;
					}
					return;
				case 15:
					num = ((num4 < ChessData.Count) ? 18 : 16);
					continue;
				case 5:
					num11 = -1;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01e8;
				case 4:
					list3 = list4;
					num9 = num10;
					chessBoardData7 = chessBoardData9;
					TraceRt.WS((364503533));
					goto IL_03c2;
				case 20:
					list2[num5] = chessBoardData4;
					goto IL_00db;
				case 17:
					if (ChessData[num8].idx == idx)
					{
						num = 12;
						continue;
					}
					goto IL_01f4;
				case 2:
					{
						chessBoardData.idx = num2;
						list = ChessData;
						num3 = num4;
						chessBoardData2 = chessBoardData3;
						if (TraceRt.On)
						{
							chessBoardData4 = chessBoardData2;
							num5 = num3;
							list2 = list;
							num = 6;
							continue;
						}
						goto IL_037e;
					}
					IL_03a0:
					num6 = num7;
					chessBoardData5 = chessBoardData6;
					num = 11;
					continue;
					IL_03c2:
					chessBoardData9 = chessBoardData7;
					num10 = num9;
					list4 = list3;
					num = 7;
					continue;
					IL_01f4:
					num = 14;
					continue;
					IL_01e8:
					num = 15;
					continue;
					IL_035c:
					num2 = num12;
					chessBoardData = chessBoardData10;
					num = 2;
					continue;
					IL_00db:
					num = 3;
					continue;
					IL_009f:
					num = 10;
					continue;
					IL_037e:
					chessBoardData4 = chessBoardData2;
					num5 = num3;
					list2 = list;
					num = 20;
					continue;
				}
				break;
			}
			TraceRt.E2((375405782), (characterChessID), (idx));
			goto IL_0170;
		}

		public void FreashSaveData()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0070;
			IL_0070:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (parent != null)
					{
						goto IL_004f;
					}
					return;
				case 0:
					((TeamSaveData)(parent)).FreshBoardData((BoardIdx), (BoardData)(this));
					return;
				}
				break;
				IL_004f:
				num = 0;
			}
			TraceRt.E0((531560402));
			goto IL_0070;
		}

		public bool HasChange(bool includeFeature)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003d;
			IL_003d:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((parent != null) ? 3 : 0);
					continue;
				case 3:
					return ((TeamSaveData)(parent)).HasChange((BoardIdx), (BoardData)(this), ((includeFeature ? ((byte)1) : ((byte)0))) != 0);
				case 0:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E1((480461507), (includeFeature ? 1 : 0));
			goto IL_003d;
		}

		public unsafe void GetBackUpCharacterChess(List<ChessSaveInfo> retList, TeamExtraBuildData extraData)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_007e;
			IL_007e:
			num = 1;
			goto IL_000c;
			IL_000c:
			List<ChessSaveInfo> list4 = default;
			HashSet<int> hashSet = default;
			ChessBoardData current = default;
			int num2 = default;
			HashSet<int> hashSet2 = default;
			cfg.Board.CChess cChess = default;
			cfg.Board.CChess cChess2 = default;
			ChessSaveInfo current2 = default;
			List<ChessSaveInfo> list2 = default;
			ChessSaveInfo chessSaveInfo2 = default;
			while (true)
			{
				List<ChessSaveInfo> list3;
				switch (num)
				{
				case 1:
					list3 = retList;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 4;
						continue;
					}
					goto IL_009e;
				case 2:
					list4.Clear();
					if (parent != null)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					list3 = list4;
					TraceRt.WS((524825601));
					goto IL_009e;
				case 3:
					{
						PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out hashSet);
						try
						{
							switch (0)
							{
							default:
							{
								List<ChessBoardData>.Enumerator enumerator = ChessData.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0112:
										num = 2;
										while (true)
										{
											HashSet<int> hashSet3;
											int num3;
											switch (num)
											{
											case 3:
												hashSet3 = hashSet;
												num3 = ((ChessBoardData)(current)).id;
												if (TraceRt.On)
												{
													num2 = num3;
													hashSet2 = hashSet3;
													num = 5;
													continue;
												}
												goto IL_020a;
											case 0:
												if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1))
												{
													num = 3;
													continue;
												}
												break;
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_00ee;
												}
												num = 1;
												continue;
											case 4:
												((HashSet<int>)(hashSet2)).Add((num2));
												break;
											case 5:
												hashSet3 = hashSet2;
												num3 = num2;
												TraceRt.WS((392493823));
												goto IL_020a;
											default:
												{
													current = enumerator.Current;
													cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current)).id));
													if (cChess != null)
													{
														num = 0;
														continue;
													}
													break;
												}
												IL_020a:
												num2 = num3;
												hashSet2 = hashSet3;
												num = 4;
												continue;
											}
											goto IL_0112;
											continue;
											end_IL_00ee:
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
									List<ChessSaveInfo>.Enumerator enumerator2 = parent.allChess.GetEnumerator();
									try
									{
										while (true)
										{
											num = 0;
											while (true)
											{
												List<ChessSaveInfo> list;
												ChessSaveInfo chessSaveInfo;
												switch (num)
												{
												case 0:
													if (!enumerator2.MoveNext())
													{
														return;
													}
													num = 6;
													continue;
												case 5:
												{
													int num4 = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess2)).DefaultLevel)).BaseInfo)).CharacterID;
													if (!((VGame.Battle.Model.TeamExtraBuildData)(extraData)).IsCharacterCanOnStage((num4)))
													{
														break;
													}
													goto IL_03b9;
												}
												default:
													current2 = enumerator2.Current;
													cChess2 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((current2.id));
													if (cChess2 != null)
													{
														num = 4;
														continue;
													}
													break;
												case 4:
													if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess2)).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
													{
														num = 2;
														continue;
													}
													break;
												case 1:
													list = list2;
													chessSaveInfo = chessSaveInfo2;
													TraceRt.WS((ExprUtility.Multiply((-1284955375), (-1223314489))));
													goto IL_043b;
												case 3:
													list2.Add(chessSaveInfo2);
													break;
												case 2:
													if (!((HashSet<int>)(hashSet)).Contains((current2.id)))
													{
														num = 7;
														continue;
													}
													break;
												case 7:
													if (((cfg.Board.CChess)(cChess2)).Type == (cfg.Board.ECellType)(1))
													{
														num = 5;
														continue;
													}
													goto IL_03b9;
												case 8:
													{
														list = retList;
														chessSaveInfo = current2;
														if (TraceRt.On)
														{
															chessSaveInfo2 = chessSaveInfo;
															list2 = list;
															num = 1;
															continue;
														}
														goto IL_043b;
													}
													IL_043b:
													chessSaveInfo2 = chessSaveInfo;
													list2 = list;
													num = 3;
													continue;
													IL_03b9:
													num = 8;
													continue;
												}
												break;
											}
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
								}
							}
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
					}
					IL_009e:
					list4 = list3;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((295064383));
			goto IL_007e;
		}

		public void BuyAndSellCallBack()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<ChessBoardData>.Enumerator enumerator = ChessData.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0080:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0066;
							}
							enumerator.Current.info.bCommodity = (byte)(0) != 0;
							goto IL_0080;
							continue;
							end_IL_0066:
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
				}
				((TeamSaveData)(parent)).BuyAndSellCallBack();
				return;
			}
			}
			TraceRt.E0((ExprUtility.Xor((-1486177865), (-1317937565))));
			goto IL_0041;
		}

		static BoardData()
		{
			jsonRootPath = ZString.Concat((string)(GameCfgPath.Key((string)(GameCfgPath.SkillBoardRoot((string)("Board"))))), (string)("/"));
			NetWorkJsonRootPath = "../Design/ServerConfig/game_other_conf/CellBox/";
			templates = new Dictionary<string, BoardData>();
			BoardData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2472_default;
			__obf_state_2472_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<RowData>>)(new ListFormatter<RowData>()));
				return;
			__obf_state_2472_default:
				if (!MemoryPackFormatterProvider.IsRegistered<BoardData>())
				{
					goto __obf_state_2472_4;
				}
				goto IL_0061;
			__obf_state_2472_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BoardData[]>)(new ArrayFormatter<BoardData>()));
				goto IL_009e;
			__obf_state_2472_5:
				if (!MemoryPackFormatterProvider.IsRegistered<BoardData[]>())
				{
					goto __obf_state_2472_1;
				}
				goto IL_009e;
			__obf_state_2472_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<RowData>>())
				{
					goto __obf_state_2472_0;
				}
				return;
			__obf_state_2472_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BoardData>)(new BoardDataFormatter()));
					goto IL_0061;
				}
			IL_0061:
				goto __obf_state_2472_5;
			IL_009e:
				goto __obf_state_2472_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BoardData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.size);
			ListFormatter.SerializePackable(ref writer, value.data);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BoardData? value)
		{
			int num = 13;
			byte b = default;
			byte b2 = default;
			List<RowData> list = default;
			Vector2_Int vector2_Int = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 25:
					num = ((b > b2) ? 18 : 14);
					continue;
				case 24:
					if (2 <= b)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					value.data = list;
					return;
				case 17:
					value.size = vector2_Int;
					goto IL_00d7;
				case 15:
					if (2 <= b)
					{
						num = 5;
						continue;
					}
					return;
				case 23:
					vector2_Int = value.size;
					list = value.data;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int);
					ListFormatter.DeserializePackable(ref reader, ref list);
					goto IL_01dd;
				case 22:
					vector2_Int = default;
					list = null;
					goto IL_03a8;
				case 2:
					value = new BoardData();
					num = (MemoryPackSerializer.release ? 21 : 11);
					continue;
				case 14:
					num = ((value == null) ? 22 : 20);
					continue;
				case 9:
					b2 = (byte)num3;
					num = ((b == b2) ? 10 : 25);
					continue;
				case 12:
					value.size = vector2_Int;
					value.data = list;
					return;
				case 6:
					ListFormatter.DeserializePackable(ref reader, ref list);
					_ = 2;
					goto IL_01d1;
				case 8:
					value.size = vector2_Int;
					goto IL_0102;
				case 16:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 2)
					{
					}
					goto IL_01d1;
				case 20:
					vector2_Int = value.size;
					list = value.data;
					goto IL_03a8;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int);
					list = ListFormatter.DeserializePackable<RowData>(ref reader);
					goto IL_00bc;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 16;
						continue;
					}
					goto IL_01d1;
				case 5:
					value.data = list;
					return;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(BoardData)), ((b2)), ((b)));
					return;
				case 10:
					num = ((value != null) ? 23 : 7);
					continue;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int);
					if (b != (1))
					{
						num = 6;
						continue;
					}
					goto IL_01d1;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 4;
						continue;
					}
					num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
					break;
				case 19:
					if (value == null)
					{
						goto IL_00bc;
					}
					goto IL_01dd;
				case 11:
					if ((1) <= b)
					{
						num = 8;
						continue;
					}
					goto IL_0102;
				case 21:
					if ((1) <= b)
					{
						num = 17;
						continue;
					}
					goto IL_00d7;
				case 4:
					{
						value = null;
						return;
					}
					IL_01dd:
					num = 12;
					continue;
					IL_03a8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 0 : 3);
						continue;
					}
					goto IL_01d1;
					IL_00d7:
					num = 24;
					continue;
					IL_00bc:
					num = 2;
					continue;
					IL_0102:
					num = 15;
					continue;
					IL_01d1:
					num = 19;
					continue;
				}
				num3 = num2;
				num = 9;
			}
		}
	}
}
