namespace VGame.Battle.Function
{
	[FriendOf(typeof(DetailChess))]
	public class TS_ChessGetInfoHandler : AFlowNodeHandler<TS_ChessGetInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static ValueHandler<int> <>9__0_2;

			internal int <RegisterPorts>b__0_2()
			{
				return -1;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_ChessGetInfo flowNode;

			internal ECellType <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 0;
				goto IL_0008;
				IL_0008:
				DetailChess detailChess = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CChess)(((DetailChess)(detailChess)).GetCfg())).Type;
					case 0:
						detailChess = ((ATargetScriptBase)(flowNode)).Owner<DetailChess>();
						num = ((detailChess == null) ? 2 : 1);
						continue;
					case 2:
						Log.LogError((string)("Chess is Null"));
						return (ECellType)ExprUtility.Xor((-2097817526), (-2097817525));
					}
					break;
				}
				TraceRt.E0((875735));
				goto IL_0031;
			}

			internal int <RegisterPorts>b__1()
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0025;
				IL_0025:
				num = 1;
				goto IL_0008;
				IL_0008:
				DetailChess detailChess = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						detailChess = ((ATargetScriptBase)(flowNode)).Owner<DetailChess>();
						if (detailChess != null)
						{
							goto IL_002d;
						}
						return -1;
					case 0:
						return ((CChess)(((DetailChess)(detailChess)).GetCfg())).Id;
					}
					break;
					IL_002d:
					num = 0;
				}
				TraceRt.E0((117092470));
				goto IL_0025;
			}

			internal List<CChessTag> <RegisterPorts>b__3()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_001c;
				IL_001c:
				num = 2;
				goto IL_0008;
				IL_0008:
				DetailChess detailChess = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((CChess)(((DetailChess)(detailChess)).GetCfg())).Tags;
					case 2:
						detailChess = ((ATargetScriptBase)(flowNode)).Owner<DetailChess>();
						if (detailChess != null)
						{
							goto IL_0043;
						}
						return null;
					}
					break;
					IL_0043:
					num = 0;
				}
				TraceRt.E0((376256419));
				goto IL_001c;
			}

			internal bool <RegisterPorts>b__4()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_005c;
				IL_005c:
				num = 0;
				goto IL_0008;
				IL_0008:
				DetailChess detailChess = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return ((DetailChess)(detailChess)).BBuff;
					case 0:
						detailChess = ((ATargetScriptBase)(flowNode)).Owner<DetailChess>();
						num = ((detailChess != null) ? 3 : 2);
						continue;
					case 2:
						return (byte)(0) != 0;
					}
					break;
				}
				TraceRt.E0((378942846));
				goto IL_005c;
			}
		}

		public override void RegisterPorts(TS_ChessGetInfo flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			TS_ChessGetInfo tS_ChessGetInfo = default;
			object obj = default;
			<>c__DisplayClass0_0 obj2 = default;
			ValueHandler<int> valueHandler = default;
			while (true)
			{
				TS_ChessGetInfo tS_ChessGetInfo2;
				object obj3;
				ValueHandler<int> valueHandler2;
				switch (num)
				{
				case 2:
					tS_ChessGetInfo2 = tS_ChessGetInfo;
					obj3 = obj;
					valueHandler2 = (<>c.<>9__0_2 = () => -1);
					goto IL_00f0;
				case 1:
					obj2 = new <>c__DisplayClass0_0();
					obj2.flowNode = flowNode;
					((FlowNode)(obj2.flowNode)).AddValueOutput((string)("Type"), (ValueHandler<ECellType>)(new ValueHandler<ECellType>(obj2.<RegisterPorts>b__0)), (string)(""));
					((FlowNode)(obj2.flowNode)).AddValueOutput((string)("Id"), (ValueHandler<int>)(new ValueHandler<int>(obj2.<RegisterPorts>b__1)), (string)(""));
					tS_ChessGetInfo2 = obj2.flowNode;
					obj3 = "Value";
					valueHandler2 = <>c.<>9__0_2;
					if (valueHandler2 == null)
					{
						valueHandler = valueHandler2;
						obj = obj3;
						tS_ChessGetInfo = tS_ChessGetInfo2;
						num = 2;
						continue;
					}
					goto IL_00f0;
				case 3:
					{
						((FlowNode)(tS_ChessGetInfo)).AddValueOutput((string)(obj), (ValueHandler<int>)(valueHandler), (string)(""));
						((FlowNode)(obj2.flowNode)).AddValueOutput((string)("Tags"), (ValueHandler<List<CChessTag>>)(new ValueHandler<List<CChessTag>>(obj2.<RegisterPorts>b__3)), (string)(""));
						((FlowNode)(obj2.flowNode)).AddValueOutput((string)("LvUp"), (ValueHandler<bool>)(new ValueHandler<bool>(obj2.<RegisterPorts>b__4)), (string)(""));
						return;
					}
					IL_00f0:
					valueHandler = valueHandler2;
					obj = obj3;
					tS_ChessGetInfo = tS_ChessGetInfo2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((524809387));
			goto IL_0020;
		}
	}
}
