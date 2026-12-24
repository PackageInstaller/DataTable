namespace VGame.FunctionView
{
	public class ChangeExplosionPointsNodeHandler : StoryServerCmdNodeHandlerBase<ChangeExplosionPointsNode>
	{
		protected unsafe override void Exec(Flow flow, ChangeExplosionPointsNode node)
		{
			string text = default;
			PassiveSkill passiveSkill = default;
						goto __obf_state_147_default;
			__obf_state_147_0:
				UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(ZString.Format((string)(Lang.GetText((node.TextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(text)), (ELeftTopTips)2, (ELeftTopTipsIcon)(0), null, (ELeftTopTipsStatus)(0), 3000, ExprUtility.Multiply((-1691519837), (0)), 0, ExprUtility.Multiply((-1691519837), (0)), 1000, (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)(0) != 0)));
				goto IL_0025;
			__obf_state_147_3:
				passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((node.ExplosionID), (1));
				text = string.Empty;
				if (passiveSkill != null)
				{
					goto __obf_state_147_2;
				}
				goto IL_0177;
			__obf_state_147_2:
				text = ((PassiveSkill)(passiveSkill)).Name;
				goto IL_0177;
			__obf_state_147_default:
				((Story)(((Node)(((Flow*)((nint)(&flow)))->node)).GraphAgent<Story>())).AddOption((StoryCmdNodeBase)(node));
				if (node.TipsOn)
				{
					goto __obf_state_147_3;
				}
				goto IL_0025;
			__obf_state_147_1:
				{
					FlowOutput output = node.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((ExprUtility.Add((-772927025), (898115453))));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
			IL_0025:
				goto __obf_state_147_1;
			IL_0177:
				goto __obf_state_147_0;


		}
	}
}
