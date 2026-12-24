namespace VGame.FunctionView
{
	public class TeammateChangeNodeHandler : StoryServerCmdNodeHandlerBase<TeammateChangeNode>
	{
		protected unsafe override void Exec(Flow flow, TeammateChangeNode node)
		{
						goto __obf_state_271_default;
			__obf_state_271_4:
				if (StoryCmdNodeUtil.IsTeamMateValid((ETeamMate)((int)node.Mate1), (IPCharacterEnum)((int)node.Mate1IP)))
				{
					goto __obf_state_271_3;
				}
				goto IL_0174;
			__obf_state_271_default:
				((Story)(((Node)(((Flow*)((nint)(&flow)))->node)).GraphAgent<Story>())).AddOption((StoryCmdNodeBase)(node));
				if (node.TipsOn)
				{
					goto __obf_state_271_0;
				}
				goto IL_0174;
			__obf_state_271_0:
				if (StoryCmdNodeUtil.IsTeamMateValid((ETeamMate)((int)node.Mate0), (IPCharacterEnum)((int)node.Mate0IP)))
				{
					goto __obf_state_271_4;
				}
				goto IL_0174;
			__obf_state_271_3:
				UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(Lang.GetText((node.TextID), (((byte)(0))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)ExprUtility.Multiply((-1691519837), (0)), null, (ELeftTopTipsStatus)(0), 3000, 0, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)));
				goto IL_0174;
			__obf_state_271_2:
				{
					FlowOutput output = node.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((123116969));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
			IL_0174:
				goto __obf_state_271_2;


		}
	}
}
