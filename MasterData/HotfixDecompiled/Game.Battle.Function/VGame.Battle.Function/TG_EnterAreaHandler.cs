namespace VGame.Battle.Function
{
	public class TG_EnterAreaHandler : AFlowNodeHandler<TG_EnterArea>
	{
		public override void RegisterPorts(TG_EnterArea flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 0;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			TG_EnterArea tG_EnterArea = default;
			while (true)
			{
				TG_EnterArea tG_EnterArea2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					tG_EnterArea2 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_EnterArea = tG_EnterArea2;
						num = 2;
						continue;
					}
					goto IL_0091;
				case 2:
					tG_EnterArea2 = tG_EnterArea;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (15475626));
					goto IL_0091;
				case 1:
					{
						tG_EnterArea.exec = flowOutput;
						return;
					}
					IL_0091:
					flowOutput = flowOutput2;
					tG_EnterArea = tG_EnterArea2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((506341867));
			goto IL_0051;
		}
	}
}
