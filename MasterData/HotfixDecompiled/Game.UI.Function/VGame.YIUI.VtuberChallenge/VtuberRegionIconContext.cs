namespace VGame.YIUI.VtuberChallenge
{
	internal sealed class VtuberRegionIconContext
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public int cellId;

			internal bool <Resolve>b__0(cfg.VtuberChallenge.Cell cell)
			{
				return ((cfg.VtuberChallenge.Cell)(cell)).CellId == cellId;
			}
		}

		private readonly int layoutId;

		private readonly List<(int EntryId, int CellId, int FeatureId, cfg.Board.ECellBuff Buff)> entries;

		internal (TeamSaveData SaveData, VGame.Battle.Model.TeamExtraBuildData ExtraBuildData)? TeamData;

		internal VtuberRegionIconContext(ZoneAct2VtuberBrief selected)
		{
			switch (0)
			{
			default:
			{
				entries = new List<(int, int, int, cfg.Board.ECellBuff)>();
				base..ctor();
				layoutId = ((ZoneAct2VtuberBrief)(selected)).ChessBoardId;
				using IEnumerator<ZoneAct2VtuberEntryInfo> enumerator = ((ZoneAct2VtuberBrief)(selected)).EntryList.GetEnumerator();
				ZoneAct2VtuberEntryInfo current = default;
				Cfg.Vtuberchallenge.CEntryAndBuff cEntryAndBuff = default;
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 3:
							entries.Add((((ZoneAct2VtuberEntryInfo)(current)).EntryId, ((ZoneAct2VtuberEntryInfo)(current)).CellId, ((Cfg.Vtuberchallenge.CEntryAndBuff)(cEntryAndBuff)).FeatureId, (cfg.Board.ECellBuff)((Cfg.Vtuberchallenge.CEntryAndBuff)(cEntryAndBuff)).CellBuffType));
							break;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							return;
						case 1:
							if (((Cfg.Vtuberchallenge.CEntryAndBuff)(cEntryAndBuff)).CellBuffType != Cfg.Board.ECellBuff.Nan)
							{
								num = 3;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							cEntryAndBuff = VtuberChallengeBubbleText.FindEntryInfo((((ZoneAct2VtuberEntryInfo)(current)).EntryId));
							if (cEntryAndBuff != null)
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
			}
		}

		internal unsafe IReadOnlyDictionary<Vector2_Int, (string IconName, Color Color, int FeatureId)> Resolve(VGame.Battle.Model.TeamExtraBuildData extraData)
		{
			object obj = extraData?.CellsData;
			int num = 2;
			Dictionary<Vector2_Int, VGame.Battle.Model.CellBuff> dictionary2 = default;
			cfg.VtuberChallenge.CChessBoard cChessBoard = default;
			object value3 = default;
			<>c__DisplayClass4_0 obj3 = default;
			int num3 = default;
			int num2 = default;
			cfg.Board.ECellBuff eCellBuff = default;
			CFeature cFeature = default;
			cfg.VtuberChallenge.CEntryAndBuff cEntryAndBuff = default;
			Color item = default;
			cfg.VtuberChallenge.Cell cell = default;
			object value2 = default;
			Vector2_Int key = default;
			VGame.Battle.Model.CellBuff value = default;
			while (true)
			{
				switch (num)
				{
				default:
					dictionary2 = (Dictionary<Vector2_Int, VGame.Battle.Model.CellBuff>)obj;
					if (entries.Count != 0 && dictionary2 != null)
					{
						num = 3;
						break;
					}
					goto IL_0022;
				case 1:
					cChessBoard = ((cfg.VtuberChallenge.TbChessBoard)(((Tables)(CfgManager.tables)).TbChessBoard)).GetOrDefault((layoutId));
					if (cChessBoard == null)
					{
						return null;
					}
					num = 0;
					break;
				case 3:
					if (dictionary2.Count != 0)
					{
						num = 1;
						break;
					}
					goto IL_0022;
				case 0:
					{
						Dictionary<Vector2_Int, (string, Color, int)> dictionary = new Dictionary<Vector2_Int, (string, Color, int)>();
						List<(int, int, int, cfg.Board.ECellBuff)>.Enumerator enumerator = entries.GetEnumerator();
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
									num = 1;
									while (true)
									{
										object obj4;
										object obj2;
										switch (num)
										{
										case 9:
											if (!string.IsNullOrEmpty((string)value3))
											{
												num = 2;
												continue;
											}
											break;
										default:
											obj3 = new <>c__DisplayClass4_0();
											(num3, obj3.cellId, num2, eCellBuff) = enumerator.Current;
											if (extraData.ExtraFeatures.Contains(num2))
											{
												num = 3;
												continue;
											}
											break;
										case 6:
											obj4 = ((CFeature)(cFeature)).Icon;
											goto IL_02a6;
										case 4:
											if (VtuberRegionIconContext.TryGetColor((string)(((cfg.VtuberChallenge.CEntryAndBuff)(cEntryAndBuff)).RegionIconTag), out item))
											{
												num = 7;
												continue;
											}
											break;
										case 5:
											obj2 = ((cfg.VtuberChallenge.CEntryAndBuff)(cEntryAndBuff)).RegionIconTag;
											goto IL_0298;
										case 2:
											cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((num2));
											if (cFeature != null)
											{
												num = 6;
												continue;
											}
											obj4 = null;
											goto IL_02a6;
										case 8:
											cEntryAndBuff = ((cfg.VtuberChallenge.TbEntryAndBuff)(((Tables)(CfgManager.tables)).TbEntryAndBuff)).GetOrDefault((num3));
											if (cEntryAndBuff != null)
											{
												num = 5;
												continue;
											}
											obj2 = null;
											goto IL_0298;
										case 3:
											cell = ((cfg.VtuberChallenge.CChessBoard)(cChessBoard)).CellList.Find(obj3.<Resolve>b__0);
											if (cell != null)
											{
												num = 8;
												continue;
											}
											break;
										case 0:
											if (!string.IsNullOrEmpty((string)value2))
											{
												num = 4;
												continue;
											}
											break;
										case 7:
											{
												List<cfg.VtuberChallenge.Vector2Int>.Enumerator enumerator2 = ((cfg.VtuberChallenge.Cell)(cell)).Vector2IntList.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0302:
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_02d0;
																}
																num = 1;
																continue;
															case 3:
																dictionary[key] = (((CFeature)(cFeature)).Icon, item, num2);
																break;
															default:
															{
																cfg.VtuberChallenge.Vector2Int current = enumerator2.Current;
																key = new Vector2_Int(((cfg.VtuberChallenge.Vector2Int)(current)).X, ((cfg.VtuberChallenge.Vector2Int)(current)).Y);
																if (dictionary2.TryGetValue(key, out value))
																{
																	num = 2;
																	continue;
																}
																break;
															}
															case 2:
																if (value.buff == eCellBuff)
																{
																	num = 3;
																	continue;
																}
																break;
															}
															goto IL_0302;
															continue;
															end_IL_02d0:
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
											IL_0298:
											value3 = obj2;
											num = 9;
											continue;
											IL_02a6:
											value2 = obj4;
											num = 0;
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
							if (dictionary.Count <= ExprUtility.Multiply((-1691519837), (0)))
							{
								return null;
							}
							return dictionary;
						}
					}
					IL_0022:
					return null;
				}
			}
		}

		private unsafe static bool TryGetColor(string regionIconTag, out Color color)
		{
			string value = default;
			TextStyle textStyle = default;
						goto __obf_state_145_default;
			__obf_state_145_3:
				if (value.EndsWith(">", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
				{
					goto __obf_state_145_4;
				}
				goto IL_0113;
			__obf_state_145_5:
				if (((TextStyle)(textStyle)).TextMapping.TryGetValue(regionIconTag, out value))
				{
					goto __obf_state_145_2;
				}
				goto IL_0113;
			__obf_state_145_2:
				if (value.StartsWith("<color=", (StringComparison)5))
				{
					goto __obf_state_145_3;
				}
				goto IL_0113;
			__obf_state_145_default:
				color = default;
				textStyle = ((TbTextStyle)(((Tables)(CfgManager.tables)).TbTextStyle)).GetOrDefault((ETextStyle)(4));
				if (textStyle != null)
				{
					goto __obf_state_145_5;
				}
				goto IL_0113;
			__obf_state_145_4:
				return UnityEngine.ColorUtility.TryParseHtmlString((string)(value.Substring("<color=".Length, value.Length - "<color=".Length - ExprUtility.Xor((-2097817526), (-2097817525)))), out color);
			__obf_state_145_1:
				{
					return (byte)(0) != 0;
				}
			IL_0113:
				goto __obf_state_145_1;


		}
	}
}
