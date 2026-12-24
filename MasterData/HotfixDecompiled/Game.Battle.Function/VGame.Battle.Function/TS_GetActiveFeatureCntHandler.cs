namespace VGame.Battle.Function
{
	public class TS_GetActiveFeatureCntHandler : AFlowNodeHandler<TS_GetActiveFeatureCnt>
	{
		public override void RegisterPorts(TS_GetActiveFeatureCnt flowNode)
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
				((FlowNode)(flowNode)).AddValueOutput((string)("Cnt"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_0008;
					}
					goto IL_003d;
					IL_003d:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					Entity entity = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							return ExprUtility.Multiply((-1691519837), (0));
						case 0:
							entity = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
							num2 = ((entity == null) ? 3 : 1);
							continue;
						case 1:
							return ((TeamEntity)(((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity)).GetActiveFeatureCnt();
						}
						break;
					}
					TraceRt.E0((147222095));
					goto IL_003d;
				})), (string)(""));
				return;
			}
			TraceRt.E0((437545387));
			goto IL_0029;
		}
	}
}
