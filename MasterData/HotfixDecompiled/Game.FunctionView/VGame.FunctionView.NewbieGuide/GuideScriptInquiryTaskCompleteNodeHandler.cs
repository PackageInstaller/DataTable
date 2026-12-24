namespace VGame.FunctionView.NewbieGuide
{
	public class GuideScriptInquiryTaskCompleteNodeHandler : AGuideBoolCondNodeHandler<GuideScriptInquiryTaskCompleteNode>
	{
		protected override bool Evaluate(GuideScriptInquiryTaskCompleteNode node)
		{
			int num = 4;
			CultivationInquiryStoryInfo cultivationInquiryStoryInfo = default;
			object obj3 = default;
			object obj4 = default;
			CultivationComponent cultivationComponent = default;
			object obj5 = default;
			CultivationInquiryInfo cultivationInquiryInfo = default;
			Scene scene = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			CultivationInquiryBigStoryInfo current = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 0:
					cultivationInquiryStoryInfo = (CultivationInquiryStoryInfo)obj3;
					obj4 = cultivationInquiryStoryInfo?.BigStoryInfo;
					num = 7;
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					cultivationComponent = (CultivationComponent)obj5;
					num = ((cultivationComponent == null) ? 9 : 12);
					break;
				case 7:
					num = ((obj4 == null) ? 6 : 5);
					break;
				case 5:
					num = ((cultivationInquiryStoryInfo.ScriptID != node.TargetScriptId) ? 15 : 13);
					break;
				case 3:
					obj = cultivationInquiryInfo.StoryInfo;
					goto IL_01e4;
				default:
				{
					Scene scene2 = ((Node)(node)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 10;
					}
					else
					{
						scene = scene2;
						num = 8;
					}
					break;
				}
				case 8:
					obj2 = ((Entity)(scene)).CultivationComp();
					goto IL_01ba;
				case 6:
					return (byte)(0) != 0;
				case 14:
				{
					CultivationInquiryInfo cultivationInquiryInfo2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetInquiryInfo();
					if (cultivationInquiryInfo2 == null)
					{
						cultivationInquiryInfo = cultivationInquiryInfo2;
						num = 1;
					}
					else
					{
						cultivationInquiryInfo = cultivationInquiryInfo2;
						num = 3;
					}
					break;
				}
				case 1:
					obj = null;
					goto IL_01e4;
				case 12:
					cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					num = ((cultivationScriptComponent == null) ? 2 : 14);
					break;
				case 10:
					obj2 = null;
					goto IL_01ba;
				case 15:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					{
						List<CultivationInquiryBigStoryInfo>.Enumerator enumerator = cultivationInquiryStoryInfo.BigStoryInfo.GetEnumerator();
						try
						{
							while (true)
							{
								IL_028d:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0215;
										}
										num = 2;
										continue;
									case 4:
										return (byte)(0) != 0;
									case 0:
										num = ((current.Status < 2) ? 4 : 3);
										continue;
									case 3:
										return GuideScriptInquiryTaskCompleteNodeHandler.IsRewardCoreBoxOwned((GuideScriptInquiryTaskCompleteNode)(node), (CultivationInquiryBigStoryInfo)(current));
									}
									current = enumerator.Current;
									if (current.InquiryStoryID == node.TargetTaskId)
									{
										num = 0;
										continue;
									}
									goto IL_028d;
									continue;
									end_IL_0215:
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
					IL_01e4:
					obj3 = obj;
					num = 0;
					break;
					IL_01ba:
					obj5 = obj2;
					num = 11;
					break;
				}
			}
		}

		private static bool IsRewardCoreBoxOwned(GuideScriptInquiryTaskCompleteNode node, CultivationInquiryBigStoryInfo bigStory)
		{
			object obj = bigStory?.RewardList;
			int num = 8;
			Scene scene2 = default;
			DungeonComponent dungeonComponent2 = default;
			object obj4 = default;
			TeamSaveData teamSaveData = default;
			object obj3 = default;
			Cfg.Cultivation.InquiryRewardBase current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
				{
					Scene scene = ((Node)(node)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 2;
					}
					else
					{
						scene2 = scene;
						num = 7;
					}
					break;
				}
				case 7:
				{
					DungeonComponent dungeonComponent = ((Entity)(scene2)).DungeonComp();
					if (dungeonComponent == null)
					{
						dungeonComponent2 = dungeonComponent;
						num = 5;
					}
					else
					{
						dungeonComponent2 = dungeonComponent;
						num = 6;
					}
					break;
				}
				case 9:
					num = ((obj4 == null) ? 1 : 3);
					break;
				case 5:
					obj2 = null;
					goto IL_0168;
				case 2:
					obj2 = null;
					goto IL_0168;
				case 6:
					obj2 = ((DungeonComponent)(dungeonComponent2)).GetTeamSaveData((((byte)(1))) != 0);
					goto IL_0168;
				case 4:
					return (byte)(0) != 0;
				default:
					num = ((obj != null) ? 0 : 4);
					break;
				case 10:
					teamSaveData = (TeamSaveData)obj3;
					obj4 = teamSaveData?.boardList;
					num = 9;
					break;
				case 3:
					{
						List<Cfg.Cultivation.InquiryRewardBase>.Enumerator enumerator = bigStory.RewardList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_020e:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (((Cfg.Cultivation.InquiryRewardBase)(current)).ValueCase == (Cfg.Cultivation.InquiryRewardBase.ValueOneofCase)(4))
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									case 4:
										if (!enumerator.MoveNext())
										{
											goto end_IL_019c;
										}
										num = 1;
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
										if (GuideScriptInquiryTaskCompleteNodeHandler.HasBoard((List<BoardInfo>)(teamSaveData.boardList), (((Cfg.Cultivation.UnlockBoard)(((Cfg.Cultivation.InquiryRewardBase)(current)).UnlockBoard)).BoardID)))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_020e;
									continue;
									end_IL_019c:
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
							_ => (byte)(0) != 0, 
						};
					}
					IL_0168:
					obj3 = obj2;
					num = 10;
					break;
				}
			}
		}

		private static bool HasBoard(List<BoardInfo> boardList, int boardID)
		{
			switch (0)
			{
			default:
			{
				List<BoardInfo>.Enumerator enumerator = boardList.GetEnumerator();
				try
				{
					BoardInfo current = default;
					while (true)
					{
						IL_0064:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								return (byte)(1) != 0;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 1;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0029;
								}
								num = 2;
								continue;
							case 1:
								if (current.boardID == boardID)
								{
									num = 3;
									continue;
								}
								break;
							}
							goto IL_0064;
							continue;
							end_IL_0029:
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
					_ => (byte)(0) != 0, 
				};
			}
			}
		}
	}
}
