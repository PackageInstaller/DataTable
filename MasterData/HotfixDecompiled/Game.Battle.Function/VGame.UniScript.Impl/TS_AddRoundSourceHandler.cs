namespace VGame.UniScript.Impl
{
	public class TS_AddRoundSourceHandler : AFlowNodeHandler<TS_AddRoundSource>
	{
		public override void RegisterPorts(TS_AddRoundSource flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00b2;
			IL_00b2:
			num = 3;
			goto IL_000b;
			IL_000b:
			TS_AddRoundSource tS_AddRoundSource3 = default;
			ValueInput<int> valueInput2 = default;
			TS_AddRoundSource tS_AddRoundSource = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TS_AddRoundSource tS_AddRoundSource2;
				ValueInput<int> valueInput;
				TS_AddRoundSource tS_AddRoundSource4;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					tS_AddRoundSource2 = tS_AddRoundSource3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (ExprUtility.Add((-851571009), (1293675741))));
					goto IL_00ef;
				case 0:
					tS_AddRoundSource4 = tS_AddRoundSource;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (412413477));
					goto IL_010a;
				case 5:
					tS_AddRoundSource3.num = valueInput2;
					tS_AddRoundSource4 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_AddRoundSource = tS_AddRoundSource4;
						num = 0;
						continue;
					}
					goto IL_010a;
				case 3:
					tS_AddRoundSource2 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<int>((string)("num"), (string)("num"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_AddRoundSource3 = tS_AddRoundSource2;
						num = 2;
						continue;
					}
					goto IL_00ef;
				case 4:
					{
						tS_AddRoundSource.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_00ef:
					valueInput2 = valueInput;
					tS_AddRoundSource3 = tS_AddRoundSource2;
					num = 5;
					continue;
					IL_010a:
					flowOutput = flowOutput2;
					tS_AddRoundSource = tS_AddRoundSource4;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((472734362));
			goto IL_00b2;
		}

		public unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0027;
			IL_0027:
			num = 4;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			TeamEntity teamEntity = default;
			TS_AddRoundSource tS_AddRoundSource = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((BattleScriptComponent)(battleScriptComponent)).AddRoundSource((TeamEntity)(teamEntity), (((ValueInput<int>)(tS_AddRoundSource.num)).value));
					goto IL_004d;
				case 1:
					battleScriptComponent = ((Entity)(((Entity)(teamEntity)).CurrentScene())).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_004d;
				case 4:
					tS_AddRoundSource = ((Flow*)((nint)(&flow)))->node as TS_AddRoundSource;
					teamEntity = ((Entity)(((ATargetScriptBase)(tS_AddRoundSource)).Owner<Entity>())).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
					if (teamEntity != null)
					{
						num = 1;
						continue;
					}
					goto IL_004d;
				case 0:
					{
						((FlowOutput)(tS_AddRoundSource.output)).Call((flow));
						return;
					}
					IL_004d:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((190959947));
			goto IL_0027;
		}
	}
}
