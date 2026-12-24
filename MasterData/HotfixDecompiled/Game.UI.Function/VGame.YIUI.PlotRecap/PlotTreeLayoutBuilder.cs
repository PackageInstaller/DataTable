namespace VGame.YIUI.PlotRecap
{
	public static class PlotTreeLayoutBuilder
	{
		private sealed class Ctx
		{
			public List<Node> nodes;

			public Dictionary<int, List<int>> visChildren;

			public Dictionary<int, List<int>> layoutChildren;

			public Dictionary<int, int> ghostLevels = new Dictionary<int, int>();

			public PlotTreeLayoutParams p;

			public Dictionary<int, float> centerY = new Dictionary<int, float>();

			public Dictionary<int, (float up, float down)> interval = new Dictionary<int, (float, float)>();

			public Dictionary<int, Dictionary<int, (float up, float down)>> colEnv = new Dictionary<int, Dictionary<int, (float, float)>>();

			public Dictionary<int, Dictionary<int, float>> childOffset = new Dictionary<int, Dictionary<int, float>>();

			public HashSet<int> placed = new HashSet<int>();

			public HashSet<int> arranged = new HashSet<int>();
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<(string portName, int targetIndex)> <>9__26_0;

			internal int <BuildAdjacency>b__26_0((string portName, int targetIndex) a, (string portName, int targetIndex) b)
			{
				return PlotTreeLayoutBuilder.ComparePortName((string)(a.portName), (string)(b.portName));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public int alignPa;

			internal bool <BuildLayoutTree>b__0((int parent, int port) pp)
			{
				return pp.parent == alignPa;
			}
		}

		public static PlotTreeLayoutResult Build(VGame.Model.StoryTreeGraph graph, HashSet<int> unlockedStoryIds, PlotTreeLayoutParams layoutParams)
		{
			StoryTreeGraph storyTreeGraph = PlotTreeLayoutBuilder.BuildGraph((VGame.Model.StoryTreeGraph)(graph));
			HashSet<int> hashSet = PlotTreeLayoutBuilder.ResolveVisible((VGame.YIUI.PlotRecap.StoryTreeGraph)(storyTreeGraph), (HashSet<int>)(unlockedStoryIds));
			return PlotTreeLayoutBuilder.Layout((VGame.YIUI.PlotRecap.StoryTreeGraph)(storyTreeGraph), (HashSet<int>)(hashSet), (layoutParams));
		}

		public static PlotTreeLayoutResult Layout(StoryTreeGraph g, HashSet<int> visible, PlotTreeLayoutParams p)
		{
			int num = 4;
			object obj = default;
			List<Node> nodes = default;
			Dictionary<int, List<int>> dictionary = default;
			List<int> list = default;
			PlotTreeLayoutResult result = default;
			List<PlotNodeLayoutData> list2 = default;
			List<PlotEdgeData> list6 = default;
			int current = default;
			StoryRefNode storyRefNode = default;
			KeyValuePair<int, float> current2 = default;
			float num5 = default;
			float num6 = default;
			float num7 = default;
			float num8 = default;
			int num14 = default;
			Vector2 vector = default;
			Dictionary<int, List<int>> dictionary2 = default;
			int key = default;
			List<int> value = default;
			StoryRefNode storyRefNode3 = default;
			KeyValuePair<int, List<int>> current4 = default;
			int current5 = default;
			List<PlotEdgeData> list4 = default;
			ref PlotEdgeData reference2 = default;
			List<PlotEdgeData> list8 = default;
			ref PlotEdgeData reference3 = default;
			int kind = default;
			PlotEdgeData item = default;
			int num12 = default;
			StoryRefNode storyRefNode2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (obj != null && visible != null)
					{
						num = 0;
						break;
					}
					goto IL_0024;
				case 1:
					nodes = g.nodes;
					dictionary = PlotTreeLayoutBuilder.BuildVisibleChildren((VGame.YIUI.PlotRecap.StoryTreeGraph)(g), (HashSet<int>)(visible));
					list = PlotTreeLayoutBuilder.ResolveVisibleRoots((VGame.YIUI.PlotRecap.StoryTreeGraph)(g), (HashSet<int>)(visible), (Dictionary<int, List<int>>)(dictionary));
					if (list.Count == 0)
					{
						return result;
					}
					num = 3;
					break;
				default:
					list2 = new List<PlotNodeLayoutData>();
					list6 = new List<PlotEdgeData>();
					result = new PlotTreeLayoutResult
					{
						nodes = list2,
						edges = list6
					};
					obj = g?.nodes;
					num = 2;
					break;
				case 0:
					if (((HashSet<int>)(visible)).Count != 0)
					{
						num = 1;
						break;
					}
					goto IL_0024;
				case 3:
					{
						Ctx ctx = new Ctx
						{
							nodes = nodes,
							visChildren = dictionary,
							p = p
						};
						ctx.layoutChildren = PlotTreeLayoutBuilder.BuildLayoutTree((PlotTreeLayoutBuilder.Ctx)(ctx), (HashSet<int>)(visible), (Dictionary<int, List<int>>)(dictionary), (List<int>)(list));
						float num2 = 1913848805;
						List<int>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0150:
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!((HashSet<int>)(ctx.placed)).Contains((current)))
										{
											num = 2;
											continue;
										}
										break;
									case 2:
									{
										(float, float) tuple = PlotTreeLayoutBuilder.Arrange((PlotTreeLayoutBuilder.Ctx)(ctx), (current), (HashSet<int>)(new HashSet<int>()));
										float num3 = num2 - tuple.Item1;
										PlotTreeLayoutBuilder.AssignY((PlotTreeLayoutBuilder.Ctx)(ctx), (current), (num3));
										num2 = ExprUtility.Subtract((num2), (ExprUtility.Add((tuple.Item1), (tuple.Item2)) + p.branchGap));
										break;
									}
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_013b;
										}
										num = 0;
										continue;
									}
									goto IL_0150;
									continue;
									end_IL_013b:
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
							Dictionary<int, float>.Enumerator enumerator2 = ctx.centerY.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0353:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 2:
										{
											Vector2 size = PlotTreeLayoutBuilder.NodeSize((p), ((storyRefNode.IsImportant ? ((byte)1) : ((byte)0))) != 0);
											float num4 = PlotTreeLayoutBuilder.VisualOffsetY((p), ((storyRefNode.IsImportant ? ((byte)1) : ((byte)0))) != 0);
											float x = (float)storyRefNode.StoryLevel * p.columnSpacing - size.x * 1671585825;
											float y = ExprUtility.Subtract((current2.Value), (num4));
											list2.Add(new PlotNodeLayoutData
											{
												nodeIndex = current2.Key,
												storyId = storyRefNode.storyId,
												storyLevel = storyRefNode.StoryLevel,
												isImportant = storyRefNode.IsImportant,
												size = size,
												pivotToVisualOffsetY = num4,
												position = new Vector2(x, y)
											});
											break;
										}
										case 1:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_0268;
											}
											num = 0;
											continue;
										default:
											current2 = enumerator2.Current;
											storyRefNode = nodes[current2.Key] as StoryRefNode;
											if (storyRefNode != null)
											{
												num = 2;
												continue;
											}
											break;
										}
										goto IL_0353;
										continue;
										end_IL_0268:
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
								default:
									if (list2.Count > ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 1;
										break;
									}
									goto IL_062f;
								case 1:
									{
										num5 = 198212703;
										num6 = -1069793968;
										num7 = 198212703;
										num8 = -1069793968;
										List<PlotNodeLayoutData>.Enumerator enumerator3 = list2.GetEnumerator();
										try
										{
											while (true)
											{
												IL_046b:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!enumerator3.MoveNext())
														{
															goto end_IL_0441;
														}
														num = 0;
														continue;
													}
													PlotNodeLayoutData current3 = enumerator3.Current;
													float num9 = current3.size.x * 1671585825;
													float num10 = current3.size.y * 1671585825;
													num5 = Mathf.Min((num5), (current3.position.x - num9));
													num6 = Mathf.Max((num6), (ExprUtility.Add((current3.position.x), (num9))));
													num7 = Mathf.Min((num7), (ExprUtility.Subtract((current3.position.y), (num10))));
													num8 = Mathf.Max((num8), (ExprUtility.Add((current3.position.y), (num10))));
													goto IL_046b;
													continue;
													end_IL_0441:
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
										num = 0;
										goto IL_0570;
									}
									IL_062f:
									num = 2;
									goto IL_0570;
									IL_0570:
									while (true)
									{
										switch (num)
										{
										case 1:
										{
											PlotNodeLayoutData value2 = list2[num14];
											ref Vector2 position = ref value2.position;
											position = (position) - (vector);
											list2[num14] = value2;
											num14 += ExprUtility.Xor((-2097817526), (-2097817525));
											goto IL_05d6;
										}
										case 3:
											break;
										default:
											vector = new Vector2((num5 + num6) * 1671585825, (num7 + num8) * 1671585825);
											num14 = 0;
											goto IL_05d6;
										case 2:
											{
												Dictionary<int, List<int>>.Enumerator enumerator4 = dictionary.GetEnumerator();
												try
												{
													while (true)
													{
														switch (0)
														{
														}
														if (enumerator4.MoveNext())
														{
															num = 2;
															while (true)
															{
																switch (num)
																{
																case 4:
																	dictionary2.TryGetValue(key, out value);
																	goto case 3;
																case 5:
																	storyRefNode3 = nodes[key] as StoryRefNode;
																	if (storyRefNode3 != null)
																	{
																		num = 0;
																		continue;
																	}
																	break;
																case 3:
																	num = 1;
																	continue;
																default:
																	current4 = enumerator4.Current;
																	key = current4.Key;
																	if (((HashSet<int>)(ctx.placed)).Contains((key)))
																	{
																		num = 5;
																		continue;
																	}
																	break;
																case 0:
																{
																	value = null;
																	Dictionary<int, List<int>> layoutChildren = ctx.layoutChildren;
																	if (layoutChildren == null)
																	{
																		dictionary2 = layoutChildren;
																		num = 3;
																	}
																	else
																	{
																		dictionary2 = layoutChildren;
																		num = 4;
																	}
																	continue;
																}
																case 1:
																	enumerator = current4.Value.GetEnumerator();
																	try
																	{
																		while (true)
																		{
																			IL_076e:
																			num = 7;
																			while (true)
																			{
																				int num13;
																				List<PlotEdgeData> list3;
																				ref PlotEdgeData reference;
																				int num11;
																				switch (num)
																				{
																				case 9:
																					num13 = 1;
																					goto IL_08b6;
																				case 4:
																					num13 = ExprUtility.Multiply((-1691519837), (0));
																					goto IL_08b6;
																				default:
																					current5 = enumerator.Current;
																					if (((HashSet<int>)(ctx.placed)).Contains((current5)))
																					{
																						num = 10;
																						continue;
																					}
																					break;
																				case 3:
																					if (ctx.layoutChildren == null)
																					{
																						num = 9;
																					}
																					else
																					{
																						num = ((value != null) ? 8 : 4);
																					}
																					continue;
																				case 0:
																					list3 = list4;
																					reference = ref reference2;
																					num11 = 0;
																					goto IL_08e4;
																				case 8:
																					num13 = (value.Contains(current5) ? 1 : 0);
																					goto IL_08b6;
																				case 6:
																				{
																					List<PlotEdgeData> list7 = list8;
																					reference3.kind = (PlotEdgeKind)kind;
																					list7.Add(item);
																					break;
																				}
																				case 7:
																					if (enumerator.MoveNext())
																					{
																						num = 1;
																						continue;
																					}
																					goto end_IL_0730;
																				case 2:
																				{
																					bool flag = (byte)num12 != 0;
																					List<PlotEdgeData> list5 = list6;
																					item = new PlotEdgeData
																					{
																						fromStoryId = storyRefNode3.storyId,
																						toStoryId = storyRefNode2.storyId
																					};
																					if (!flag)
																					{
																						reference2 = ref item;
																						list4 = list5;
																						num = 5;
																					}
																					else
																					{
																						reference2 = ref item;
																						list4 = list5;
																						num = 0;
																					}
																					continue;
																				}
																				case 5:
																					list3 = list4;
																					reference = ref reference2;
																					num11 = 1;
																					goto IL_08e4;
																				case 10:
																					{
																						storyRefNode2 = nodes[current5] as StoryRefNode;
																						if (storyRefNode2 != null)
																						{
																							num = 3;
																							continue;
																						}
																						break;
																					}
																					IL_08b6:
																					num12 = num13;
																					num = 2;
																					continue;
																					IL_08e4:
																					kind = num11;
																					reference3 = ref reference;
																					list8 = list3;
																					num = 6;
																					continue;
																				}
																				goto IL_076e;
																				continue;
																				end_IL_0730:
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
																break;
															}
															continue;
														}
														return result;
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
											}
											IL_05d6:
											num = 3;
											continue;
										}
										if (num14 >= list2.Count)
										{
											break;
										}
										num = 1;
									}
									goto IL_062f;
								}
							}
						}
						}
					}
					IL_0024:
					return result;
				}
			}
		}

		private unsafe static Dictionary<int, List<int>> BuildLayoutTree(Ctx ctx, HashSet<int> visible, Dictionary<int, List<int>> visChildren, List<int> roots)
		{
			switch (0)
			{
			default:
			{
				List<Node> nodes = ctx.nodes;
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				HashSet<int>.Enumerator enumerator = visible.GetEnumerator();
				try
				{
					int num2 = default;
					StoryRefNode storyRefNode = default;
					while (true)
					{
						IL_009f:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
								storyRefNode = nodes[num2] as StoryRefNode;
								if (storyRefNode != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								dictionary[storyRefNode.storyId] = num2;
								break;
							case 0:
								if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									goto end_IL_003b;
								}
								num = 1;
								continue;
							}
							goto IL_009f;
							continue;
							end_IL_003b:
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
					Dictionary<int, List<(int, int)>> dictionary2 = new Dictionary<int, List<(int, int)>>();
					Dictionary<int, List<int>>.Enumerator enumerator2 = visChildren.GetEnumerator();
					try
					{
						List<(int, int)> value = default;
						int key2 = default;
						int key = default;
						List<int> value2 = default;
						int num3 = default;
						while (true)
						{
							IL_0165:
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									value = (dictionary2[key2] = new List<(int, int)>());
									break;
								case 0:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_0115;
									}
									num = 4;
									continue;
								default:
								{
									KeyValuePair<int, List<int>> current = enumerator2.Current;
									key = current.Key;
									value2 = current.Value;
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_01d5;
								}
								case 3:
									key2 = value2[num3];
									if (!dictionary2.TryGetValue(key2, out value))
									{
										num = 1;
										continue;
									}
									break;
								case 5:
									goto IL_01c5;
								case 2:
									{
										value.Add((key, num3));
										num3 += 1;
										goto IL_01d5;
									}
									IL_01d5:
									num = 5;
									continue;
								}
								num = 2;
								continue;
								IL_01c5:
								if (num3 < value2.Count)
								{
									num = 3;
									continue;
								}
								goto IL_0165;
								continue;
								end_IL_0115:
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
						HashSet<int> hashSet = new HashSet<int>(roots);
						Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
						List<(int, int)> list2 = new List<(int, int)>();
						Dictionary<int, List<(int, int)>>.Enumerator enumerator3 = dictionary2.GetEnumerator();
						try
						{
							int num8 = default;
							StoryRefNode storyRefNode2 = default;
							<>c__DisplayClass3_0 obj = default;
							int key3 = default;
							KeyValuePair<int, List<(int, int)>> current3 = default;
							List<(int, int)> value3 = default;
							bool flag = default;
							int num7 = default;
							(int, int) current2 = default;
							(int, int) current4 = default;
							int value4 = default;
							while (true)
							{
								switch (0)
								{
								default:
								{
									if (!enumerator3.MoveNext())
									{
										break;
									}
									int num = 5;
									while (true)
									{
										switch (num)
										{
										case 10:
											if (num8 < 0)
											{
												num = 1;
												continue;
											}
											goto IL_062c;
										case 9:
											if (storyRefNode2.ForceHorizontalAlign)
											{
												num = 4;
												continue;
											}
											goto IL_048e;
										case 4:
											if (storyRefNode2.AlignParentStoryId > 0)
											{
												num = 0;
												continue;
											}
											goto IL_048e;
										case 3:
											if (PlotTreeLayoutBuilder.GetLevel((PlotTreeLayoutBuilder.Ctx)(ctx), (obj.alignPa)) < PlotTreeLayoutBuilder.GetLevel((PlotTreeLayoutBuilder.Ctx)(ctx), (key3)))
											{
												goto IL_0482;
											}
											goto IL_048e;
										case 0:
											if (dictionary.TryGetValue(storyRefNode2.AlignParentStoryId, out obj.alignPa))
											{
												num = 8;
												continue;
											}
											goto IL_048e;
										case 2:
											list2.Add((obj.alignPa, key3));
											goto IL_048e;
										default:
											current3 = enumerator3.Current;
											obj = new <>c__DisplayClass3_0();
											key3 = current3.Key;
											if (!((HashSet<int>)(hashSet)).Contains((key3)))
											{
												num = 7;
												continue;
											}
											break;
										case 7:
											value3 = current3.Value;
											num8 = -1;
											storyRefNode2 = nodes[key3] as StoryRefNode;
											if (storyRefNode2 != null)
											{
												num = 9;
												continue;
											}
											goto IL_048e;
										case 6:
											num8 = obj.alignPa;
											if (!flag)
											{
												num = 2;
												continue;
											}
											goto IL_048e;
										case 8:
											flag = ((value3.FindIndex(obj.<BuildLayoutTree>b__0) < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == 0;
											if (!flag)
											{
												num = 3;
												continue;
											}
											goto IL_0482;
										case 1:
											{
												int num4 = ExprUtility.Multiply((1818923289), (1456587991));
												int num5 = 2147483647;
												int num6 = 2147483647;
												List<(int, int)>.Enumerator enumerator4 = value3.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0520:
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 5:
																num4 = num7;
																num5 = current2.Item2;
																(num6, _) = current2;
																break;
															case 4:
																if (current2.Item2 < num5)
																{
																	goto IL_055e;
																}
																goto IL_05ae;
															case 6:
																if (current2.Item2 == num5)
																{
																	num = 3;
																	continue;
																}
																break;
															case 1:
																if (enumerator4.MoveNext())
																{
																	num = 7;
																	continue;
																}
																goto end_IL_04df;
															case 0:
																if (num7 == num4)
																{
																	num = 6;
																	continue;
																}
																break;
															default:
																current2 = enumerator4.Current;
																num7 = PlotTreeLayoutBuilder.GetLevel((PlotTreeLayoutBuilder.Ctx)(ctx), (current2.Item1));
																if (num7 >= num4)
																{
																	num = 2;
																	continue;
																}
																goto IL_055e;
															case 3:
																if (current2.Item1 >= num6)
																{
																	break;
																}
																goto IL_055e;
															case 2:
																{
																	if (num7 == num4)
																	{
																		num = 4;
																		continue;
																	}
																	goto IL_05ae;
																}
																IL_05ae:
																num = 0;
																continue;
																IL_055e:
																num = 5;
																continue;
															}
															goto IL_0520;
															continue;
															end_IL_04df:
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
												num8 = num6;
												goto IL_062c;
											}
											IL_0482:
											num = 6;
											continue;
											IL_062c:
											switch (0)
											{
											default:
											{
												dictionary3[key3] = num8;
												int num9 = PlotTreeLayoutBuilder.GetLevel((PlotTreeLayoutBuilder.Ctx)(ctx), (key3));
												List<(int, int)>.Enumerator enumerator4 = value3.GetEnumerator();
												try
												{
													while (true)
													{
														IL_071f:
														num = 3;
														while (true)
														{
															switch (num)
															{
															case 2:
																ctx.ghostLevels[current4.Item1] = Mathf.Max((value4), (num9));
																break;
															case 1:
																num = ((!ctx.ghostLevels.TryGetValue(current4.Item1, out value4)) ? 0 : 2);
																continue;
															case 0:
																ctx.ghostLevels[current4.Item1] = num9;
																break;
															default:
																current4 = enumerator4.Current;
																if (current4.Item1 != num8)
																{
																	num = 1;
																	continue;
																}
																break;
															case 3:
																if (enumerator4.MoveNext())
																{
																	num = 4;
																	continue;
																}
																goto end_IL_0664;
															}
															goto IL_071f;
															continue;
															end_IL_0664:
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
												break;
											}
											}
											break;
											IL_048e:
											num = 10;
											continue;
										}
										break;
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
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
						{
							Dictionary<int, List<int>> dictionary4 = new Dictionary<int, List<int>>();
							enumerator2 = visChildren.GetEnumerator();
							try
							{
								List<int> value6 = default;
								int current6 = default;
								int value5 = default;
								while (true)
								{
									switch (0)
									{
									default:
									{
										if (!enumerator2.MoveNext())
										{
											break;
										}
										switch (0)
										{
										}
										KeyValuePair<int, List<int>> current5 = enumerator2.Current;
										int key4 = current5.Key;
										List<int>.Enumerator enumerator5 = current5.Value.GetEnumerator();
										try
										{
											while (true)
											{
												IL_08d4:
												int num = 5;
												while (true)
												{
													switch (num)
													{
													case 5:
														if (!enumerator5.MoveNext())
														{
															goto end_IL_082b;
														}
														num = 4;
														continue;
													case 0:
														value6.Add(current6);
														break;
													case 1:
														if (!dictionary4.TryGetValue(key4, out value6))
														{
															num = 3;
															continue;
														}
														goto IL_0867;
													case 3:
														value6 = (dictionary4[key4] = new List<int>());
														goto IL_0867;
													default:
														current6 = enumerator5.Current;
														if (dictionary3.TryGetValue(current6, out value5))
														{
															num = 2;
															continue;
														}
														break;
													case 2:
														{
															if (value5 == key4)
															{
																num = 1;
																continue;
															}
															break;
														}
														IL_0867:
														num = 0;
														continue;
													}
													goto IL_08d4;
													continue;
													end_IL_082b:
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							switch (0)
							{
							default:
							{
								List<(int, int)>.Enumerator enumerator6 = list2.GetEnumerator();
								try
								{
									List<int> value7 = default;
									int key5 = default;
									int item = default;
									while (true)
									{
										int num = 3;
										while (true)
										{
											switch (num)
											{
											case 1:
												value7 = (dictionary4[key5] = new List<int>());
												goto IL_0a04;
											default:
												(key5, item) = enumerator6.Current;
												if (!dictionary4.TryGetValue(key5, out value7))
												{
													num = 1;
													continue;
												}
												goto IL_0a04;
											case 3:
												if (enumerator6.MoveNext())
												{
													num = 2;
													continue;
												}
												return dictionary4;
											case 0:
												break;
												IL_0a04:
												num = 0;
												continue;
											}
											break;
										}
										value7.Insert(value7.Count / 2, item);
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
		}

		private static (float up, float down) Arrange(Ctx ctx, int node, HashSet<int> walking)
		{
			int num = 9;
			Dictionary<int, (float, float)> dictionary6 = default;
			List<int> list = default;
			int num14 = default;
			int num5 = default;
			float num13 = default;
			Dictionary<int, (float, float)> dictionary5 = default;
			float branchGap = default;
			Dictionary<int, (float, float)> dictionary2 = default;
			int value = default;
			float num2 = default;
			float num4 = default;
			float num3 = default;
			float num18 = default;
			Dictionary<int, float> dictionary = default;
			int num11 = default;
			Dictionary<int, (float, float)> dictionary8 = default;
			Dictionary<int, (float, float)> dictionary7 = default;
			int num16 = default;
			float[] array = default;
			int num6 = default;
			float num7 = default;
			Dictionary<int, (float, float)> dictionary3 = default;
			Dictionary<int, (float, float)> dictionary4 = default;
			float num8 = default;
			float num22 = default;
			float num24 = default;
			int count = default;
			int num29 = default;
			int num10 = default;
			float num27 = default;
			int num9 = default;
			(float, float)[] array2 = default;
			float num21 = default;
			int num15 = default;
			int num19 = default;
			float branchGap2 = default;
			float num20 = default;
			float num23 = default;
			float num32 = default;
			(float, float) value5 = default;
			float num26 = default;
			while (true)
			{
				float num17;
				float num31;
				float item;
				switch (num)
				{
				case 11:
					dictionary6 = PlotTreeLayoutBuilder.PathFilledEnv((PlotTreeLayoutBuilder.Ctx)(ctx), (list[num14]), (Dictionary<int, (float up, float down)>)(ctx.colEnv[list[num14]]), (num5));
					num13 = PlotTreeLayoutBuilder.RequiredYBelow((Dictionary<int, (float up, float down)>)(dictionary5), (Dictionary<int, (float up, float down)>)(dictionary6), (branchGap));
					if (float.IsPositiveInfinity(num13))
					{
						num = 48;
						break;
					}
					goto IL_0865;
				case 13:
				{
					PlotTreeLayoutBuilder.GhostFilledEnv((PlotTreeLayoutBuilder.Ctx)(ctx), (Dictionary<int, (float up, float down)>)(dictionary2), (num5), (value));
					(float, float) tuple6 = PlotTreeLayoutBuilder.EnvExtent((Dictionary<int, (float up, float down)>)(dictionary2));
					num2 = tuple6.Item1;
					num3 = tuple6.Item2;
					num2 = Mathf.Max((num2), (num4));
					num3 = Mathf.Max((num3), (num4));
					goto IL_0a61;
				}
				case 26:
				{
					float num30 = num18;
					dictionary[list[num11]] = num30;
					PlotTreeLayoutBuilder.MergeColEnv((Dictionary<int, (float up, float down)>)(dictionary8), (Dictionary<int, (float up, float down)>)(dictionary7), (num30));
					num11 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0b96;
				}
				case 44:
					num = ((num16 >= list.Count) ? 8 : 34);
					break;
				case 45:
				{
					float num12 = num13;
					dictionary[list[num14]] = num12;
					PlotTreeLayoutBuilder.MergeColEnv((Dictionary<int, (float up, float down)>)(dictionary5), (Dictionary<int, (float up, float down)>)(dictionary6), (num12));
					num14 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0ab8;
				}
				case 36:
					array[num6] = num7;
					PlotTreeLayoutBuilder.MergeColEnv((Dictionary<int, (float up, float down)>)(dictionary3), (Dictionary<int, (float up, float down)>)(dictionary4), (num7));
					num8 = num7;
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0736;
				case 33:
				{
					(float, float) tuple5 = PlotTreeLayoutBuilder.EnvExtent((Dictionary<int, (float up, float down)>)(dictionary3));
					float item2 = tuple5.Item1;
					float item3 = tuple5.Item2;
					num22 = item2;
					num24 = 0f - item3;
					count = list.Count;
					num = ((count % 2 != (1)) ? 39 : 5);
					break;
				}
				case 40:
					num29 = list[num10];
					dictionary[num29] = 1913848805;
					PlotTreeLayoutBuilder.MergeColEnv((Dictionary<int, (float up, float down)>)(dictionary2), (Dictionary<int, (float up, float down)>)(ctx.colEnv[num29]), (1913848805));
					num27 = PlotTreeLayoutBuilder.NodeVisualHeight((PlotTreeLayoutBuilder.Ctx)(ctx), (num29)) * 1671585825;
					branchGap = ctx.p.branchGap;
					dictionary8 = PlotTreeLayoutBuilder.CloneEnv((Dictionary<int, (float up, float down)>)(ctx.colEnv[num29]));
					PlotTreeLayoutBuilder.MergeColEnv((Dictionary<int, (float up, float down)>)(dictionary8), (Dictionary<int, (float up, float down)>)(new Dictionary<int, (float, float)> { [num5] = (num4, num4) }), (1913848805));
					num11 = ExprUtility.Subtract((num10), (1));
					goto IL_0b96;
				case 3:
					num = ((num9 >= list.Count) ? 46 : 17);
					break;
				case 29:
					array2 = new (float, float)[list.Count];
					num16 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0a55;
				case 38:
					dictionary5 = PlotTreeLayoutBuilder.CloneEnv((Dictionary<int, (float up, float down)>)(ctx.colEnv[num29]));
					PlotTreeLayoutBuilder.MergeColEnv((Dictionary<int, (float up, float down)>)(dictionary5), (Dictionary<int, (float up, float down)>)(new Dictionary<int, (float, float)> { [num5] = (num4, num4) }), (1913848805));
					num14 = ExprUtility.Add((num10), (1));
					goto IL_0ab8;
				case 1:
					num7 = num21;
					goto IL_039a;
				case 48:
				{
					int key = PlotTreeLayoutBuilder.GetLevel((PlotTreeLayoutBuilder.Ctx)(ctx), (list[num14]));
					if (!dictionary6.TryGetValue(key, out var value2))
					{
						num = 23;
						break;
					}
					(num17, _) = value2;
					goto IL_0c4a;
				}
				case 10:
					num = ((num15 >= list.Count) ? 7 : 21);
					break;
				case 35:
					if (ctx.ghostLevels.TryGetValue(node, out value))
					{
						num = 13;
						break;
					}
					goto IL_0a61;
				case 14:
					dictionary4 = PlotTreeLayoutBuilder.PathFilledEnv((PlotTreeLayoutBuilder.Ctx)(ctx), (list[num6]), (Dictionary<int, (float up, float down)>)(ctx.colEnv[list[num6]]), (num5));
					num = ((num6 == 0) ? 41 : 12);
					break;
				case 0:
				{
					Dictionary<int, (float, float)> dictionary10 = PlotTreeLayoutBuilder.PathFilledEnv((PlotTreeLayoutBuilder.Ctx)(ctx), (list[num19]), (Dictionary<int, (float up, float down)>)(ctx.colEnv[list[num19]]), (num5));
					PlotTreeLayoutBuilder.MergeColEnv((Dictionary<int, (float up, float down)>)(dictionary2), (Dictionary<int, (float up, float down)>)(dictionary10), (dictionary[list[num19]]));
					num19 += 1;
					goto IL_0889;
				}
				case 19:
					branchGap2 = ctx.p.branchGap;
					array = new float[list.Count];
					dictionary3 = new Dictionary<int, (float, float)>();
					num8 = 1913848805;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0736;
				case 5:
					num31 = array[count / 2];
					goto IL_0c66;
				case 42:
				{
					float num33 = num20;
					num13 = 0f - (num27 + branchGap + num33);
					goto IL_0865;
				}
				default:
					if (((HashSet<int>)(ctx.arranged)).Contains((node)))
					{
						num = 37;
						break;
					}
					goto IL_0ba2;
				case 8:
					num10 = PlotTreeLayoutBuilder.FindForceAlignChild((PlotTreeLayoutBuilder.Ctx)(ctx), (node), (List<int>)(list));
					dictionary2 = new Dictionary<int, (float, float)> { [num5] = (num4, num4) };
					num = ((num10 >= 0) ? 40 : 19);
					break;
				case 22:
					num23 = num32;
					num15 = 0;
					goto IL_07f7;
				case 2:
					num = ((num6 < list.Count) ? 14 : 33);
					break;
				case 39:
					num31 = ExprUtility.Multiply((array[ExprUtility.Subtract((count / 2), (ExprUtility.Xor((-2097817526), (-2097817525))))] + array[ExprUtility.Divide((count), (2))]), (1671585825));
					goto IL_0c66;
				case 46:
					(num2, num3) = PlotTreeLayoutBuilder.EnvExtent((Dictionary<int, (float up, float down)>)(dictionary2));
					goto IL_0aeb;
				case 20:
				{
					((HashSet<int>)(walking)).Remove((node));
					(float, float) tuple3 = (num4, num4);
					ctx.interval[node] = tuple3;
					ctx.childOffset[node] = dictionary;
					ctx.colEnv[node] = new Dictionary<int, (float, float)> { [num5] = (num4, num4) };
					((HashSet<int>)(ctx.arranged)).Add((node));
					return tuple3;
				}
				case 4:
					num2 = Mathf.Max((num2), (num4));
					num3 = Mathf.Max((num3), (num4));
					num = (dictionary2.TryGetValue(num5, out value5) ? 43 : 32);
					break;
				case 34:
					array2[num16] = PlotTreeLayoutBuilder.Arrange((PlotTreeLayoutBuilder.Ctx)(ctx), (list[num16]), (HashSet<int>)(walking));
					num16 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0a55;
				case 25:
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01f3;
				case 12:
				{
					float num28 = PlotTreeLayoutBuilder.RequiredYBelow((Dictionary<int, (float up, float down)>)(dictionary3), (Dictionary<int, (float up, float down)>)(dictionary4), (branchGap2));
					num21 = ((!float.IsPositiveInfinity(num28)) ? num28 : num8);
					num = 1;
					break;
				}
				case 16:
					item = array2[num11].Item2;
					goto IL_0c3c;
				case 21:
					dictionary[list[num15]] = array[num15] - num23;
					num15 = ExprUtility.Add((num15), (1));
					goto IL_07f7;
				case 15:
					if (ctx.ghostLevels != null)
					{
						num = 35;
						break;
					}
					goto IL_0a61;
				case 47:
				{
					float num25 = num26;
					num18 = ExprUtility.Add((num27), (branchGap)) + num25;
					goto IL_08c8;
				}
				case 7:
					num2 = num22 - num23;
					num3 = ExprUtility.Subtract((num23), (num24));
					num19 = 0;
					goto IL_0889;
				case 43:
					dictionary2[num5] = (Mathf.Max((value5.Item1), (num4)), Mathf.Max((value5.Item2), (num4)));
					goto IL_04dd;
				case 37:
				{
					if (ctx.interval.TryGetValue(node, out (float, float) value4))
					{
						return value4;
					}
					goto IL_0ba2;
				}
				case 27:
					if (num19 < list.Count)
					{
						num = 0;
						break;
					}
					goto IL_0aeb;
				case 41:
					num7 = 1913848805;
					goto IL_039a;
				case 49:
				{
					int key2 = PlotTreeLayoutBuilder.GetLevel((PlotTreeLayoutBuilder.Ctx)(ctx), (list[num11]));
					if (!dictionary7.TryGetValue(key2, out var value3))
					{
						num = 16;
						break;
					}
					item = value3.Item2;
					goto IL_0c3c;
				}
				case 32:
					dictionary2[num5] = (num4, num4);
					goto IL_04dd;
				case 31:
				{
					Dictionary<int, (float, float)> dictionary9 = PlotTreeLayoutBuilder.PathFilledEnv((PlotTreeLayoutBuilder.Ctx)(ctx), (list[num9]), (Dictionary<int, (float up, float down)>)(ctx.colEnv[list[num9]]), (num5));
					PlotTreeLayoutBuilder.MergeColEnv((Dictionary<int, (float up, float down)>)(dictionary2), (Dictionary<int, (float up, float down)>)(dictionary9), (dictionary[list[num9]]));
					goto IL_09ce;
				}
				case 30:
					num9 = ExprUtility.Add((num9), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01f3;
				case 24:
					dictionary7 = PlotTreeLayoutBuilder.PathFilledEnv((PlotTreeLayoutBuilder.Ctx)(ctx), (list[num11]), (Dictionary<int, (float up, float down)>)(ctx.colEnv[list[num11]]), (num5));
					num18 = PlotTreeLayoutBuilder.RequiredYAbove((Dictionary<int, (float up, float down)>)(dictionary8), (Dictionary<int, (float up, float down)>)(dictionary7), (branchGap));
					if (float.IsNegativeInfinity(num18))
					{
						num = 49;
						break;
					}
					goto IL_08c8;
				case 23:
					num17 = array2[num14].Item1;
					goto IL_0c4a;
				case 6:
					num = ((num14 >= list.Count) ? 25 : 11);
					break;
				case 28:
					num = ((num11 < ExprUtility.Multiply((-1691519837), (0))) ? 38 : 24);
					break;
				case 17:
					if (num9 != num10)
					{
						num = 31;
						break;
					}
					goto IL_09ce;
				case 18:
					num4 = PlotTreeLayoutBuilder.NodeVisualHeight((PlotTreeLayoutBuilder.Ctx)(ctx), (node)) * 1671585825;
					((HashSet<int>)(walking)).Add((node));
					list = PlotTreeLayoutBuilder.RealChildren((PlotTreeLayoutBuilder.Ctx)(ctx), (node), (HashSet<int>)(walking));
					dictionary = new Dictionary<int, float>();
					num5 = PlotTreeLayoutBuilder.GetLevel((PlotTreeLayoutBuilder.Ctx)(ctx), (node));
					num = ((list.Count != 0) ? 29 : 20);
					break;
				case 50:
					{
						((HashSet<int>)(walking)).Remove((node));
						(float, float) tuple = (num2, num3);
						ctx.interval[node] = tuple;
						ctx.childOffset[node] = dictionary;
						ctx.colEnv[node] = dictionary2;
						((HashSet<int>)(ctx.arranged)).Add((node));
						return tuple;
					}
					IL_0736:
					num = 2;
					break;
					IL_0ab8:
					num = 6;
					break;
					IL_09ce:
					num = 30;
					break;
					IL_0865:
					num = 45;
					break;
					IL_0c4a:
					num20 = num17;
					num = 42;
					break;
					IL_04dd:
					num = 15;
					break;
					IL_08c8:
					num = 26;
					break;
					IL_039a:
					num = 36;
					break;
					IL_0c3c:
					num26 = item;
					num = 47;
					break;
					IL_0a55:
					num = 44;
					break;
					IL_01f3:
					num = 3;
					break;
					IL_0aeb:
					num = 4;
					break;
					IL_0b96:
					num = 28;
					break;
					IL_07f7:
					num = 10;
					break;
					IL_0a61:
					num = 50;
					break;
					IL_0ba2:
					num = 18;
					break;
					IL_0c66:
					num32 = num31;
					num = 22;
					break;
					IL_0889:
					num = 27;
					break;
				}
			}
		}

		private static void AssignY(Ctx ctx, int node, float absY)
		{
			int num = 1;
			Dictionary<int, float> value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					ctx.centerY[node] = absY;
					if (ctx.childOffset.TryGetValue(node, out value))
					{
						num = 0;
						break;
					}
					return;
				default:
					if (!((HashSet<int>)(ctx.placed)).Add((node)))
					{
						return;
					}
					num = 2;
					break;
				case 0:
				{
					Dictionary<int, float>.Enumerator enumerator = value.GetEnumerator();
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
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							KeyValuePair<int, float> current = enumerator.Current;
							PlotTreeLayoutBuilder.AssignY((PlotTreeLayoutBuilder.Ctx)(ctx), (current.Key), (absY + current.Value));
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
		}

		private static int FindForceAlignChild(Ctx ctx, int parentNode, List<int> children)
		{
			int num = 12;
			StoryRefNode storyRefNode = default;
			int num4 = default;
			Func<int, bool> forceHorizontalAlignGetter = default;
			int num5 = default;
			int num6 = default;
			int num3 = default;
			int num2 = default;
			int num7 = default;
			int current = default;
			List<int> value = default;
			while (true)
			{
				int num8;
				bool flag;
				switch (num)
				{
				case 0:
					storyRefNode = ctx.nodes[children[num4]] as StoryRefNode;
					if (storyRefNode != null)
					{
						num = ((forceHorizontalAlignGetter != null) ? 15 : 10);
						break;
					}
					goto IL_01ca;
				default:
					forceHorizontalAlignGetter = ctx.p.forceHorizontalAlignGetter;
					if (!(ctx.nodes[parentNode] is StoryRefNode storyRefNode2))
					{
						num = 13;
						break;
					}
					num8 = storyRefNode2.storyId;
					goto IL_0257;
				case 6:
					if (storyRefNode.AlignParentStoryId > 0)
					{
						num = 4;
						break;
					}
					goto IL_01fc;
				case 9:
					if (num5 != 0)
					{
						num = 6;
						break;
					}
					goto IL_01ca;
				case 4:
					if (storyRefNode.AlignParentStoryId == num6)
					{
						return num4;
					}
					goto IL_01fc;
				case 10:
					flag = storyRefNode.ForceHorizontalAlign;
					goto IL_0265;
				case 7:
					if (num3 < 0)
					{
						num = 8;
						break;
					}
					return num3;
				case 13:
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0257;
				case 14:
					num = ((num4 >= children.Count) ? 7 : 0);
					break;
				case 8:
					num2 = 0;
					goto IL_036c;
				case 11:
					num6 = num7;
					num3 = -1;
					num4 = 0;
					goto IL_00dd;
				case 5:
					if (storyRefNode.AlignParentStoryId == 0)
					{
						num = 3;
						break;
					}
					goto IL_01ca;
				case 15:
					flag = forceHorizontalAlignGetter(storyRefNode.storyId);
					goto IL_0265;
				case 2:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00dd;
				case 3:
					if (num3 < 0)
					{
						num3 = num4;
					}
					goto IL_01ca;
				case 1:
					{
						List<int>.Enumerator enumerator = children.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02be:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 3:
										return num2;
									case 2:
										if (ctx.visChildren.TryGetValue(current, out value))
										{
											num = 0;
											continue;
										}
										break;
									case 4:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0284;
										}
										num = 1;
										continue;
									default:
										current = enumerator.Current;
										if (current != children[num2])
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (value.Contains(children[num2]))
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_02be;
									continue;
									end_IL_0284:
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
						goto IL_035b;
					}
					IL_0265:
					num5 = (flag ? 1 : 0);
					num = 9;
					break;
					IL_00dd:
					num = 14;
					break;
					IL_036c:
					num = 1;
					goto IL_035b;
					IL_035b:
					switch (num)
					{
					case 1:
						goto IL_039f;
					}
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_036c;
					IL_039f:
					if (num2 < children.Count)
					{
						num = 1;
						break;
					}
					return -1;
					IL_01ca:
					num = 2;
					break;
					IL_0257:
					num7 = num8;
					num = 11;
					break;
					IL_01fc:
					num = 5;
					break;
				}
			}
		}

		private static int GetLevel(Ctx ctx, int node)
		{
			int num = 2;
			StoryRefNode storyRefNode = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return storyRefNode.StoryLevel;
				}
				storyRefNode = ctx.nodes[node] as StoryRefNode;
				num = ((storyRefNode != null) ? 0 : 1);
			}
		}

		private static Dictionary<int, (float up, float down)> CloneEnv(Dictionary<int, (float up, float down)> src)
		{
			return new Dictionary<int, (float, float)>(src);
		}

		private static void MergeColEnv(Dictionary<int, (float up, float down)> dst, Dictionary<int, (float up, float down)> childEnv, float childOffset)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, (float, float)>.Enumerator enumerator = childEnv.GetEnumerator();
				try
				{
					int key = default;
					(float, float) value = default;
					float num2 = default;
					float num3 = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								dst[key] = (Mathf.Max((value.Item1), (num2)), Mathf.Max((value.Item2), (num3)));
								break;
							default:
							{
								KeyValuePair<int, (float, float)> current = enumerator.Current;
								key = current.Key;
								num2 = childOffset + current.Value.Item1;
								num3 = 0f - childOffset + current.Value.Item2;
								num = (dst.TryGetValue(key, out value) ? 2 : 1);
								continue;
							}
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 1:
								dst[key] = (num2, num3);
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

		private static (float up, float down) EnvExtent(Dictionary<int, (float up, float down)> env)
		{
			switch (0)
			{
			default:
			{
				float num = 1913848805;
				float num2 = 1913848805;
				Dictionary<int, (float, float)>.Enumerator enumerator = env.GetEnumerator();
				try
				{
					KeyValuePair<int, (float, float)> current = default;
					while (true)
					{
						IL_00cf:
						int num3 = 0;
						while (true)
						{
							switch (num3)
							{
							default:
								current = enumerator.Current;
								if (current.Value.Item1 > num)
								{
									num3 = 1;
									continue;
								}
								goto IL_005f;
							case 4:
								num2 = current.Value.Item2;
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num3 = 2;
									continue;
								}
								goto end_IL_0039;
							case 3:
								if (current.Value.Item2 > num2)
								{
									num3 = 4;
									continue;
								}
								break;
							case 1:
								{
									num = current.Value.Item1;
									goto IL_005f;
								}
								IL_005f:
								num3 = 3;
								continue;
							}
							goto IL_00cf;
							continue;
							end_IL_0039:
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
					_ => (up: num, down: num2), 
				};
			}
			}
		}

		private static float RequiredYAbove(Dictionary<int, (float up, float down)> accEnv, Dictionary<int, (float up, float down)> branchEnv, float gap)
		{
			switch (0)
			{
			default:
			{
				float num = 338362722;
				Dictionary<int, (float, float)>.Enumerator enumerator = branchEnv.GetEnumerator();
				try
				{
					(float, float) value = default;
					KeyValuePair<int, (float, float)> current = default;
					while (true)
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 2:
							{
								float num3 = ExprUtility.Add((value.Item1 + gap), (current.Value.Item2));
								if (num3 > num)
								{
									num = num3;
								}
								break;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num2 = 1;
									continue;
								}
								return num;
							default:
								current = enumerator.Current;
								if (accEnv.TryGetValue(current.Key, out value))
								{
									num2 = 2;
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

		private static float RequiredYBelow(Dictionary<int, (float up, float down)> accEnv, Dictionary<int, (float up, float down)> branchEnv, float gap)
		{
			switch (0)
			{
			default:
			{
				float num = 1745069271;
				Dictionary<int, (float, float)>.Enumerator enumerator = branchEnv.GetEnumerator();
				try
				{
					(float, float) value = default;
					KeyValuePair<int, (float, float)> current = default;
					while (true)
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
							{
								float num3 = 0f - (ExprUtility.Add((value.Item2), (gap)) + current.Value.Item1);
								if (num3 < num)
								{
									num = num3;
								}
								break;
							}
							default:
								current = enumerator.Current;
								if (accEnv.TryGetValue(current.Key, out value))
								{
									num2 = 0;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num2 = 2;
									continue;
								}
								return num;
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

		private static Dictionary<int, (float up, float down)> PathFilledEnv(Ctx ctx, int branchNode, Dictionary<int, (float up, float down)> branchEnv, int selfLevel)
		{
			int num = 4;
			Dictionary<int, (float, float)> dictionary = default;
			float num3 = default;
			int num4 = default;
			int num2 = default;
			(float, float) value = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					dictionary = new Dictionary<int, (float, float)>(branchEnv);
					int num5 = PlotTreeLayoutBuilder.GetLevel((PlotTreeLayoutBuilder.Ctx)(ctx), (branchNode));
					num3 = PlotTreeLayoutBuilder.NodeVisualHeight((PlotTreeLayoutBuilder.Ctx)(ctx), (branchNode)) * 1671585825;
					int num6 = Mathf.Min((selfLevel), (num5));
					num4 = Mathf.Max((selfLevel), (num5));
					num2 = ExprUtility.Add((num6), (1));
					goto IL_00cc;
				}
				case 2:
					dictionary[num2] = (Mathf.Max((value.Item1), (num3)), Mathf.Max((value.Item2), (num3)));
					goto IL_00f0;
				case 1:
					dictionary[num2] = (num3, num3);
					goto IL_00f0;
				case 5:
					if (num2 < num4)
					{
						num = 0;
						break;
					}
					return dictionary;
				case 0:
					num = ((!dictionary.TryGetValue(num2, out value)) ? 1 : 2);
					break;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_00cc;
					}
					IL_00f0:
					num = 3;
					break;
					IL_00cc:
					num = 5;
					break;
				}
			}
		}

		private static void GhostFilledEnv(Ctx ctx, Dictionary<int, (float up, float down)> env, int selfLevel, int ghostLevel)
		{
			int num = 2;
			int num2 = default;
			(float, float) value = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!env.TryGetValue(num2, out value)) ? 4 : 3);
					continue;
				case 6:
					if (num2 <= ghostLevel)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					env[num2] = (num3, num3);
					goto IL_0064;
				case 3:
					env[num2] = (Mathf.Max((value.Item1), (num3)), Mathf.Max((value.Item2), (num3)));
					goto IL_0064;
				case 0:
					num3 = ExprUtility.Multiply((Mathf.Max((ctx.p.imageNodeSize.y), (ctx.p.textNodeSize.y))), (1671585825));
					num2 = selfLevel + ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					break;
				default:
					{
						if (ghostLevel <= selfLevel)
						{
							return;
						}
						num = 0;
						continue;
					}
					IL_0064:
					num = 1;
					continue;
				}
				num = 6;
			}
		}

		private unsafe static Dictionary<int, List<int>> BuildVisibleChildren(StoryTreeGraph g, HashSet<int> visible)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
				HashSet<int>.Enumerator enumerator = visible.GetEnumerator();
				try
				{
					int key = default;
					List<int> list = default;
					List<int> value = default;
					List<int> list3 = default;
					int current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								dictionary[key] = list;
								break;
							case 0:
								{
									if (((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 0;
										while (true)
										{
											switch (num)
											{
											default:
												key = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
												if (g.storyChildren.TryGetValue(key, out value))
												{
													goto IL_0049;
												}
												break;
											case 1:
											{
												list = null;
												List<int>.Enumerator enumerator2 = value.GetEnumerator();
												try
												{
													while (true)
													{
														IL_00d4:
														num = 0;
														while (true)
														{
															List<int> list2;
															switch (num)
															{
															case 1:
																list3.Add(current);
																break;
															case 4:
																list2 = list;
																if (list2 == null)
																{
																	list3 = list2;
																	num = 2;
																	continue;
																}
																goto IL_011d;
															case 0:
																if (enumerator2.MoveNext())
																{
																	num = 3;
																	continue;
																}
																goto end_IL_0091;
															default:
																current = enumerator2.Current;
																if (((HashSet<int>)(visible)).Contains((current)))
																{
																	num = 4;
																	continue;
																}
																break;
															case 2:
																{
																	list2 = (list = new List<int>());
																	goto IL_011d;
																}
																IL_011d:
																list3 = list2;
																num = 1;
																continue;
															}
															goto IL_00d4;
															continue;
															end_IL_0091:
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
												if (list == null)
												{
													break;
												}
												goto end_IL_0033;
											}
											}
											goto end_IL_0163;
											IL_0049:
											num = 1;
											continue;
											end_IL_0033:
											break;
										}
										goto IL_018c;
									}
									return dictionary;
								}
								end_IL_0163:
								break;
							}
							break;
							IL_018c:
							num = 1;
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

		private unsafe static List<int> ResolveVisibleRoots(StoryTreeGraph g, HashSet<int> visible, Dictionary<int, List<int>> visChildren)
		{
			switch (0)
			{
			default:
			{
				HashSet<int> hashSet = new HashSet<int>();
				Dictionary<int, List<int>>.Enumerator enumerator = visChildren.GetEnumerator();
				int num;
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
							List<int>.Enumerator enumerator2 = enumerator.Current.Value.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00a4:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_006d;
											}
											num = 1;
											continue;
										}
										int current = enumerator2.Current;
										((HashSet<int>)(hashSet)).Add((current));
										goto IL_00a4;
										continue;
										end_IL_006d:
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
				num = 1;
				List<int> list = default;
				int current2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						list = new List<int>();
						if (g.roots != null)
						{
							goto IL_015c;
						}
						break;
					case 0:
					{
						List<int>.Enumerator enumerator2 = g.roots.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01ae:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!list.Contains(current2))
										{
											num = 0;
											continue;
										}
										break;
									case 3:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_0191;
										}
										num = 4;
										continue;
									case 2:
										if (!((HashSet<int>)(hashSet)).Contains((current2)))
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										list.Add(current2);
										break;
									default:
										current2 = enumerator2.Current;
										if (((HashSet<int>)(visible)).Contains((current2)))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_01ae;
									continue;
									end_IL_0191:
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
					IL_015c:
					num = 0;
				}
				num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
						{
							return list;
						}
						break;
					case 0:
					{
						HashSet<int>.Enumerator enumerator3 = visible.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0319:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator3)))->Current;
										if (!((HashSet<int>)(hashSet)).Contains((num2)))
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (!((HashSet<int>.Enumerator*)((nint)(&enumerator3)))->MoveNext())
										{
											goto end_IL_02b7;
										}
										num = 1;
										continue;
									case 2:
										list.Add(num2);
										break;
									}
									goto IL_0319;
									continue;
									end_IL_02b7:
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
							list.Sort();
							return list;
						}
					}
					}
					num = 0;
				}
			}
			}
		}

		private static List<int> RealChildren(Ctx ctx, int node, HashSet<int> walking)
		{
			int num = 1;
			Dictionary<int, List<int>> dictionary2 = default;
			List<int> value = default;
			List<int> list = default;
			int current = default;
			while (true)
			{
				Dictionary<int, List<int>> dictionary;
				switch (num)
				{
				case 3:
					if (dictionary2.TryGetValue(node, out value))
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					dictionary = ctx.visChildren;
					goto IL_006a;
				default:
					list = new List<int>();
					dictionary = ctx.layoutChildren;
					if (dictionary == null)
					{
						dictionary2 = dictionary;
						num = 0;
						continue;
					}
					goto IL_006a;
				case 2:
					{
						List<int>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00da:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										list.Add(current);
										break;
									default:
										current = enumerator.Current;
										if (!((HashSet<int>)(walking)).Contains((current)))
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0085;
									}
									goto IL_00da;
									continue;
									end_IL_0085:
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
					IL_006a:
					dictionary2 = dictionary;
					num = 3;
					continue;
				}
				break;
			}
			return list;
		}

		private static Vector2 NodeSize(PlotTreeLayoutParams p, bool isImportant)
		{
			return (isImportant ? 0 : 1) switch
			{
				0 => p.imageNodeSize, 
				_ => p.textNodeSize, 
			};
		}

		private static float VisualOffsetY(PlotTreeLayoutParams p, bool isImportant)
		{
			return (isImportant ? 0 : 1) switch
			{
				0 => p.imageNodePivotToVisualOffsetY, 
				_ => p.textNodePivotToVisualOffsetY, 
			};
		}

		private static float NodeVisualHeight(Ctx ctx, int node)
		{
			int num = 3;
			StoryRefNode storyRefNode = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006b;
				case 0:
					num3 = (storyRefNode.IsImportant ? 1 : 0);
					goto IL_006b;
				default:
					storyRefNode = ctx.nodes[node] as StoryRefNode;
					num = ((storyRefNode != null) ? 0 : 2);
					break;
				case 1:
					{
						bool flag = (byte)num2 != 0;
						return PlotTreeLayoutBuilder.NodeSize((ctx.p), ((flag ? ((byte)1) : ((byte)0))) != 0).y + ctx.p.verticalGap;
					}
					IL_006b:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		public static StoryTreeGraph BuildGraph(VGame.Model.StoryTreeGraph graph)
		{
			int num = 2;
			List<Node> list = default;
			List<Connection> list2 = default;
			StoryTreeGraph storyTreeGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					list = ((Graph)(graph)).allNodes;
					list2 = ((Graph)(graph)).allConnections;
					if (list != null)
					{
						num = 1;
						continue;
					}
					goto IL_0020;
				case 1:
					if (list.Count != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0020;
				case 0:
					{
						storyTreeGraph.nodes = list;
						Dictionary<int, List<(string, int)>> dictionary = PlotTreeLayoutBuilder.BuildAdjacency((List<Node>)(list), (List<Connection>)(list2));
						storyTreeGraph.storyChildren = PlotTreeLayoutBuilder.BuildStoryAdjacency((List<Node>)(list), (Dictionary<int, List<(string portName, int targetIndex)>>)(dictionary));
						storyTreeGraph.roots = PlotTreeLayoutBuilder.FindRoots((List<Node>)(list), (Dictionary<int, List<(string portName, int targetIndex)>>)(dictionary));
						return storyTreeGraph;
					}
					IL_0020:
					return storyTreeGraph;
				}
				storyTreeGraph = new StoryTreeGraph
				{
					nodes = new List<Node>(),
					storyChildren = new Dictionary<int, List<int>>(),
					roots = new List<int>()
				};
				if (graph != null)
				{
					num = 3;
					continue;
				}
				return storyTreeGraph;
			}
		}

		public static HashSet<int> ResolveVisible(StoryTreeGraph g, HashSet<int> unlockedStoryIds)
		{
			int num = 1;
			HashSet<int> hashSet = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (g.roots != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					hashSet = new HashSet<int>();
					obj = g?.nodes;
					num = 3;
					continue;
				case 3:
					if (obj == null)
					{
						return hashSet;
					}
					num = 2;
					continue;
				case 0:
				{
					List<int>.Enumerator enumerator = g.roots.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00a2:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0086;
									}
									num = 1;
									continue;
								}
								int current = enumerator.Current;
								((HashSet<int>)(hashSet)).Add((current));
								goto IL_00a2;
								continue;
								end_IL_0086:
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
				break;
			}
			if (unlockedStoryIds == null)
			{
				return hashSet;
			}
			num = 2;
			int num2 = default;
			List<int> value = default;
			StoryRefNode storyRefNode = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((HashSet<int>)(hashSet)).Add((num2));
					if (g.storyChildren.TryGetValue(num2, out value))
					{
						num = 0;
						break;
					}
					goto IL_0299;
				default:
					num2 = 0;
					goto IL_0277;
				case 4:
					storyRefNode = g.nodes[num2] as StoryRefNode;
					if (storyRefNode != null)
					{
						num = 3;
						break;
					}
					goto IL_0299;
				case 3:
					if (((HashSet<int>)(unlockedStoryIds)).Contains((storyRefNode.storyId)))
					{
						num = 1;
						break;
					}
					goto IL_0299;
				case 0:
					{
						List<int>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01e7:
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
										goto end_IL_01d6;
									}
									int current2 = enumerator.Current;
									((HashSet<int>)(hashSet)).Add((current2));
									goto IL_01e7;
									continue;
									end_IL_01d6:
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
						goto IL_0299;
					}
					IL_0253:
					switch (num)
					{
					case 1:
						break;
					default:
						goto IL_0280;
					}
					if (num2 < g.nodes.Count)
					{
						num = 4;
						break;
					}
					return hashSet;
					IL_0280:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0277;
					IL_0277:
					num = 1;
					goto IL_0253;
					IL_0299:
					num = 0;
					goto IL_0253;
				}
			}
		}

		private static Dictionary<int, List<int>> BuildStoryAdjacency(List<Node> nodes, Dictionary<int, List<(string portName, int targetIndex)>> adjacency)
		{
			int num2 = default;
			Dictionary<int, List<int>> dictionary = default;
						goto __obf_state_383_default;
			__obf_state_383_0:
				if (nodes[num2] is StoryRefNode)
				{
					goto __obf_state_383_2;
				}
				goto IL_0078;
			__obf_state_383_3:
				if (num2 < nodes.Count)
				{
					goto __obf_state_383_0;
				}
				return dictionary;
			__obf_state_383_2:
				{
					List<int> list = new List<int>();
					PlotTreeLayoutBuilder.CollectStorySuccessors((num2), (Dictionary<int, List<(string portName, int targetIndex)>>)(adjacency), (List<Node>)(nodes), (List<int>)(list), (HashSet<int>)(new HashSet<int>()), (HashSet<int>)(new HashSet<int>()));
					dictionary[num2] = list;
					goto IL_0078;
				}
			__obf_state_383_default:
				dictionary = new Dictionary<int, List<int>>();
				num2 = 0;
				goto IL_009f;
			__obf_state_383_1:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009f;
				}
			IL_009f:
				goto __obf_state_383_3;
			IL_0078:
				goto __obf_state_383_1;


		}

		private static void CollectStorySuccessors(int node, Dictionary<int, List<(string portName, int targetIndex)>> adjacency, List<Node> nodes, List<int> outs, HashSet<int> outSeen, HashSet<int> walked)
		{
			int num = 1;
			List<(string, int)> value = default;
			int item = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!adjacency.TryGetValue(node, out value))
					{
						return;
					}
					break;
				case 0:
				{
					List<(string, int)>.Enumerator enumerator = value.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									item = enumerator.Current.Item2;
									num = ((nodes[item] is StoryRefNode) ? 4 : 5);
									continue;
								case 2:
									PlotTreeLayoutBuilder.CollectStorySuccessors((item), (Dictionary<int, List<(string portName, int targetIndex)>>)(adjacency), (List<Node>)(nodes), (List<int>)(outs), (HashSet<int>)(outSeen), (HashSet<int>)(walked));
									break;
								case 3:
									outs.Add(item);
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								case 4:
									if (((HashSet<int>)(outSeen)).Add((item)))
									{
										num = 3;
										continue;
									}
									break;
								case 5:
									if (((HashSet<int>)(walked)).Add((item)))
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
				num = 0;
			}
		}

		private static List<int> FindRoots(List<Node> nodes, Dictionary<int, List<(string portName, int targetIndex)>> adjacency)
		{
			int num = 4;
			int num2 = default;
			List<int> list = default;
			HashSet<int> hashSet = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 < nodes.Count)
					{
						num = 2;
						continue;
					}
					return list;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					break;
				default:
					list = new List<int>();
					hashSet = new HashSet<int>();
					num2 = 0;
					break;
				case 0:
					PlotTreeLayoutBuilder.CollectStorySuccessors((num2), (Dictionary<int, List<(string portName, int targetIndex)>>)(adjacency), (List<Node>)(nodes), (List<int>)(list), (HashSet<int>)(hashSet), (HashSet<int>)(new HashSet<int>()));
					goto IL_0059;
				case 2:
					{
						if (nodes[num2] is StoryTreeStartNode)
						{
							num = 0;
							continue;
						}
						goto IL_0059;
					}
					IL_0059:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		private static Dictionary<int, List<(string portName, int targetIndex)>> BuildAdjacency(List<Node> nodes, List<Connection> connections)
		{
			int num = 1;
			Dictionary<int, List<(string, int)>> dictionary = default;
			List<(string, int)> value = default;
			string item = default;
			int targetNodeID = default;
			object obj = default;
			int sourceNodeID = default;
			Connection current = default;
			BinderConnection binderConnection2 = default;
			List<(string, int)> list2 = default;
			Comparison<(string, int)> comparison = default;
			while (true)
			{
				switch (num)
				{
				default:
					dictionary = new Dictionary<int, List<(string, int)>>();
					if (connections == null)
					{
						return dictionary;
					}
					break;
				case 0:
				{
					List<Connection>.Enumerator enumerator = connections.GetEnumerator();
					try
					{
						while (true)
						{
							IL_01a8:
							num = 1;
							while (true)
							{
								string text;
								switch (num)
								{
								case 5:
									value.Add((item, targetNodeID));
									break;
								case 8:
									if (targetNodeID < nodes.Count)
									{
										num = 0;
										continue;
									}
									break;
								case 6:
									if (targetNodeID >= 0)
									{
										num = 3;
										continue;
									}
									break;
								case 10:
									item = (string)obj;
									if (!dictionary.TryGetValue(sourceNodeID, out value))
									{
										num = 9;
										continue;
									}
									goto IL_007f;
								default:
									current = enumerator.Current;
									sourceNodeID = current.sourceNodeID;
									targetNodeID = current.targetNodeID;
									if (sourceNodeID >= 0)
									{
										num = 6;
										continue;
									}
									break;
								case 0:
									binderConnection2 = current as BinderConnection;
									if (binderConnection2 == null)
									{
										text = "";
										goto IL_01fd;
									}
									num = 7;
									continue;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_004a;
								case 4:
									text = "";
									goto IL_01fd;
								case 7:
								{
									BinderConnection binderConnection = binderConnection2;
									TraceRt.ViewEnter((ExprUtility.Add((-1061867953), (1301948029))));
									text = ((BinderConnection)(binderConnection)).sourcePortID;
									TraceRt.ViewExit();
									if (text == null)
									{
										obj = text;
										num = 4;
										continue;
									}
									goto IL_01fd;
								}
								case 9:
									value = (dictionary[sourceNodeID] = new List<(string, int)>());
									goto IL_007f;
								case 3:
									{
										if (sourceNodeID < nodes.Count)
										{
											num = 8;
											continue;
										}
										break;
									}
									IL_007f:
									num = 5;
									continue;
									IL_01fd:
									obj = text;
									num = 10;
									continue;
								}
								goto IL_01a8;
								continue;
								end_IL_004a:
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
						Dictionary<int, List<(string, int)>>.Enumerator enumerator2 = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									List<(string, int)> list3;
									Comparison<(string portName, int targetIndex)> comparison2;
									switch (num)
									{
									case 3:
										list3 = list2;
										comparison2 = (<>c.<>9__26_0 = ((string portName, int targetIndex) a, (string portName, int targetIndex) b) => PlotTreeLayoutBuilder.ComparePortName((string)(a.portName), (string)(b.portName)));
										goto IL_02f0;
									case 2:
										break;
									default:
										list3 = enumerator2.Current.Value;
										comparison2 = <>c.<>9__26_0;
										if (comparison2 == null)
										{
											comparison = comparison2;
											list2 = list3;
											num = 3;
											continue;
										}
										goto IL_02f0;
									case 1:
										{
											if (enumerator2.MoveNext())
											{
												num = 0;
												continue;
											}
											return dictionary;
										}
										IL_02f0:
										comparison = comparison2;
										list2 = list3;
										num = 2;
										continue;
									}
									break;
								}
								list2.Sort(comparison);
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
				num = 0;
			}
		}

		private static int ComparePortName(string a, string b)
		{
			int num = 3;
			int result = default;
			int result2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return result.CompareTo(result2);
				case 2:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					return string.Compare(a, b, (StringComparison)ExprUtility.Add((2018297415), (-2018297411)));
				}
				bool flag = int.TryParse(a, out result);
				bool flag2 = int.TryParse(b, out result2);
				if (flag & flag2)
				{
					num = 1;
					continue;
				}
				if (flag)
				{
					return -1;
				}
				num = ((!flag2) ? 0 : 2);
			}
		}
	}
}
