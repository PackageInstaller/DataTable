namespace VGame.UniScript.Impl
{
	public class GS_GetActionTokenHandler : AFlowNodeHandler<GS_GetActionToken>
	{
		public override void RegisterPorts(GS_GetActionToken self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 7;
			goto IL_0008;
			IL_0008:
			GS_GetActionToken gS_GetActionToken2 = default;
			ValueInput<int> valueInput = default;
			ValueInput<Entity> valueInput2 = default;
			GS_GetActionToken gS_GetActionToken4 = default;
			GS_GetActionToken gS_GetActionToken = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				GS_GetActionToken gS_GetActionToken6;
				ValueInput<int> valueInput4;
				GS_GetActionToken gS_GetActionToken5;
				ValueInput<Entity> valueInput3;
				GS_GetActionToken gS_GetActionToken3;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					gS_GetActionToken6 = gS_GetActionToken2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (125318455));
					goto IL_015b;
				case 7:
					gS_GetActionToken5 = self;
					valueInput3 = ((FlowNode)(self)).AddValueInput<Entity>((string)("目标"), (string)("目标"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput3;
						gS_GetActionToken4 = gS_GetActionToken5;
						num = 4;
						continue;
					}
					goto IL_0140;
				case 4:
					gS_GetActionToken5 = gS_GetActionToken4;
					valueInput3 = valueInput2;
					TraceRt.WO((valueInput3), (ExprUtility.Multiply((-496481727), (207674951))));
					goto IL_0140;
				case 1:
					gS_GetActionToken3 = gS_GetActionToken;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (291835341));
					goto IL_0178;
				case 6:
					gS_GetActionToken4.target = valueInput2;
					gS_GetActionToken6 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<int>((string)("数量"), (string)("num"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_GetActionToken2 = gS_GetActionToken6;
						num = 2;
						continue;
					}
					goto IL_015b;
				case 0:
					gS_GetActionToken2.num = valueInput;
					gS_GetActionToken3 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_GetActionToken = gS_GetActionToken3;
						num = 1;
						continue;
					}
					goto IL_0178;
				case 3:
					{
						gS_GetActionToken.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0140:
					valueInput2 = valueInput3;
					gS_GetActionToken4 = gS_GetActionToken5;
					num = 6;
					continue;
					IL_0178:
					flowOutput = flowOutput2;
					gS_GetActionToken = gS_GetActionToken3;
					num = 3;
					continue;
					IL_015b:
					valueInput = valueInput4;
					gS_GetActionToken2 = gS_GetActionToken6;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((14100006));
			goto IL_0082;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0054;
			IL_0054:
			num = 11;
			goto IL_000c;
			IL_000c:
			object obj2 = default;
			TeamEntity teamEntity = default;
			GS_GetActionToken gS_GetActionToken = default;
			Entity entity4 = default;
			Entity entity3 = default;
			PassiveSkillInstance ownerSkill = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			Unit unit = default;
			BuffViewComponent buffViewComponent = default;
			int num2 = default;
			object obj4 = default;
			while (true)
			{
				object obj5;
				object obj3;
				Entity entity2;
				switch (num)
				{
				case 14:
				{
					TeamEntity obj = obj2 as TeamEntity;
					if (obj == null)
					{
						teamEntity = obj;
						num = 4;
					}
					else
					{
						teamEntity = obj;
						num = 6;
					}
					continue;
				}
				case 4:
					obj5 = null;
					goto IL_023e;
				case 0:
					obj3 = null;
					goto IL_0214;
				case 5:
					entity2 = ((Node)(gS_GetActionToken)).GraphAgent<Entity>();
					goto IL_01ea;
				case 9:
				{
					Entity entity5 = entity4;
					if (entity5 == null)
					{
						entity3 = entity5;
						num = 0;
					}
					else
					{
						entity3 = entity5;
						num = 8;
					}
					continue;
				}
				case 13:
				{
					ownerSkill = buffGraph.buff.ownerSkill;
					BuffViewComponent buffViewComponent2 = ((Entity)(unit)).GetComponent<BuffViewComponent>();
					if (buffViewComponent2 == null)
					{
						buffViewComponent = buffViewComponent2;
						num = 1;
					}
					else
					{
						buffViewComponent = buffViewComponent2;
						num = 3;
					}
					continue;
				}
				case 6:
					obj5 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_023e;
				case 3:
					((BuffViewComponent)(buffViewComponent)).ModifyToken((ETokenType)(4), (num2), (PassiveSkillInstance)(ownerSkill));
					goto case 1;
				case 7:
					buffGraph = ((Node)(gS_GetActionToken)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 13;
						continue;
					}
					goto case 1;
				case 1:
					num = 10;
					continue;
				case 12:
					unit = (Unit)obj4;
					if (unit != null)
					{
						num = 7;
						continue;
					}
					goto case 1;
				case 8:
					obj3 = ((Entity)(entity3)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_0214;
				case 11:
				{
					gS_GetActionToken = ((Flow*)((nint)(&f)))->node as GS_GetActionToken;
					Entity entity = ((ValueInput<Entity>)(gS_GetActionToken.target)).value;
					num2 = ((ValueInput<int>)(gS_GetActionToken.num)).value;
					if (entity != null)
					{
						entity2 = entity;
						goto IL_01ea;
					}
					num = 5;
					continue;
				}
				case 10:
					{
						((FlowOutput)(gS_GetActionToken.output)).Call((f));
						return;
					}
					IL_01ea:
					entity4 = entity2;
					num = 9;
					continue;
					IL_0214:
					obj2 = obj3;
					num = 14;
					continue;
					IL_023e:
					obj4 = obj5;
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-2109426601), (1518912571))));
			goto IL_0054;
		}
	}
}
