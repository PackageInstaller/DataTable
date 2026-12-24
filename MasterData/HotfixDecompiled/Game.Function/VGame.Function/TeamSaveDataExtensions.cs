namespace VGame.Function
{
	public static class TeamSaveDataExtensions
	{
		public static void GetDataFromServer(this TeamSaveData self, ZoneCultivateCellBoxInfoResp resp)
		{
			((TeamSaveData)(self)).GetDataFromServer((CellBoxInfoMsg)(((CellBoxTeamInfo)(((ZoneCultivateCellBoxInfoResp)(resp)).CellBoxInfo)).Info));
		}

		public static void GetDataFromServer(this TeamSaveData self, CellBoxInfoMsg info)
		{
			TeamSaveDataExtensions.GetDataFromServer((TeamSaveData)(self), (CellBoxInfoMsg)(info), (RepeatedField<CellBoxChessInfoMsg>)(((CellBoxInfoMsg)(info)).ChessList), (RepeatedField<CellBoxCharacterInfoMsg>)(((CellBoxInfoMsg)(info)).CharacterList));
		}

		private static void GetDataFromServer(this TeamSaveData self, CellBoxInfoMsg info, RepeatedField<CellBoxChessInfoMsg> chessList, RepeatedField<CellBoxCharacterInfoMsg> characterList)
		{
			switch (0)
			{
			default:
			{
				string teamName = ((CellBoxInfoMsg)(info)).TeamName;
				TraceRt.ViewDirect((ExprUtility.Add((629585719), (-150334691))));
				self.teamName = teamName;
				int selectBoardIdx = 0;
				TraceRt.ViewDirect((131937514));
				self.selectBoardIdx = selectBoardIdx;
				self.labels.Clear();
				self.labels.AddRange(((CellBoxInfoMsg)(info)).LabelList);
				self.allChess.Clear();
				using (IEnumerator<CellBoxChessInfoMsg> enumerator = chessList.GetEnumerator())
				{
					while (true)
					{
						IL_00c1:
						int num = 0;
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
								goto end_IL_00ae;
							}
							CellBoxChessInfoMsg current = enumerator.Current;
							self.allChess.Add(new ChessSaveInfo
							{
								id = ((CellBoxChessInfoMsg)(current)).ChessId,
								level = ((CellBoxChessInfoMsg)(current)).Level,
								instanceID = ((CellBoxChessInfoMsg)(current)).InstanceId
							});
							goto IL_00c1;
							continue;
							end_IL_00ae:
							break;
						}
						break;
					}
				}
				switch (0)
				{
				default:
				{
					self.characterVTypeList.Clear();
					int num;
					using (IEnumerator<CellBoxCharacterInfoMsg> enumerator2 = characterList.GetEnumerator())
					{
						while (true)
						{
							IL_01ec:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_0178;
									}
									num = 1;
									continue;
								}
								CellBoxCharacterInfoMsg current2 = enumerator2.Current;
								self.characterVTypeList[((CellBoxCharacterInfoMsg)(current2)).IpId] = new List<int>();
								self.characterVTypeList[((CellBoxCharacterInfoMsg)(current2)).IpId].AddRange(((CellBoxCharacterInfoMsg)(current2)).VtypeIdList);
								goto IL_01ec;
								continue;
								end_IL_0178:
								break;
							}
							break;
						}
					}
					num = 3;
					int num8 = default;
					CellBoxBoardInfoMsg cellBoxBoardInfoMsg = default;
					BoardInfo boardInfo = default;
					CellBoxBoardCharacterInfoMsg current4 = default;
					CharacterBuildInfo characterBuildInfo = default;
					CellBoxBoardChessInfoMsg current6 = default;
					ChessBoardData chessBoardData = default;
					CellBoxBoardChessPostionInfoMsg cellBoxBoardChessPostionInfoMsg2 = default;
					ChessBoardData chessBoardData3 = default;
					ChessBoardData chessBoardData7 = default;
					int num6 = default;
					CellBoxBoardChessPostionInfoMsg cellBoxBoardChessPostionInfoMsg3 = default;
					int num4 = default;
					ChessBoardData chessBoardData6 = default;
					int y = default;
					int x = default;
					ChessBoardData chessBoardData9 = default;
					while (true)
					{
						switch (num)
						{
						default:
							self.boardList.Clear();
							num8 = 0;
							goto IL_07e9;
						case 1:
							cellBoxBoardInfoMsg = ((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(info)).BoardList))[(num8)];
							boardInfo = new BoardInfo();
							boardInfo.boardID = ((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).BoardId;
							boardInfo.ReleaseList.Clear();
							boardInfo.InstanceID = ((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).InstanceId;
							boardInfo.FeatureList.AddRange(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).FeatureList);
							boardInfo.TacticList.AddRange(((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).TacticList);
							if (((CellBoxBoardInfoMsg)(((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(info)).BoardList))[(num8)])).InstanceId == ((CellBoxInfoMsg)(info)).SelectBoardInstanceId)
							{
								num = 0;
								break;
							}
							goto IL_024b;
						case 0:
						{
							int selectBoardIdx2 = num8;
							TraceRt.ViewDirect((162157107));
							self.selectBoardIdx = selectBoardIdx2;
							goto IL_024b;
						}
						case 2:
							{
								using (IEnumerator<CellBoxBoardChessPostionInfoMsg> enumerator3 = ((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).UnlockCellList.GetEnumerator())
								{
									while (true)
									{
										IL_0369:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (enumerator3.MoveNext())
												{
													num = 0;
													continue;
												}
												goto end_IL_0356;
											}
											CellBoxBoardChessPostionInfoMsg current3 = enumerator3.Current;
											boardInfo.ReleaseList.Add(new Vector2_Int
											{
												x = ((CellBoxBoardChessPostionInfoMsg)(current3)).X,
												y = ((CellBoxBoardChessPostionInfoMsg)(current3)).Y
											});
											goto IL_0369;
											continue;
											end_IL_0356:
											break;
										}
										break;
									}
								}
								switch (0)
								{
								}
								boardInfo.characterBuildData.Clear();
								using (IEnumerator<CellBoxBoardCharacterInfoMsg> enumerator4 = ((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).CharacterList.GetEnumerator())
								{
									while (true)
									{
										IL_054f:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
											{
												if (!enumerator4.MoveNext())
												{
													goto end_IL_050b;
												}
												switch (0)
												{
												}
												current4 = enumerator4.Current;
												characterBuildInfo = new CharacterBuildInfo();
												characterBuildInfo.curVTypeID.AddRange(((CellBoxBoardCharacterInfoMsg)(current4)).SelectVtypeIdList);
												using (IEnumerator<CellBoxBoardCharacterVtypeInfoMsg> enumerator5 = ((CellBoxBoardCharacterInfoMsg)(current4)).VtypeList.GetEnumerator())
												{
													while (true)
													{
														IL_04e9:
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (!enumerator5.MoveNext())
																{
																	goto end_IL_0483;
																}
																num = 1;
																continue;
															}
															CellBoxBoardCharacterVtypeInfoMsg current5 = enumerator5.Current;
															CharacterVTypeInfo characterVTypeInfo = new CharacterVTypeInfo();
															characterVTypeInfo.curStyleID = ((CellBoxBoardCharacterVtypeInfoMsg)(current5)).SelectStyleId;
															characterBuildInfo.vTypeList[((CellBoxBoardCharacterVtypeInfoMsg)(current5)).VtypeId] = characterVTypeInfo;
															goto IL_04e9;
															continue;
															end_IL_0483:
															break;
														}
														break;
													}
												}
												num = 1;
												continue;
											}
											}
											boardInfo.characterBuildData[((CellBoxBoardCharacterInfoMsg)(current4)).IpId] = characterBuildInfo;
											goto IL_054f;
											continue;
											end_IL_050b:
											break;
										}
										break;
									}
								}
								switch (0)
								{
								}
								boardInfo.ChessData.Clear();
								using (IEnumerator<CellBoxBoardChessInfoMsg> enumerator6 = ((CellBoxBoardInfoMsg)(cellBoxBoardInfoMsg)).ChessList.GetEnumerator())
								{
									while (true)
									{
										IL_0701:
										num = 6;
										while (true)
										{
											ChessBoardData chessBoardData4;
											int num2;
											ChessBoardData chessBoardData5;
											int num3;
											int num5;
											switch (num)
											{
											default:
											{
												current6 = enumerator6.Current;
												chessBoardData = new ChessBoardData();
												chessBoardData.info = new ChessSaveInfo
												{
													id = ((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(current6)).Info)).ChessId,
													level = ((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(current6)).Info)).Level,
													instanceID = ((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(current6)).Info)).InstanceId
												};
												chessBoardData.idx = ((CellBoxBoardChessInfoMsg)(current6)).Idx;
												ChessBoardData chessBoardData2 = chessBoardData;
												CellBoxBoardChessPostionInfoMsg cellBoxBoardChessPostionInfoMsg = ((CellBoxBoardChessInfoMsg)(current6)).Pos;
												if (cellBoxBoardChessPostionInfoMsg == null)
												{
													cellBoxBoardChessPostionInfoMsg2 = cellBoxBoardChessPostionInfoMsg;
													chessBoardData3 = chessBoardData2;
													num = 7;
												}
												else
												{
													cellBoxBoardChessPostionInfoMsg2 = cellBoxBoardChessPostionInfoMsg;
													chessBoardData3 = chessBoardData2;
													num = 5;
												}
												continue;
											}
											case 3:
											{
												ChessBoardData chessBoardData8 = chessBoardData7;
												int num7 = num6;
												CellBoxBoardChessPostionInfoMsg cellBoxBoardChessPostionInfoMsg4 = ((CellBoxBoardChessInfoMsg)(current6)).Pos;
												if (cellBoxBoardChessPostionInfoMsg4 == null)
												{
													cellBoxBoardChessPostionInfoMsg3 = cellBoxBoardChessPostionInfoMsg4;
													num4 = num7;
													chessBoardData6 = chessBoardData8;
													num = 2;
												}
												else
												{
													cellBoxBoardChessPostionInfoMsg3 = cellBoxBoardChessPostionInfoMsg4;
													num4 = num7;
													chessBoardData6 = chessBoardData8;
													num = 0;
												}
												continue;
											}
											case 5:
												chessBoardData4 = chessBoardData3;
												num2 = ((CellBoxBoardChessPostionInfoMsg)(cellBoxBoardChessPostionInfoMsg2)).X;
												goto IL_075b;
											case 2:
												chessBoardData5 = chessBoardData6;
												num3 = num4;
												num5 = 0;
												break;
											case 0:
												chessBoardData5 = chessBoardData6;
												num3 = num4;
												num5 = ((CellBoxBoardChessPostionInfoMsg)(cellBoxBoardChessPostionInfoMsg3)).Y;
												break;
											case 7:
												chessBoardData4 = chessBoardData3;
												num2 = ExprUtility.Multiply((-1691519837), (0));
												goto IL_075b;
											case 6:
												if (enumerator6.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_05b2;
											case 4:
												goto IL_071b;
												IL_075b:
												num6 = num2;
												chessBoardData7 = chessBoardData4;
												num = 3;
												continue;
											}
											y = num5;
											x = num3;
											chessBoardData9 = chessBoardData5;
											num = 4;
											continue;
											IL_071b:
											chessBoardData9.pos = new Vector2_Int(x, y);
											boardInfo.ChessData.Add(chessBoardData);
											goto IL_0701;
											continue;
											end_IL_05b2:
											break;
										}
										break;
									}
								}
								num = 1;
								goto IL_07ba;
							}
							IL_07f2:
							self.boardList.Add(boardInfo);
							num8 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_07e9;
							IL_024b:
							num = 2;
							break;
							IL_07e9:
							num = 0;
							goto IL_07ba;
							IL_07ba:
							switch (num)
							{
							case 0:
								break;
							default:
								goto IL_07f2;
							}
							if (num8 < ((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(info)).BoardList)).Count)
							{
								num = 1;
								break;
							}
							return;
						}
					}
				}
				}
			}
			}
		}
	}
}
