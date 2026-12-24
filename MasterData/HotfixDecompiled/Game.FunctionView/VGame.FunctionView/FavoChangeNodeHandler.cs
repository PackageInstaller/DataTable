namespace VGame.FunctionView
{
	public class FavoChangeNodeHandler : StoryServerCmdNodeHandlerBase<FavoChangeNode>
	{
		protected unsafe override void Exec(Flow flow, FavoChangeNode node)
		{
						goto __obf_state_221_default;
			__obf_state_221_0:
				UIHelper.ShowTipsLeftTop_30075((new LeftTopTipsArgs(Lang.GetText((node.TextID), (((byte)(0))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)2, null, (ELeftTopTipsStatus)ExprUtility.Multiply((-1691519837), (0)), 3000, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), 0, 1000, (ELeftTopTipsRightTopIcon)ExprUtility.Multiply((-1691519837), (0)), (ETextStyle)-1, (byte)(0) != 0)));
				goto IL_00ea;
			__obf_state_221_default:
				((Story)(((Node)(((Flow*)((nint)(&flow)))->node)).GraphAgent<Story>())).AddOption((StoryCmdNodeBase)(node));
				if (node.TipsOn)
				{
					goto __obf_state_221_1;
				}
				goto IL_00ea;
			__obf_state_221_1:
				if (StoryCmdNodeUtil.IsTeamMateValid((ETeamMate)((int)node.Mate0), (IPCharacterEnum)((int)node.Mate0IP)))
				{
					goto __obf_state_221_4;
				}
				goto IL_00ea;
			__obf_state_221_4:
				if (StoryCmdNodeUtil.IsTeamMateValid((ETeamMateWithPlayer)((int)node.Mate1), (IPCharacterEnum)((int)node.Mate1IP)))
				{
					goto __obf_state_221_0;
				}
				goto IL_00ea;
			__obf_state_221_3:
				{
					FlowOutput output = node.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((ExprUtility.Multiply((1407823737), (833865623))));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
			IL_00ea:
				goto __obf_state_221_3;


		}
	}
}
