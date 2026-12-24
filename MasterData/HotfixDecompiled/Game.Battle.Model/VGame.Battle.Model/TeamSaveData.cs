namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class TeamSaveData : IMemoryPackable<TeamSaveData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TeamSaveDataFormatter : MemoryPackFormatter<TeamSaveData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TeamSaveData value)
			{
				TeamSaveData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TeamSaveData value)
			{
				TeamSaveData.Deserialize(ref reader, ref value);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CheckHasCanUnlockCell>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamSaveData <>4__this;

			public TeamExtraBuildData extraData;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamSaveData teamSaveData = <>4__this;
				bool flag;
				try
				{
					int num2 = 1;
					BoardData boardData = default;
					int num5 = default;
					BoardInfo boardInfo = default;
					int num3 = default;
					int selectBoardIdx = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
						{
							int count = boardData.ReleaseList.Count;
							num5 = ((TeamSaveData)(teamSaveData)).GetNextUnlockCellCost((boardData.BoardIdx));
							if (boardInfo.ReleaseList.Count == count)
							{
								num2 = 6;
								continue;
							}
							num2 = 1;
							break;
						}
						case 6:
							num3 = 0;
							if (extraData != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0266;
						default:
							selectBoardIdx = teamSaveData.selectBoardIdx;
							num2 = ((selectBoardIdx >= teamSaveData.boardList.Count) ? 5 : 0);
							continue;
						case 4:
							flag = (byte)(0) != 0;
							goto end_IL_0032;
						case 5:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_0032;
						case 0:
						{
							boardData = ((TeamSaveData)(teamSaveData)).GetCurBoardData((VGame.Battle.Model.TeamExtraBuildData)(extraData), (BoardData)(null));
							int num4 = BoardUtil.GetTotalCfgLockCell((List<RowData>)(boardData.data));
							boardInfo = teamSaveData.boardList[selectBoardIdx];
							num2 = ((boardInfo.ReleaseList.Count >= num4) ? 4 : 3);
							continue;
						}
						case 2:
							{
								Dictionary<int, CharacterExtraBuildData>.KeyCollection.Enumerator enumerator = extraData.data.Keys.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01f7:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_01ab;
												}
												num2 = 1;
												continue;
											}
											int current = enumerator.Current;
											num3 += ((VGame.Battle.Model.TeamExtraBuildData)(extraData)).GetCharacterAttr((current), (cfg.Cultivation.EAttributeType)(2));
											goto IL_01f7;
											continue;
											end_IL_01ab:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_0244;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0244:
										num2 = 0;
									}
								}
								goto IL_0266;
							}
							IL_0266:
							num2 = 0;
							break;
						}
						flag = num2 switch
						{
							1 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
							_ => ((num5 > num3) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)), 
						};
						break;
						continue;
						end_IL_0032:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Judgment>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TeamSaveData <>4__this;

			public string header;

			private string <LogStr>5__2;

			private bool <ret>5__3;

			private PooledObject<Dictionary<int, int>> <__chessLevelDic>5__4;

			private Dictionary<int, int> <chessLevelDic>5__5;

			private BoardInfo <boardInfo>5__6;

			private cfg.Board.CBoard <boardConf>5__7;

			private ALoader <loader>5__8;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamSaveData teamSaveData = <>4__this;
				bool flag;
				try
				{
					if (num == 0)
					{
						goto IL_0151;
					}
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 1:
							break;
						default:
							goto IL_00d4;
						case 0:
							goto IL_0108;
						case 3:
							goto IL_0120;
						}
						break;
						IL_0120:
						if (teamSaveData.selectBoardIdx >= 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0144;
						IL_0144:
						num2 = 1;
						continue;
						IL_00d4:
						<LogStr>5__2 = "";
						<ret>5__3 = (byte)(1) != 0;
						if (teamSaveData.selectBoardIdx < teamSaveData.boardList.Count)
						{
							num2 = 3;
							continue;
						}
						goto IL_0144;
					}
					<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)(ZString.Format((string)("[E] 当前选中芯盒编号错误 {0}, 可选范围 [0,{1}]\n"), (teamSaveData.selectBoardIdx), (ExprUtility.Subtract((teamSaveData.boardList.Count), (ExprUtility.Xor((-2097817526), (-2097817525))))))));
					<ret>5__3 = (byte)(0) != 0;
					goto IL_15e1;
					IL_1576:
					while (true)
					{
						switch (num2)
						{
						case 1:
							Log.Error((string)(ZString.Concat((string)("Board Judgment "), (string)(header), (string)(":\n"), (string)(<LogStr>5__2))));
							goto IL_15cf;
						case 3:
							if (<LogStr>5__2 != "")
							{
								num2 = 5;
								continue;
							}
							goto IL_15cf;
						case 5:
							num2 = ((!<ret>5__3) ? 1 : 0);
							continue;
						case 0:
							Log.Warning((string)(ZString.Concat((string)("Board Judgment "), (string)(header), (string)(":\n"), (string)(<LogStr>5__2))));
							goto IL_15cf;
						default:
							<__chessLevelDic>5__4 = default;
							<chessLevelDic>5__5 = null;
							<boardInfo>5__6 = null;
							<boardConf>5__7 = null;
							break;
						case 4:
							{
								flag = <ret>5__3;
								goto end_IL_1576;
							}
							IL_15cf:
							num2 = 4;
							continue;
						}
						goto IL_15e1;
						continue;
						end_IL_1576:
						break;
					}
					goto end_IL_002b;
					IL_15e1:
					num2 = 3;
					goto IL_1576;
					IL_0108:
					<__chessLevelDic>5__4 = DictionaryPool<int, int>.Get(out <chessLevelDic>5__5);
					goto IL_0151;
					IL_0151:
					try
					{
						num2 = ((num == 0) ? 19 : 0);
						ref <Judgment>d__76 reference2 = default;
						LoaderComponent loaderComponent2 = default;
						object obj4 = default;
						object obj3 = default;
						int num22 = default;
						int num21 = default;
						ETTask eTTask = default;
						Dictionary<int, int> dictionary2 = default;
						int num18 = default;
						int num17 = default;
						cfg.Board.CChess cChess3 = default;
						ChessSaveInfo chessSaveInfo3 = default;
						int num13 = default;
						bool flag3 = default;
						HashSet<int> hashSet = default;
						ChessBoardData current = default;
						cfg.Board.CChess cChess = default;
						bool flag2 = default;
						int num5 = default;
						HashSet<int> hashSet2 = default;
						List<ChessBoardData> list4 = default;
						ChessBoardData chessBoardData8 = default;
						ChessBoardData chessBoardData7 = default;
						int num4 = default;
						Vector2_Int vector2_Int2 = default;
						ChessBoardData chessBoardData4 = default;
						ChessBoardData chessBoardData2 = default;
						List<ChessBoardData> list2 = default;
						ChessSaveInfo chessSaveInfo2 = default;
						ChessBoardData chessBoardData14 = default;
						ChessBoardData chessBoardData12 = default;
						List<ChessBoardData> list8 = default;
						List<ChessBoardData> list6 = default;
						ChessBoardData chessBoardData10 = default;
						int num7 = default;
						int y = default;
						int num9 = default;
						int num8 = default;
						int x = default;
						Vector2_Int vector2_Int3 = default;
						int num11 = default;
						ChessBoardData current2 = default;
						int num10 = default;
						Vector2_Int vector2_Int4 = default;
						cfg.Board.CChess cChess2 = default;
						int num12 = default;
						while (true)
						{
							Dictionary<int, int> dictionary;
							int num15;
							int num16;
							ref <Judgment>d__76 reference;
							LoaderComponent loaderComponent;
							object obj;
							object obj2;
							int num19;
							int num20;
							switch (num2)
							{
							case 14:
							{
								ref <Judgment>d__76 reference3 = ref reference2;
								LoaderComponent loaderComponent3 = loaderComponent2;
								object obj5 = obj4;
								object obj6 = obj3;
								int num23 = num22;
								LoaderID = num21;
								reference3.<loader>5__8 = ((LoaderComponent)(loaderComponent3)).Get((string)(ZString.Format((string)(obj5), (string)(obj6), (num23))), (((byte)(1))) != 0, (((byte)(0))) != 0);
								((ALoader)(<loader>5__8)).AddLoadTask((string)(BoardData.GetConfLoadPath((string)(((cfg.Board.CBoard)(<boardConf>5__7)).FileName))));
								eTTask = ((ETTask)(((ALoader)(<loader>5__8)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 13;
									continue;
								}
								goto IL_03ea;
							}
							case 8:
								dictionary2[num18] = num17;
								if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess3)).Type)) == (cfg.Board.ECellType)(1))
								{
									num2 = 7;
									continue;
								}
								goto IL_049b;
							case 6:
							{
								int num14 = Math.Clamp(chessSaveInfo3.level, 1, ((cfg.Board.CChess)(cChess3)).LevelList.Count);
								dictionary = <chessLevelDic>5__5;
								num15 = chessSaveInfo3.id;
								num16 = num14;
								if (TraceRt.On)
								{
									num17 = num16;
									num18 = num15;
									dictionary2 = dictionary;
									num2 = 16;
									continue;
								}
								goto IL_06a7;
							}
							case 13:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 18:
								<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)("[E] 棋子列表中不存在角色类棋子\n"));
								<ret>5__3 = (byte)(0) != 0;
								goto IL_03de;
							case 19:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03ea;
							case 9:
								<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)("[E] 棋子列表中不存在可用棋子\n"));
								<ret>5__3 = (byte)(0) != 0;
								goto IL_0261;
							case 16:
								dictionary = dictionary2;
								num15 = num18;
								num16 = num17;
								TraceRt.WS((ExprUtility.Multiply((959807313), (-689127353))));
								goto IL_06a7;
							case 4:
								num13 -= 1;
								goto IL_04ed;
							case 3:
								if (<chessLevelDic>5__5.Count == 0)
								{
									num2 = 9;
									continue;
								}
								goto IL_0261;
							case 10:
								<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)(ZString.Format((string)("[W] 棋子列表中存在无配置数据的棋子 {0}\n"), (chessSaveInfo3.id))));
								goto IL_049b;
							case 17:
								<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)(ZString.Format((string)("[E] 选中的棋盘ID没有对应配置 {0}\n"), (<boardInfo>5__6.boardID))));
								<ret>5__3 = (byte)(0) != 0;
								break;
							default:
								flag3 = (byte)(0) != 0;
								num13 = ExprUtility.Subtract((teamSaveData.allChess.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_04ed;
							case 11:
								reference = ref reference2;
								loaderComponent = loaderComponent2;
								obj = obj4;
								obj2 = obj3;
								num19 = num22;
								num20 = TraceRt.WI((num21), (43545778));
								goto IL_06d1;
							case 12:
								<boardInfo>5__6 = teamSaveData.boardList[teamSaveData.selectBoardIdx];
								<boardConf>5__7 = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((<boardInfo>5__6.boardID));
								num2 = ((<boardConf>5__7 != null) ? 1 : 17);
								continue;
							case 1:
								reference = ref this;
								loaderComponent = Singleton<LoaderComponent>.Instance;
								obj = "LoadBoard:{0}_{1}";
								obj2 = ((cfg.Board.CBoard)(<boardConf>5__7)).FileName;
								num19 = LoaderID;
								num20 = ExprUtility.Add((num19), (1));
								if (TraceRt.On)
								{
									num21 = num20;
									num22 = num19;
									obj3 = obj2;
									obj4 = obj;
									loaderComponent2 = loaderComponent;
									reference2 = ref reference;
									num2 = 11;
									continue;
								}
								goto IL_06d1;
							case 5:
								chessSaveInfo3 = teamSaveData.allChess[num13];
								cChess3 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessSaveInfo3.id));
								num2 = ((cChess3 != null) ? 6 : 10);
								continue;
							case 7:
								flag3 = (byte)(1) != 0;
								goto IL_049b;
							case 15:
								num2 = ((num13 < ExprUtility.Multiply((-1691519837), (0))) ? 3 : 5);
								continue;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									BoardData boardData = BoardData.LoadData((string)(((cfg.Board.CBoard)(<boardConf>5__7)).FileName));
									((ALoader)(<loader>5__8)).Clear();
									PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out hashSet);
									try
									{
										switch (0)
										{
										default:
										{
											List<ChessBoardData>.Enumerator enumerator = <boardInfo>5__6.ChessData.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0ecd:
													num2 = 17;
													while (true)
													{
														HashSet<int> hashSet3;
														int num6;
														List<ChessBoardData> list;
														ChessBoardData chessBoardData;
														ChessBoardData chessBoardData3;
														Vector2_Int vector2_Int;
														List<ChessBoardData> list3;
														ChessBoardData chessBoardData5;
														ChessBoardData chessBoardData6;
														int num3;
														List<ChessBoardData> list7;
														ChessBoardData chessBoardData11;
														ChessBoardData chessBoardData13;
														ChessSaveInfo chessSaveInfo;
														List<ChessBoardData> list5;
														ChessBoardData chessBoardData9;
														switch (num2)
														{
														default:
															<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)(ZString.Format((string)("[W] 棋子{0}({1}x{2} <{3},{4}>) 放置位置超出棋盘范围 <{5}>x<{6}>\n"), (((ChessBoardData)(current)).id), (((cfg.Board.CChess)(cChess)).SizeX), (((cfg.Board.CChess)(cChess)).SizeY), (current.pos.x), (current.pos.y), (boardData.size.x), (boardData.size.y))));
															flag2 = (byte)(0) != 0;
															goto IL_1006;
														case 11:
															num2 = ((!((HashSet<int>)(hashSet)).Contains((current.idx))) ? 6 : 7);
															continue;
														case 6:
															hashSet3 = hashSet;
															num6 = current.idx;
															if (TraceRt.On)
															{
																num5 = num6;
																hashSet2 = hashSet3;
																num2 = 14;
																continue;
															}
															goto IL_127b;
														case 5:
															list = list4;
															chessBoardData = chessBoardData8;
															chessBoardData7.idx = num4;
															chessBoardData3 = chessBoardData;
															vector2_Int = current.pos;
															if (TraceRt.On)
															{
																vector2_Int2 = vector2_Int;
																chessBoardData4 = chessBoardData3;
																chessBoardData2 = chessBoardData;
																list2 = list;
																num2 = 8;
																continue;
															}
															goto IL_12c7;
														case 12:
															list3 = list4;
															chessBoardData5 = chessBoardData8;
															chessBoardData6 = chessBoardData7;
															num3 = TraceRt.WI((num4), (344514990));
															goto IL_129f;
														case 3:
															list7 = list2;
															chessBoardData11 = chessBoardData2;
															chessBoardData4.pos = vector2_Int2;
															chessBoardData13 = chessBoardData11;
															chessSaveInfo = current.info;
															if (TraceRt.On)
															{
																chessSaveInfo2 = chessSaveInfo;
																chessBoardData14 = chessBoardData13;
																chessBoardData12 = chessBoardData11;
																list8 = list7;
																num2 = 18;
																continue;
															}
															goto IL_12ef;
														case 15:
															<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)(ZString.Format((string)("[E] 角色棋子{0}(<{1},{2}>) idx值不合法 <{3}>\n"), (((ChessBoardData)(current)).id), (current.pos.x), (current.pos.y), (current.idx))));
															<ret>5__3 = (byte)(0) != 0;
															goto IL_1188;
														case 1:
															list6.Add(chessBoardData10);
															break;
														case 0:
															list5 = list8;
															chessBoardData9 = chessBoardData12;
															chessBoardData14.info = chessSaveInfo2;
															if (TraceRt.On)
															{
																chessBoardData10 = chessBoardData9;
																list6 = list5;
																num2 = 10;
																continue;
															}
															goto IL_1313;
														case 17:
															if (!enumerator.MoveNext())
															{
																goto end_IL_0e78;
															}
															num2 = 8;
															while (true)
															{
																switch (num2)
																{
																case 2:
																	num7 = y;
																	goto IL_0ac1;
																case 5:
																	break;
																case 14:
																	num9 += 1;
																	goto IL_09e2;
																case 1:
																	goto IL_07f4;
																case 9:
																	goto IL_085f;
																default:
																	goto IL_0875;
																case 7:
																	goto IL_08da;
																case 13:
																	goto end_IL_076a;
																case 0:
																	goto IL_0965;
																case 6:
																	goto IL_0983;
																case 3:
																	goto IL_09fa;
																case 10:
																	goto IL_0a32;
																case 4:
																	num8 = boardData.data[x].elements[y].group;
																	num9 = x;
																	goto IL_09e2;
																case 12:
																	num7 += 1;
																	goto IL_0ac1;
																case 11:
																	goto IL_0adf;
																case 16:
																	goto IL_0b15;
																case 15:
																	goto IL_0b5c;
																	IL_09e2:
																	num2 = 5;
																	continue;
																	IL_0ac1:
																	num2 = 9;
																	continue;
																}
																if (num9 >= x + vector2_Int3.x)
																{
																	goto IL_09ee;
																}
																num2 = 2;
																continue;
																IL_0b5c:
																List<ChessBoardData>.Enumerator enumerator2 = boardData.ChessData.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_0c29:
																		num2 = 9;
																		while (true)
																		{
																			switch (num2)
																			{
																			case 5:
																				if (num11 >= current2.pos.y)
																				{
																					num2 = 8;
																					continue;
																				}
																				goto IL_0c17;
																			case 8:
																				if (num10 < current2.pos.x + vector2_Int4.x)
																				{
																					num2 = 0;
																					continue;
																				}
																				goto IL_0c17;
																			case 2:
																				if (num10 >= current2.pos.x)
																				{
																					num2 = 5;
																					continue;
																				}
																				goto IL_0c17;
																			case 4:
																				num11 = y;
																				goto IL_0bd0;
																			case 11:
																				num10 += 1;
																				goto IL_0c7e;
																			case 3:
																				if (num11 < y + vector2_Int3.y)
																				{
																					num2 = 2;
																					continue;
																				}
																				goto IL_0bd9;
																			case 1:
																				num11 += 1;
																				goto IL_0bd0;
																			default:
																				current2 = enumerator2.Current;
																				cChess2 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current2)).id));
																				vector2_Int4 = new Vector2_Int(((cfg.Board.CChess)(cChess2)).SizeX, ((cfg.Board.CChess)(cChess2)).SizeY);
																				num10 = x;
																				goto IL_0c7e;
																			case 0:
																				if (num11 < current2.pos.y + vector2_Int4.y)
																				{
																					num2 = 6;
																					continue;
																				}
																				goto IL_0c17;
																			case 9:
																				if (!enumerator2.MoveNext())
																				{
																					goto end_IL_0b76;
																				}
																				num2 = 7;
																				continue;
																			case 6:
																				<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)(ZString.Format((string)("[W] 棋子{0}({1}x{2} <{3},{4}>) 与棋子{5}({6}x{7} <{8},{9}>)在<{10},{11}>发送位置重叠\n"), (((ChessBoardData)(current)).id), (((cfg.Board.CChess)(cChess)).SizeX), (((cfg.Board.CChess)(cChess)).SizeY), (current.pos.x), (current.pos.y), (((ChessBoardData)(current2)).id), (((cfg.Board.CChess)(cChess2)).SizeX), (((cfg.Board.CChess)(cChess2)).SizeY), (current2.pos.x), (current2.pos.y), (num10), (num11))));
																				flag2 = (byte)(0) != 0;
																				goto IL_0bd9;
																			case 10:
																				{
																					if (num10 < x + vector2_Int3.x)
																					{
																						num2 = 4;
																						continue;
																					}
																					break;
																				}
																				IL_0bd0:
																				num2 = 3;
																				continue;
																				IL_0bd9:
																				if (flag2)
																				{
																					num2 = 11;
																					continue;
																				}
																				break;
																				IL_0c17:
																				num2 = 1;
																				continue;
																				IL_0c7e:
																				num2 = 10;
																				continue;
																			}
																			goto IL_0c29;
																			continue;
																			end_IL_0b76:
																			break;
																		}
																		break;
																	}
																}
																finally
																{
																	num2 = 1;
																	while (true)
																	{
																		switch (num2)
																		{
																		case 0:
																			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																			break;
																		default:
																			if (num < ExprUtility.Multiply((-1691519837), (0)))
																			{
																				num2 = 0;
																				continue;
																			}
																			break;
																		}
																		break;
																	}
																}
																goto IL_1006;
																IL_0b15:
																<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)(ZString.Format((string)("[W] 棋子{0}无法放置于 <{1},{2}>\n"), (((ChessBoardData)(current)).id), (num9), (num7))));
																flag2 = (byte)(0) != 0;
																goto IL_0aa9;
																IL_0a32:
																if (x + vector2_Int3.x - ExprUtility.Xor((-2097817526), (-2097817525)) < boardData.size.x)
																{
																	num2 = 1;
																	continue;
																}
																goto IL_10bf;
																IL_0875:
																current = enumerator.Current;
																cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current)).id));
																num2 = ((cChess != null) ? 0 : 13);
																continue;
																IL_09fa:
																num2 = ((!BoardUtil.CanSetChess((List<RowData>)(boardData.data), (List<Vector2_Int>)(<boardInfo>5__6.ReleaseList), (num9), (num7), (cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type), (num8))) ? 16 : 12);
																continue;
																IL_07f4:
																if (ExprUtility.Add((y), (vector2_Int3.y)) - ExprUtility.Xor((-2097817526), (-2097817525)) < boardData.size.y)
																{
																	num2 = 4;
																	continue;
																}
																goto IL_10bf;
																IL_08da:
																if (y >= ExprUtility.Multiply((-1691519837), (0)))
																{
																	num2 = 10;
																	continue;
																}
																goto IL_10bf;
																IL_0983:
																vector2_Int3 = new Vector2_Int(((cfg.Board.CChess)(cChess)).SizeX, ((cfg.Board.CChess)(cChess)).SizeY);
																x = current.pos.x;
																y = current.pos.y;
																flag2 = (byte)(1) != 0;
																if (x >= 0)
																{
																	num2 = 7;
																	continue;
																}
																goto IL_10bf;
																IL_085f:
																if (num7 >= y + vector2_Int3.y)
																{
																	goto IL_0aa9;
																}
																num2 = 3;
																continue;
																IL_0965:
																num2 = (<chessLevelDic>5__5.ContainsKey(((ChessBoardData)(current)).id) ? 6 : 11);
																continue;
																IL_0aa9:
																if (flag2)
																{
																	num2 = 14;
																	continue;
																}
																goto IL_09ee;
																IL_09ee:
																if (flag2)
																{
																	num2 = 15;
																	continue;
																}
																goto IL_1006;
																continue;
																end_IL_076a:
																break;
															}
															<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)(ZString.Format((string)("[W] 芯盒存在无配置数据的棋子 {0}\n"), (((ChessBoardData)(current)).id))));
															break;
														case 18:
															list7 = list8;
															chessBoardData11 = chessBoardData12;
															chessBoardData13 = chessBoardData14;
															chessSaveInfo = chessSaveInfo2;
															TraceRt.WS((348309029));
															goto IL_12ef;
														case 14:
															hashSet3 = hashSet2;
															num6 = num5;
															TraceRt.WS((275541136));
															goto IL_127b;
														case 2:
															if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
															{
																num2 = 9;
																continue;
															}
															goto IL_1188;
														case 9:
															num2 = ((current.idx > ExprUtility.Multiply((-1691519837), (0))) ? 11 : 15);
															continue;
														case 10:
															list5 = list6;
															chessBoardData9 = chessBoardData10;
															TraceRt.WS((196297134));
															goto IL_1313;
														case 4:
															((HashSet<int>)(hashSet2)).Add((num5));
															goto IL_1188;
														case 16:
															list3 = boardData.ChessData;
															chessBoardData5 = new ChessBoardData();
															chessBoardData6 = chessBoardData5;
															num3 = current.idx;
															if (TraceRt.On)
															{
																num4 = num3;
																chessBoardData7 = chessBoardData6;
																chessBoardData8 = chessBoardData5;
																list4 = list3;
																num2 = 12;
																continue;
															}
															goto IL_129f;
														case 8:
															list = list2;
															chessBoardData = chessBoardData2;
															chessBoardData3 = chessBoardData4;
															vector2_Int = vector2_Int2;
															TraceRt.WS((277748807));
															goto IL_12c7;
														case 7:
															{
																<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)(ZString.Format((string)("[E] 角色棋子{0}(<{1},{2}>) idx值重复 <{3}>\n"), (((ChessBoardData)(current)).id), (current.pos.x), (current.pos.y), (current.idx))));
																<ret>5__3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
																goto IL_1188;
															}
															IL_129f:
															num4 = num3;
															chessBoardData7 = chessBoardData6;
															chessBoardData8 = chessBoardData5;
															list4 = list3;
															num2 = 5;
															continue;
															IL_12c7:
															vector2_Int2 = vector2_Int;
															chessBoardData4 = chessBoardData3;
															chessBoardData2 = chessBoardData;
															list2 = list;
															num2 = 3;
															continue;
															IL_0adf:
															<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)(ZString.Format((string)("[W] 芯盒存在不在棋子列表中的棋子 {0}\n"), (((ChessBoardData)(current)).id))));
															break;
															IL_1006:
															if (flag2)
															{
																num2 = 2;
																continue;
															}
															break;
															IL_10bf:
															num2 = 13;
															continue;
															IL_127b:
															num5 = num6;
															hashSet2 = hashSet3;
															num2 = 4;
															continue;
															IL_1313:
															chessBoardData10 = chessBoardData9;
															list6 = list5;
															num2 = 1;
															continue;
															IL_1188:
															num2 = 16;
															continue;
															IL_12ef:
															chessSaveInfo2 = chessSaveInfo;
															chessBoardData14 = chessBoardData13;
															chessBoardData12 = chessBoardData11;
															list8 = list7;
															num2 = 0;
															continue;
														}
														goto IL_0ecd;
														continue;
														end_IL_0e78:
														break;
													}
													break;
												}
											}
											finally
											{
												num2 = 1;
												while (true)
												{
													switch (num2)
													{
													default:
														if (num < ExprUtility.Multiply((-1691519837), (0)))
														{
															goto IL_1359;
														}
														break;
													case 0:
														((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
														break;
													}
													break;
													IL_1359:
													num2 = 0;
												}
											}
											num2 = 3;
											while (true)
											{
												switch (num2)
												{
												case 5:
													num12 += ExprUtility.Xor((-2097817526), (-2097817525));
													goto IL_13ce;
												case 6:
													<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)("[W] 芯盒上角色类棋子Idx不连续\n"));
													goto end_IL_1382;
												case 1:
													if (num12 >= ((HashSet<int>)(hashSet)).Count)
													{
														goto end_IL_1382;
													}
													num2 = 4;
													break;
												case 4:
													num2 = ((!((HashSet<int>)(hashSet)).Contains((num12))) ? 6 : 5);
													break;
												case 2:
													num12 = 1;
													goto IL_13ce;
												case 0:
													<LogStr>5__2 = ZString.Concat((string)(<LogStr>5__2), (string)("[E] 芯盒上不存在有效角色类棋子\n"));
													<ret>5__3 = (byte)(0) != 0;
													goto end_IL_1382;
												default:
													{
														num2 = ((((HashSet<int>)(hashSet)).Count != 0) ? 2 : 0);
														break;
													}
													IL_13ce:
													num2 = 1;
													break;
												}
												continue;
												end_IL_1382:
												break;
											}
											break;
										}
										}
									}
									finally
									{
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											default:
												if (num < 0)
												{
													goto IL_14ec;
												}
												break;
											case 0:
												((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_14ec:
											num2 = 0;
										}
									}
									switch (0)
									{
									default:
										<loader>5__8 = null;
										break;
									}
									break;
								}
								IL_03de:
								num2 = 12;
								continue;
								IL_06a7:
								num17 = num16;
								num18 = num15;
								dictionary2 = dictionary;
								num2 = 8;
								continue;
								IL_06d1:
								num21 = num20;
								num22 = num19;
								obj3 = obj2;
								obj4 = obj;
								loaderComponent2 = loaderComponent;
								reference2 = ref reference;
								num2 = 14;
								continue;
								IL_03ea:
								num2 = 2;
								continue;
								IL_04ed:
								num2 = 15;
								continue;
								IL_0261:
								if (!flag3)
								{
									num2 = 18;
									continue;
								}
								goto IL_03de;
								IL_049b:
								num2 = 4;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<__chessLevelDic>5__4/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					num2 = 2;
					goto IL_1576;
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<LogStr>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<LogStr>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("n")]
		public string teamName = "";

		[MemoryPackOrder(1)]
		[fsSerializeAs("sbi")]
		public int selectBoardIdx;

		[MemoryPackOrder(2)]
		[fsSerializeAs("bs")]
		public List<BoardInfo> boardList = new List<BoardInfo>();

		[MemoryPackOrder(3)]
		[fsSerializeAs("cs")]
		public List<ChessSaveInfo> allChess = new List<ChessSaveInfo>();

		[MemoryPackOrder(4)]
		[fsSerializeAs("cbd")]
		public Dictionary<int, List<int>> characterVTypeList = new Dictionary<int, List<int>>();

		[MemoryPackOrder(5)]
		[fsSerializeAs("ls")]
		public List<string> labels = new List<string>();

		[NonSerialized]
		public ESaveDataSource dataSource;

		[NonSerialized]
		public PresetTeamData parent;

		private static int LoaderID;

		public static int DefaultChessLv;

		public void CopyFrom(TeamSaveData orignal)
		{
			int num;
			if (TraceRt.On)
			{
				num = 19;
				goto IL_000c;
			}
			goto IL_02e2;
			IL_02e2:
			num = 2;
			goto IL_000c;
			IL_000c:
			int num4 = default;
			BoardInfo boardInfo = default;
			List<BoardInfo> list16 = default;
			List<string> list18 = default;
			List<BoardInfo> list21 = default;
			List<ChessSaveInfo> list11 = default;
			List<ChessSaveInfo> list14 = default;
			List<ChessSaveInfo> list15 = default;
			Dictionary<int, List<int>> dictionary = default;
			object obj2 = default;
			TeamSaveData teamSaveData2 = default;
			List<string> list8 = default;
			List<string> list10 = default;
			int num5 = default;
			TeamSaveData teamSaveData3 = default;
			Dictionary<int, List<int>> dictionary2 = default;
			int num2 = default;
			List<int> list = default;
			List<int> list5 = default;
			List<int> list4 = default;
			KeyValuePair<int, List<int>> current = default;
			while (true)
			{
				List<BoardInfo> list17;
				BoardInfo boardInfo2;
				List<string> list19;
				List<BoardInfo> list20;
				List<ChessSaveInfo> list12;
				List<ChessSaveInfo> list13;
				Dictionary<int, List<int>> dictionary4;
				TeamSaveData teamSaveData;
				object obj;
				List<ChessSaveInfo> list22;
				TeamSaveData teamSaveData4;
				int num6;
				List<string> list7;
				List<string> list9;
				switch (num)
				{
				case 0:
				{
					BoardInfo boardInfo3 = new BoardInfo();
					((BoardInfo)(boardInfo3)).CopyFrom((BoardInfo)(orignal.boardList[num4]));
					list17 = boardList;
					boardInfo2 = boardInfo3;
					if (TraceRt.On)
					{
						boardInfo = boardInfo2;
						list16 = list17;
						num = 16;
						continue;
					}
					goto IL_03d0;
				}
				case 16:
					list17 = list16;
					boardInfo2 = boardInfo;
					TraceRt.WS((250193026));
					goto IL_03d0;
				case 4:
					list19 = list18;
					TraceRt.WS((370255778));
					goto IL_0376;
				case 7:
					list20 = list21;
					TraceRt.WS((285086680));
					goto IL_03b2;
				case 22:
					list11.Clear();
					list12 = allChess;
					list13 = orignal.allChess;
					if (TraceRt.On)
					{
						list14 = list13;
						list15 = list12;
						num = 9;
						continue;
					}
					goto IL_040c;
				case 6:
					dictionary4 = dictionary;
					TraceRt.WS((69075961));
					goto IL_042a;
				case 2:
					teamSaveData = this;
					obj = orignal.teamName;
					if (TraceRt.On)
					{
						obj2 = obj;
						teamSaveData2 = teamSaveData;
						num = 3;
						continue;
					}
					goto IL_0338;
				case 20:
					list22 = allChess;
					if (TraceRt.On)
					{
						list11 = list22;
						num = 12;
						continue;
					}
					goto IL_03ee;
				case 12:
					list22 = list11;
					TraceRt.WS((330294866));
					goto IL_03ee;
				case 8:
					list8.AddRange(list10);
					list20 = boardList;
					if (TraceRt.On)
					{
						list21 = list20;
						num = 7;
						continue;
					}
					goto IL_03b2;
				case 13:
					teamSaveData2.teamName = (string)obj2;
					teamSaveData4 = this;
					num6 = orignal.selectBoardIdx;
					if (TraceRt.On)
					{
						num5 = num6;
						teamSaveData3 = teamSaveData4;
						num = 18;
						continue;
					}
					goto IL_0358;
				case 21:
					list15.AddRange(list14);
					dictionary4 = characterVTypeList;
					if (TraceRt.On)
					{
						dictionary = dictionary4;
						num = 6;
						continue;
					}
					goto IL_042a;
				case 18:
					teamSaveData4 = teamSaveData3;
					num6 = TraceRt.WI((num5), (400673261));
					goto IL_0358;
				case 5:
					list21.Clear();
					num4 = 0;
					goto IL_0113;
				case 1:
					list16.Add(boardInfo);
					num4 += 1;
					goto IL_0113;
				case 9:
					list12 = list15;
					list13 = list14;
					TraceRt.WS((480531338));
					goto IL_040c;
				case 11:
					teamSaveData3.selectBoardIdx = num5;
					list19 = labels;
					if (TraceRt.On)
					{
						list18 = list19;
						num = 4;
						continue;
					}
					goto IL_0376;
				case 15:
					list18.Clear();
					list7 = labels;
					list9 = orignal.labels;
					if (TraceRt.On)
					{
						list10 = list9;
						list8 = list7;
						num = 10;
						continue;
					}
					goto IL_0394;
				case 17:
					num = ((num4 >= orignal.boardList.Count) ? 20 : 0);
					continue;
				case 10:
					list7 = list8;
					list9 = list10;
					TraceRt.WS((1067350147 ^ 0x3825D063));
					goto IL_0394;
				case 3:
					teamSaveData = teamSaveData2;
					obj = obj2;
					TraceRt.WO((obj), (536117147));
					goto IL_0338;
				case 14:
					{
						dictionary.Clear();
						Dictionary<int, List<int>>.Enumerator enumerator = orignal.characterVTypeList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									Dictionary<int, List<int>> dictionary3;
									int num3;
									List<int> list6;
									List<int> list2;
									List<int> list3;
									switch (num)
									{
									case 5:
										goto end_IL_0457;
									case 1:
										dictionary3 = dictionary2;
										num3 = num2;
										list6 = list;
										TraceRt.WS((440161975));
										goto IL_054e;
									case 2:
										list2 = list5;
										list3 = list4;
										TraceRt.WS((274966745));
										break;
									default:
										current = enumerator.Current;
										dictionary3 = characterVTypeList;
										num3 = current.Key;
										list6 = new List<int>();
										if (TraceRt.On)
										{
											list = list6;
											num2 = num3;
											dictionary2 = dictionary3;
											num = 1;
											continue;
										}
										goto IL_054e;
									case 3:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 4;
										continue;
									case 0:
										{
											dictionary2[num2] = list;
											list2 = characterVTypeList[current.Key];
											list3 = current.Value;
											if (TraceRt.On)
											{
												list4 = list3;
												list5 = list2;
												num = 2;
												continue;
											}
											break;
										}
										IL_054e:
										list = list6;
										num2 = num3;
										dictionary2 = dictionary3;
										num = 0;
										continue;
									}
									list4 = list3;
									list5 = list2;
									num = 5;
									continue;
									end_IL_0457:
									break;
								}
								list5.AddRange(list4);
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
					IL_03d0:
					boardInfo = boardInfo2;
					list16 = list17;
					num = 1;
					continue;
					IL_040c:
					list14 = list13;
					list15 = list12;
					num = 21;
					continue;
					IL_0394:
					list10 = list9;
					list8 = list7;
					num = 8;
					continue;
					IL_0113:
					num = 17;
					continue;
					IL_03b2:
					list21 = list20;
					num = 5;
					continue;
					IL_0358:
					num5 = num6;
					teamSaveData3 = teamSaveData4;
					num = 11;
					continue;
					IL_0376:
					list18 = list19;
					num = 15;
					continue;
					IL_03ee:
					list11 = list22;
					num = 22;
					continue;
					IL_0338:
					obj2 = obj;
					teamSaveData2 = teamSaveData;
					num = 13;
					continue;
					IL_042a:
					dictionary = dictionary4;
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E0((329104020));
			goto IL_02e2;
		}

		public bool HasChange(int boardIdx, BoardData data, bool includeFeature)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					if (boardIdx >= 0)
					{
						num = 0;
						continue;
					}
					goto IL_0034;
				case 0:
					if (boardIdx < boardList.Count)
					{
						num = 4;
						continue;
					}
					goto IL_0034;
				case 4:
					return ((BoardInfo)(boardList[boardIdx])).HasChange((BoardData)(data), ((includeFeature ? ((byte)1) : ((byte)0))) != 0);
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_0034:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E2((90418633), (boardIdx), (includeFeature ? 1 : 0));
			goto IL_0024;
		}

		public bool HasDiff(TeamSaveData other, bool bIncludeSelectedIdx, bool bIncludeFeature)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_00c7;
			IL_00c7:
			num = 2;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (selectBoardIdx != other.selectBoardIdx)
					{
						num = 6;
						continue;
					}
					goto IL_00ed;
				case 2:
					if (bIncludeSelectedIdx)
					{
						num = 4;
						continue;
					}
					goto IL_00ed;
				case 7:
					num = ((teamName != other.teamName) ? 5 : 8);
					continue;
				case 3:
					return (byte)(1) != 0;
				case 5:
					return (byte)(1) != 0;
				case 8:
					num = ((allChess.Count != other.allChess.Count) ? 3 : 0);
					continue;
				case 6:
					return (byte)(1) != 0;
				case 0:
					{
						List<ChessSaveInfo>.Enumerator enumerator = allChess.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0263:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										return (byte)(1) != 0;
									case 0:
										if (!enumerator.MoveNext())
										{
											break;
										}
										switch (0)
										{
										default:
										{
											ChessSaveInfo current = enumerator.Current;
											bool flag = (byte)(0) != 0;
											List<ChessSaveInfo>.Enumerator enumerator2 = other.allChess.GetEnumerator();
											try
											{
												while (true)
												{
													IL_01f3:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 1:
															flag = (byte)(1) != 0;
															goto end_IL_0198;
														case 0:
															if (enumerator2.MoveNext())
															{
																num = 2;
																continue;
															}
															goto end_IL_0198;
														}
														if ((enumerator2.Current) == (current))
														{
															num = 1;
															continue;
														}
														goto IL_01f3;
														continue;
														end_IL_0198:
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
											if (!flag)
											{
												num = 1;
												continue;
											}
											break;
										}
										}
										goto IL_0263;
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 5:
								num = ((!((BoardInfo)(boardList[num2])).HasDiff((BoardInfo)(other.boardList[num2]), ((bIncludeFeature ? ((byte)1) : ((byte)0))) != 0)) ? 2 : 6);
								break;
							case 0:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 7:
								return (byte)(1) != 0;
							case 2:
								num2 += 1;
								goto IL_0321;
							case 6:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							default:
								num = ((boardList.Count != other.boardList.Count) ? 7 : 4);
								break;
							case 4:
								num2 = 0;
								goto IL_0321;
							case 3:
								{
									num = ((num2 < boardList.Count) ? 5 : 0);
									break;
								}
								IL_0321:
								num = 3;
								break;
							}
						}
					}
					IL_00ed:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E2((ExprUtility.Multiply((844758563), (-2141481088))), (bIncludeSelectedIdx ? 1 : 0), (bIncludeFeature ? 1 : 0));
			goto IL_00c7;
		}

		public static TeamSaveData CreateOnlyCharacterDefaultData(int VTypeID, CharacterBuildInfo character = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_014b;
			IL_014b:
			num = 6;
			goto IL_000c;
			IL_000c:
			List<int> list3 = default;
			int num5 = default;
			int num3 = default;
			TeamSaveData teamSaveData = default;
			cfg.character.CCharacter cCharacter = default;
			List<int> list = default;
			int num2 = default;
			Dictionary<int, List<int>> dictionary = default;
			while (true)
			{
				Dictionary<int, List<int>> dictionary2;
				int num6;
				List<int> list4;
				List<int> list2;
				int num4;
				switch (num)
				{
				case 7:
				{
					list3.Add(num5);
					cfg.ip_character.CIPCharacter cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(num3));
					((TeamSaveData)(teamSaveData)).AddChess((((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID), (DefaultChessLv));
					num = ((character == null) ? 1 : 5);
					continue;
				}
				case 3:
					num3 = (int)((cfg.character.CCharacter)(cCharacter)).IpId;
					dictionary2 = teamSaveData.characterVTypeList;
					num6 = num3;
					list4 = new List<int>();
					if (TraceRt.On)
					{
						list = list4;
						num2 = num6;
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_01f7;
				case 1:
					((TeamSaveData)(teamSaveData)).AddOnlyCharacterBoard((TeamPresetComponent.OnlyCharacterBoardID), (num3), (VTypeID), (0));
					goto IL_0229;
				case 2:
					dictionary2 = dictionary;
					num6 = num2;
					list4 = list;
					TraceRt.WS((ExprUtility.Add((406636254), (77018999))));
					goto IL_01f7;
				case 4:
					list2 = list3;
					num4 = num5;
					TraceRt.WS((16757627));
					goto IL_0219;
				case 6:
					teamSaveData = new TeamSaveData();
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((VTypeID));
					if (cCharacter != null)
					{
						num = 3;
						continue;
					}
					goto IL_0229;
				case 5:
					((TeamSaveData)(teamSaveData)).AddOnlyCharacterBoard((TeamPresetComponent.OnlyCharacterBoardID), (num3), (CharacterBuildInfo)(character));
					goto IL_0229;
				case 0:
					{
						dictionary.Add(num2, list);
						list2 = teamSaveData.characterVTypeList[num3];
						num4 = VTypeID;
						if (TraceRt.On)
						{
							num5 = num4;
							list3 = list2;
							num = 4;
							continue;
						}
						goto IL_0219;
					}
					IL_01f7:
					list = list4;
					num2 = num6;
					dictionary = dictionary2;
					num = 0;
					continue;
					IL_0219:
					num5 = num4;
					list3 = list2;
					num = 7;
					continue;
					IL_0229:
					return teamSaveData;
				}
				break;
			}
			TraceRt.E1((325407625), (VTypeID));
			goto IL_014b;
		}

		public static cfg.Board.ECellType GetBackUpSlotType(cfg.Board.ECellType type)
		{
						goto __obf_state_2485_default;
			__obf_state_2485_1:
				if (type != (cfg.Board.ECellType)6)
				{
					goto __obf_state_2485_0;
				}
				goto IL_001e;
			__obf_state_2485_0:
				return (cfg.Board.ECellType)(0);
			__obf_state_2485_default:
				if (type != (cfg.Board.ECellType)(1))
				{
					goto __obf_state_2485_1;
				}
				goto IL_001e;
			__obf_state_2485_2:
				{
					return (cfg.Board.ECellType)(1);
				}
			IL_001e:
				goto __obf_state_2485_2;


		}

		public static bool CheckChessAgainstType(ChessSaveInfo chess, List<cfg.Board.EChessTag> tags)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0096;
			IL_0096:
			num = 0;
			goto IL_0008;
			IL_0008:
			cfg.Board.CChess cChess = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chess.id));
					num = ((((cfg.Board.CChess)(cChess)).Tags.Count != 0) ? 2 : 1);
					continue;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return tags.Contains(((cfg.Board.CChessTag)(((cfg.Board.CChess)(cChess)).Tags[ExprUtility.Multiply((-1691519837), (0))])).Tag);
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-2144844051), (-2017686195))));
			goto IL_0096;
		}

		public static bool CheckChessAgainstType(ChessSaveInfo chess, cfg.Board.EChessTag type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_004b;
			IL_004b:
			num = 0;
			goto IL_000b;
			IL_000b:
			cfg.Board.CChess cChess = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 0:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chess.id));
					num = ((((cfg.Board.CChess)(cChess)).Tags.Count == 0) ? 3 : 2);
					continue;
				case 2:
					return type == ((cfg.Board.CChessTag)(((cfg.Board.CChess)(cChess)).Tags[ExprUtility.Multiply((-1691519837), (0))])).Tag;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1963413913), (-1046405828))));
			goto IL_004b;
		}

		public void OrganizeData()
		{
			int num;
			if (TraceRt.On)
			{
				num = 22;
				goto IL_000c;
			}
			goto IL_040c;
			IL_040c:
			num = 8;
			goto IL_000c;
			IL_000c:
			List<ChessBoardData> list23 = default;
			int num40 = default;
			Dictionary<int, int> dictionary4 = default;
			int num11 = default;
			int num9 = default;
			int num2 = default;
			int num19 = default;
			int num15 = default;
			List<int> list3 = default;
			Dictionary<int, int> dictionary6 = default;
			Dictionary<int, List<int>> dictionary = default;
			ChessSaveInfo chessSaveInfo3 = default;
			cfg.Board.CChess cChess = default;
			ChessSaveInfo chessSaveInfo = default;
			int num13 = default;
			List<ChessSaveInfo> list7 = default;
			ChessBoardData chessBoardData = default;
			Dictionary<int, List<int>> dictionary8 = default;
			int num18 = default;
			List<int> list10 = default;
			List<ChessSaveInfo> list25 = default;
			int num42 = default;
			List<int> list = default;
			int num16 = default;
			List<int> list4 = default;
			int num4 = default;
			KeyValuePair<int, CharacterBuildInfo> current = default;
			int key = default;
			List<int> list6 = default;
			int num6 = default;
			Dictionary<int, CharacterBuildInfo> dictionary3 = default;
			int num8 = default;
			int current5 = default;
			List<int> list11 = default;
			int num20 = default;
			cfg.character.CCharacter current4 = default;
			Dictionary<int, List<int>> dictionary10 = default;
			int num23 = default;
			List<int> list14 = default;
			List<int> list15 = default;
			int num24 = default;
			int current6 = default;
			int num28 = default;
			int current7 = default;
			int num34 = default;
			int num32 = default;
			List<int> list20 = default;
			Dictionary<int, CharacterBuildInfo> dictionary12 = default;
			int num27 = default;
			CharacterBuildInfo characterBuildInfo2 = default;
			List<int> list17 = default;
			int num29 = default;
			Dictionary<int, CharacterVTypeInfo> dictionary14 = default;
			int num38 = default;
			CharacterVTypeInfo characterVTypeInfo5 = default;
			int current9 = default;
			CharacterVTypeInfo characterVTypeInfo2 = default;
			cfg.Style.CCharacterStyle current8 = default;
			int num36 = default;
			CharacterVTypeInfo characterVTypeInfo3 = default;
			while (true)
			{
				List<ChessBoardData> list22;
				int num39;
				Dictionary<int, int> dictionary5;
				int num12;
				int num10;
				List<ChessSaveInfo> list8;
				int num14;
				ChessSaveInfo chessSaveInfo2;
				Dictionary<int, List<int>> dictionary7;
				int num17;
				List<int> list9;
				List<ChessSaveInfo> list24;
				int num41;
				List<int> list21;
				switch (num)
				{
				case 27:
					list23.RemoveAt(num40);
					goto IL_013e;
				case 25:
					list22 = list23;
					num39 = num40;
					TraceRt.WS((129264568));
					goto IL_05e5;
				case 13:
					dictionary5 = dictionary4;
					num12 = num11;
					num10 = num9;
					TraceRt.WS((297772580));
					goto IL_057f;
				case 2:
					list22 = boardList[num2].ChessData;
					num39 = num19;
					if (TraceRt.On)
					{
						num40 = num39;
						list23 = list22;
						num = 25;
						continue;
					}
					goto IL_05e5;
				case 6:
					num = ((num15 >= 0) ? 11 : 26);
					continue;
				case 26:
					list3 = new List<int>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_095b;
				case 8:
					dictionary6 = new Dictionary<int, int>();
					dictionary = new Dictionary<int, List<int>>();
					num15 = allChess.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0434;
				case 7:
				{
					int level = Math.Clamp(chessSaveInfo3.level, 1, ((cfg.Board.CChess)(cChess)).LevelList.Count);
					chessSaveInfo3.level = level;
					list8 = allChess;
					num14 = num15;
					chessSaveInfo2 = chessSaveInfo3;
					if (TraceRt.On)
					{
						chessSaveInfo = chessSaveInfo2;
						num13 = num14;
						list7 = list8;
						num = 9;
						continue;
					}
					goto IL_055b;
				}
				case 12:
					chessBoardData = boardList[num2].ChessData[num19];
					num = ((!dictionary6.ContainsKey(((ChessBoardData)(chessBoardData)).id)) ? 2 : 10);
					continue;
				case 16:
					dictionary7 = dictionary8;
					num17 = num18;
					list9 = list10;
					TraceRt.WS((508706315));
					goto IL_05a3;
				case 21:
					list24 = list25;
					num41 = num42;
					TraceRt.WS((160119713));
					goto IL_05c5;
				case 20:
					list25.RemoveAt(num42);
					goto IL_0418;
				case 19:
					num15 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0434;
				case 11:
					chessSaveInfo3 = allChess[num15];
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessSaveInfo3.id));
					num = ((cChess == null) ? 28 : 7);
					continue;
				case 28:
					list24 = allChess;
					num41 = num15;
					if (TraceRt.On)
					{
						num42 = num41;
						list25 = list24;
						num = 21;
						continue;
					}
					goto IL_05c5;
				case 0:
					num = ((num19 < 0) ? 18 : 12);
					continue;
				case 3:
					dictionary8[num18] = list10;
					goto IL_0418;
				case 10:
					boardList[num2].ChessData[num19].info.level = dictionary6[((ChessBoardData)(chessBoardData)).id];
					((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(chessBoardData)).id));
					goto IL_013e;
				case 4:
					num19 = boardList[num2].ChessData.Count - (1);
					goto IL_033d;
				case 18:
					list21 = list3;
					if (TraceRt.On)
					{
						list = list21;
						num = 17;
						continue;
					}
					goto IL_0603;
				case 17:
					list21 = list;
					TraceRt.WS((100026543));
					goto IL_0603;
				case 5:
					dictionary4[num11] = num9;
					if (((cfg.Board.CChess)(cChess)).Type == (cfg.Board.ECellType)(1))
					{
						num = 14;
						continue;
					}
					goto IL_0418;
				case 9:
					list8 = list7;
					num14 = num13;
					chessSaveInfo2 = chessSaveInfo;
					TraceRt.WS((190963177));
					goto IL_055b;
				case 15:
					num19 -= 1;
					goto IL_033d;
				case 1:
					list7[num13] = chessSaveInfo;
					dictionary5 = dictionary6;
					num12 = chessSaveInfo3.id;
					num10 = chessSaveInfo3.level;
					if (TraceRt.On)
					{
						num9 = num10;
						num11 = num12;
						dictionary4 = dictionary5;
						num = 13;
						continue;
					}
					goto IL_057f;
				case 23:
					dictionary7 = dictionary;
					num17 = num16;
					list9 = new List<int>();
					if (TraceRt.On)
					{
						list10 = list9;
						num18 = num17;
						dictionary8 = dictionary7;
						num = 16;
						continue;
					}
					goto IL_05a3;
				case 14:
					num16 = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).DefaultLevel)).BaseInfo)).CharacterID;
					if (!dictionary.ContainsKey(num16))
					{
						num = 23;
						continue;
					}
					goto IL_0418;
				case 24:
					{
						list.Clear();
						Dictionary<int, CharacterBuildInfo>.Enumerator enumerator = boardList[num2].characterBuildData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_07da:
								num = 3;
								while (true)
								{
									List<int> list2;
									int num3;
									switch (num)
									{
									case 0:
										list4.Add(num4);
										break;
									case 3:
									{
										if (!enumerator.MoveNext())
										{
											goto end_IL_077e;
										}
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 1:
												goto end_IL_063a;
											}
											current = enumerator.Current;
											key = current.Key;
											if (dictionary.ContainsKey(key))
											{
												num = 1;
												continue;
											}
											goto IL_07a2;
											continue;
											end_IL_063a:
											break;
										}
										Dictionary<int, CharacterVTypeInfo>.KeyCollection.Enumerator enumerator2 = current.Value.vTypeList.Keys.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0702:
												num = 0;
												while (true)
												{
													List<int> list5;
													int num5;
													switch (num)
													{
													case 0:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_06a4;
														}
														num = 1;
														continue;
													case 3:
														goto IL_06c8;
													case 2:
														list5 = list6;
														num5 = num6;
														TraceRt.WS((ExprUtility.Add((-1222646766), (1475515223))));
														break;
													default:
													{
														int current2 = enumerator2.Current;
														list5 = dictionary[key];
														num5 = current2;
														if (TraceRt.On)
														{
															num6 = num5;
															list6 = list5;
															num = 2;
															continue;
														}
														break;
													}
													}
													num6 = num5;
													list6 = list5;
													num = 3;
													continue;
													IL_06c8:
													list6.Add(num6);
													goto IL_0702;
													continue;
													end_IL_06a4:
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
										break;
									}
									case 2:
										list2 = list4;
										num3 = num4;
										TraceRt.WS((150091413));
										goto IL_07f0;
									default:
										{
											list2 = list3;
											num3 = key;
											if (TraceRt.On)
											{
												num4 = num3;
												list4 = list2;
												num = 2;
												continue;
											}
											goto IL_07f0;
										}
										IL_07a2:
										num = 1;
										continue;
										IL_07f0:
										num4 = num3;
										list4 = list2;
										num = 0;
										continue;
									}
									goto IL_07da;
									continue;
									end_IL_077e:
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
						List<int>.Enumerator enumerator3 = list3.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0871:
								num = 3;
								while (true)
								{
									Dictionary<int, CharacterBuildInfo> dictionary2;
									int num7;
									switch (num)
									{
									case 0:
										dictionary2 = dictionary3;
										num7 = num8;
										TraceRt.WS((200601429));
										break;
									case 2:
										goto IL_0898;
									case 3:
										if (enumerator3.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0858;
									default:
									{
										int current3 = enumerator3.Current;
										dictionary2 = boardList[num2].characterBuildData;
										num7 = current3;
										if (TraceRt.On)
										{
											num8 = num7;
											dictionary3 = dictionary2;
											num = 0;
											continue;
										}
										break;
									}
									}
									num8 = num7;
									dictionary3 = dictionary2;
									num = 2;
									continue;
									IL_0898:
									dictionary3.Remove(num8);
									goto IL_0871;
									continue;
									end_IL_0858:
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
						num = 1;
						goto IL_092b;
					}
					IL_057f:
					num9 = num10;
					num11 = num12;
					dictionary4 = dictionary5;
					num = 5;
					continue;
					IL_055b:
					chessSaveInfo = chessSaveInfo2;
					num13 = num14;
					list7 = list8;
					num = 1;
					continue;
					IL_0434:
					num = 6;
					continue;
					IL_095b:
					num = 2;
					goto IL_092b;
					IL_092b:
					while (true)
					{
						switch (num)
						{
						case 2:
							goto IL_0976;
						case 0:
						{
							Dictionary<int, List<int>>.KeyCollection.Enumerator enumerator4 = dictionary.Keys.GetEnumerator();
							try
							{
								while (true)
								{
									switch (0)
									{
									default:
									{
										if (!enumerator4.MoveNext())
										{
											break;
										}
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (characterVTypeList[current5].Count != 0)
												{
													break;
												}
												goto IL_09f1;
											case 3:
												if (characterVTypeList.ContainsKey(current5))
												{
													num = 0;
													continue;
												}
												goto IL_09f1;
											default:
												current5 = enumerator4.Current;
												if (dictionary[current5].Count == 0)
												{
													num = 3;
													continue;
												}
												break;
											case 1:
												{
													List<cfg.character.CCharacter>.Enumerator enumerator5 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters().GetEnumerator();
													try
													{
														while (true)
														{
															IL_0afc:
															num = 0;
															while (true)
															{
																List<int> list12;
																int num21;
																switch (num)
																{
																case 4:
																	list11.Add(num20);
																	goto end_IL_0a5d;
																case 2:
																	if (((cfg.character.CCharacter)(current4)).IpId == (cfg.ip_character.IPCharacterEnum)current5)
																	{
																		num = 3;
																		continue;
																	}
																	break;
																case 3:
																	list12 = dictionary[current5];
																	num21 = ((cfg.unit.CUnit)(current4)).Id;
																	if (TraceRt.On)
																	{
																		num20 = num21;
																		list11 = list12;
																		num = 1;
																		continue;
																	}
																	goto IL_0b51;
																case 0:
																	if (enumerator5.MoveNext())
																	{
																		num = 5;
																		continue;
																	}
																	goto end_IL_0a5d;
																case 1:
																	list12 = list11;
																	num21 = num20;
																	TraceRt.WS((380945930));
																	goto IL_0b51;
																default:
																	{
																		current4 = enumerator5.Current;
																		if (((IEnumerable<cfg.character.ECharacterTag>)(((cfg.character.CCharacter)(current4)).CharacterTags)).Contains((cfg.character.ECharacterTag)(90000000)))
																		{
																			num = 2;
																			continue;
																		}
																		break;
																	}
																	IL_0b51:
																	num20 = num21;
																	list11 = list12;
																	num = 4;
																	continue;
																}
																goto IL_0afc;
																continue;
																end_IL_0a5d:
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
															((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													break;
												}
												IL_09f1:
												num = 1;
												continue;
											}
											break;
										}
										num = 3;
										while (true)
										{
											Dictionary<int, List<int>> dictionary9;
											int num22;
											List<int> list13;
											switch (num)
											{
											default:
												if (!characterVTypeList.ContainsKey(current5))
												{
													num = 1;
													continue;
												}
												goto IL_0bea;
											case 2:
												dictionary9 = dictionary10;
												num22 = num23;
												list13 = list14;
												TraceRt.WS((195371036));
												goto IL_0c30;
											case 4:
												dictionary10[num23] = list14;
												goto IL_0bea;
											case 1:
												dictionary9 = characterVTypeList;
												num22 = current5;
												list13 = new List<int>();
												if (TraceRt.On)
												{
													list14 = list13;
													num23 = num22;
													dictionary10 = dictionary9;
													num = 2;
													continue;
												}
												goto IL_0c30;
											case 0:
												break;
												IL_0bea:
												num = 0;
												continue;
												IL_0c30:
												list14 = list13;
												num23 = num22;
												dictionary10 = dictionary9;
												num = 4;
												continue;
											}
											break;
										}
										List<int>.Enumerator enumerator3 = dictionary[current5].GetEnumerator();
										try
										{
											while (true)
											{
												IL_0ce5:
												num = 0;
												while (true)
												{
													List<int> list16;
													int num25;
													switch (num)
													{
													case 1:
														list16 = list15;
														num25 = num24;
														TraceRt.WS((462402012));
														goto IL_0d0e;
													case 4:
														list16 = characterVTypeList[current5];
														num25 = current6;
														if (TraceRt.On)
														{
															num24 = num25;
															list15 = list16;
															num = 1;
															continue;
														}
														goto IL_0d0e;
													default:
														current6 = enumerator3.Current;
														if (!characterVTypeList[current5].Contains(current6))
														{
															num = 4;
															continue;
														}
														break;
													case 0:
														if (enumerator3.MoveNext())
														{
															num = 2;
															continue;
														}
														goto end_IL_0c5d;
													case 3:
														{
															list15.Add(num24);
															break;
														}
														IL_0d0e:
														num24 = num25;
														list15 = list16;
														num = 3;
														continue;
													}
													goto IL_0ce5;
													continue;
													end_IL_0c5d:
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
									((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									num28 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_1473;
								case 0:
									{
										enumerator4 = characterVTypeList.Keys.GetEnumerator();
										try
										{
											while (true)
											{
												switch (0)
												{
												default:
												{
													if (!enumerator4.MoveNext())
													{
														break;
													}
													num = 3;
													while (true)
													{
														List<int> list19;
														int num31;
														int num33;
														List<int> list18;
														int num30;
														Dictionary<int, CharacterBuildInfo> dictionary11;
														int num26;
														CharacterBuildInfo characterBuildInfo;
														switch (num)
														{
														case 10:
															list19 = boardList[num28].characterBuildData[current7].curVTypeID;
															num31 = 0;
															num33 = characterVTypeList[current7][0];
															if (TraceRt.On)
															{
																num34 = num33;
																num32 = num31;
																list20 = list19;
																num = 7;
																continue;
															}
															goto IL_10ca;
														case 6:
															dictionary12[num27] = characterBuildInfo2;
															goto IL_0eb9;
														case 0:
															list18 = list17;
															num30 = num29;
															TraceRt.WS((483977350));
															goto IL_10a8;
														case 9:
															list20[num32] = num34;
															goto IL_0ead;
														default:
															current7 = enumerator4.Current;
															if (!boardList[num28].characterBuildData.ContainsKey(current7))
															{
																num = 12;
																continue;
															}
															goto IL_0eb9;
														case 2:
															list17.Add(num29);
															goto IL_0f36;
														case 4:
															if (boardList[num28].characterBuildData[current7].curVTypeID.Count == 0)
															{
																num = 1;
																continue;
															}
															goto IL_0f36;
														case 1:
															list18 = boardList[num28].characterBuildData[current7].curVTypeID;
															num30 = ExprUtility.Multiply((-1691519837), (0));
															if (TraceRt.On)
															{
																num29 = num30;
																list17 = list18;
																num = 0;
																continue;
															}
															goto IL_10a8;
														case 12:
															dictionary11 = boardList[num28].characterBuildData;
															num26 = current7;
															characterBuildInfo = new CharacterBuildInfo();
															if (TraceRt.On)
															{
																characterBuildInfo2 = characterBuildInfo;
																num27 = num26;
																dictionary12 = dictionary11;
																num = 11;
																continue;
															}
															goto IL_1086;
														case 7:
															list19 = list20;
															num31 = num32;
															num33 = num34;
															TraceRt.WS((259337035));
															goto IL_10ca;
														case 5:
															if (!characterVTypeList[current7].Contains(boardList[num28].characterBuildData[current7].curVTypeID[0]))
															{
																num = 10;
																continue;
															}
															goto IL_0ead;
														case 11:
															dictionary11 = dictionary12;
															num26 = num27;
															characterBuildInfo = characterBuildInfo2;
															TraceRt.WS((ExprUtility.Add((-1143377773), (1492616893))));
															goto IL_1086;
														case 8:
															break;
															IL_10a8:
															num29 = num30;
															list17 = list18;
															num = 2;
															continue;
															IL_1086:
															characterBuildInfo2 = characterBuildInfo;
															num27 = num26;
															dictionary12 = dictionary11;
															num = 6;
															continue;
															IL_0eb9:
															num = 4;
															continue;
															IL_0f36:
															num = 5;
															continue;
															IL_10ca:
															num34 = num33;
															num32 = num31;
															list20 = list19;
															num = 9;
															continue;
															IL_0ead:
															num = 8;
															continue;
														}
														break;
													}
													List<int>.Enumerator enumerator3 = characterVTypeList[current7].GetEnumerator();
													try
													{
														while (true)
														{
															switch (0)
															{
															default:
																if (!enumerator3.MoveNext())
																{
																	break;
																}
																num = 2;
																while (true)
																{
																	Dictionary<int, CharacterVTypeInfo> dictionary13;
																	int num37;
																	CharacterVTypeInfo characterVTypeInfo4;
																	switch (num)
																	{
																	case 3:
																		dictionary13 = dictionary14;
																		num37 = num38;
																		characterVTypeInfo4 = characterVTypeInfo5;
																		TraceRt.WS((ExprUtility.Add((-1184800144), (1680799015))));
																		goto IL_1246;
																	default:
																		current9 = enumerator3.Current;
																		if (!boardList[num28].characterBuildData[current7].vTypeList.ContainsKey(current9))
																		{
																			num = 5;
																			continue;
																		}
																		goto IL_1195;
																	case 0:
																		characterVTypeInfo2 = boardList[num28].characterBuildData[current7].vTypeList[current9];
																		if (((cfg.Style.TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((current9), (characterVTypeInfo2.curStyleID)) == null)
																		{
																			num = 1;
																			continue;
																		}
																		break;
																	case 4:
																		dictionary14[num38] = characterVTypeInfo5;
																		goto IL_1195;
																	case 5:
																		dictionary13 = boardList[num28].characterBuildData[current7].vTypeList;
																		num37 = current9;
																		characterVTypeInfo4 = new CharacterVTypeInfo();
																		if (TraceRt.On)
																		{
																			characterVTypeInfo5 = characterVTypeInfo4;
																			num38 = num37;
																			dictionary14 = dictionary13;
																			num = 3;
																			continue;
																		}
																		goto IL_1246;
																	case 1:
																		{
																			List<cfg.Style.CCharacterStyle>.Enumerator enumerator6 = ((cfg.Style.TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).DataList.GetEnumerator();
																			try
																			{
																				while (true)
																				{
																					IL_12d5:
																					num = 1;
																					while (true)
																					{
																						CharacterVTypeInfo characterVTypeInfo;
																						int num35;
																						switch (num)
																						{
																						default:
																							goto IL_12a3;
																						case 3:
																							characterVTypeInfo = characterVTypeInfo2;
																							num35 = ((cfg.Style.CCharacterStyle)(current8)).StyleID;
																							if (TraceRt.On)
																							{
																								num36 = num35;
																								characterVTypeInfo3 = characterVTypeInfo;
																								num = 0;
																								continue;
																							}
																							break;
																						case 0:
																							characterVTypeInfo = characterVTypeInfo3;
																							num35 = TraceRt.WI((num36), (ExprUtility.Multiply((-1193655103), (-1614673554))));
																							break;
																						case 4:
																							characterVTypeInfo3.curStyleID = num36;
																							goto end_IL_1286;
																						case 1:
																							if (enumerator6.MoveNext())
																							{
																								num = 2;
																								continue;
																							}
																							goto end_IL_1286;
																						}
																						num36 = num35;
																						characterVTypeInfo3 = characterVTypeInfo;
																						num = 4;
																						continue;
																						IL_12a3:
																						current8 = enumerator6.Current;
																						if (((cfg.Style.CCharacterStyle)(current8)).ConfigID == current9)
																						{
																							num = 3;
																							continue;
																						}
																						goto IL_12d5;
																						continue;
																						end_IL_1286:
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
																					((IDisposable)enumerator6/*cast due to constrained. prefix*/).Dispose();
																					break;
																				}
																			}
																			break;
																		}
																		IL_1195:
																		num = 0;
																		continue;
																		IL_1246:
																		characterVTypeInfo5 = characterVTypeInfo4;
																		num38 = num37;
																		dictionary14 = dictionary13;
																		num = 4;
																		continue;
																	}
																	break;
																}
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
															((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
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
												((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										num = 0;
										goto IL_1433;
									}
									IL_1433:
									switch (num)
									{
									case 1:
										if (num28 >= boardList.Count)
										{
											return;
										}
										goto end_IL_0dac;
									}
									num28 += 1;
									goto IL_1473;
									IL_1473:
									num = 1;
									goto IL_1433;
									end_IL_0dac:
									break;
								}
								num = 0;
							}
						}
						}
						break;
						IL_0976:
						if (num2 >= boardList.Count)
						{
							num = 0;
							continue;
						}
						goto IL_0275;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_095b;
					IL_0275:
					num = 4;
					continue;
					IL_0603:
					list = list21;
					num = 24;
					continue;
					IL_033d:
					num = 0;
					continue;
					IL_05e5:
					num40 = num39;
					list23 = list22;
					num = 27;
					continue;
					IL_0418:
					num = 19;
					continue;
					IL_05c5:
					num42 = num41;
					list25 = list24;
					num = 20;
					continue;
					IL_05a3:
					list10 = list9;
					num18 = num17;
					dictionary8 = dictionary7;
					num = 3;
					continue;
					IL_013e:
					num = 15;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-608856106), (720519351))));
			goto IL_040c;
		}

		public unsafe void FreshChessInstanceID()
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
				HashSet<int> hashSet = default;
				PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out hashSet);
				try
				{
					num = 2;
					int num5 = default;
					int num3 = default;
					ChessBoardData current = default;
					while (true)
					{
						switch (num)
						{
						case 5:
							num2 = allChess[num5].instanceID;
							goto IL_017b;
						case 7:
							num5 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_00e8;
						case 3:
							num = ((num5 < allChess.Count) ? 4 : 0);
							break;
						default:
							num5 = 0;
							goto IL_00e8;
						case 4:
							if (allChess[num5].instanceID > num2)
							{
								num = 5;
								break;
							}
							goto IL_017b;
						case 0:
							num2 = ExprUtility.Add((num2), (1));
							num3 = 0;
							goto IL_0364;
						case 1:
							if (allChess[num3].instanceID == 0)
							{
								num = 6;
								break;
							}
							goto IL_036d;
						case 6:
							{
								ChessSaveInfo value = allChess[num3];
								int num4 = num2;
								num2 = num4 + (1);
								value.instanceID = num4;
								allChess[num3] = value;
								List<BoardInfo>.Enumerator enumerator = boardList.GetEnumerator();
								try
								{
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
											List<ChessBoardData>.Enumerator enumerator2 = enumerator.Current.ChessData.GetEnumerator();
											try
											{
												while (true)
												{
													IL_02bb:
													num = 3;
													while (true)
													{
														switch (num)
														{
														case 1:
															current.info = allChess[num3];
															goto end_IL_0223;
														default:
															current = enumerator2.Current;
															if (current.info.id == allChess[num3].id)
															{
																num = 2;
																continue;
															}
															break;
														case 3:
															if (enumerator2.MoveNext())
															{
																num = 0;
																continue;
															}
															goto end_IL_0223;
														case 2:
															if (current.info.instanceID == 0)
															{
																num = 1;
																continue;
															}
															break;
														}
														goto IL_02bb;
														continue;
														end_IL_0223:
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
								goto IL_036d;
							}
							IL_036d:
							num = 1;
							goto IL_0353;
							IL_0364:
							num = 0;
							goto IL_0353;
							IL_0353:
							switch (num)
							{
							case 0:
								break;
							default:
								goto IL_038a;
							}
							if (num3 < allChess.Count)
							{
								num = 1;
								break;
							}
							return;
							IL_038a:
							num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_0364;
							IL_017b:
							num = 7;
							break;
							IL_00e8:
							num = 3;
							break;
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
			TraceRt.E0((ExprUtility.Multiply((1225063749), (2130159274))));
			goto IL_0043;
		}

		public BoardData GetCurBoardData(TeamExtraBuildData extraData, BoardData ret = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((TeamSaveData)(this)).GetBoardData((selectBoardIdx), (VGame.Battle.Model.TeamExtraBuildData)(extraData), (BoardData)(ret));
			}
			TraceRt.E0((72715227));
			goto IL_0032;
		}

		public unsafe BoardData GetBoardData(int boradIdx, TeamExtraBuildData extraData, BoardData ret = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0044;
			IL_0044:
			num = 4;
			goto IL_0009;
			IL_0009:
			BoardInfo boardInfo = default;
			cfg.Board.CBoard cBoard = default;
			Dictionary<int, int> dictionary = default;
			Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary9 = default;
			int num26 = default;
			List<ChessSaveInfo> list36 = default;
			List<int> list14 = default;
			int num22 = default;
			int num15 = default;
			List<int> list16 = default;
			List<ChessSaveInfo> list26 = default;
			int num24 = default;
			ChessSaveInfo chessSaveInfo9 = default;
			ChessSaveInfo chessSaveInfo7 = default;
			int num20 = default;
			cfg.Board.CChess cChess4 = default;
			List<int> list23 = default;
			List<int> list24 = default;
			List<int> list28 = default;
			List<int> list30 = default;
			BoardData boardData3 = default;
			int num18 = default;
			List<ChessSaveInfo> list21 = default;
			int num19 = default;
			Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary6 = default;
			BoardData boardData = default;
			int num16 = default;
			BoardData boardData5 = default;
			TeamSaveData teamSaveData2 = default;
			List<ChessBoardData> list39 = default;
			List<Vector2_Int> list37 = default;
			Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary5 = default;
			List<int> list31 = default;
			List<Vector2_Int> list20 = default;
			List<Vector2_Int> list18 = default;
			List<ChessSaveInfo> list2 = default;
			ChessSaveInfo chessSaveInfo2 = default;
			cfg.Board.CChessTag cChessTag = default;
			cfg.Board.ECellType eCellType = default;
			ChessSaveInfo current = default;
			cfg.Board.CChess cChess = default;
			Dictionary<int, int> dictionary3 = default;
			int num5 = default;
			int num4 = default;
			int num8 = default;
			int num7 = default;
			cfg.Board.CChess cChess2 = default;
			int num9 = default;
			int x = default;
			int y = default;
			bool flag = default;
			ChessBoardData current2 = default;
			int num11 = default;
			ChessBoardData current3 = default;
			Vector2_Int vector2_Int3 = default;
			Vector2_Int vector2_Int4 = default;
			int num10 = default;
			List<ChessBoardData> list6 = default;
			ChessBoardData chessBoardData6 = default;
			ChessBoardData chessBoardData7 = default;
			ChessSaveInfo chessSaveInfo3 = default;
			List<ChessBoardData> list7 = default;
			ChessBoardData chessBoardData8 = default;
			List<ChessBoardData> list9 = default;
			ChessBoardData chessBoardData11 = default;
			ChessBoardData chessBoardData12 = default;
			int num6 = default;
			List<ChessBoardData> list4 = default;
			ChessBoardData chessBoardData2 = default;
			ChessBoardData chessBoardData4 = default;
			Vector2_Int vector2_Int2 = default;
			ChessBoardData chessBoardData15 = default;
			int num13 = default;
			cfg.Board.ECellType key = default;
			List<ChessSaveInfo> list12 = default;
			ChessSaveInfo chessSaveInfo6 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					boardInfo = boardList[boradIdx];
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardInfo.boardID));
					if (cBoard != null)
					{
						num = 1;
						continue;
					}
					goto IL_16bf;
				case 3:
					if (boradIdx < boardList.Count)
					{
						num = 2;
						continue;
					}
					goto IL_16bf;
				case 4:
					if (extraData == null)
					{
						extraData = new TeamExtraBuildData();
					}
					num = 3;
					continue;
				case 1:
					{
						PooledObject<Dictionary<int, int>> pooledObject = DictionaryPool<int, int>.Get(out dictionary);
						try
						{
							num = ((ret == null) ? 31 : 1);
							while (true)
							{
								Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary8;
								int num25;
								List<ChessSaveInfo> list35;
								List<int> list13;
								List<int> list15;
								int num14;
								List<int> list32;
								List<int> list33;
								List<int> list27;
								List<int> list29;
								BoardData boardData2;
								int num17;
								Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary7;
								int num21;
								List<ChessSaveInfo> list22;
								BoardData boardData6;
								int num27;
								List<ChessBoardData> list38;
								List<Vector2_Int> list40;
								Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> dictionary4;
								List<ChessSaveInfo> list25;
								int num23;
								ChessSaveInfo chessSaveInfo8;
								List<int> list34;
								BoardData boardData4;
								TeamSaveData teamSaveData;
								List<Vector2_Int> list17;
								List<Vector2_Int> list19;
								switch (num)
								{
								case 24:
									dictionary8 = dictionary9;
									num25 = num26;
									list35 = list36;
									TraceRt.WS((477541470));
									goto IL_08f2;
								case 10:
									list13 = list14;
									TraceRt.WS((296340845));
									goto IL_0896;
								case 5:
									list13 = ret.TacticList;
									if (TraceRt.On)
									{
										list14 = list13;
										num = 10;
										continue;
									}
									goto IL_0896;
								case 38:
									list15 = boardInfo.TacticList;
									num14 = num22;
									if (TraceRt.On)
									{
										num15 = num14;
										list16 = list15;
										num = 29;
										continue;
									}
									goto IL_0878;
								case 6:
									list26[num24] = chessSaveInfo9;
									goto IL_0644;
								case 15:
									chessSaveInfo7 = allChess[num20];
									cChess4 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessSaveInfo7.id));
									if (cChess4 != null)
									{
										num = 27;
										continue;
									}
									goto IL_0644;
								case 35:
									list32 = list23;
									list33 = list24;
									TraceRt.WS((0x6A239F9F ^ 1692713187));
									goto IL_0858;
								case 8:
									list27 = list28;
									list29 = list30;
									TraceRt.WS((436278531));
									goto IL_08b4;
								case 16:
									boardData2 = boardData3;
									num17 = TraceRt.WI((num18), (144608643));
									goto IL_07a4;
								case 31:
									ret = BoardData.LoadData((string)(((cfg.Board.CBoard)(cBoard)).FileName));
									goto IL_0407;
								case 22:
									num = ((num20 < 0) ? 28 : 15);
									continue;
								case 20:
									dictionary9.Add((cfg.Board.ECellType)num26, list36);
									dictionary7 = ret.backUpChessList;
									num21 = 0;
									list22 = new List<ChessSaveInfo>();
									if (TraceRt.On)
									{
										list21 = list22;
										num19 = num21;
										dictionary6 = dictionary7;
										num = 13;
										continue;
									}
									goto IL_0916;
								case 14:
									boardData6 = boardData;
									num27 = TraceRt.WI((num16), (ExprUtility.Add((1258860873), (-971847955))));
									goto IL_0784;
								case 11:
									list14.Clear();
									list27 = ret.TacticList;
									list29 = boardInfo.TacticList;
									if (TraceRt.On)
									{
										list30 = list29;
										list28 = list27;
										num = 8;
										continue;
									}
									goto IL_08b4;
								case 25:
									boardData5.parent = teamSaveData2;
									list38 = ret.ChessData;
									if (TraceRt.On)
									{
										list39 = list38;
										num = 36;
										continue;
									}
									goto IL_07e2;
								case 30:
									list39.Clear();
									list40 = ret.ReleaseList;
									if (TraceRt.On)
									{
										list37 = list40;
										num = 39;
										continue;
									}
									goto IL_07fe;
								case 32:
									list28.AddRange(list30);
									dictionary4 = ret.backUpChessList;
									if (TraceRt.On)
									{
										dictionary5 = dictionary4;
										num = 9;
										continue;
									}
									goto IL_08d2;
								case 34:
									list25 = list26;
									num23 = num24;
									chessSaveInfo8 = chessSaveInfo9;
									TraceRt.WS((17768829));
									goto IL_093a;
								case 18:
									list16.Add(num15);
									goto IL_02e3;
								case 42:
									list34 = list31;
									TraceRt.WS((ExprUtility.Add((-530865791), (867989293))));
									goto IL_083a;
								case 2:
									boardData4 = boardData5;
									teamSaveData = teamSaveData2;
									TraceRt.WO((teamSaveData), (0x1C7EFF26 ^ 356564059));
									goto IL_07c4;
								case 39:
									list40 = list37;
									TraceRt.WS((219712763));
									goto IL_07fe;
								case 3:
									boardData6 = ret;
									num27 = boardInfo.boardID;
									if (TraceRt.On)
									{
										num16 = num27;
										boardData = boardData6;
										num = 14;
										continue;
									}
									goto IL_0784;
								case 36:
									list38 = list39;
									TraceRt.WS((10709642));
									goto IL_07e2;
								case 40:
									list37.Clear();
									list17 = ret.ReleaseList;
									list19 = boardInfo.ReleaseList;
									if (TraceRt.On)
									{
										list20 = list19;
										list18 = list17;
										num = 26;
										continue;
									}
									goto IL_081c;
								case 7:
									num22 += 1;
									goto IL_05a7;
								case 37:
									dictionary5.Clear();
									dictionary8 = ret.backUpChessList;
									num25 = ExprUtility.Xor((-2097817526), (-2097817525));
									list35 = new List<ChessSaveInfo>();
									if (TraceRt.On)
									{
										list36 = list35;
										num26 = num25;
										dictionary9 = dictionary8;
										num = 24;
										continue;
									}
									goto IL_08f2;
								case 12:
									list18.AddRange(list20);
									((BoardData)(ret)).FixReleaseList();
									list34 = ret.FeatureList;
									if (TraceRt.On)
									{
										list31 = list34;
										num = 42;
										continue;
									}
									goto IL_083a;
								case 23:
									list31.Clear();
									list32 = ret.FeatureList;
									list33 = boardInfo.FeatureList;
									if (TraceRt.On)
									{
										list24 = list33;
										list23 = list32;
										num = 35;
										continue;
									}
									goto IL_0858;
								case 33:
									if (boardInfo.TacticList.Contains(num22))
									{
										num = 7;
										continue;
									}
									goto IL_05a7;
								case 27:
								{
									int level = Math.Clamp(chessSaveInfo7.level, 1, ((cfg.Board.CChess)(cChess4)).LevelList.Count);
									chessSaveInfo7.level = level;
									list25 = allChess;
									num23 = num20;
									chessSaveInfo8 = chessSaveInfo7;
									if (TraceRt.On)
									{
										chessSaveInfo9 = chessSaveInfo8;
										num24 = num23;
										list26 = list25;
										num = 34;
										continue;
									}
									goto IL_093a;
								}
								case 19:
									boardData3.BoardIdx = num18;
									boardData4 = ret;
									teamSaveData = this;
									if (TraceRt.On)
									{
										teamSaveData2 = teamSaveData;
										boardData5 = boardData4;
										num = 2;
										continue;
									}
									goto IL_07c4;
								case 4:
									num = ((boardInfo.TacticList.Count >= 3) ? 5 : 33);
									continue;
								case 17:
									num20 -= 1;
									goto IL_0306;
								case 41:
									list23.AddRange(list24);
									num22 = 0;
									goto IL_02e3;
								default:
									((BoardData)(ret)).LoadDataToCurData((string)(((cfg.Board.CBoard)(cBoard)).FileName));
									goto IL_0407;
								case 13:
									dictionary7 = dictionary6;
									num21 = num19;
									list22 = list21;
									TraceRt.WS((106734028));
									goto IL_0916;
								case 0:
									dictionary6.Add((cfg.Board.ECellType)num19, list21);
									num20 = ExprUtility.Subtract((allChess.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
									goto IL_0306;
								case 21:
									boardData.BoardID = num16;
									boardData2 = ret;
									num17 = boradIdx;
									if (TraceRt.On)
									{
										num18 = num17;
										boardData3 = boardData2;
										num = 16;
										continue;
									}
									goto IL_07a4;
								case 26:
									list17 = list18;
									list19 = list20;
									TraceRt.WS((354502701));
									goto IL_081c;
								case 9:
									dictionary4 = dictionary5;
									TraceRt.WS((328900653));
									goto IL_08d2;
								case 29:
									list15 = list16;
									num14 = num15;
									TraceRt.WS((ExprUtility.Add((-1434201970), (1448698647))));
									goto IL_0878;
								case 28:
									{
										List<ChessSaveInfo>.Enumerator enumerator = allChess.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0b92:
												num = 9;
												while (true)
												{
													List<ChessSaveInfo> list;
													ChessSaveInfo chessSaveInfo;
													Dictionary<int, int> dictionary2;
													int num2;
													int num3;
													switch (num)
													{
													case 9:
														if (!enumerator.MoveNext())
														{
															goto end_IL_0965;
														}
														num = 4;
														continue;
													case 2:
														list = list2;
														chessSaveInfo = chessSaveInfo2;
														TraceRt.WS((255343231));
														goto IL_0c5b;
													case 13:
														if (((cfg.Board.CChessTag)(cChessTag)).Tag != (cfg.Board.EChessTag)2)
														{
															num = 15;
															continue;
														}
														goto IL_0b65;
													case 3:
														list = ret.backUpChessList[eCellType];
														chessSaveInfo = current;
														if (TraceRt.On)
														{
															chessSaveInfo2 = chessSaveInfo;
															list2 = list;
															num = 2;
															continue;
														}
														goto IL_0c5b;
													case 7:
														if (((cfg.Board.CChessTag)(cChessTag)).Tag != (cfg.Board.EChessTag)ExprUtility.Add((2018297415), (-2018297411)))
														{
															break;
														}
														goto IL_0b65;
													case 15:
														if (((cfg.Board.CChessTag)(cChessTag)).Tag != (cfg.Board.EChessTag)3)
														{
															num = 7;
															continue;
														}
														goto IL_0b65;
													default:
														current = enumerator.Current;
														cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((current.id));
														if (cChess != null)
														{
															num = 6;
															continue;
														}
														break;
													case 8:
														eCellType = TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)eCellType));
														if (ret.backUpChessList.ContainsKey(eCellType))
														{
															num = 3;
															continue;
														}
														goto IL_0a5e;
													case 12:
														if (eCellType != (cfg.Board.ECellType)(1) && eCellType != cfg.Board.ECellType.Feature)
														{
															break;
														}
														goto IL_0b7d;
													case 0:
														dictionary2 = dictionary3;
														num2 = num5;
														num3 = num4;
														TraceRt.WS((530864218));
														goto IL_0c7d;
													case 10:
														cChessTag = ((cfg.Board.CChess)(cChess)).Tags[ExprUtility.Multiply((-1691519837), (0))];
														if (((cfg.Board.CChessTag)(cChessTag)).Tag != (cfg.Board.EChessTag)(1))
														{
															num = 13;
															continue;
														}
														goto IL_0b65;
													case 5:
														if (((cfg.Board.CChess)(cChess)).Tags.Count > 0)
														{
															num = 10;
															continue;
														}
														break;
													case 1:
														list2.Add(chessSaveInfo2);
														goto IL_0a5e;
													case 6:
														eCellType = ((cfg.Board.CChess)(cChess)).Type;
														if (eCellType != (cfg.Board.ECellType)6)
														{
															num = 12;
															continue;
														}
														goto IL_0b7d;
													case 11:
														dictionary3[num5] = num4;
														break;
													case 14:
														{
															dictionary2 = dictionary;
															num2 = current.instanceID;
															num3 = current.level;
															if (TraceRt.On)
															{
																num4 = num3;
																num5 = num2;
																dictionary3 = dictionary2;
																num = 0;
																continue;
															}
															goto IL_0c7d;
														}
														IL_0c7d:
														num4 = num3;
														num5 = num2;
														dictionary3 = dictionary2;
														num = 11;
														continue;
														IL_0c5b:
														chessSaveInfo2 = chessSaveInfo;
														list2 = list;
														num = 1;
														continue;
														IL_0b7d:
														if (eCellType == cfg.Board.ECellType.Feature)
														{
															num = 5;
															continue;
														}
														goto IL_0b65;
														IL_0a5e:
														num = 14;
														continue;
														IL_0b65:
														num = 8;
														continue;
													}
													goto IL_0b92;
													continue;
													end_IL_0965:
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
											List<ChessBoardData>.Enumerator enumerator2 = boardInfo.ChessData.GetEnumerator();
											try
											{
												while (true)
												{
													IL_1403:
													num = 5;
													while (true)
													{
														List<ChessBoardData> list8;
														ChessBoardData chessBoardData10;
														ChessBoardData chessBoardData9;
														ChessSaveInfo chessSaveInfo4;
														List<ChessBoardData> list10;
														ChessBoardData chessBoardData13;
														ChessBoardData chessBoardData14;
														int num12;
														List<ChessBoardData> list5;
														ChessBoardData chessBoardData5;
														List<ChessBoardData> list3;
														ChessBoardData chessBoardData;
														ChessBoardData chessBoardData3;
														Vector2_Int vector2_Int;
														switch (num)
														{
														case 5:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_12d4;
															}
															num = 13;
															while (true)
															{
																switch (num)
																{
																case 12:
																	if (!BoardUtil.CanSetChess((List<RowData>)(ret.data), (List<Vector2_Int>)(ret.ReleaseList), (num8), (num7), (cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess2)).Type), (num9)))
																	{
																		num = 16;
																		continue;
																	}
																	goto IL_0fe3;
																case 5:
																	num9 = ret.data[x].elements[y].group;
																	num8 = x;
																	goto IL_104c;
																case 1:
																	break;
																case 6:
																	goto IL_0dd0;
																case 0:
																	goto IL_0e26;
																case 11:
																	goto IL_0e51;
																case 8:
																	num7 = y;
																	goto IL_0f17;
																default:
																	goto IL_0e85;
																case 9:
																	goto IL_0ec6;
																case 4:
																	goto IL_0eda;
																case 3:
																	goto IL_0f3b;
																case 7:
																	goto IL_0f5a;
																case 15:
																	num8 += 1;
																	goto IL_104c;
																case 16:
																	flag = (byte)(0) != 0;
																	goto IL_0fe3;
																case 14:
																	goto IL_101c;
																case 10:
																	num7 += 1;
																	goto IL_0f17;
																case 2:
																	goto IL_1070;
																	IL_0f17:
																	num = 3;
																	continue;
																	IL_104c:
																	num = 11;
																	continue;
																	IL_0fe3:
																	num = 10;
																	continue;
																}
																if (!dictionary.ContainsKey(current2.info.instanceID))
																{
																	goto end_IL_12d6;
																}
																num = 14;
																continue;
																IL_1070:
																List<ChessBoardData>.Enumerator enumerator3 = ret.ChessData.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_1155:
																		num = 3;
																		while (true)
																		{
																			switch (num)
																			{
																			case 9:
																				if (num11 < current3.pos.y + vector2_Int3.y)
																				{
																					num = 8;
																					continue;
																				}
																				goto IL_1213;
																			case 1:
																				num = ((num11 >= ExprUtility.Add((y), (vector2_Int4.y))) ? 0 : 6);
																				continue;
																			case 2:
																				if (num11 >= current3.pos.y)
																				{
																					num = 5;
																					continue;
																				}
																				goto IL_1213;
																			default:
																			{
																				current3 = enumerator3.Current;
																				cfg.Board.CChess cChess3 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current3)).id));
																				vector2_Int3 = new Vector2_Int(((cfg.Board.CChess)(cChess3)).SizeX, ((cfg.Board.CChess)(cChess3)).SizeY);
																				num10 = x;
																				goto IL_1131;
																			}
																			case 4:
																				goto IL_11cc;
																			case 3:
																				if (enumerator3.MoveNext())
																				{
																					num = 10;
																					continue;
																				}
																				goto end_IL_1089;
																			case 7:
																				num11 = y;
																				break;
																			case 5:
																				if (num10 < current3.pos.x + vector2_Int3.x)
																				{
																					num = 9;
																					continue;
																				}
																				goto IL_1213;
																			case 11:
																				num11 += 1;
																				break;
																			case 6:
																				if (num10 >= current3.pos.x)
																				{
																					num = 2;
																					continue;
																				}
																				goto IL_1213;
																			case 8:
																				flag = (byte)(0) != 0;
																				goto IL_1213;
																			case 0:
																				{
																					num10 = ExprUtility.Add((num10), (ExprUtility.Xor((-2097817526), (-2097817525))));
																					goto IL_1131;
																				}
																				IL_1213:
																				num = 11;
																				continue;
																				IL_1131:
																				num = 4;
																				continue;
																			}
																			num = 1;
																			continue;
																			IL_11cc:
																			if (num10 < x + vector2_Int4.x)
																			{
																				num = 7;
																				continue;
																			}
																			goto IL_1155;
																			continue;
																			end_IL_1089:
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
																IL_101c:
																if (((cfg.Board.CChess)(cChess2)).Type == (cfg.Board.ECellType)(1))
																{
																	num = 6;
																	continue;
																}
																goto IL_1001;
																IL_0e85:
																current2 = enumerator2.Current;
																cChess2 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current2)).id));
																if (cChess2 == null)
																{
																	goto end_IL_12d6;
																}
																num = 1;
																continue;
																IL_0f5a:
																vector2_Int4 = new Vector2_Int(((cfg.Board.CChess)(cChess2)).SizeX, ((cfg.Board.CChess)(cChess2)).SizeY);
																current2.info.level = dictionary[current2.info.instanceID];
																x = current2.pos.x;
																y = current2.pos.y;
																flag = (byte)(1) != 0;
																if (x >= 0)
																{
																	num = 9;
																	continue;
																}
																goto IL_13eb;
																IL_0e51:
																if (num8 >= x + vector2_Int4.x)
																{
																	if (!flag)
																	{
																		break;
																	}
																	num = 2;
																}
																else
																{
																	num = 8;
																}
																continue;
																IL_0f3b:
																num = ((num7 < y + vector2_Int4.y) ? 12 : 15);
																continue;
																IL_0dd0:
																if (!((VGame.Battle.Model.TeamExtraBuildData)(extraData)).IsCharacterCanOnStage((((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess2)).DefaultLevel)).BaseInfo)).CharacterID)))
																{
																	goto end_IL_12d6;
																}
																goto IL_1001;
																IL_0e26:
																if (x + vector2_Int4.x - (1) < ret.size.x)
																{
																	num = 4;
																	continue;
																}
																goto IL_13eb;
																IL_0eda:
																if (y + vector2_Int4.y - ExprUtility.Xor((-2097817526), (-2097817525)) < ret.size.y)
																{
																	num = 5;
																	continue;
																}
																goto IL_13eb;
																IL_1001:
																num = 7;
																continue;
																IL_0ec6:
																if (y >= 0)
																{
																	num = 0;
																	continue;
																}
																goto IL_13eb;
															}
															goto IL_13a9;
														case 9:
															list8 = list6;
															chessBoardData10 = chessBoardData6;
															chessBoardData9 = chessBoardData7;
															chessSaveInfo4 = chessSaveInfo3;
															TraceRt.WS((20692133));
															goto IL_14c3;
														case 7:
															list7.Add(chessBoardData8);
															break;
														case 0:
															list10 = list9;
															chessBoardData13 = chessBoardData11;
															chessBoardData14 = chessBoardData12;
															num12 = TraceRt.WI((num6), (423633198));
															goto IL_1473;
														case 10:
															list10 = ret.ChessData;
															chessBoardData13 = new ChessBoardData();
															chessBoardData14 = chessBoardData13;
															num12 = current2.idx;
															if (TraceRt.On)
															{
																num6 = num12;
																chessBoardData12 = chessBoardData14;
																chessBoardData11 = chessBoardData13;
																list9 = list10;
																num = 0;
																continue;
															}
															goto IL_1473;
														case 6:
															list8 = list4;
															chessBoardData10 = chessBoardData2;
															chessBoardData4.pos = vector2_Int2;
															chessBoardData9 = chessBoardData10;
															chessSaveInfo4 = current2.info;
															if (TraceRt.On)
															{
																chessSaveInfo3 = chessSaveInfo4;
																chessBoardData7 = chessBoardData9;
																chessBoardData6 = chessBoardData10;
																list6 = list8;
																num = 9;
																continue;
															}
															goto IL_14c3;
														case 1:
															list5 = list7;
															chessBoardData5 = chessBoardData8;
															TraceRt.WS((405616942));
															goto IL_14e7;
														case 3:
															list3 = list9;
															chessBoardData = chessBoardData11;
															chessBoardData12.idx = num6;
															chessBoardData3 = chessBoardData;
															vector2_Int = current2.pos;
															if (TraceRt.On)
															{
																vector2_Int2 = vector2_Int;
																chessBoardData4 = chessBoardData3;
																chessBoardData2 = chessBoardData;
																list4 = list3;
																num = 4;
																continue;
															}
															goto IL_149b;
														case 2:
															list5 = list6;
															chessBoardData5 = chessBoardData6;
															chessBoardData7.info = chessSaveInfo3;
															if (TraceRt.On)
															{
																chessBoardData8 = chessBoardData5;
																list7 = list5;
																num = 1;
																continue;
															}
															goto IL_14e7;
														default:
															flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
															goto IL_13a9;
														case 4:
															{
																list3 = list4;
																chessBoardData = chessBoardData2;
																chessBoardData3 = chessBoardData4;
																vector2_Int = vector2_Int2;
																TraceRt.WS((356867015));
																goto IL_149b;
															}
															IL_14c3:
															chessSaveInfo3 = chessSaveInfo4;
															chessBoardData7 = chessBoardData9;
															chessBoardData6 = chessBoardData10;
															list6 = list8;
															num = 2;
															continue;
															IL_149b:
															vector2_Int2 = vector2_Int;
															chessBoardData4 = chessBoardData3;
															chessBoardData2 = chessBoardData;
															list4 = list3;
															num = 6;
															continue;
															IL_14e7:
															chessBoardData8 = chessBoardData5;
															list7 = list5;
															num = 7;
															continue;
															IL_13a9:
															if (flag)
															{
																num = 10;
																continue;
															}
															break;
															IL_13eb:
															num = 8;
															continue;
															IL_1473:
															num6 = num12;
															chessBoardData12 = chessBoardData14;
															chessBoardData11 = chessBoardData13;
															list9 = list10;
															num = 3;
															continue;
															end_IL_12d6:
															break;
														}
														goto IL_1403;
														continue;
														end_IL_12d4:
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
											num = 3;
											while (true)
											{
												List<ChessSaveInfo> list11;
												ChessSaveInfo chessSaveInfo5;
												switch (num)
												{
												case 4:
													chessBoardData15 = ret.ChessData[num13];
													key = ((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessBoardData15.info.id)))).Type;
													key = TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)key));
													if (ret.backUpChessList.ContainsKey(key))
													{
														num = 1;
														continue;
													}
													goto IL_15f0;
												case 2:
													num13 -= 1;
													goto IL_15ba;
												case 0:
													list12.Remove(chessSaveInfo6);
													goto IL_15f0;
												case 6:
													if (num13 < 0)
													{
														goto end_IL_152e;
													}
													num = 4;
													continue;
												default:
													num13 = ret.ChessData.Count - (1);
													goto IL_15ba;
												case 5:
													list11 = list12;
													chessSaveInfo5 = chessSaveInfo6;
													TraceRt.WS((266722691));
													break;
												case 1:
													{
														list11 = ret.backUpChessList[key];
														chessSaveInfo5 = chessBoardData15.info;
														if (TraceRt.On)
														{
															chessSaveInfo6 = chessSaveInfo5;
															list12 = list11;
															num = 5;
															continue;
														}
														break;
													}
													IL_15f0:
													num = 2;
													continue;
													IL_15ba:
													num = 6;
													continue;
												}
												chessSaveInfo6 = chessSaveInfo5;
												list12 = list11;
												num = 0;
												continue;
												end_IL_152e:
												break;
											}
											break;
										}
										}
										break;
									}
									IL_0306:
									num = 22;
									continue;
									IL_0407:
									num = 3;
									continue;
									IL_07a4:
									num18 = num17;
									boardData3 = boardData2;
									num = 19;
									continue;
									IL_08b4:
									list30 = list29;
									list28 = list27;
									num = 32;
									continue;
									IL_0858:
									list24 = list33;
									list23 = list32;
									num = 41;
									continue;
									IL_05a7:
									num = 38;
									continue;
									IL_0896:
									list14 = list13;
									num = 11;
									continue;
									IL_081c:
									list20 = list19;
									list18 = list17;
									num = 12;
									continue;
									IL_07c4:
									teamSaveData2 = teamSaveData;
									boardData5 = boardData4;
									num = 25;
									continue;
									IL_083a:
									list31 = list34;
									num = 23;
									continue;
									IL_02e3:
									num = 4;
									continue;
									IL_093a:
									chessSaveInfo9 = chessSaveInfo8;
									num24 = num23;
									list26 = list25;
									num = 6;
									continue;
									IL_0644:
									num = 17;
									continue;
									IL_08d2:
									dictionary5 = dictionary4;
									num = 37;
									continue;
									IL_07fe:
									list37 = list40;
									num = 40;
									continue;
									IL_07e2:
									list39 = list38;
									num = 30;
									continue;
									IL_0878:
									num15 = num14;
									list16 = list15;
									num = 18;
									continue;
									IL_0784:
									num16 = num27;
									boardData = boardData6;
									num = 21;
									continue;
									IL_0916:
									list21 = list22;
									num19 = num21;
									dictionary6 = dictionary7;
									num = 0;
									continue;
									IL_08f2:
									list36 = list35;
									num26 = num25;
									dictionary9 = dictionary8;
									num = 20;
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
						goto IL_16bf;
					}
					IL_16bf:
					return ret;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((942201137), (571178895))), (boradIdx));
			goto IL_0044;
		}

		public int GetCharacterCurVtype(cfg.ip_character.IPCharacterEnum ipID, int boardIdx, int idx = 0)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_0009;
			}
			goto IL_018c;
			IL_018c:
			num = 2;
			goto IL_0009;
			IL_0009:
			CharacterBuildInfo characterBuildInfo = default;
			int num2 = default;
			cfg.character.CCharacter cCharacter = default;
			BoardInfo boardInfo = default;
			cfg.character.CCharacter current2 = default;
			cfg.character.CCharacter current = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (boardIdx < boardList.Count)
					{
						num = 6;
						continue;
					}
					goto IL_0409;
				case 1:
					if (characterBuildInfo.curVTypeID.Count > 0)
					{
						num = 0;
						continue;
					}
					return num2;
				case 4:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num2));
					if (cCharacter != null)
					{
						num = 7;
						continue;
					}
					goto IL_01f5;
				case 2:
					num2 = -1;
					if (idx < 0)
					{
						num = 9;
						continue;
					}
					goto IL_0093;
				case 7:
					if (((cfg.character.CCharacter)(cCharacter)).IpId != ipID)
					{
						goto IL_01f5;
					}
					goto IL_0409;
				case 8:
					num2 = characterBuildInfo.curVTypeID[idx];
					goto IL_01b0;
				case 6:
				{
					boardInfo = boardList[boardIdx];
					if (boardInfo.characterBuildData.ContainsKey((int)ipID))
					{
						num = 5;
						continue;
					}
					switch (0)
					{
					}
					List<cfg.character.CCharacter>.Enumerator enumerator = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters().GetEnumerator();
					try
					{
						while (true)
						{
							IL_0390:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current2 = enumerator.Current;
									if (((IEnumerable<cfg.character.ECharacterTag>)(((cfg.character.CCharacter)(current2)).CharacterTags)).Contains((cfg.character.ECharacterTag)(90000000)))
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									return ((cfg.unit.CUnit)(current2)).Id;
								case 3:
									if (((cfg.character.CCharacter)(current2)).IpId == ipID)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0346;
								}
								goto IL_0390;
								continue;
								end_IL_0346:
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
					goto IL_0409;
				}
				case 5:
					characterBuildInfo = boardInfo.characterBuildData[(int)ipID];
					num = ((idx < characterBuildInfo.curVTypeID.Count) ? 8 : 1);
					continue;
				case 0:
					num2 = characterBuildInfo.curVTypeID[0];
					goto IL_01b0;
				case 9:
					idx = 0;
					goto IL_0093;
				case 3:
					{
						List<cfg.character.CCharacter>.Enumerator enumerator = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters().GetEnumerator();
						try
						{
							while (true)
							{
								IL_02bf:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										return ((cfg.unit.CUnit)(current)).Id;
									default:
										current = enumerator.Current;
										if (((IEnumerable<cfg.character.ECharacterTag>)(((cfg.character.CCharacter)(current)).CharacterTags)).Contains((cfg.character.ECharacterTag)(90000000)))
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										if (((cfg.character.CCharacter)(current)).IpId == ipID)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0232;
									}
									goto IL_02bf;
									continue;
									end_IL_0232:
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
						goto IL_0409;
					}
					IL_0093:
					num = 10;
					continue;
					IL_0409:
					return num2;
					IL_01f5:
					num = 3;
					continue;
					IL_01b0:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E2((16922853), (boardIdx), (idx));
			goto IL_018c;
		}

		public int GetCharacterCurStyle(int configID, int boardIdx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_0146;
			IL_0146:
			num = 0;
			goto IL_0009;
			IL_0009:
			CharacterBuildInfo characterBuildInfo = default;
			BoardInfo boardInfo = default;
			int key = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((cfg.Style.TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((configID), (characterBuildInfo.vTypeList[configID].curStyleID)) == null) ? 4 : 6);
					continue;
				case 3:
					characterBuildInfo = boardInfo.characterBuildData[key];
					if (characterBuildInfo.vTypeList.ContainsKey(configID))
					{
						num = 2;
						continue;
					}
					goto IL_01b4;
				case 6:
					result = characterBuildInfo.vTypeList[configID].curStyleID;
					goto IL_01b4;
				case 0:
					result = 1;
					if (boardIdx < boardList.Count)
					{
						num = 1;
						continue;
					}
					goto IL_01b4;
				case 4:
					Log.Error((string)(ZString.Format((string)("无效的StyleID {0}"), (characterBuildInfo.vTypeList[configID].curStyleID))));
					goto IL_01b4;
				case 1:
					{
						boardInfo = boardList[boardIdx];
						key = (int)((cfg.character.CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((configID)))).IpId;
						if (boardInfo.characterBuildData.ContainsKey(key))
						{
							num = 3;
							continue;
						}
						goto IL_01b4;
					}
					IL_01b4:
					return result;
				}
				break;
			}
			TraceRt.E2((291490710), (configID), (boardIdx));
			goto IL_0146;
		}

		public unsafe int GetCharacterBoardStyle(int configID, int boardIdx, TeamExtraBuildData extra)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((TeamSaveData)(this)).TryGetCharacterStoredStyle((configID), (boardIdx), out result))
					{
						goto IL_0049;
					}
					return result;
				case 2:
				{
					cfg.character.CCharacter cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((configID));
					return TeamSaveData.FirstListedStyle((VGame.Battle.Model.TeamExtraBuildData)(extra), ((int)((cfg.character.CCharacter)(cCharacter)).IpId), (configID));
				}
				}
				break;
				IL_0049:
				num = 2;
			}
			TraceRt.E2((215251608), (configID), (boardIdx));
			goto IL_001c;
		}

		public bool TryGetCharacterStoredStyle(int configID, int boardIdx, out int styleID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0171;
			IL_0171:
			num = 6;
			goto IL_0008;
			IL_0008:
			CharacterVTypeInfo value = default;
			cfg.character.CCharacter cCharacter = default;
			CharacterBuildInfo value2 = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					styleID = 0;
					if (boardIdx >= 0)
					{
						num = 5;
						continue;
					}
					goto IL_0081;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 10:
					num = ((((cfg.Style.TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((configID), (value.curStyleID)) != null) ? 8 : 7);
					continue;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((configID));
					num = ((cCharacter != null) ? 11 : 12);
					continue;
				case 11:
					if (boardList[boardIdx].characterBuildData.TryGetValue((int)((cfg.character.CCharacter)(cCharacter)).IpId, out value2))
					{
						obj = value2?.vTypeList;
						num = 4;
						continue;
					}
					goto IL_00a2;
				case 5:
					if (boardIdx < boardList.Count)
					{
						num = 3;
						continue;
					}
					goto IL_0081;
				case 1:
					if (!value2.vTypeList.TryGetValue(configID, out value) || value == null)
					{
						goto IL_00a2;
					}
					num = 10;
					continue;
				case 4:
					if (obj != null)
					{
						num = 1;
						continue;
					}
					goto IL_00a2;
				case 9:
					return (byte)(0) != 0;
				case 8:
					{
						styleID = value.curStyleID;
						return (byte)(1) != 0;
					}
					IL_00a2:
					num = 9;
					continue;
					IL_0081:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E2((470985605), (configID), (boardIdx));
			goto IL_0171;
		}

		public void SetCharacterCurStyle(int configID, int styleID, int boardIdx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_01bf;
			IL_01bf:
			num = 5;
			goto IL_000b;
			IL_000b:
			CharacterBuildInfo characterBuildInfo = default;
			BoardInfo boardInfo = default;
			int num8 = default;
			int num9 = default;
			List<int> list = default;
			Dictionary<int, CharacterVTypeInfo> dictionary = default;
			int num2 = default;
			CharacterVTypeInfo characterVTypeInfo = default;
			CharacterVTypeInfo characterVTypeInfo4 = default;
			int num7 = default;
			CharacterBuildInfo characterBuildInfo3 = default;
			int num5 = default;
			Dictionary<int, CharacterBuildInfo> dictionary4 = default;
			while (true)
			{
				List<int> list2;
				int num10;
				Dictionary<int, CharacterVTypeInfo> dictionary2;
				int num3;
				CharacterVTypeInfo characterVTypeInfo2;
				Dictionary<int, CharacterBuildInfo> dictionary3;
				int num4;
				CharacterBuildInfo characterBuildInfo2;
				CharacterVTypeInfo characterVTypeInfo3;
				int num6;
				switch (num)
				{
				case 1:
					characterBuildInfo = boardInfo.characterBuildData[num8];
					if (characterBuildInfo.curVTypeID.Count == 0)
					{
						num = 9;
						continue;
					}
					goto IL_02c2;
				case 9:
					list2 = characterBuildInfo.curVTypeID;
					num10 = configID;
					if (TraceRt.On)
					{
						num9 = num10;
						list = list2;
						num = 11;
						continue;
					}
					goto IL_02fe;
				case 5:
					if (((cfg.Style.TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((configID), (styleID)) != null)
					{
						num = 0;
						continue;
					}
					return;
				case 13:
					dictionary2 = dictionary;
					num3 = num2;
					characterVTypeInfo2 = characterVTypeInfo;
					TraceRt.WS((ExprUtility.Multiply((1074220493), (1592458370))));
					goto IL_031e;
				case 14:
					characterVTypeInfo4.curStyleID = num7;
					return;
				case 10:
					dictionary2 = characterBuildInfo.vTypeList;
					num3 = configID;
					characterVTypeInfo2 = new CharacterVTypeInfo();
					if (TraceRt.On)
					{
						characterVTypeInfo = characterVTypeInfo2;
						num2 = num3;
						dictionary = dictionary2;
						num = 13;
						continue;
					}
					goto IL_031e;
				case 2:
					dictionary.Add(num2, characterVTypeInfo);
					goto IL_0158;
				case 15:
					dictionary3 = boardInfo.characterBuildData;
					num4 = num8;
					characterBuildInfo2 = new CharacterBuildInfo();
					if (TraceRt.On)
					{
						characterBuildInfo3 = characterBuildInfo2;
						num5 = num4;
						dictionary4 = dictionary3;
						num = 4;
						continue;
					}
					goto IL_02de;
				case 11:
					list2 = list;
					num10 = num9;
					TraceRt.WS((313460930));
					goto IL_02fe;
				case 0:
					if (boardIdx < boardList.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 16:
					dictionary4.Add(num5, characterBuildInfo3);
					goto IL_0100;
				case 8:
					characterVTypeInfo3 = characterBuildInfo.vTypeList[configID];
					num6 = styleID;
					if (TraceRt.On)
					{
						num7 = num6;
						characterVTypeInfo4 = characterVTypeInfo3;
						num = 6;
						continue;
					}
					goto IL_033e;
				case 7:
					list.Add(num9);
					goto IL_02c2;
				case 3:
					boardInfo = boardList[boardIdx];
					num8 = (int)((cfg.character.CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((configID)))).IpId;
					if (!boardInfo.characterBuildData.ContainsKey(num8))
					{
						num = 15;
						continue;
					}
					goto IL_0100;
				case 6:
					characterVTypeInfo3 = characterVTypeInfo4;
					num6 = TraceRt.WI((num7), (1548698215 ^ 0x4CA49543));
					goto IL_033e;
				case 4:
					dictionary3 = dictionary4;
					num4 = num5;
					characterBuildInfo2 = characterBuildInfo3;
					TraceRt.WS((359897555));
					goto IL_02de;
				case 17:
					{
						if (!characterBuildInfo.vTypeList.ContainsKey(configID))
						{
							num = 10;
							continue;
						}
						goto IL_0158;
					}
					IL_031e:
					characterVTypeInfo = characterVTypeInfo2;
					num2 = num3;
					dictionary = dictionary2;
					num = 2;
					continue;
					IL_033e:
					num7 = num6;
					characterVTypeInfo4 = characterVTypeInfo3;
					num = 14;
					continue;
					IL_0100:
					num = 1;
					continue;
					IL_02c2:
					num = 17;
					continue;
					IL_02de:
					characterBuildInfo3 = characterBuildInfo2;
					num5 = num4;
					dictionary4 = dictionary3;
					num = 16;
					continue;
					IL_0158:
					num = 8;
					continue;
					IL_02fe:
					num9 = num10;
					list = list2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E3((370129167), (configID), (styleID), (boardIdx));
			goto IL_01bf;
		}

		public CharacterBuildData GetCharacterVTypeInfo(int ipID, int idx, TeamExtraBuildData extra = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_00d4;
			IL_00d4:
			num = 7;
			goto IL_000c;
			IL_000c:
			cfg.character.CCharacter cCharacter = default;
			CharacterBuildData result = default;
			CharacterBuildInfo characterBuildInfo = default;
			BoardInfo boardInfo = default;
			cfg.character.CCharacter current = default;
			cfg.character.CCharacter current2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((result.VTypeID));
					if (cCharacter != null)
					{
						num = 4;
						continue;
					}
					goto IL_010e;
				case 6:
					characterBuildInfo = boardInfo.characterBuildData[ipID];
					if (characterBuildInfo.curVTypeID.Count != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0076;
				case 8:
					result.VTypeID = characterBuildInfo.curVTypeID[idx - (1)];
					goto IL_0076;
				case 2:
					result.VTypeID = characterBuildInfo.curVTypeID[0];
					goto IL_0076;
				case 0:
					boardInfo = boardList[selectBoardIdx];
					if (boardInfo.characterBuildData.ContainsKey(ipID))
					{
						num = 6;
						continue;
					}
					num = 1;
					goto IL_0320;
				case 3:
					num = ((characterBuildInfo.curVTypeID.Count <= (1)) ? 2 : 8);
					continue;
				case 4:
					if (((cfg.character.CCharacter)(cCharacter)).IpId != result.ipid)
					{
						goto IL_010e;
					}
					goto IL_034d;
				case 7:
					result.VTypeID = -1;
					result.StyleID = -1;
					result.Level = 1;
					result.bMercenary = (byte)(0) != 0;
					result.ipid = (cfg.ip_character.IPCharacterEnum)ipID;
					if (selectBoardIdx < boardList.Count)
					{
						num = 0;
						continue;
					}
					goto IL_052d;
				case 1:
					{
						List<cfg.character.CCharacter>.Enumerator enumerator = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters().GetEnumerator();
						try
						{
							while (true)
							{
								IL_0291:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 3:
										result.VTypeID = ((cfg.unit.CUnit)(current)).Id;
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0251;
										}
										num = 1;
										continue;
									default:
										current = enumerator.Current;
										if (((IEnumerable<cfg.character.ECharacterTag>)(((cfg.character.CCharacter)(current)).CharacterTags)).Contains((cfg.character.ECharacterTag)(90000000)))
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										if (((cfg.character.CCharacter)(current)).IpId == (cfg.ip_character.IPCharacterEnum)ipID)
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_0291;
									continue;
									end_IL_0251:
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
						goto IL_034d;
					}
					IL_034d:
					num = 2;
					goto IL_0320;
					IL_010e:
					num = 1;
					continue;
					IL_0076:
					num = 9;
					continue;
					IL_0320:
					while (true)
					{
						switch (num)
						{
						case 0:
							if (((cfg.Style.TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((result.VTypeID), (result.StyleID)) != null)
							{
								break;
							}
							goto IL_03df;
						case 3:
							result.StyleID = characterBuildInfo.vTypeList[result.VTypeID].curStyleID;
							goto IL_03c7;
						case 5:
							if (result.StyleID >= 0)
							{
								num = 0;
								continue;
							}
							goto IL_03df;
						default:
							if (characterBuildInfo.vTypeList.ContainsKey(result.VTypeID))
							{
								num = 3;
								continue;
							}
							goto IL_03c7;
						case 4:
							result.StyleID = TeamSaveData.FirstListedStyle((VGame.Battle.Model.TeamExtraBuildData)(extra), (ipID), (result.VTypeID));
							break;
						case 1:
							{
								List<cfg.character.CCharacter>.Enumerator enumerator = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters().GetEnumerator();
								try
								{
									while (true)
									{
										IL_0495:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (((cfg.character.CCharacter)(current2)).IpId == (cfg.ip_character.IPCharacterEnum)ipID)
												{
													num = 3;
													continue;
												}
												break;
											case 2:
												if (enumerator.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_044c;
											default:
												current2 = enumerator.Current;
												if (((IEnumerable<cfg.character.ECharacterTag>)(((cfg.character.CCharacter)(current2)).CharacterTags)).Contains((cfg.character.ECharacterTag)(90000000)))
												{
													num = 0;
													continue;
												}
												break;
											case 3:
												result.VTypeID = ((cfg.unit.CUnit)(current2)).Id;
												result.StyleID = TeamSaveData.FirstListedStyle((VGame.Battle.Model.TeamExtraBuildData)(extra), (ipID), (result.VTypeID));
												break;
											}
											goto IL_0495;
											continue;
											end_IL_044c:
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
								break;
							}
							IL_03df:
							num = 4;
							continue;
							IL_03c7:
							num = 5;
							continue;
						}
						break;
					}
					goto IL_052d;
					IL_052d:
					return result;
				}
				break;
			}
			TraceRt.E2((519196330), (ipID), (idx));
			goto IL_00d4;
		}

		private static int FirstListedStyle(TeamExtraBuildData extra, int ipId, int vTypeId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00c0;
			IL_00c0:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					if (((cfg.Style.TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((vTypeId), (num3)) != null)
					{
						return num3;
					}
					goto IL_0068;
				case 1:
					num2 = 0;
					goto IL_00de;
				case 0:
					num = ((extra == null) ? 1 : 5);
					continue;
				case 6:
					num3 = num4;
					if (num3 > 0)
					{
						num = 3;
						continue;
					}
					goto IL_0068;
				case 5:
					num2 = ((VGame.Battle.Model.TeamExtraBuildData)(extra)).GetFirstUnlockedStyleId((ipId), (vTypeId));
					goto IL_00de;
				case 2:
					{
						return 1;
					}
					IL_00de:
					num4 = num2;
					num = 6;
					continue;
					IL_0068:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E2((70664346), (ipId), (vTypeId));
			goto IL_00c0;
		}

		public BoardInfo GetCurBoardInfo()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (selectBoardIdx >= boardList.Count)
					{
						return null;
					}
					break;
				case 1:
					return boardList[selectBoardIdx];
				}
				num = 1;
			}
		}

		public int GetCurBoardID()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return boardList[selectBoardIdx].boardID;
				}
				int result = 0;
				if (selectBoardIdx < boardList.Count)
				{
					num = 0;
					continue;
				}
				return result;
			}
		}

		public int GetCurBoardInstanceID()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return boardList[selectBoardIdx].InstanceID;
				}
				int result = ExprUtility.Multiply((-1691519837), (0));
				if (selectBoardIdx < boardList.Count)
				{
					num = 1;
					continue;
				}
				return result;
			}
		}

		public void ChangeSelectIdx(int newIdx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0091;
			IL_0091:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			TeamSaveData teamSaveData = default;
			while (true)
			{
				TeamSaveData teamSaveData2;
				int num3;
				switch (num)
				{
				case 5:
					if (newIdx >= 0)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					if (newIdx < boardList.Count)
					{
						num = 5;
						continue;
					}
					return;
				case 1:
					teamSaveData2 = this;
					num3 = newIdx;
					if (TraceRt.On)
					{
						num2 = num3;
						teamSaveData = teamSaveData2;
						num = 2;
						continue;
					}
					goto IL_00d0;
				case 2:
					teamSaveData2 = teamSaveData;
					num3 = TraceRt.WI((num2), (258641682));
					goto IL_00d0;
				case 4:
					{
						teamSaveData.selectBoardIdx = num2;
						return;
					}
					IL_00d0:
					num2 = num3;
					teamSaveData = teamSaveData2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((831305127), (948498627))), (newIdx));
			goto IL_0091;
		}

		public int GetCharacterChessCntOnBoard(int idx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = 0;
					if (idx < boardList.Count)
					{
						goto IL_001c;
					}
					goto IL_0173;
				case 0:
					{
						List<ChessBoardData>.Enumerator enumerator = boardList[idx].ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_013c:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										num2 = ExprUtility.Add((num2), (1));
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00a0;
									default:
									{
										ChessBoardData current = enumerator.Current;
										if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current)).id)))).Type)) == (cfg.Board.ECellType)(1))
										{
											num = 0;
											continue;
										}
										break;
									}
									}
									goto IL_013c;
									continue;
									end_IL_00a0:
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
						goto IL_0173;
					}
					IL_0173:
					return num2;
				}
				break;
				IL_001c:
				num = 0;
			}
			TraceRt.E1((ExprUtility.Add((-846341955), (966587821))), (idx));
			goto IL_0076;
		}

		public int GetNoCharacterChessCntOnBoard()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = 0;
					if (selectBoardIdx < boardList.Count)
					{
						goto IL_0052;
					}
					goto IL_0179;
				case 2:
					{
						List<ChessBoardData>.Enumerator enumerator = boardList[selectBoardIdx].ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0139:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
									{
										ChessBoardData current = enumerator.Current;
										if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current)).id)))).Type)) != (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 2;
											continue;
										}
										break;
									}
									case 2:
										num2 += 1;
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00a0;
									}
									goto IL_0139;
									continue;
									end_IL_00a0:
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
						goto IL_0179;
					}
					IL_0179:
					return num2;
				}
				break;
				IL_0052:
				num = 2;
			}
			TraceRt.E0((24950140));
			goto IL_001c;
		}

		public int GetChessCntOnBoard(cfg.Board.ECellType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0072;
			IL_0072:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (selectBoardIdx < boardList.Count)
					{
						goto IL_003c;
					}
					goto IL_015f;
				case 2:
					{
						List<ChessBoardData>.Enumerator enumerator = boardList[selectBoardIdx].ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00bd:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										num2 += 1;
										break;
									default:
									{
										ChessBoardData current = enumerator.Current;
										if (((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current)).id)))).Type == type)
										{
											num = 0;
											continue;
										}
										break;
									}
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a9;
										}
										num = 2;
										continue;
									}
									goto IL_00bd;
									continue;
									end_IL_00a9:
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
						goto IL_015f;
					}
					IL_015f:
					return num2;
				}
				break;
				IL_003c:
				num = 2;
			}
			TraceRt.E0((299339833));
			goto IL_0072;
		}

		public void AddBoard(int boardID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00d5;
			IL_00d5:
			num = 0;
			goto IL_000b;
			IL_000b:
			List<BoardInfo> list2 = default;
			BoardInfo boardInfo4 = default;
			BoardInfo boardInfo3 = default;
			int num2 = default;
			BoardInfo boardInfo = default;
			while (true)
			{
				List<BoardInfo> list;
				BoardInfo boardInfo2;
				BoardInfo boardInfo5;
				int num3;
				switch (num)
				{
				case 5:
					list = list2;
					boardInfo2 = boardInfo4;
					TraceRt.WS((ExprUtility.Xor((-1978290481), (-1800558973))));
					goto IL_0143;
				case 0:
					if (((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardID)) != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					boardInfo3 = new BoardInfo();
					boardInfo5 = boardInfo3;
					num3 = boardID;
					if (TraceRt.On)
					{
						num2 = num3;
						boardInfo = boardInfo5;
						num = 1;
						continue;
					}
					goto IL_0127;
				case 1:
					boardInfo5 = boardInfo;
					num3 = TraceRt.WI((num2), (ExprUtility.Xor((4210528), (143885127))));
					goto IL_0127;
				case 2:
					list2.Add(boardInfo4);
					return;
				case 6:
					{
						boardInfo.boardID = num2;
						list = boardList;
						boardInfo2 = boardInfo3;
						if (TraceRt.On)
						{
							boardInfo4 = boardInfo2;
							list2 = list;
							num = 5;
							continue;
						}
						goto IL_0143;
					}
					IL_0143:
					boardInfo4 = boardInfo2;
					list2 = list;
					num = 2;
					continue;
					IL_0127:
					num2 = num3;
					boardInfo = boardInfo5;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E1((320989588), (boardID));
			goto IL_00d5;
		}

		public void AddOnlyCharacterBoard(int boardID, int IpID, int vTypeID, int StyleID = 0)
		{
			int num;
			if (TraceRt.On)
			{
				num = 14;
				goto IL_0008;
			}
			goto IL_0109;
			IL_0109:
			num = 5;
			goto IL_0008;
			IL_0008:
			Dictionary<int, CharacterBuildInfo> dictionary = default;
			int num4 = default;
			CharacterBuildInfo characterBuildInfo = default;
			BoardInfo boardInfo = default;
			int num8 = default;
			List<int> list = default;
			BoardInfo boardInfo3 = default;
			int num3 = default;
			BoardInfo boardInfo5 = default;
			List<BoardInfo> list3 = default;
			Dictionary<int, CharacterVTypeInfo> dictionary4 = default;
			int num7 = default;
			CharacterVTypeInfo characterVTypeInfo2 = default;
			CharacterVTypeInfo characterVTypeInfo4 = default;
			int num10 = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				List<int> list4;
				int num11;
				List<BoardInfo> list2;
				BoardInfo boardInfo4;
				Dictionary<int, CharacterVTypeInfo> dictionary3;
				int num6;
				CharacterVTypeInfo characterVTypeInfo;
				Dictionary<int, CharacterBuildInfo> dictionary2;
				int num5;
				CharacterBuildInfo characterBuildInfo2;
				BoardInfo boardInfo2;
				int num2;
				CharacterVTypeInfo characterVTypeInfo3;
				int num9;
				switch (num)
				{
				case 6:
					dictionary[num4] = characterBuildInfo;
					list4 = boardInfo.characterBuildData[IpID].curVTypeID;
					num11 = vTypeID;
					if (TraceRt.On)
					{
						num8 = num11;
						list = list4;
						num = 11;
						continue;
					}
					goto IL_0353;
				case 12:
					boardInfo3.boardID = num3;
					list2 = boardList;
					boardInfo4 = boardInfo;
					if (TraceRt.On)
					{
						boardInfo5 = boardInfo4;
						list3 = list2;
						num = 3;
						continue;
					}
					goto IL_0313;
				case 7:
					dictionary3 = dictionary4;
					num6 = num7;
					characterVTypeInfo = characterVTypeInfo2;
					TraceRt.WS((72471138));
					goto IL_0373;
				case 8:
					dictionary2 = dictionary;
					num5 = num4;
					characterBuildInfo2 = characterBuildInfo;
					TraceRt.WS((1993004947 ^ 0x6C245BC3));
					goto IL_0333;
				case 13:
					characterVTypeInfo4.curStyleID = num10;
					return;
				case 15:
					list3.Add(boardInfo5);
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(IpID));
					if (cIPCharacter != null)
					{
						num = 9;
						continue;
					}
					return;
				case 3:
					list2 = list3;
					boardInfo4 = boardInfo5;
					TraceRt.WS((294727390));
					goto IL_0313;
				case 5:
					if (((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardID)) != null)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					boardInfo2 = boardInfo3;
					num2 = TraceRt.WI((num3), (114472827));
					goto IL_02f6;
				case 9:
					if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID != 0)
					{
						num = 10;
						continue;
					}
					return;
				case 11:
					list4 = list;
					num11 = num8;
					TraceRt.WS((189653529));
					goto IL_0353;
				case 4:
					characterVTypeInfo3 = characterVTypeInfo4;
					num9 = TraceRt.WI((num10), (ExprUtility.Add((1165475028), (-784282745))));
					goto IL_0393;
				case 16:
					dictionary4[num7] = characterVTypeInfo2;
					characterVTypeInfo3 = boardInfo.characterBuildData[IpID].vTypeList[vTypeID];
					num9 = StyleID;
					if (TraceRt.On)
					{
						num10 = num9;
						characterVTypeInfo4 = characterVTypeInfo3;
						num = 4;
						continue;
					}
					goto IL_0393;
				case 1:
					list.Add(num8);
					dictionary3 = boardInfo.characterBuildData[IpID].vTypeList;
					num6 = vTypeID;
					characterVTypeInfo = new CharacterVTypeInfo();
					if (TraceRt.On)
					{
						characterVTypeInfo2 = characterVTypeInfo;
						num7 = num6;
						dictionary4 = dictionary3;
						num = 7;
						continue;
					}
					goto IL_0373;
				case 10:
					((TeamSaveData)(this)).AddChessOnBoard((boardList.Count - (1)), (((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID));
					dictionary2 = boardInfo.characterBuildData;
					num5 = IpID;
					characterBuildInfo2 = new CharacterBuildInfo();
					if (TraceRt.On)
					{
						characterBuildInfo = characterBuildInfo2;
						num4 = num5;
						dictionary = dictionary2;
						num = 8;
						continue;
					}
					goto IL_0333;
				case 2:
					{
						boardInfo = new BoardInfo();
						boardInfo2 = boardInfo;
						num2 = boardID;
						if (TraceRt.On)
						{
							num3 = num2;
							boardInfo3 = boardInfo2;
							num = 0;
							continue;
						}
						goto IL_02f6;
					}
					IL_0333:
					characterBuildInfo = characterBuildInfo2;
					num4 = num5;
					dictionary = dictionary2;
					num = 6;
					continue;
					IL_0373:
					characterVTypeInfo2 = characterVTypeInfo;
					num7 = num6;
					dictionary4 = dictionary3;
					num = 16;
					continue;
					IL_0393:
					num10 = num9;
					characterVTypeInfo4 = characterVTypeInfo3;
					num = 13;
					continue;
					IL_0353:
					num8 = num11;
					list = list4;
					num = 1;
					continue;
					IL_02f6:
					num3 = num2;
					boardInfo3 = boardInfo2;
					num = 12;
					continue;
					IL_0313:
					boardInfo5 = boardInfo4;
					list3 = list2;
					num = 15;
					continue;
				}
				break;
			}
			TraceRt.E4((85232376), (boardID), (IpID), (vTypeID), (StyleID));
			goto IL_0109;
		}

		public void AddOnlyCharacterBoard(int boardID, int IpID, CharacterBuildInfo characterBuildInfo)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_0047;
			IL_0047:
			num = 8;
			goto IL_000b;
			IL_000b:
			Dictionary<int, CharacterBuildInfo> dictionary = default;
			int num4 = default;
			CharacterBuildInfo characterBuildInfo2 = default;
			BoardInfo boardInfo3 = default;
			int num3 = default;
			BoardInfo boardInfo = default;
			BoardInfo boardInfo4 = default;
			List<BoardInfo> list = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				Dictionary<int, CharacterBuildInfo> dictionary2;
				int num5;
				CharacterBuildInfo characterBuildInfo3;
				List<BoardInfo> list2;
				BoardInfo boardInfo5;
				BoardInfo boardInfo2;
				int num2;
				switch (num)
				{
				case 8:
					if (((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardID)) != null)
					{
						num = 4;
						continue;
					}
					return;
				case 6:
					dictionary2 = dictionary;
					num5 = num4;
					characterBuildInfo3 = characterBuildInfo2;
					TraceRt.WS((522464664));
					goto IL_022c;
				case 0:
					boardInfo3.boardID = num3;
					list2 = boardList;
					boardInfo5 = boardInfo;
					if (TraceRt.On)
					{
						boardInfo4 = boardInfo5;
						list = list2;
						num = 1;
						continue;
					}
					goto IL_020c;
				case 1:
					list2 = list;
					boardInfo5 = boardInfo4;
					TraceRt.WS((22621423));
					goto IL_020c;
				case 10:
					if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID != 0)
					{
						num = 7;
						continue;
					}
					return;
				case 5:
					boardInfo2 = boardInfo3;
					num2 = TraceRt.WI((num3), (ExprUtility.Xor((1144873083), (1576012163))));
					goto IL_01ef;
				case 3:
					list.Add(boardInfo4);
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(IpID));
					if (cIPCharacter != null)
					{
						num = 10;
						continue;
					}
					return;
				case 7:
					((TeamSaveData)(this)).AddChessOnBoard((ExprUtility.Subtract((boardList.Count), (1))), (((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID));
					dictionary2 = boardInfo.characterBuildData;
					num5 = IpID;
					characterBuildInfo3 = characterBuildInfo;
					if (TraceRt.On)
					{
						characterBuildInfo2 = characterBuildInfo3;
						num4 = num5;
						dictionary = dictionary2;
						num = 6;
						continue;
					}
					goto IL_022c;
				case 2:
					dictionary[num4] = characterBuildInfo2;
					return;
				case 4:
					{
						boardInfo = new BoardInfo();
						boardInfo2 = boardInfo;
						num2 = boardID;
						if (TraceRt.On)
						{
							num3 = num2;
							boardInfo3 = boardInfo2;
							num = 5;
							continue;
						}
						goto IL_01ef;
					}
					IL_020c:
					boardInfo4 = boardInfo5;
					list = list2;
					num = 3;
					continue;
					IL_01ef:
					num3 = num2;
					boardInfo3 = boardInfo2;
					num = 0;
					continue;
					IL_022c:
					characterBuildInfo2 = characterBuildInfo3;
					num4 = num5;
					dictionary = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E2((335325068), (boardID), (IpID));
			goto IL_0047;
		}

		public void RemoveCurBoard()
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00f1;
			IL_00f1:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			List<BoardInfo> list = default;
			int num3 = default;
			TeamSaveData teamSaveData = default;
			while (true)
			{
				List<BoardInfo> list2;
				int num5;
				TeamSaveData teamSaveData2;
				int num4;
				switch (num)
				{
				case 5:
					list2 = boardList;
					num5 = selectBoardIdx;
					if (TraceRt.On)
					{
						num2 = num5;
						list = list2;
						num = 0;
						continue;
					}
					goto IL_0154;
				case 3:
					teamSaveData2 = this;
					num4 = boardList.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num4;
						teamSaveData = teamSaveData2;
						num = 7;
						continue;
					}
					goto IL_016f;
				case 4:
					teamSaveData.selectBoardIdx = num3;
					return;
				case 1:
					if (boardList.Count > (1))
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					list2 = list;
					num5 = num2;
					TraceRt.WS((0x624EA0B ^ 83762723));
					goto IL_0154;
				case 7:
					teamSaveData2 = teamSaveData;
					num4 = TraceRt.WI((num3), (370984783));
					goto IL_016f;
				case 2:
					{
						list.RemoveAt(num2);
						if (selectBoardIdx > boardList.Count - (1))
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_016f:
					num3 = num4;
					teamSaveData = teamSaveData2;
					num = 4;
					continue;
					IL_0154:
					num2 = num5;
					list = list2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((471481114));
			goto IL_00f1;
		}

		public unsafe void AddChess(int chessID, int level)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_0053;
			IL_0053:
			num = 1;
			goto IL_0009;
			IL_0009:
			cfg.Board.CChess cChess = default;
			HashSet<int> hashSet = default;
			ChessSaveInfo chessSaveInfo = default;
			List<ChessSaveInfo> list = default;
			int num4 = default;
			HashSet<int> hashSet2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1))
					{
						num = 2;
						continue;
					}
					goto IL_0159;
				case 1:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessID));
					if (cChess == null)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					{
						List<ChessSaveInfo>.Enumerator enumerator = allChess.GetEnumerator();
						try
						{
							while (true)
							{
								IL_010f:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00d2;
										}
										num = 0;
										continue;
									}
									if (enumerator.Current.id == chessID)
									{
										return;
									}
									goto IL_010f;
									continue;
									end_IL_00d2:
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
						goto IL_0159;
					}
					IL_0159:
					switch (0)
					{
					default:
					{
						int num2 = allChess.Count;
						PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out hashSet);
						try
						{
							num = 7;
							while (true)
							{
								List<ChessSaveInfo> list2;
								ChessSaveInfo chessSaveInfo2;
								HashSet<int> hashSet3;
								int num5;
								switch (num)
								{
								case 2:
									list2 = allChess;
									chessSaveInfo2 = new ChessSaveInfo
									{
										id = chessID,
										level = level,
										instanceID = num2
									};
									if (TraceRt.On)
									{
										chessSaveInfo = chessSaveInfo2;
										list = list2;
										num = 9;
										break;
									}
									goto IL_0341;
								case 4:
									num2 += 1;
									goto IL_028c;
								case 9:
									list2 = list;
									chessSaveInfo2 = chessSaveInfo;
									TraceRt.WS((ExprUtility.Multiply((509927045), (736339818))));
									goto IL_0341;
								default:
									num4 = allChess.Count - (1);
									goto IL_0200;
								case 3:
									hashSet3 = hashSet2;
									num5 = num3;
									TraceRt.WS((453896754));
									goto IL_0321;
								case 5:
									if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 1;
										break;
									}
									goto IL_028c;
								case 1:
									hashSet3 = hashSet;
									num5 = allChess[num4].instanceID;
									if (TraceRt.On)
									{
										num3 = num5;
										hashSet2 = hashSet3;
										num = 3;
										break;
									}
									goto IL_0321;
								case 8:
									((HashSet<int>)(hashSet2)).Add((num3));
									num4 -= 1;
									goto IL_0200;
								case 6:
									num = ((!((HashSet<int>)(hashSet)).Contains((num2))) ? 2 : 4);
									break;
								case 0:
									{
										list.Add(chessSaveInfo);
										return;
									}
									IL_028c:
									num = 6;
									break;
									IL_0341:
									chessSaveInfo = chessSaveInfo2;
									list = list2;
									num = 0;
									break;
									IL_0321:
									num3 = num5;
									hashSet2 = hashSet3;
									num = 8;
									break;
									IL_0200:
									num = 5;
									break;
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
				}
				break;
			}
			TraceRt.E2((477073131), (chessID), (level));
			goto IL_0053;
		}

		public void AddChess(ChessSaveInfo info)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<ChessSaveInfo>.Enumerator enumerator = allChess.GetEnumerator();
				try
				{
					while (true)
					{
						IL_009d:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_005d;
							}
							if ((enumerator.Current) == (info))
							{
								return;
							}
							goto IL_009d;
							continue;
							end_IL_005d:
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
				ChessSaveInfo chessSaveInfo2 = default;
				List<ChessSaveInfo> list2 = default;
				while (true)
				{
					List<ChessSaveInfo> list;
					ChessSaveInfo chessSaveInfo;
					switch (num)
					{
					default:
						list = allChess;
						chessSaveInfo = info;
						if (TraceRt.On)
						{
							chessSaveInfo2 = chessSaveInfo;
							list2 = list;
							num = 2;
							continue;
						}
						break;
					case 0:
						list2.Add(chessSaveInfo2);
						return;
					case 2:
						list = list2;
						chessSaveInfo = chessSaveInfo2;
						TraceRt.WS((190521763));
						break;
					}
					chessSaveInfo2 = chessSaveInfo;
					list2 = list;
					num = 0;
				}
			}
			}
			TraceRt.E0((0x4C745DC6 ^ 1400292827));
			goto IL_0040;
		}

		public bool CheckChessOnOtherBoard(ChessSaveInfo info, int boardIdx)
		{
			int num = 11;
			int num3 = default;
			int num2 = default;
			BoardInfo boardInfo = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 += 1;
					goto IL_0061;
				case 14:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					if (num2 >= boardInfo.ChessData.Count)
					{
						goto IL_01cf;
					}
					num = 3;
					break;
				case 8:
					return (byte)(0) != 0;
				case 13:
					if (num3 != boardIdx)
					{
						num = 5;
						break;
					}
					goto IL_01cf;
				default:
					num4 = ExprUtility.Subtract((allChess.Count), (1));
					goto IL_00de;
				case 10:
					num2 += 1;
					goto IL_01b2;
				case 1:
					num = ((num3 >= boardList.Count) ? 8 : 13);
					break;
				case 9:
					num = ((num4 < 0) ? 2 : 7);
					break;
				case 7:
					num = ((allChess[num4]) == (info) ? 6 : 12);
					break;
				case 5:
					boardInfo = boardList[num3];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b2;
				case 6:
					num3 = 0;
					goto IL_0061;
				case 12:
					num4 -= 1;
					goto IL_00de;
				case 3:
					num = ((boardInfo.ChessData[num2].info) == (info) ? 14 : 10);
					break;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00de:
					num = 9;
					break;
					IL_01cf:
					num = 0;
					break;
					IL_0061:
					num = 1;
					break;
					IL_01b2:
					num = 4;
					break;
				}
			}
		}

		public void RemoveChess(ChessSaveInfo info)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0052;
			IL_0052:
			num = 1;
			goto IL_0009;
			IL_0009:
			int num6 = default;
			int num2 = default;
			List<ChessSaveInfo> list = default;
			int num5 = default;
			BoardInfo current = default;
			int num4 = default;
			List<ChessBoardData> list3 = default;
			while (true)
			{
				List<ChessSaveInfo> list4;
				int num7;
				switch (num)
				{
				case 5:
					list4 = allChess;
					num7 = num6;
					if (TraceRt.On)
					{
						num2 = num7;
						list = list4;
						num = 3;
						continue;
					}
					goto IL_00ee;
				case 3:
					list4 = list;
					num7 = num2;
					TraceRt.WS((26329843));
					goto IL_00ee;
				case 4:
					if ((allChess[num6]) == (info))
					{
						num = 5;
						continue;
					}
					num = 1;
					goto IL_0286;
				case 1:
					num6 = ExprUtility.Subtract((allChess.Count), (1));
					goto IL_02b0;
				case 0:
					{
						list.RemoveAt(num2);
						List<BoardInfo>.Enumerator enumerator = boardList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									List<ChessBoardData> list2;
									int num3;
									switch (num)
									{
									case 4:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 3;
										continue;
									case 5:
										num5 += 1;
										goto IL_0226;
									case 1:
										list2 = current.ChessData;
										num3 = num5;
										if (TraceRt.On)
										{
											num4 = num3;
											list3 = list2;
											num = 7;
											continue;
										}
										goto IL_0242;
									case 6:
										if (num5 < current.ChessData.Count)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										num = ((current.ChessData[num5].info) == (info) ? 1 : 5);
										continue;
									case 2:
										list3.RemoveAt(num4);
										break;
									default:
										current = enumerator.Current;
										num5 = 0;
										goto IL_0226;
									case 7:
										{
											list2 = list3;
											num3 = num4;
											TraceRt.WS((144603971));
											goto IL_0242;
										}
										IL_0242:
										num4 = num3;
										list3 = list2;
										num = 2;
										continue;
										IL_0226:
										num = 6;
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
					IL_02b0:
					num = 0;
					goto IL_0286;
					IL_0286:
					switch (num)
					{
					case 0:
						goto IL_02b9;
					}
					num6 -= 1;
					goto IL_02b0;
					IL_02b9:
					if (num6 >= 0)
					{
						num = 4;
						continue;
					}
					return;
					IL_00ee:
					num2 = num7;
					list = list4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((227621966));
			goto IL_0052;
		}

		public void RemoveChessByID(int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001a;
			IL_001a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				List<BoardInfo>.Enumerator enumerator = boardList.GetEnumerator();
				try
				{
					BoardInfo current = default;
					int num3 = default;
					List<ChessBoardData> list2 = default;
					int num4 = default;
					while (true)
					{
						IL_0098:
						num = 6;
						while (true)
						{
							List<ChessBoardData> list;
							int num2;
							switch (num)
							{
							default:
								current = enumerator.Current;
								num3 = ExprUtility.Subtract((current.ChessData.Count), (1));
								goto IL_017a;
							case 4:
								if (current.ChessData[num3].info.id == id)
								{
									num = 3;
									continue;
								}
								goto IL_00cf;
							case 0:
								num3 -= 1;
								goto IL_017a;
							case 1:
								goto IL_0111;
							case 5:
								list = list2;
								num2 = num4;
								TraceRt.WS((433832836));
								break;
							case 2:
								list2.RemoveAt(num4);
								goto IL_00cf;
							case 6:
								if (enumerator.MoveNext())
								{
									num = 7;
									continue;
								}
								goto end_IL_006f;
							case 3:
								{
									list = current.ChessData;
									num2 = num3;
									if (TraceRt.On)
									{
										num4 = num2;
										list2 = list;
										num = 5;
										continue;
									}
									break;
								}
								IL_00cf:
								num = 0;
								continue;
								IL_017a:
								num = 1;
								continue;
							}
							num4 = num2;
							list2 = list;
							num = 2;
							continue;
							IL_0111:
							if (num3 < 0)
							{
								goto IL_0098;
							}
							num = 4;
							continue;
							end_IL_006f:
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
				num = 5;
				int num5 = default;
				int num6 = default;
				List<ChessSaveInfo> list3 = default;
				while (true)
				{
					List<ChessSaveInfo> list4;
					int num7;
					switch (num)
					{
					case 0:
						num5 -= 1;
						goto IL_02cd;
					case 4:
						list4 = allChess;
						num7 = num5;
						if (TraceRt.On)
						{
							num6 = num7;
							list3 = list4;
							num = 2;
							continue;
						}
						break;
					case 2:
						list4 = list3;
						num7 = num6;
						TraceRt.WS((58755038));
						break;
					case 6:
						if (allChess[num5].id == id)
						{
							num = 4;
							continue;
						}
						goto IL_0205;
					case 3:
						list3.RemoveAt(num6);
						goto IL_0205;
					default:
						num5 = ExprUtility.Subtract((allChess.Count), (1));
						goto IL_02cd;
					case 1:
						{
							if (num5 >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 6;
								continue;
							}
							return;
						}
						IL_02cd:
						num = 1;
						continue;
						IL_0205:
						num = 0;
						continue;
					}
					num6 = num7;
					list3 = list4;
					num = 3;
				}
			}
			}
			TraceRt.E1((ExprUtility.Multiply((1126068653), (-2126292673))), (id));
			goto IL_001a;
		}

		public void GetAllCardNeedBuy(List<ChessSaveInfo> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_014e;
			IL_014e:
			num = 7;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			List<ChessSaveInfo> list = default;
			ChessSaveInfo chessSaveInfo = default;
			List<ChessSaveInfo> list3 = default;
			while (true)
			{
				List<ChessSaveInfo> list4;
				ChessSaveInfo chessSaveInfo2;
				List<ChessSaveInfo> list2;
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00b8;
				case 3:
					list4 = list;
					chessSaveInfo2 = chessSaveInfo;
					TraceRt.WS((302034021));
					goto IL_019f;
				case 0:
					list2 = list3;
					TraceRt.WS((369616515));
					goto IL_0185;
				case 2:
					if (num2 >= 0)
					{
						num = 9;
						continue;
					}
					return;
				case 6:
					list3.Clear();
					num2 = ExprUtility.Subtract((allChess.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00b8;
				case 8:
					list4 = ret;
					chessSaveInfo2 = allChess[num2];
					if (TraceRt.On)
					{
						chessSaveInfo = chessSaveInfo2;
						list = list4;
						num = 3;
						continue;
					}
					goto IL_019f;
				case 9:
					if (allChess[num2].bCommodity)
					{
						num = 8;
						continue;
					}
					goto IL_0164;
				case 7:
					list2 = ret;
					if (TraceRt.On)
					{
						list3 = list2;
						num = 0;
						continue;
					}
					goto IL_0185;
				case 1:
					{
						list.Add(chessSaveInfo);
						goto IL_0164;
					}
					IL_019f:
					chessSaveInfo = chessSaveInfo2;
					list = list4;
					num = 1;
					continue;
					IL_0164:
					num = 4;
					continue;
					IL_00b8:
					num = 2;
					continue;
					IL_0185:
					list3 = list2;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((381366721));
			goto IL_014e;
		}

		public void GetAllCardNeedBuyInstanceID(List<int> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0008;
			}
			goto IL_0091;
			IL_0091:
			num = 4;
			goto IL_0008;
			IL_0008:
			List<int> list2 = default;
			int num4 = default;
			int num3 = default;
			List<int> list4 = default;
			while (true)
			{
				List<int> list3;
				List<int> list;
				int num2;
				switch (num)
				{
				case 0:
					list2.Add(num4);
					goto IL_0135;
				case 5:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_00cd;
				case 6:
					if (num3 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					list3 = ret;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 2;
						continue;
					}
					goto IL_0172;
				case 3:
					list4.Clear();
					num3 = allChess.Count - (1);
					goto IL_00cd;
				case 2:
					list3 = list4;
					TraceRt.WS((102260837));
					goto IL_0172;
				case 1:
					if (allChess[num3].bCommodity)
					{
						num = 7;
						continue;
					}
					goto IL_0135;
				case 9:
					list = list2;
					num2 = num4;
					TraceRt.WS((482800501));
					goto IL_018c;
				case 7:
					{
						list = ret;
						num2 = allChess[num3].instanceID;
						if (TraceRt.On)
						{
							num4 = num2;
							list2 = list;
							num = 9;
							continue;
						}
						goto IL_018c;
					}
					IL_018c:
					num4 = num2;
					list2 = list;
					num = 0;
					continue;
					IL_00cd:
					num = 6;
					continue;
					IL_0172:
					list4 = list3;
					num = 3;
					continue;
					IL_0135:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((383053024));
			goto IL_0091;
		}

		public bool HasCardNeedBuy()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 >= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 3);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num2 -= 1;
					goto IL_0026;
				default:
					num2 = allChess.Count - (1);
					goto IL_0026;
				case 0:
					num = ((!allChess[num2].bCommodity) ? 1 : 2);
					break;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0026:
					num = 4;
					break;
				}
			}
		}

		public void BuyAndSellCallBack()
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_0157;
			IL_0157:
			num = 5;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			ChessSaveInfo chessSaveInfo2 = default;
			int num5 = default;
			List<ChessSaveInfo> list2 = default;
			int num2 = default;
			BoardInfo current = default;
			while (true)
			{
				List<ChessSaveInfo> list;
				int num4;
				ChessSaveInfo chessSaveInfo;
				switch (num)
				{
				case 0:
				{
					ChessSaveInfo chessSaveInfo3 = allChess[num3];
					chessSaveInfo3.bCommodity = (byte)(0) != 0;
					list = allChess;
					num4 = num3;
					chessSaveInfo = chessSaveInfo3;
					if (TraceRt.On)
					{
						chessSaveInfo2 = chessSaveInfo;
						num5 = num4;
						list2 = list;
						num = 4;
						continue;
					}
					goto IL_0199;
				}
				case 4:
					list = list2;
					num4 = num5;
					chessSaveInfo = chessSaveInfo2;
					TraceRt.WS((529507598));
					goto IL_0199;
				case 8:
					list2[num5] = chessSaveInfo2;
					goto IL_0127;
				case 1:
					if (allChess[num3].bCommodity)
					{
						num = 0;
						continue;
					}
					goto IL_0127;
				case 7:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_017b;
				case 3:
					num = ((num3 < ExprUtility.Multiply((-1691519837), (0))) ? 2 : 1);
					continue;
				case 5:
					num3 = ExprUtility.Subtract((allChess.Count), (1));
					goto IL_017b;
				case 2:
					{
						List<BoardInfo>.Enumerator enumerator = boardList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 5:
										break;
									case 1:
										num2 += 1;
										goto IL_01e1;
									case 4:
										current.ChessData[num2].info.bCommodity = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										goto IL_0286;
									default:
										current = enumerator.Current;
										num2 = 0;
										goto IL_01e1;
									case 3:
										if (current.ChessData[num2].info.bCommodity)
										{
											num = 4;
											continue;
										}
										goto IL_0286;
									case 0:
										{
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 2;
											continue;
										}
										IL_01e1:
										num = 5;
										continue;
										IL_0286:
										num = 1;
										continue;
									}
									if (num2 >= current.ChessData.Count)
									{
										break;
									}
									num = 3;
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
					IL_017b:
					num = 3;
					continue;
					IL_0199:
					chessSaveInfo2 = chessSaveInfo;
					num5 = num4;
					list2 = list;
					num = 8;
					continue;
					IL_0127:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((363992958));
			goto IL_0157;
		}

		public bool AlreadyHasChess(int chessID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002a;
			IL_002a:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<ChessSaveInfo>.Enumerator enumerator = allChess.GetEnumerator();
				try
				{
					ChessSaveInfo current = default;
					while (true)
					{
						IL_0095:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0058;
								}
								num = 0;
								continue;
							case 1:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 2:
								if (!current.bCommodity)
								{
									num = 1;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current.id == chessID)
								{
									num = 2;
									continue;
								}
								break;
							}
							goto IL_0095;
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
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
			TraceRt.E1((479201813), (chessID));
			goto IL_002a;
		}

		public bool ContainChess(int chessID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				List<ChessSaveInfo>.Enumerator enumerator = allChess.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00a6:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_005e;
								}
								num = 1;
								continue;
							case 2:
								return (byte)(1) != 0;
							}
							if (enumerator.Current.id == chessID)
							{
								num = 2;
								continue;
							}
							goto IL_00a6;
							continue;
							end_IL_005e:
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
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
			TraceRt.E1((461047347), (chessID));
			goto IL_0038;
		}

		public void AddChessByType(cfg.Board.ECellType type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<cfg.Board.CChess>.Enumerator enumerator = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).DataList.GetEnumerator();
				try
				{
					cfg.Board.CChess current = default;
					while (true)
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								((TeamSaveData)(this)).AddChess((((cfg.Board.CChess)(current)).Id), (DefaultChessLv));
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							default:
								current = enumerator.Current;
								if (((cfg.Board.CChess)(current)).Type == type)
								{
									num = 1;
									continue;
								}
								break;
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
			TraceRt.E0((178787713));
			goto IL_0040;
		}

		public void RemoveUnUseChess()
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
				int num2 = 0;
				HashSet<int> hashSet = new HashSet<int>();
				List<BoardInfo>.Enumerator enumerator = boardList.GetEnumerator();
				try
				{
					BoardInfo current = default;
					HashSet<int> hashSet3 = default;
					int num4 = default;
					while (true)
					{
						IL_0095:
						num = 0;
						while (true)
						{
							HashSet<int> hashSet2;
							int num3;
							switch (num)
							{
							default:
								current = enumerator.Current;
								num2 = 0;
								goto IL_00e5;
							case 3:
								hashSet2 = hashSet3;
								num3 = num4;
								TraceRt.WS((272482559));
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0074;
								}
								num = 5;
								continue;
							case 1:
								((HashSet<int>)(hashSet3)).Add((num4));
								num2 = ExprUtility.Add((num2), (1));
								goto IL_00e5;
							case 4:
								goto IL_0122;
							case 2:
								{
									ChessBoardData chessBoardData = current.ChessData[num2];
									hashSet2 = hashSet;
									num3 = chessBoardData.info.instanceID;
									if (TraceRt.On)
									{
										num4 = num3;
										hashSet3 = hashSet2;
										num = 3;
										continue;
									}
									break;
								}
								IL_00e5:
								num = 4;
								continue;
							}
							num4 = num3;
							hashSet3 = hashSet2;
							num = 1;
							continue;
							IL_0122:
							if (num2 < current.ChessData.Count)
							{
								num = 2;
								continue;
							}
							goto IL_0095;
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
				num = 4;
				List<ChessSaveInfo> list2 = default;
				int num6 = default;
				while (true)
				{
					List<ChessSaveInfo> list;
					int num5;
					switch (num)
					{
					case 0:
						if (!((HashSet<int>)(hashSet)).Contains((allChess[num2].instanceID)))
						{
							num = 3;
							continue;
						}
						goto IL_026f;
					case 6:
						num2 -= 1;
						goto IL_027b;
					case 5:
						if (num2 < 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num2 = allChess.Count;
						goto IL_027b;
					case 2:
						list = list2;
						num5 = num6;
						TraceRt.WS((64454096));
						break;
					case 1:
						list2.RemoveAt(num6);
						goto IL_026f;
					case 3:
						{
							list = allChess;
							num5 = num2;
							if (TraceRt.On)
							{
								num6 = num5;
								list2 = list;
								num = 2;
								continue;
							}
							break;
						}
						IL_026f:
						num = 6;
						continue;
						IL_027b:
						num = 5;
						continue;
					}
					num6 = num5;
					list2 = list;
					num = 1;
				}
			}
			}
			TraceRt.E0((386027854));
			goto IL_003a;
		}

		public void ChangeChessLevel(int chessID, int level)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_013c;
			IL_013c:
			num = 2;
			goto IL_000c;
			IL_000c:
			ChessSaveInfo chessSaveInfo3 = default;
			List<ChessSaveInfo> list3 = default;
			int num5 = default;
			ChessSaveInfo chessSaveInfo = default;
			int num2 = default;
			List<ChessBoardData> list2 = default;
			int num4 = default;
			ChessBoardData chessBoardData3 = default;
			BoardInfo current = default;
			while (true)
			{
				List<ChessSaveInfo> list4;
				int num6;
				ChessSaveInfo chessSaveInfo2;
				switch (num)
				{
				case 6:
					chessSaveInfo3 = allChess[num2];
					num = ((chessSaveInfo3.id == chessID) ? 1 : 3);
					continue;
				case 0:
					list4 = list3;
					num6 = num5;
					chessSaveInfo2 = chessSaveInfo;
					TraceRt.WS((188130838));
					goto IL_015a;
				case 2:
					num2 = 0;
					num2 = 0;
					goto IL_00f1;
				case 1:
					chessSaveInfo3.level = level;
					list4 = allChess;
					num6 = num2;
					chessSaveInfo2 = chessSaveInfo3;
					if (TraceRt.On)
					{
						chessSaveInfo = chessSaveInfo2;
						num5 = num6;
						list3 = list4;
						num = 0;
						continue;
					}
					goto IL_015a;
				case 8:
					if (num2 < allChess.Count)
					{
						num = 6;
						continue;
					}
					goto IL_0071;
				case 3:
					num2 += 1;
					goto IL_00f1;
				case 5:
					list3[num5] = chessSaveInfo;
					goto IL_0071;
				case 4:
					{
						List<BoardInfo>.Enumerator enumerator = boardList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 7;
								while (true)
								{
									List<ChessBoardData> list;
									int num3;
									ChessBoardData chessBoardData2;
									switch (num)
									{
									case 5:
										list = list2;
										num3 = num4;
										chessBoardData2 = chessBoardData3;
										TraceRt.WS((512395595));
										break;
									case 4:
										goto IL_01d5;
									case 1:
										num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
										goto IL_023b;
									case 3:
										list2[num4] = chessBoardData3;
										goto IL_0274;
									case 7:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 6;
										continue;
									default:
										current = enumerator.Current;
										num2 = 0;
										goto IL_023b;
									case 0:
									{
										ChessBoardData chessBoardData = current.ChessData[num2];
										chessBoardData.info.level = level;
										list = current.ChessData;
										num3 = num2;
										chessBoardData2 = chessBoardData;
										if (TraceRt.On)
										{
											chessBoardData3 = chessBoardData2;
											num4 = num3;
											list2 = list;
											num = 5;
											continue;
										}
										break;
									}
									case 2:
										{
											if (((ChessBoardData)(current.ChessData[num2])).id == chessID)
											{
												num = 0;
												continue;
											}
											goto IL_0274;
										}
										IL_023b:
										num = 4;
										continue;
										IL_0274:
										num = 1;
										continue;
									}
									chessBoardData3 = chessBoardData2;
									num4 = num3;
									list2 = list;
									num = 3;
									continue;
									IL_01d5:
									if (num2 >= current.ChessData.Count)
									{
										break;
									}
									num = 2;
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
					IL_0071:
					num = 4;
					continue;
					IL_015a:
					chessSaveInfo = chessSaveInfo2;
					num5 = num6;
					list3 = list4;
					num = 5;
					continue;
					IL_00f1:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E2((302915850), (chessID), (level));
			goto IL_013c;
		}

		public void RemoveChessFromBoard(int boardIdx, int chessID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_00a3;
			IL_00a3:
			num = 6;
			goto IL_000c;
			IL_000c:
			List<ChessBoardData> list = default;
			int num4 = default;
			ChessBoardData chessBoardData4 = default;
			int num7 = default;
			ChessBoardData chessBoardData2 = default;
			int num6 = default;
			ChessBoardData chessBoardData = default;
			int num2 = default;
			int num3 = default;
			cfg.Board.CChess cChess = default;
			bool flag = default;
			cfg.Board.CChess cChess2 = default;
			while (true)
			{
				List<ChessBoardData> list2;
				int num5;
				ChessBoardData chessBoardData3;
				int num8;
				switch (num)
				{
				case 18:
					list2 = list;
					num5 = num4;
					TraceRt.WS((282257238));
					goto IL_0452;
				case 0:
					chessBoardData3 = chessBoardData4;
					num8 = chessBoardData3.idx - (1);
					if (TraceRt.On)
					{
						num7 = num8;
						chessBoardData2 = chessBoardData3;
						num = 13;
						continue;
					}
					goto IL_0472;
				case 12:
					if (boardIdx < boardList.Count)
					{
						num = 7;
						continue;
					}
					return;
				case 3:
					num6 = chessBoardData.idx;
					list2 = boardList[boardIdx].ChessData;
					num5 = num2;
					if (TraceRt.On)
					{
						num4 = num5;
						list = list2;
						num = 18;
						continue;
					}
					goto IL_0452;
				case 14:
					list.RemoveAt(num4);
					goto IL_043d;
				case 20:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0392;
				case 15:
					if (boardIdx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 12;
						continue;
					}
					return;
				case 9:
					chessBoardData2.idx = num7;
					goto IL_0079;
				case 2:
					chessBoardData4 = boardList[boardIdx].ChessData[num3];
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(chessBoardData4)).id));
					if (cChess != null)
					{
						num = 16;
						continue;
					}
					goto IL_0079;
				case 13:
					chessBoardData3 = chessBoardData2;
					num8 = TraceRt.WI((num7), (85365280));
					goto IL_0472;
				case 17:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0129;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01e6;
				case 4:
					if (chessBoardData4.idx > num6)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				case 5:
					num2 += 1;
					goto IL_01e6;
				case 6:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					cChess2 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessID));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (cChess2 != null)
					{
						num = 11;
						continue;
					}
					goto IL_0129;
				case 10:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0392;
				case 11:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess2)).Type)) == (cfg.Board.ECellType)(1))
					{
						num = 17;
						continue;
					}
					goto IL_0129;
				case 19:
					if (num3 < ((IEnumerable<ChessBoardData>)(boardList[boardIdx].ChessData)).Count())
					{
						num = 2;
						continue;
					}
					return;
				case 21:
					if (num2 < ((IEnumerable<ChessBoardData>)(boardList[boardIdx].ChessData)).Count())
					{
						num = 1;
						continue;
					}
					goto IL_043d;
				case 16:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1))
					{
						num = 4;
						continue;
					}
					goto IL_0079;
				case 1:
					{
						chessBoardData = boardList[boardIdx].ChessData[num2];
						num = ((((ChessBoardData)(chessBoardData)).id == chessID) ? 3 : 5);
						continue;
					}
					IL_0392:
					num = 19;
					continue;
					IL_043d:
					if (flag)
					{
						num = 20;
						continue;
					}
					return;
					IL_0452:
					num4 = num5;
					list = list2;
					num = 14;
					continue;
					IL_0472:
					num7 = num8;
					chessBoardData2 = chessBoardData3;
					num = 9;
					continue;
					IL_01e6:
					num = 21;
					continue;
					IL_0129:
					num = 15;
					continue;
					IL_0079:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E2((ExprUtility.Multiply((-2034415457), (-1569249276))), (boardIdx), (chessID));
			goto IL_00a3;
		}

		public unsafe void FreshAllCharacterIdx(int boardIdx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_003e;
			IL_003e:
			num = 0;
			goto IL_0009;
			IL_0009:
			List<Vector2_Int> list = default;
			int num2 = default;
			ChessBoardData chessBoardData = default;
			cfg.Board.CChess cChess = default;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			ChessBoardData chessBoardData2 = default;
			List<Vector2_Int> list3 = default;
			Vector2_Int vector2_Int2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (boardIdx < boardList.Count)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					if (boardIdx >= 0)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
				{
					PooledObject<List<Vector2_Int>> pooledObject = ListPool<Vector2_Int>.Get(out list);
					try
					{
						num = 6;
						while (true)
						{
							ChessBoardData chessBoardData3;
							int num6;
							List<Vector2_Int> list2;
							Vector2_Int vector2_Int;
							switch (num)
							{
							case 5:
								num = ((num2 >= boardList[boardIdx].ChessData.Count) ? 0 : 9);
								continue;
							case 9:
								chessBoardData = boardList[boardIdx].ChessData[num2];
								cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(chessBoardData)).id));
								if (cChess != null)
								{
									num = 3;
									continue;
								}
								goto IL_0313;
							case 12:
								chessBoardData3 = boardList[boardIdx].ChessData[list[num5].y];
								num6 = num4;
								if (TraceRt.On)
								{
									num3 = num6;
									chessBoardData2 = chessBoardData3;
									num = 4;
									continue;
								}
								break;
							case 11:
								if (num5 >= list.Count)
								{
									return;
								}
								num = 12;
								continue;
							case 0:
								InsertionSort.Sort<Vector2_Int, CompareVector2Int>((IList<Vector2_Int>)(list));
								num4 = 1;
								num5 = 0;
								goto IL_0218;
							case 8:
								list2 = list3;
								vector2_Int = vector2_Int2;
								TraceRt.WS((ExprUtility.Xor((-2039385996), (-1998142577))));
								goto IL_032f;
							case 7:
								list3.Add(vector2_Int2);
								goto IL_0313;
							case 4:
								chessBoardData3 = chessBoardData2;
								num6 = TraceRt.WI((num3), (273875508));
								break;
							case 1:
								num2 = ExprUtility.Add((num2), (1));
								goto IL_02f9;
							case 2:
								chessBoardData2.idx = num3;
								num4 += ExprUtility.Xor((-2097817526), (-2097817525));
								num5 += 1;
								goto IL_0218;
							case 10:
								list2 = list;
								vector2_Int = new Vector2_Int(chessBoardData.idx, num2);
								if (TraceRt.On)
								{
									vector2_Int2 = vector2_Int;
									list3 = list2;
									num = 8;
									continue;
								}
								goto IL_032f;
							case 3:
								if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num = 10;
									continue;
								}
								goto IL_0313;
							default:
								{
									num2 = 0;
									goto IL_02f9;
								}
								IL_0313:
								num = 1;
								continue;
								IL_02f9:
								num = 5;
								continue;
								IL_032f:
								vector2_Int2 = vector2_Int;
								list3 = list2;
								num = 7;
								continue;
								IL_0218:
								num = 11;
								continue;
							}
							num3 = num6;
							chessBoardData2 = chessBoardData3;
							num = 2;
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
				break;
			}
			TraceRt.E1((411767352), (boardIdx));
			goto IL_003e;
		}

		public bool AddChessOnBoard(int boardIdx, int ChessID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_0086;
			IL_0086:
			num = 0;
			goto IL_0009;
			IL_0009:
			ChessSaveInfo chessSaveInfo = default;
			ChessSaveInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (boardIdx >= 0)
					{
						num = 2;
						continue;
					}
					goto IL_017f;
				case 2:
					if (boardIdx < boardList.Count)
					{
						num = 1;
						continue;
					}
					goto IL_017f;
				case 1:
					{
						((TeamSaveData)(this)).FreshAllCharacterIdx((boardIdx));
						chessSaveInfo = new ChessSaveInfo
						{
							id = -1,
							level = 0
						};
						List<ChessSaveInfo>.Enumerator enumerator = allChess.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0120:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00db;
										}
										num = 0;
										continue;
									case 2:
										chessSaveInfo = current;
										goto end_IL_00db;
									}
									current = enumerator.Current;
									if (current.id == ChessID)
									{
										num = 2;
										continue;
									}
									goto IL_0120;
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
						goto IL_0166;
					}
					IL_0166:
					while (true)
					{
						switch (num)
						{
						default:
							if (chessSaveInfo.id != -1)
							{
								num = 3;
								continue;
							}
							break;
						case 0:
							return ((BoardInfo)(boardList[boardIdx])).TryAddChessOnBoard((chessSaveInfo));
						case 3:
							if (boardList.Count > selectBoardIdx)
							{
								num = 0;
								continue;
							}
							break;
						case 1:
							return (byte)(0) != 0;
						}
						break;
					}
					goto IL_017f;
					IL_017f:
					num = 1;
					goto IL_0166;
				}
				break;
			}
			TraceRt.E2((182843664), (boardIdx), (ChessID));
			goto IL_0086;
		}

		public unsafe bool CheckBackUpCanHoldOnBorad(int boardIdx, TeamExtraBuildData extraData)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_00af;
			IL_00af:
			num = 4;
			goto IL_0009;
			IL_0009:
			BoardData boardData = default;
			HashSet<(cfg.Board.ECellType, int, int)> hashSet = default;
			HashSet<(cfg.Board.ECellType, int, int)> hashSet2 = default;
			(cfg.Board.ECellType, int, int) tuple = default;
			ChessSaveInfo current = default;
			cfg.Board.ECellType item = default;
			int item2 = default;
			int item3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (boardIdx < boardList.Count)
					{
						num = 1;
						continue;
					}
					goto IL_02e7;
				case 1:
					boardData = ((TeamSaveData)(this)).GetBoardData((boardIdx), (VGame.Battle.Model.TeamExtraBuildData)(extraData), (BoardData)(null));
					if (boardData != null)
					{
						num = 2;
						continue;
					}
					goto IL_02e7;
				case 4:
					if (boardIdx >= 0)
					{
						num = 0;
						continue;
					}
					goto IL_02e7;
				case 2:
					{
						PooledObject<HashSet<(cfg.Board.ECellType, int, int)>> pooledObject = HashSetPool<(cfg.Board.ECellType, int, int)>.Get(out *(HashSet<(cfg.Board.ECellType, int, int)>*)((UIntPtr)(&hashSet)));
						try
						{
							switch (0)
							{
							default:
							{
								List<ChessSaveInfo>.Enumerator enumerator = boardData.backUpChessList[(cfg.Board.ECellType)(0)].GetEnumerator();
								try
								{
									while (true)
									{
										IL_0137:
										num = 5;
										while (true)
										{
											HashSet<(cfg.Board.ECellType, int, int)> hashSet3;
											(cfg.Board.ECellType, int, int) tuple2;
											switch (num)
											{
											case 1:
												hashSet3 = hashSet2;
												tuple2 = tuple;
												TraceRt.WS((444115615));
												goto IL_025f;
											case 2:
												return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											case 5:
												if (!enumerator.MoveNext())
												{
													goto end_IL_010a;
												}
												num = 4;
												continue;
											case 3:
												((HashSet<(cfg.Board.ECellType, int, int)>)(hashSet2)).Add((tuple));
												if (((BoardInfo)(boardList[boardIdx])).CanAddFeatureChessOnBoard((current)))
												{
													num = 2;
													continue;
												}
												break;
											case 0:
												hashSet3 = hashSet;
												tuple2 = (item, item2, item3);
												if (TraceRt.On)
												{
													tuple = tuple2;
													hashSet2 = hashSet3;
													num = 1;
													continue;
												}
												goto IL_025f;
											default:
												{
													current = enumerator.Current;
													cfg.Board.CChess cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((current.id));
													item = ((cfg.Board.CChess)(cChess)).Type;
													item2 = ((cfg.Board.CChess)(cChess)).SizeX;
													item3 = ((cfg.Board.CChess)(cChess)).SizeY;
													if (!((HashSet<(cfg.Board.ECellType, int, int)>)(hashSet)).Contains(((item, item2, item3))))
													{
														num = 0;
														continue;
													}
													break;
												}
												IL_025f:
												tuple = tuple2;
												hashSet2 = hashSet3;
												num = 3;
												continue;
											}
											goto IL_0137;
											continue;
											end_IL_010a:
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
								break;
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
						goto IL_02e7;
					}
					IL_02e7:
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				break;
			}
			TraceRt.E1((93993911), (boardIdx));
			goto IL_00af;
		}

		public int GetBoardIdx(int boardID)
		{
			int num2 = default;
						goto __obf_state_2486_default;
			__obf_state_2486_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0068;
			__obf_state_2486_0:
				if (num2 < boardList.Count)
				{
					goto __obf_state_2486_3;
				}
				return -1;
			__obf_state_2486_2:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0068;
			__obf_state_2486_3:
				{
					if (boardList[num2].boardID == boardID)
					{
						return num2;
					}
					goto __obf_state_2486_2;
				}
			IL_0068:
				goto __obf_state_2486_0;


		}

		public void FreshReleaseList(int boardIdx, Vector2_Int pos)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00bc;
			IL_00bc:
			num = 5;
			goto IL_000b;
			IL_000b:
			Vector2_Int vector2_Int = default;
			List<Vector2_Int> list = default;
			while (true)
			{
				List<Vector2_Int> list2;
				Vector2_Int vector2_Int2;
				switch (num)
				{
				case 2:
					if (!boardList[boardIdx].ReleaseList.Contains(pos))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					list2 = boardList[boardIdx].ReleaseList;
					vector2_Int2 = pos;
					if (TraceRt.On)
					{
						vector2_Int = vector2_Int2;
						list = list2;
						num = 6;
						continue;
					}
					goto IL_0122;
				case 6:
					list2 = list;
					vector2_Int2 = vector2_Int;
					TraceRt.WS((228333359));
					goto IL_0122;
				case 5:
					if (boardIdx >= 0)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					list.Add(vector2_Int);
					return;
				case 0:
					{
						if (boardIdx < boardList.Count)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_0122:
					vector2_Int = vector2_Int2;
					list = list2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((2133986577), (2117309071))), (boardIdx));
			goto IL_00bc;
		}

		public void GetBoarChessdData(int boardIdx, List<ChessBoardData> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0054;
			IL_0054:
			num = 0;
			goto IL_000b;
			IL_000b:
			List<ChessBoardData> list4 = default;
			ChessBoardData chessBoardData9 = default;
			Vector2_Int vector2_Int2 = default;
			ChessBoardData chessBoardData5 = default;
			ChessBoardData chessBoardData7 = default;
			List<ChessBoardData> list2 = default;
			ChessBoardData current = default;
			ChessSaveInfo chessSaveInfo2 = default;
			ChessBoardData chessBoardData2 = default;
			ChessBoardData chessBoardData4 = default;
			int num3 = default;
			while (true)
			{
				List<ChessBoardData> list3;
				switch (num)
				{
				case 3:
					list4.Clear();
					if (boardIdx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					list3 = ret;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 5;
						continue;
					}
					goto IL_00d9;
				case 1:
					if (boardIdx < boardList.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					list3 = list4;
					TraceRt.WS((558725));
					goto IL_00d9;
				case 4:
					{
						List<ChessBoardData>.Enumerator enumerator = boardList[boardIdx].ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								num = 6;
								while (true)
								{
									List<ChessBoardData> list;
									ChessBoardData chessBoardData6;
									ChessBoardData chessBoardData;
									ChessSaveInfo chessSaveInfo;
									ChessBoardData chessBoardData8;
									Vector2_Int vector2_Int;
									ChessBoardData chessBoardData3;
									int num2;
									switch (num)
									{
									case 0:
										goto end_IL_0108;
									case 6:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 5;
										continue;
									case 1:
										chessBoardData9.pos = vector2_Int2;
										list = ret;
										chessBoardData6 = chessBoardData5;
										if (TraceRt.On)
										{
											chessBoardData7 = chessBoardData6;
											list2 = list;
											num = 8;
											continue;
										}
										break;
									case 8:
										list = list2;
										chessBoardData6 = chessBoardData7;
										TraceRt.WS((125555065));
										break;
									default:
										current = enumerator.Current;
										chessBoardData5 = new ChessBoardData();
										chessBoardData = chessBoardData5;
										chessSaveInfo = current.info;
										if (TraceRt.On)
										{
											chessSaveInfo2 = chessSaveInfo;
											chessBoardData2 = chessBoardData;
											num = 9;
											continue;
										}
										goto IL_0284;
									case 2:
										chessBoardData8 = chessBoardData9;
										vector2_Int = vector2_Int2;
										TraceRt.WS((ExprUtility.Multiply((1946273125), (-1822841041))));
										goto IL_02c0;
									case 7:
										chessBoardData4.idx = num3;
										chessBoardData8 = chessBoardData5;
										vector2_Int = current.pos;
										if (TraceRt.On)
										{
											vector2_Int2 = vector2_Int;
											chessBoardData9 = chessBoardData8;
											num = 2;
											continue;
										}
										goto IL_02c0;
									case 4:
										chessBoardData2.info = chessSaveInfo2;
										chessBoardData3 = chessBoardData5;
										num2 = current.idx;
										if (TraceRt.On)
										{
											num3 = num2;
											chessBoardData4 = chessBoardData3;
											num = 3;
											continue;
										}
										goto IL_02a2;
									case 3:
										chessBoardData3 = chessBoardData4;
										num2 = TraceRt.WI((num3), (ExprUtility.Xor((1172137008), (1335476071))));
										goto IL_02a2;
									case 9:
										{
											chessBoardData = chessBoardData2;
											chessSaveInfo = chessSaveInfo2;
											TraceRt.WS((ExprUtility.Xor((442878316), (536293439))));
											goto IL_0284;
										}
										IL_02a2:
										num3 = num2;
										chessBoardData4 = chessBoardData3;
										num = 7;
										continue;
										IL_02c0:
										vector2_Int2 = vector2_Int;
										chessBoardData9 = chessBoardData8;
										num = 1;
										continue;
										IL_0284:
										chessSaveInfo2 = chessSaveInfo;
										chessBoardData2 = chessBoardData;
										num = 4;
										continue;
									}
									chessBoardData7 = chessBoardData6;
									list2 = list;
									num = 0;
									continue;
									end_IL_0108:
									break;
								}
								list2.Add(chessBoardData7);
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
					IL_00d9:
					list4 = list3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((2060493027), (-2081009472))), (boardIdx));
			goto IL_0054;
		}

		public void FreshBoarChessdData(int boardIdx, List<ChessBoardData> newData)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<ChessBoardData> list = default;
			ChessBoardData chessBoardData8 = default;
			Vector2_Int vector2_Int2 = default;
			ChessBoardData chessBoardData9 = default;
			ChessBoardData chessBoardData6 = default;
			List<ChessBoardData> list3 = default;
			ChessBoardData chessBoardData2 = default;
			ChessSaveInfo chessSaveInfo2 = default;
			ChessBoardData current = default;
			int num3 = default;
			ChessBoardData chessBoardData4 = default;
			while (true)
			{
				List<ChessBoardData> list4;
				switch (num)
				{
				case 5:
					if (boardIdx < boardList.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					list4 = boardList[boardIdx].ChessData;
					if (TraceRt.On)
					{
						list = list4;
						num = 4;
						continue;
					}
					goto IL_00ca;
				case 0:
					if (boardIdx >= 0)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					list4 = list;
					TraceRt.WS((81214069));
					goto IL_00ca;
				case 2:
					{
						list.Clear();
						List<ChessBoardData>.Enumerator enumerator = newData.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									List<ChessBoardData> list2;
									ChessBoardData chessBoardData5;
									ChessBoardData chessBoardData3;
									int num2;
									ChessBoardData chessBoardData;
									ChessSaveInfo chessSaveInfo;
									ChessBoardData chessBoardData7;
									Vector2_Int vector2_Int;
									switch (num)
									{
									case 6:
										chessBoardData8.pos = vector2_Int2;
										list2 = boardList[boardIdx].ChessData;
										chessBoardData5 = chessBoardData9;
										if (TraceRt.On)
										{
											chessBoardData6 = chessBoardData5;
											list3 = list2;
											num = 0;
											continue;
										}
										break;
									case 5:
										chessBoardData2.info = chessSaveInfo2;
										chessBoardData3 = chessBoardData9;
										num2 = current.idx;
										if (TraceRt.On)
										{
											num3 = num2;
											chessBoardData4 = chessBoardData3;
											num = 3;
											continue;
										}
										goto IL_0276;
									default:
										current = enumerator.Current;
										chessBoardData9 = new ChessBoardData();
										chessBoardData = chessBoardData9;
										chessSaveInfo = current.info;
										if (TraceRt.On)
										{
											chessSaveInfo2 = chessSaveInfo;
											chessBoardData2 = chessBoardData;
											num = 9;
											continue;
										}
										goto IL_0258;
									case 2:
										chessBoardData4.idx = num3;
										chessBoardData7 = chessBoardData9;
										vector2_Int = current.pos;
										if (TraceRt.On)
										{
											vector2_Int2 = vector2_Int;
											chessBoardData8 = chessBoardData7;
											num = 8;
											continue;
										}
										goto IL_0294;
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 7;
										continue;
									case 8:
										chessBoardData7 = chessBoardData8;
										vector2_Int = vector2_Int2;
										TraceRt.WS((290484249));
										goto IL_0294;
									case 0:
										list2 = list3;
										chessBoardData5 = chessBoardData6;
										TraceRt.WS((369562247));
										break;
									case 3:
										chessBoardData3 = chessBoardData4;
										num2 = TraceRt.WI((num3), (2008753302 ^ 0x78B7ADDB));
										goto IL_0276;
									case 9:
										chessBoardData = chessBoardData2;
										chessSaveInfo = chessSaveInfo2;
										TraceRt.WS((364943213));
										goto IL_0258;
									case 4:
										goto end_IL_00f0;
										IL_0294:
										vector2_Int2 = vector2_Int;
										chessBoardData8 = chessBoardData7;
										num = 6;
										continue;
										IL_0276:
										num3 = num2;
										chessBoardData4 = chessBoardData3;
										num = 2;
										continue;
										IL_0258:
										chessSaveInfo2 = chessSaveInfo;
										chessBoardData2 = chessBoardData;
										num = 5;
										continue;
									}
									chessBoardData6 = chessBoardData5;
									list3 = list2;
									num = 4;
									continue;
									end_IL_00f0:
									break;
								}
								list3.Add(chessBoardData6);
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
					IL_00ca:
					list = list4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((227666448), (boardIdx));
			goto IL_0028;
		}

		public void FreshBoardData(int boardIdx, BoardData data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_01e5;
			IL_01e5:
			num = 10;
			goto IL_000b;
			IL_000b:
			List<int> list12 = default;
			List<int> list13 = default;
			List<int> list14 = default;
			List<Vector2_Int> list3 = default;
			List<Vector2_Int> list4 = default;
			List<int> list6 = default;
			List<int> list9 = default;
			List<int> list10 = default;
			List<Vector2_Int> list2 = default;
			while (true)
			{
				List<int> list11;
				List<int> list5;
				List<int> list17;
				List<int> list18;
				List<int> list15;
				List<int> list16;
				List<Vector2_Int> list7;
				List<Vector2_Int> list8;
				List<Vector2_Int> list;
				switch (num)
				{
				case 10:
					if (boardIdx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 14;
						continue;
					}
					return;
				case 0:
					list11 = list12;
					TraceRt.WS((15571949));
					goto IL_02ea;
				case 5:
					list13.AddRange(list14);
					return;
				case 7:
					list3.AddRange(list4);
					list5 = boardList[boardIdx].TacticList;
					if (TraceRt.On)
					{
						list6 = list5;
						num = 13;
						continue;
					}
					goto IL_02b2;
				case 12:
					list17 = list9;
					list18 = list10;
					TraceRt.WS((382495759));
					goto IL_02ce;
				case 3:
					list6.Clear();
					list17 = boardList[boardIdx].TacticList;
					list18 = data.TacticList;
					if (TraceRt.On)
					{
						list10 = list18;
						list9 = list17;
						num = 12;
						continue;
					}
					goto IL_02ce;
				case 8:
					list15 = list13;
					list16 = list14;
					TraceRt.WS((125222861));
					goto IL_0306;
				case 4:
					list7 = list3;
					list8 = list4;
					TraceRt.WS((485516617));
					goto IL_0298;
				case 13:
					list5 = list6;
					TraceRt.WS((398880183));
					goto IL_02b2;
				case 2:
					list12.Clear();
					list15 = boardList[boardIdx].FeatureList;
					list16 = data.FeatureList;
					if (TraceRt.On)
					{
						list14 = list16;
						list13 = list15;
						num = 8;
						continue;
					}
					goto IL_0306;
				case 1:
					list9.AddRange(list10);
					list11 = boardList[boardIdx].FeatureList;
					if (TraceRt.On)
					{
						list12 = list11;
						num = 0;
						continue;
					}
					goto IL_02ea;
				case 6:
					list2.Clear();
					list7 = boardList[boardIdx].ReleaseList;
					list8 = data.ReleaseList;
					if (TraceRt.On)
					{
						list4 = list8;
						list3 = list7;
						num = 4;
						continue;
					}
					goto IL_0298;
				case 11:
					list = list2;
					TraceRt.WS((73965993));
					goto IL_027f;
				case 14:
					if (boardIdx < boardList.Count)
					{
						num = 15;
						continue;
					}
					return;
				case 15:
					{
						((TeamSaveData)(this)).FreshBoarChessdData((boardIdx), (List<ChessBoardData>)(data.ChessData));
						list = boardList[boardIdx].ReleaseList;
						if (TraceRt.On)
						{
							list2 = list;
							num = 11;
							continue;
						}
						goto IL_027f;
					}
					IL_027f:
					list2 = list;
					num = 6;
					continue;
					IL_02b2:
					list6 = list5;
					num = 3;
					continue;
					IL_0298:
					list4 = list8;
					list3 = list7;
					num = 7;
					continue;
					IL_0306:
					list14 = list16;
					list13 = list15;
					num = 5;
					continue;
					IL_02ea:
					list12 = list11;
					num = 2;
					continue;
					IL_02ce:
					list10 = list18;
					list9 = list17;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((157270934), (boardIdx));
			goto IL_01e5;
		}

		public void FreshTacticList(int boardIdx, List<int> tacticList)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00dd;
			IL_00dd:
			num = 7;
			goto IL_0008;
			IL_0008:
			List<int> list2 = default;
			List<int> list4 = default;
			List<int> list5 = default;
			while (true)
			{
				List<int> list6;
				List<int> list;
				List<int> list3;
				switch (num)
				{
				case 3:
					list2.AddRange(list4);
					return;
				case 0:
					list6 = boardList[boardIdx].TacticList;
					if (TraceRt.On)
					{
						list5 = list6;
						num = 6;
						continue;
					}
					goto IL_012e;
				case 6:
					list6 = list5;
					TraceRt.WS((462788339));
					goto IL_012e;
				case 7:
					if (boardIdx >= 0)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					if (boardIdx < boardList.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					list5.Clear();
					list = boardList[boardIdx].TacticList;
					list3 = tacticList;
					if (TraceRt.On)
					{
						list4 = list3;
						list2 = list;
						num = 2;
						continue;
					}
					goto IL_0147;
				case 2:
					{
						list = list2;
						list3 = list4;
						TraceRt.WS((436702593));
						goto IL_0147;
					}
					IL_0147:
					list4 = list3;
					list2 = list;
					num = 3;
					continue;
					IL_012e:
					list5 = list6;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((185251024), (boardIdx));
			goto IL_00dd;
		}

		public void FreshTeamIdx(int boardIdx, Dictionary<int, int> teamIdxDic)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0078;
			IL_0078:
			num = 0;
			goto IL_0008;
			IL_0008:
			ChessBoardData chessBoardData2 = default;
			int num3 = default;
			ChessBoardData current = default;
			cfg.Board.CChess cChess = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (boardIdx >= 0)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (boardIdx < boardList.Count)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
				{
					List<ChessBoardData>.Enumerator enumerator = boardList[boardIdx].ChessData.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								ChessBoardData chessBoardData;
								int num2;
								switch (num)
								{
								case 7:
									chessBoardData2.idx = num3;
									break;
								case 5:
									chessBoardData = current;
									num2 = teamIdxDic[((ChessBoardData)(current)).id];
									if (TraceRt.On)
									{
										num3 = num2;
										chessBoardData2 = chessBoardData;
										num = 6;
										continue;
									}
									goto IL_020d;
								case 6:
									chessBoardData = chessBoardData2;
									num2 = TraceRt.WI((num3), (120502137));
									goto IL_020d;
								case 2:
									Log.Error((string)("替换顺序列表与当前棋盘不匹配!"));
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 4;
									continue;
								case 3:
									num = ((!teamIdxDic.ContainsKey(((ChessBoardData)(current)).id)) ? 2 : 5);
									continue;
								default:
									current = enumerator.Current;
									cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current)).id));
									if (cChess != null)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									{
										if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1))
										{
											num = 3;
											continue;
										}
										break;
									}
									IL_020d:
									num3 = num2;
									chessBoardData2 = chessBoardData;
									num = 7;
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
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((1540805217), (1083932750))), (boardIdx));
			goto IL_0078;
		}

		public void GetAllBoardList(List<int> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0065;
			IL_0065:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<int> list = default;
			List<int> list3 = default;
			int num3 = default;
			while (true)
			{
				List<int> list4;
				switch (num)
				{
				case 2:
					list4 = ret;
					if (TraceRt.On)
					{
						list = list4;
						num = 0;
						continue;
					}
					goto IL_0076;
				case 0:
					list4 = list;
					TraceRt.WS((0x6DFEEEBE ^ 1795526027));
					goto IL_0076;
				case 1:
					{
						list.Clear();
						List<BoardInfo>.Enumerator enumerator = boardList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									List<int> list2;
									int num2;
									switch (num)
									{
									case 0:
										list2 = list3;
										num2 = num3;
										TraceRt.WS((384226896));
										break;
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 3;
										continue;
									case 2:
										goto end_IL_0099;
									default:
									{
										BoardInfo current = enumerator.Current;
										list2 = ret;
										num2 = current.boardID;
										if (TraceRt.On)
										{
											num3 = num2;
											list3 = list2;
											num = 0;
											continue;
										}
										break;
									}
									}
									num3 = num2;
									list3 = list2;
									num = 2;
									continue;
									end_IL_0099:
									break;
								}
								list3.Add(num3);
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
					IL_0076:
					list = list4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((138173948));
			goto IL_0065;
		}

		public void GetAllCharacterChessList(List<ChessSaveInfo> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0073;
			IL_0073:
			num = 3;
			goto IL_0008;
			IL_0008:
			List<ChessSaveInfo> list = default;
			ChessSaveInfo current = default;
			cfg.Board.CChess cChess = default;
			ChessSaveInfo chessSaveInfo2 = default;
			List<ChessSaveInfo> list3 = default;
			while (true)
			{
				List<ChessSaveInfo> list4;
				switch (num)
				{
				case 0:
					list4 = list;
					TraceRt.WS((ExprUtility.Multiply((-221026749), (907854035))));
					goto IL_0093;
				case 3:
					list4 = ret;
					if (TraceRt.On)
					{
						list = list4;
						num = 0;
						continue;
					}
					goto IL_0093;
				case 1:
					{
						list.Clear();
						List<ChessSaveInfo>.Enumerator enumerator = allChess.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									List<ChessSaveInfo> list2;
									ChessSaveInfo chessSaveInfo;
									switch (num)
									{
									default:
										current = enumerator.Current;
										cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((current.id));
										if (cChess != null)
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										list2 = ret;
										chessSaveInfo = current;
										if (TraceRt.On)
										{
											chessSaveInfo2 = chessSaveInfo;
											list3 = list2;
											num = 4;
											continue;
										}
										goto IL_01a1;
									case 0:
										list3.Add(chessSaveInfo2);
										break;
									case 3:
										if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1))
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 5;
											continue;
										}
										return;
									case 4:
										{
											list2 = list3;
											chessSaveInfo = chessSaveInfo2;
											TraceRt.WS((464029610));
											goto IL_01a1;
										}
										IL_01a1:
										chessSaveInfo2 = chessSaveInfo;
										list3 = list2;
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
					IL_0093:
					list = list4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1092549317), (1186177405))));
			goto IL_0073;
		}

		public void GetAllCharacterChessList(List<cfg.ip_character.IPCharacterEnum> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<cfg.ip_character.IPCharacterEnum> list = default;
			cfg.Board.CChess cChess = default;
			List<cfg.ip_character.IPCharacterEnum> list3 = default;
			int num3 = default;
			while (true)
			{
				List<cfg.ip_character.IPCharacterEnum> list4;
				switch (num)
				{
				case 2:
					list4 = ret;
					if (TraceRt.On)
					{
						list = list4;
						num = 3;
						continue;
					}
					goto IL_007e;
				case 3:
					list4 = list;
					TraceRt.WS((18937427));
					goto IL_007e;
				case 0:
					{
						list.Clear();
						List<ChessSaveInfo>.Enumerator enumerator = allChess.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									List<cfg.ip_character.IPCharacterEnum> list2;
									int num2;
									switch (num)
									{
									default:
									{
										ChessSaveInfo current = enumerator.Current;
										cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((current.id));
										if (cChess != null)
										{
											num = 2;
											continue;
										}
										break;
									}
									case 5:
										list2 = list3;
										num2 = num3;
										TraceRt.WS((140147098));
										goto IL_01cc;
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 4;
										continue;
									case 2:
										if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										list3.Add((cfg.ip_character.IPCharacterEnum)num3);
										break;
									case 1:
										{
											list2 = ret;
											num2 = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).LevelList[0])).BaseInfo)).CharacterID;
											if (TraceRt.On)
											{
												num3 = num2;
												list3 = list2;
												num = 5;
												continue;
											}
											goto IL_01cc;
										}
										IL_01cc:
										num3 = num2;
										list3 = list2;
										num = 3;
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
					IL_007e:
					list = list4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((512626070));
			goto IL_0040;
		}

		public unsafe void GetAllCharacterChessOnBoard(int boardIdx, Dictionary<int, ChessSaveInfo> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0032;
			IL_0032:
			num = 4;
			goto IL_000c;
			IL_000c:
			Dictionary<int, ChessSaveInfo> dictionary6 = default;
			Dictionary<int, int> dictionary = default;
			ChessSaveInfo current = default;
			int num3 = default;
			int num2 = default;
			Dictionary<int, int> dictionary2 = default;
			ChessBoardData chessBoardData = default;
			ChessSaveInfo chessSaveInfo2 = default;
			int num8 = default;
			Dictionary<int, ChessSaveInfo> dictionary5 = default;
			int num6 = default;
			cfg.Board.CChess cChess = default;
			while (true)
			{
				Dictionary<int, ChessSaveInfo> dictionary7;
				switch (num)
				{
				case 4:
					dictionary7 = ret;
					if (TraceRt.On)
					{
						dictionary6 = dictionary7;
						num = 3;
						continue;
					}
					goto IL_00b1;
				case 3:
					dictionary7 = dictionary6;
					TraceRt.WS((0x68EAFA0 ^ 492091079));
					goto IL_00b1;
				case 0:
					dictionary6.Clear();
					if (boardIdx < boardList.Count)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					{
						PooledObject<Dictionary<int, int>> pooledObject = DictionaryPool<int, int>.Get(out dictionary);
						try
						{
							switch (0)
							{
							default:
							{
								List<ChessSaveInfo>.Enumerator enumerator = allChess.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0198:
										num = 2;
										while (true)
										{
											Dictionary<int, int> dictionary3;
											int num4;
											int num5;
											switch (num)
											{
											case 3:
												dictionary3 = dictionary;
												num4 = current.id;
												num5 = current.level;
												if (TraceRt.On)
												{
													num3 = num5;
													num2 = num4;
													dictionary2 = dictionary3;
													num = 0;
													continue;
												}
												goto IL_01d1;
											default:
												current = enumerator.Current;
												if (((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((current.id)) != null)
												{
													num = 3;
													continue;
												}
												break;
											case 0:
												dictionary3 = dictionary2;
												num4 = num2;
												num5 = num3;
												TraceRt.WS((467054957));
												goto IL_01d1;
											case 2:
												if (enumerator.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_0101;
											case 4:
												{
													dictionary2[num2] = num3;
													break;
												}
												IL_01d1:
												num3 = num5;
												num2 = num4;
												dictionary2 = dictionary3;
												num = 4;
												continue;
											}
											goto IL_0198;
											continue;
											end_IL_0101:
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
								num = 5;
								while (true)
								{
									Dictionary<int, ChessSaveInfo> dictionary4;
									int num7;
									ChessSaveInfo chessSaveInfo;
									switch (num)
									{
									case 8:
										dictionary4 = ret;
										num7 = chessBoardData.idx;
										chessSaveInfo = chessBoardData.info;
										if (TraceRt.On)
										{
											chessSaveInfo2 = chessSaveInfo;
											num8 = num7;
											dictionary5 = dictionary4;
											num = 3;
											continue;
										}
										break;
									case 9:
										dictionary5.Add(num8, chessSaveInfo2);
										goto IL_0282;
									case 7:
										chessBoardData = boardList[boardIdx].ChessData[num6];
										cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(chessBoardData)).id));
										if (cChess != null)
										{
											num = 1;
											continue;
										}
										goto IL_0282;
									case 1:
										if (dictionary.ContainsKey(((ChessBoardData)(chessBoardData)).id))
										{
											num = 6;
											continue;
										}
										goto IL_0282;
									default:
										num6 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_03be;
									case 0:
										if (chessBoardData.idx > ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 8;
											continue;
										}
										goto IL_0282;
									case 2:
										num6 += 1;
										goto IL_03be;
									case 6:
										chessBoardData.info.level = dictionary[((ChessBoardData)(chessBoardData)).id];
										if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 0;
											continue;
										}
										goto IL_0282;
									case 3:
										dictionary4 = dictionary5;
										num7 = num8;
										chessSaveInfo = chessSaveInfo2;
										TraceRt.WS((53981615));
										break;
									case 4:
										{
											if (num6 < boardList[boardIdx].ChessData.Count)
											{
												num = 7;
												continue;
											}
											return;
										}
										IL_03be:
										num = 4;
										continue;
										IL_0282:
										num = 2;
										continue;
									}
									chessSaveInfo2 = chessSaveInfo;
									num8 = num7;
									dictionary5 = dictionary4;
									num = 9;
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
					IL_00b1:
					dictionary6 = dictionary7;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((1254790215 ^ 0x47B9EA43), (boardIdx));
			goto IL_0032;
		}

		public int GetCharacterChessIdx(int characterChessID, int boardIdx)
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0046;
				case 1:
					if (num2 >= boardList[boardIdx].ChessData.Count)
					{
						goto IL_00f1;
					}
					num = 3;
					break;
				case 4:
					num2 = 0;
					goto IL_0046;
				case 2:
					return boardList[boardIdx].ChessData[num2].idx;
				case 3:
					num = ((((ChessBoardData)(boardList[boardIdx].ChessData[num2])).id == characterChessID) ? 2 : 5);
					break;
				default:
					if (boardIdx < boardList.Count)
					{
						num = 4;
						break;
					}
					goto IL_00f1;
				case 0:
					{
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_00f1:
					num = 0;
					break;
					IL_0046:
					num = 1;
					break;
				}
			}
		}

		public void ChangeCharacterChessIdx(int characterChessID, int idx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000c;
			}
			goto IL_0105;
			IL_0105:
			num = 12;
			goto IL_000c;
			IL_000c:
			List<ChessBoardData> list3 = default;
			int num8 = default;
			ChessBoardData chessBoardData6 = default;
			int num10 = default;
			ChessBoardData chessBoardData4 = default;
			int num6 = default;
			int num3 = default;
			ChessBoardData chessBoardData9 = default;
			int num12 = default;
			ChessBoardData chessBoardData10 = default;
			ChessBoardData chessBoardData = default;
			int num2 = default;
			List<ChessBoardData> list = default;
			int num4 = default;
			ChessBoardData chessBoardData2 = default;
			while (true)
			{
				List<ChessBoardData> list4;
				int num9;
				ChessBoardData chessBoardData7;
				ChessBoardData chessBoardData3;
				int num5;
				List<ChessBoardData> list2;
				int num7;
				ChessBoardData chessBoardData5;
				ChessBoardData chessBoardData8;
				int num11;
				switch (num)
				{
				case 16:
					list4 = list3;
					num9 = num8;
					chessBoardData7 = chessBoardData6;
					TraceRt.WS((ExprUtility.Multiply((2044372977), (-2086166905))));
					goto IL_045b;
				case 14:
					if (((ChessBoardData)(boardList[selectBoardIdx].ChessData[num10])).id != characterChessID)
					{
						num = 6;
						continue;
					}
					goto IL_011d;
				case 12:
					if (selectBoardIdx < boardList.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 20:
					chessBoardData3 = chessBoardData4;
					num5 = TraceRt.WI((num6), (315027365));
					goto IL_0439;
				case 13:
					if (num3 != -1)
					{
						num = 10;
						continue;
					}
					return;
				case 21:
					chessBoardData9.idx = num12;
					list2 = boardList[selectBoardIdx].ChessData;
					num7 = num10;
					chessBoardData5 = chessBoardData10;
					if (TraceRt.On)
					{
						chessBoardData = chessBoardData5;
						num2 = num7;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_049f;
				case 10:
					num10 = 0;
					goto IL_03ab;
				case 9:
					num10 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03ab;
				case 1:
					chessBoardData10 = boardList[selectBoardIdx].ChessData[num10];
					chessBoardData8 = chessBoardData10;
					num11 = num3;
					if (TraceRt.On)
					{
						num12 = num11;
						chessBoardData9 = chessBoardData8;
						num = 8;
						continue;
					}
					goto IL_047d;
				case 2:
					if (((ChessBoardData)(boardList[selectBoardIdx].ChessData[num4])).id == characterChessID)
					{
						num = 7;
						continue;
					}
					goto IL_0135;
				case 4:
					num3 = -1;
					num4 = 0;
					goto IL_0096;
				case 8:
					chessBoardData8 = chessBoardData9;
					num11 = TraceRt.WI((num12), (ExprUtility.Add((-688568129), (785032413))));
					goto IL_047d;
				case 19:
					if (num10 < boardList[selectBoardIdx].ChessData.Count)
					{
						num = 14;
						continue;
					}
					return;
				case 18:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0096;
				case 6:
					if (boardList[selectBoardIdx].ChessData[num10].idx == idx)
					{
						num = 1;
						continue;
					}
					goto IL_011d;
				case 11:
					chessBoardData4.idx = num6;
					list4 = boardList[selectBoardIdx].ChessData;
					num9 = num4;
					chessBoardData7 = chessBoardData2;
					if (TraceRt.On)
					{
						chessBoardData6 = chessBoardData7;
						num8 = num9;
						list3 = list4;
						num = 16;
						continue;
					}
					goto IL_045b;
				case 3:
					list2 = list;
					num7 = num2;
					chessBoardData5 = chessBoardData;
					TraceRt.WS((423953572));
					goto IL_049f;
				case 17:
					num = ((num4 < boardList[selectBoardIdx].ChessData.Count) ? 2 : 13);
					continue;
				case 5:
					list3[num8] = chessBoardData6;
					goto IL_0135;
				case 7:
					num3 = boardList[selectBoardIdx].ChessData[num4].idx;
					chessBoardData2 = boardList[selectBoardIdx].ChessData[num4];
					chessBoardData3 = chessBoardData2;
					num5 = idx;
					if (TraceRt.On)
					{
						num6 = num5;
						chessBoardData4 = chessBoardData3;
						num = 20;
						continue;
					}
					goto IL_0439;
				case 0:
					{
						list[num2] = chessBoardData;
						goto IL_011d;
					}
					IL_049f:
					chessBoardData = chessBoardData5;
					num2 = num7;
					list = list2;
					num = 0;
					continue;
					IL_011d:
					num = 9;
					continue;
					IL_0439:
					num6 = num5;
					chessBoardData4 = chessBoardData3;
					num = 11;
					continue;
					IL_0096:
					num = 17;
					continue;
					IL_0135:
					num = 18;
					continue;
					IL_047d:
					num12 = num11;
					chessBoardData9 = chessBoardData8;
					num = 21;
					continue;
					IL_03ab:
					num = 19;
					continue;
					IL_045b:
					chessBoardData6 = chessBoardData7;
					num8 = num9;
					list3 = list4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E2((70491234), (characterChessID), (idx));
			goto IL_0105;
		}

		public int GetNextUnlockCellCost(int boardIdx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0182;
			IL_0182:
			num = 2;
			goto IL_000c;
			IL_000c:
			int result = default;
			List<int> list = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					result = ExprUtility.Multiply((-1691519837), (0));
					if (boardIdx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					goto IL_018e;
				case 1:
					result = list[Math.Min(ExprUtility.Subtract((list.Count), (1)), count)];
					goto IL_018e;
				case 0:
				{
					cfg.Board.CBoard cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardList[boardIdx].boardID));
					list = ((cfg.Board.CBoardUnlock)(((cfg.Board.TbBoardUnlock)(((Tables)(CfgManager.tables)).TbBoardUnlock)).GetOrDefault((((cfg.Board.CBoard)(cBoard)).UnlockID)))).NeedPerception;
					count = boardList[boardIdx].ReleaseList.Count;
					if (list.Count > 0)
					{
						num = 1;
						continue;
					}
					goto IL_018e;
				}
				case 4:
					{
						if (boardIdx < boardList.Count)
						{
							num = 0;
							continue;
						}
						goto IL_018e;
					}
					IL_018e:
					return result;
				}
				break;
			}
			TraceRt.E1((400520629), (boardIdx));
			goto IL_0182;
		}

		public void ReInitBoard(int boardIdx, TeamExtraBuildData data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_0093;
			IL_0093:
			num = 3;
			goto IL_000c;
			IL_000c:
			List<ChessBoardData> list = default;
			List<Vector2_Int> list3 = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			CharacterExtraBuildData current2 = default;
			ChessSaveInfo current = default;
			ChessSaveInfo current3 = default;
			while (true)
			{
				List<ChessBoardData> list2;
				List<Vector2_Int> list4;
				switch (num)
				{
				case 4:
					list2 = list;
					TraceRt.WS((30327473));
					goto IL_012d;
				case 2:
					list4 = boardList[boardIdx].ReleaseList;
					if (TraceRt.On)
					{
						list3 = list4;
						num = 1;
						continue;
					}
					goto IL_0111;
				case 1:
					list4 = list3;
					TraceRt.WS((41720664));
					goto IL_0111;
				case 5:
					list3.Clear();
					list2 = boardList[boardIdx].ChessData;
					if (TraceRt.On)
					{
						list = list2;
						num = 4;
						continue;
					}
					goto IL_012d;
				case 3:
					if (boardList.Count <= selectBoardIdx)
					{
						return;
					}
					num = 2;
					continue;
				case 6:
					{
						list.Clear();
						Dictionary<int, CharacterExtraBuildData>.ValueCollection.Enumerator enumerator = data.data.Values.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 3;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID != 0)
											{
												num = 1;
												continue;
											}
											break;
										case 2:
										{
											int ipid = current2.ipid;
											cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(ipid));
											if (cIPCharacter != null)
											{
												num = 0;
												continue;
											}
											break;
										}
										default:
											current2 = enumerator.Current;
											if (current2.OnStageState != (EOnStageState)2)
											{
												num = 2;
												continue;
											}
											break;
										case 1:
										{
											List<ChessSaveInfo>.Enumerator enumerator2 = allChess.GetEnumerator();
											try
											{
												while (true)
												{
													IL_027d:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 2:
															((BoardInfo)(boardList[selectBoardIdx])).TryAddChessOnBoard((current));
															return;
														case 1:
															if (enumerator2.MoveNext())
															{
																num = 0;
																continue;
															}
															goto end_IL_0212;
														}
														current = enumerator2.Current;
														if (current.id == ((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID)
														{
															num = 2;
															continue;
														}
														goto IL_027d;
														continue;
														end_IL_0212:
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
											break;
										}
										}
										break;
									}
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
						{
							List<ChessSaveInfo>.Enumerator enumerator2 = allChess.GetEnumerator();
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
											if (!enumerator2.MoveNext())
											{
												return;
											}
											num = 0;
											continue;
										case 2:
											((BoardInfo)(boardList[selectBoardIdx])).TryAddChessOnBoard((current3));
											return;
										}
										current3 = enumerator2.Current;
										if (((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((current3.id)))).Type != (cfg.Board.ECellType)6)
										{
											break;
										}
										num = 2;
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
					IL_012d:
					list = list2;
					num = 6;
					continue;
					IL_0111:
					list3 = list4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((314444782), (boardIdx));
			goto IL_0093;
		}

		public TeamSaveData Clone()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0071;
			IL_0071:
			num = 5;
			goto IL_000b;
			IL_000b:
			TeamSaveData teamSaveData8 = default;
			TeamSaveData teamSaveData7 = default;
			int num3 = default;
			PresetTeamData presetTeamData = default;
			TeamSaveData teamSaveData2 = default;
			TeamSaveData teamSaveData = default;
			while (true)
			{
				TeamSaveData teamSaveData5;
				TeamSaveData teamSaveData6;
				int num2;
				TeamSaveData teamSaveData3;
				TeamSaveData teamSaveData4;
				PresetTeamData presetTeamData2;
				switch (num)
				{
				case 1:
					teamSaveData5 = teamSaveData8;
					teamSaveData6 = teamSaveData7;
					num2 = TraceRt.WI((num3), (284651554));
					goto IL_00db;
				case 0:
					teamSaveData3 = teamSaveData8;
					teamSaveData7.dataSource = (ESaveDataSource)num3;
					teamSaveData4 = teamSaveData3;
					presetTeamData2 = parent;
					if (TraceRt.On)
					{
						presetTeamData = presetTeamData2;
						teamSaveData2 = teamSaveData4;
						teamSaveData = teamSaveData3;
						num = 3;
						continue;
					}
					goto IL_00fa;
				case 5:
					teamSaveData5 = new TeamSaveData();
					((TeamSaveData)(teamSaveData5)).CopyFrom((TeamSaveData)(this));
					teamSaveData6 = teamSaveData5;
					num2 = (int)dataSource;
					if (TraceRt.On)
					{
						num3 = num2;
						teamSaveData7 = teamSaveData6;
						teamSaveData8 = teamSaveData5;
						num = 1;
						continue;
					}
					goto IL_00db;
				case 3:
					teamSaveData3 = teamSaveData;
					teamSaveData4 = teamSaveData2;
					presetTeamData2 = presetTeamData;
					TraceRt.WO((presetTeamData2), (457381320));
					goto IL_00fa;
				case 4:
					{
						TeamSaveData result = teamSaveData;
						teamSaveData2.parent = presetTeamData;
						return result;
					}
					IL_00db:
					num3 = num2;
					teamSaveData7 = teamSaveData6;
					teamSaveData8 = teamSaveData5;
					num = 0;
					continue;
					IL_00fa:
					presetTeamData = presetTeamData2;
					teamSaveData2 = teamSaveData4;
					teamSaveData = teamSaveData3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((454031347));
			goto IL_0071;
		}

		public void SaveData()
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0008;
			}
			goto IL_007c;
			IL_007c:
			num = 9;
			goto IL_0008;
			IL_0008:
			ClientSceneManagerComponent clientSceneManagerComponent = default;
			ESaveDataSource eSaveDataSource = default;
			PresetTeamData presetTeamData = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
				{
					ClientSceneManagerComponent instance = ClientSceneManagerComponent.Instance;
					if (instance == null)
					{
						clientSceneManagerComponent = instance;
						num = 7;
					}
					else
					{
						clientSceneManagerComponent = instance;
						num = 4;
					}
					continue;
				}
				case 2:
					if ((uint)(eSaveDataSource - 2) <= (uint)2)
					{
						num = 6;
						continue;
					}
					return;
				case 9:
					eSaveDataSource = dataSource;
					num = ((eSaveDataSource == (ESaveDataSource)(1)) ? 0 : 2);
					continue;
				case 0:
				{
					PresetTeamData presetTeamData2 = parent;
					if (presetTeamData2 == null)
					{
						presetTeamData = presetTeamData2;
						num = 1;
					}
					else
					{
						presetTeamData = presetTeamData2;
						num = 5;
					}
					continue;
				}
				case 7:
					obj = null;
					goto IL_015b;
				case 3:
				{
					Scene scene = (Scene)obj2;
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_SaveTeamDataEvent
					{
						data = this
					}));
					return;
				}
				case 1:
					return;
				case 5:
					((PresetTeamData)(presetTeamData)).SaveData((TeamSaveData)(this));
					return;
				case 4:
					{
						obj = ((Entity)(clientSceneManagerComponent)).GetChild<Scene>((1));
						goto IL_015b;
					}
					IL_015b:
					obj2 = obj;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((865283830), (-768172617))));
			goto IL_007c;
		}

		public void SaveData(TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0094;
			IL_0094:
			num = 8;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			ClientSceneManagerComponent clientSceneManagerComponent = default;
			ESaveDataSource eSaveDataSource = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
				{
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					ClientSceneManagerComponent instance = ClientSceneManagerComponent.Instance;
					if (instance == null)
					{
						clientSceneManagerComponent = instance;
						num = 5;
					}
					else
					{
						clientSceneManagerComponent = instance;
						num = 0;
					}
					continue;
				}
				case 9:
					((PresetTeamData)(parent)).SaveData();
					goto IL_0089;
				case 5:
					obj2 = null;
					goto IL_019b;
				case 7:
					((TeamEntity)(team)).FreshBackUpData();
					return;
				case 4:
					if (parent != null)
					{
						num = 9;
						continue;
					}
					goto IL_0089;
				case 6:
					if ((uint)(eSaveDataSource - 2) <= (uint)2)
					{
						num = 2;
						continue;
					}
					goto IL_0089;
				case 8:
					eSaveDataSource = dataSource;
					num = ((eSaveDataSource == (ESaveDataSource)(1)) ? 4 : 6);
					continue;
				case 0:
					obj2 = ((Entity)(clientSceneManagerComponent)).GetChild<Scene>((num2));
					goto IL_019b;
				case 3:
					{
						Scene scene = (Scene)obj;
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(scene), (new Evt_SaveTeamDataEvent
						{
							data = this
						}));
						goto IL_0089;
					}
					IL_019b:
					obj = obj2;
					num = 3;
					continue;
					IL_0089:
					if (team != null)
					{
						num = 7;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((521156206));
			goto IL_0094;
		}

		public unsafe bool CheckCharactersForceOnStage(TeamExtraBuildData data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_003a;
			IL_003a:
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
						Dictionary<int, CharacterExtraBuildData>.ValueCollection.Enumerator enumerator = data.data.Values.GetEnumerator();
						try
						{
							BoardInfo boardInfo = default;
							bool flag = default;
							int num3 = default;
							CharacterExtraBuildData current = default;
							cfg.ip_character.CIPCharacter cIPCharacter = default;
							while (true)
							{
								IL_0361:
								num = 5;
								while (true)
								{
									switch (num)
									{
									case 11:
										boardInfo = boardList[selectBoardIdx];
										flag = (byte)(0) != 0;
										num3 = 0;
										goto IL_0349;
									case 2:
										num = ((current.OnStageState != (EOnStageState)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 6);
										continue;
									case 5:
									{
										if (!enumerator.MoveNext())
										{
											goto end_IL_0241;
										}
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 3:
												break;
											default:
												goto IL_00f6;
											case 4:
												goto IL_0115;
											case 1:
												goto IL_0134;
											case 2:
												goto end_IL_00a6;
											}
											if (((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID == 0)
											{
												goto end_IL_0243;
											}
											num = 2;
											continue;
											IL_0134:
											int ipid = current.ipid;
											cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(ipid));
											if (cIPCharacter == null)
											{
												goto end_IL_0243;
											}
											num = 3;
											continue;
											IL_0128:
											num = 1;
											continue;
											IL_0115:
											if (current.OnStageState != (EOnStageState)2)
											{
												goto end_IL_0243;
											}
											goto IL_0128;
											IL_00f6:
											current = enumerator.Current;
											if (current.OnStageState != (EOnStageState)(1))
											{
												num = 4;
												continue;
											}
											goto IL_0128;
											continue;
											end_IL_00a6:
											break;
										}
										bool flag2 = (byte)(0) != 0;
										List<ChessSaveInfo>.Enumerator enumerator2 = allChess.GetEnumerator();
										try
										{
											while (true)
											{
												IL_01af:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 0:
														if (enumerator2.MoveNext())
														{
															num = 1;
															continue;
														}
														goto end_IL_019a;
													case 2:
														flag2 = (byte)(1) != 0;
														goto end_IL_019a;
													}
													if (enumerator2.Current.id == ((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID)
													{
														num = 2;
														continue;
													}
													goto IL_01af;
													continue;
													end_IL_019a:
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
										if (flag2)
										{
											num = 9;
											continue;
										}
										break;
									}
									case 7:
										if (num3 >= boardInfo.ChessData.Count)
										{
											goto IL_0407;
										}
										num = 10;
										continue;
									case 10:
										num = ((((ChessBoardData)(boardInfo.ChessData[num3])).id != ((cfg.ip_character.CIPCharacter)(cIPCharacter)).ChessID) ? 3 : 4);
										continue;
									case 0:
										return (byte)(0) != 0;
									case 1:
										if (current.OnStageState == (EOnStageState)2 && flag)
										{
											num = 0;
											continue;
										}
										break;
									default:
										if (boardList.Count > selectBoardIdx)
										{
											num = 11;
											continue;
										}
										break;
									case 3:
										num3 += 1;
										goto IL_0349;
									case 4:
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										goto IL_0407;
									case 8:
										return (byte)(0) != 0;
									case 6:
										{
											num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
											if (num2 <= 3 && !flag)
											{
												num = 8;
												continue;
											}
											break;
										}
										IL_0349:
										num = 7;
										continue;
										IL_0407:
										num = 2;
										continue;
										end_IL_0243:
										break;
									}
									goto IL_0361;
									continue;
									end_IL_0241:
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
			TraceRt.E0((ExprUtility.Add((-268898811), (484406413))));
			goto IL_003a;
		}

		[AsyncStateMachine(typeof(<Judgment>d__76))]
		public unsafe ETTask<bool> Judgment(string header = "")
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
				<Judgment>d__76 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.<>4__this = this;
				obj.header = header;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((43532656));
			goto IL_003a;
		}

		[AsyncStateMachine(typeof(<CheckHasCanUnlockCell>d__77))]
		public unsafe ETTask<bool> CheckHasCanUnlockCell(TeamExtraBuildData extraData)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<CheckHasCanUnlockCell>d__77 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.<>4__this = this;
				obj.extraData = extraData;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((40778568));
			goto IL_0029;
		}

		static TeamSaveData()
		{
			LoaderID = 0;
			DefaultChessLv = 1;
			TeamSaveData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2487_default;
			__obf_state_2487_12:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2487_11;
				}
				goto IL_01a9;
			__obf_state_2487_10:
				if (!MemoryPackFormatterProvider.IsRegistered<List<BoardInfo>>())
				{
					goto __obf_state_2487_13;
				}
				goto IL_00e8;
			__obf_state_2487_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TeamSaveData>())
				{
					goto __obf_state_2487_0;
				}
				goto IL_00aa;
			__obf_state_2487_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TeamSaveData>)(new TeamSaveDataFormatter()));
				goto IL_00aa;
			__obf_state_2487_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<int, List<int>>>)(new DictionaryFormatter<int, List<int>>()));
				goto IL_0080;
			__obf_state_2487_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, List<int>>>())
				{
					goto __obf_state_2487_1;
				}
				goto IL_0080;
			__obf_state_2487_9:
				if (!MemoryPackFormatterProvider.IsRegistered<TeamSaveData[]>())
				{
					goto __obf_state_2487_7;
				}
				goto IL_0152;
			__obf_state_2487_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ChessSaveInfo>>)(new ListFormatter<ChessSaveInfo>()));
				goto IL_011d;
			__obf_state_2487_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ChessSaveInfo>>())
				{
					goto __obf_state_2487_5;
				}
				goto IL_011d;
			__obf_state_2487_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TeamSaveData[]>)(new ArrayFormatter<TeamSaveData>()));
				goto IL_0152;
			__obf_state_2487_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_2487_2;
				}
				return;
			__obf_state_2487_13:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<BoardInfo>>)(new ListFormatter<BoardInfo>()));
				goto IL_00e8;
			__obf_state_2487_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_01a9;
			__obf_state_2487_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
					return;
				}
			IL_00aa:
				goto __obf_state_2487_9;
			IL_011d:
				goto __obf_state_2487_4;
			IL_01a9:
				goto __obf_state_2487_6;
			IL_0152:
				goto __obf_state_2487_10;
			IL_00e8:
				goto __obf_state_2487_3;
			IL_0080:
				goto __obf_state_2487_12;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TeamSaveData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.teamName);
			writer.WriteUnmanaged(in value.selectBoardIdx);
			ListFormatter.SerializePackable(ref writer, value.boardList);
			ListFormatter.SerializePackable(ref writer, value.allChess);
			writer.WriteValue(in value.characterVTypeList);
			writer.WriteValue(in value.labels);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TeamSaveData? value)
		{
			int num = 2;
			List<ChessSaveInfo> list3 = default;
			byte b = default;
			int num2 = default;
			List<BoardInfo> list = default;
			Dictionary<int, List<int>> dictionary = default;
			List<string> list2 = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_0634;
				case 11:
					text = value.teamName;
					num2 = value.selectBoardIdx;
					list = value.boardList;
					list3 = value.allChess;
					dictionary = value.characterVTypeList;
					list2 = value.labels;
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					ListFormatter.DeserializePackable(ref reader, ref list);
					ListFormatter.DeserializePackable(ref reader, ref list3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					goto IL_067d;
				case 34:
					value.boardList = list;
					goto IL_04ad;
				case 20:
					num = ((b <= b2) ? 1 : 12);
					break;
				case 4:
					value.teamName = text;
					value.selectBoardIdx = num2;
					value.boardList = list;
					value.allChess = list3;
					value.characterVTypeList = dictionary;
					value.labels = list2;
					return;
				case 9:
					num = ((value != null) ? 11 : 39);
					break;
				case 1:
					num = ((value == null) ? 49 : 3);
					break;
				case 47:
					value.teamName = text;
					goto IL_02a7;
				case 32:
					value.labels = list2;
					return;
				case 33:
					if (value != null)
					{
						goto IL_067d;
					}
					goto IL_078b;
				case 35:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_04ad;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0634;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 10;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 6 : 6);
					num = 42;
					break;
				case 26:
					value.characterVTypeList = dictionary;
					goto IL_02f8;
				case 6:
					value.selectBoardIdx = num2;
					goto IL_0304;
				case 30:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0634;
				case 36:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0304;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 6)
					{
					}
					goto IL_0634;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_07b1;
				case 49:
					text = null;
					num2 = 0;
					list = null;
					list3 = null;
					dictionary = null;
					list2 = null;
					goto IL_02e1;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					list = ListFormatter.DeserializePackable<BoardInfo>(ref reader);
					list3 = ListFormatter.DeserializePackable<ChessSaveInfo>(ref reader);
					dictionary = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<int, List<int>>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_078b;
				case 10:
					value = null;
					return;
				case 44:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_05ce;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0634;
				case 46:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_0634;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TeamSaveData)), ((b2)), ((b)));
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_0634;
				case 25:
					value.boardList = list;
					goto IL_05da;
				case 21:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_02a7;
				case 40:
					value.allChess = list3;
					goto IL_02ec;
				case 23:
					ListFormatter.DeserializePackable(ref reader, ref list3);
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_0634;
				case 29:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_02ec;
				case 38:
					value = new TeamSaveData();
					num = ((!MemoryPackSerializer.release) ? 17 : 21);
					break;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref dictionary);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_0634;
				case 43:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0256;
				case 42:
					b2 = (byte)num3;
					num = ((b == b2) ? 9 : 20);
					break;
				case 0:
					value.allChess = list3;
					goto IL_05ce;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					_ = 6;
					goto IL_0634;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0634;
				case 22:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0610;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0634;
				case 3:
					text = value.teamName;
					num2 = value.selectBoardIdx;
					list = value.boardList;
					list3 = value.allChess;
					dictionary = value.characterVTypeList;
					list2 = value.labels;
					goto IL_02e1;
				case 37:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_02f8;
				case 5:
					value.labels = list2;
					return;
				case 7:
					value.characterVTypeList = dictionary;
					goto IL_0256;
				case 24:
					value.teamName = text;
					goto IL_07b1;
				case 27:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 15:
					value.selectBoardIdx = num2;
					goto IL_0610;
				case 18:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_05da;
				case 13:
					{
						if (6 <= b)
						{
							num = 5;
							break;
						}
						return;
					}
					IL_04ad:
					num = 44;
					break;
					IL_0304:
					num = 18;
					break;
					IL_0610:
					num = 35;
					break;
					IL_02f8:
					num = 27;
					break;
					IL_0256:
					num = 13;
					break;
					IL_067d:
					num = 4;
					break;
					IL_02ec:
					num = 43;
					break;
					IL_05da:
					num = 29;
					break;
					IL_0634:
					num = 33;
					break;
					IL_078b:
					num = 38;
					break;
					IL_05ce:
					num = 37;
					break;
					IL_02e1:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 31 : 41);
						break;
					}
					goto IL_0634;
					IL_02a7:
					num = 36;
					break;
					IL_07b1:
					num = 22;
					break;
				}
			}
		}
	}
}
