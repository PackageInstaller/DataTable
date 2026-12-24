namespace VGame.UniScript.Impl
{
	public class GS_SetTokenStateHandler : AFlowNodeHandler<GS_SetTokenState>
	{
		public override void RegisterPorts(GS_SetTokenState self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0054;
			IL_0054:
			num = 1;
			goto IL_000b;
			IL_000b:
			GS_SetTokenState gS_SetTokenState = default;
			FlowOutput flowOutput = default;
			GS_SetTokenState gS_SetTokenState5 = default;
			ValueInput<Unit> valueInput3 = default;
			GS_SetTokenState gS_SetTokenState6 = default;
			ValueInput<ETokenType> valueInput4 = default;
			GS_SetTokenState gS_SetTokenState2 = default;
			ValueInput<int> valueInput = default;
			while (true)
			{
				GS_SetTokenState gS_SetTokenState3;
				FlowOutput flowOutput2;
				GS_SetTokenState gS_SetTokenState4;
				ValueInput<Unit> valueInput2;
				GS_SetTokenState gS_SetTokenState8;
				ValueInput<ETokenType> valueInput6;
				GS_SetTokenState gS_SetTokenState7;
				ValueInput<int> valueInput5;
				switch (num)
				{
				case 3:
					gS_SetTokenState3 = gS_SetTokenState;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (190372764));
					goto IL_01df;
				case 8:
					gS_SetTokenState4 = gS_SetTokenState5;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (371332203));
					goto IL_0189;
				case 1:
					gS_SetTokenState4 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<Unit>((string)("owner"), (string)("owner"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_SetTokenState5 = gS_SetTokenState4;
						num = 8;
						continue;
					}
					goto IL_0189;
				case 0:
					gS_SetTokenState8 = gS_SetTokenState6;
					valueInput6 = valueInput4;
					TraceRt.WO((valueInput6), (ExprUtility.Add((1654716992), (-1327625273))));
					goto IL_01a4;
				case 2:
					gS_SetTokenState5.owner = valueInput3;
					gS_SetTokenState8 = self;
					valueInput6 = ((FlowNode)(self)).AddValueInput<ETokenType>((string)("Token类型"), (string)("Type"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput6;
						gS_SetTokenState6 = gS_SetTokenState8;
						num = 0;
						continue;
					}
					goto IL_01a4;
				case 9:
					gS_SetTokenState7 = gS_SetTokenState2;
					valueInput5 = valueInput;
					TraceRt.WO((valueInput5), (477121835));
					goto IL_01c1;
				case 5:
					gS_SetTokenState6.type = valueInput4;
					gS_SetTokenState7 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<int>((string)("状态"), (string)("State"));
					if (TraceRt.On)
					{
						valueInput = valueInput5;
						gS_SetTokenState2 = gS_SetTokenState7;
						num = 9;
						continue;
					}
					goto IL_01c1;
				case 7:
					gS_SetTokenState2.state = valueInput;
					gS_SetTokenState3 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SetTokenState = gS_SetTokenState3;
						num = 3;
						continue;
					}
					goto IL_01df;
				case 6:
					{
						gS_SetTokenState.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0189:
					valueInput3 = valueInput2;
					gS_SetTokenState5 = gS_SetTokenState4;
					num = 2;
					continue;
					IL_01c1:
					valueInput = valueInput5;
					gS_SetTokenState2 = gS_SetTokenState7;
					num = 7;
					continue;
					IL_01a4:
					valueInput4 = valueInput6;
					gS_SetTokenState6 = gS_SetTokenState8;
					num = 5;
					continue;
					IL_01df:
					flowOutput = flowOutput2;
					gS_SetTokenState = gS_SetTokenState3;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((285664594));
			goto IL_0054;
		}

		private unsafe static void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			GS_SetTokenState gS_SetTokenState = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					gS_SetTokenState = ((Flow*)((nint)(&f)))->node as GS_SetTokenState;
					unit = GS_SetTokenStateHandler.ResolveTarget((GS_SetTokenState)(gS_SetTokenState));
					if (unit != null)
					{
						goto IL_0024;
					}
					return;
				case 0:
					((Entity)(unit)).SetTokenState((ETokenType)((int)((ValueInput<ETokenType>)(gS_SetTokenState.type)).value), (((ValueInput<int>)(gS_SetTokenState.state)).value));
					((FlowOutput)(gS_SetTokenState.output)).Call((f));
					return;
				}
				break;
				IL_0024:
				num = 0;
			}
			TraceRt.E0((21461008));
			goto IL_001c;
		}

		private static Unit ResolveTarget(GS_SetTokenState self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0090;
			IL_0090:
			num = 3;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity = default;
			Entity entity = default;
			Entity entity2 = default;
			Unit result = default;
			while (true)
			{
				object obj2;
				Entity entity3;
				switch (num)
				{
				case 0:
					obj2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_00f9;
				case 6:
					entity = entity2;
					obj2 = entity as Unit;
					if (obj2 == null)
					{
						result = (Unit)obj2;
						num = 2;
						continue;
					}
					goto IL_00f9;
				case 3:
				{
					Entity entity4 = ((ValueInput<Unit>)(self.owner)).value;
					if (entity4 != null)
					{
						entity3 = entity4;
						goto IL_00c6;
					}
					num = 7;
					continue;
				}
				case 7:
					entity3 = ((Node)(self)).GraphAgent<Entity>();
					goto IL_00c6;
				case 2:
				{
					TeamEntity obj = entity as TeamEntity;
					if (obj == null)
					{
						teamEntity = obj;
						num = 5;
					}
					else
					{
						teamEntity = obj;
						num = 0;
					}
					continue;
				}
				case 5:
					return null;
				case 4:
					{
						return result;
					}
					IL_00c6:
					entity2 = entity3;
					num = 6;
					continue;
					IL_00f9:
					result = (Unit)obj2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((165266658));
			goto IL_0090;
		}
	}
}
