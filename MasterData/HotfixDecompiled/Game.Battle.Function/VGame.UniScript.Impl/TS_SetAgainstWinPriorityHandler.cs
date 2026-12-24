namespace VGame.UniScript.Impl
{
	public class TS_SetAgainstWinPriorityHandler : AFlowNodeHandler<TS_SetAgainstWinPriority>
	{
		public override void RegisterPorts(TS_SetAgainstWinPriority node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0069;
			IL_0069:
			num = 5;
			goto IL_000b;
			IL_000b:
			TS_SetAgainstWinPriority tS_SetAgainstWinPriority = default;
			FlowOutput flowOutput = default;
			TS_SetAgainstWinPriority tS_SetAgainstWinPriority3 = default;
			ValueInput<bool> valueInput2 = default;
			while (true)
			{
				TS_SetAgainstWinPriority tS_SetAgainstWinPriority4;
				FlowOutput flowOutput2;
				TS_SetAgainstWinPriority tS_SetAgainstWinPriority2;
				ValueInput<bool> valueInput;
				switch (num)
				{
				case 3:
					tS_SetAgainstWinPriority4 = tS_SetAgainstWinPriority;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Xor((-1762018554), (-1633464485))));
					goto IL_010a;
				case 1:
					tS_SetAgainstWinPriority2 = tS_SetAgainstWinPriority3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (233075714));
					goto IL_00ef;
				case 4:
					tS_SetAgainstWinPriority3.enabled = valueInput2;
					tS_SetAgainstWinPriority4 = node;
					flowOutput2 = ((FlowNode)(node)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_SetAgainstWinPriority = tS_SetAgainstWinPriority4;
						num = 3;
						continue;
					}
					goto IL_010a;
				case 5:
					tS_SetAgainstWinPriority2 = node;
					valueInput = ((FlowNode)(node)).AddValueInput<bool>((string)("必胜标记(1/0)"), (string)("enabled"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_SetAgainstWinPriority3 = tS_SetAgainstWinPriority2;
						num = 1;
						continue;
					}
					goto IL_00ef;
				case 0:
					{
						tS_SetAgainstWinPriority.output = flowOutput;
						((FlowNode)(node)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Execute)), (string)(""));
						return;
					}
					IL_010a:
					flowOutput = flowOutput2;
					tS_SetAgainstWinPriority = tS_SetAgainstWinPriority4;
					num = 0;
					continue;
					IL_00ef:
					valueInput2 = valueInput;
					tS_SetAgainstWinPriority3 = tS_SetAgainstWinPriority2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((209560338));
			goto IL_0069;
		}

		private unsafe static void Execute(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0073;
			IL_0073:
			num = 5;
			goto IL_000b;
			IL_000b:
			TS_SetAgainstWinPriority tS_SetAgainstWinPriority = default;
			Entity entity = default;
			object obj = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_00cf;
				case 5:
					tS_SetAgainstWinPriority = ((Flow*)((nint)(&flow)))->node as TS_SetAgainstWinPriority;
					entity = ((ATargetScriptBase)(tS_SetAgainstWinPriority)).Owner<Entity>();
					obj2 = entity as Unit;
					if (obj2 == null)
					{
						obj = obj2;
						num = 0;
						continue;
					}
					goto IL_00cf;
				case 0:
				{
					TeamEntity obj3 = entity as TeamEntity;
					if (obj3 == null)
					{
						teamEntity = obj3;
						num = 3;
					}
					else
					{
						teamEntity = obj3;
						num = 4;
					}
					continue;
				}
				case 4:
					obj2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_00cf;
				case 2:
					{
						((Unit)(obj)).SetAgainstWinPriority(((((ValueInput<bool>)(tS_SetAgainstWinPriority.enabled)).value ? ((byte)1) : ((byte)0))) != 0);
						((FlowOutput)(tS_SetAgainstWinPriority.output)).Call((flow));
						return;
					}
					IL_00cf:
					obj = obj2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((227985224));
			goto IL_0073;
		}
	}
}
