namespace VGame.FunctionView.Biz.Story
{
	internal static class StoryResourcesCollector
	{
		public static void GatherStoryDependencies(StoryComponent storyComp, int storyID, StoryInfo info, LogicStartArgs logicArgs, List<string> lstRes, List<Func<ETTask>> lstTask)
		{
			switch ((info == null) ? 1 : 0)
			{
			default:
				Log.LogError((string)("[Story] 剧情加载失败，剧情id：{0}"), (storyID));
				break;
			case 0:
			{
				StoryResourcesCollector.ApplyServerStoryVariables((StoryComponent)(storyComp), (StoryInfo)(info));
				List<TriggerGroupInfo>.Enumerator enumerator = info.triggerGroups.GetEnumerator();
				try
				{
					TriggerGraph current2 = default;
					Dictionary<string, object> value = default;
					IStoryAwakePreload storyAwakePreload = default;
					Node current3 = default;
					ATriggerNodeHandler aTriggerNodeHandler2 = default;
					TriggerNode triggerNode = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						List<TriggerGraph>.Enumerator enumerator2 = enumerator.Current.graphs.GetEnumerator();
						try
						{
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
									int num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current2 = enumerator2.Current;
											if (logicArgs.StoryBlackBoardParams != null)
											{
												num = 2;
												continue;
											}
											break;
										case 2:
											if (logicArgs.StoryBlackBoardParams.TryGetValue(storyID, out value))
											{
												num = 0;
												continue;
											}
											break;
										case 0:
										{
											Dictionary<string, object>.Enumerator enumerator3 = value.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0130:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (!enumerator3.MoveNext())
															{
																goto end_IL_0109;
															}
															num = 0;
															continue;
														}
														KeyValuePair<string, object> current = enumerator3.Current;
														IBlackboard blackboard = ((Graph)(current2)).blackboard;
														string key = current.Key;
														object value2 = current.Value;
														TraceRt.ViewEnter((443725669));
														((IBlackboard)(blackboard)).AddVariable((string)(key), (value2));
														TraceRt.ViewExit();
														goto IL_0130;
														continue;
														end_IL_0109:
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
									switch (0)
									{
									}
									StoryResourcesCollector.PreInitializeGraphPortsForPreload((Graph)(current2));
									List<Node>.Enumerator enumerator4 = ((Graph)(current2)).allNodes.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0338:
											num = 7;
											while (true)
											{
												switch (num)
												{
												case 0:
													storyAwakePreload = current3 as IStoryAwakePreload;
													if (storyAwakePreload != null)
													{
														num = 8;
														continue;
													}
													break;
												case 8:
													if (((IStoryAwakePreload)(storyAwakePreload)).NeedStoryAwakePreLoad)
													{
														num = 4;
														continue;
													}
													break;
												case 4:
													lstTask.Add(storyAwakePreload.StoryAwakePreLoad);
													break;
												case 7:
													if (!enumerator4.MoveNext())
													{
														goto end_IL_01fa;
													}
													num = 5;
													continue;
												case 6:
													((ATriggerNodeHandler)(aTriggerNodeHandler2)).OnNodePreload((TriggerNode)(triggerNode), (List<string>)(lstRes));
													goto IL_024e;
												case 2:
													if (current3 is IResCollector)
													{
														num = 1;
														continue;
													}
													goto IL_024e;
												case 3:
												{
													TriggerNode triggerNode2 = triggerNode;
													TraceRt.ViewEnter((289668059));
													ATriggerNodeHandler aTriggerNodeHandler = ((Node)(triggerNode2)).GetHandler<ATriggerNodeHandler>();
													TraceRt.ViewExit();
													aTriggerNodeHandler2 = aTriggerNodeHandler;
													num = ((aTriggerNodeHandler2 == null) ? 2 : 6);
													continue;
												}
												case 1:
												{
													Node node = current3;
													TraceRt.ViewEnter((160916159));
													string text = ((Node)(node)).name;
													TraceRt.ViewExit();
													Log.LogError((string)("[Story] 节点无ATriggerNodeHandler，节点id：{0}"), (string)(text));
													goto IL_024e;
												}
												default:
													{
														current3 = enumerator4.Current;
														triggerNode = current3 as TriggerNode;
														if (triggerNode != null)
														{
															num = 3;
															continue;
														}
														break;
													}
													IL_024e:
													num = 0;
													continue;
												}
												goto IL_0338;
												continue;
												end_IL_01fa:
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

		private static void PreInitializeGraphPortsForPreload(Graph graph)
		{
			if (graph == null)
			{
				return;
			}
			int num = 2;
			int num2 = default;
			List<Node> list = default;
			Exception ex2 = default;
			Node node2 = default;
			object obj4 = default;
			object obj = default;
			object obj2 = default;
			int num3 = default;
			object obj9 = default;
			Exception ex4 = default;
			Node node5 = default;
			object obj6 = default;
			object obj7 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					TraceRt.ViewEnter((226708126));
					((Graph)(graph)).UpdateNodeBBFields();
					TraceRt.ViewExit();
					num2 = 0;
					goto IL_020b;
				default:
					list = ((Graph)(graph)).allNodes;
					if (list != null)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					{
						if (list[num2] is FlowNode flowNode)
						{
							try
							{
								switch (0)
								{
								default:
									TraceRt.ViewEnter((0x1AE57EE2 ^ 92350779));
									((FlowNode)(flowNode)).GatherPorts();
									TraceRt.ViewExit();
									break;
								}
							}
							catch (Exception ex)
							{
								num = 3;
								while (true)
								{
									object obj3;
									object obj5;
									switch (num)
									{
									default:
									{
										ex2 = ex;
										Node node3 = list[num2];
										if (node3 == null)
										{
											node2 = node3;
											obj4 = "[Story][Preload] GatherPorts 异常 节点:{0} err:{1}";
											num = 2;
										}
										else
										{
											node2 = node3;
											obj4 = "[Story][Preload] GatherPorts 异常 节点:{0} err:{1}";
											num = 1;
										}
										continue;
									}
									case 1:
									{
										obj3 = obj4;
										Node node = node2;
										TraceRt.ViewEnter((152531149));
										obj5 = ((Node)(node)).name;
										TraceRt.ViewExit();
										goto IL_017a;
									}
									case 2:
										obj3 = obj4;
										obj5 = null;
										goto IL_017a;
									case 0:
										{
											Log.LogError((string)(ZString.Format((string)(obj), (string)(obj2), (Exception)(ex2))));
											break;
										}
										IL_017a:
										obj2 = obj5;
										obj = obj3;
										num = 0;
										continue;
									}
									break;
								}
							}
						}
						num = 1;
						goto IL_01ac;
					}
					IL_01ac:
					while (true)
					{
						switch (num)
						{
						case 0:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_036c;
						case 3:
							goto IL_0214;
						case 2:
							{
								if (list[num3] is FlowNode flowNode2)
								{
									try
									{
										switch (0)
										{
										default:
											TraceRt.ViewEnter((1256186887 ^ 0x41B4E3C3));
											((FlowNode)(flowNode2)).BindPorts();
											TraceRt.ViewExit();
											break;
										}
									}
									catch (Exception ex3)
									{
										num = 3;
										while (true)
										{
											object obj8;
											object obj10;
											switch (num)
											{
											case 1:
												obj8 = obj9;
												obj10 = null;
												goto IL_031f;
											default:
											{
												ex4 = ex3;
												Node node6 = list[num3];
												if (node6 == null)
												{
													node5 = node6;
													obj9 = "[Story][Preload] BindPorts 异常 节点:{0} err:{1}";
													num = 1;
												}
												else
												{
													node5 = node6;
													obj9 = "[Story][Preload] BindPorts 异常 节点:{0} err:{1}";
													num = 0;
												}
												continue;
											}
											case 0:
											{
												obj8 = obj9;
												Node node4 = node5;
												TraceRt.ViewEnter((475991025));
												obj10 = ((Node)(node4)).name;
												TraceRt.ViewExit();
												goto IL_031f;
											}
											case 2:
												{
													Log.LogError((string)(ZString.Format((string)(obj6), (string)(obj7), (Exception)(ex4))));
													break;
												}
												IL_031f:
												obj7 = obj10;
												obj6 = obj8;
												num = 2;
												continue;
											}
											break;
										}
									}
								}
								num = 1;
								goto IL_0352;
							}
							IL_0384:
							num3 += 1;
							goto IL_036c;
							IL_0352:
							switch (num)
							{
							case 0:
								break;
							default:
								goto IL_0384;
							}
							if (num3 < list.Count)
							{
								num = 2;
								continue;
							}
							return;
							IL_036c:
							num = 0;
							goto IL_0352;
						}
						break;
						IL_0214:
						if (num2 >= list.Count)
						{
							num = 0;
							continue;
						}
						goto IL_0067;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_020b;
					IL_020b:
					num = 3;
					goto IL_01ac;
					IL_0067:
					num = 1;
					break;
				}
			}
		}

		public unsafe static void GatherCutsceneDependencies(int storyID, StoryInfo info, LogicStartArgs logicArgs, List<string> lstRes, List<Func<ETTask>> lstTask)
		{
			switch ((info == null) ? 0 : 1)
			{
			default:
				Log.LogError((string)("[Story] 剧情加载失败，剧情id：{0}"), (storyID));
				break;
			case 1:
			{
				List<TriggerGroupInfo>.Enumerator enumerator = info.triggerGroups.GetEnumerator();
				try
				{
					IStageDependencyProvider stageDependencyProvider = default;
					StageActorNode stageActorNode2 = default;
					Node current = default;
					CutsceneNodeBase cutsceneNodeBase2 = default;
					ICutsceneDependencyProvider cutsceneDependencyProvider = default;
					List<string> list = default;
					List<Func<ETTask>> list2 = default;
					DisplayNode displayNode = default;
					int num2 = default;
					CutsceneResourceManifest cutsceneResourceManifest2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						List<TriggerGraph>.Enumerator enumerator2 = enumerator.Current.graphs.GetEnumerator();
						try
						{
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
									List<Node>.Enumerator enumerator3 = ((Graph)(enumerator2.Current)).allNodes.GetEnumerator();
									try
									{
										while (true)
										{
											IL_03da:
											int num = 1;
											while (true)
											{
												switch (num)
												{
												case 0:
													((IStageDependencyProvider)(stageDependencyProvider)).GetStageDependencies((StageActorNode)(stageActorNode2), (List<string>)(lstRes));
													break;
												default:
												{
													Node node = current;
													TraceRt.ViewEnter((256932300));
													string text = ((Node)(node)).name;
													TraceRt.ViewExit();
													Log.LogError((string)("[Story] 节点无ICutsceneDependencyProvider，节点id：{0}"), (string)(text));
													break;
												}
												case 2:
												{
													StageActorNode stageActorNode = stageActorNode2;
													TraceRt.ViewEnter((457963220));
													AFlowNodeHandler aFlowNodeHandler2 = ((Node)(stageActorNode)).GetHandler<AFlowNodeHandler>();
													TraceRt.ViewExit();
													stageDependencyProvider = aFlowNodeHandler2 as IStageDependencyProvider;
													if (stageDependencyProvider != null)
													{
														num = 0;
														continue;
													}
													break;
												}
												case 4:
													stageActorNode2 = current as StageActorNode;
													if (stageActorNode2 != null)
													{
														num = 2;
														continue;
													}
													break;
												case 1:
													{
														if (!enumerator3.MoveNext())
														{
															goto end_IL_0308;
														}
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 0:
																break;
															default:
																goto IL_0132;
															case 2:
																goto end_IL_00c8;
															}
															CutsceneNodeBase cutsceneNodeBase = cutsceneNodeBase2;
															TraceRt.ViewEnter((237314347));
															AFlowNodeHandler aFlowNodeHandler = ((Node)(cutsceneNodeBase)).GetHandler<AFlowNodeHandler>();
															TraceRt.ViewExit();
															cutsceneDependencyProvider = aFlowNodeHandler as ICutsceneDependencyProvider;
															if (cutsceneDependencyProvider != null)
															{
																num = 2;
																continue;
															}
															goto IL_0339;
															IL_0132:
															current = enumerator3.Current;
															cutsceneNodeBase2 = current as CutsceneNodeBase;
															if (cutsceneNodeBase2 != null)
															{
																num = 0;
																continue;
															}
															goto IL_03ce;
															continue;
															end_IL_00c8:
															break;
														}
														VGame.Core.Pool.PooledObject<List<string>> pooledObject = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
														try
														{
															switch (0)
															{
															default:
															{
																VGame.Core.Pool.PooledObject<List<Func<ETTask>>> pooledObject2 = VGame.Core.Pool.ListPool<Func<ETTask>>.Get(out *(List<Func<ETTask>>*)((UIntPtr)(&list2)));
																try
																{
																	num = 3;
																	while (true)
																	{
																		switch (num)
																		{
																		case 4:
																			displayNode.preloadStoryID = storyID;
																			goto IL_0227;
																		case 1:
																			num2 = 0;
																			goto IL_01b7;
																		case 0:
																			lstTask.Add(list2[num2]);
																			num2 = ExprUtility.Add((num2), (1));
																			goto IL_01b7;
																		case 5:
																			((CutsceneResourceManifest)(cutsceneResourceManifest2)).AppendInitialResources((List<string>)(lstRes));
																			goto case 2;
																		default:
																			displayNode = cutsceneNodeBase2 as DisplayNode;
																			if (displayNode != null)
																			{
																				num = 4;
																				continue;
																			}
																			goto IL_0227;
																		case 6:
																		{
																			CutsceneResourceManifest cutsceneResourceManifest = ((ICutsceneDependencyProvider)(cutsceneDependencyProvider)).GetCutsceneDependencies((CutsceneNodeBase)(cutsceneNodeBase2), (List<string>)(list), (List<Func<ETTask>>)(list2));
																			if (cutsceneResourceManifest == null)
																			{
																				cutsceneResourceManifest2 = cutsceneResourceManifest;
																				num = 2;
																			}
																			else
																			{
																				cutsceneResourceManifest2 = cutsceneResourceManifest;
																				num = 5;
																			}
																			continue;
																		}
																		case 7:
																			if (num2 >= list2.Count)
																			{
																				break;
																			}
																			num = 0;
																			continue;
																		case 2:
																			{
																				num = 1;
																				continue;
																			}
																			IL_01b7:
																			num = 7;
																			continue;
																			IL_0227:
																			num = 6;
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
																		((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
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
														break;
													}
													IL_03ce:
													num = 4;
													continue;
													IL_0339:
													num = 3;
													continue;
												}
												goto IL_03da;
												continue;
												end_IL_0308:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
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

		public static void GatherCutsceneManifestConfigs(StoryInfo info, List<string> configs)
		{
			if (info == null || configs == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<TriggerGroupInfo>.Enumerator enumerator = info.triggerGroups.GetEnumerator();
				try
				{
					object obj6 = default;
					GameObject gameObject = default;
					CutsceneNodeBase cutsceneNodeBase5 = default;
					object obj10 = default;
					object obj2 = default;
					object obj5 = default;
					CutsceneNodeBase cutsceneNodeBase = default;
					string text = default;
					ObjectInfo objectInfo2 = default;
					CutsceneNodeBase cutsceneNodeBase4 = default;
					int num2 = default;
					CutsceneNodeBase cutsceneNodeBase2 = default;
					CultivationDisplayNode cultivationDisplayNode = default;
					GameObject gameObject4 = default;
					ObjectInfo objectInfo = default;
					CultivationDisplayGlobalNode cultivationDisplayGlobalNode = default;
					object obj9 = default;
					object obj8 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						List<TriggerGraph>.Enumerator enumerator2 = enumerator.Current.graphs.GetEnumerator();
						try
						{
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
									List<Node>.Enumerator enumerator3 = ((Graph)(enumerator2.Current)).allNodes.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0281:
											int num = 29;
											while (true)
											{
												object obj;
												object obj12;
												CutsceneNodeBase cutsceneNodeBase3;
												object obj4;
												object obj3;
												switch (num)
												{
												case 12:
												{
													GameObject obj13 = obj6 as GameObject;
													if ((object)obj13 == null)
													{
														gameObject = obj13;
														num = 7;
													}
													else
													{
														gameObject = obj13;
														num = 14;
													}
													continue;
												}
												case 26:
												{
													GameObject gameObject2;
													((CutsceneNodeBase)(cutsceneNodeBase5)).cutscenePrefab = (GameObject)(gameObject2 = obj10 as GameObject);
													goto IL_0315;
												}
												case 11:
												{
													object obj11 = obj2;
													if (obj11 == null)
													{
														obj5 = obj11;
														num = 17;
													}
													else
													{
														obj5 = obj11;
														num = 1;
													}
													continue;
												}
												case 25:
												{
													CutsceneNodeBase cutsceneNodeBase6 = cutsceneNodeBase;
													ObjectInfo objectInfo4 = AssetCache.GetCacheObject((string)(text));
													if (objectInfo4 == null)
													{
														objectInfo2 = objectInfo4;
														cutsceneNodeBase4 = cutsceneNodeBase6;
														num = 10;
													}
													else
													{
														objectInfo2 = objectInfo4;
														cutsceneNodeBase4 = cutsceneNodeBase6;
														num = 2;
													}
													continue;
												}
												case 19:
													num2 += 1;
													goto IL_03d8;
												case 5:
													text = cutsceneNodeBase2.res;
													if (string.IsNullOrEmpty(text))
													{
														num = 18;
														continue;
													}
													goto IL_0226;
												case 13:
													cultivationDisplayNode = cutsceneNodeBase2 as CultivationDisplayNode;
													num = ((cultivationDisplayNode != null) ? 16 : 5);
													continue;
												case 7:
													obj = null;
													goto IL_043b;
												case 9:
													obj12 = ((GameObject)(gameObject4)).GetComponent<Cutscene>();
													goto IL_04b1;
												case 17:
													num = 19;
													continue;
												case 23:
												{
													ObjectInfo objectInfo3 = AssetCache.GetCacheObject((string)(cultivationDisplayNode.cutscenePreloadPaths[num2]));
													if (objectInfo3 == null)
													{
														objectInfo = objectInfo3;
														num = 4;
													}
													else
													{
														objectInfo = objectInfo3;
														num = 24;
													}
													continue;
												}
												case 18:
													cultivationDisplayGlobalNode = cutsceneNodeBase2 as CultivationDisplayGlobalNode;
													if (cultivationDisplayGlobalNode != null)
													{
														num = 15;
														continue;
													}
													goto IL_0226;
												case 27:
													((Cutscene)(obj9)).GetManifestConfigDependencies((List<string>)(configs));
													break;
												case 6:
													break;
												case 29:
													if (!enumerator3.MoveNext())
													{
														goto end_IL_00b3;
													}
													num = 21;
													continue;
												case 10:
													cutsceneNodeBase3 = cutsceneNodeBase4;
													obj4 = null;
													goto IL_0485;
												case 15:
													text = ((CultivationDisplayGlobalNode)(cultivationDisplayGlobalNode)).GetGlobalCutscenePath();
													goto IL_0226;
												case 28:
												{
													GameObject gameObject3 = ((CutsceneNodeBase)(cutsceneNodeBase2)).cutscenePrefab;
													if ((object)gameObject3 == null)
													{
														gameObject4 = gameObject3;
														num = 3;
													}
													else
													{
														gameObject4 = gameObject3;
														num = 9;
													}
													continue;
												}
												case 20:
													if (num2 < cultivationDisplayNode.cutscenePreloadPaths.Count)
													{
														num = 23;
														continue;
													}
													break;
												case 3:
													obj12 = null;
													goto IL_04b1;
												case 0:
												{
													object obj7 = obj8;
													if (obj7 == null)
													{
														obj9 = obj7;
														num = 6;
													}
													else
													{
														obj9 = obj7;
														num = 27;
													}
													continue;
												}
												case 4:
													obj3 = null;
													goto IL_0411;
												case 1:
													((Cutscene)(obj5)).GetManifestConfigDependencies((List<string>)(configs));
													goto case 17;
												case 2:
													cutsceneNodeBase3 = cutsceneNodeBase4;
													obj4 = objectInfo2.obj;
													goto IL_0485;
												default:
													cutsceneNodeBase2 = enumerator3.Current as CutsceneNodeBase;
													if (cutsceneNodeBase2 != null)
													{
														num = 13;
														continue;
													}
													break;
												case 24:
													obj3 = objectInfo.obj;
													goto IL_0411;
												case 16:
													num2 = ExprUtility.Multiply((-1691519837), (0));
													goto IL_03d8;
												case 14:
													obj = ((GameObject)(gameObject)).GetComponent<Cutscene>();
													goto IL_043b;
												case 22:
													cutsceneNodeBase = cutsceneNodeBase2;
													if ((object)((CutsceneNodeBase)(cutsceneNodeBase)).cutscenePrefab == null)
													{
														num = 25;
														continue;
													}
													goto IL_0315;
												case 8:
													{
														if (!string.IsNullOrEmpty(text))
														{
															num = 22;
															continue;
														}
														break;
													}
													IL_043b:
													obj2 = obj;
													num = 11;
													continue;
													IL_0411:
													obj6 = obj3;
													num = 12;
													continue;
													IL_0315:
													num = 28;
													continue;
													IL_0226:
													num = 8;
													continue;
													IL_0485:
													obj10 = obj4;
													cutsceneNodeBase5 = cutsceneNodeBase3;
													num = 26;
													continue;
													IL_03d8:
													num = 20;
													continue;
													IL_04b1:
													obj8 = obj12;
													num = 0;
													continue;
												}
												goto IL_0281;
												continue;
												end_IL_00b3:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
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

		public static void ApplyServerStoryVariables(StoryComponent storyComp, StoryInfo info)
		{
			if (storyComp == null || info == null)
			{
				return;
			}
			int num = 0;
			Scene scene = default;
			StoryVariableComponent storyVariableComponent = default;
			object obj3 = default;
			object obj2 = default;
			Variable<StoryVariable> variable = default;
			GlobalStoryFieldType result = default;
			KeyValuePair<string, Variable> current = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				case 2:
					Log.Error((string)("[Story][Preload] StoryVariableComponent is null, skip ApplyServerStoryVariables"));
					return;
				case 4:
					obj4 = ((Entity)(scene)).GetComponent<StoryVariableComponent>();
					goto IL_00c5;
				case 3:
					obj4 = null;
					goto IL_00c5;
				case 6:
				{
					Scene scene2 = ((Entity)(storyComp)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 3;
					}
					else
					{
						scene = scene2;
						num = 4;
					}
					break;
				}
				default:
					if (info.localBlackboard == null)
					{
						return;
					}
					num = 6;
					break;
				case 5:
					storyVariableComponent = (StoryVariableComponent)obj3;
					num = ((storyVariableComponent == null) ? 2 : 1);
					break;
				case 1:
					{
						Dictionary<string, Variable>.Enumerator enumerator = ((BlackboardSource)(info.localBlackboard)).variables.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									object obj;
									switch (num)
									{
									case 1:
										if (obj2 != null)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										((Variable<StoryVariable>)(variable)).value.Value = ((StoryVariableComponent)(storyVariableComponent)).GetVariableValue((GlobalStoryFieldType)((int)result));
										break;
									default:
										Log.Error((string)(ZString.Format((string)("[Story][Preload] Variable name:{0} not exist in TbGlobalStoryVarConfig"), (string)(current.Key))));
										break;
									case 3:
										variable = ((IBlackboard)(info.localBlackboard)).GetVariable<StoryVariable>((string)(current.Key));
										if (variable == null)
										{
											obj = null;
											goto IL_0341;
										}
										num = 5;
										continue;
									case 4:
										if (Enum.TryParse<GlobalStoryFieldType>(current.Key, out result))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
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
												goto end_IL_00f2;
											}
											current = enumerator.Current;
											if (((Variable)(current.Value)).varType != typeof(StoryVariable))
											{
												goto end_IL_0236;
											}
											num = 0;
											continue;
											end_IL_00f2:
											break;
										}
										bool flag = (byte)(1) != 0;
										List<cfg.story.GlobalStoryField>.Enumerator enumerator2 = ((TbGlobalStoryField)(((Tables)(CfgManager.tables)).TbGlobalStoryField)).DataList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_01ae:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_0183;
														}
														num = 2;
														continue;
													case 0:
														flag = (byte)(0) != 0;
														goto end_IL_0183;
													}
													if (((cfg.story.GlobalStoryField)(enumerator2.Current)).GlobalStoryVarName.ToString() == current.Key)
													{
														num = 0;
														continue;
													}
													goto IL_01ae;
													continue;
													end_IL_0183:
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
										num = ((!flag) ? 4 : 6);
										continue;
									}
									case 5:
										{
											obj = ((Variable<StoryVariable>)(variable)).value;
											goto IL_0341;
										}
										IL_0341:
										obj2 = obj;
										num = 1;
										continue;
										end_IL_0236:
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
					IL_00c5:
					obj3 = obj4;
					num = 5;
					break;
				}
			}
		}

		public static StoryInfo ResolveStoryInfo(StoryComponent storyComp, int storyID)
		{
			int num;
			if (storyComp != null)
			{
				num = 3;
				goto IL_000b;
			}
			object obj = null;
			goto IL_00e4;
			IL_000b:
			object obj6 = default;
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				StoryInfo storyInfo2;
				object obj2;
				switch (num)
				{
				case 5:
				{
					object obj5 = obj6;
					if (obj5 == null)
					{
						obj3 = obj5;
						num = 1;
					}
					else
					{
						obj3 = obj5;
						num = 0;
					}
					continue;
				}
				case 4:
					storyInfo2 = (StoryInfo)obj4;
					if (storyInfo2 == null)
					{
						num = 2;
						continue;
					}
					goto IL_0115;
				case 2:
				{
					string text = PathUtil.GetStoryPath((storyID), (((byte)(1))) != 0);
					int num2 = 1;
					TraceRt.ViewEnter((329908365));
					StoryInfo storyInfo = SerializeHelper.Deserialize<StoryInfo>((string)(text), (((byte)num2)) != 0);
					TraceRt.ViewExit();
					storyInfo2 = storyInfo;
					goto IL_0115;
				}
				case 1:
					obj2 = null;
					goto IL_0108;
				case 0:
					{
						obj2 = ((Story)(obj3)).StoryInfo;
						goto IL_0108;
					}
					IL_0108:
					obj4 = obj2;
					num = 4;
					continue;
					IL_0115:
					return storyInfo2;
				}
				break;
			}
			obj = ((StoryComponent)(storyComp)).GetPrepareStory((storyID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			goto IL_00e4;
			IL_00e4:
			obj6 = obj;
			num = 5;
			goto IL_000b;
		}

		public static StoryInfo GetStoryInfo(StoryComponent storyComp, int storyID)
		{
			object obj;
			if (storyComp == null)
			{
				obj = null;
				goto IL_00d4;
			}
			int num = 4;
			goto IL_000b;
			IL_000b:
			VGame.Model.Story story = default;
			object obj6 = default;
			object obj8 = default;
			object obj5 = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj7;
				switch (num)
				{
				case 7:
					return ((Story)(story)).StoryInfo;
				case 5:
					if (obj6 != null)
					{
						num = 7;
						continue;
					}
					if (storyComp == null)
					{
						obj3 = null;
						goto IL_00ec;
					}
					num = 3;
					continue;
				case 2:
					story = (VGame.Model.Story)obj8;
					if (story == null)
					{
						obj7 = null;
						goto IL_00e0;
					}
					num = 6;
					continue;
				case 6:
					obj7 = ((Story)(story)).StoryInfo;
					goto IL_00e0;
				case 0:
				{
					object obj4 = obj5;
					if (obj4 == null)
					{
						obj2 = obj4;
						num = 1;
					}
					else
					{
						obj2 = obj4;
						num = 8;
					}
					continue;
				}
				case 3:
					obj3 = ((StoryComponent)(storyComp)).GetPrepareStory((storyID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00ec;
				case 1:
					return null;
				case 8:
					{
						return ((Story)(obj2)).StoryInfo;
					}
					IL_00ec:
					obj5 = obj3;
					num = 0;
					continue;
					IL_00e0:
					obj6 = obj7;
					num = 5;
					continue;
				}
				break;
			}
			obj = ((StoryComponent)(storyComp)).GetStory((storyID));
			goto IL_00d4;
			IL_00d4:
			obj8 = obj;
			num = 2;
			goto IL_000b;
		}

		public static ALoader GetStoryLoader(StoryComponent storyComp, int storyID)
		{
			if (storyComp == null)
			{
				return null;
			}
			int num = 2;
			VGame.Model.Story story3 = default;
			VGame.Model.Story story2 = default;
			while (true)
			{
				VGame.Model.Story story4;
				switch (num)
				{
				case 3:
					Log.LogError((string)("[Story] GetStoryLoader 找不到剧情实体，StoryID：{0}"), (storyID));
					return null;
				case 4:
					story4 = ((StoryComponent)(storyComp)).GetStory((storyID));
					goto IL_0094;
				default:
					story4 = ((StoryComponent)(storyComp)).GetPrepareStory((storyID), (((byte)(0))) != 0);
					if (story4 == null)
					{
						story3 = story4;
						num = 4;
						break;
					}
					goto IL_0094;
				case 1:
					story2 = story3;
					num = ((story2 == null) ? 3 : 0);
					break;
				case 0:
					{
						VGame.Model.Story story = story2;
						TraceRt.ViewEnter((509536057));
						StoryResourceScopeComponent storyResourceScopeComponent = ((Entity)(story)).GetOrAddComponent<StoryResourceScopeComponent>();
						TraceRt.ViewExit();
						return ((StoryResourceScopeComponent)(storyResourceScopeComponent)).AcquireLoader((string)(ZString.Format((string)("StoryLoader_{0}_{1}"), (((Story)(story2)).StoryId), (((Entity)(story2)).Id))));
					}
					IL_0094:
					story3 = story4;
					num = 1;
					break;
				}
			}
		}
	}
}
