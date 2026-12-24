namespace VGame.UniScript.Impl
{
	public class TS_GetTargetSkillVarHandler<T> : AFlowNodeHandler<TS_GetTargetSkillVar<T>>
	{
		public override void RegisterPorts(TS_GetTargetSkillVar<T> flowNode)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((435198512));
			}
			TS_GetTargetSkillVar<T> tS_GetTargetSkillVar = flowNode;
			ValueInput<string> valueInput = ((FlowNode)(flowNode)).AddValueInput<string>((string)("变量名"), (string)("n"));
			if (TraceRt.On)
			{
				TraceRt.WO((valueInput), (462404195));
			}
			tS_GetTargetSkillVar.name = valueInput;
			flowNode.AddValueOutput("value", () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((169537299));
				}
				T result = default;
				BattleScriptComponent battleScriptComponent = ((Entity)(((Node)(flowNode)).Domain())).GetComponent<BattleScriptComponent>();
				Unit unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
				if (unit != null)
				{
					TeamEntity teamEntity = ((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((Unit)(unit));
					Unit obj = ((teamEntity != null) ? ((TeamEntity)(teamEntity)).GetCurMainMember() : null);
					SkillComponent obj2 = ((obj != null) ? ((Entity)(obj)).GetComponent<SkillComponent>() : null);
					SkillGraph skillGraph = ((obj2 != null) ? ((SkillComponent)(obj2)).CurrentSkill : null);
					if (skillGraph != null)
					{
						IBlackboard blackboard = ((Graph)(skillGraph)).blackboard;
						Variable<T> variable = ((blackboard != null) ? blackboard.GetVariable<T>(((ValueInput<string>)(flowNode.name)).value) : null);
						if (variable != null)
						{
							return variable.value;
						}
					}
				}
				return result;
			});
		}
	}
}
