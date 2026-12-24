namespace VGame.UniScript.Impl
{
	public class GS_GetRoundNumHandler : AFlowNodeHandler<GS_GetRoundNum>
	{
		public override void RegisterPorts(GS_GetRoundNum flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowNode)(flowNode)).AddValueOutput((string)("Total"), (ValueHandler<int>)((ValueHandler<int>)(() => ((BattleScriptComponent)(((Entity)(((Entity)(((Node)(flowNode)).graphAgent as Entity)).Domain)).GetComponent<BattleScriptComponent>())).GetTotalRoundNum())), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Current"), (ValueHandler<int>)((ValueHandler<int>)(() => ((BattleScriptComponent)(((Entity)(((Entity)(((Node)(flowNode)).graphAgent as Entity)).Domain)).GetComponent<BattleScriptComponent>())).CurRound)), (string)(""));
				return;
			}
			TraceRt.E0((9967150));
			goto IL_002f;
		}
	}
}
