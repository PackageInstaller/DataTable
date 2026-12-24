namespace VGame.Function
{
	public class StoryUtils
	{
		public static void GetLogicBranchList(int logicId, List<(string, string)> branchList)
		{
			int num = 1;
			CTbStoryLogic value = default;
			IStoryBranch storyBranch = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((TbStoryLogic)(((Tables)(CfgManager.tables)).TbStoryLogic)).DataMap.TryGetValue(logicId, out value))
					{
						return;
					}
					break;
				case 0:
				{
					List<CStoryLogicParam>.Enumerator enumerator = ((CTbStoryLogic)(value)).SubStoryLogicParamList.GetEnumerator();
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
							switch (0)
							{
							}
							int num2 = ((CStoryLogicParam)(enumerator.Current)).StoryID;
							string text = PathUtil.GetStoryPath((num2), (((byte)(1))) != 0);
							TraceRt.ViewEnter((ExprUtility.Xor((1539650797), (1185236695))));
							StoryInfo storyInfo = GraphFactory.CreateGraph<StoryInfo>((string)(text));
							TraceRt.ViewExit();
							List<TriggerGroupInfo>.Enumerator enumerator2 = storyInfo.triggerGroups.GetEnumerator();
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
										List<TriggerGraph>.Enumerator enumerator3 = enumerator2.Current.graphs.GetEnumerator();
										try
										{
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
													switch (0)
													{
													}
													List<Node>.Enumerator enumerator4 = ((Graph)(enumerator3.Current)).allNodes.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0194:
															num = 1;
															while (true)
															{
																switch (num)
																{
																default:
																	storyBranch = enumerator4.Current as IStoryBranch;
																	if (storyBranch != null)
																	{
																		num = 2;
																		continue;
																	}
																	break;
																case 2:
																	branchList.Add((((IStoryBranch)(storyBranch)).BranchName, ZString.Format((string)("{0}_{1}"), (num2), (((IStoryBranch)(storyBranch)).BranchID))));
																	break;
																case 1:
																	if (enumerator4.MoveNext())
																	{
																		num = 0;
																		continue;
																	}
																	goto end_IL_016b;
																}
																goto IL_0194;
																continue;
																end_IL_016b:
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
				num = 0;
			}
		}
	}
}
