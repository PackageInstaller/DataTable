namespace VGame.UniScript.Impl
{
	public class GS_ClearManaHandler : AFlowNodeHandler<GS_ClearMana>
	{
		public override void RegisterPorts(GS_ClearMana self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0048;
			IL_0048:
			num = 2;
			goto IL_000b;
			IL_000b:
			GS_ClearMana gS_ClearMana2 = default;
			ValueInput<Entity> valueInput = default;
			GS_ClearMana gS_ClearMana = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_ClearMana gS_ClearMana4;
				ValueInput<Entity> valueInput2;
				GS_ClearMana gS_ClearMana3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					gS_ClearMana4 = gS_ClearMana2;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (97798345 ^ 0xE1E647F));
					goto IL_00e3;
				case 2:
					gS_ClearMana4 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<Entity>((string)("清空目标"), (string)("清空目标"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_ClearMana2 = gS_ClearMana4;
						num = 0;
						continue;
					}
					goto IL_00e3;
				case 4:
					gS_ClearMana3 = gS_ClearMana;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (278566724));
					goto IL_00fe;
				case 3:
					gS_ClearMana2.clearTarget = valueInput;
					gS_ClearMana3 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ClearMana = gS_ClearMana3;
						num = 4;
						continue;
					}
					goto IL_00fe;
				case 5:
					{
						gS_ClearMana.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_00fe:
					flowOutput = flowOutput2;
					gS_ClearMana = gS_ClearMana3;
					num = 5;
					continue;
					IL_00e3:
					valueInput = valueInput2;
					gS_ClearMana2 = gS_ClearMana4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((19994254));
			goto IL_0048;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00ac;
			IL_00ac:
			num = 3;
			goto IL_000b;
			IL_000b:
			GS_ClearMana gS_ClearMana = default;
			Unit unit = default;
			Entity entity = default;
			while (true)
			{
				Entity entity2;
				switch (num)
				{
				case 2:
					entity2 = ((Node)(gS_ClearMana)).GraphAgent<Entity>();
					goto IL_00e1;
				case 3:
				{
					gS_ClearMana = ((Flow*)((nint)(&f)))->node as GS_ClearMana;
					Entity entity3 = ((ValueInput<Entity>)(gS_ClearMana.clearTarget)).value;
					if (entity3 != null)
					{
						entity2 = entity3;
						goto IL_00e1;
					}
					num = 2;
					continue;
				}
				case 1:
					unit = entity as Unit;
					if (unit != null)
					{
						num = 5;
						continue;
					}
					goto IL_00c2;
				case 5:
					((Unit)(unit)).ClearMana();
					goto IL_00c2;
				case 0:
					{
						((FlowOutput)(gS_ClearMana.output)).Call((f));
						return;
					}
					IL_00e1:
					entity = entity2;
					num = 1;
					continue;
					IL_00c2:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((241653639), (-178208100))));
			goto IL_00ac;
		}
	}
}
