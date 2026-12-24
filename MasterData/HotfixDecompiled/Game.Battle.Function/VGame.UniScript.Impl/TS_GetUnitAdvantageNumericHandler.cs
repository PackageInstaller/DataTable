namespace VGame.UniScript.Impl
{
	public class TS_GetUnitAdvantageNumericHandler : AFlowNodeHandler<TS_GetUnitAdvantageNumeric>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public TS_GetUnitAdvantageNumericHandler <>4__this;

			public TS_GetUnitAdvantageNumeric flowNode;

			internal ENumericId <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((TS_GetUnitAdvantageNumericHandler)(<>4__this)).GetNumericId((TS_GetUnitAdvantageNumeric)(flowNode));
				}
				TraceRt.E0((108268295));
				goto IL_0029;
			}

			internal FP <RegisterPorts>b__1()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return ((TS_GetUnitAdvantageNumericHandler)(<>4__this)).GetValue((TS_GetUnitAdvantageNumeric)(flowNode));
				}
				TraceRt.E0((190280298));
				goto IL_003a;
			}
		}

		private static readonly ENumericId[] numericIds;

		private ENumericId numericId;

		private FP maxValue;

		public override void RegisterPorts(TS_GetUnitAdvantageNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0080;
			IL_0080:
			num = 0;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass3_0 obj = default;
			int num2 = default;
			TS_GetUnitAdvantageNumericHandler tS_GetUnitAdvantageNumericHandler2 = default;
			TS_GetUnitAdvantageNumericHandler tS_GetUnitAdvantageNumericHandler = default;
			FP fP = default;
			while (true)
			{
				TS_GetUnitAdvantageNumericHandler tS_GetUnitAdvantageNumericHandler4;
				int num3;
				TS_GetUnitAdvantageNumericHandler tS_GetUnitAdvantageNumericHandler3;
				FP fP2;
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass3_0();
					obj.<>4__this = this;
					obj.flowNode = flowNode;
					tS_GetUnitAdvantageNumericHandler4 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						tS_GetUnitAdvantageNumericHandler2 = tS_GetUnitAdvantageNumericHandler4;
						num = 1;
						continue;
					}
					goto IL_00f5;
				case 1:
					tS_GetUnitAdvantageNumericHandler4 = tS_GetUnitAdvantageNumericHandler2;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((737149137), (-427786867))));
					goto IL_00f5;
				case 3:
					tS_GetUnitAdvantageNumericHandler3 = tS_GetUnitAdvantageNumericHandler;
					fP2 = __TraceHelpers.W_FP((fP), (498185536));
					goto IL_0111;
				case 5:
					tS_GetUnitAdvantageNumericHandler2.numericId = (ENumericId)num2;
					tS_GetUnitAdvantageNumericHandler3 = this;
					fP2 = (0);
					if (TraceRt.On)
					{
						fP = fP2;
						tS_GetUnitAdvantageNumericHandler = tS_GetUnitAdvantageNumericHandler3;
						num = 3;
						continue;
					}
					goto IL_0111;
				case 4:
					{
						tS_GetUnitAdvantageNumericHandler.maxValue = fP;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("numericId"), (ValueHandler<ENumericId>)(new ValueHandler<ENumericId>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("value"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_00f5:
					num2 = num3;
					tS_GetUnitAdvantageNumericHandler2 = tS_GetUnitAdvantageNumericHandler4;
					num = 5;
					continue;
					IL_0111:
					fP = fP2;
					tS_GetUnitAdvantageNumericHandler = tS_GetUnitAdvantageNumericHandler3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((507592074));
			goto IL_0080;
		}

		private void GetUnitAdvantageNumeric(TS_GetUnitAdvantageNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0042;
			IL_0042:
			num = 5;
			goto IL_000c;
			IL_000c:
			NumericComponent numericComponent = default;
			Unit unit = default;
			ENumericId[] array = default;
			int num2 = default;
			TS_GetUnitAdvantageNumericHandler tS_GetUnitAdvantageNumericHandler3 = default;
			int num3 = default;
			FP fP3 = default;
			FP fP2 = default;
			TS_GetUnitAdvantageNumericHandler tS_GetUnitAdvantageNumericHandler2 = default;
			ENumericId eNumericId = default;
			while (true)
			{
				TS_GetUnitAdvantageNumericHandler tS_GetUnitAdvantageNumericHandler;
				FP fP;
				TS_GetUnitAdvantageNumericHandler tS_GetUnitAdvantageNumericHandler4;
				int num4;
				switch (num)
				{
				case 1:
					numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					array = numericIds;
					num2 = 0;
					goto IL_004b;
				case 9:
					tS_GetUnitAdvantageNumericHandler3.numericId = (ENumericId)num3;
					tS_GetUnitAdvantageNumericHandler = this;
					fP = fP3;
					if (TraceRt.On)
					{
						fP2 = fP;
						tS_GetUnitAdvantageNumericHandler2 = tS_GetUnitAdvantageNumericHandler;
						num = 0;
						continue;
					}
					goto IL_01ec;
				case 4:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 10;
					continue;
				case 8:
					tS_GetUnitAdvantageNumericHandler4 = tS_GetUnitAdvantageNumericHandler3;
					num4 = TraceRt.WI((num3), (ExprUtility.Xor((-1764072451), (-2086001065))));
					goto IL_01cc;
				case 7:
					tS_GetUnitAdvantageNumericHandler2.maxValue = fP2;
					goto IL_0152;
				case 10:
					eNumericId = array[num2];
					fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)eNumericId));
					if ((fP3) > (maxValue))
					{
						num = 3;
						continue;
					}
					goto IL_0152;
				case 3:
					tS_GetUnitAdvantageNumericHandler4 = this;
					num4 = (int)eNumericId;
					if (TraceRt.On)
					{
						num3 = num4;
						tS_GetUnitAdvantageNumericHandler3 = tS_GetUnitAdvantageNumericHandler4;
						num = 8;
						continue;
					}
					goto IL_01cc;
				case 5:
					unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
					if (unit == null)
					{
						return;
					}
					num = 1;
					continue;
				case 0:
					tS_GetUnitAdvantageNumericHandler = tS_GetUnitAdvantageNumericHandler2;
					fP = __TraceHelpers.W_FP((fP2), (155846610));
					goto IL_01ec;
				case 6:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_004b;
					}
					IL_004b:
					num = 4;
					continue;
					IL_01ec:
					fP2 = fP;
					tS_GetUnitAdvantageNumericHandler2 = tS_GetUnitAdvantageNumericHandler;
					num = 7;
					continue;
					IL_0152:
					num = 6;
					continue;
					IL_01cc:
					num3 = num4;
					tS_GetUnitAdvantageNumericHandler3 = tS_GetUnitAdvantageNumericHandler4;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-76211917), (1760912979))));
			goto IL_0042;
		}

		private ENumericId GetNumericId(TS_GetUnitAdvantageNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((TS_GetUnitAdvantageNumericHandler)(this)).GetUnitAdvantageNumeric((TS_GetUnitAdvantageNumeric)(flowNode));
					goto IL_0036;
				case 1:
					if (numericId == ENumericId.None)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 3:
					{
						return numericId;
					}
					IL_0036:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((87990698));
			goto IL_003e;
		}

		private FP GetValue(TS_GetUnitAdvantageNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((TS_GetUnitAdvantageNumericHandler)(this)).GetUnitAdvantageNumeric((TS_GetUnitAdvantageNumeric)(flowNode));
					goto IL_0047;
				case 1:
					if (numericId == ENumericId.None)
					{
						num = 2;
						continue;
					}
					goto IL_0047;
				case 3:
					{
						return maxValue;
					}
					IL_0047:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((102945736));
			goto IL_003f;
		}

		static TS_GetUnitAdvantageNumericHandler()
		{
			ENumericId[] arr = new ENumericId[4];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(arr, __ldtoken(<PrivateImplementationDetails>.247CC386BDCC7EE6FEC513CF8CD9AF8B4F6BB7248CF33EC58C032D01266216CE), 16, 183, 1305185345);
			numericIds = arr;
		}
	}
}
