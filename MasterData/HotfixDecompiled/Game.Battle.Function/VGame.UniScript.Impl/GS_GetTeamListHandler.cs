namespace VGame.UniScript.Impl
{
	public class GS_GetTeamListHandler : AFlowNodeHandler<GS_GetTeamList>
	{
		public override void RegisterPorts(GS_GetTeamList flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowNode)(flowNode)).AddValueOutput((string)("TeamList"), (ValueHandler<List<TeamEntity>>)((ValueHandler<List<TeamEntity>>)(() => ((BattleScriptComponent)(((Entity)(((Entity)(((Graph)(((Node)(flowNode)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>())).BattleTeamList)), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Team1"), (ValueHandler<TeamEntity>)((ValueHandler<TeamEntity>)(() => ((BattleScriptComponent)(((Entity)(((Entity)(((Graph)(((Node)(flowNode)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>())).BattleTeamList[0])), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Team2"), (ValueHandler<TeamEntity>)((ValueHandler<TeamEntity>)(() => ((BattleScriptComponent)(((Entity)(((Entity)(((Graph)(((Node)(flowNode)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>())).BattleTeamList[1])), (string)(""));
				return;
			}
			TraceRt.E0((284638350));
			goto IL_0037;
		}
	}
}
