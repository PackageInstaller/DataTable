namespace VGame.FunctionView
{
	public class UseAssistNodeHandler : StoryServerCmdNodeHandlerBase<UseAssistNode>
	{
		protected unsafe override void Exec(Flow flow, UseAssistNode node)
		{
						goto __obf_state_274_default;
			__obf_state_274_default:
				((Story)(((Node)(((Flow*)((nint)(&flow)))->node)).GraphAgent<Story>())).AddOption((StoryCmdNodeBase)(node));
				if (node.TipsOn)
				{
					goto __obf_state_274_2;
				}
				goto IL_004d;
			__obf_state_274_2:
				UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(Lang.GetText((node.TextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)(0), null, (ELeftTopTipsStatus)(0), 3000, 0, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)(0) != 0)));
				goto IL_004d;
			__obf_state_274_1:
				{
					FlowOutput output = node.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((440751561));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
			IL_004d:
				goto __obf_state_274_1;


		}
	}
}
