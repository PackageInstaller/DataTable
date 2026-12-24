namespace VGame.FunctionView
{
	public class CharacterInTeamStatusChangeNodeHandler : StoryServerCmdNodeHandlerBase<CharacterInTeamStatusChangeNode>
	{
		protected unsafe override void Exec(Flow flow, CharacterInTeamStatusChangeNode node)
		{
						goto __obf_state_149_default;
			__obf_state_149_0:
				UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(Lang.GetText((node.TextID), (((byte)(0))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)ExprUtility.Multiply((-1691519837), (0)), null, (ELeftTopTipsStatus)ExprUtility.Multiply((-1691519837), (0)), 3000, 0, ExprUtility.Multiply((-1691519837), (0)), 0, ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)ExprUtility.Multiply((-1691519837), (0)), (ETextStyle)-1, (byte)(0) != 0)));
				goto IL_0127;
			__obf_state_149_3:
				if (StoryCmdNodeUtil.IsTeamMateValid((ETeamMate)((int)node.Position), (IPCharacterEnum)((int)node.CharacterIP)))
				{
					goto __obf_state_149_0;
				}
				goto IL_0127;
			__obf_state_149_default:
				((Story)(((Node)(((Flow*)((nint)(&flow)))->node)).GraphAgent<Story>())).AddOption((StoryCmdNodeBase)(node));
				if (node.TipsOn)
				{
					goto __obf_state_149_3;
				}
				goto IL_0127;
			__obf_state_149_2:
				{
					FlowOutput output = node.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((515938519));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
			IL_0127:
				goto __obf_state_149_2;


		}
	}
}
