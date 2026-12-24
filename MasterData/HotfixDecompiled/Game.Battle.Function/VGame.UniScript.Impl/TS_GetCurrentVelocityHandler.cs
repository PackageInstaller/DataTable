namespace VGame.UniScript.Impl
{
	public class TS_GetCurrentVelocityHandler : AFlowNodeHandler<TS_GetCurrentVelocity>
	{
		public override void RegisterPorts(TS_GetCurrentVelocity flowNode)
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
				((FlowNode)(flowNode)).AddValueOutput((string)("Velocity"), (ValueHandler<TSVector>)((ValueHandler<TSVector>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0049;
					IL_0049:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 1:
						return ((PhysicsComponent)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetComponent<PhysicsComponent>())).SelfVelocity;
					}
					TraceRt.E0((ExprUtility.Xor((24515150), (212257323))));
					goto IL_0049;
				})), (string)(""));
				return;
			}
			TraceRt.E0((0x55B131A9 ^ 1526204735));
			goto IL_0020;
		}
	}
}
