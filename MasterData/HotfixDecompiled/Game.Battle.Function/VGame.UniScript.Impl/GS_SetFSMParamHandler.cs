namespace VGame.UniScript.Impl
{
	public class GS_SetFSMParamHandler : AFlowNodeHandler<GS_SetFSMParam>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SetFSMParam self;

			internal void <RegisterPorts>b__0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0009;
				}
				goto IL_002c;
				IL_002c:
				num = 0;
				goto IL_0009;
				IL_0009:
				switch (num)
				{
				case 0:
				{
					Unit unit = ((ValueInput<Unit>)(self.unit)).value;
					Dictionary<string, GS_TryUseSkill.STypeValue>.Enumerator enumerator = self.VariableDic.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00f4:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0080;
									}
									num = 1;
									continue;
								}
								var (text2, _) = enumerator.Current;
								((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).AddVariable((string)(text2), (((ValueInput)(((FlowNode)(self)).GetInputPort((string)(text2)) as ValueInput)).value));
								goto IL_00f4;
								continue;
								end_IL_0080:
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
					switch (0)
					{
					}
					((FlowOutput)(self.output)).Call((flow));
					return;
				}
				}
				TraceRt.E0((180405908));
				goto IL_002c;
			}
		}

		public override void RegisterPorts(GS_SetFSMParam self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_006b;
			IL_006b:
			num = 0;
			goto IL_0009;
			IL_0009:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<Unit> valueInput = default;
			GS_SetFSMParam gS_SetFSMParam = default;
			GS_SetFSMParam gS_SetFSMParam2 = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_SetFSMParam gS_SetFSMParam4;
				ValueInput<Unit> valueInput2;
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_SetFSMParam4 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<Unit>((string)("unit"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_SetFSMParam = gS_SetFSMParam4;
						num = 1;
						continue;
					}
					goto IL_00b7;
				case 1:
					gS_SetFSMParam4 = gS_SetFSMParam;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (0x4F06D275 ^ 1430907927));
					goto IL_00b7;
				case 2:
					{
						gS_SetFSMParam.unit = valueInput;
						((ValueInput)(obj.self.unit)).SetDefaultAndSerializedValue((((Node)(obj.self)).graphAgent));
						Dictionary<string, GS_TryUseSkill.STypeValue>.Enumerator enumerator = obj.self.VariableDic.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0121:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0110;
										}
										num = 1;
										continue;
									}
									var (text2, sTypeValue2) = enumerator.Current;
									((FlowNode)(obj.self)).AddValueInput((string)(text2), (Type)(sTypeValue2.T), (string)(""));
									goto IL_0121;
									continue;
									end_IL_0110:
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
						num = 2;
						while (true)
						{
							GS_SetFSMParam gS_SetFSMParam3;
							FlowOutput flowOutput2;
							switch (num)
							{
							case 0:
								gS_SetFSMParam3 = gS_SetFSMParam2;
								flowOutput2 = flowOutput;
								TraceRt.WO((flowOutput2), (226393196));
								goto IL_0217;
							default:
								gS_SetFSMParam3 = obj.self;
								flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
								if (TraceRt.On)
								{
									flowOutput = flowOutput2;
									gS_SetFSMParam2 = gS_SetFSMParam3;
									num = 0;
									break;
								}
								goto IL_0217;
							case 1:
								{
									gS_SetFSMParam2.output = flowOutput;
									((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
									return;
								}
								IL_0217:
								flowOutput = flowOutput2;
								gS_SetFSMParam2 = gS_SetFSMParam3;
								num = 1;
								break;
							}
						}
					}
					IL_00b7:
					valueInput = valueInput2;
					gS_SetFSMParam = gS_SetFSMParam4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((531369622));
			goto IL_006b;
		}
	}
}
