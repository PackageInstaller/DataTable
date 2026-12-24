namespace VGame.UniScript.Impl
{
	public class GS_CharacterTeamPositionHandler : AFlowNodeHandler<GS_CharacterTeamPosition>
	{
		public override void RegisterPorts(GS_CharacterTeamPosition self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0153;
			IL_0153:
			num = 3;
			goto IL_000b;
			IL_000b:
			GS_CharacterTeamPosition gS_CharacterTeamPosition3 = default;
			FlowOutput flowOutput3 = default;
			FlowOutput flowOutput = default;
			GS_CharacterTeamPosition gS_CharacterTeamPosition = default;
			GS_CharacterTeamPosition gS_CharacterTeamPosition6 = default;
			FlowOutput flowOutput4 = default;
			GS_CharacterTeamPosition gS_CharacterTeamPosition5 = default;
			ValueInput<Entity> valueInput2 = default;
			while (true)
			{
				GS_CharacterTeamPosition gS_CharacterTeamPosition8;
				FlowOutput flowOutput6;
				GS_CharacterTeamPosition gS_CharacterTeamPosition7;
				FlowOutput flowOutput5;
				GS_CharacterTeamPosition gS_CharacterTeamPosition2;
				FlowOutput flowOutput2;
				GS_CharacterTeamPosition gS_CharacterTeamPosition4;
				ValueInput<Entity> valueInput;
				switch (num)
				{
				case 0:
					gS_CharacterTeamPosition3.outChr2 = flowOutput3;
					gS_CharacterTeamPosition8 = self;
					flowOutput6 = ((FlowNode)(self)).AddFlowOutput((string)("Chr3"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput6;
						gS_CharacterTeamPosition = gS_CharacterTeamPosition8;
						num = 1;
						continue;
					}
					goto IL_01f1;
				case 7:
					gS_CharacterTeamPosition7 = gS_CharacterTeamPosition6;
					flowOutput5 = flowOutput4;
					TraceRt.WO((flowOutput5), (ExprUtility.Multiply((1229936789), (2038556655))));
					goto IL_01b6;
				case 1:
					gS_CharacterTeamPosition8 = gS_CharacterTeamPosition;
					flowOutput6 = flowOutput;
					TraceRt.WO((flowOutput6), (66014360));
					goto IL_01f1;
				case 4:
					gS_CharacterTeamPosition5.owner = valueInput2;
					gS_CharacterTeamPosition7 = self;
					flowOutput5 = ((FlowNode)(self)).AddFlowOutput((string)("Main"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput5;
						gS_CharacterTeamPosition6 = gS_CharacterTeamPosition7;
						num = 7;
						continue;
					}
					goto IL_01b6;
				case 9:
					gS_CharacterTeamPosition6.outMain = flowOutput4;
					gS_CharacterTeamPosition2 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Chr2"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						gS_CharacterTeamPosition3 = gS_CharacterTeamPosition2;
						num = 8;
						continue;
					}
					goto IL_01d3;
				case 3:
					gS_CharacterTeamPosition4 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<Entity>((string)("owner"), (string)("owner"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_CharacterTeamPosition5 = gS_CharacterTeamPosition4;
						num = 2;
						continue;
					}
					goto IL_019b;
				case 2:
					gS_CharacterTeamPosition4 = gS_CharacterTeamPosition5;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (354136950));
					goto IL_019b;
				case 8:
					gS_CharacterTeamPosition2 = gS_CharacterTeamPosition3;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (321827612));
					goto IL_01d3;
				case 6:
					{
						gS_CharacterTeamPosition.outChr3 = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01b6:
					flowOutput4 = flowOutput5;
					gS_CharacterTeamPosition6 = gS_CharacterTeamPosition7;
					num = 9;
					continue;
					IL_019b:
					valueInput2 = valueInput;
					gS_CharacterTeamPosition5 = gS_CharacterTeamPosition4;
					num = 4;
					continue;
					IL_01d3:
					flowOutput3 = flowOutput2;
					gS_CharacterTeamPosition3 = gS_CharacterTeamPosition2;
					num = 0;
					continue;
					IL_01f1:
					flowOutput = flowOutput6;
					gS_CharacterTeamPosition = gS_CharacterTeamPosition8;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((495916662));
			goto IL_0153;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000c;
			}
			goto IL_0122;
			IL_0122:
			num = 13;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity = default;
			object obj2 = default;
			Unit unit5 = default;
			Unit unit4 = default;
			Entity entity = default;
			Unit unit2 = default;
			GS_CharacterTeamPosition gS_CharacterTeamPosition = default;
			Unit unit6 = default;
			Unit unit = default;
			Entity entity4 = default;
			Unit unit3 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					teamEntity = obj2 as TeamEntity;
					if (teamEntity == null)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					if (unit5 != unit4)
					{
						goto IL_01b2;
					}
					goto IL_028e;
				case 16:
					if (entity != unit4)
					{
						num = 3;
						continue;
					}
					goto IL_028e;
				case 12:
					obj = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_02d0;
				case 7:
					unit2 = entity as Unit;
					if (unit2 != null)
					{
						num = 15;
						continue;
					}
					return;
				case 8:
					((FlowOutput)(gS_CharacterTeamPosition.outMain)).Call((f));
					return;
				case 1:
					unit6 = entity as Unit;
					if (unit6 != null)
					{
						num = 4;
						continue;
					}
					goto IL_015d;
				case 15:
					if (unit2 == unit)
					{
						goto IL_0174;
					}
					return;
				case 9:
					entity = entity4;
					if (entity == null)
					{
						obj = null;
						goto IL_02d0;
					}
					num = 12;
					continue;
				case 2:
					((FlowOutput)(gS_CharacterTeamPosition.outChr3)).Call((f));
					return;
				case 4:
					if (unit6 == unit3)
					{
						goto IL_0140;
					}
					goto IL_015d;
				case 3:
					unit5 = entity as Unit;
					if (unit5 != null)
					{
						num = 6;
						continue;
					}
					goto IL_01b2;
				case 0:
					unit3 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					unit4 = ((TeamEntity)(teamEntity)).GetMemberByIdx((1));
					unit = ((TeamEntity)(teamEntity)).GetMemberByIdx((2));
					if (entity != unit3)
					{
						num = 1;
						continue;
					}
					goto IL_0140;
				case 13:
				{
					gS_CharacterTeamPosition = ((Flow*)((nint)(&f)))->node as GS_CharacterTeamPosition;
					Entity entity2 = ((ValueInput<Entity>)(gS_CharacterTeamPosition.owner)).value;
					Entity entity3 = ((Node)(gS_CharacterTeamPosition)).GraphAgent<Entity>();
					entity4 = ((entity2 != null) ? entity2 : entity3);
					num = 9;
					continue;
				}
				case 10:
					((FlowOutput)(gS_CharacterTeamPosition.outChr2)).Call((f));
					return;
				case 14:
					{
						if (entity != unit)
						{
							num = 7;
							continue;
						}
						goto IL_0174;
					}
					IL_01b2:
					num = 14;
					continue;
					IL_02d0:
					obj2 = obj;
					num = 5;
					continue;
					IL_0140:
					num = 8;
					continue;
					IL_0174:
					num = 2;
					continue;
					IL_028e:
					num = 10;
					continue;
					IL_015d:
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-2072539307), (-1284089745))));
			goto IL_0122;
		}
	}
}
