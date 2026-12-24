namespace VGame.UniScript.Impl
{
	public class GS_AddAtkModifyHandler : AFlowNodeHandler<GS_AddAtkModify>
	{
		public override void RegisterPorts(GS_AddAtkModify self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0209;
			IL_0209:
			num = 13;
			goto IL_000b;
			IL_000b:
			GS_AddAtkModify gS_AddAtkModify4 = default;
			ValueInput<ENumericPart> valueInput3 = default;
			ValueInput<FP> valueInput4 = default;
			GS_AddAtkModify gS_AddAtkModify5 = default;
			GS_AddAtkModify gS_AddAtkModify = default;
			FlowOutput flowOutput = default;
			GS_AddAtkModify gS_AddAtkModify14 = default;
			ValueInput<Unit> valueInput12 = default;
			ValueInput<ENumericId> valueInput = default;
			GS_AddAtkModify gS_AddAtkModify2 = default;
			GS_AddAtkModify gS_AddAtkModify8 = default;
			ValueInput<int> valueInput7 = default;
			GS_AddAtkModify gS_AddAtkModify11 = default;
			ValueInput<bool> valueInput10 = default;
			while (true)
			{
				GS_AddAtkModify gS_AddAtkModify6;
				ValueInput<FP> valueInput5;
				GS_AddAtkModify gS_AddAtkModify12;
				FlowOutput flowOutput2;
				GS_AddAtkModify gS_AddAtkModify9;
				ValueInput<ENumericId> valueInput8;
				GS_AddAtkModify gS_AddAtkModify7;
				ValueInput<int> valueInput6;
				GS_AddAtkModify gS_AddAtkModify10;
				ValueInput<bool> valueInput9;
				GS_AddAtkModify gS_AddAtkModify13;
				ValueInput<Unit> valueInput11;
				GS_AddAtkModify gS_AddAtkModify3;
				ValueInput<ENumericPart> valueInput2;
				switch (num)
				{
				case 2:
					gS_AddAtkModify4.partPort = valueInput3;
					gS_AddAtkModify6 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<FP>((string)("value"), (string)("value"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput5;
						gS_AddAtkModify5 = gS_AddAtkModify6;
						num = 0;
						continue;
					}
					goto IL_02ff;
				case 15:
					gS_AddAtkModify12 = gS_AddAtkModify;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Multiply((1668493347), (-372106093))));
					goto IL_0359;
				case 5:
					gS_AddAtkModify14.owner = valueInput12;
					gS_AddAtkModify9 = self;
					valueInput8 = ((FlowNode)(self)).AddValueInput<ENumericId>((string)("nid"), (string)("nid"));
					if (TraceRt.On)
					{
						valueInput = valueInput8;
						gS_AddAtkModify2 = gS_AddAtkModify9;
						num = 14;
						continue;
					}
					goto IL_02c4;
				case 3:
					gS_AddAtkModify7 = gS_AddAtkModify8;
					valueInput6 = valueInput7;
					TraceRt.WO((valueInput6), (ExprUtility.Multiply((-335811217), (-1035979820))));
					goto IL_031d;
				case 10:
					gS_AddAtkModify11.vaildNow = valueInput10;
					gS_AddAtkModify12 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_AddAtkModify = gS_AddAtkModify12;
						num = 15;
						continue;
					}
					goto IL_0359;
				case 14:
					gS_AddAtkModify9 = gS_AddAtkModify2;
					valueInput8 = valueInput;
					TraceRt.WO((valueInput8), (1591916));
					goto IL_02c4;
				case 12:
					gS_AddAtkModify10 = gS_AddAtkModify11;
					valueInput9 = valueInput10;
					TraceRt.WO((valueInput9), (20517926 ^ 0x4A065B));
					goto IL_033b;
				case 0:
					gS_AddAtkModify6 = gS_AddAtkModify5;
					valueInput5 = valueInput4;
					TraceRt.WO((valueInput5), (318571416));
					goto IL_02ff;
				case 13:
					gS_AddAtkModify13 = self;
					valueInput11 = ((FlowNode)(self)).AddValueInput<Unit>((string)("owner"), (string)("owner"));
					if (TraceRt.On)
					{
						valueInput12 = valueInput11;
						gS_AddAtkModify14 = gS_AddAtkModify13;
						num = 1;
						continue;
					}
					goto IL_02a9;
				case 1:
					gS_AddAtkModify13 = gS_AddAtkModify14;
					valueInput11 = valueInput12;
					TraceRt.WO((valueInput11), (492824146));
					goto IL_02a9;
				case 6:
					gS_AddAtkModify8.vaildTime = valueInput7;
					gS_AddAtkModify10 = self;
					valueInput9 = ((FlowNode)(self)).AddValueInput<bool>((string)("立刻生效"), (string)("vaildNow"));
					if (TraceRt.On)
					{
						valueInput10 = valueInput9;
						gS_AddAtkModify11 = gS_AddAtkModify10;
						num = 12;
						continue;
					}
					goto IL_033b;
				case 8:
					gS_AddAtkModify3 = gS_AddAtkModify4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (407027485));
					goto IL_02e1;
				case 4:
					gS_AddAtkModify5.valuePort = valueInput4;
					gS_AddAtkModify7 = self;
					valueInput6 = ((FlowNode)(self)).AddValueInput<int>((string)("生效次数(-1表示无限)"), (string)("vaildTime"));
					if (TraceRt.On)
					{
						valueInput7 = valueInput6;
						gS_AddAtkModify8 = gS_AddAtkModify7;
						num = 3;
						continue;
					}
					goto IL_031d;
				case 11:
					gS_AddAtkModify2.nidPort = valueInput;
					gS_AddAtkModify3 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<ENumericPart>((string)("part"), (string)("part"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_AddAtkModify4 = gS_AddAtkModify3;
						num = 8;
						continue;
					}
					goto IL_02e1;
				case 9:
					{
						gS_AddAtkModify.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_02ff:
					valueInput4 = valueInput5;
					gS_AddAtkModify5 = gS_AddAtkModify6;
					num = 4;
					continue;
					IL_02c4:
					valueInput = valueInput8;
					gS_AddAtkModify2 = gS_AddAtkModify9;
					num = 11;
					continue;
					IL_02e1:
					valueInput3 = valueInput2;
					gS_AddAtkModify4 = gS_AddAtkModify3;
					num = 2;
					continue;
					IL_0359:
					flowOutput = flowOutput2;
					gS_AddAtkModify = gS_AddAtkModify12;
					num = 9;
					continue;
					IL_02a9:
					valueInput12 = valueInput11;
					gS_AddAtkModify14 = gS_AddAtkModify13;
					num = 5;
					continue;
					IL_033b:
					valueInput10 = valueInput9;
					gS_AddAtkModify11 = gS_AddAtkModify10;
					num = 10;
					continue;
					IL_031d:
					valueInput7 = valueInput6;
					gS_AddAtkModify8 = gS_AddAtkModify7;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((189670622));
			goto IL_0209;
		}

		private unsafe static void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004c;
			IL_004c:
			num = 0;
			goto IL_0008;
			IL_0008:
			GS_AddAtkModify gS_AddAtkModify = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					gS_AddAtkModify = ((Flow*)((nint)(&f)))->node as GS_AddAtkModify;
					unit = GS_AddAtkModifyHandler.ResolveTarget((GS_AddAtkModify)(gS_AddAtkModify));
					if (unit != null)
					{
						goto IL_003c;
					}
					return;
				case 1:
					((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).AddAtkModify((ENumericId)((int)((ValueInput<ENumericId>)(gS_AddAtkModify.nidPort)).value), (ENumericPart)((int)((ValueInput<ENumericPart>)(gS_AddAtkModify.partPort)).value), (((ValueInput<FP>)(gS_AddAtkModify.valuePort)).value), (List<atkFliter>)(gS_AddAtkModify.fliters), (((ValueInput<int>)(gS_AddAtkModify.vaildTime)).value), ((((ValueInput<bool>)(gS_AddAtkModify.vaildNow)).value ? ((byte)1) : ((byte)0))) != 0);
					((FlowOutput)(gS_AddAtkModify.output)).Call((f));
					return;
				}
				break;
				IL_003c:
				num = 1;
			}
			TraceRt.E0((211524759));
			goto IL_004c;
		}

		private static Unit ResolveTarget(GS_AddAtkModify self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0089;
			IL_0089:
			num = 5;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			Entity entity2 = default;
			Unit result = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				Entity entity3;
				object obj;
				switch (num)
				{
				case 7:
					entity3 = ((Node)(self)).GraphAgent<Entity>();
					goto IL_00c3;
				case 0:
					entity = entity2;
					obj = entity as Unit;
					if (obj == null)
					{
						result = (Unit)obj;
						num = 3;
						continue;
					}
					goto IL_00f6;
				case 5:
				{
					Entity entity4 = ((ValueInput<Unit>)(self.owner)).value;
					if (entity4 != null)
					{
						entity3 = entity4;
						goto IL_00c3;
					}
					num = 7;
					continue;
				}
				case 3:
				{
					TeamEntity obj2 = entity as TeamEntity;
					if (obj2 == null)
					{
						teamEntity = obj2;
						num = 4;
					}
					else
					{
						teamEntity = obj2;
						num = 6;
					}
					continue;
				}
				case 6:
					obj = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_00f6;
				case 4:
					return null;
				case 2:
					{
						return result;
					}
					IL_00c3:
					entity2 = entity3;
					num = 0;
					continue;
					IL_00f6:
					result = (Unit)obj;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((205579974));
			goto IL_0089;
		}
	}
}
