namespace VGame.UniScript.Impl
{
	public class TS_AddForceVelocityHandler : AFlowNodeHandler<TS_AddForceVelocity>
	{
		public override void RegisterPorts(TS_AddForceVelocity flowNode)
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
			{
				ValueInput<TSVector> velocity = ((FlowNode)(flowNode)).AddValueInput<TSVector>((string)("Velocity"), (string)(""));
				FlowOutput outPut = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
				((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0029;
					IL_0029:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 0:
						((SimpleMoveComponent)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetComponent<SimpleMoveComponent>())).AddForceVelocity((((ValueInput<TSVector>)(velocity)).value), (EVelocitySource)(0));
						((FlowOutput)(outPut)).Call((f));
						return;
					}
					TraceRt.E0((214422469));
					goto IL_0029;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((195624640));
			goto IL_0020;
		}
	}
}
