namespace VGame.FunctionView
{
	public class UnlockExplosionPointsNodeHandler : StoryServerCmdNodeHandlerBase<UnlockExplosionPointsNode>
	{
		protected unsafe override void Exec(Flow flow, UnlockExplosionPointsNode node)
		{
						goto __obf_state_273_default;
			__obf_state_273_2:
				UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(ZString.Format((string)(Lang.GetText((node.TextID), (((byte)(0))) != 0)), (node.RoundID)), (ELeftTopTips)2, (ELeftTopTipsIcon)(0), null, (ELeftTopTipsStatus)(0), 3000, ExprUtility.Multiply((-1691519837), (0)), 0, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)ExprUtility.Multiply((-1691519837), (0)), (ETextStyle)-1, (byte)(0) != 0)));
				goto IL_0126;
			__obf_state_273_default:
				((Story)(((Node)(((Flow*)((nint)(&flow)))->node)).GraphAgent<Story>())).AddOption((StoryCmdNodeBase)(node));
				if (node.TipsOn)
				{
					goto __obf_state_273_2;
				}
				goto IL_0126;
			__obf_state_273_0:
				{
					FlowOutput output = node.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((60736290));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
			IL_0126:
				goto __obf_state_273_0;


		}
	}
}
