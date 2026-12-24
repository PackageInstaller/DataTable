namespace VGame.UniScript.Impl
{
	public class TS_SetTargetVelocityHandler : AFlowNodeHandler<TS_SetTargetVelocity>
	{
		public override void RegisterPorts(TS_SetTargetVelocity flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				ValueInput<TSVector> targetVelocity = ((FlowNode)(flowNode)).AddValueInput<TSVector>((string)("目标速度"), (string)("v"));
				ValueInput<FP> acc = ((FlowNode)(flowNode)).AddValueInput<FP>((string)("加速度"), (string)("a"));
				ValueInput<FP> rotateSpeed = ((FlowNode)(flowNode)).AddValueInput<FP>((string)("旋转角速度平滑时间"), (string)("r"));
				ValueInput<bool> instant = ((ValueInput<bool>)(((FlowNode)(flowNode)).AddValueInput<bool>((string)("立即生效"), (string)("i")))).SetDefaultAndSerializedValue((((byte)(1))) != 0);
				ValueInput<bool> rotateFace = ((ValueInput<bool>)(((FlowNode)(flowNode)).AddValueInput<bool>((string)("是否变动面朝方向"), (string)("f")))).SetDefaultAndSerializedValue((((byte)(1))) != 0);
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
						((SimpleMoveComponent)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetComponent<SimpleMoveComponent>())).SetTargetHorizontalVelocity((((ValueInput<TSVector>)(targetVelocity)).value), (((ValueInput<FP>)(acc)).value), (((ValueInput<FP>)(rotateSpeed)).value), ((((ValueInput<bool>)(instant)).value ? ((byte)1) : ((byte)0))) != 0, ((((ValueInput<bool>)(rotateFace)).value ? ((byte)1) : ((byte)0))) != 0);
						((FlowOutput)(outPut)).Call((f));
						return;
					}
					TraceRt.E0((166402270));
					goto IL_0029;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((57764714));
			goto IL_0029;
		}
	}
}
