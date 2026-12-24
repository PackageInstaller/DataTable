namespace VGame.Battle.Function
{
	[FriendOf(typeof(DetailBoard))]
	[FriendOf(typeof(DetailChess))]
	public static class DetailBoardSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_DetailBoard_AwakeSystem : AwakeSystem<DetailBoard>
		{
			protected override void Awake(DetailBoard self)
			{
				DetailBoardSystem.Awake((DetailBoard)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_DetailBoard_DestroySystem : DestroySystem<DetailBoard>
		{
			protected override void Destroy(DetailBoard self)
			{
				DetailBoardSystem.Destroy((DetailBoard)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this DetailBoard self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 3;
			goto IL_0008;
			IL_0008:
			DetailBoard detailBoard = default;
			BuffComponent buffComponent = default;
			while (true)
			{
				DetailBoard detailBoard2;
				BuffComponent buffComponent2;
				switch (num)
				{
				case 1:
					detailBoard2 = detailBoard;
					buffComponent2 = buffComponent;
					TraceRt.WO((buffComponent2), (108155148));
					goto IL_009b;
				case 3:
					detailBoard2 = self;
					buffComponent2 = ((Entity)(self)).AddComponent<BuffComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (TraceRt.On)
					{
						buffComponent = buffComponent2;
						detailBoard = detailBoard2;
						num = 1;
						continue;
					}
					goto IL_009b;
				case 2:
					{
						detailBoard.buffComp = buffComponent;
						((Entity)(self)).AddComponent<EventDispatcherComponent>((((byte)(0))) != 0);
						return;
					}
					IL_009b:
					buffComponent = buffComponent2;
					detailBoard = detailBoard2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((359716860));
			goto IL_0039;
		}

		[EntitySystem]
		private static void Destroy(this DetailBoard self)
		{
		}

		public unsafe static void LoadData(this DetailBoard self, BoardData board, int boardID, TeamExtraBuildData extraData, BattleBuildConf buildData)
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
				CBoard cBoard = ((TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardID));
				((BuffComponent)(self.buffComp)).RemoveAllBuffImmediately();
				List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00cb:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0093;
								}
								num = 1;
								continue;
							}
							((DisposeObject)(enumerator.Current)).Dispose();
							goto IL_00cb;
							continue;
							end_IL_0093:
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
				List<DetailChess> list = default;
				DetailBoard detailBoard3 = default;
				List<RowData> list13 = default;
				Vector2_Int vector2_Int2 = default;
				DetailBoard detailBoard5 = default;
				List<DetailChess> list12 = default;
				List<Vector2_Int> list9 = default;
				List<Vector2_Int> list3 = default;
				List<Vector2_Int> list2 = default;
				DetailBoard detailBoard7 = default;
				TeamExtraBuildData teamExtraBuildData = default;
				BattleBuildConf battleBuildConf = default;
				DetailBoard detailBoard10 = default;
				DetailBoard detailBoard9 = default;
				int num7 = default;
				DetailBoard detailBoard2 = default;
				int num5 = default;
				DetailChess detailChess3 = default;
				List<DetailChess> list5 = default;
				List<ChessSaveInfo> list6 = default;
				ChessBoardData chessBoardData = default;
				ChessSaveInfo chessSaveInfo = default;
				ChessSaveInfo current2 = default;
				ChessBoardData chessBoardData2 = default;
				int num3 = default;
				ChessBoardData chessBoardData5 = default;
				List<DetailChess> list8 = default;
				DetailChess detailChess6 = default;
				while (true)
				{
					List<DetailChess> list17;
					switch (num)
					{
					default:
						list17 = self.ChessData;
						if (TraceRt.On)
						{
							list = list17;
							num = 1;
							break;
						}
						goto IL_0155;
					case 1:
						list17 = list;
						TraceRt.WS((498872690));
						goto IL_0155;
					case 2:
						{
							list.Clear();
							enumerator = self.BacukUpCharacter.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0198:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_017c;
											}
											num = 1;
											continue;
										}
										((DisposeObject)(enumerator.Current)).Dispose();
										goto IL_0198;
										continue;
										end_IL_017c:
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
								DetailBoard detailBoard4;
								Vector2_Int vector2_Int;
								List<DetailChess> list16;
								List<Vector2_Int> list10;
								List<Vector2_Int> list11;
								DetailBoard detailBoard11;
								TeamExtraBuildData teamExtraBuildData2;
								DetailBoard detailBoard12;
								BattleBuildConf battleBuildConf2;
								DetailBoard detailBoard6;
								List<RowData> list14;
								List<Vector2_Int> list15;
								DetailBoard detailBoard8;
								int num6;
								DetailBoard detailBoard;
								int num4;
								switch (num)
								{
								case 4:
									detailBoard3.Data = list13;
									detailBoard4 = self;
									vector2_Int = board.size;
									if (TraceRt.On)
									{
										vector2_Int2 = vector2_Int;
										detailBoard5 = detailBoard4;
										num = 13;
										break;
									}
									goto IL_04d6;
								case 8:
									list16 = list12;
									TraceRt.WS((512449506 ^ 0x23D593B));
									goto IL_0458;
								default:
									list16 = self.BacukUpCharacter;
									if (TraceRt.On)
									{
										list12 = list16;
										num = 8;
										break;
									}
									goto IL_0458;
								case 1:
									list9.Clear();
									list10 = self.ReleaseList;
									list11 = board.ReleaseList;
									if (TraceRt.On)
									{
										list3 = list11;
										list2 = list10;
										num = 12;
										break;
									}
									goto IL_0552;
								case 18:
									detailBoard11 = detailBoard7;
									teamExtraBuildData2 = teamExtraBuildData;
									TraceRt.WO((teamExtraBuildData2), (0x6D04491A ^ 1848139307));
									goto IL_0516;
								case 17:
									detailBoard5.size = vector2_Int2;
									detailBoard12 = self;
									battleBuildConf2 = buildData;
									if (TraceRt.On)
									{
										battleBuildConf = battleBuildConf2;
										detailBoard10 = detailBoard12;
										num = 7;
										break;
									}
									goto IL_04f6;
								case 12:
									list10 = list2;
									list11 = list3;
									TraceRt.WS((17237668));
									goto IL_0552;
								case 9:
									detailBoard9.boardSkillID = num7;
									detailBoard6 = self;
									list14 = board.data;
									if (TraceRt.On)
									{
										list13 = list14;
										detailBoard3 = detailBoard6;
										num = 10;
										break;
									}
									goto IL_04b6;
								case 0:
									list15 = list9;
									TraceRt.WS((ExprUtility.Xor((1330102447), (1575776131))));
									goto IL_0534;
								case 7:
									detailBoard12 = detailBoard10;
									battleBuildConf2 = battleBuildConf;
									TraceRt.WO((battleBuildConf2), (151399432));
									goto IL_04f6;
								case 14:
									detailBoard10.curData = battleBuildConf;
									detailBoard11 = self;
									teamExtraBuildData2 = extraData;
									if (TraceRt.On)
									{
										teamExtraBuildData = teamExtraBuildData2;
										detailBoard7 = detailBoard11;
										num = 18;
										break;
									}
									goto IL_0516;
								case 13:
									detailBoard4 = detailBoard5;
									vector2_Int = vector2_Int2;
									TraceRt.WS((291028336));
									goto IL_04d6;
								case 5:
									detailBoard2.boardID = num5;
									detailBoard8 = self;
									num6 = ((CBoard)(cBoard)).BoardSkillID;
									if (TraceRt.On)
									{
										num7 = num6;
										detailBoard9 = detailBoard8;
										num = 11;
										break;
									}
									goto IL_0496;
								case 11:
									detailBoard8 = detailBoard9;
									num6 = TraceRt.WI((num7), (102893334));
									goto IL_0496;
								case 15:
									detailBoard7.extraBuildData = teamExtraBuildData;
									list15 = self.ReleaseList;
									if (TraceRt.On)
									{
										list9 = list15;
										num = 0;
										break;
									}
									goto IL_0534;
								case 10:
									detailBoard6 = detailBoard3;
									list14 = list13;
									TraceRt.WO((list14), (10653543));
									goto IL_04b6;
								case 16:
									list12.Clear();
									detailBoard = self;
									num4 = boardID;
									if (TraceRt.On)
									{
										num5 = num4;
										detailBoard2 = detailBoard;
										num = 6;
										break;
									}
									goto IL_0476;
								case 6:
									detailBoard = detailBoard2;
									num4 = TraceRt.WI((num5), (140556776));
									goto IL_0476;
								case 3:
									{
										list2.AddRange(list3);
										List<ChessBoardData>.Enumerator enumerator2 = board.ChessData.GetEnumerator();
										try
										{
											while (true)
											{
												IL_059c:
												num = 1;
												while (true)
												{
													List<DetailChess> list4;
													DetailChess detailChess2;
													switch (num)
													{
													default:
													{
														ChessBoardData current = enumerator2.Current;
														DetailChess detailChess = ((Entity)(self)).AddChild<DetailChess, ChessBoardData>((ChessBoardData)(current), (((byte)(1))) != 0);
														list4 = self.ChessData;
														detailChess2 = detailChess;
														if (TraceRt.On)
														{
															detailChess3 = detailChess2;
															list5 = list4;
															num = 2;
															continue;
														}
														break;
													}
													case 0:
														goto IL_05d9;
													case 2:
														list4 = list5;
														detailChess2 = detailChess3;
														TraceRt.WS((ExprUtility.Multiply((22338143), (-493292988))));
														break;
													case 1:
														if (enumerator2.MoveNext())
														{
															num = 3;
															continue;
														}
														goto end_IL_0581;
													}
													detailChess3 = detailChess2;
													list5 = list4;
													num = 0;
													continue;
													IL_05d9:
													list5.Add(detailChess3);
													goto IL_059c;
													continue;
													end_IL_0581:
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
											((DetailBoard)(self)).CalcAllChessLinkDic();
											PooledObject<List<ChessSaveInfo>> pooledObject = ListPool<ChessSaveInfo>.Get(out *(List<ChessSaveInfo>*)((UIntPtr)(&list6)));
											try
											{
												switch (0)
												{
												default:
												{
													((BoardData)(board)).GetBackUpCharacterChess((List<ChessSaveInfo>)(list6), (TeamExtraBuildData)(extraData));
													List<ChessSaveInfo>.Enumerator enumerator3 = list6.GetEnumerator();
													try
													{
														while (true)
														{
															num = 6;
															while (true)
															{
																ChessBoardData chessBoardData3;
																ChessSaveInfo chessSaveInfo2;
																ChessBoardData chessBoardData4;
																int num2;
																List<DetailChess> list7;
																DetailChess detailChess5;
																switch (num)
																{
																case 1:
																	chessBoardData3 = chessBoardData;
																	chessSaveInfo2 = chessSaveInfo;
																	TraceRt.WS((445403572));
																	goto IL_0829;
																default:
																	current2 = enumerator3.Current;
																	chessBoardData2 = new ChessBoardData();
																	chessBoardData4 = chessBoardData2;
																	num2 = -1;
																	if (TraceRt.On)
																	{
																		num3 = num2;
																		chessBoardData5 = chessBoardData4;
																		num = 4;
																		continue;
																	}
																	goto IL_0809;
																case 7:
																	list7 = list8;
																	detailChess5 = detailChess6;
																	TraceRt.WS((514597763 ^ 0xE31FA63));
																	break;
																case 3:
																	chessBoardData5.idx = num3;
																	chessBoardData3 = chessBoardData2;
																	chessSaveInfo2 = current2;
																	if (TraceRt.On)
																	{
																		chessSaveInfo = chessSaveInfo2;
																		chessBoardData = chessBoardData3;
																		num = 1;
																		continue;
																	}
																	goto IL_0829;
																case 6:
																	if (!enumerator3.MoveNext())
																	{
																		return;
																	}
																	num = 5;
																	continue;
																case 4:
																	chessBoardData4 = chessBoardData5;
																	num2 = TraceRt.WI((num3), (63583648));
																	goto IL_0809;
																case 0:
																{
																	chessBoardData.info = chessSaveInfo;
																	DetailChess detailChess4 = ((Entity)(self)).AddChild<DetailChess, ChessBoardData>((ChessBoardData)(chessBoardData2), (((byte)(1))) != 0);
																	list7 = self.BacukUpCharacter;
																	detailChess5 = detailChess4;
																	if (TraceRt.On)
																	{
																		detailChess6 = detailChess5;
																		list8 = list7;
																		num = 7;
																		continue;
																	}
																	break;
																}
																case 2:
																	goto end_IL_06dc;
																	IL_0829:
																	chessSaveInfo = chessSaveInfo2;
																	chessBoardData = chessBoardData3;
																	num = 0;
																	continue;
																	IL_0809:
																	num3 = num2;
																	chessBoardData5 = chessBoardData4;
																	num = 3;
																	continue;
																}
																detailChess6 = detailChess5;
																list8 = list7;
																num = 2;
																continue;
																end_IL_06dc:
																break;
															}
															list8.Add(detailChess6);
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
									IL_0476:
									num5 = num4;
									detailBoard2 = detailBoard;
									num = 5;
									break;
									IL_0552:
									list3 = list11;
									list2 = list10;
									num = 3;
									break;
									IL_0496:
									num7 = num6;
									detailBoard9 = detailBoard8;
									num = 9;
									break;
									IL_04d6:
									vector2_Int2 = vector2_Int;
									detailBoard5 = detailBoard4;
									num = 17;
									break;
									IL_0534:
									list9 = list15;
									num = 1;
									break;
									IL_04b6:
									list13 = list14;
									detailBoard3 = detailBoard6;
									num = 4;
									break;
									IL_0458:
									list12 = list16;
									num = 16;
									break;
									IL_04f6:
									battleBuildConf = battleBuildConf2;
									detailBoard10 = detailBoard12;
									num = 14;
									break;
									IL_0516:
									teamExtraBuildData = teamExtraBuildData2;
									detailBoard7 = detailBoard11;
									num = 15;
									break;
								}
							}
						}
						IL_0155:
						list = list17;
						num = 2;
						break;
					}
				}
			}
			}
			TraceRt.E1((405227600), (boardID));
			goto IL_0023;
		}

		public static DetailChess GetChess(this DetailBoard self, ECellType type, int groupID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_004d;
			IL_004d:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				DetailChess result = null;
				List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
				try
				{
					DetailChess current = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (current.idx == groupID)
								{
									num = 2;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (((DetailChess)(current)).type == type)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								return current;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return result;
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
			TraceRt.E1((ExprUtility.Multiply((1397312885), (562357146))), (groupID));
			goto IL_004d;
		}

		public static DetailChess GetChessOnPos(this DetailBoard self, Vector2_Int pos)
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
				DetailChess result = null;
				List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
				try
				{
					DetailChess current = default;
					while (true)
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (current.pos.x + current.size.x > pos.x)
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								return current;
							case 5:
								if (current.pos.y <= pos.y)
								{
									num = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current.pos.x <= pos.x)
								{
									num = 5;
									continue;
								}
								break;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return result;
							case 1:
								if (current.pos.y + current.size.y > pos.y)
								{
									num = 2;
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
			TraceRt.E0((152155991));
			goto IL_0034;
		}

		public static void BuildBuffCell(this DetailBoard self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_005a;
			IL_005a:
			num = 4;
			goto IL_000c;
			IL_000c:
			Vector2_Int vector2_Int = default;
			int num2 = default;
			int num3 = default;
			ECellBuff eCellBuff2 = default;
			List<RowData> data = default;
			ECellBuff eCellBuff = default;
			bool flag = default;
			int num5 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 14:
					num4 = 0;
					goto IL_02ef;
				case 10:
					vector2_Int = new Vector2_Int(num2, num3);
					eCellBuff2 = (ECellBuff)ExprUtility.Multiply((-1691519837), (0));
					num = (self.extraBuildData.CellsData.ContainsKey(vector2_Int) ? 7 : 6);
					continue;
				case 5:
					num = ((num3 < self.size.y) ? 10 : 2);
					continue;
				case 6:
					if (((CellData)(data[num2].elements[num3])).bBuff)
					{
						eCellBuff2 = eCellBuff;
					}
					goto IL_02d7;
				case 0:
					num3 = 0;
					goto IL_02ab;
				case 3:
					flag = (byte)num5 != 0;
					((DetailBoard)(self)).AddBuffCnt((ECellBuff)((int)eCellBuff2), ((flag ? ((byte)1) : ((byte)0))) != 0);
					((DetailBoard)(self)).AddBuffCnt((ECellBuff)(ExprUtility.Xor((1275490744), (1275590439))), ((flag ? ((byte)1) : ((byte)0))) != 0);
					if (eCellBuff2 != ECellBuff.Nan)
					{
						num = 9;
						continue;
					}
					goto IL_01bf;
				case 9:
					((DetailBoard)(self)).AddBuffCnt((ECellBuff)(100000), ((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01bf;
				case 11:
					num4 = (((self.ReleaseList.Contains(vector2_Int) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_02ef;
				case 2:
					num2 += 1;
					goto IL_02e3;
				case 7:
					eCellBuff2 = self.extraBuildData.CellsData[vector2_Int].buff;
					goto IL_02d7;
				case 8:
					if (num2 < self.size.x)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_02ab;
				case 13:
					num = ((!data[num2].elements[num3].bHasLock) ? 14 : 11);
					continue;
				case 4:
					{
						data = self.Data;
						eCellBuff = ((CBoard)(((TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((self.boardID)))).CellBuffType;
						num2 = 0;
						goto IL_02e3;
					}
					IL_02d7:
					num = 13;
					continue;
					IL_02e3:
					num = 8;
					continue;
					IL_02ef:
					num5 = num4;
					num = 3;
					continue;
					IL_01bf:
					num = 1;
					continue;
					IL_02ab:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((126003062));
			goto IL_005a;
		}

		public static void AddBuffCnt(this DetailBoard self, ECellBuff cellType, bool bLock)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_022e;
			IL_022e:
			num = 2;
			goto IL_000b;
			IL_000b:
			Dictionary<ECellBuff, int> dictionary6 = default;
			int num11 = default;
			int num13 = default;
			int num3 = default;
			int num2 = default;
			Dictionary<ECellBuff, int> dictionary = default;
			Dictionary<ECellBuff, int> dictionary4 = default;
			int num8 = default;
			int num9 = default;
			Dictionary<ECellBuff, int> dictionary3 = default;
			int num5 = default;
			int num7 = default;
			while (true)
			{
				Dictionary<ECellBuff, int> dictionary8;
				int num17;
				int num18;
				Dictionary<ECellBuff, int> dictionary5;
				int num10;
				int num12;
				Dictionary<ECellBuff, int> dictionary7;
				int num14;
				int num15;
				Dictionary<ECellBuff, int> dictionary2;
				int num4;
				int num6;
				switch (num)
				{
				case 7:
					dictionary6[(ECellBuff)num11] = num13;
					goto IL_0124;
				case 1:
				{
					dictionary8 = self.curData.BuffLockCnt;
					ECellBuff eCellBuff = cellType;
					int num16 = dictionary8[eCellBuff];
					num17 = (int)eCellBuff;
					num18 = num16 + (1);
					if (TraceRt.On)
					{
						num3 = num18;
						num2 = num17;
						dictionary = dictionary8;
						num = 14;
						continue;
					}
					goto IL_02cb;
				}
				case 9:
					dictionary5 = dictionary6;
					num10 = num11;
					num12 = num13;
					TraceRt.WS((78448688));
					goto IL_0266;
				case 8:
					dictionary4[(ECellBuff)num8] = num9;
					return;
				case 12:
				{
					dictionary7 = self.curData.BuffUnlockCnt;
					ECellBuff eCellBuff = cellType;
					int num16 = dictionary7[eCellBuff];
					num14 = (int)eCellBuff;
					num15 = num16 + (1);
					if (TraceRt.On)
					{
						num9 = num15;
						num8 = num14;
						dictionary4 = dictionary7;
						num = 3;
						continue;
					}
					goto IL_0287;
				}
				case 11:
					if (!self.curData.BuffUnlockCnt.ContainsKey(cellType))
					{
						num = 15;
						continue;
					}
					goto IL_0124;
				case 13:
					if (!self.curData.BuffLockCnt.ContainsKey(cellType))
					{
						num = 10;
						continue;
					}
					goto IL_01c7;
				case 14:
					dictionary8 = dictionary;
					num17 = num2;
					num18 = num3;
					TraceRt.WS((112353554));
					goto IL_02cb;
				case 15:
					dictionary5 = self.curData.BuffUnlockCnt;
					num10 = (int)cellType;
					num12 = 0;
					if (TraceRt.On)
					{
						num13 = num12;
						num11 = num10;
						dictionary6 = dictionary5;
						num = 9;
						continue;
					}
					goto IL_0266;
				case 3:
					dictionary7 = dictionary4;
					num14 = num8;
					num15 = num9;
					TraceRt.WS((264497178));
					goto IL_0287;
				case 2:
					num = ((!bLock) ? 11 : 13);
					continue;
				case 5:
					dictionary3[(ECellBuff)num5] = num7;
					goto IL_01c7;
				case 10:
					dictionary2 = self.curData.BuffLockCnt;
					num4 = (int)cellType;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num7 = num6;
						num5 = num4;
						dictionary3 = dictionary2;
						num = 4;
						continue;
					}
					goto IL_02a9;
				case 4:
					dictionary2 = dictionary3;
					num4 = num5;
					num6 = num7;
					TraceRt.WS((245148100));
					goto IL_02a9;
				case 0:
					{
						dictionary[(ECellBuff)num2] = num3;
						return;
					}
					IL_02a9:
					num7 = num6;
					num5 = num4;
					dictionary3 = dictionary2;
					num = 5;
					continue;
					IL_0266:
					num13 = num12;
					num11 = num10;
					dictionary6 = dictionary5;
					num = 7;
					continue;
					IL_0124:
					num = 12;
					continue;
					IL_01c7:
					num = 1;
					continue;
					IL_02cb:
					num3 = num18;
					num2 = num17;
					dictionary = dictionary8;
					num = 0;
					continue;
					IL_0287:
					num9 = num15;
					num8 = num14;
					dictionary4 = dictionary7;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((121586518 ^ 0x18459A5B), (bLock ? 1 : 0));
			goto IL_022e;
		}

		public static bool CheckAllBuffCellUnlock(this DetailBoard self, ECellBuff buff)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0009;
			}
			goto IL_019c;
			IL_019c:
			num = 4;
			goto IL_0009;
			IL_0009:
			int num3 = default;
			int num2 = default;
			Vector2_Int vector2_Int = default;
			ECellBuff eCellBuff = default;
			List<RowData> data = default;
			ECellBuff eCellBuff2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 7:
					num3 = 0;
					goto IL_0229;
				case 15:
					num2 += 1;
					goto IL_012f;
				case 5:
					vector2_Int = new Vector2_Int(num2, num3);
					eCellBuff = (ECellBuff)(0);
					num = (self.extraBuildData.CellsData.ContainsKey(vector2_Int) ? 12 : 11);
					continue;
				case 2:
					num = ((num2 >= self.size.x) ? 6 : 7);
					continue;
				case 3:
					num = ((num3 >= self.size.y) ? 15 : 5);
					continue;
				case 14:
					if (data[num2].elements[num3].bHasLock)
					{
						num = 13;
						continue;
					}
					goto IL_008e;
				case 13:
					if (!self.ReleaseList.Contains(vector2_Int))
					{
						num = 0;
						continue;
					}
					goto IL_008e;
				case 16:
					if (buff != (ECellBuff)100000 || eCellBuff == ECellBuff.Nan)
					{
						goto IL_008e;
					}
					goto IL_00c5;
				case 1:
					if (eCellBuff != buff)
					{
						num = 9;
						continue;
					}
					goto IL_00c5;
				case 8:
					num3 += 1;
					goto IL_0229;
				case 9:
					if (buff != (ECellBuff)ExprUtility.Xor((1275490744), (1275590439)))
					{
						num = 16;
						continue;
					}
					goto IL_00c5;
				case 12:
					eCellBuff = self.extraBuildData.CellsData[vector2_Int].buff;
					goto IL_00ad;
				case 4:
					data = self.Data;
					eCellBuff2 = ((CBoard)(((TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((self.boardID)))).CellBuffType;
					num2 = 0;
					goto IL_012f;
				case 11:
					if (((CellData)(data[num2].elements[num3])).bBuff)
					{
						eCellBuff = eCellBuff2;
					}
					goto IL_00ad;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_00ad:
					num = 1;
					continue;
					IL_012f:
					num = 2;
					continue;
					IL_00c5:
					num = 14;
					continue;
					IL_0229:
					num = 3;
					continue;
					IL_008e:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((0x26CA774 ^ 80125839));
			goto IL_019c;
		}

		public static bool HasBuffCellInRange(this DetailBoard self, Vector2_Int pos, Vector2_Int size, ECellBuff buff = ECellBuff.Any)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_029e;
			IL_029e:
			num = 12;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			List<RowData> data = default;
			ECellBuff eCellBuff2 = default;
			int num2 = default;
			ECellBuff eCellBuff = default;
			Vector2_Int key = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((num3 < ExprUtility.Add((pos.y), (size.y))) ? 15 : 6);
					continue;
				case 13:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 12:
					num = ((buff != (ECellBuff)(1275490744 ^ 0x4C07F727)) ? 2 : 7);
					continue;
				case 2:
					data = self.Data;
					eCellBuff2 = ((CBoard)(((TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((self.boardID)))).CellBuffType;
					num2 = pos.x;
					goto IL_0292;
				case 5:
					if (eCellBuff == buff)
					{
						num = 17;
						continue;
					}
					goto IL_0210;
				case 19:
					if (buff != (ECellBuff)100000)
					{
						num = 5;
						continue;
					}
					if (eCellBuff != ECellBuff.Nan)
					{
						num = 8;
						continue;
					}
					goto IL_0210;
				case 7:
					return (byte)(1) != 0;
				case 20:
					num3 = pos.y;
					goto IL_0176;
				case 9:
					if (((CellData)(data[num2].elements[num3])).bBuff)
					{
						eCellBuff = eCellBuff2;
					}
					goto IL_01a6;
				case 18:
					eCellBuff = self.extraBuildData.CellsData[key].buff;
					goto IL_0277;
				case 1:
					num = ((num2 < pos.x + size.x) ? 20 : 4);
					continue;
				case 16:
					num3 += 1;
					goto IL_0176;
				case 0:
					if (buff != eCellBuff2)
					{
						goto IL_01a6;
					}
					goto IL_02aa;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0292;
				case 17:
					return (byte)(1) != 0;
				case 10:
					if (num3 < data[num2].elements.Count)
					{
						num = 14;
						continue;
					}
					goto IL_0210;
				case 15:
					if (num2 < data.Count)
					{
						num = 10;
						continue;
					}
					goto IL_0210;
				case 14:
					key = new Vector2_Int(num2, num3);
					eCellBuff = (ECellBuff)ExprUtility.Multiply((-1691519837), (0));
					if (self.extraBuildData.CellsData.ContainsKey(key))
					{
						num = 18;
						continue;
					}
					goto IL_0277;
				case 4:
					{
						return buff == (ECellBuff)ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0176:
					num = 11;
					continue;
					IL_0277:
					if (eCellBuff != ECellBuff.Nan)
					{
						if (eCellBuff2 != ECellBuff.Nan)
						{
							num = 0;
							continue;
						}
						goto IL_01a6;
					}
					goto IL_02aa;
					IL_02aa:
					num = 9;
					continue;
					IL_01a6:
					if (buff == ECellBuff.Nan)
					{
						if (eCellBuff != ECellBuff.Nan)
						{
							num = 13;
							continue;
						}
						goto IL_0210;
					}
					num = 19;
					continue;
					IL_0210:
					num = 16;
					continue;
					IL_0292:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((204233018));
			goto IL_029e;
		}

		public static void GetCellBuffInRange(this DetailBoard self, List<ECellBuff> ret, Vector2_Int pos, Vector2_Int size)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_02b5;
			IL_02b5:
			num = 6;
			goto IL_000c;
			IL_000c:
			List<ECellBuff> list2 = default;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			List<ECellBuff> list6 = default;
			int num7 = default;
			List<ECellBuff> list4 = default;
			ECellBuff eCellBuff2 = default;
			bool flag = default;
			List<RowData> data = default;
			ECellBuff eCellBuff = default;
			Vector2_Int key = default;
			while (true)
			{
				List<ECellBuff> list;
				int num4;
				List<ECellBuff> list5;
				int num6;
				List<ECellBuff> list3;
				switch (num)
				{
				case 0:
					list2.Add((ECellBuff)num5);
					goto IL_02f3;
				case 2:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_022b;
				case 1:
					num2 += 1;
					goto IL_028f;
				case 5:
					list6.Add((ECellBuff)num7);
					return;
				case 12:
					list4.Clear();
					eCellBuff2 = ((CBoard)(((TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((self.boardID)))).CellBuffType;
					flag = (byte)(0) != 0;
					num2 = pos.x;
					goto IL_028f;
				case 18:
					if (((CellData)(data[num2].elements[num3])).bBuff)
					{
						eCellBuff = eCellBuff2;
					}
					goto IL_029b;
				case 3:
					if (num2 >= pos.x + size.x)
					{
						if (!flag || eCellBuff2 == ECellBuff.Nan)
						{
							return;
						}
						num = 16;
					}
					else
					{
						num = 11;
					}
					continue;
				case 4:
					num = ((num3 < pos.y + size.y) ? 15 : 1);
					continue;
				case 20:
					if (num3 < data[num2].elements.Count)
					{
						num = 19;
						continue;
					}
					goto IL_02f3;
				case 7:
					list = ret;
					num4 = (int)eCellBuff;
					if (TraceRt.On)
					{
						num5 = num4;
						list2 = list;
						num = 21;
						continue;
					}
					goto IL_03dd;
				case 14:
					if (!ret.Contains(eCellBuff))
					{
						num = 7;
						continue;
					}
					goto IL_02f3;
				case 9:
					list5 = list6;
					num6 = num7;
					TraceRt.WS((274637139));
					goto IL_03fd;
				case 8:
					list5 = ret;
					num6 = (int)eCellBuff2;
					if (TraceRt.On)
					{
						num7 = num6;
						list6 = list5;
						num = 9;
						continue;
					}
					goto IL_03fd;
				case 17:
					eCellBuff = self.extraBuildData.CellsData[key].buff;
					flag |= ((CellData)(data[num2].elements[num3])).bBuff;
					goto IL_029b;
				case 16:
					if (!ret.Contains(eCellBuff2))
					{
						num = 8;
						continue;
					}
					return;
				case 15:
					if (num2 < data.Count)
					{
						num = 20;
						continue;
					}
					goto IL_02f3;
				case 6:
					data = self.Data;
					list3 = ret;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 10;
						continue;
					}
					goto IL_03bf;
				case 11:
					num3 = pos.y;
					goto IL_022b;
				case 10:
					list3 = list4;
					TraceRt.WS((ExprUtility.Xor((1641312316), (2105506495))));
					goto IL_03bf;
				case 21:
					list = list2;
					num4 = num5;
					TraceRt.WS((234166427));
					goto IL_03dd;
				case 19:
					{
						key = new Vector2_Int(num2, num3);
						eCellBuff = (ECellBuff)(0);
						num = ((!self.extraBuildData.CellsData.ContainsKey(key)) ? 18 : 17);
						continue;
					}
					IL_03bf:
					list4 = list3;
					num = 12;
					continue;
					IL_022b:
					num = 4;
					continue;
					IL_028f:
					num = 3;
					continue;
					IL_03fd:
					num7 = num6;
					list6 = list5;
					num = 5;
					continue;
					IL_029b:
					if (eCellBuff != ECellBuff.Nan)
					{
						num = 14;
						continue;
					}
					goto IL_02f3;
					IL_03dd:
					num5 = num4;
					list2 = list;
					num = 0;
					continue;
					IL_02f3:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((299486170));
			goto IL_02b5;
		}

		public static bool IsInRange(DetailChess chess, Vector2_Int pos)
		{
						goto __obf_state_19_default;
			__obf_state_19_4:
				if (pos.y >= chess.pos.y)
				{
					goto __obf_state_19_0;
				}
				goto IL_0084;
			__obf_state_19_0:
				return pos.y < chess.pos.y + chess.size.y;
			__obf_state_19_default:
				if (pos.x >= chess.pos.x)
				{
					goto __obf_state_19_1;
				}
				goto IL_0084;
			__obf_state_19_1:
				if (pos.x < ExprUtility.Add((chess.pos.x), (chess.size.x)))
				{
					goto __obf_state_19_4;
				}
				goto IL_0084;
			__obf_state_19_2:
				{
					return (byte)(0) != 0;
				}
			IL_0084:
				goto __obf_state_19_2;


		}

		public static void CalcAllChessLinkDic(this DetailBoard self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_065a;
			IL_065a:
			num = 50;
			goto IL_000c;
			IL_000c:
			List<DetailChess> list11 = default;
			DetailChess detailChess13 = default;
			DetailChess detailChess6 = default;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			List<DetailChess> list16 = default;
			DetailChess detailChess18 = default;
			DetailChess detailChess5 = default;
			DetailChess detailChess10 = default;
			List<DetailChess> list8 = default;
			Vector2_Int vector2_Int3 = default;
			bool flag = default;
			List<DetailChess> list22 = default;
			DetailChess detailChess24 = default;
			List<DetailChess> list12 = default;
			DetailChess detailChess14 = default;
			Dictionary<DetailChess, List<DetailChess>> dictionary11 = default;
			DetailChess detailChess22 = default;
			List<DetailChess> list20 = default;
			Dictionary<DetailChess, List<DetailChess>> dictionary9 = default;
			Dictionary<DetailChess, List<DetailChess>> dictionary2 = default;
			DetailChess detailChess4 = default;
			List<DetailChess> list4 = default;
			int num2 = default;
			List<DetailChess> list10 = default;
			DetailChess detailChess12 = default;
			Dictionary<DetailChess, List<DetailChess>> dictionary7 = default;
			Dictionary<DetailChess, List<DetailChess>> dictionary3 = default;
			Dictionary<DetailChess, List<DetailChess>> dictionary5 = default;
			DetailChess detailChess8 = default;
			List<DetailChess> list6 = default;
			List<DetailChess> list18 = default;
			DetailChess detailChess20 = default;
			int num6 = default;
			List<DetailChess> list2 = default;
			DetailChess detailChess2 = default;
			Vector2_Int vector2_Int2 = default;
			while (true)
			{
				List<DetailChess> list7;
				DetailChess detailChess9;
				List<DetailChess> list21;
				DetailChess detailChess23;
				List<DetailChess> list13;
				DetailChess detailChess15;
				Dictionary<DetailChess, List<DetailChess>> dictionary10;
				DetailChess detailChess21;
				List<DetailChess> list19;
				Dictionary<DetailChess, List<DetailChess>> dictionary8;
				Dictionary<DetailChess, List<DetailChess>> dictionary6;
				DetailChess detailChess11;
				List<DetailChess> list9;
				Dictionary<DetailChess, List<DetailChess>> dictionary4;
				List<DetailChess> list5;
				DetailChess detailChess7;
				List<DetailChess> list15;
				DetailChess detailChess17;
				Dictionary<DetailChess, List<DetailChess>> dictionary12;
				Dictionary<DetailChess, List<DetailChess>> dictionary;
				DetailChess detailChess3;
				List<DetailChess> list3;
				List<DetailChess> list17;
				DetailChess detailChess19;
				List<DetailChess> list14;
				DetailChess detailChess16;
				List<DetailChess> list;
				DetailChess detailChess;
				switch (num)
				{
				case 36:
					list11.Add(detailChess13);
					goto IL_093b;
				case 31:
					detailChess6 = self.ChessData[num5];
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0962;
				case 48:
					num = ((num3 >= detailChess6.pos.x + detailChess6.size.x) ? 46 : 57);
					continue;
				case 3:
					list16.Add(detailChess18);
					list7 = self.ChessAroundDic[detailChess5];
					detailChess9 = detailChess6;
					if (TraceRt.On)
					{
						detailChess10 = detailChess9;
						list8 = list7;
						num = 52;
						continue;
					}
					goto IL_0b00;
				case 28:
					if (DetailBoardSystem.IsInRange((DetailChess)(detailChess5), (vector2_Int3)))
					{
						num = 2;
						continue;
					}
					goto IL_06a7;
				case 26:
					flag = (byte)(1) != 0;
					goto IL_03b3;
				case 10:
					list21 = list22;
					detailChess23 = detailChess24;
					TraceRt.WS((ExprUtility.Multiply((58044443), (-1873527992))));
					goto IL_0ac0;
				case 53:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0962;
				case 20:
					list13 = list12;
					detailChess15 = detailChess14;
					TraceRt.WS((96679056));
					goto IL_0b20;
				case 49:
					dictionary10 = dictionary11;
					detailChess21 = detailChess22;
					list19 = list20;
					TraceRt.WS((527974232));
					goto IL_0a7e;
				case 50:
					dictionary8 = self.ChessLinkDic;
					if (TraceRt.On)
					{
						dictionary9 = dictionary8;
						num = 18;
						continue;
					}
					goto IL_09de;
				case 6:
					dictionary2.Add(detailChess4, list4);
					dictionary6 = self.ChessAroundDic;
					detailChess11 = self.ChessData[num2];
					list9 = new List<DetailChess>();
					if (TraceRt.On)
					{
						list10 = list9;
						detailChess12 = detailChess11;
						dictionary7 = dictionary6;
						num = 1;
						continue;
					}
					goto IL_0a5a;
				case 24:
					flag = (byte)(0) != 0;
					detailChess5 = self.ChessData[num4];
					num3 = detailChess6.pos.x;
					goto IL_0918;
				case 11:
					dictionary3.Clear();
					dictionary4 = self.ChessSlashDic;
					if (TraceRt.On)
					{
						dictionary5 = dictionary4;
						num = 30;
						continue;
					}
					goto IL_0a16;
				case 43:
					list5 = self.ChessSlashDic[detailChess6];
					detailChess7 = detailChess5;
					if (TraceRt.On)
					{
						detailChess8 = detailChess7;
						list6 = list5;
						num = 42;
						continue;
					}
					goto IL_0b60;
				case 37:
					list18.Add(detailChess20);
					list21 = self.ChessLinkDic[detailChess5];
					detailChess23 = detailChess6;
					if (TraceRt.On)
					{
						detailChess24 = detailChess23;
						list22 = list21;
						num = 10;
						continue;
					}
					goto IL_0ac0;
				case 7:
					dictionary11.Add(detailChess22, list20);
					num2 += 1;
					goto IL_0262;
				case 44:
					list22.Add(detailChess24);
					list15 = self.ChessAroundDic[detailChess6];
					detailChess17 = detailChess5;
					if (TraceRt.On)
					{
						detailChess18 = detailChess17;
						list16 = list15;
						num = 23;
						continue;
					}
					goto IL_0ae0;
				case 18:
					dictionary8 = dictionary9;
					TraceRt.WS((8229214));
					goto IL_09de;
				case 46:
					num6 = detailChess6.pos.y;
					goto IL_068f;
				case 40:
					num6 += 1;
					goto IL_068f;
				case 12:
				{
					Vector2_Int vector2_Int4 = new Vector2_Int(detailChess6.pos.x - ExprUtility.Xor((-2097817526), (-2097817525)), num6);
					vector2_Int3 = new Vector2_Int(ExprUtility.Add((detailChess6.pos.x), (detailChess6.size.y)), num6);
					if (DetailBoardSystem.IsInRange((DetailChess)(detailChess5), (vector2_Int4)))
					{
						num = 26;
						continue;
					}
					goto IL_03b3;
				}
				case 55:
					if (num5 >= self.ChessData.Count)
					{
						return;
					}
					num = 31;
					continue;
				case 4:
					dictionary12 = dictionary3;
					TraceRt.WS((0x1F22DEA8 ^ 108536199));
					goto IL_09fa;
				case 45:
					dictionary = dictionary2;
					detailChess3 = detailChess4;
					list3 = list4;
					TraceRt.WS((91816702));
					goto IL_0a36;
				case 17:
					list17 = self.ChessLinkDic[detailChess6];
					detailChess19 = detailChess5;
					if (TraceRt.On)
					{
						detailChess20 = detailChess19;
						list18 = list17;
						num = 27;
						continue;
					}
					goto IL_0aa0;
				case 16:
					dictionary9.Clear();
					dictionary12 = self.ChessAroundDic;
					if (TraceRt.On)
					{
						dictionary3 = dictionary12;
						num = 4;
						continue;
					}
					goto IL_09fa;
				case 47:
					if (((DetailBoard)(self)).IsOnSlash((DetailChess)(detailChess6), (DetailChess)(detailChess5)))
					{
						num = 43;
						continue;
					}
					goto IL_05e1;
				case 21:
					num = ((num2 < self.ChessData.Count) ? 5 : 41);
					continue;
				case 15:
					list6.Add(detailChess8);
					goto IL_05e1;
				case 41:
					num5 = 0;
					goto IL_03f2;
				case 60:
					num5 = ExprUtility.Add((num5), (1));
					goto IL_03f2;
				case 32:
					num3 += 1;
					goto IL_0918;
				case 2:
					flag = (byte)(1) != 0;
					goto IL_06a7;
				case 51:
					if (DetailBoardSystem.IsOnCorner((DetailChess)(detailChess6), (DetailChess)(detailChess5)))
					{
						num = 8;
						continue;
					}
					goto IL_08d6;
				case 22:
					if (num6 < ExprUtility.Add((detailChess6.pos.y), (detailChess6.size.y)))
					{
						num = 12;
					}
					else
					{
						num = (flag ? 17 : 51);
					}
					continue;
				case 58:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_02e2;
				case 39:
					list2.Add(detailChess2);
					goto IL_08a9;
				case 1:
					dictionary6 = dictionary7;
					detailChess11 = detailChess12;
					list9 = list10;
					TraceRt.WS((ExprUtility.Multiply((1446178509), (268660095))));
					goto IL_0a5a;
				case 0:
					dictionary7.Add(detailChess12, list10);
					dictionary10 = self.ChessSlashDic;
					detailChess21 = self.ChessData[num2];
					list19 = new List<DetailChess>();
					if (TraceRt.On)
					{
						list20 = list19;
						detailChess22 = detailChess21;
						dictionary11 = dictionary10;
						num = 49;
						continue;
					}
					goto IL_0a7e;
				case 38:
					list8.Add(detailChess10);
					goto IL_08a9;
				case 27:
					list17 = list18;
					detailChess19 = detailChess20;
					TraceRt.WS((284930008));
					goto IL_0aa0;
				case 23:
					list15 = list16;
					detailChess17 = detailChess18;
					TraceRt.WS((119564829));
					goto IL_0ae0;
				case 30:
					dictionary4 = dictionary5;
					TraceRt.WS((42238104));
					goto IL_0a16;
				case 59:
					list14 = self.ChessSlashDic[detailChess5];
					detailChess16 = detailChess6;
					if (TraceRt.On)
					{
						detailChess13 = detailChess16;
						list11 = list14;
						num = 35;
						continue;
					}
					goto IL_0b80;
				case 35:
					list14 = list11;
					detailChess16 = detailChess13;
					TraceRt.WS((ExprUtility.Multiply((-1687309059), (549301823))));
					goto IL_0b80;
				case 8:
					list13 = self.ChessAroundDic[detailChess6];
					detailChess15 = detailChess5;
					if (TraceRt.On)
					{
						detailChess14 = detailChess15;
						list12 = list13;
						num = 20;
						continue;
					}
					goto IL_0b20;
				case 54:
					if (DetailBoardSystem.IsInRange((DetailChess)(detailChess5), (vector2_Int2)))
					{
						num = 25;
						continue;
					}
					goto IL_081b;
				case 19:
					list12.Add(detailChess14);
					goto IL_08d6;
				case 29:
					list = self.ChessAroundDic[detailChess5];
					detailChess = detailChess6;
					if (TraceRt.On)
					{
						detailChess2 = detailChess;
						list2 = list;
						num = 13;
						continue;
					}
					goto IL_0b40;
				case 14:
					num = ((num4 < num5) ? 24 : 60);
					continue;
				case 52:
					list7 = list8;
					detailChess9 = detailChess10;
					TraceRt.WS((473913282));
					goto IL_0b00;
				case 57:
				{
					Vector2_Int vector2_Int = new Vector2_Int(num3, ExprUtility.Subtract((detailChess6.pos.y), (1)));
					vector2_Int2 = new Vector2_Int(num3, ExprUtility.Add((detailChess6.pos.y), (detailChess6.size.y)));
					if (DetailBoardSystem.IsInRange((DetailChess)(detailChess5), (vector2_Int)))
					{
						num = 58;
						continue;
					}
					goto IL_02e2;
				}
				case 34:
					dictionary5.Clear();
					num2 = 0;
					goto IL_0262;
				case 33:
					if (((DetailBoard)(self)).IsOnSlash((DetailChess)(detailChess5), (DetailChess)(detailChess6)))
					{
						num = 59;
						continue;
					}
					goto IL_093b;
				case 42:
					list5 = list6;
					detailChess7 = detailChess8;
					TraceRt.WS((ExprUtility.Xor((1369986995), (1186506947))));
					goto IL_0b60;
				case 56:
					if (DetailBoardSystem.IsOnCorner((DetailChess)(detailChess5), (DetailChess)(detailChess6)))
					{
						num = 29;
						continue;
					}
					goto IL_08a9;
				case 25:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_081b;
				case 5:
					dictionary = self.ChessLinkDic;
					detailChess3 = self.ChessData[num2];
					list3 = new List<DetailChess>();
					if (TraceRt.On)
					{
						list4 = list3;
						detailChess4 = detailChess3;
						dictionary2 = dictionary;
						num = 45;
						continue;
					}
					goto IL_0a36;
				case 13:
					{
						list = list2;
						detailChess = detailChess2;
						TraceRt.WS((126851473));
						goto IL_0b40;
					}
					IL_0a16:
					dictionary5 = dictionary4;
					num = 34;
					continue;
					IL_0918:
					num = 48;
					continue;
					IL_0b40:
					detailChess2 = detailChess;
					list2 = list;
					num = 39;
					continue;
					IL_0a5a:
					list10 = list9;
					detailChess12 = detailChess11;
					dictionary7 = dictionary6;
					num = 0;
					continue;
					IL_081b:
					num = 32;
					continue;
					IL_093b:
					num = 53;
					continue;
					IL_0b80:
					detailChess13 = detailChess16;
					list11 = list14;
					num = 36;
					continue;
					IL_09de:
					dictionary9 = dictionary8;
					num = 16;
					continue;
					IL_08a9:
					num = 47;
					continue;
					IL_02e2:
					num = 54;
					continue;
					IL_0b20:
					detailChess14 = detailChess15;
					list12 = list13;
					num = 19;
					continue;
					IL_0a7e:
					list20 = list19;
					detailChess22 = detailChess21;
					dictionary11 = dictionary10;
					num = 7;
					continue;
					IL_08d6:
					num = 56;
					continue;
					IL_03f2:
					num = 55;
					continue;
					IL_0ac0:
					detailChess24 = detailChess23;
					list22 = list21;
					num = 44;
					continue;
					IL_05e1:
					num = 33;
					continue;
					IL_03b3:
					num = 28;
					continue;
					IL_0aa0:
					detailChess20 = detailChess19;
					list18 = list17;
					num = 37;
					continue;
					IL_0a36:
					list4 = list3;
					detailChess4 = detailChess3;
					dictionary2 = dictionary;
					num = 6;
					continue;
					IL_09fa:
					dictionary3 = dictionary12;
					num = 11;
					continue;
					IL_06a7:
					num = 40;
					continue;
					IL_068f:
					num = 22;
					continue;
					IL_0ae0:
					detailChess18 = detailChess17;
					list16 = list15;
					num = 3;
					continue;
					IL_0262:
					num = 21;
					continue;
					IL_0962:
					num = 14;
					continue;
					IL_0b00:
					detailChess10 = detailChess9;
					list8 = list7;
					num = 38;
					continue;
					IL_0b60:
					detailChess8 = detailChess7;
					list6 = list5;
					num = 15;
					continue;
				}
				break;
			}
			TraceRt.E0((202449927));
			goto IL_065a;
		}

		public static bool IsOnCorner(DetailChess chessA, DetailChess chessB)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0192;
			IL_0192:
			num = 3;
			goto IL_000b;
			IL_000b:
			Vector2_Int[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					Vector2_Int[] array2 = new Vector2_Int[4];
					array2[0] = new Vector2_Int(chessA.pos.x - (1), chessA.pos.y - ExprUtility.Xor((-2097817526), (-2097817525)));
					array2[1] = new Vector2_Int(chessA.pos.x - (1), ExprUtility.Add((chessA.pos.y), (chessA.size.y)));
					array2[2] = new Vector2_Int(chessA.pos.x + chessA.size.x, chessA.pos.y - (1));
					array2[3] = new Vector2_Int(chessA.pos.x + chessA.size.x, ExprUtility.Add((chessA.pos.y), (chessA.size.y)));
					array = array2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_019d;
				}
				case 0:
					return (byte)(1) != 0;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_019d;
				case 6:
					num = ((num2 < array.Length) ? 4 : 5);
					continue;
				case 4:
				{
					Vector2_Int vector2_Int = array[num2];
					num = (DetailBoardSystem.IsInRange((DetailChess)(chessB), (vector2_Int)) ? 0 : 2);
					continue;
				}
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_019d:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((12760291));
			goto IL_0192;
		}

		public static bool IsOnSlash(this DetailBoard self, DetailChess chessA, DetailChess chessB)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0136;
			IL_0136:
			num = 0;
			goto IL_000c;
			IL_000c:
			Vector2_Int vector2_Int = default;
			Vector2_Int[] array4 = default;
			int num2 = default;
			Vector2_Int[] array = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					vector2_Int.x = ExprUtility.Add((vector2_Int.x), (array4[num2].x));
					vector2_Int.y += array4[num2].y;
					goto IL_03a2;
				case 10:
					if (vector2_Int.y >= self.size.y)
					{
						goto IL_0166;
					}
					num = 8;
					continue;
				case 8:
					num = (DetailBoardSystem.IsInRange((DetailChess)(chessB), (vector2_Int)) ? 5 : 7);
					continue;
				case 5:
					return (byte)(1) != 0;
				case 4:
					num = ((num2 >= 4) ? 1 : 3);
					continue;
				case 11:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0404;
				case 2:
					if (vector2_Int.x >= 0)
					{
						num = 9;
						continue;
					}
					goto IL_0166;
				case 0:
				{
					Vector2_Int[] array2 = new Vector2_Int[4];
					array2[0] = new Vector2_Int(ExprUtility.Subtract((chessA.pos.x), (1)), chessA.pos.y - ExprUtility.Xor((-2097817526), (-2097817525)));
					array2[ExprUtility.Xor((-2097817526), (-2097817525))] = new Vector2_Int(ExprUtility.Subtract((chessA.pos.x), (1)), ExprUtility.Add((chessA.pos.y), (chessA.size.y)));
					array2[2] = new Vector2_Int(chessA.pos.x + chessA.size.x, chessA.pos.y - (1));
					array2[3] = new Vector2_Int(chessA.pos.x + chessA.size.x, ExprUtility.Add((chessA.pos.y), (chessA.size.y)));
					array = array2;
					Vector2_Int[] array3 = new Vector2_Int[4];
					array3[0] = new Vector2_Int(-1, -1);
					array3[1] = new Vector2_Int(-1, ExprUtility.Xor((-2097817526), (-2097817525)));
					array3[2] = new Vector2_Int(1, -1);
					array3[3] = new Vector2_Int(ExprUtility.Xor((-2097817526), (-2097817525)), 1);
					array4 = array3;
					num2 = 0;
					goto IL_0404;
				}
				case 6:
					if (vector2_Int.x < self.size.x)
					{
						num = 10;
						continue;
					}
					goto IL_0166;
				case 9:
					if (vector2_Int.y >= 0)
					{
						num = 6;
						continue;
					}
					goto IL_0166;
				case 3:
					vector2_Int = array[num2];
					goto IL_03a2;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_03a2:
					num = 2;
					continue;
					IL_0404:
					num = 4;
					continue;
					IL_0166:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-477051311), (1766744135))));
			goto IL_0136;
		}

		public static void GetChessInRange(this DetailBoard self, DetailChess chess, EChessCheckRange range, List<DetailChess> chessList)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_00f6;
			IL_00f6:
			num = 4;
			goto IL_000c;
			IL_000c:
			DetailChess detailChess4 = default;
			List<DetailChess> list6 = default;
			List<DetailChess> list4 = default;
			int x2 = default;
			DetailChess current2 = default;
			List<DetailChess> list8 = default;
			DetailChess detailChess6 = default;
			List<DetailChess> list19 = default;
			List<DetailChess> list21 = default;
			List<DetailChess> list14 = default;
			List<DetailChess> list13 = default;
			List<DetailChess> list18 = default;
			List<DetailChess> list17 = default;
			List<DetailChess> list9 = default;
			DetailChess detailChess7 = default;
			DetailChess current3 = default;
			int y2 = default;
			DetailChess current = default;
			DetailChess detailChess = default;
			List<DetailChess> list = default;
			while (true)
			{
				List<DetailChess> list5;
				DetailChess detailChess3;
				List<DetailChess> list3;
				switch (num)
				{
				case 1:
					list5 = chessList;
					detailChess3 = chess;
					if (TraceRt.On)
					{
						detailChess4 = detailChess3;
						list6 = list5;
						num = 6;
						continue;
					}
					goto IL_0139;
				case 3:
					list6.Add(detailChess4);
					return;
				case 6:
					list5 = list6;
					detailChess3 = detailChess4;
					TraceRt.WS((425077063));
					goto IL_0139;
				case 0:
					list4.Clear();
					switch (range)
					{
					case EChessCheckRange.Column:
						num = 5;
						continue;
					case EChessCheckRange.Self:
						num = 1;
						continue;
					default:
						return;
					case EChessCheckRange.Row:
						switch (0)
						{
						default:
						{
							int x = chess.pos.x;
							int num3 = chess.pos.x + chess.size.x - (1);
							List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
							try
							{
								while (true)
								{
									num = 2;
									while (true)
									{
										List<DetailChess> list7;
										DetailChess detailChess5;
										switch (num)
										{
										case 4:
											if (num3 >= x2)
											{
												num = 3;
												continue;
											}
											break;
										default:
											current2 = enumerator.Current;
											x2 = current2.pos.x;
											if (ExprUtility.Add((current2.pos.x), (current2.size.x)) - (1) >= x)
											{
												num = 4;
												continue;
											}
											break;
										case 2:
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 0;
											continue;
										case 1:
											list8.Add(detailChess6);
											break;
										case 3:
											list7 = chessList;
											detailChess5 = current2;
											if (TraceRt.On)
											{
												detailChess6 = detailChess5;
												list8 = list7;
												num = 5;
												continue;
											}
											goto IL_0408;
										case 5:
											{
												list7 = list8;
												detailChess5 = detailChess6;
												TraceRt.WS((216574177));
												goto IL_0408;
											}
											IL_0408:
											detailChess6 = detailChess5;
											list8 = list7;
											num = 1;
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
					case EChessCheckRange.AllBoard:
						num = 2;
						break;
					case EChessCheckRange.Around:
						num = 7;
						break;
					case EChessCheckRange.OnBuffCell:
						num = 1;
						break;
					case EChessCheckRange.All:
						num = 5;
						break;
					case EChessCheckRange.Link:
						num = 3;
						break;
					case EChessCheckRange.Slash:
						num = 0;
						break;
					}
					while (true)
					{
						List<DetailChess> list22;
						List<DetailChess> list20;
						List<DetailChess> list11;
						List<DetailChess> list12;
						List<DetailChess> list15;
						List<DetailChess> list16;
						switch (num)
						{
						case 7:
							((DetailBoard)(self)).GetAllAroundChess((DetailChess)(chess), (List<DetailChess>)(chessList));
							return;
						case 2:
							list22 = chessList;
							list20 = self.ChessData;
							if (TraceRt.On)
							{
								list19 = list20;
								list21 = list22;
								num = 8;
								break;
							}
							goto IL_05b4;
						case 8:
							list22 = list21;
							list20 = list19;
							TraceRt.WS((150816539));
							goto IL_05b4;
						case 6:
							list21.AddRange(list19);
							return;
						default:
							((DetailBoard)(self)).GetAllLinkedChess((DetailChess)(chess), (List<DetailChess>)(chessList));
							return;
						case 10:
							list11 = list14;
							list12 = list13;
							TraceRt.WS((ExprUtility.Xor((-1409294070), (-1326048821))));
							goto IL_05d4;
						case 4:
							list18.AddRange(list17);
							return;
						case 11:
							list15 = list18;
							list16 = list17;
							TraceRt.WS((274034854));
							goto IL_05f4;
						case 0:
							((DetailBoard)(self)).GetAllSlashChess((DetailChess)(chess), (List<DetailChess>)(chessList));
							return;
						case 9:
							list14.AddRange(list13);
							list15 = chessList;
							list16 = self.BacukUpCharacter;
							if (TraceRt.On)
							{
								list17 = list16;
								list18 = list15;
								num = 11;
								break;
							}
							goto IL_05f4;
						case 5:
							list11 = chessList;
							list12 = self.ChessData;
							if (TraceRt.On)
							{
								list13 = list12;
								list14 = list11;
								num = 10;
								break;
							}
							goto IL_05d4;
						case 1:
							{
								List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
								try
								{
									while (true)
									{
										num = 0;
										while (true)
										{
											List<DetailChess> list10;
											DetailChess detailChess8;
											switch (num)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													return;
												}
												num = 4;
												continue;
											case 2:
												list10 = list9;
												detailChess8 = detailChess7;
												TraceRt.WS((ExprUtility.Multiply((-1082611461), (95849571))));
												goto IL_06c9;
											case 3:
												list10 = chessList;
												detailChess8 = current3;
												if (TraceRt.On)
												{
													detailChess7 = detailChess8;
													list9 = list10;
													num = 2;
													continue;
												}
												goto IL_06c9;
											case 1:
												list9.Add(detailChess7);
												break;
											default:
												{
													current3 = enumerator.Current;
													if (((DetailChess)(current3)).IsOnBuffCell())
													{
														num = 3;
														continue;
													}
													break;
												}
												IL_06c9:
												detailChess7 = detailChess8;
												list9 = list10;
												num = 1;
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
							IL_05b4:
							list19 = list20;
							list21 = list22;
							num = 6;
							break;
							IL_05f4:
							list17 = list16;
							list18 = list15;
							num = 4;
							break;
							IL_05d4:
							list13 = list12;
							list14 = list11;
							num = 9;
							break;
						}
					}
				case 7:
					list3 = list4;
					TraceRt.WS((444792989));
					goto IL_011b;
				case 4:
					list3 = chessList;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 7;
						continue;
					}
					goto IL_011b;
				case 5:
					{
						int y = chess.pos.y;
						int num2 = ExprUtility.Subtract((chess.pos.y + chess.size.y), (1));
						List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									List<DetailChess> list2;
									DetailChess detailChess2;
									switch (num)
									{
									case 0:
										if (num2 >= y2)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										list2 = chessList;
										detailChess2 = current;
										if (TraceRt.On)
										{
											detailChess = detailChess2;
											list = list2;
											num = 4;
											continue;
										}
										goto IL_0280;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return;
									case 4:
										list2 = list;
										detailChess2 = detailChess;
										TraceRt.WS((340291159));
										goto IL_0280;
									case 5:
										list.Add(detailChess);
										break;
									default:
										{
											current = enumerator.Current;
											y2 = current.pos.y;
											if (current.pos.y + current.size.y - (1) >= y)
											{
												num = 0;
												continue;
											}
											break;
										}
										IL_0280:
										detailChess = detailChess2;
										list = list2;
										num = 5;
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
					IL_011b:
					list4 = list3;
					num = 0;
					continue;
					IL_0139:
					detailChess4 = detailChess3;
					list6 = list5;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((391135670));
			goto IL_00f6;
		}

		public static void GetAllLinkedChess(this DetailBoard self, DetailChess chess, List<DetailChess> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00c4;
			IL_00c4:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<DetailChess> list4 = default;
			List<DetailChess> list2 = default;
			List<DetailChess> list6 = default;
			while (true)
			{
				List<DetailChess> list;
				List<DetailChess> list3;
				List<DetailChess> list5;
				switch (num)
				{
				case 2:
					list = ret;
					list3 = self.ChessLinkDic[chess];
					if (TraceRt.On)
					{
						list4 = list3;
						list2 = list;
						num = 6;
						continue;
					}
					goto IL_0118;
				case 4:
					list6.Clear();
					if (self.ChessLinkDic.ContainsKey(chess))
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					list2.AddRange(list4);
					return;
				case 0:
					list5 = ret;
					if (TraceRt.On)
					{
						list6 = list5;
						num = 1;
						continue;
					}
					goto IL_00ff;
				case 1:
					list5 = list6;
					TraceRt.WS((595226004 ^ 0x25D0B48F));
					goto IL_00ff;
				case 6:
					{
						list = list2;
						list3 = list4;
						TraceRt.WS((408498087));
						goto IL_0118;
					}
					IL_00ff:
					list6 = list5;
					num = 4;
					continue;
					IL_0118:
					list4 = list3;
					list2 = list;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((640214974), (-594957705))));
			goto IL_00c4;
		}

		public static void GetAllSlashChess(this DetailBoard self, DetailChess chess, List<DetailChess> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_009d;
			IL_009d:
			num = 0;
			goto IL_000b;
			IL_000b:
			List<DetailChess> list4 = default;
			List<DetailChess> list3 = default;
			List<DetailChess> list5 = default;
			while (true)
			{
				List<DetailChess> list;
				List<DetailChess> list2;
				List<DetailChess> list6;
				switch (num)
				{
				case 4:
					list = list4;
					list2 = list3;
					TraceRt.WS((144397977));
					goto IL_00fa;
				case 0:
					list6 = ret;
					if (TraceRt.On)
					{
						list5 = list6;
						num = 6;
						continue;
					}
					goto IL_00e1;
				case 6:
					list6 = list5;
					TraceRt.WS((161994467));
					goto IL_00e1;
				case 3:
					list4.AddRange(list3);
					return;
				case 5:
					list5.Clear();
					if (self.ChessSlashDic.ContainsKey(chess))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					{
						list = ret;
						list2 = self.ChessSlashDic[chess];
						if (TraceRt.On)
						{
							list3 = list2;
							list4 = list;
							num = 4;
							continue;
						}
						goto IL_00fa;
					}
					IL_00e1:
					list5 = list6;
					num = 5;
					continue;
					IL_00fa:
					list3 = list2;
					list4 = list;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((128613919));
			goto IL_009d;
		}

		public static void GetAllAroundChess(this DetailBoard self, DetailChess chess, List<DetailChess> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0067;
			IL_0067:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<DetailChess> list6 = default;
			List<DetailChess> list2 = default;
			List<DetailChess> list4 = default;
			while (true)
			{
				List<DetailChess> list5;
				List<DetailChess> list;
				List<DetailChess> list3;
				switch (num)
				{
				case 0:
					list5 = ret;
					if (TraceRt.On)
					{
						list6 = list5;
						num = 1;
						continue;
					}
					goto IL_00e7;
				case 5:
					list6.Clear();
					if (self.ChessAroundDic.ContainsKey(chess))
					{
						num = 2;
						continue;
					}
					return;
				case 6:
					list2.AddRange(list4);
					return;
				case 2:
					list = ret;
					list3 = self.ChessAroundDic[chess];
					if (TraceRt.On)
					{
						list4 = list3;
						list2 = list;
						num = 4;
						continue;
					}
					goto IL_0100;
				case 1:
					list5 = list6;
					TraceRt.WS((134803351));
					goto IL_00e7;
				case 4:
					{
						list = list2;
						list3 = list4;
						TraceRt.WS((120086155));
						goto IL_0100;
					}
					IL_0100:
					list4 = list3;
					list2 = list;
					num = 6;
					continue;
					IL_00e7:
					list6 = list5;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((512888113));
			goto IL_0067;
		}

		public static void CollectFeature(this DetailBoard self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<int>.Enumerator enumerator = ((CBoard)(((TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((self.boardID)))).BoardFeatures.GetEnumerator();
				try
				{
					FeatureBuildConf featureBuildConf8 = default;
					int num11 = default;
					FeatureBuildConf featureBuildConf4 = default;
					int num5 = default;
					List<int> list2 = default;
					int num9 = default;
					int current = default;
					FeatureBuildConf featureBuildConf2 = default;
					int num3 = default;
					Dictionary<int, FeatureBuildConf> dictionary2 = default;
					int num6 = default;
					FeatureBuildConf featureBuildConf5 = default;
					while (true)
					{
						IL_02c0:
						num = 11;
						while (true)
						{
							FeatureBuildConf featureBuildConf3;
							int num4;
							Dictionary<int, FeatureBuildConf> dictionary;
							int num2;
							FeatureBuildConf featureBuildConf;
							FeatureBuildConf featureBuildConf6;
							int num7;
							FeatureBuildConf featureBuildConf7;
							int num10;
							List<int> list;
							int num8;
							switch (num)
							{
							case 9:
								featureBuildConf8.bSelected = (byte)num11 != 0;
								break;
							case 3:
								featureBuildConf3 = featureBuildConf4;
								num4 = TraceRt.WI((num5), (217611645));
								goto IL_031c;
							case 2:
								list2.Add(num9);
								dictionary = self.curData.Features;
								num2 = current;
								featureBuildConf = new FeatureBuildConf();
								if (TraceRt.On)
								{
									featureBuildConf2 = featureBuildConf;
									num3 = num2;
									dictionary2 = dictionary;
									num = 1;
									continue;
								}
								goto IL_02fc;
							case 0:
								if (!self.curData.Features.ContainsKey(current))
								{
									num = 12;
									continue;
								}
								break;
							case 7:
								featureBuildConf4.id = num5;
								featureBuildConf6 = self.curData.Features[current];
								num7 = 0;
								if (TraceRt.On)
								{
									num6 = num7;
									featureBuildConf5 = featureBuildConf6;
									num = 6;
									continue;
								}
								goto IL_033a;
							case 6:
								featureBuildConf6 = featureBuildConf5;
								num7 = TraceRt.WI((num6), (464045633));
								goto IL_033a;
							case 5:
								featureBuildConf7 = featureBuildConf8;
								num10 = TraceRt.WI((num11), (384808008));
								goto IL_0358;
							case 11:
								if (enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								goto end_IL_0088;
							default:
								current = enumerator.Current;
								if (((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((current)) != null && current != 0)
								{
									num = 0;
									continue;
								}
								break;
							case 13:
								list = list2;
								num8 = num9;
								TraceRt.WS((175264607));
								goto IL_02dc;
							case 8:
								featureBuildConf5.bVaild = (byte)num6 != 0;
								featureBuildConf7 = self.curData.Features[current];
								num10 = 0;
								if (TraceRt.On)
								{
									num11 = num10;
									featureBuildConf8 = featureBuildConf7;
									num = 5;
									continue;
								}
								goto IL_0358;
							case 12:
								list = self.curData.FeatureList;
								num8 = current;
								if (TraceRt.On)
								{
									num9 = num8;
									list2 = list;
									num = 13;
									continue;
								}
								goto IL_02dc;
							case 10:
								dictionary2[num3] = featureBuildConf2;
								featureBuildConf3 = self.curData.Features[current];
								num4 = current;
								if (TraceRt.On)
								{
									num5 = num4;
									featureBuildConf4 = featureBuildConf3;
									num = 3;
									continue;
								}
								goto IL_031c;
							case 1:
								{
									dictionary = dictionary2;
									num2 = num3;
									featureBuildConf = featureBuildConf2;
									TraceRt.WS((ExprUtility.Add((-1839783457), (2034912733))));
									goto IL_02fc;
								}
								IL_033a:
								num6 = num7;
								featureBuildConf5 = featureBuildConf6;
								num = 8;
								continue;
								IL_031c:
								num5 = num4;
								featureBuildConf4 = featureBuildConf3;
								num = 7;
								continue;
								IL_02dc:
								num9 = num8;
								list2 = list;
								num = 2;
								continue;
								IL_02fc:
								featureBuildConf2 = featureBuildConf;
								num3 = num2;
								dictionary2 = dictionary;
								num = 10;
								continue;
								IL_0358:
								num11 = num10;
								featureBuildConf8 = featureBuildConf7;
								num = 9;
								continue;
							}
							goto IL_02c0;
							continue;
							end_IL_0088:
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
					enumerator = self.extraBuildData.ExtraFeatures.GetEnumerator();
					try
					{
						FeatureBuildConf featureBuildConf11 = default;
						int num16 = default;
						FeatureBuildConf featureBuildConf12 = default;
						int num17 = default;
						FeatureBuildConf featureBuildConf15 = default;
						int num20 = default;
						int current2 = default;
						List<int> list4 = default;
						int num13 = default;
						FeatureBuildConf featureBuildConf9 = default;
						int num14 = default;
						Dictionary<int, FeatureBuildConf> dictionary3 = default;
						while (true)
						{
							num = 5;
							while (true)
							{
								FeatureBuildConf featureBuildConf10;
								int num15;
								FeatureBuildConf featureBuildConf13;
								int num18;
								Dictionary<int, FeatureBuildConf> dictionary4;
								int num19;
								FeatureBuildConf featureBuildConf14;
								FeatureBuildConf featureBuildConf16;
								int num21;
								List<int> list3;
								int num12;
								switch (num)
								{
								case 6:
									featureBuildConf10 = featureBuildConf11;
									num15 = TraceRt.WI((num16), (316943476));
									goto IL_063a;
								case 1:
									featureBuildConf12.bSelected = (byte)num17 != 0;
									break;
								case 5:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 12;
									continue;
								case 4:
									featureBuildConf15.bVaild = (byte)num20 != 0;
									featureBuildConf13 = self.curData.Features[current2];
									num18 = 0;
									if (TraceRt.On)
									{
										num17 = num18;
										featureBuildConf12 = featureBuildConf13;
										num = 9;
										continue;
									}
									goto IL_0676;
								default:
									current2 = enumerator.Current;
									if (((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((current2)) != null && current2 != 0)
									{
										num = 8;
										continue;
									}
									break;
								case 8:
									if (!self.curData.Features.ContainsKey(current2))
									{
										num = 2;
										continue;
									}
									break;
								case 13:
									list4.Add(num13);
									dictionary4 = self.curData.Features;
									num19 = current2;
									featureBuildConf14 = new FeatureBuildConf();
									if (TraceRt.On)
									{
										featureBuildConf9 = featureBuildConf14;
										num14 = num19;
										dictionary3 = dictionary4;
										num = 3;
										continue;
									}
									goto IL_061a;
								case 7:
									featureBuildConf16 = featureBuildConf15;
									num21 = TraceRt.WI((num20), (167818342));
									goto IL_0658;
								case 11:
									featureBuildConf11.id = num16;
									featureBuildConf16 = self.curData.Features[current2];
									num21 = 0;
									if (TraceRt.On)
									{
										num20 = num21;
										featureBuildConf15 = featureBuildConf16;
										num = 7;
										continue;
									}
									goto IL_0658;
								case 2:
									list3 = self.curData.FeatureList;
									num12 = current2;
									if (TraceRt.On)
									{
										num13 = num12;
										list4 = list3;
										num = 10;
										continue;
									}
									goto IL_05fa;
								case 3:
									dictionary4 = dictionary3;
									num19 = num14;
									featureBuildConf14 = featureBuildConf9;
									TraceRt.WS((158331603));
									goto IL_061a;
								case 9:
									featureBuildConf13 = featureBuildConf12;
									num18 = TraceRt.WI((num17), (520942124));
									goto IL_0676;
								case 0:
									dictionary3[num14] = featureBuildConf9;
									featureBuildConf10 = self.curData.Features[current2];
									num15 = current2;
									if (TraceRt.On)
									{
										num16 = num15;
										featureBuildConf11 = featureBuildConf10;
										num = 6;
										continue;
									}
									goto IL_063a;
								case 10:
									{
										list3 = list4;
										num12 = num13;
										TraceRt.WS((67891157));
										goto IL_05fa;
									}
									IL_05fa:
									num13 = num12;
									list4 = list3;
									num = 13;
									continue;
									IL_0658:
									num20 = num21;
									featureBuildConf15 = featureBuildConf16;
									num = 4;
									continue;
									IL_0676:
									num17 = num18;
									featureBuildConf12 = featureBuildConf13;
									num = 1;
									continue;
									IL_061a:
									featureBuildConf9 = featureBuildConf14;
									num14 = num19;
									dictionary3 = dictionary4;
									num = 0;
									continue;
									IL_063a:
									num16 = num15;
									featureBuildConf11 = featureBuildConf10;
									num = 11;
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
			}
			TraceRt.E0((0x29ADDDBC ^ 985728191));
			goto IL_0038;
		}

		public static List<DetailChess> GetAllChess(this DetailBoard self)
		{
			return self.ChessData;
		}

		private static bool IsBoardFeatureMercenary(this DetailBoard self, DetailChess chess, CFeature featureConf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0090;
			IL_0090:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((DetailChess)(chess)).type != (ECellType)6) ? 1 : 3);
					continue;
				case 3:
					return ((CBoard)(((TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).Get((self.boardID)))).BoardFeatures.Contains(((CFeature)(featureConf)).Id);
				case 1:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((0x5654442D ^ 1608502359));
			goto IL_0090;
		}

		public static void AddFeaturePSkill(this DetailBoard self, CFeature featureConf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0093;
			IL_0093:
			num = 3;
			goto IL_0009;
			IL_0009:
			DetailChess current4 = default;
			DetailChess current3 = default;
			DetailChess current2 = default;
			DetailChess current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					switch (((CFeature)(featureConf)).PSkillTarget)
					{
					case EPSkillTarget.Team:
						num = 0;
						break;
					default:
						return;
					case EPSkillTarget.CharacterIndex:
						num = 1;
						break;
					case EPSkillTarget.CharacterVType:
						switch (0)
						{
						default:
						{
							List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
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
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 0;
											continue;
										case 2:
											((DetailChess)(current4)).AddSkill((((CFeature)(featureConf)).PSkillID), (1), (IBlackboard)(null), (EAgainstTag)((int)((CFeature)(featureConf)).AgainstTag), (EPSkillSourceType)(ExprUtility.Add((2018297415), (-2018297411))), (((CFeature)(featureConf)).Id));
											break;
										case 3:
											if (((CFeature)(featureConf)).PSkillTargetValue.Contains(current4.curCharacterData.Info.VTypeID))
											{
												num = 2;
												continue;
											}
											break;
										default:
											current4 = enumerator.Current;
											if (((DetailChess)(current4)).type == (ECellType)(1))
											{
												num = 3;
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
					case EPSkillTarget.CharacterIpID:
						switch (0)
						{
						default:
						{
							List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 2;
											continue;
										default:
											current3 = enumerator.Current;
											if (((DetailChess)(current3)).type == (ECellType)(1))
											{
												num = 1;
												continue;
											}
											break;
										case 1:
											if (((CFeature)(featureConf)).PSkillTargetValue.Contains((int)current3.curCharacterData.Info.ipid))
											{
												num = 3;
												continue;
											}
											break;
										case 3:
											((DetailChess)(current3)).AddSkill((((CFeature)(featureConf)).PSkillID), (1), (IBlackboard)(null), (EAgainstTag)((int)((CFeature)(featureConf)).AgainstTag), (EPSkillSourceType)(4), (((CFeature)(featureConf)).Id));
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
					case EPSkillTarget.CharacterCT:
						switch (0)
						{
						default:
						{
							List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!DetailBoardSystem.IsBoardFeatureMercenary((DetailBoard)(self), (DetailChess)(current2), (CFeature)(featureConf)))
											{
												break;
											}
											goto IL_0591;
										case 4:
											if (TaskExtension.EvaulteConditionTaskList((IUniAgent)(current2), (List<CConditionTask>)(((CFeature)(featureConf)).PSkillTargetCT)))
											{
												num = 3;
												continue;
											}
											break;
										case 1:
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 2;
											continue;
										case 3:
											((DetailChess)(current2)).AddSkill((((CFeature)(featureConf)).PSkillID), (1), (IBlackboard)(null), (EAgainstTag)((int)((CFeature)(featureConf)).AgainstTag), (EPSkillSourceType)(ExprUtility.Add((2018297415), (-2018297411))), (((CFeature)(featureConf)).Id));
											break;
										default:
											{
												current2 = enumerator.Current;
												if (((DetailChess)(current2)).type != (ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
												{
													num = 0;
													continue;
												}
												goto IL_0591;
											}
											IL_0591:
											num = 4;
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
					}
					continue;
				case 3:
					if (((CFeature)(featureConf)).PSkillID != 0)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					((DetailBoard)(self)).AddSkill((((CFeature)(featureConf)).PSkillID), (ExprUtility.Xor((-2097817526), (-2097817525))), (IBlackboard)(null), (EAgainstTag)((int)((CFeature)(featureConf)).AgainstTag), (EPSkillSourceType)(ExprUtility.Add((2018297415), (-2018297411))), (((CFeature)(featureConf)).Id));
					return;
				case 1:
				{
					List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!DetailBoardSystem.IsBoardFeatureMercenary((DetailBoard)(self), (DetailChess)(current), (CFeature)(featureConf)))
									{
										break;
									}
									goto IL_0169;
								case 2:
									((DetailChess)(current)).AddSkill((((CFeature)(featureConf)).PSkillID), (1), (IBlackboard)(null), (EAgainstTag)((int)((CFeature)(featureConf)).AgainstTag), (EPSkillSourceType)(ExprUtility.Add((2018297415), (-2018297411))), (((CFeature)(featureConf)).Id));
									break;
								case 0:
									if (((CFeature)(featureConf)).PSkillTargetValue.Contains(current.curCharacterData.TeamCode))
									{
										num = 2;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (((DetailChess)(current)).type != (ECellType)(1))
									{
										num = 3;
										continue;
									}
									goto IL_0169;
								case 1:
									{
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										return;
									}
									IL_0169:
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
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-673342863), (284510942))));
			goto IL_0093;
		}

		public static void AddFeatureNumeric(this DetailBoard self, CFeature featureConf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 3;
			goto IL_0009;
			IL_0009:
			DetailChess current5 = default;
			DetailChess current4 = default;
			DetailChess current3 = default;
			DetailChess current2 = default;
			DetailChess current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					switch (((CFeature)(featureConf)).NumericTarget)
					{
					default:
						return;
					case EPSkillTarget.Team:
						num = 0;
						break;
					case EPSkillTarget.CharacterIndex:
						switch (0)
						{
						default:
						{
							List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
							try
							{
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
												num = 2;
												continue;
											}
											return;
										case 1:
											if (((CFeature)(featureConf)).NumericTargetValue.Contains(current5.curCharacterData.TeamCode))
											{
												num = 3;
												continue;
											}
											break;
										case 3:
											((DetailChess)(current5)).SetNumericData((CFeature)(featureConf));
											break;
										default:
											current5 = enumerator.Current;
											if (((DetailChess)(current5)).type == (ECellType)(1))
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
					case EPSkillTarget.CharacterVType:
						switch (0)
						{
						default:
						{
							List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
							try
							{
								while (true)
								{
									num = 2;
									while (true)
									{
										switch (num)
										{
										default:
											current4 = enumerator.Current;
											if (((DetailChess)(current4)).type == (ECellType)(1))
											{
												num = 0;
												continue;
											}
											break;
										case 0:
											if (((CFeature)(featureConf)).NumericTargetValue.Contains(current4.curCharacterData.Info.VTypeID))
											{
												num = 1;
												continue;
											}
											break;
										case 1:
											((DetailChess)(current4)).SetNumericData((CFeature)(featureConf));
											break;
										case 2:
											if (!enumerator.MoveNext())
											{
												return;
											}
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
						}
					case EPSkillTarget.CharacterIpID:
						switch (0)
						{
						default:
						{
							List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											current3 = enumerator.Current;
											if (((DetailChess)(current3)).type == (ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
											{
												num = 2;
												continue;
											}
											break;
										case 3:
											((DetailChess)(current3)).SetNumericData((CFeature)(featureConf));
											break;
										case 0:
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 1;
											continue;
										case 2:
											if (((CFeature)(featureConf)).NumericTargetValue.Contains((int)current3.curCharacterData.Info.ipid))
											{
												num = 3;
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
					case EPSkillTarget.CharacterCT:
						switch (0)
						{
						default:
						{
							List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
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
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 0;
											continue;
										case 2:
											if (TaskExtension.EvaulteConditionTaskList((IUniAgent)(current2), (List<CConditionTask>)(((CFeature)(featureConf)).NumericTargetCT)))
											{
												num = 3;
												continue;
											}
											break;
										case 3:
											((DetailChess)(current2)).SetNumericData((CFeature)(featureConf));
											break;
										default:
											current2 = enumerator.Current;
											if (((DetailChess)(current2)).type == (ECellType)(1))
											{
												num = 2;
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
					}
					continue;
				case 3:
					if (((CFeature)(featureConf)).Num.Count != 0)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
				{
					List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((DetailChess)(current)).type != (ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										num = 2;
										continue;
									}
									goto IL_0126;
								case 3:
									((DetailChess)(current)).SetNumericData((CFeature)(featureConf));
									break;
								case 2:
									if (!DetailBoardSystem.IsBoardFeatureMercenary((DetailBoard)(self), (DetailChess)(current), (CFeature)(featureConf)))
									{
										break;
									}
									goto IL_0126;
								case 0:
									{
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									}
									IL_0126:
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
				}
				break;
			}
			TraceRt.E0((353532714));
			goto IL_0023;
		}

		public static void AddSkill(this DetailBoard self, int skillID, int level, IBlackboard extraArgs, EAgainstTag againstTag = EAgainstTag.Nan, EPSkillSourceType type = EPSkillSourceType.Board, int srcID = 0)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0113;
			IL_0113:
			num = 5;
			goto IL_000c;
			IL_000c:
			PassiveSkill passiveSkill = default;
			PassiveSkillInfo newSkill = default;
			DetailChess current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((skillID), (level));
					if (passiveSkill != null)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
				{
					BattleElementConf battleElementConf = null;
					newSkill.tacticType = againstTag;
					newSkill.skillID = skillID;
					newSkill.level = level;
					newSkill.SourceID = srcID;
					newSkill.rarity = (ERarityType)(0);
					newSkill.sourceType = type;
					if (type == (EPSkillSourceType)5)
					{
						num = 4;
						continue;
					}
					goto IL_012d;
				}
				case 4:
					newSkill.SourceID = self.boardID;
					goto IL_012d;
				case 5:
					if (self.curData != null)
					{
						num = 6;
						continue;
					}
					return;
				case 0:
				{
					if (((PassiveSkill)(passiveSkill)).Type == (EPSkillType)2)
					{
						num = 2;
						continue;
					}
					switch (0)
					{
					}
					BattleElementConf battleElementConf = new BattleElementConf(extraArgs, newSkill, passiveSkill, (self.curData.TotalCost));
					((BattleBuildConf)(self.curData)).TryAddSkill((BattleElementConf)(battleElementConf));
					return;
				}
				case 2:
					{
						List<DetailChess>.Enumerator enumerator = self.ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (((DetailChess)(current)).type == (ECellType)(1))
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									case 2:
									{
										BattleElementConf battleElementConf = new BattleElementConf(extraArgs, newSkill, passiveSkill, (self.curData.TotalCost));
										((BattleCharacterConf)(current.curCharacterData)).TryAddSkill((BattleElementConf)(battleElementConf));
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
					IL_012d:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E3((148720982), (skillID), (level), (srcID));
			goto IL_0113;
		}
	}
}
