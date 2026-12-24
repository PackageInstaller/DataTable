namespace VGame.UniScript.Impl
{
	public class TS_AddTemporaryInputHandler : AFlowNodeHandler<TS_AddTemporaryInput>
	{
		public override void RegisterPorts(TS_AddTemporaryInput flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0068;
			IL_0068:
			num = 0;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			TS_AddTemporaryInput tS_AddTemporaryInput = default;
			while (true)
			{
				TS_AddTemporaryInput tS_AddTemporaryInput2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					tS_AddTemporaryInput2 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_AddTemporaryInput = tS_AddTemporaryInput2;
						num = 1;
						continue;
					}
					goto IL_0097;
				case 1:
					tS_AddTemporaryInput2 = tS_AddTemporaryInput;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (472457047));
					goto IL_0097;
				case 2:
					{
						tS_AddTemporaryInput.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0097:
					flowOutput = flowOutput2;
					tS_AddTemporaryInput = tS_AddTemporaryInput2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((79567434));
			goto IL_0068;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0071;
			IL_0071:
			num = 0;
			goto IL_0009;
			IL_0009:
			TS_AddTemporaryInput tS_AddTemporaryInput = default;
			Unit unit = default;
			VirtualInputComponent virtualInputComponent = default;
			int current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					tS_AddTemporaryInput = ((Flow*)((nint)(&flow)))->node as TS_AddTemporaryInput;
					unit = ((Graph)(((Node)(((Flow*)((nint)(&flow)))->node)).graph)).agent as Unit;
					if (unit != null)
					{
						goto IL_0091;
					}
					goto IL_016d;
				case 1:
					{
						List<int>.Enumerator enumerator = tS_AddTemporaryInput.vKeyTemplates.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00fd:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 3:
										((VirtualInputComponent)(virtualInputComponent)).AddTemporaryInput((current));
										break;
									default:
									{
										current = enumerator.Current;
										VirtualInputComponent virtualInputComponent2 = ((Entity)(unit)).GetComponent<VirtualInputComponent>();
										if (virtualInputComponent2 == null)
										{
											virtualInputComponent = virtualInputComponent2;
											num = 2;
										}
										else
										{
											virtualInputComponent = virtualInputComponent2;
											num = 3;
										}
										continue;
									}
									case 2:
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00b2;
									}
									goto IL_00fd;
									continue;
									end_IL_00b2:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_016d;
					}
					IL_016d:
					switch (0)
					{
					}
					((FlowOutput)(tS_AddTemporaryInput.output)).Call((flow));
					return;
				}
				break;
				IL_0091:
				num = 1;
			}
			TraceRt.E0((385324491));
			goto IL_0071;
		}
	}
}
