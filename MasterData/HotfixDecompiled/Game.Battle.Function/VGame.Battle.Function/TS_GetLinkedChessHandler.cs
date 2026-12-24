namespace VGame.Battle.Function
{
	public class TS_GetLinkedChessHandler : AFlowNodeHandler<TS_GetLinkedChess>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_GetLinkedChess flowNode;

			internal List<DetailChess> <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_004f;
				IL_004f:
				num = 2;
				goto IL_0008;
				IL_0008:
				DetailChess detailChess = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						((Entity)(detailChess)).GetParent<DetailBoard>();
						return flowNode.ret;
					case 2:
						detailChess = ((ATargetScriptBase)(flowNode)).Owner<DetailChess>();
						num = ((detailChess == null) ? 0 : 3);
						continue;
					case 0:
						Log.Error((string)("Chess Skill Owner is not chess!"));
						return null;
					}
					break;
				}
				TraceRt.E0((53725630));
				goto IL_004f;
			}
		}

		public override void RegisterPorts(TS_GetLinkedChess flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			TS_GetLinkedChess tS_GetLinkedChess = default;
			ValueInput<EChessLinkType> valueInput = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				TS_GetLinkedChess tS_GetLinkedChess2;
				ValueInput<EChessLinkType> valueInput2;
				switch (num)
				{
				case 2:
					tS_GetLinkedChess2 = tS_GetLinkedChess;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (183260685));
					goto IL_00a2;
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					tS_GetLinkedChess2 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<EChessLinkType>((string)("连接类型"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_GetLinkedChess = tS_GetLinkedChess2;
						num = 2;
						continue;
					}
					goto IL_00a2;
				case 1:
					{
						tS_GetLinkedChess.linkType = valueInput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("Chess"), (ValueHandler<List<DetailChess>>)(new ValueHandler<List<DetailChess>>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00a2:
					valueInput = valueInput2;
					tS_GetLinkedChess = tS_GetLinkedChess2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((118320065));
			goto IL_0020;
		}
	}
}
