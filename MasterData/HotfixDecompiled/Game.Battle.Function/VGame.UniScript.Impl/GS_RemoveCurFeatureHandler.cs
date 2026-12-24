namespace VGame.UniScript.Impl
{
	public class GS_RemoveCurFeatureHandler : AFlowNodeHandler<GS_RemoveCurFeature>
	{
		public override void RegisterPorts(GS_RemoveCurFeature flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
				return;
			}
			TraceRt.E0((45323764));
			goto IL_0018;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance ownerSkill = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					buffGraph = ((Node)(((Flow*)((nint)(&flow)))->node)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					ownerSkill = buffGraph.buff.ownerSkill;
					if (ownerSkill != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((PassiveSkillInstance)(ownerSkill)).OnRemove((((byte)(1))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((238520326));
			goto IL_0038;
		}
	}
}
