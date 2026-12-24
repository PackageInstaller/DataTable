namespace VGame.UniScript.Impl
{
	public class TS_GetNumericPartHandler : AFlowNodeHandler<TS_GetNumericPart>
	{
		public override void RegisterPorts(TS_GetNumericPart flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("Value"), (ValueHandler<FP>)((ValueHandler<FP>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 3;
						goto IL_0008;
					}
					goto IL_0091;
					IL_0091:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					Entity entity = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							return (0);
						case 0:
							entity = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
							num2 = ((entity == null) ? 1 : 2);
							continue;
						case 2:
							return ((NumericComponent)(((Entity)(((Entity)(entity)).GetRelativeEntity(((flowNode.isTeam ? ((byte)1) : ((byte)0))) != 0, ((flowNode.isEnemy ? ((byte)1) : ((byte)0))) != 0))).GetComponent<NumericComponent>())).GetPart((ENumericId)((int)flowNode.numericId), (ENumericPart)((int)flowNode.part));
						}
						break;
					}
					TraceRt.E0((ExprUtility.Multiply((-894274067), (-1436706369))));
					goto IL_0091;
				})), (string)(""));
				return;
			}
			TraceRt.E0((124741750));
			goto IL_0021;
		}
	}
}
