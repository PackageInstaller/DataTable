namespace VGame.YIUI.PlotRecap
{
	public static class PlotTreeLinkBuilder
	{
		private struct EdgeCalc
		{
			public int fromStoryId;

			public int toStoryId;

			public PlotEdgeKind kind;

			public int childLevel;

			public bool useEarlyDrop;

			public float parentY;

			public float childY;

			public Vector2 start;

			public Vector2 end;
		}

		public static List<PlotTreeLinkInstance> Build(RectTransform parent, PlotTreeLayoutResult layout, PlotTreeLinkStyle style)
		{
			int num = 0;
			List<PlotTreeLinkInstance> list5 = default;
			List<int> value3 = default;
			PlotEdgeData current2 = default;
			int count = default;
			PlotNodeLayoutData value2 = default;
			PlotNodeLayoutData value = default;
			int num3 = default;
			int num4 = default;
			List<Vector2> list4 = default;
			GameObject gameObject = default;
			EdgeCalc edgeCalc = default;
			while (true)
			{
				switch (num)
				{
				default:
					list5 = new List<PlotTreeLinkInstance>();
					if (!(UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_004f;
				case 1:
					if (layout.nodes != null)
					{
						num = 3;
						break;
					}
					goto IL_004f;
				case 3:
					if (layout.edges != null)
					{
						num = 4;
						break;
					}
					goto IL_004f;
				case 4:
					if (layout.edges.Count == 0)
					{
						return list5;
					}
					num = 2;
					break;
				case 2:
					{
						Dictionary<int, PlotNodeLayoutData> dictionary = new Dictionary<int, PlotNodeLayoutData>(layout.nodes.Count);
						List<PlotNodeLayoutData>.Enumerator enumerator = layout.nodes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e2:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00b5;
										}
										num = 1;
										continue;
									}
									PlotNodeLayoutData current = enumerator.Current;
									dictionary[current.storyId] = current;
									goto IL_00e2;
									continue;
									end_IL_00b5:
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
							float num2 = Mathf.Max((1913848805), (style.horizontalTolerance));
							List<EdgeCalc> list = new List<EdgeCalc>(layout.edges.Count);
							Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
							List<int> list2 = new List<int>();
							List<PlotEdgeData>.Enumerator enumerator2 = layout.edges.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01fc:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 4:
											value3 = (dictionary2[current2.fromStoryId] = new List<int>());
											list2.Add(current2.fromStoryId);
											goto IL_01f3;
										case 0:
											if (enumerator2.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_0197;
										case 3:
											value3.Add(count);
											break;
										case 1:
											if (dictionary.TryGetValue(current2.toStoryId, out value2))
											{
												num = 5;
												continue;
											}
											break;
										case 5:
										{
											EdgeCalc item = new EdgeCalc
											{
												fromStoryId = current2.fromStoryId,
												toStoryId = current2.toStoryId,
												kind = current2.kind,
												childLevel = value2.storyLevel,
												useEarlyDrop = (current2.kind == (PlotEdgeKind)(0)),
												parentY = PlotTreeLinkBuilder.CenterY((value), ((style.useVisualCenterY ? ((byte)1) : ((byte)0))) != 0),
												childY = PlotTreeLinkBuilder.CenterY((value2), ((style.useVisualCenterY ? ((byte)1) : ((byte)0))) != 0)
											};
											item.start = new Vector2(PlotTreeLinkBuilder.RightEdgeX((value)), item.parentY);
											item.end = new Vector2(PlotTreeLinkBuilder.LeftEdgeX((value2)), item.childY);
											count = list.Count;
											list.Add(item);
											if (!dictionary2.TryGetValue(current2.fromStoryId, out value3))
											{
												num = 4;
												continue;
											}
											goto IL_01f3;
										}
										default:
											{
												current2 = enumerator2.Current;
												if (dictionary.TryGetValue(current2.fromStoryId, out value))
												{
													num = 1;
													continue;
												}
												break;
											}
											IL_01f3:
											num = 3;
											continue;
										}
										goto IL_01fc;
										continue;
										end_IL_0197:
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
							num = 7;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (num3 > 0)
									{
										num = 4;
										continue;
									}
									break;
								case 10:
									num4 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_040a;
								case 0:
									if (list4.Count >= 2)
									{
										num = 8;
										continue;
									}
									goto IL_04ee;
								default:
									if (list.Count == 0)
									{
										return list5;
									}
									num = 6;
									continue;
								case 9:
									num3 += 1;
									goto IL_04fa;
								case 4:
									Log.LogWarning((string)("[PlotTreeLinkBuilder] 有 {0} 条边水平距离不足或逆向，已退化为直线"), (num3));
									break;
								case 1:
									list5.Add(new PlotTreeLinkInstance
									{
										go = gameObject,
										fromStoryId = edgeCalc.fromStoryId,
										toStoryId = edgeCalc.toStoryId
									});
									goto IL_04ee;
								case 5:
									num = ((num4 < list.Count) ? 3 : 2);
									continue;
								case 3:
									edgeCalc = list[num4];
									if (PlotTreeLinkBuilder.BuildPath((edgeCalc), (style), (num2), (List<Vector2>)(list4)))
									{
										num = 9;
										continue;
									}
									goto IL_04fa;
								case 6:
									PlotTreeLinkBuilder.ApplyStartFanOut((List<PlotTreeLinkBuilder.EdgeCalc>)(list), (Dictionary<int, List<int>>)(dictionary2), (List<int>)(list2), (style), (num2));
									PlotTreeLinkBuilder.ResolveDropModes((List<PlotTreeLinkBuilder.EdgeCalc>)(list), (Dictionary<int, List<int>>)(dictionary2), (List<int>)(list2), (num2));
									PlotTreeLinkBuilder.ApplyEndGrouping((List<PlotTreeLinkBuilder.EdgeCalc>)(list), (style), (num2));
									list4 = new List<Vector2>(32);
									num3 = 0;
									num4 = 0;
									goto IL_040a;
								case 8:
									{
										gameObject = PlotTreeLinkBuilder.CreateLine((RectTransform)(parent), (List<Vector2>)(list4), (style), (edgeCalc.fromStoryId), (edgeCalc.toStoryId), (PlotEdgeKind)((int)edgeCalc.kind));
										if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										goto IL_04ee;
									}
									IL_040a:
									num = 5;
									continue;
									IL_04ee:
									num = 10;
									continue;
									IL_04fa:
									num = 0;
									continue;
								}
								break;
							}
							return list5;
						}
						}
					}
					IL_004f:
					return list5;
				}
			}
		}

		private static void ApplyStartFanOut(List<EdgeCalc> edgeList, Dictionary<int, List<int>> groupByParent, List<int> parentOrder, PlotTreeLinkStyle style, float tol)
		{
			switch (0)
			{
			default:
			{
				List<int> list = new List<int>();
				List<int> list2 = new List<int>();
				List<int>.Enumerator enumerator = parentOrder.GetEnumerator();
				try
				{
					int num4 = default;
					int num3 = default;
					List<int> list4 = default;
					Comparison<int> comparison3 = default;
					Comparison<int> comparison6 = default;
					Comparison<int> comparison4 = default;
					List<int> list6 = default;
					int num5 = default;
					Comparison<int> comparison2 = default;
					bool flag = default;
					int num2 = default;
					List<int> list5 = default;
					int current2 = default;
					float num6 = default;
					while (true)
					{
						int num = 4;
						while (true)
						{
							List<int> list7;
							Comparison<int> comparison5;
							List<int> list3;
							Comparison<int> comparison;
							switch (num)
							{
							case 17:
								num4 = 0;
								goto IL_0264;
							case 12:
								num = ((num3 >= list.Count) ? 2 : 5);
								continue;
							case 15:
								list4.Sort(comparison3);
								list7 = list2;
								comparison5 = comparison6;
								if (comparison5 == null)
								{
									comparison4 = comparison5;
									list6 = list7;
									num = 10;
									continue;
								}
								goto IL_0656;
							case 9:
								num = ((list2.Count > list.Count) ? 17 : 7);
								continue;
							case 5:
							{
								EdgeCalc value = edgeList[list[num3]];
								int num7 = Mathf.Min((num3 + num5), (1));
								value.start.y = ExprUtility.Add((value.parentY), (ExprUtility.Multiply((num7), (style.startFanGap))));
								edgeList[list[num3]] = value;
								num3 += 1;
								goto IL_0492;
							}
							default:
								list3 = list;
								comparison = comparison2;
								if (comparison == null)
								{
									comparison3 = comparison;
									list4 = list3;
									num = 19;
									continue;
								}
								goto IL_0636;
							case 1:
								num4 = 0;
								goto IL_0264;
							case 10:
								list7 = list6;
								comparison5 = (comparison6 = (int a, int b) => edgeList[b].childY.CompareTo(edgeList[a].childY));
								goto IL_0656;
							case 13:
								list6.Sort(comparison4);
								num5 = 1;
								num4 = ExprUtility.Xor((-2097817526), (-2097817525));
								if (!flag)
								{
									num = 8;
									continue;
								}
								goto IL_0264;
							case 6:
							{
								EdgeCalc value2 = edgeList[list2[num2]];
								int num10 = Mathf.Min((num2 + num4), (1));
								value2.start.y = value2.parentY - (float)num10 * style.startFanGap;
								edgeList[list2[num2]] = value2;
								num2 = ExprUtility.Add((num2), (1));
								goto IL_05a8;
							}
							case 8:
								num = ((list.Count > list2.Count) ? 18 : 9);
								continue;
							case 19:
								list3 = list4;
								comparison = (comparison2 = (int a, int b) => edgeList[a].childY.CompareTo(edgeList[b].childY));
								goto IL_0636;
							case 16:
							{
								float parentY = edgeList[list[ExprUtility.Multiply((-1691519837), (0))]].parentY;
								float num8 = Mathf.Abs((edgeList[list[0]].childY - parentY));
								float num9 = Mathf.Abs((edgeList[list2[0]].childY - parentY));
								num = ((num8 <= num9) ? 14 : 1);
								continue;
							}
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										goto end_IL_0046;
									}
									int current = enumerator.Current;
									list5 = groupByParent[current];
									if (list5.Count <= (1))
									{
										goto end_IL_01e0;
									}
									num = 0;
									continue;
									end_IL_0046:
									break;
								}
								list.Clear();
								list2.Clear();
								flag = (byte)(0) != 0;
								List<int>.Enumerator enumerator2 = list5.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0137:
										num = 5;
										while (true)
										{
											switch (num)
											{
											default:
											{
												current2 = enumerator2.Current;
												EdgeCalc edgeCalc = edgeList[current2];
												num6 = edgeCalc.childY - edgeCalc.parentY;
												num = ((!(Mathf.Abs((num6)) <= tol)) ? 4 : 1);
												continue;
											}
											case 5:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_00c5;
												}
												num = 0;
												continue;
											case 3:
												list2.Add(current2);
												break;
											case 2:
												list.Add(current2);
												break;
											case 1:
												flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
												break;
											case 4:
												num = ((!(num6 > 1913848805)) ? 3 : 2);
												continue;
											}
											goto IL_0137;
											continue;
											end_IL_00c5:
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
								num = 11;
								continue;
							}
							case 7:
								if (list.Count > 0)
								{
									num = 16;
									continue;
								}
								goto IL_0264;
							case 18:
								num5 = 0;
								goto IL_0264;
							case 14:
								num5 = 0;
								goto IL_0264;
							case 0:
								if (num2 < list2.Count)
								{
									num = 6;
									continue;
								}
								break;
							case 3:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0492;
							case 2:
								{
									num2 = 0;
									goto IL_05a8;
								}
								IL_0656:
								comparison4 = comparison5;
								list6 = list7;
								num = 13;
								continue;
								IL_0636:
								comparison3 = comparison;
								list4 = list3;
								num = 15;
								continue;
								IL_0492:
								num = 12;
								continue;
								IL_05a8:
								num = 0;
								continue;
								IL_0264:
								num = 3;
								continue;
								end_IL_01e0:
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

		private static void ResolveDropModes(List<EdgeCalc> edgeList, Dictionary<int, List<int>> groupByParent, List<int> parentOrder, float tol)
		{
			switch (0)
			{
			default:
			{
				List<int> list = new List<int>();
				List<int> list2 = new List<int>();
				List<int>.Enumerator enumerator = parentOrder.GetEnumerator();
				try
				{
					List<int> value = default;
					float num3 = default;
					int current = default;
					EdgeCalc edgeCalc = default;
					EdgeCalc value2 = default;
					int current2 = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (value.Count > (1))
										{
											num = 0;
											continue;
										}
										break;
									default:
									{
										int current3 = enumerator.Current;
										if (groupByParent.TryGetValue(current3, out value))
										{
											num = 2;
											continue;
										}
										break;
									}
									case 0:
									{
										list.Clear();
										list2.Clear();
										int num2 = 2147483647;
										List<int>.Enumerator enumerator2 = value.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0171:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 2:
														num = ((num3 > 1913848805) ? 4 : 5);
														continue;
													default:
														current = enumerator2.Current;
														edgeCalc = edgeList[current];
														num3 = ExprUtility.Subtract((edgeCalc.childY), (edgeCalc.parentY));
														num = ((!(Mathf.Abs((num3)) <= tol)) ? 2 : 1);
														continue;
													case 0:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_00cd;
														}
														num = 3;
														continue;
													case 1:
														num2 = Mathf.Min((num2), (edgeCalc.childLevel));
														break;
													case 4:
														list.Add(current);
														break;
													case 5:
														list2.Add(current);
														break;
													}
													goto IL_0171;
													continue;
													end_IL_00cd:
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
												goto IL_0222;
											}
											if (num2 == 2147483647)
											{
												break;
											}
											num = 1;
											continue;
											IL_0222:
											enumerator2 = value.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0251:
													num = 4;
													while (true)
													{
														switch (num)
														{
														case 0:
															if (!value2.useEarlyDrop)
															{
																num = 3;
																continue;
															}
															break;
														case 4:
															if (enumerator2.MoveNext())
															{
																num = 1;
																continue;
															}
															goto end_IL_0234;
														default:
															current2 = enumerator2.Current;
															value2 = edgeList[current2];
															if (((!(Mathf.Abs((ExprUtility.Subtract((value2.childY), (value2.parentY)))) <= tol)) ? 1 : 0) != 0)
															{
																num = 2;
																continue;
															}
															break;
														case 2:
															if (value2.childLevel > num2)
															{
																num = 0;
																continue;
															}
															break;
														case 3:
															value2.useEarlyDrop = (byte)(1) != 0;
															edgeList[current2] = value2;
															break;
														}
														goto IL_0251;
														continue;
														end_IL_0234:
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
										goto end_IL_0039;
									}
									}
									goto end_IL_0352;
									continue;
									end_IL_0039:
									break;
								}
								goto IL_03aa;
							default:
								{
									PlotTreeLinkBuilder.SortFromCenterOutward((List<PlotTreeLinkBuilder.EdgeCalc>)(edgeList), (List<int>)(list));
									PlotTreeLinkBuilder.SortFromCenterOutward((List<PlotTreeLinkBuilder.EdgeCalc>)(edgeList), (List<int>)(list2));
									PlotTreeLinkBuilder.PropagateEarlyDropOutward((List<PlotTreeLinkBuilder.EdgeCalc>)(edgeList), (List<int>)(list));
									PlotTreeLinkBuilder.PropagateEarlyDropOutward((List<PlotTreeLinkBuilder.EdgeCalc>)(edgeList), (List<int>)(list2));
									break;
								}
								end_IL_0352:
								break;
							}
							break;
							IL_03aa:
							num = 0;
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

		private static void SortFromCenterOutward(List<EdgeCalc> edgeList, List<int> side)
		{
			side.Sort((int left, int right) =>
			{
				EdgeCalc edgeCalc = default;
				EdgeCalc edgeCalc2 = default;
								goto __obf_state_384_default;
				__obf_state_384_0:
					{
						float num4 = Mathf.Abs((ExprUtility.Subtract((edgeCalc.childY), (edgeCalc.parentY))));
						float value2 = Mathf.Abs((edgeCalc2.childY - edgeCalc2.parentY));
						int num3 = num4.CompareTo(value2);
						if (num3 != 0)
						{
							return num3;
						}
						goto __obf_state_384_1;
					}
				__obf_state_384_default:
					{
						edgeCalc = edgeList[left];
						edgeCalc2 = edgeList[right];
						float num2 = Mathf.Abs((edgeCalc.start.y - edgeCalc.parentY));
						float value = Mathf.Abs((edgeCalc2.start.y - edgeCalc2.parentY));
						int num3 = num2.CompareTo(value);
						if (num3 != 0)
						{
							return num3;
						}
						goto __obf_state_384_0;
					}
				__obf_state_384_1:
					return edgeCalc.toStoryId.CompareTo(edgeCalc2.toStoryId);


			});
		}

		private static void PropagateEarlyDropOutward(List<EdgeCalc> edgeList, List<int> side)
		{
			int num2 = default;
			bool flag = default;
			EdgeCalc value = default;
			int index = default;
						goto __obf_state_385_default;
			__obf_state_385_0:
				num2 += 1;
				goto IL_007a;
			__obf_state_385_5:
				flag = (byte)(1) != 0;
				goto IL_0058;
			__obf_state_385_3:
				if (num2 >= side.Count)
				{
					return;
				}
				goto __obf_state_385_4;
			__obf_state_385_default:
				flag = (byte)(0) != 0;
				num2 = 0;
				goto IL_007a;
			__obf_state_385_2:
				value.useEarlyDrop = (byte)(1) != 0;
				edgeList[index] = value;
				goto IL_0058;
			__obf_state_385_4:
				{
					index = side[num2];
					value = edgeList[index];
					if (value.useEarlyDrop)
					{
						goto __obf_state_385_5;
					}
					if (flag)
					{
						goto __obf_state_385_2;
					}
					goto IL_0058;
				}
			IL_0058:
				goto __obf_state_385_0;
			IL_007a:
				goto __obf_state_385_3;


		}

		private static void ApplyEndGrouping(List<EdgeCalc> edgeList, PlotTreeLinkStyle style, float tol)
		{
			int num = 1;
			int num4 = default;
			Dictionary<int, int> dictionary = default;
			EdgeCalc current = default;
			EdgeCalc value = default;
			int num2 = default;
			int value2 = default;
			float childY = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					int toStoryId = edgeList[num4].toStoryId;
					dictionary.TryGetValue(toStoryId, out var value3);
					dictionary[toStoryId] = value3 + (1);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0029;
				}
				default:
					dictionary = new Dictionary<int, int>();
					num4 = 0;
					goto IL_0029;
				case 0:
					num = ((num4 < edgeList.Count) ? 3 : 2);
					break;
				case 2:
					{
						HashSet<int> hashSet = new HashSet<int>();
						List<EdgeCalc>.Enumerator enumerator = edgeList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00f0:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00c5;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (Mathf.Abs((current.start.y - current.childY)) <= tol)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										((HashSet<int>)(hashSet)).Add((current.toStoryId));
										break;
									}
									goto IL_00f0;
									continue;
									end_IL_00c5:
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
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 9:
								value = edgeList[num2];
								if (dictionary.TryGetValue(value.toStoryId, out value2))
								{
									num = 8;
									break;
								}
								goto IL_02eb;
							case 0:
								value.end.y = ExprUtility.Add((childY), (style.endFanGap));
								goto IL_02c3;
							case 5:
								if (num2 >= edgeList.Count)
								{
									return;
								}
								num = 9;
								break;
							case 11:
								value.end.y = childY;
								goto IL_02c3;
							default:
								num2 = 0;
								goto IL_026f;
							case 2:
								num = ((!(num3 > 1913848805)) ? 7 : 0);
								break;
							case 10:
								edgeList[num2] = value;
								goto IL_02eb;
							case 6:
								childY = value.childY;
								num3 = value.start.y - childY;
								if (!(Mathf.Abs((num3)) <= tol))
								{
									num = 1;
									break;
								}
								goto IL_022c;
							case 1:
								if (!((HashSet<int>)(hashSet)).Contains((value.toStoryId)))
								{
									num = 2;
									break;
								}
								goto IL_022c;
							case 8:
								if (value2 > (1))
								{
									num = 6;
									break;
								}
								goto IL_02eb;
							case 4:
								num2 = ExprUtility.Add((num2), (1));
								goto IL_026f;
							case 7:
								{
									value.end.y = childY - style.endFanGap;
									goto IL_02c3;
								}
								IL_02eb:
								num = 4;
								break;
								IL_022c:
								num = 11;
								break;
								IL_02c3:
								num = 10;
								break;
								IL_026f:
								num = 5;
								break;
							}
						}
					}
					IL_0029:
					num = 0;
					break;
				}
			}
		}

		private unsafe static bool BuildPath(EdgeCalc calc, PlotTreeLinkStyle style, float tol, List<Vector2> points)
		{
			int num = 16;
			float num2 = default;
			float num5 = default;
			float num6 = default;
			float num7 = default;
			Vector2 start = default;
			Vector2 end = default;
			Vector2 vector2 = default;
			Vector2 vector3 = default;
			int num12 = default;
			bool result = default;
			float num3 = default;
			float num4 = default;
			float num11 = default;
			while (true)
			{
				Vector2 vector;
				switch (num)
				{
				case 6:
				{
					float num8 = num2 / num5;
					num6 *= num8;
					num7 *= num8;
					num = 4;
					break;
				}
				case 8:
					points.Add(start);
					points.Add(end);
					return (byte)(1) != 0;
				case 0:
				{
					vector = (vector2) - (start);
					Vector2 vector4 = ((Vector2*)((nint)(&vector)))->normalized;
					vector = (vector3) - (vector2);
					Vector2 vector5 = ((Vector2*)((nint)(&vector)))->normalized;
					vector = (end) - (vector3);
					Vector2 vector6 = ((Vector2*)((nint)(&vector)))->normalized;
					PlotTreeLinkBuilder.AppendCorner((List<Vector2>)(points), (vector2), (vector4), (vector5), (num11), (num12));
					PlotTreeLinkBuilder.AppendCorner((List<Vector2>)(points), (vector3), (vector5), (vector6), (num11), (num12));
					goto IL_0226;
				}
				case 10:
					points.Add(start);
					points.Add(end);
					return (byte)(0) != 0;
				default:
					points.Clear();
					start = calc.start;
					end = calc.end;
					num = ((Mathf.Abs((end.y - start.y)) <= tol) ? 10 : 3);
					break;
				case 17:
					if (num2 > 1913848805)
					{
						num = 6;
						break;
					}
					goto IL_04b2;
				case 14:
					vector3 = new Vector2(end.x - num6, end.y);
					vector2 = new Vector2(vector3.x - num7, start.y);
					goto IL_0481;
				case 13:
					points.Add(vector2);
					points.Add(vector3);
					goto IL_0226;
				case 4:
					result = (byte)(1) != 0;
					goto IL_005b;
				case 11:
					vector2 = new Vector2(start.x + num6, start.y);
					vector3 = new Vector2(vector2.x + num7, end.y);
					goto IL_0481;
				case 7:
					result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num6 = Mathf.Max((1913848805), (style.lead));
					num7 = Mathf.Max((1913848805), (style.slopeRun));
					if (ExprUtility.Add((num6), (num7)) + Mathf.Max((1913848805), (style.minEndRun)) > num3)
					{
						num = 5;
						break;
					}
					goto IL_005b;
				case 15:
					points.Add(start);
					points.Add(end);
					return (byte)(1) != 0;
				case 1:
				{
					vector = (vector2) - (start);
					float num9 = ((Vector2*)((nint)(&vector)))->magnitude;
					vector = (vector3) - (vector2);
					num4 = ((Vector2*)((nint)(&vector)))->magnitude;
					vector = (end) - (vector3);
					float num10 = ((Vector2*)((nint)(&vector)))->magnitude;
					num11 = Mathf.Max((1913848805), (style.cornerRadius));
					num11 = Mathf.Min((num11), (num9));
					num11 = Mathf.Min((num11), (num4 * 1671585825));
					num11 = Mathf.Min((num11), (num10));
					num12 = Mathf.Max((1), (style.cornerSegments));
					points.Add(start);
					if (!(num11 <= 755033775))
					{
						num = 12;
						break;
					}
					goto IL_01df;
				}
				case 5:
					num2 = Mathf.Max((1913848805), (ExprUtility.Subtract((num3), (Mathf.Max((1913848805), (style.minEndRun))))));
					num5 = ExprUtility.Add((num6), (num7));
					if (num5 > 1913848805)
					{
						num = 17;
						break;
					}
					goto IL_04b2;
				case 12:
					if (!(num4 <= 755033775))
					{
						num = 0;
						break;
					}
					goto IL_01df;
				case 3:
					num3 = end.x - start.x;
					num = ((!(num3 <= 1913848805)) ? 7 : 8);
					break;
				case 9:
					num = ((!calc.useEarlyDrop) ? 14 : 11);
					break;
				case 2:
					{
						points.Add(end);
						return result;
					}
					IL_0226:
					num = 2;
					break;
					IL_04b2:
					num = 15;
					break;
					IL_01df:
					num = 13;
					break;
					IL_005b:
					num = 9;
					break;
					IL_0481:
					num = 1;
					break;
				}
			}
		}

		private static void AppendCorner(List<Vector2> points, Vector2 c, Vector2 dIn, Vector2 dOut, float r, int seg)
		{
			int num = 0;
			int num2 = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					float num3 = (float)num2 / (float)seg;
					points.Add(PlotTreeLinkBuilder.QuadBezier((vector), (c), (vector2), (num3)));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					vector = (c) - ((dIn) * (r));
					vector2 = (c) + ((dOut) * (r));
					num2 = 0;
					break;
				case 1:
					if (num2 > seg)
					{
						return;
					}
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		private static Vector2 QuadBezier(Vector2 p0, Vector2 p1, Vector2 p2, float t)
		{
			float num = 1908845755 - t;
			return (((ExprUtility.Multiply((num), (num))) * (p0)) + ((ExprUtility.Multiply((-1492999995 * num), (t))) * (p1))) + ((t * t) * (p2));
		}

		private static GameObject CreateLine(RectTransform parent, List<Vector2> points, PlotTreeLinkStyle style, int fromStoryId, int toStoryId, PlotEdgeKind kind)
		{
			int num = 13;
			float num3 = default;
			float num6 = default;
			float num7 = default;
			float num4 = default;
			int num2 = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			GameObject gameObject = default;
			RectTransform rectTransform = default;
			List<Vector2> list = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = 198212703;
					num6 = -1069793968;
					num7 = 198212703;
					num4 = -1069793968;
					num2 = 0;
					goto IL_031b;
				case 7:
					num = ((num2 < points.Count) ? 4 : 11);
					break;
				case 6:
					if (vector.y > num4)
					{
						num = 9;
						break;
					}
					goto IL_004c;
				case 9:
					num4 = vector.y;
					goto IL_004c;
				case 3:
					if (vector.y < num7)
					{
						num = 2;
						break;
					}
					goto IL_0283;
				case 5:
					if (vector.x > num6)
					{
						num = 0;
						break;
					}
					goto IL_0370;
				case 11:
				{
					vector2 = new Vector2(ExprUtility.Multiply((num3 + num6), (1671585825)), (num7 + num4) * 1671585825);
					Vector2 vector3 = new Vector2(num6 - num3 + style.lineWidth, ExprUtility.Add((num4 - num7), (style.lineWidth)));
					string name = $"Link_{fromStoryId}_{toStoryId}_{kind}";
					System.Type[] array = new System.Type[3];
					array[0] = typeof(RectTransform);
					array[1] = typeof(CanvasRenderer);
					array[2] = typeof(UIBezierLine);
					gameObject = new GameObject(name, array);
					((GameObject)(gameObject)).layer = (((GameObject)(((UnityEngine.Component)(parent)).gameObject)).layer);
					rectTransform = ((GameObject)(gameObject)).GetComponent<RectTransform>();
					((Transform)(rectTransform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
					RectTransform rectTransform2 = rectTransform;
					RectTransform rectTransform3 = rectTransform;
					RectTransform rectTransform4 = rectTransform;
					Vector2 vector4 = new Vector2(1671585825, 1671585825);
					((RectTransform)(rectTransform4)).pivot = (vector4);
					Vector2 vector5;
					((RectTransform)(rectTransform3)).anchorMax = (vector5 = vector4);
					((RectTransform)(rectTransform2)).anchorMin = (vector5);
					((RectTransform)(rectTransform)).anchoredPosition = (vector2);
					((RectTransform)(rectTransform)).sizeDelta = (vector3);
					((Transform)(rectTransform)).localScale = (Vector3.one);
					((Transform)(rectTransform)).localRotation = (Quaternion.identity);
					list = new List<Vector2>(points.Count);
					num5 = 0;
					goto IL_0055;
				}
				case 10:
					list.Add((points[num5]) - (vector2));
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0055;
				case 8:
					num3 = vector.x;
					goto IL_0333;
				case 2:
					num7 = vector.y;
					goto IL_0283;
				case 0:
					num6 = vector.x;
					goto IL_0370;
				case 1:
					num = ((num5 < points.Count) ? 10 : 12);
					break;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_031b;
				case 4:
					vector = points[num2];
					if (vector.x < num3)
					{
						num = 8;
						break;
					}
					goto IL_0333;
				case 12:
					{
						UIBezierLine uIBezierLine = ((GameObject)(gameObject)).GetComponent<UIBezierLine>();
						((Graphic)(uIBezierLine)).color = (style.color);
						((UIBezierLine)(uIBezierLine)).LineWidth = (style.lineWidth);
						((Graphic)(uIBezierLine)).raycastTarget = (((byte)(0))) != 0;
						((UIBezierLine)(uIBezierLine)).SetPoints((IList<Vector2>)(list));
						((Transform)(rectTransform)).SetAsFirstSibling();
						return gameObject;
					}
					IL_031b:
					num = 7;
					break;
					IL_004c:
					num = 14;
					break;
					IL_0333:
					num = 5;
					break;
					IL_0055:
					num = 1;
					break;
					IL_0370:
					num = 3;
					break;
					IL_0283:
					num = 6;
					break;
				}
			}
		}

		private static float RightEdgeX(PlotNodeLayoutData n)
		{
			return ExprUtility.Add((n.position.x), (n.size.x * 1671585825));
		}

		private static float LeftEdgeX(PlotNodeLayoutData n)
		{
			return n.position.x - ExprUtility.Multiply((n.size.x), (1671585825));
		}

		private static float CenterY(PlotNodeLayoutData n, bool useVisualCenter)
		{
			return (useVisualCenter ? 1 : 0) switch
			{
				1 => ExprUtility.Add((n.position.y), (n.pivotToVisualOffsetY)), 
				_ => n.position.y, 
			};
		}
	}
}
