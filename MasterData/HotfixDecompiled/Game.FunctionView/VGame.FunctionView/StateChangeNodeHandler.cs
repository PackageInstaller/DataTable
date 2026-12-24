namespace VGame.FunctionView
{
	public class StateChangeNodeHandler : StoryServerCmdNodeHandlerBase<StateChangeNode>
	{
		protected unsafe override void Exec(Flow flow, StateChangeNode node)
		{
			int num = 6;
			string text3 = default;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					string text4 = ZString.Concat((string)("{"), (string)(ZString.Format((string)("spname:{0}"), ((int)(node.Mate0 + (1))))), (string)("}"));
					string text5 = ZString.Concat((string)("{"), (string)(ZString.Format((string)("state:{0}"), (node.StateID))), (string)("}"));
					text3 = ZString.Format((string)(text3), (string)(text4), (string)(TextUtils.GetStatusRichText((string)(text5))));
					goto IL_011e;
				}
				case 1:
					text3 = Lang.GetText((node.TextID), (((byte)(0))) != 0);
					num = ((node.Mate0 != (ETeamMate)(-2)) ? 4 : 0);
					break;
				case 2:
					if (((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Invisible == 0)
					{
						num = 1;
						break;
					}
					goto IL_0136;
				case 5:
				{
					string iconPath = IconUtils.GetStatusIconPath((string)(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Icon));
					UIHelper.ShowTipsLeftTop_30075((new LeftTopTipsArgs(EscapeCharUtil.ToEscape((string)(text3)), (ELeftTopTips)3, (ELeftTopTipsIcon)(0), iconPath, (ELeftTopTipsStatus)ExprUtility.Multiply((-1691519837), (0)), 3000, ExprUtility.Multiply((-1691519837), (0)), 0, 0, 1000, (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)(0) != 0)));
					goto IL_0136;
				}
				default:
					((Story)(((Node)(((Flow*)((nint)(&flow)))->node)).GraphAgent<Story>())).AddOption((StoryCmdNodeBase)(node));
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((node.StateID));
					if (node.TipsOn)
					{
						num = 7;
						break;
					}
					goto IL_0136;
				case 7:
					if (StoryCmdNodeUtil.IsTeamMateValid((ETeamMate)((int)node.Mate0), (IPCharacterEnum)((int)node.Mate0IP)) && cCultivationStatus != null)
					{
						num = 2;
						break;
					}
					goto IL_0136;
				case 0:
				{
					string text = ZString.Concat((string)("{"), (string)(ZString.Format((string)("character:{0}"), ((int)node.Mate0IP))), (string)("}"));
					string text2 = ZString.Concat((string)("{"), (string)(ZString.Format((string)("state:{0}"), (node.StateID))), (string)("}"));
					text3 = ZString.Format((string)(text3), (string)(text), (string)(TextUtils.GetStatusRichText((string)(text2))));
					goto IL_011e;
				}
				case 3:
					{
						FlowOutput output = node.output;
						Flow flow2 = flow;
						TraceRt.ViewEnter((268709176));
						((FlowOutput)(output)).Call((flow2));
						TraceRt.ViewExit();
						return;
					}
					IL_0136:
					num = 3;
					break;
					IL_011e:
					num = 5;
					break;
				}
			}
		}
	}
}
