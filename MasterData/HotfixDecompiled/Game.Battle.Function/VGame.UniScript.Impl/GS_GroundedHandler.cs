namespace VGame.UniScript.Impl
{
	public class GS_GroundedHandler : AFlowNodeHandler<GS_Grounded>
	{
		public override void RegisterPorts(GS_Grounded flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				ValueInput<Unit> t = ((FlowNode)(flowNode)).AddValueInput<Unit>((string)("Target"), (string)(""));
				((ValueInput)(t)).SetDefaultAndSerializedValue((((Node)(flowNode)).graphAgent));
				((FlowNode)(flowNode)).AddValueOutput((string)("Value"), (ValueHandler<bool>)((ValueHandler<bool>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0021;
					IL_0021:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 1:
						return ((PhysicsComponent)(((Entity)(((ValueInput<Unit>)(t)).value)).GetComponent<PhysicsComponent>())).Grounded();
					}
					TraceRt.E0((109363720));
					goto IL_0021;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((67029228));
			goto IL_0040;
		}
	}
}
