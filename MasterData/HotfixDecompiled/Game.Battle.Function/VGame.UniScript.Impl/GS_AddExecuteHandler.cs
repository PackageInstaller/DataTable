namespace VGame.UniScript.Impl
{
	public class GS_AddExecuteHandler : AFlowNodeHandler<GS_AddExecute>
	{
		public override void RegisterPorts(GS_AddExecute self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0057;
			IL_0057:
			num = 2;
			goto IL_000b;
			IL_000b:
			GS_AddExecute gS_AddExecute3 = default;
			ValueInput<Entity> valueInput2 = default;
			FlowOutput flowOutput = default;
			GS_AddExecute gS_AddExecute = default;
			while (true)
			{
				GS_AddExecute gS_AddExecute4;
				FlowOutput flowOutput2;
				GS_AddExecute gS_AddExecute2;
				ValueInput<Entity> valueInput;
				switch (num)
				{
				case 5:
					gS_AddExecute3.owner = valueInput2;
					gS_AddExecute4 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_AddExecute = gS_AddExecute4;
						num = 0;
						continue;
					}
					goto IL_0116;
				case 0:
					gS_AddExecute4 = gS_AddExecute;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (345659348));
					goto IL_0116;
				case 2:
					gS_AddExecute2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<Entity>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_AddExecute3 = gS_AddExecute2;
						num = 4;
						continue;
					}
					goto IL_00fb;
				case 4:
					gS_AddExecute2 = gS_AddExecute3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (48644539));
					goto IL_00fb;
				case 3:
					{
						gS_AddExecute.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0116:
					flowOutput = flowOutput2;
					gS_AddExecute = gS_AddExecute4;
					num = 3;
					continue;
					IL_00fb:
					valueInput2 = valueInput;
					gS_AddExecute3 = gS_AddExecute2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1928859195), (9357736))));
			goto IL_0057;
		}

		public override void OnGraphStoped(GS_AddExecute self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				GS_AddExecuteHandler.ClearOwnExecute((GS_AddExecute)(self));
				return;
			}
			TraceRt.E0((ExprUtility.Xor((-1444595650), (-1243698805))));
			goto IL_0038;
		}

		private unsafe static void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_007c;
			IL_007c:
			num = 8;
			goto IL_000b;
			IL_000b:
			GS_AddExecute gS_AddExecute3 = default;
			Unit unit3 = default;
			Unit unit2 = default;
			GS_AddExecute gS_AddExecute = default;
			while (true)
			{
				GS_AddExecute gS_AddExecute2;
				Unit unit;
				switch (num)
				{
				case 7:
					gS_AddExecute2 = gS_AddExecute3;
					unit = unit3;
					TraceRt.WO((unit), (255062699));
					goto IL_0141;
				case 4:
					gS_AddExecute3.lastTarget = unit3;
					ExecuteComponentSystem.SetExecute((Unit)(unit2), (gS_AddExecute.hpLineRatio), (gS_AddExecute.executeDamage), (gS_AddExecute));
					goto IL_010b;
				case 8:
					gS_AddExecute = ((Flow*)((nint)(&f)))->node as GS_AddExecute;
					unit2 = GS_AddExecuteHandler.ResolveTarget((GS_AddExecute)(gS_AddExecute));
					num = ((unit2 != null) ? 3 : 2);
					continue;
				case 3:
					num = (gS_AddExecute.add ? 5 : 1);
					continue;
				case 1:
					GS_AddExecuteHandler.ClearOwnExecute((GS_AddExecute)(gS_AddExecute));
					goto IL_010b;
				case 5:
					gS_AddExecute2 = gS_AddExecute;
					unit = unit2;
					if (TraceRt.On)
					{
						unit3 = unit;
						gS_AddExecute3 = gS_AddExecute2;
						num = 7;
						continue;
					}
					goto IL_0141;
				case 2:
					((FlowOutput)(gS_AddExecute.output)).Call((f));
					return;
				case 0:
					{
						((FlowOutput)(gS_AddExecute.output)).Call((f));
						return;
					}
					IL_0141:
					unit3 = unit;
					gS_AddExecute3 = gS_AddExecute2;
					num = 4;
					continue;
					IL_010b:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((380965552));
			goto IL_007c;
		}

		private static void ClearOwnExecute(GS_AddExecute self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0048;
			IL_0048:
			num = 0;
			goto IL_000b;
			IL_000b:
			object obj3 = default;
			GS_AddExecute gS_AddExecute3 = default;
			GS_AddExecute gS_AddExecute = default;
			object obj = default;
			while (true)
			{
				GS_AddExecute gS_AddExecute2;
				object obj2;
				GS_AddExecute gS_AddExecute4;
				object obj4;
				switch (num)
				{
				case 6:
					gS_AddExecute2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj3 = obj2;
						gS_AddExecute3 = gS_AddExecute2;
						num = 2;
						continue;
					}
					goto IL_0110;
				case 1:
					gS_AddExecute3.lastTarget = (Unit)obj3;
					return;
				case 8:
					gS_AddExecute4 = gS_AddExecute;
					obj4 = obj;
					TraceRt.WO((obj4), (375342993));
					goto IL_012b;
				case 0:
					if (self.lastTarget != null)
					{
						num = 4;
						continue;
					}
					goto IL_0061;
				case 4:
					if (((Entity)(self.lastTarget)).IsDisposed)
					{
						goto IL_0061;
					}
					num = 7;
					continue;
				case 7:
					ExecuteComponentSystem.ClearExecute((Unit)(self.lastTarget), (self));
					gS_AddExecute4 = self;
					obj4 = null;
					if (TraceRt.On)
					{
						obj = obj4;
						gS_AddExecute = gS_AddExecute4;
						num = 8;
						continue;
					}
					goto IL_012b;
				case 2:
					gS_AddExecute2 = gS_AddExecute3;
					obj2 = obj3;
					TraceRt.WO((obj2), (234496717));
					goto IL_0110;
				case 3:
					{
						gS_AddExecute.lastTarget = (Unit)obj;
						return;
					}
					IL_0110:
					obj3 = obj2;
					gS_AddExecute3 = gS_AddExecute2;
					num = 1;
					continue;
					IL_0061:
					num = 6;
					continue;
					IL_012b:
					obj = obj4;
					gS_AddExecute = gS_AddExecute4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((430483669));
			goto IL_0048;
		}

		private static Unit ResolveTarget(GS_AddExecute self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006d;
			IL_006d:
			num = 5;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			Entity entity4 = default;
			Unit result = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				Entity entity2;
				object obj;
				switch (num)
				{
				case 5:
				{
					Entity entity3 = ((ValueInput<Entity>)(self.owner)).value;
					if (entity3 == null)
					{
						num = 1;
						continue;
					}
					entity2 = entity3;
					goto IL_00b7;
				}
				case 1:
					entity2 = ((Node)(self)).GraphAgent<Entity>();
					goto IL_00b7;
				case 0:
					entity = entity4;
					obj = entity as Unit;
					if (obj == null)
					{
						result = (Unit)obj;
						num = 4;
						continue;
					}
					goto IL_00ea;
				case 3:
					return null;
				case 4:
				{
					TeamEntity obj2 = entity as TeamEntity;
					if (obj2 == null)
					{
						teamEntity = obj2;
						num = 3;
					}
					else
					{
						teamEntity = obj2;
						num = 7;
					}
					continue;
				}
				case 7:
					obj = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_00ea;
				case 6:
					{
						return result;
					}
					IL_00b7:
					entity4 = entity2;
					num = 0;
					continue;
					IL_00ea:
					result = (Unit)obj;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((31241420));
			goto IL_006d;
		}
	}
}
