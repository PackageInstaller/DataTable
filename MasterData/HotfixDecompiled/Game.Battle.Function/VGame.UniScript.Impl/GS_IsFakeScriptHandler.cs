namespace VGame.UniScript.Impl
{
	public class GS_IsFakeScriptHandler : AFlowNodeHandler<GS_IsFakeScript>
	{
		public override void RegisterPorts(GS_IsFakeScript flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowNode)(flowNode)).AddValueOutput((string)("是否为假剧本"), (string)("Value"), (ValueHandler<bool>)((ValueHandler<bool>)(() => ((BattleScriptComponent)(((Entity)(((Entity)(((Node)(flowNode)).GraphAgent<Unit>())).Domain)).GetComponent<BattleScriptComponent>())).bFake)));
				return;
			}
			TraceRt.E0((93110240));
			goto IL_0020;
		}
	}
}
