namespace VGame.Model
{
	[ComponentOf(typeof(Scene))]
	public class ChessCardCacheComponent : Entity, IAwake, IDestroy
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<cfg.Cultivation.CInquiryStory> <>9__10_0;

			internal int <BuildInquiryStoryIndexMap>b__10_0(cfg.Cultivation.CInquiryStory a, cfg.Cultivation.CInquiryStory b)
			{
				return ((cfg.Cultivation.CInquiryStory)(a)).ID.CompareTo(((cfg.Cultivation.CInquiryStory)(b)).ID);
			}
		}

		private Dictionary<int, string> _chessCardUnlockSourceCache = new Dictionary<int, string>();

		private Dictionary<int, string> _chessBoxUnlockSourceCache = new Dictionary<int, string>();

		private bool _isCacheInitialized;

		public void Awake()
		{
		}

		public void Destroy()
		{
			_chessCardUnlockSourceCache.Clear();
			_chessBoxUnlockSourceCache.Clear();
			_isCacheInitialized = (byte)(0) != 0;
		}

		public string GetChessCardUnlockSource(int chessId)
		{
			try
			{
				object result = default;
								goto __obf_state_1190_default;
				__obf_state_1190_0:
					((ChessCardCacheComponent)(this)).InitializeCache();
					goto IL_0033;
				__obf_state_1190_default:
					if (!_isCacheInitialized)
					{
						goto __obf_state_1190_0;
					}
					goto IL_0033;
				__obf_state_1190_3:
					{
						result = (_chessCardUnlockSourceCache.TryGetValue(chessId, out var value) ? value : string.Empty);
						goto __obf_state_1190_1;
					}
				__obf_state_1190_1:
					{
						return (string)result;
					}
				IL_0033:
					goto __obf_state_1190_3;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					Log.Warning((string)(ZString.Format((string)("[chessinfo] GetChessCardUnlockSource exception - ChessID: {0}, {1}"), (chessId), (string)(ex2.Message))));
					return string.Empty;
				}
				}
			}
		}

		public string GetChessBoxUnlockSource(int boardId)
		{
			try
			{
				object result = default;
								goto __obf_state_1191_default;
				__obf_state_1191_default:
					if (!_isCacheInitialized)
					{
						goto __obf_state_1191_1;
					}
					goto IL_0052;
				__obf_state_1191_2:
					{
						result = ((!_chessBoxUnlockSourceCache.TryGetValue(boardId, out var value)) ? string.Empty : value);
						goto __obf_state_1191_3;
					}
				__obf_state_1191_1:
					((ChessCardCacheComponent)(this)).InitializeCache();
					goto IL_0052;
				__obf_state_1191_3:
					{
						return (string)result;
					}
				IL_0052:
					goto __obf_state_1191_2;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					Log.Warning((string)(ZString.Format((string)("[chessinfo] GetChessBoxUnlockSource exception - BoardID: {0}, {1}"), (boardId), (string)(ex2.Message))));
					return string.Empty;
				}
				}
			}
		}

		private void InitializeCache()
		{
			((ChessCardCacheComponent)(this)).InitChessCardUnlockCache();
			((ChessCardCacheComponent)(this)).InitChessBoxUnlockCache();
			_isCacheInitialized = (byte)(1) != 0;
		}

		private void InitChessCardUnlockCache()
		{
			switch (0)
			{
			}
			_chessCardUnlockSourceCache.Clear();
			try
			{
				int num = 1;
				cfg.Cultivation.TbInquiryStory tbInquiryStory = default;
				cfg.Cultivation.CInquiryStory current = default;
				Text text2 = default;
				string text = default;
				int num5 = default;
				object obj2 = default;
				int num3 = default;
				object obj = default;
				cfg.Cultivation.StoreNewCard storeNewCard = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						tbInquiryStory = ((Tables)(CfgManager.tables)).TbInquiryStory;
						if (tbInquiryStory == null)
						{
							return;
						}
						break;
					case 0:
					{
						Dictionary<(int, int), int> dictionary = ChessCardCacheComponent.BuildInquiryStoryIndexMap((List<cfg.Cultivation.CInquiryStory>)(((cfg.Cultivation.TbInquiryStory)(tbInquiryStory)).DataList));
						List<cfg.Cultivation.CInquiryStory>.Enumerator enumerator = ((cfg.Cultivation.TbInquiryStory)(tbInquiryStory)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								}
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 6;
								while (true)
								{
									int num4;
									string text3;
									string text4;
									switch (num)
									{
									case 10:
									{
										if (dictionary.TryGetValue((((cfg.Cultivation.CInquiryStory)(current)).ScriptID, ((cfg.Cultivation.CInquiryStory)(current)).ID), out var value2))
										{
											num4 = value2;
											goto IL_02c0;
										}
										num = 5;
										continue;
									}
									case 4:
										text2 = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((((cfg.Cultivation.CInquiryStory)(current)).StoryTextID));
										if (text2 != null)
										{
											num = 1;
											continue;
										}
										text3 = string.Empty;
										goto IL_02b2;
									case 5:
										num4 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_02c0;
									case 7:
										if (((cfg.Cultivation.CInquiryStory)(current)).InquiryRewardList != null)
										{
											num = 9;
											continue;
										}
										break;
									case 8:
										text4 = ZString.Format((string)("【{0}】"), (string)(text));
										goto IL_02ce;
									case 0:
										text4 = ZString.Format((string)("{0:D2}【{1}】"), (num5), (string)(text));
										goto IL_02ce;
									case 12:
										text = (string)obj2;
										if (string.IsNullOrEmpty(text))
										{
											num = 2;
											continue;
										}
										goto IL_01fb;
									case 9:
										if (((cfg.Cultivation.CInquiryStory)(current)).InquiryRewardList.Count != 0)
										{
											num = 4;
											continue;
										}
										break;
									case 1:
										text3 = ((Text)(text2)).Zh;
										goto IL_02b2;
									case 3:
										num5 = num3;
										num = ((num5 > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 8);
										continue;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 7;
											continue;
										}
										break;
									case 2:
										text = ZString.Format((string)("调查剧情-{0}"), (((cfg.Cultivation.CInquiryStory)(current)).ID));
										goto IL_01fb;
									case 11:
										{
											string value = (string)obj;
											List<cfg.Cultivation.InquiryRewardBase>.Enumerator enumerator2 = ((cfg.Cultivation.CInquiryStory)(current)).InquiryRewardList.GetEnumerator();
											try
											{
												while (true)
												{
													switch (0)
													{
													default:
														if (!enumerator2.MoveNext())
														{
															break;
														}
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (((cfg.Cultivation.StoreNewCard)(storeNewCard)).CardID != null)
																{
																	num = 2;
																	continue;
																}
																break;
															default:
																storeNewCard = enumerator2.Current as cfg.Cultivation.StoreNewCard;
																if (storeNewCard != null)
																{
																	num = 0;
																	continue;
																}
																break;
															case 2:
																if (((cfg.Cultivation.StoreNewCard)(storeNewCard)).CardID.Count != 0)
																{
																	num = 3;
																	continue;
																}
																break;
															case 3:
															{
																List<int>.Enumerator enumerator3 = ((cfg.Cultivation.StoreNewCard)(storeNewCard)).CardID.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_03e2:
																		num = 1;
																		while (true)
																		{
																			switch (num)
																			{
																			case 0:
																				_chessCardUnlockSourceCache[num2] = value;
																				break;
																			case 2:
																				if (!_chessCardUnlockSourceCache.ContainsKey(num2))
																				{
																					num = 0;
																					continue;
																				}
																				break;
																			default:
																				num2 = ItemHelper.GetChessIDByItemID((enumerator3.Current));
																				if (num2 != 0)
																				{
																					num = 2;
																					continue;
																				}
																				break;
																			case 1:
																				if (!enumerator3.MoveNext())
																				{
																					goto end_IL_039e;
																				}
																				num = 3;
																				continue;
																			}
																			goto IL_03e2;
																			continue;
																			end_IL_039e:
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
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											break;
										}
										IL_02c0:
										num3 = num4;
										num = 3;
										continue;
										IL_02b2:
										obj2 = text3;
										num = 12;
										continue;
										IL_01fb:
										num = 10;
										continue;
										IL_02ce:
										obj = text4;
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
					num = 0;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.Warning((string)(ZString.Format((string)("[chessinfo] 初始化 ChessCard 解锁来源缓存异常: {0}\n{1}"), (string)(ex2.Message), (string)(ex2.StackTrace))));
			}
		}

		private void InitChessBoxUnlockCache()
		{
			switch (0)
			{
			}
			_chessBoxUnlockSourceCache.Clear();
			try
			{
				int num = 0;
				cfg.Cultivation.TbInquiryStory tbInquiryStory = default;
				Text text = default;
				cfg.Cultivation.CInquiryStory current = default;
				int num5 = default;
				int num4 = default;
				string text3 = default;
				object obj2 = default;
				object obj = default;
				int num2 = default;
				cfg.Cultivation.UnlockBoard unlockBoard = default;
				while (true)
				{
					switch (num)
					{
					default:
						tbInquiryStory = ((Tables)(CfgManager.tables)).TbInquiryStory;
						if (tbInquiryStory == null)
						{
							return;
						}
						break;
					case 1:
					{
						Dictionary<(int, int), int> dictionary = ChessCardCacheComponent.BuildInquiryStoryIndexMap((List<cfg.Cultivation.CInquiryStory>)(((cfg.Cultivation.TbInquiryStory)(tbInquiryStory)).DataList));
						List<cfg.Cultivation.CInquiryStory>.Enumerator enumerator = ((cfg.Cultivation.TbInquiryStory)(tbInquiryStory)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								}
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 5;
								while (true)
								{
									string text2;
									int num3;
									string text4;
									switch (num)
									{
									case 2:
										text2 = ((Text)(text)).Zh;
										goto IL_029d;
									case 9:
										if (((cfg.Cultivation.CInquiryStory)(current)).InquiryRewardList != null)
										{
											num = 7;
											continue;
										}
										break;
									case 3:
										num5 = num4;
										num = ((num5 <= 0) ? 10 : 1);
										continue;
									case 6:
									{
										if (dictionary.TryGetValue((((cfg.Cultivation.CInquiryStory)(current)).ScriptID, ((cfg.Cultivation.CInquiryStory)(current)).ID), out var value2))
										{
											num3 = value2;
											goto IL_02ab;
										}
										num = 4;
										continue;
									}
									case 10:
										text4 = ZString.Format((string)("【{0}】"), (string)(text3));
										goto IL_02b9;
									case 11:
										text3 = ZString.Format((string)("调查剧情-{0}"), (((cfg.Cultivation.CInquiryStory)(current)).ID));
										goto IL_01ea;
									case 1:
										text4 = ZString.Format((string)("{0:D2}【{1}】"), (num5), (string)(text3));
										goto IL_02b9;
									case 0:
										text3 = (string)obj2;
										if (string.IsNullOrEmpty(text3))
										{
											num = 11;
											continue;
										}
										goto IL_01ea;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 9;
											continue;
										}
										break;
									case 7:
										if (((cfg.Cultivation.CInquiryStory)(current)).InquiryRewardList.Count != 0)
										{
											num = 12;
											continue;
										}
										break;
									case 12:
										text = ((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((((cfg.Cultivation.CInquiryStory)(current)).StoryTextID));
										if (text == null)
										{
											text2 = string.Empty;
											goto IL_029d;
										}
										num = 2;
										continue;
									case 4:
										num3 = 0;
										goto IL_02ab;
									case 8:
										{
											string value = (string)obj;
											List<cfg.Cultivation.InquiryRewardBase>.Enumerator enumerator2 = ((cfg.Cultivation.CInquiryStory)(current)).InquiryRewardList.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0356:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 3:
															if (!_chessBoxUnlockSourceCache.ContainsKey(num2))
															{
																num = 2;
																continue;
															}
															break;
														case 2:
															_chessBoxUnlockSourceCache[num2] = value;
															break;
														default:
															unlockBoard = enumerator2.Current as cfg.Cultivation.UnlockBoard;
															if (unlockBoard != null)
															{
																num = 4;
																continue;
															}
															break;
														case 1:
															if (enumerator2.MoveNext())
															{
																num = 0;
																continue;
															}
															goto end_IL_02e6;
														case 4:
															num2 = ((cfg.Cultivation.UnlockBoard)(unlockBoard)).BoardID;
															if (num2 > 0)
															{
																num = 3;
																continue;
															}
															break;
														}
														goto IL_0356;
														continue;
														end_IL_02e6:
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
										IL_02ab:
										num4 = num3;
										num = 3;
										continue;
										IL_029d:
										obj2 = text2;
										num = 0;
										continue;
										IL_01ea:
										num = 6;
										continue;
										IL_02b9:
										obj = text4;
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
					num = 1;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.Warning((string)(ZString.Format((string)("[chessinfo] 初始化芯盒解锁来源缓存异常: {0}\n{1}"), (string)(ex2.Message), (string)(ex2.StackTrace))));
			}
		}

		private static Dictionary<(int, int), int> BuildInquiryStoryIndexMap(List<cfg.Cultivation.CInquiryStory> dataList)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, List<cfg.Cultivation.CInquiryStory>> dictionary = new Dictionary<int, List<cfg.Cultivation.CInquiryStory>>();
				List<cfg.Cultivation.CInquiryStory>.Enumerator enumerator = dataList.GetEnumerator();
				try
				{
					List<cfg.Cultivation.CInquiryStory> value = default;
					cfg.Cultivation.CInquiryStory current = default;
					while (true)
					{
						IL_005c:
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 1:
								value = new List<cfg.Cultivation.CInquiryStory>();
								dictionary[((cfg.Cultivation.CInquiryStory)(current)).ScriptID] = value;
								goto IL_00ac;
							case 4:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0036;
								}
								num = 2;
								continue;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								value.Add(current);
								break;
							case 3:
								{
									if (!dictionary.TryGetValue(((cfg.Cultivation.CInquiryStory)(current)).ScriptID, out value))
									{
										num = 1;
										continue;
									}
									goto IL_00ac;
								}
								IL_00ac:
								num = 0;
								continue;
							}
							goto IL_005c;
							continue;
							end_IL_0036:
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
					Dictionary<(int, int), int> dictionary2 = new Dictionary<(int, int), int>();
					Dictionary<int, List<cfg.Cultivation.CInquiryStory>>.Enumerator enumerator2 = dictionary.GetEnumerator();
					try
					{
						KeyValuePair<int, List<cfg.Cultivation.CInquiryStory>> current2 = default;
						int num2 = default;
						List<cfg.Cultivation.CInquiryStory> list2 = default;
						Comparison<cfg.Cultivation.CInquiryStory> comparison2 = default;
						while (true)
						{
							int num = 3;
							while (true)
							{
								List<cfg.Cultivation.CInquiryStory> list;
								Comparison<cfg.Cultivation.CInquiryStory> comparison;
								switch (num)
								{
								case 0:
								{
									cfg.Cultivation.CInquiryStory cInquiryStory = current2.Value[num2];
									dictionary2[(((cfg.Cultivation.CInquiryStory)(cInquiryStory)).ScriptID, ((cfg.Cultivation.CInquiryStory)(cInquiryStory)).ID)] = num2 + (1);
									num2 += 1;
									goto IL_0253;
								}
								case 1:
									list2.Sort(comparison2);
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0253;
								case 3:
									if (enumerator2.MoveNext())
									{
										num = 4;
										continue;
									}
									return dictionary2;
								case 2:
									break;
								case 5:
									list = list2;
									comparison = (<>c.<>9__10_0 = (cfg.Cultivation.CInquiryStory a, cfg.Cultivation.CInquiryStory b) => ((cfg.Cultivation.CInquiryStory)(a)).ID.CompareTo(((cfg.Cultivation.CInquiryStory)(b)).ID));
									goto IL_026f;
								default:
									{
										current2 = enumerator2.Current;
										list = current2.Value;
										comparison = <>c.<>9__10_0;
										if (comparison == null)
										{
											comparison2 = comparison;
											list2 = list;
											num = 5;
											continue;
										}
										goto IL_026f;
									}
									IL_026f:
									comparison2 = comparison;
									list2 = list;
									num = 1;
									continue;
									IL_0253:
									num = 2;
									continue;
								}
								if (num2 < current2.Value.Count)
								{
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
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
