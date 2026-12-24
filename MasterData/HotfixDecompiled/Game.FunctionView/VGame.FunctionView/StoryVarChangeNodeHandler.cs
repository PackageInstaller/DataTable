namespace VGame.FunctionView
{
	public class StoryVarChangeNodeHandler : StoryServerCmdNodeHandlerBase<StoryVarChangeNode>
	{
		public const int StatusIconScale = 1180;

		private static int DefaultTextID_Pressure => ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).DefaultTextIDPressure;

		private static int DefaultTextID_Relationship => ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).DefaultTextIDRelationship;

		private static int DefaultTextID_AddStatus => ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).DefaultTextIDAddStatus;

		private static int DefaultTextID_RemoveStatus => ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).DefaultTextIDRemoveStatus;

		private static int DefaultTextID_Fans => ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).DefaultTextIDFans;

		private static int DefaultTextID_PT => ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).DefaultTextIDPT;

		protected unsafe override void Exec(Flow flow, StoryVarChangeNode node)
		{
			int num = 1;
			CStoryVar cStoryVar = default;
			StoryVarCmd current = default;
			while (true)
			{
				switch (num)
				{
				default:
					((Story)(((Node)(((Flow*)((nint)(&flow)))->node)).GraphAgent<Story>())).AddOption((StoryCmdNodeBase)(node));
					cStoryVar = ((TbStoryVar)(((Tables)(CfgManager.tables)).TbStoryVar)).GetOrDefault((node.VarChangeID));
					num = ((cStoryVar == null) ? 0 : 2);
					break;
				case 0:
				{
					FlowOutput output2 = node.output;
					Flow flow3 = flow;
					TraceRt.ViewEnter((100582949));
					((FlowOutput)(output2)).Call((flow3));
					TraceRt.ViewExit();
					return;
				}
				case 2:
				{
					List<StoryVarCmd>.Enumerator enumerator = ((CStoryVar)(cStoryVar)).ChangeList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0105:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((StoryVarCmd)(current)).ShowTips)
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_00ca;
								case 0:
									StoryVarChangeNodeHandler.ShowTipsByReward((StoryVarCmd)(current));
									break;
								}
								goto IL_0105;
								continue;
								end_IL_00ca:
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
					}
					FlowOutput output = node.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((527984095));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		private unsafe static void ShowTipsByReward(StoryVarCmd item)
		{
			int num = 6;
			cfg.StoryReward.AddOrRemoveStatus addOrRemoveStatus = default;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			ChangeRelation changeRelation = default;
			cfg.StoryReward.RewardBase rewardBase = default;
			int ipId = default;
			ChangePT changePT = default;
			int ipId3 = default;
			ChangePressure changePressure = default;
			object obj2 = default;
			object obj = default;
			object obj4 = default;
			ChangeFans changeFans = default;
			int ipId2 = default;
			TipsWildcardContext tipsWildcardContext3 = default;
			int num3 = default;
			while (true)
			{
				LeftTopTipsArgs leftTopTipsArgs;
				int num5;
				object obj3;
				string text;
				switch (num)
				{
				case 0:
					Log.LogError((string)("StoryVar tips: statusID {0} not found"), (((cfg.StoryReward.AddOrRemoveStatus)(addOrRemoveStatus)).StatusID));
					return;
				case 11:
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((((cfg.StoryReward.AddOrRemoveStatus)(addOrRemoveStatus)).StatusID));
					num = ((cCultivationStatus != null) ? 20 : 0);
					break;
				case 4:
					changeRelation = rewardBase as ChangeRelation;
					num = ((changeRelation != null) ? 14 : 8);
					break;
				case 1:
				{
					TipsWildcardContext tipsWildcardContext2 = new TipsWildcardContext
					{
						IpId = ipId,
						ValueChange = ((ChangeRelation)(changeRelation)).ChangeValue,
						HasValueChange = ((byte)(1) != 0)
					};
					leftTopTipsArgs = new LeftTopTipsArgs(Lang.GetText((StoryVarChangeNodeHandler.PickTextID((((StoryVarCmd)(item)).TipsTextID), (StoryVarChangeNodeHandler.DefaultTextID_Relationship))), (((byte)(0))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)2, null, (ELeftTopTipsStatus)(0), 3000, 0, 0, 0, 1000, (ELeftTopTipsRightTopIcon)ExprUtility.Multiply((-1691519837), (0)), (ETextStyle)-1, (byte)(0) != 0);
					UIHelper.ShowTipsLeftTop((((LeftTopTipsArgs*)((nint)(&leftTopTipsArgs)))->WithWildcardCtx((tipsWildcardContext2))));
					return;
				}
				case 15:
					changePT = rewardBase as ChangePT;
					num = ((changePT == null) ? 13 : 16);
					break;
				case 2:
					num5 = StoryVarChangeNodeHandler.DefaultTextID_RemoveStatus;
					goto IL_0825;
				case 12:
				{
					TipsWildcardContext tipsWildcardContext4 = new TipsWildcardContext
					{
						IpId = ipId3,
						ValueChange = ((ChangePressure)(changePressure)).ChangeValue,
						HasValueChange = ((byte)(1) != 0)
					};
					leftTopTipsArgs = new LeftTopTipsArgs(Lang.GetText((StoryVarChangeNodeHandler.PickTextID((((StoryVarCmd)(item)).TipsTextID), (StoryVarChangeNodeHandler.DefaultTextID_Pressure))), (((byte)(0))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)7, null, (ELeftTopTipsStatus)(0), 3000, 0, 0, 0, ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)ExprUtility.Multiply((-1691519837), (0)), (ETextStyle)-1, (byte)(0) != 0);
					UIHelper.ShowTipsLeftTop((((LeftTopTipsArgs*)((nint)(&leftTopTipsArgs)))->WithWildcardCtx((tipsWildcardContext4))));
					return;
				}
				case 18:
					Log.LogError((string)(obj2), (string)(obj));
					return;
				case 7:
					if (StoryVarChangeNodeHandler.TryResolveTipsIp((((ChangePressure)(changePressure)).ShowOrder), (IPCharacterEnum)((int)((ChangePressure)(changePressure)).IpId), out *(int*)((UIntPtr)(&ipId3))))
					{
						num = 12;
						break;
					}
					return;
				case 14:
					if (StoryVarChangeNodeHandler.TryResolveTipsIp((((ChangeRelation)(changeRelation)).FirstShowOrder), (IPCharacterEnum)((int)((ChangeRelation)(changeRelation)).FirstIpId), out *(int*)((UIntPtr)(&ipId))))
					{
						num = 1;
						break;
					}
					return;
				case 3:
					obj3 = obj4;
					text = rewardBase.GetType().FullName;
					goto IL_084f;
				case 21:
				{
					TipsWildcardContext tipsWildcardContext5 = new TipsWildcardContext
					{
						ValueChange = ((ChangeFans)(changeFans)).ChangeValue,
						HasValueChange = ((byte)(1) != 0)
					};
					leftTopTipsArgs = new LeftTopTipsArgs(Lang.GetText((StoryVarChangeNodeHandler.PickTextID((((StoryVarCmd)(item)).TipsTextID), (StoryVarChangeNodeHandler.DefaultTextID_Fans))), (((byte)(0))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)6, null, (ELeftTopTipsStatus)(0), 3000, 0, 0, 0, ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					UIHelper.ShowTipsLeftTop((((LeftTopTipsArgs*)((nint)(&leftTopTipsArgs)))->WithWildcardCtx((tipsWildcardContext5))));
					return;
				}
				case 20:
					if (StoryVarChangeNodeHandler.TryResolveTipsIp((((cfg.StoryReward.AddOrRemoveStatus)(addOrRemoveStatus)).ShowOrder), (IPCharacterEnum)((int)((cfg.StoryReward.AddOrRemoveStatus)(addOrRemoveStatus)).IpId), out *(int*)((UIntPtr)(&ipId2))))
					{
						num = 9;
						break;
					}
					return;
				default:
					rewardBase = ((StoryVarCmd)(item)).StoryRewardInfo;
					changePressure = rewardBase as ChangePressure;
					num = ((changePressure != null) ? 7 : 4);
					break;
				case 8:
					addOrRemoveStatus = rewardBase as cfg.StoryReward.AddOrRemoveStatus;
					num = ((addOrRemoveStatus != null) ? 11 : 17);
					break;
				case 10:
					if (rewardBase != null)
					{
						obj4 = "StoryVar tips: unsupported StoryRewardInfo type {0}, please add default tips text and icon rule. 文案责任人:mika";
						num = 3;
					}
					else
					{
						obj4 = "StoryVar tips: unsupported StoryRewardInfo type {0}, please add default tips text and icon rule. 文案责任人:mika";
						num = 19;
					}
					break;
				case 9:
					tipsWildcardContext3 = new TipsWildcardContext
					{
						IpId = ipId2,
						StatusID = ((cfg.StoryReward.AddOrRemoveStatus)(addOrRemoveStatus)).StatusID,
						HasStatus = ((byte)(1) != 0)
					};
					if (((cfg.StoryReward.AddOrRemoveStatus)(addOrRemoveStatus)).AddOrRemove)
					{
						num5 = StoryVarChangeNodeHandler.DefaultTextID_AddStatus;
						goto IL_0825;
					}
					num = 2;
					break;
				case 19:
					obj3 = obj4;
					text = "null";
					goto IL_084f;
				case 5:
				{
					int num2 = num3;
					int num4 = StoryVarChangeNodeHandler.PickTextID((((StoryVarCmd)(item)).TipsTextID), (num2));
					leftTopTipsArgs = new LeftTopTipsArgs(iconPath: IconUtils.GetStatusIconPath((string)(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Icon)), tips: Lang.GetText((num4), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0), eTips: (ELeftTopTips)3, eIcon: (ELeftTopTipsIcon)ExprUtility.Multiply((-1691519837), (0)), eLeftTopTipsStatus: (ELeftTopTipsStatus)ExprUtility.Multiply((-1691519837), (0)), duration: 3000, soundID: ExprUtility.Multiply((-1691519837), (0)), curProgress: ExprUtility.Multiply((-1691519837), (0)), maxProgress: 0, iconScale: 1180, eFrontIcon: (ELeftTopTipsRightTopIcon)(0), textStyle: (ETextStyle)-1, replaceDefault: (byte)(0) != 0);
					UIHelper.ShowTipsLeftTop((((LeftTopTipsArgs*)((nint)(&leftTopTipsArgs)))->WithWildcardCtx((tipsWildcardContext3))));
					return;
				}
				case 17:
					changeFans = rewardBase as ChangeFans;
					num = ((changeFans == null) ? 15 : 21);
					break;
				case 16:
				{
					TipsWildcardContext tipsWildcardContext = new TipsWildcardContext
					{
						ValueChange = ((ChangePT)(changePT)).ChangeValue,
						HasValueChange = ((byte)(1) != 0)
					};
					leftTopTipsArgs = new LeftTopTipsArgs(Lang.GetText((StoryVarChangeNodeHandler.PickTextID((((StoryVarCmd)(item)).TipsTextID), (StoryVarChangeNodeHandler.DefaultTextID_PT))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)5, null, (ELeftTopTipsStatus)(0), 3000, ExprUtility.Multiply((-1691519837), (0)), 0, 0, 1000, (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)(0) != 0);
					UIHelper.ShowTipsLeftTop((((LeftTopTipsArgs*)((nint)(&leftTopTipsArgs)))->WithWildcardCtx((tipsWildcardContext))));
					return;
				}
				case 13:
					{
						if (!(rewardBase is RewardNone))
						{
							num = 10;
							break;
						}
						return;
					}
					IL_084f:
					obj = text;
					obj2 = obj3;
					num = 18;
					break;
					IL_0825:
					num3 = num5;
					num = 5;
					break;
				}
			}
		}

		private static bool TryResolveTipsIp(int showOrder, IPCharacterEnum configuredIp, out int resolvedIp)
		{
			int num = 3;
			IPCharacterEnum iPCharacterEnum = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					resolvedIp = -2;
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 5:
					iPCharacterEnum = StoryVarChangeNodeHandler.GetSlotCharacterEnum((showOrder));
					num = ((iPCharacterEnum == IPCharacterEnum.None) ? 7 : 4);
					continue;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					resolvedIp = (int)iPCharacterEnum;
					return (byte)(1) != 0;
				case 2:
					num = ((StoryVarChangeNodeHandler.GetSlotCharacterEnum((showOrder)) != configuredIp) ? 6 : 8);
					continue;
				case 1:
					resolvedIp = (int)configuredIp;
					return (byte)(1) != 0;
				case 8:
					resolvedIp = (int)configuredIp;
					return (byte)(1) != 0;
				}
				resolvedIp = 0;
				if (configuredIp != (IPCharacterEnum)-1 && configuredIp != IPCharacterEnum.None)
				{
					num = ((showOrder == 0) ? 1 : 2);
				}
				else
				{
					num = ((showOrder != 0) ? 5 : 0);
				}
			}
		}

		private static IPCharacterEnum GetSlotCharacterEnum(int showOrder)
		{
			int num = 2;
			Scene scene = default;
			StoryComponent storyComponent = default;
			object obj2 = default;
			CharacterTeamSlot characterTeamSlot = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					return (IPCharacterEnum)(0);
				case 5:
				{
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 12;
					}
					else
					{
						scene = scene2;
						num = 6;
					}
					break;
				}
				case 10:
					storyComponent = (StoryComponent)obj2;
					if (storyComponent != null)
					{
						num = 4;
						break;
					}
					goto IL_0118;
				case 8:
					characterTeamSlot = ((StoryComponent)(storyComponent)).CharacterSlots[num2];
					num = ((characterTeamSlot != null) ? 0 : 11);
					break;
				case 11:
					return (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
				case 4:
					if (((StoryComponent)(storyComponent)).CharacterSlots == null)
					{
						goto IL_0118;
					}
					num = 3;
					break;
				case 3:
					num2 = ExprUtility.Subtract((showOrder), (1));
					num = ((num2 >= ((StoryComponent)(storyComponent)).CharacterSlots.Count) ? 1 : 8);
					break;
				case 9:
					return (IPCharacterEnum)(0);
				case 12:
					obj = null;
					goto IL_01a5;
				case 1:
					return (IPCharacterEnum)(0);
				default:
					num = ((showOrder > ExprUtility.Multiply((-1691519837), (0))) ? 5 : 7);
					break;
				case 6:
					obj = ((Entity)(scene)).GetComponent<StoryComponent>();
					goto IL_01a5;
				case 0:
					{
						return ((CharacterTeamSlot)(characterTeamSlot)).GetCharacterEnum();
					}
					IL_0118:
					num = 9;
					break;
					IL_01a5:
					obj2 = obj;
					num = 10;
					break;
				}
			}
		}

		private static int PickTextID(int configuredId, int defaultId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (configuredId > 0)
					{
						goto IL_0049;
					}
					break;
				case 1:
					if (((TbText)(((Tables)(CfgManager.tables)).TbText)).GetOrDefault((configuredId)) != null)
					{
						return configuredId;
					}
					break;
				}
				break;
				IL_0049:
				num = 1;
			}
			return defaultId;
		}
	}
}
