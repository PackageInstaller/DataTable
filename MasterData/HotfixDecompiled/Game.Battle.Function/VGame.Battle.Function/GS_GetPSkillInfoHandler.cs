namespace VGame.Battle.Function
{
	public class GS_GetPSkillInfoHandler : AFlowNodeHandler<GS_GetPSkillInfo>
	{
		public override void RegisterPorts(GS_GetPSkillInfo flowNode)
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
				((FlowNode)(flowNode)).AddValueOutput((string)("SkillId"), (ValueHandler<int>)((ValueHandler<int>)(() => ((GS_GetPSkillInfoHandler)(this)).GetSimpleBuff((GS_GetPSkillInfo)(flowNode)).buffConfigId)), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("Level"), (ValueHandler<int>)((ValueHandler<int>)(() => ((GS_GetPSkillInfoHandler)(this)).GetSimpleBuff((GS_GetPSkillInfo)(flowNode)).level)), (string)(""));
				return;
			}
			TraceRt.E0((300204463));
			goto IL_002f;
		}

		protected SimpleBuff GetSimpleBuff(GS_GetPSkillInfo flowNode)
		{
			int num = 1;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				default:
					buffGraph = ((Graph)(((Node)(flowNode)).graph)).rootGraph as VGame.Battle.Model.BuffGraph;
					num = ((buffGraph != null) ? 2 : 0);
					break;
				case 2:
					return buffGraph.buff;
				case 0:
					Log.Error((string)(ZString.Format((string)("{0} 不是 PassiveSkill"), (Graph)(((Graph)(((Node)(flowNode)).graph)).rootGraph))));
					return null;
				}
			}
		}
	}
}
