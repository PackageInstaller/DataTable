namespace VGame.UniScript.Impl
{
	public class GS_ManualConditionHandler : AFlowNodeHandler<GS_ManualCondition>
	{
		public override void RegisterPorts(GS_ManualCondition flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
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
						((FSMComponent)(((Entity)(((Node)(flowNode)).GraphAgent<Unit>())).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)FSMComponent.GetKeyByStr((string)(flowNode.Key))));
						return;
					}
					TraceRt.E0((251515324));
					goto IL_0029;
				})), (string)(""));
				return;
			}
			TraceRt.E0((10724646));
			goto IL_0032;
		}
	}
}
