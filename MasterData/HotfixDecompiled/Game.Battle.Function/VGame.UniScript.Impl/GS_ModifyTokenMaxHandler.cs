namespace VGame.UniScript.Impl
{
	public class GS_ModifyTokenMaxHandler : AFlowNodeHandler<GS_ModifyTokenMax>
	{
		public override void RegisterPorts(GS_ModifyTokenMax self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0066;
			IL_0066:
			num = 0;
			goto IL_000b;
			IL_000b:
			GS_ModifyTokenMax gS_ModifyTokenMax5 = default;
			ValueInput<Unit> valueInput3 = default;
			GS_ModifyTokenMax gS_ModifyTokenMax = default;
			FlowOutput flowOutput = default;
			ValueInput<ETokenType> valueInput2 = default;
			GS_ModifyTokenMax gS_ModifyTokenMax3 = default;
			while (true)
			{
				GS_ModifyTokenMax gS_ModifyTokenMax6;
				ValueInput<Unit> valueInput4;
				GS_ModifyTokenMax gS_ModifyTokenMax4;
				FlowOutput flowOutput2;
				GS_ModifyTokenMax gS_ModifyTokenMax2;
				ValueInput<ETokenType> valueInput;
				switch (num)
				{
				case 6:
					gS_ModifyTokenMax6 = gS_ModifyTokenMax5;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (169821711));
					goto IL_0146;
				case 2:
					gS_ModifyTokenMax4 = gS_ModifyTokenMax;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (136784093));
					goto IL_017e;
				case 0:
					gS_ModifyTokenMax6 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<Unit>((string)("owner"), (string)("owner"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						gS_ModifyTokenMax5 = gS_ModifyTokenMax6;
						num = 6;
						continue;
					}
					goto IL_0146;
				case 4:
					gS_ModifyTokenMax5.owner = valueInput3;
					gS_ModifyTokenMax2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<ETokenType>((string)("Token类型"), (string)("Type"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_ModifyTokenMax3 = gS_ModifyTokenMax2;
						num = 1;
						continue;
					}
					goto IL_0161;
				case 5:
					gS_ModifyTokenMax3.type = valueInput2;
					gS_ModifyTokenMax4 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ModifyTokenMax = gS_ModifyTokenMax4;
						num = 2;
						continue;
					}
					goto IL_017e;
				case 1:
					gS_ModifyTokenMax2 = gS_ModifyTokenMax3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (425916595));
					goto IL_0161;
				case 3:
					{
						gS_ModifyTokenMax.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_017e:
					flowOutput = flowOutput2;
					gS_ModifyTokenMax = gS_ModifyTokenMax4;
					num = 3;
					continue;
					IL_0161:
					valueInput2 = valueInput;
					gS_ModifyTokenMax3 = gS_ModifyTokenMax2;
					num = 5;
					continue;
					IL_0146:
					valueInput3 = valueInput4;
					gS_ModifyTokenMax5 = gS_ModifyTokenMax6;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((177936086));
			goto IL_0066;
		}

		private unsafe static void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0083;
			IL_0083:
			num = 0;
			goto IL_0008;
			IL_0008:
			GS_ModifyTokenMax gS_ModifyTokenMax = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!gS_ModifyTokenMax.restore) ? 3 : 1);
					continue;
				case 0:
					gS_ModifyTokenMax = ((Flow*)((nint)(&f)))->node as GS_ModifyTokenMax;
					entity = GS_ModifyTokenMaxHandler.ResolveTarget((GS_ModifyTokenMax)(gS_ModifyTokenMax));
					if (entity != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					((Entity)(entity)).RestoreTokenMax((ETokenType)((int)((ValueInput<ETokenType>)(gS_ModifyTokenMax.type)).value));
					goto IL_006a;
				case 3:
					((Entity)(entity)).SetTokenMax((ETokenType)((int)((ValueInput<ETokenType>)(gS_ModifyTokenMax.type)).value), (gS_ModifyTokenMax.value));
					goto IL_006a;
				case 4:
					{
						((FlowOutput)(gS_ModifyTokenMax.output)).Call((f));
						return;
					}
					IL_006a:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((242164229));
			goto IL_0083;
		}

		private static Entity ResolveTarget(GS_ModifyTokenMax self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_0057;
			IL_0057:
			num = 7;
			goto IL_000c;
			IL_000c:
			CToken cToken = default;
			TeamEntity teamEntity = default;
			Unit unit = default;
			Entity entity2 = default;
			Entity entity = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					if (!((CToken)(cToken)).IsTeamToken)
					{
						num = 3;
						continue;
					}
					return teamEntity;
				case 3:
					return ((TeamEntity)(teamEntity)).GetCurMainMember();
				case 5:
					unit = entity2 as Unit;
					if (unit == null)
					{
						return null;
					}
					num = 2;
					continue;
				case 8:
					obj = ((ValueInput<Unit>)(self.owner)).value;
					if (obj == null)
					{
						entity = (Entity)obj;
						num = 1;
						continue;
					}
					goto IL_015a;
				case 0:
					entity2 = entity;
					teamEntity = entity2 as TeamEntity;
					num = ((teamEntity == null) ? 5 : 4);
					continue;
				case 7:
					cToken = ((ETokenType)((int)((ValueInput<ETokenType>)(self.type)).value)).GetTokenCfg((ExprUtility.Multiply((-1691519837), (0))));
					if (cToken == null)
					{
						return null;
					}
					num = 8;
					continue;
				case 1:
					obj = ((Node)(self)).GraphAgent<Entity>();
					goto IL_015a;
				case 2:
					{
						return ((Unit)(unit)).GetTokenHolder((CToken)(cToken));
					}
					IL_015a:
					entity = (Entity)obj;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((151324139));
			goto IL_0057;
		}
	}
}
