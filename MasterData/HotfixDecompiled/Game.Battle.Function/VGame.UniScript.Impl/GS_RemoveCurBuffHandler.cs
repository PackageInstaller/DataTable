namespace VGame.UniScript.Impl
{
	public class GS_RemoveCurBuffHandler : AFlowNodeHandler<GS_RemoveCurBuff>
	{
		public override void RegisterPorts(GS_RemoveCurBuff flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
				return;
			}
			TraceRt.E0((ExprUtility.Add((-1164613047), (1239539949))));
			goto IL_0038;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_008f;
			IL_008f:
			num = 1;
			goto IL_000b;
			IL_000b:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance ownerSkill = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					buffGraph = ((Node)(((Flow*)((nint)(&flow)))->node)).rootGraph as VGame.Battle.Model.BuffGraph;
					ownerSkill = buffGraph.buff.ownerSkill;
					num = ((ownerSkill == null) ? 0 : 5);
					continue;
				case 3:
					if (((Entity)(entity)).GetComponent<BuffComponent>() != null)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					entity = ((Node)(((Flow*)((nint)(&flow)))->node)).GraphAgent<Entity>();
					if (entity != null && buffGraph != null)
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					((PassiveSkillInstance)(ownerSkill)).RemoveLogic();
					return;
				case 2:
					((BuffComponent)(((Entity)(entity)).GetComponent<BuffComponent>())).RemoveBuff((SimpleBuff)(buffGraph.buff));
					return;
				}
				break;
			}
			TraceRt.E0((164726249));
			goto IL_008f;
		}
	}
}
