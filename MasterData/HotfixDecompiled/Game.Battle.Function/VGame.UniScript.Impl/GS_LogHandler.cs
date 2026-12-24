namespace VGame.UniScript.Impl
{
	public class GS_LogHandler : AFlowNodeHandler<GS_Log>
	{
		public override void RegisterPorts(GS_Log flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00a3;
			IL_00a3:
			num = 3;
			goto IL_000b;
			IL_000b:
			GS_Log gS_Log = default;
			FlowOutput flowOutput = default;
			GS_Log gS_Log4 = default;
			ValueInput<string> valueInput3 = default;
			GS_Log gS_Log2 = default;
			ValueInput<GS_Log.GSLogType> valueInput = default;
			while (true)
			{
				GS_Log gS_Log6;
				FlowOutput flowOutput2;
				GS_Log gS_Log3;
				ValueInput<string> valueInput2;
				GS_Log gS_Log5;
				ValueInput<GS_Log.GSLogType> valueInput4;
				switch (num)
				{
				case 6:
					gS_Log6 = gS_Log;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Add((1949235005), (-1773944659))));
					goto IL_017e;
				case 2:
					gS_Log3 = gS_Log4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (318970641));
					goto IL_0161;
				case 7:
					gS_Log4.msg = valueInput3;
					gS_Log6 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_Log = gS_Log6;
						num = 6;
						continue;
					}
					goto IL_017e;
				case 5:
					gS_Log5 = gS_Log2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (522681875));
					goto IL_0146;
				case 3:
					gS_Log5 = flowNode;
					valueInput4 = ((FlowNode)(flowNode)).AddValueInput<GS_Log.GSLogType>((string)("日志级别"), (string)("logType"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_Log2 = gS_Log5;
						num = 5;
						continue;
					}
					goto IL_0146;
				case 1:
					gS_Log2.logType = valueInput;
					gS_Log3 = flowNode;
					valueInput2 = ((FlowNode)(flowNode)).AddValueInput<string>((string)("内容"), (string)("msg"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_Log4 = gS_Log3;
						num = 2;
						continue;
					}
					goto IL_0161;
				case 0:
					{
						gS_Log.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0161:
					valueInput3 = valueInput2;
					gS_Log4 = gS_Log3;
					num = 7;
					continue;
					IL_0146:
					valueInput = valueInput4;
					gS_Log2 = gS_Log5;
					num = 1;
					continue;
					IL_017e:
					flowOutput = flowOutput2;
					gS_Log = gS_Log6;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((71807670));
			goto IL_00a3;
		}

		private unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0073;
			IL_0073:
			num = 1;
			goto IL_000b;
			IL_000b:
			GS_Log gS_Log = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Info((string)(((ValueInput<string>)(gS_Log.msg)).value));
					goto IL_0090;
				case 4:
					Log.Error((string)(((ValueInput<string>)(gS_Log.msg)).value));
					goto IL_0090;
				case 5:
					Log.Warning((string)(((ValueInput<string>)(gS_Log.msg)).value));
					goto IL_0090;
				case 1:
					gS_Log = ((Flow*)((nint)(&flow)))->node as GS_Log;
					switch (((ValueInput<GS_Log.GSLogType>)(gS_Log.logType)).value)
					{
					case GS_Log.GSLogType.Error:
						num = 4;
						continue;
					case GS_Log.GSLogType.Log:
						num = 0;
						continue;
					case GS_Log.GSLogType.Warning:
						num = 5;
						continue;
					}
					goto IL_0090;
				case 3:
					{
						((FlowOutput)(gS_Log.output)).Call((flow));
						return;
					}
					IL_0090:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((421946340));
			goto IL_0073;
		}
	}
}
