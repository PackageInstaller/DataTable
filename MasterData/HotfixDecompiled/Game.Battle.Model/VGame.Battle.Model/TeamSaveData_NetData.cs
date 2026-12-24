namespace VGame.Battle.Model
{
	public class TeamSaveData_NetData
	{
		public static string jsonRootPath = "../Design/ServerConfig/game_other_conf/PresetTeam/";

		[fsSerializeAs("info")]
		public CellBoxInfo info = new CellBoxInfo();

		[fsSerializeAs("team_extra_build_data")]
		public TeamExtraBuildData_NetData team_extra_build_data = new TeamExtraBuildData_NetData();

		public static void SaveData(PresetTeamData persetData, string fileName)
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
				TeamSaveData_NetData.WriteServerJson((string)(fileName), (string)(TeamSaveData_NetData.BuildServerJson((PresetTeamData)(persetData))));
				return;
			}
			TraceRt.E0((27316494));
			goto IL_003a;
		}

		internal static string BuildServerJson(PresetTeamData persetData)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_00d9;
			IL_00d9:
			num = 1;
			goto IL_0009;
			IL_0009:
			CellBoxInfo cellBoxInfo5 = default;
			object obj2 = default;
			TeamSaveData_NetData teamSaveData_NetData = default;
			CellBoxInfo cellBoxInfo = default;
			TeamSaveData teamSaveData = default;
			List<string> list2 = default;
			List<string> list = default;
			CellBoxBoardInfo cellBoxBoardInfo3 = default;
			CellBoxBoardInfo cellBoxBoardInfo11 = default;
			int num8 = default;
			BoardInfo current = default;
			CellBoxBoardInfo cellBoxBoardInfo2 = default;
			List<CellBoxBoardCharacterInfo> list24 = default;
			CellBoxBoardCharacterInfo cellBoxBoardCharacterInfo5 = default;
			CellBoxBoardCharacterInfo cellBoxBoardCharacterInfo3 = default;
			List<int> list17 = default;
			List<int> list18 = default;
			KeyValuePair<int, CharacterBuildInfo> current2 = default;
			CharacterBuildInfo value = default;
			int num10 = default;
			CellBoxBoardCharacterInfo cellBoxBoardCharacterInfo2 = default;
			List<CellBoxBoardCharacterVtypeInfo> list22 = default;
			CellBoxBoardCharacterVtypeInfo cellBoxBoardCharacterVtypeInfo7 = default;
			CellBoxBoardCharacterVtypeInfo cellBoxBoardCharacterVtypeInfo4 = default;
			int num13 = default;
			KeyValuePair<int, CharacterVTypeInfo> current3 = default;
			CellBoxBoardCharacterVtypeInfo cellBoxBoardCharacterVtypeInfo3 = default;
			int num11 = default;
			CellBoxBoardCharacterVtypeInfo cellBoxBoardCharacterVtypeInfo = default;
			List<CellBoxBoardChessInfo> list25 = default;
			CellBoxBoardChessInfo cellBoxBoardChessInfo3 = default;
			CellBoxBoardChessInfo cellBoxBoardChessInfo8 = default;
			ChessBoardData current4 = default;
			int num16 = default;
			CellBoxChessInfo cellBoxChessInfo5 = default;
			CellBoxChessInfo cellBoxChessInfo7 = default;
			CellBoxBoardChessInfo cellBoxBoardChessInfo5 = default;
			CellBoxBoardChessInfo cellBoxBoardChessInfo11 = default;
			CellBoxChessInfo cellBoxChessInfo10 = default;
			CellBoxChessInfo cellBoxChessInfo11 = default;
			int num20 = default;
			int num15 = default;
			CellBoxChessInfo cellBoxChessInfo4 = default;
			CellBoxChessInfo cellBoxChessInfo3 = default;
			CellBoxBoardChessInfo cellBoxBoardChessInfo4 = default;
			CellBoxBoardChessInfo cellBoxBoardChessInfo13 = default;
			Vector2_Int vector2_Int2 = default;
			CellBoxBoardChessInfo cellBoxBoardChessInfo9 = default;
			int num19 = default;
			CellBoxBoardChessInfo cellBoxBoardChessInfo2 = default;
			CellBoxChessInfo cellBoxChessInfo2 = default;
			CellBoxBoardInfo cellBoxBoardInfo5 = default;
			int num4 = default;
			int num5 = default;
			CellBoxBoardInfo cellBoxBoardInfo6 = default;
			List<Vector2_Int> list5 = default;
			List<Vector2_Int> list3 = default;
			List<int> list8 = default;
			List<int> list10 = default;
			List<int> list14 = default;
			List<int> list12 = default;
			CellBoxBoardInfo cellBoxBoardInfo9 = default;
			List<CellBoxBoardInfo> list16 = default;
			CellBoxInfo cellBoxInfo2 = default;
			int num23 = default;
			CellBoxChessInfo cellBoxChessInfo23 = default;
			int num29 = default;
			ChessSaveInfo current5 = default;
			CellBoxChessInfo cellBoxChessInfo17 = default;
			CellBoxChessInfo cellBoxChessInfo15 = default;
			int num24 = default;
			int num27 = default;
			CellBoxChessInfo cellBoxChessInfo21 = default;
			List<CellBoxChessInfo> list28 = default;
			CellBoxChessInfo cellBoxChessInfo18 = default;
			CellBoxCharacterInfo cellBoxCharacterInfo3 = default;
			int num31 = default;
			CellBoxCharacterInfo cellBoxCharacterInfo = default;
			KeyValuePair<int, List<int>> current6 = default;
			List<int> list32 = default;
			List<int> list30 = default;
			List<CellBoxCharacterInfo> list34 = default;
			CellBoxCharacterInfo cellBoxCharacterInfo5 = default;
			while (true)
			{
				CellBoxInfo cellBoxInfo4;
				object obj;
				List<string> list35;
				List<string> list36;
				switch (num)
				{
				case 5:
					cellBoxInfo4 = cellBoxInfo5;
					obj = obj2;
					TraceRt.WO((obj), (0x71AB2C9 ^ 432718975));
					goto IL_00f5;
				case 1:
					teamSaveData_NetData = new TeamSaveData_NetData();
					cellBoxInfo = teamSaveData_NetData.info;
					teamSaveData = persetData.info;
					cellBoxInfo4 = cellBoxInfo;
					obj = teamSaveData.teamName;
					if (TraceRt.On)
					{
						obj2 = obj;
						cellBoxInfo5 = cellBoxInfo4;
						num = 5;
						continue;
					}
					goto IL_00f5;
				case 4:
					cellBoxInfo5.team_name = (string)obj2;
					list35 = cellBoxInfo.label_list;
					list36 = teamSaveData.labels;
					if (TraceRt.On)
					{
						list2 = list36;
						list = list35;
						num = 2;
						continue;
					}
					goto IL_0115;
				case 2:
					list35 = list;
					list36 = list2;
					TraceRt.WS((213572998));
					goto IL_0115;
				case 3:
					{
						list.AddRange(list2);
						int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						List<BoardInfo>.Enumerator enumerator = teamSaveData.boardList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0b0b:
								num = 3;
								while (true)
								{
									CellBoxBoardInfo cellBoxBoardInfo7;
									int num6;
									CellBoxBoardInfo cellBoxBoardInfo4;
									int num3;
									List<Vector2_Int> list6;
									List<Vector2_Int> list4;
									List<int> list11;
									List<int> list13;
									List<int> list7;
									List<int> list9;
									List<CellBoxBoardInfo> list15;
									CellBoxBoardInfo cellBoxBoardInfo8;
									switch (num)
									{
									case 1:
										cellBoxBoardInfo7 = cellBoxBoardInfo3;
										num6 = num2;
										goto IL_0b69;
									case 3:
									{
										if (!enumerator.MoveNext())
										{
											goto end_IL_096b;
										}
										num = 1;
										while (true)
										{
											CellBoxBoardInfo cellBoxBoardInfo10;
											int num7;
											switch (num)
											{
											case 2:
												cellBoxBoardInfo10 = cellBoxBoardInfo11;
												num7 = TraceRt.WI((num8), (279933566));
												goto IL_01c6;
											default:
												current = enumerator.Current;
												cellBoxBoardInfo2 = new CellBoxBoardInfo();
												cellBoxBoardInfo10 = cellBoxBoardInfo2;
												num7 = current.boardID;
												if (TraceRt.On)
												{
													num8 = num7;
													cellBoxBoardInfo11 = cellBoxBoardInfo10;
													num = 2;
													continue;
												}
												goto IL_01c6;
											case 0:
												break;
												IL_01c6:
												num8 = num7;
												cellBoxBoardInfo11 = cellBoxBoardInfo10;
												num = 0;
												continue;
											}
											break;
										}
										cellBoxBoardInfo11.board_id = num8;
										Dictionary<int, CharacterBuildInfo>.Enumerator enumerator2 = current.characterBuildData.GetEnumerator();
										try
										{
											while (true)
											{
												IL_04d2:
												num = 3;
												while (true)
												{
													List<CellBoxBoardCharacterInfo> list23;
													CellBoxBoardCharacterInfo cellBoxBoardCharacterInfo4;
													switch (num)
													{
													case 2:
														list23 = list24;
														cellBoxBoardCharacterInfo4 = cellBoxBoardCharacterInfo5;
														TraceRt.WS((80059451));
														break;
													case 0:
														goto IL_04db;
													default:
														list23 = cellBoxBoardInfo2.character_list;
														cellBoxBoardCharacterInfo4 = cellBoxBoardCharacterInfo3;
														if (TraceRt.On)
														{
															cellBoxBoardCharacterInfo5 = cellBoxBoardCharacterInfo4;
															list24 = list23;
															num = 2;
															continue;
														}
														break;
													case 3:
													{
														if (!enumerator2.MoveNext())
														{
															goto end_IL_04a4;
														}
														num = 0;
														while (true)
														{
															List<int> list19;
															List<int> list20;
															CellBoxBoardCharacterInfo cellBoxBoardCharacterInfo;
															int num9;
															switch (num)
															{
															case 2:
																list19 = list17;
																list20 = list18;
																TraceRt.WS((427268892));
																goto IL_02a3;
															default:
																current2 = enumerator2.Current;
																value = current2.Value;
																cellBoxBoardCharacterInfo3 = new CellBoxBoardCharacterInfo();
																list19 = cellBoxBoardCharacterInfo3.select_vtype_id_list;
																list20 = value.curVTypeID;
																if (TraceRt.On)
																{
																	list18 = list20;
																	list17 = list19;
																	num = 2;
																	continue;
																}
																goto IL_02a3;
															case 1:
																list17.AddRange(list18);
																cellBoxBoardCharacterInfo = cellBoxBoardCharacterInfo3;
																num9 = current2.Key;
																if (TraceRt.On)
																{
																	num10 = num9;
																	cellBoxBoardCharacterInfo2 = cellBoxBoardCharacterInfo;
																	num = 3;
																	continue;
																}
																goto IL_02c3;
															case 3:
																cellBoxBoardCharacterInfo = cellBoxBoardCharacterInfo2;
																num9 = TraceRt.WI((num10), (175538678));
																goto IL_02c3;
															case 4:
																break;
																IL_02c3:
																num10 = num9;
																cellBoxBoardCharacterInfo2 = cellBoxBoardCharacterInfo;
																num = 4;
																continue;
																IL_02a3:
																list18 = list20;
																list17 = list19;
																num = 1;
																continue;
															}
															break;
														}
														cellBoxBoardCharacterInfo2.ip_id = num10;
														Dictionary<int, CharacterVTypeInfo>.Enumerator enumerator3 = value.vTypeList.GetEnumerator();
														try
														{
															while (true)
															{
																IL_03f3:
																num = 0;
																while (true)
																{
																	List<CellBoxBoardCharacterVtypeInfo> list21;
																	CellBoxBoardCharacterVtypeInfo cellBoxBoardCharacterVtypeInfo6;
																	CellBoxBoardCharacterVtypeInfo cellBoxBoardCharacterVtypeInfo2;
																	int num12;
																	CellBoxBoardCharacterVtypeInfo cellBoxBoardCharacterVtypeInfo5;
																	int num14;
																	switch (num)
																	{
																	case 5:
																		list21 = list22;
																		cellBoxBoardCharacterVtypeInfo6 = cellBoxBoardCharacterVtypeInfo7;
																		TraceRt.WS((69829929));
																		break;
																	case 2:
																		cellBoxBoardCharacterVtypeInfo2 = cellBoxBoardCharacterVtypeInfo4;
																		num12 = TraceRt.WI((num13), (577162767 ^ 0x3EBD4083));
																		goto IL_043d;
																	default:
																	{
																		current3 = enumerator3.Current;
																		CharacterVTypeInfo value2 = current3.Value;
																		cellBoxBoardCharacterVtypeInfo3 = new CellBoxBoardCharacterVtypeInfo();
																		cellBoxBoardCharacterVtypeInfo5 = cellBoxBoardCharacterVtypeInfo3;
																		num14 = value2.curStyleID;
																		if (TraceRt.On)
																		{
																			num11 = num14;
																			cellBoxBoardCharacterVtypeInfo = cellBoxBoardCharacterVtypeInfo5;
																			num = 7;
																			continue;
																		}
																		goto IL_041d;
																	}
																	case 1:
																		goto IL_038c;
																	case 0:
																		if (!enumerator3.MoveNext())
																		{
																			goto end_IL_02f6;
																		}
																		num = 4;
																		continue;
																	case 7:
																		cellBoxBoardCharacterVtypeInfo5 = cellBoxBoardCharacterVtypeInfo;
																		num14 = TraceRt.WI((num11), (303424191));
																		goto IL_041d;
																	case 6:
																		cellBoxBoardCharacterVtypeInfo4.vtype_id = num13;
																		list21 = cellBoxBoardCharacterInfo3.vtype_list;
																		cellBoxBoardCharacterVtypeInfo6 = cellBoxBoardCharacterVtypeInfo3;
																		if (TraceRt.On)
																		{
																			cellBoxBoardCharacterVtypeInfo7 = cellBoxBoardCharacterVtypeInfo6;
																			list22 = list21;
																			num = 5;
																			continue;
																		}
																		break;
																	case 3:
																		{
																			cellBoxBoardCharacterVtypeInfo.select_style_id = num11;
																			cellBoxBoardCharacterVtypeInfo2 = cellBoxBoardCharacterVtypeInfo3;
																			num12 = current3.Key;
																			if (TraceRt.On)
																			{
																				num13 = num12;
																				cellBoxBoardCharacterVtypeInfo4 = cellBoxBoardCharacterVtypeInfo2;
																				num = 2;
																				continue;
																			}
																			goto IL_043d;
																		}
																		IL_041d:
																		num11 = num14;
																		cellBoxBoardCharacterVtypeInfo = cellBoxBoardCharacterVtypeInfo5;
																		num = 3;
																		continue;
																		IL_043d:
																		num13 = num12;
																		cellBoxBoardCharacterVtypeInfo4 = cellBoxBoardCharacterVtypeInfo2;
																		num = 6;
																		continue;
																	}
																	cellBoxBoardCharacterVtypeInfo7 = cellBoxBoardCharacterVtypeInfo6;
																	list22 = list21;
																	num = 1;
																	continue;
																	IL_038c:
																	list22.Add(cellBoxBoardCharacterVtypeInfo7);
																	goto IL_03f3;
																	continue;
																	end_IL_02f6:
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
														continue;
													}
													}
													cellBoxBoardCharacterInfo5 = cellBoxBoardCharacterInfo4;
													list24 = list23;
													num = 0;
													continue;
													IL_04db:
													list24.Add(cellBoxBoardCharacterInfo5);
													goto IL_04d2;
													continue;
													end_IL_04a4:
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
										}
										List<ChessBoardData>.Enumerator enumerator4 = current.ChessData.GetEnumerator();
										try
										{
											while (true)
											{
												IL_077b:
												num = 11;
												while (true)
												{
													List<CellBoxBoardChessInfo> list26;
													CellBoxBoardChessInfo cellBoxBoardChessInfo14;
													CellBoxBoardChessInfo cellBoxBoardChessInfo6;
													CellBoxChessInfo cellBoxChessInfo8;
													CellBoxChessInfo cellBoxChessInfo6;
													int num17;
													CellBoxBoardChessInfo cellBoxBoardChessInfo10;
													CellBoxChessInfo cellBoxChessInfo9;
													CellBoxChessInfo cellBoxChessInfo12;
													int num21;
													CellBoxBoardChessInfo cellBoxBoardChessInfo15;
													CellBoxChessInfo cellBoxChessInfo13;
													CellBoxChessInfo cellBoxChessInfo14;
													int num22;
													CellBoxBoardChessInfo cellBoxBoardChessInfo12;
													Vector2_Int vector2_Int;
													CellBoxBoardChessInfo cellBoxBoardChessInfo7;
													int num18;
													CellBoxBoardChessInfo cellBoxBoardChessInfo;
													CellBoxChessInfo cellBoxChessInfo;
													switch (num)
													{
													case 3:
														list26 = list25;
														cellBoxBoardChessInfo14 = cellBoxBoardChessInfo3;
														TraceRt.WS((169965355));
														goto IL_0924;
													case 2:
														cellBoxBoardChessInfo8 = new CellBoxBoardChessInfo();
														cellBoxBoardChessInfo6 = cellBoxBoardChessInfo8;
														cellBoxChessInfo8 = new CellBoxChessInfo();
														cellBoxChessInfo6 = cellBoxChessInfo8;
														num17 = current4.info.id;
														if (TraceRt.On)
														{
															num16 = num17;
															cellBoxChessInfo5 = cellBoxChessInfo6;
															cellBoxChessInfo7 = cellBoxChessInfo8;
															cellBoxBoardChessInfo5 = cellBoxBoardChessInfo6;
															num = 15;
															continue;
														}
														goto IL_0850;
													case 0:
														cellBoxBoardChessInfo10 = cellBoxBoardChessInfo11;
														cellBoxChessInfo9 = cellBoxChessInfo10;
														cellBoxChessInfo11.level = num20;
														cellBoxChessInfo12 = cellBoxChessInfo9;
														num21 = current4.info.instanceID;
														if (TraceRt.On)
														{
															num15 = num21;
															cellBoxChessInfo4 = cellBoxChessInfo12;
															cellBoxChessInfo3 = cellBoxChessInfo9;
															cellBoxBoardChessInfo4 = cellBoxBoardChessInfo10;
															num = 13;
															continue;
														}
														goto IL_08a0;
													default:
														current4 = enumerator4.Current;
														if (((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessBoardData)(current4)).id)) != null)
														{
															num = 2;
															continue;
														}
														break;
													case 13:
														cellBoxBoardChessInfo10 = cellBoxBoardChessInfo4;
														cellBoxChessInfo9 = cellBoxChessInfo3;
														cellBoxChessInfo12 = cellBoxChessInfo4;
														num21 = TraceRt.WI((num15), (ExprUtility.Xor((151902740), (622223))));
														goto IL_08a0;
													case 11:
														if (enumerator4.MoveNext())
														{
															num = 7;
															continue;
														}
														goto end_IL_0590;
													case 8:
														cellBoxBoardChessInfo15 = cellBoxBoardChessInfo11;
														cellBoxChessInfo13 = cellBoxChessInfo10;
														cellBoxChessInfo14 = cellBoxChessInfo11;
														num22 = TraceRt.WI((num20), (229578291));
														goto IL_0878;
													case 5:
														cellBoxBoardChessInfo15 = cellBoxBoardChessInfo5;
														cellBoxChessInfo13 = cellBoxChessInfo7;
														cellBoxChessInfo5.chess_id = num16;
														cellBoxChessInfo14 = cellBoxChessInfo13;
														num22 = current4.info.level;
														if (TraceRt.On)
														{
															num20 = num22;
															cellBoxChessInfo11 = cellBoxChessInfo14;
															cellBoxChessInfo10 = cellBoxChessInfo13;
															cellBoxBoardChessInfo11 = cellBoxBoardChessInfo15;
															num = 8;
															continue;
														}
														goto IL_0878;
													case 15:
														cellBoxBoardChessInfo6 = cellBoxBoardChessInfo5;
														cellBoxChessInfo8 = cellBoxChessInfo7;
														cellBoxChessInfo6 = cellBoxChessInfo5;
														num17 = TraceRt.WI((num16), (431977649));
														goto IL_0850;
													case 12:
														cellBoxBoardChessInfo12 = cellBoxBoardChessInfo13;
														vector2_Int = vector2_Int2;
														TraceRt.WS((254708968));
														goto IL_0904;
													case 9:
														cellBoxBoardChessInfo7 = cellBoxBoardChessInfo9;
														num18 = TraceRt.WI((num19), (217596148));
														goto IL_08e4;
													case 6:
														cellBoxBoardChessInfo13.pos = vector2_Int2;
														list26 = cellBoxBoardInfo2.chess_list;
														cellBoxBoardChessInfo14 = cellBoxBoardChessInfo8;
														if (TraceRt.On)
														{
															cellBoxBoardChessInfo3 = cellBoxBoardChessInfo14;
															list25 = list26;
															num = 3;
															continue;
														}
														goto IL_0924;
													case 10:
														cellBoxBoardChessInfo9.idx = num19;
														cellBoxBoardChessInfo12 = cellBoxBoardChessInfo8;
														vector2_Int = current4.pos;
														if (TraceRt.On)
														{
															vector2_Int2 = vector2_Int;
															cellBoxBoardChessInfo13 = cellBoxBoardChessInfo12;
															num = 12;
															continue;
														}
														goto IL_0904;
													case 14:
														cellBoxBoardChessInfo2.info = cellBoxChessInfo2;
														cellBoxBoardChessInfo7 = cellBoxBoardChessInfo8;
														num18 = current4.idx;
														if (TraceRt.On)
														{
															num19 = num18;
															cellBoxBoardChessInfo9 = cellBoxBoardChessInfo7;
															num = 9;
															continue;
														}
														goto IL_08e4;
													case 4:
														cellBoxBoardChessInfo = cellBoxBoardChessInfo4;
														cellBoxChessInfo = cellBoxChessInfo3;
														cellBoxChessInfo4.instanceID = num15;
														if (TraceRt.On)
														{
															cellBoxChessInfo2 = cellBoxChessInfo;
															cellBoxBoardChessInfo2 = cellBoxBoardChessInfo;
															num = 16;
															continue;
														}
														goto IL_08c4;
													case 1:
														list25.Add(cellBoxBoardChessInfo3);
														break;
													case 16:
														{
															cellBoxBoardChessInfo = cellBoxBoardChessInfo2;
															cellBoxChessInfo = cellBoxChessInfo2;
															TraceRt.WO((cellBoxChessInfo), (ExprUtility.Xor((-791280282), (-777786661))));
															goto IL_08c4;
														}
														IL_0850:
														num16 = num17;
														cellBoxChessInfo5 = cellBoxChessInfo6;
														cellBoxChessInfo7 = cellBoxChessInfo8;
														cellBoxBoardChessInfo5 = cellBoxBoardChessInfo6;
														num = 5;
														continue;
														IL_08c4:
														cellBoxChessInfo2 = cellBoxChessInfo;
														cellBoxBoardChessInfo2 = cellBoxBoardChessInfo;
														num = 14;
														continue;
														IL_08a0:
														num15 = num21;
														cellBoxChessInfo4 = cellBoxChessInfo12;
														cellBoxChessInfo3 = cellBoxChessInfo9;
														cellBoxBoardChessInfo4 = cellBoxBoardChessInfo10;
														num = 4;
														continue;
														IL_08e4:
														num19 = num18;
														cellBoxBoardChessInfo9 = cellBoxBoardChessInfo7;
														num = 10;
														continue;
														IL_0904:
														vector2_Int2 = vector2_Int;
														cellBoxBoardChessInfo13 = cellBoxBoardChessInfo12;
														num = 6;
														continue;
														IL_0878:
														num20 = num22;
														cellBoxChessInfo11 = cellBoxChessInfo14;
														cellBoxChessInfo10 = cellBoxChessInfo13;
														cellBoxBoardChessInfo11 = cellBoxBoardChessInfo15;
														num = 0;
														continue;
														IL_0924:
														cellBoxBoardChessInfo3 = cellBoxBoardChessInfo14;
														list25 = list26;
														num = 1;
														continue;
													}
													goto IL_077b;
													continue;
													end_IL_0590:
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
										num = 14;
										continue;
									}
									case 13:
										cellBoxBoardInfo4 = cellBoxBoardInfo5;
										num3 = num4;
										if (TraceRt.On)
										{
											num5 = num3;
											cellBoxBoardInfo6 = cellBoxBoardInfo4;
											num = 0;
											continue;
										}
										goto IL_0b89;
									case 2:
										list6 = list5;
										list4 = list3;
										TraceRt.WS((167353020));
										goto IL_0ba9;
									case 7:
										list8.AddRange(list10);
										list11 = cellBoxBoardInfo2.tactic_list;
										list13 = current.TacticList;
										if (TraceRt.On)
										{
											list14 = list13;
											list12 = list11;
											num = 8;
											continue;
										}
										goto IL_0be9;
									case 10:
										list5.AddRange(list3);
										list7 = cellBoxBoardInfo2.feature_list;
										list9 = current.FeatureList;
										if (TraceRt.On)
										{
											list10 = list9;
											list8 = list7;
											num = 5;
											continue;
										}
										goto IL_0bc9;
									case 9:
										cellBoxBoardInfo7 = cellBoxBoardInfo3;
										num6 = current.InstanceID;
										goto IL_0b69;
									case 12:
										list12.AddRange(list14);
										list15 = cellBoxInfo.board_list;
										cellBoxBoardInfo8 = cellBoxBoardInfo2;
										if (TraceRt.On)
										{
											cellBoxBoardInfo9 = cellBoxBoardInfo8;
											list16 = list15;
											num = 6;
											continue;
										}
										break;
									case 0:
										cellBoxBoardInfo4 = cellBoxBoardInfo6;
										num3 = TraceRt.WI((num5), (85280976));
										goto IL_0b89;
									case 6:
										list15 = list16;
										cellBoxBoardInfo8 = cellBoxBoardInfo9;
										TraceRt.WS((396781482));
										break;
									case 4:
										cellBoxBoardInfo6.instance_id = num5;
										num2 += 1;
										list6 = cellBoxBoardInfo2.unlock_cell_list;
										list4 = current.ReleaseList;
										if (TraceRt.On)
										{
											list3 = list4;
											list5 = list6;
											num = 2;
											continue;
										}
										goto IL_0ba9;
									case 8:
										list11 = list12;
										list13 = list14;
										TraceRt.WS((391220294));
										goto IL_0be9;
									case 11:
										goto IL_0b17;
									case 5:
										list7 = list8;
										list9 = list10;
										TraceRt.WS((488700679));
										goto IL_0bc9;
									default:
										{
											CellBoxBoardInfo cellBoxBoardInfo = cellBoxBoardInfo2;
											if (current.InstanceID != 0)
											{
												cellBoxBoardInfo3 = cellBoxBoardInfo;
												num = 9;
											}
											else
											{
												cellBoxBoardInfo3 = cellBoxBoardInfo;
												num = 1;
											}
											continue;
										}
										IL_0ba9:
										list3 = list4;
										list5 = list6;
										num = 10;
										continue;
										IL_0b69:
										num4 = num6;
										cellBoxBoardInfo5 = cellBoxBoardInfo7;
										num = 13;
										continue;
										IL_0b89:
										num5 = num3;
										cellBoxBoardInfo6 = cellBoxBoardInfo4;
										num = 4;
										continue;
										IL_0bc9:
										list10 = list9;
										list8 = list7;
										num = 7;
										continue;
										IL_0be9:
										list14 = list13;
										list12 = list11;
										num = 12;
										continue;
									}
									cellBoxBoardInfo9 = cellBoxBoardInfo8;
									list16 = list15;
									num = 11;
									continue;
									IL_0b17:
									list16.Add(cellBoxBoardInfo9);
									goto IL_0b0b;
									continue;
									end_IL_096b:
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
							CellBoxInfo cellBoxInfo3;
							int num32;
							switch (num)
							{
							case 2:
								cellBoxInfo3 = cellBoxInfo2;
								num32 = TraceRt.WI((num23), (418373223));
								goto IL_0cb3;
							default:
								cellBoxInfo3 = cellBoxInfo;
								num32 = cellBoxInfo.board_list[teamSaveData.selectBoardIdx].instance_id;
								if (TraceRt.On)
								{
									num23 = num32;
									cellBoxInfo2 = cellBoxInfo3;
									num = 2;
									break;
								}
								goto IL_0cb3;
							case 1:
								{
									cellBoxInfo2.select_board_instance_id = num23;
									List<ChessSaveInfo>.Enumerator enumerator5 = teamSaveData.allChess.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0e61:
											num = 1;
											while (true)
											{
												CellBoxChessInfo cellBoxChessInfo22;
												int num28;
												CellBoxChessInfo cellBoxChessInfo19;
												int num25;
												CellBoxChessInfo cellBoxChessInfo20;
												int num26;
												List<CellBoxChessInfo> list27;
												CellBoxChessInfo cellBoxChessInfo16;
												switch (num)
												{
												case 0:
													cellBoxChessInfo22 = cellBoxChessInfo23;
													num28 = TraceRt.WI((num29), (513122984));
													goto IL_0e9c;
												default:
													current5 = enumerator5.Current;
													cellBoxChessInfo17 = new CellBoxChessInfo();
													if (((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((current5.id)) != null)
													{
														num = 3;
														continue;
													}
													break;
												case 10:
													cellBoxChessInfo19 = cellBoxChessInfo15;
													num25 = TraceRt.WI((num24), (ExprUtility.Multiply((-1935484771), (1824592255))));
													goto IL_0edc;
												case 6:
													cellBoxChessInfo23.chess_id = num29;
													cellBoxChessInfo20 = cellBoxChessInfo17;
													num26 = current5.level;
													if (TraceRt.On)
													{
														num27 = num26;
														cellBoxChessInfo21 = cellBoxChessInfo20;
														num = 5;
														continue;
													}
													goto IL_0ebc;
												case 8:
													cellBoxChessInfo21.level = num27;
													cellBoxChessInfo19 = cellBoxChessInfo17;
													num25 = current5.instanceID;
													if (TraceRt.On)
													{
														num24 = num25;
														cellBoxChessInfo15 = cellBoxChessInfo19;
														num = 10;
														continue;
													}
													goto IL_0edc;
												case 3:
													cellBoxChessInfo22 = cellBoxChessInfo17;
													num28 = current5.id;
													if (TraceRt.On)
													{
														num29 = num28;
														cellBoxChessInfo23 = cellBoxChessInfo22;
														num = 0;
														continue;
													}
													goto IL_0e9c;
												case 4:
													list27 = list28;
													cellBoxChessInfo16 = cellBoxChessInfo18;
													TraceRt.WS((ExprUtility.Xor((-864919851), (-840659945))));
													goto IL_0efc;
												case 1:
													if (enumerator5.MoveNext())
													{
														num = 2;
														continue;
													}
													goto end_IL_0ce2;
												case 5:
													cellBoxChessInfo20 = cellBoxChessInfo21;
													num26 = TraceRt.WI((num27), (83854897));
													goto IL_0ebc;
												case 9:
													list28.Add(cellBoxChessInfo18);
													break;
												case 7:
													{
														cellBoxChessInfo15.instanceID = num24;
														list27 = teamSaveData_NetData.info.chess_list;
														cellBoxChessInfo16 = cellBoxChessInfo17;
														if (TraceRt.On)
														{
															cellBoxChessInfo18 = cellBoxChessInfo16;
															list28 = list27;
															num = 4;
															continue;
														}
														goto IL_0efc;
													}
													IL_0edc:
													num24 = num25;
													cellBoxChessInfo15 = cellBoxChessInfo19;
													num = 7;
													continue;
													IL_0efc:
													cellBoxChessInfo18 = cellBoxChessInfo16;
													list28 = list27;
													num = 9;
													continue;
													IL_0e9c:
													num29 = num28;
													cellBoxChessInfo23 = cellBoxChessInfo22;
													num = 6;
													continue;
													IL_0ebc:
													num27 = num26;
													cellBoxChessInfo21 = cellBoxChessInfo20;
													num = 8;
													continue;
												}
												goto IL_0e61;
												continue;
												end_IL_0ce2:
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
									switch (0)
									{
									default:
									{
										Dictionary<int, List<int>>.Enumerator enumerator6 = teamSaveData.characterVTypeList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_1046:
												num = 6;
												while (true)
												{
													List<int> list29;
													List<int> list31;
													List<CellBoxCharacterInfo> list33;
													CellBoxCharacterInfo cellBoxCharacterInfo4;
													CellBoxCharacterInfo cellBoxCharacterInfo2;
													int num30;
													switch (num)
													{
													case 3:
														goto IL_0f98;
													case 5:
														cellBoxCharacterInfo3.ip_id = num31;
														list29 = cellBoxCharacterInfo.vtype_id_list;
														list31 = current6.Value;
														if (TraceRt.On)
														{
															list32 = list31;
															list30 = list29;
															num = 1;
															continue;
														}
														goto IL_10c3;
													case 6:
														if (!enumerator6.MoveNext())
														{
															goto end_IL_0f6c;
														}
														num = 2;
														continue;
													case 0:
														list33 = list34;
														cellBoxCharacterInfo4 = cellBoxCharacterInfo5;
														TraceRt.WS((155535970));
														break;
													case 4:
														list30.AddRange(list32);
														list33 = teamSaveData_NetData.info.character_list;
														cellBoxCharacterInfo4 = cellBoxCharacterInfo;
														if (TraceRt.On)
														{
															cellBoxCharacterInfo5 = cellBoxCharacterInfo4;
															list34 = list33;
															num = 0;
															continue;
														}
														break;
													case 7:
														cellBoxCharacterInfo2 = cellBoxCharacterInfo3;
														num30 = TraceRt.WI((num31), (ExprUtility.Xor((-1233697624), (-1189092985))));
														goto IL_10a3;
													default:
													{
														current6 = enumerator6.Current;
														int key = current6.Key;
														cellBoxCharacterInfo = new CellBoxCharacterInfo();
														cellBoxCharacterInfo2 = cellBoxCharacterInfo;
														num30 = key;
														if (TraceRt.On)
														{
															num31 = num30;
															cellBoxCharacterInfo3 = cellBoxCharacterInfo2;
															num = 7;
															continue;
														}
														goto IL_10a3;
													}
													case 1:
														{
															list29 = list30;
															list31 = list32;
															TraceRt.WS((160016689));
															goto IL_10c3;
														}
														IL_10c3:
														list32 = list31;
														list30 = list29;
														num = 4;
														continue;
														IL_10a3:
														num31 = num30;
														cellBoxCharacterInfo3 = cellBoxCharacterInfo2;
														num = 5;
														continue;
													}
													cellBoxCharacterInfo5 = cellBoxCharacterInfo4;
													list34 = list33;
													num = 3;
													continue;
													IL_0f98:
													list34.Add(cellBoxCharacterInfo5);
													goto IL_1046;
													continue;
													end_IL_0f6c:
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
										switch (0)
										{
										default:
											((TeamExtraBuildData_NetData)(teamSaveData_NetData.team_extra_build_data)).GetData((VGame.Battle.Model.TeamExtraBuildData)(persetData.data));
											return JSONSerializer.Serialize((System.Type)(typeof(TeamSaveData_NetData)), (teamSaveData_NetData), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
										}
									}
									}
								}
								IL_0cb3:
								num23 = num32;
								cellBoxInfo2 = cellBoxInfo3;
								num = 1;
								break;
							}
						}
					}
					IL_00f5:
					obj2 = obj;
					cellBoxInfo5 = cellBoxInfo4;
					num = 4;
					continue;
					IL_0115:
					list2 = list36;
					list = list35;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1975446552), (-1656753945))));
			goto IL_00d9;
		}

		internal static void WriteServerJson(string fileName, string json)
		{
						goto __obf_state_2489_default;
			__obf_state_2489_0:
				Directory.CreateDirectory(Path.GetDirectoryName(ZString.Format((string)("{0}{1}.json"), (string)(jsonRootPath), (string)(fileName))));
				goto IL_005b;
			__obf_state_2489_default:
				if (!string.IsNullOrEmpty(Path.GetDirectoryName(fileName)))
				{
					goto __obf_state_2489_0;
				}
				goto IL_005b;
			__obf_state_2489_1:
				{
					File.WriteAllText(ZString.Format((string)("{0}{1}.json"), (string)(jsonRootPath), (string)(fileName)), json, Encoding.UTF8);
					return;
				}
			IL_005b:
				goto __obf_state_2489_1;


		}
	}
}
