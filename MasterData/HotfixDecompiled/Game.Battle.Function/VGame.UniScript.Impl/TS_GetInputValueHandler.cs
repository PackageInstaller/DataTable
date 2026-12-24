namespace VGame.UniScript.Impl
{
	public class TS_GetInputValueHandler : AFlowNodeHandler<TS_GetInputValue>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_GetInputValue flowNode;

			internal unsafe TSVector <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_008c;
				IL_008c:
				num = 2;
				goto IL_0008;
				IL_0008:
				SInputValue sInputValue = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (((VirtualInputComponent)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetComponent<VirtualInputComponent>())).TryGetInputValue((EInputKey)(18), out *(SInputValue*)((UIntPtr)(&sInputValue))))
						{
							goto IL_0074;
						}
						return TSVector.zero;
					case 0:
						return sInputValue.Vector3Value;
					}
					break;
					IL_0074:
					num = 0;
				}
				TraceRt.E0((ExprUtility.Xor((-1127155132), (-1170219473))));
				goto IL_008c;
			}

			internal unsafe bool <RegisterPorts>b__1()
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 3;
				goto IL_0008;
				IL_0008:
				SInputValue sInputValue = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return sInputValue.BoolValue;
					case 3:
						num = (((VirtualInputComponent)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetComponent<VirtualInputComponent>())).TryGetInputValue((EInputKey)((int)flowNode.Key), out *(SInputValue*)((UIntPtr)(&sInputValue))) ? 0 : 1);
						continue;
					case 1:
						return (byte)(0) != 0;
					}
					break;
				}
				TraceRt.E0((183771674));
				goto IL_0029;
			}
		}

		public override void RegisterPorts(TS_GetInputValue flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0047:
			num = 1;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					num = ((obj.flowNode.Key != (EInputKey)18) ? 3 : 0);
					continue;
				case 0:
					((FlowNode)(obj.flowNode)).AddValueOutput((string)("Value"), (ValueHandler<TSVector>)(new ValueHandler<TSVector>(obj.<RegisterPorts>b__0)), (string)(""));
					return;
				case 3:
					((FlowNode)(obj.flowNode)).AddValueOutput((string)("Value"), (ValueHandler<bool>)(new ValueHandler<bool>(obj.<RegisterPorts>b__1)), (string)(""));
					return;
				}
				break;
			}
			TraceRt.E0((520078606));
			goto IL_0047;
		}
	}
}
