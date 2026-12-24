namespace VGame.UniScript.Impl
{
	public class TS_DestroyUnitHandler : AFlowNodeHandler<TS_DestroyUnit>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_DestroyUnit flowNode;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0055;
				IL_0055:
				num = 1;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 1:
						if (flowNode.unit != null)
						{
							num = 2;
							continue;
						}
						goto IL_0024;
					case 2:
						if (((ValueInput<Unit>)(flowNode.unit)).value != null)
						{
							num = 4;
							continue;
						}
						goto IL_0024;
					case 4:
						TS_DestroyUnitHandler.DestroyLogicUnit((Unit)(((ValueInput<Unit>)(flowNode.unit)).value));
						goto IL_0024;
					case 3:
						{
							((FlowOutput)(flowNode.output)).Call((f));
							return;
						}
						IL_0024:
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((388372578));
				goto IL_0055;
			}
		}

		public override void RegisterPorts(TS_DestroyUnit flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00c0;
			IL_00c0:
			num = 3;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<Unit> valueInput = default;
			TS_DestroyUnit tS_DestroyUnit2 = default;
			TS_DestroyUnit tS_DestroyUnit = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TS_DestroyUnit tS_DestroyUnit4;
				ValueInput<Unit> valueInput2;
				TS_DestroyUnit tS_DestroyUnit3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 3:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					tS_DestroyUnit4 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<Unit>((string)("Unit"), (string)("unit"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						tS_DestroyUnit2 = tS_DestroyUnit4;
						num = 1;
						continue;
					}
					goto IL_0108;
				case 0:
					tS_DestroyUnit3 = tS_DestroyUnit;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (518121643));
					goto IL_0124;
				case 1:
					tS_DestroyUnit4 = tS_DestroyUnit2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (262266525));
					goto IL_0108;
				case 5:
					tS_DestroyUnit2.unit = valueInput;
					tS_DestroyUnit3 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_DestroyUnit = tS_DestroyUnit3;
						num = 0;
						continue;
					}
					goto IL_0124;
				case 4:
					{
						tS_DestroyUnit.output = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0108:
					valueInput = valueInput2;
					tS_DestroyUnit2 = tS_DestroyUnit4;
					num = 5;
					continue;
					IL_0124:
					flowOutput = flowOutput2;
					tS_DestroyUnit = tS_DestroyUnit3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((469543254));
			goto IL_00c0;
		}

		private static void DestroyLogicUnit(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00c8;
			IL_00c8:
			num = 9;
			goto IL_000b;
			IL_000b:
			Scene scene2 = default;
			UnitComponent unitComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 5:
					BattleUtil.RoundEnd((Unit)(unit));
					BattleUtil.AttackEnd((Unit)(unit));
					num = ((((Unit)(unit)).Type == (EEntityType)2) ? 3 : 8);
					continue;
				case 2:
					return;
				case 6:
				{
					UnitComponent unitComponent2 = ((Entity)(scene2)).GetComponent<UnitComponent>();
					if (unitComponent2 == null)
					{
						unitComponent = unitComponent2;
						num = 2;
					}
					else
					{
						unitComponent = unitComponent2;
						num = 0;
					}
					continue;
				}
				case 0:
					((UnitComponent)(unitComponent)).RecycleUnit((((Unit)(unit)).ConfigId), (Unit)(unit));
					return;
				case 3:
				{
					Scene scene = ((Entity)(unit)).DomainScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 1;
					}
					else
					{
						scene2 = scene;
						num = 6;
					}
					continue;
				}
				case 9:
					if (unit != null)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 5;
					continue;
				case 8:
					((DisposeObject)(unit)).Dispose();
					return;
				}
				break;
			}
			TraceRt.E0((396583621));
			goto IL_00c8;
		}
	}
}
