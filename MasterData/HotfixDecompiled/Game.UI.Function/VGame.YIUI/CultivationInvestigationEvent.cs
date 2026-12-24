namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationInvestigationEvent : AEvent<Evt_CultivationLogicStoryPlayEnd>
	{
		protected override void Run(Scene scene, Evt_CultivationLogicStoryPlayEnd evt)
		{
			((CultivationInvestigationEvent)(this)).HandleInquiryComplete((Scene)(scene), (evt));
		}

		private void HandleInquiryComplete(Scene scene, Evt_CultivationLogicStoryPlayEnd evt)
		{
			int num = 7;
			object obj3 = default;
			object obj5 = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			List<CultivationInquiryLittleStoryInfo> list = default;
			object obj = default;
			int count = default;
			while (true)
			{
				object obj2;
				object obj4;
				switch (num)
				{
				case 0:
				{
					object obj6 = obj3;
					if (obj6 == null)
					{
						obj5 = obj6;
						num = 4;
					}
					else
					{
						obj5 = obj6;
						num = 2;
					}
					break;
				}
				case 4:
					obj2 = null;
					goto IL_00e4;
				default:
					cultivationScriptComponent = ((CultivationComponent)(((Entity)(scene)).CultivationComp())).ScriptComp();
					if (cultivationScriptComponent == null)
					{
						obj4 = null;
						goto IL_00ba;
					}
					num = 1;
					break;
				case 3:
					list = (List<CultivationInquiryLittleStoryInfo>)obj;
					if (list == null)
					{
						return;
					}
					num = 6;
					break;
				case 6:
					if (list.Count == 0)
					{
						return;
					}
					num = 5;
					break;
				case 2:
					obj2 = ((CultivationInquiryBigStoryInfo)obj5).StoryChapters;
					goto IL_00e4;
				case 1:
					obj4 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCurrentInvestigateStoryInfo();
					goto IL_00ba;
				case 5:
					{
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						List<CultivationInquiryLittleStoryInfo>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_012d:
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
										goto end_IL_0118;
									default:
										if (enumerator.Current.Complete == (1))
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										num2 += ExprUtility.Xor((-2097817526), (-2097817525));
										break;
									}
									goto IL_012d;
									continue;
									end_IL_0118:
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
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 2:
								UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(null, (ELeftTopTips)(0), (ELeftTopTipsIcon)(0), null, (ELeftTopTipsStatus)(0), 3000, 0, num2 + (1), count, ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)));
								return;
							case 3:
								UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(null, (ELeftTopTips)ExprUtility.Xor((-2097817526), (-2097817525)), (ELeftTopTipsIcon)(0), null, (ELeftTopTipsStatus)(0), 3000, ExprUtility.Multiply((-1691519837), (0)), ((CultivationScriptComponent)(cultivationScriptComponent)).GetCurrentCompleteInvestigateStoryCount() + (1), ((CultivationScriptComponent)(cultivationScriptComponent)).GetCurrentInvestigateStoryCount(), 1000, (ELeftTopTipsRightTopIcon)ExprUtility.Multiply((-1691519837), (0)), (ETextStyle)-1, (byte)(0) != 0)));
								goto IL_0285;
							case 0:
								if (list[num2].ChapterStoryID == evt.LogicID)
								{
									num = 1;
									continue;
								}
								return;
							case 1:
								{
									if (num2 + (1) == count)
									{
										num = 3;
										continue;
									}
									goto IL_0285;
								}
								IL_0285:
								num = 2;
								continue;
							}
							count = list.Count;
							if (num2 < count)
							{
								num = 0;
								continue;
							}
							return;
						}
					}
					IL_00e4:
					obj = obj2;
					num = 3;
					break;
					IL_00ba:
					obj3 = obj4;
					num = 0;
					break;
				}
			}
		}
	}
}
