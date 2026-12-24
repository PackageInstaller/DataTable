namespace VGame.UniScript.Impl
{
	public class GS_AddDefaultBuffViewHandler : AFlowNodeHandler<GS_AddDefaultBuffView>
	{
		public override void RegisterPorts(GS_AddDefaultBuffView self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_019b;
			IL_019b:
			num = 6;
			goto IL_000b;
			IL_000b:
			GS_AddDefaultBuffView gS_AddDefaultBuffView = default;
			FlowOutput flowOutput = default;
			GS_AddDefaultBuffView gS_AddDefaultBuffView5 = default;
			ValueInput<EBuffValueState> valueInput4 = default;
			ValueInput<FP> valueInput6 = default;
			GS_AddDefaultBuffView gS_AddDefaultBuffView7 = default;
			ValueInput<EBuffViewState> valueInput2 = default;
			GS_AddDefaultBuffView gS_AddDefaultBuffView3 = default;
			while (true)
			{
				GS_AddDefaultBuffView gS_AddDefaultBuffView8;
				FlowOutput flowOutput2;
				GS_AddDefaultBuffView gS_AddDefaultBuffView6;
				ValueInput<FP> valueInput5;
				GS_AddDefaultBuffView gS_AddDefaultBuffView2;
				ValueInput<EBuffViewState> valueInput;
				GS_AddDefaultBuffView gS_AddDefaultBuffView4;
				ValueInput<EBuffValueState> valueInput3;
				switch (num)
				{
				case 8:
					gS_AddDefaultBuffView8 = gS_AddDefaultBuffView;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (0x7D9AC022 ^ 1839654971));
					goto IL_0209;
				case 2:
					gS_AddDefaultBuffView5.valueState = valueInput4;
					gS_AddDefaultBuffView8 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_AddDefaultBuffView = gS_AddDefaultBuffView8;
						num = 8;
						continue;
					}
					goto IL_0209;
				case 6:
					gS_AddDefaultBuffView6 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<FP>((string)("value"), (string)("value"));
					if (TraceRt.On)
					{
						valueInput6 = valueInput5;
						gS_AddDefaultBuffView7 = gS_AddDefaultBuffView6;
						num = 7;
						continue;
					}
					goto IL_01b3;
				case 9:
					gS_AddDefaultBuffView7.value = valueInput6;
					gS_AddDefaultBuffView2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<EBuffViewState>((string)("state"), (string)("state"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_AddDefaultBuffView3 = gS_AddDefaultBuffView2;
						num = 4;
						continue;
					}
					goto IL_01ce;
				case 1:
					gS_AddDefaultBuffView3.state = valueInput2;
					gS_AddDefaultBuffView4 = self;
					valueInput3 = ((FlowNode)(self)).AddValueInput<EBuffValueState>((string)("valueState"), (string)("valueState"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_AddDefaultBuffView5 = gS_AddDefaultBuffView4;
						num = 0;
						continue;
					}
					goto IL_01eb;
				case 7:
					gS_AddDefaultBuffView6 = gS_AddDefaultBuffView7;
					valueInput5 = valueInput6;
					TraceRt.WO((valueInput5), (176621126));
					goto IL_01b3;
				case 0:
					gS_AddDefaultBuffView4 = gS_AddDefaultBuffView5;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (ExprUtility.Multiply((-1733232963), (-865592897))));
					goto IL_01eb;
				case 4:
					gS_AddDefaultBuffView2 = gS_AddDefaultBuffView3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (ExprUtility.Add((-1423240898), (1692438391))));
					goto IL_01ce;
				case 3:
					{
						gS_AddDefaultBuffView.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01eb:
					valueInput4 = valueInput3;
					gS_AddDefaultBuffView5 = gS_AddDefaultBuffView4;
					num = 2;
					continue;
					IL_0209:
					flowOutput = flowOutput2;
					gS_AddDefaultBuffView = gS_AddDefaultBuffView8;
					num = 3;
					continue;
					IL_01ce:
					valueInput2 = valueInput;
					gS_AddDefaultBuffView3 = gS_AddDefaultBuffView2;
					num = 1;
					continue;
					IL_01b3:
					valueInput6 = valueInput5;
					gS_AddDefaultBuffView7 = gS_AddDefaultBuffView6;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((309850932));
			goto IL_019b;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00e3;
			IL_00e3:
			num = 3;
			goto IL_000b;
			IL_000b:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			GS_AddDefaultBuffView gS_AddDefaultBuffView = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).SetBuffView((string)("Default"), (buffGraph.buff.buffConfigId), (buffGraph.buff.level), (((ValueInput<FP>)(gS_AddDefaultBuffView.value)).value), (EBuffViewState)((int)((ValueInput<EBuffViewState>)(gS_AddDefaultBuffView.state)).value), (EBuffValueState)((int)((ValueInput<EBuffValueState>)(gS_AddDefaultBuffView.valueState)).value));
					goto IL_0026;
				case 3:
					gS_AddDefaultBuffView = ((Flow*)((nint)(&f)))->node as GS_AddDefaultBuffView;
					buffGraph = ((Node)(gS_AddDefaultBuffView)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 1:
					{
						((FlowOutput)(gS_AddDefaultBuffView.output)).Call((f));
						return;
					}
					IL_0026:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((498885986));
			goto IL_00e3;
		}
	}
}
