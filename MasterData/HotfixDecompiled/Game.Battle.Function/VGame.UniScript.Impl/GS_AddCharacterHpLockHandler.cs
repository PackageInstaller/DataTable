namespace VGame.UniScript.Impl
{
	public class GS_AddCharacterHpLockHandler : AFlowNodeHandler<GS_AddCharacterHpLock>
	{
		public override void RegisterPorts(GS_AddCharacterHpLock self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_02af;
			IL_02af:
			num = 3;
			goto IL_000b;
			IL_000b:
			GS_AddCharacterHpLock gS_AddCharacterHpLock3 = default;
			ValueInput<FP> valueInput2 = default;
			FlowOutput flowOutput = default;
			GS_AddCharacterHpLock gS_AddCharacterHpLock = default;
			ValueInput<Entity> valueInput7 = default;
			GS_AddCharacterHpLock gS_AddCharacterHpLock8 = default;
			GS_AddCharacterHpLock gS_AddCharacterHpLock10 = default;
			ValueInput<bool> valueInput9 = default;
			GS_AddCharacterHpLock gS_AddCharacterHpLock5 = default;
			ValueInput<bool> valueInput4 = default;
			ValueInput<bool> valueInput5 = default;
			GS_AddCharacterHpLock gS_AddCharacterHpLock6 = default;
			while (true)
			{
				GS_AddCharacterHpLock gS_AddCharacterHpLock11;
				FlowOutput flowOutput2;
				GS_AddCharacterHpLock gS_AddCharacterHpLock7;
				ValueInput<Entity> valueInput6;
				GS_AddCharacterHpLock gS_AddCharacterHpLock9;
				ValueInput<bool> valueInput8;
				GS_AddCharacterHpLock gS_AddCharacterHpLock12;
				ValueInput<bool> valueInput10;
				GS_AddCharacterHpLock gS_AddCharacterHpLock4;
				ValueInput<bool> valueInput3;
				GS_AddCharacterHpLock gS_AddCharacterHpLock2;
				ValueInput<FP> valueInput;
				switch (num)
				{
				case 5:
					gS_AddCharacterHpLock3.value = valueInput2;
					gS_AddCharacterHpLock11 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_AddCharacterHpLock = gS_AddCharacterHpLock11;
						num = 9;
						continue;
					}
					goto IL_0359;
				case 3:
					gS_AddCharacterHpLock7 = self;
					valueInput6 = ((FlowNode)(self)).AddValueInput<Entity>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput7 = valueInput6;
						gS_AddCharacterHpLock8 = gS_AddCharacterHpLock7;
						num = 6;
						continue;
					}
					goto IL_02c7;
				case 12:
					gS_AddCharacterHpLock9 = gS_AddCharacterHpLock10;
					valueInput8 = valueInput9;
					TraceRt.WO((valueInput8), (ExprUtility.Multiply((657829689), (-942045258))));
					goto IL_02e2;
				case 10:
					gS_AddCharacterHpLock5.isTeam = valueInput4;
					gS_AddCharacterHpLock12 = self;
					valueInput10 = ((ValueInput<bool>)(((FlowNode)(self)).AddValueInput<bool>((string)("按百分比"), (string)("isPercent")))).SetDefaultAndSerializedValue((((byte)(0))) != 0);
					if (TraceRt.On)
					{
						valueInput5 = valueInput10;
						gS_AddCharacterHpLock6 = gS_AddCharacterHpLock12;
						num = 13;
						continue;
					}
					goto IL_031d;
				case 8:
					gS_AddCharacterHpLock10.add = valueInput9;
					gS_AddCharacterHpLock4 = self;
					valueInput3 = ((ValueInput<bool>)(((FlowNode)(self)).AddValueInput<bool>((string)("队伍锁血"), (string)("isTeam")))).SetDefaultAndSerializedValue((((byte)(0))) != 0);
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_AddCharacterHpLock5 = gS_AddCharacterHpLock4;
						num = 2;
						continue;
					}
					goto IL_02ff;
				case 6:
					gS_AddCharacterHpLock7 = gS_AddCharacterHpLock8;
					valueInput6 = valueInput7;
					TraceRt.WO((valueInput6), (0x1BBED99A ^ 17556267));
					goto IL_02c7;
				case 13:
					gS_AddCharacterHpLock12 = gS_AddCharacterHpLock6;
					valueInput10 = valueInput5;
					TraceRt.WO((valueInput10), (289544982));
					goto IL_031d;
				case 9:
					gS_AddCharacterHpLock11 = gS_AddCharacterHpLock;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (269109968));
					goto IL_0359;
				case 11:
					gS_AddCharacterHpLock8.owner = valueInput7;
					gS_AddCharacterHpLock9 = self;
					valueInput8 = ((ValueInput<bool>)(((FlowNode)(self)).AddValueInput<bool>((string)("增加/移除"), (string)("add")))).SetDefaultAndSerializedValue((((byte)(1))) != 0);
					if (TraceRt.On)
					{
						valueInput9 = valueInput8;
						gS_AddCharacterHpLock10 = gS_AddCharacterHpLock9;
						num = 12;
						continue;
					}
					goto IL_02e2;
				case 7:
					gS_AddCharacterHpLock6.isPercent = valueInput5;
					gS_AddCharacterHpLock2 = self;
					valueInput = ((ValueInput<FP>)(((FlowNode)(self)).AddValueInput<FP>((string)("保留值(数值或百分比0~1)"), (string)("value")))).SetDefaultAndSerializedValue(((1)));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_AddCharacterHpLock3 = gS_AddCharacterHpLock2;
						num = 0;
						continue;
					}
					goto IL_033b;
				case 2:
					gS_AddCharacterHpLock4 = gS_AddCharacterHpLock5;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (ExprUtility.Add((-1433880), (50628231))));
					goto IL_02ff;
				case 0:
					gS_AddCharacterHpLock2 = gS_AddCharacterHpLock3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (221079055));
					goto IL_033b;
				case 4:
					{
						gS_AddCharacterHpLock.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_033b:
					valueInput2 = valueInput;
					gS_AddCharacterHpLock3 = gS_AddCharacterHpLock2;
					num = 5;
					continue;
					IL_0359:
					flowOutput = flowOutput2;
					gS_AddCharacterHpLock = gS_AddCharacterHpLock11;
					num = 4;
					continue;
					IL_02c7:
					valueInput7 = valueInput6;
					gS_AddCharacterHpLock8 = gS_AddCharacterHpLock7;
					num = 11;
					continue;
					IL_02ff:
					valueInput4 = valueInput3;
					gS_AddCharacterHpLock5 = gS_AddCharacterHpLock4;
					num = 10;
					continue;
					IL_031d:
					valueInput5 = valueInput10;
					gS_AddCharacterHpLock6 = gS_AddCharacterHpLock12;
					num = 7;
					continue;
					IL_02e2:
					valueInput9 = valueInput8;
					gS_AddCharacterHpLock10 = gS_AddCharacterHpLock9;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((686451145), (907663999))));
			goto IL_02af;
		}

		public override void OnGraphStoped(GS_AddCharacterHpLock self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				GS_AddCharacterHpLockHandler.ClearOwnLock((GS_AddCharacterHpLock)(self));
				return;
			}
			TraceRt.E0((ExprUtility.Add((-236821712), (753890599))));
			goto IL_0020;
		}

		private unsafe static void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 19;
				goto IL_000c;
			}
			goto IL_0288;
			IL_0288:
			num = 10;
			goto IL_000c;
			IL_000c:
			GS_AddCharacterHpLock gS_AddCharacterHpLock = default;
			int num6 = default;
			GS_AddCharacterHpLock gS_AddCharacterHpLock6 = default;
			int num8 = default;
			Entity entity = default;
			Entity entity2 = default;
			int num3 = default;
			GS_AddCharacterHpLock gS_AddCharacterHpLock4 = default;
			TeamEntity teamEntity = default;
			GS_AddCharacterHpLock gS_AddCharacterHpLock2 = default;
			Unit unit2 = default;
			Unit unit = default;
			TeamEntity teamEntity3 = default;
			int num11 = default;
			object obj4 = default;
			int num5 = default;
			object obj2 = default;
			while (true)
			{
				int num9;
				object obj3;
				int num2;
				object obj;
				GS_AddCharacterHpLock gS_AddCharacterHpLock5;
				int num7;
				GS_AddCharacterHpLock gS_AddCharacterHpLock3;
				Unit unit3;
				GS_AddCharacterHpLock gS_AddCharacterHpLock7;
				TeamEntity teamEntity2;
				switch (num)
				{
				case 12:
					((FlowOutput)(gS_AddCharacterHpLock.output)).Call((f));
					return;
				case 14:
					num9 = num6;
					obj3 = GS_AddCharacterHpLockHandler.ResolveTeam((GS_AddCharacterHpLock)(gS_AddCharacterHpLock));
					goto IL_02eb;
				case 13:
					gS_AddCharacterHpLock6.lastLockId = num8;
					goto IL_008c;
				case 1:
					entity = entity2;
					num = ((entity != null) ? 2 : 12);
					continue;
				case 11:
					num2 = num3;
					obj = null;
					goto IL_02bf;
				case 5:
				{
					gS_AddCharacterHpLock4.lastTeam = teamEntity;
					Unit unit4 = ((Node)(gS_AddCharacterHpLock)).GraphAgent<Entity>() as Unit;
					gS_AddCharacterHpLock5 = gS_AddCharacterHpLock;
					num7 = HpLockComponentSystem.AddLock((Entity)(entity), ((((ValueInput<bool>)(gS_AddCharacterHpLock.isPercent)).value ? ((byte)1) : ((byte)0))) != 0, (((ValueInput<FP>)(gS_AddCharacterHpLock.value)).value), (gS_AddCharacterHpLock), (Unit)(unit4));
					if (TraceRt.On)
					{
						num8 = num7;
						gS_AddCharacterHpLock6 = gS_AddCharacterHpLock5;
						num = 17;
						continue;
					}
					goto IL_0359;
				}
				case 0:
					gS_AddCharacterHpLock3 = gS_AddCharacterHpLock2;
					unit3 = unit2;
					TraceRt.WO((unit3), (ExprUtility.Add((779303424), (-261315129))));
					goto IL_0319;
				case 17:
					gS_AddCharacterHpLock5 = gS_AddCharacterHpLock6;
					num7 = TraceRt.WI((num8), (497377188));
					goto IL_0359;
				case 2:
					num = ((!((ValueInput<bool>)(gS_AddCharacterHpLock.add)).value) ? 4 : 3);
					continue;
				case 3:
					GS_AddCharacterHpLockHandler.ClearOwnLock((GS_AddCharacterHpLock)(gS_AddCharacterHpLock));
					gS_AddCharacterHpLock3 = gS_AddCharacterHpLock;
					unit3 = unit;
					if (TraceRt.On)
					{
						unit2 = unit3;
						gS_AddCharacterHpLock2 = gS_AddCharacterHpLock3;
						num = 0;
						continue;
					}
					goto IL_0319;
				case 16:
					gS_AddCharacterHpLock2.lastTarget = unit2;
					gS_AddCharacterHpLock7 = gS_AddCharacterHpLock;
					teamEntity2 = teamEntity3;
					if (TraceRt.On)
					{
						teamEntity = teamEntity2;
						gS_AddCharacterHpLock4 = gS_AddCharacterHpLock7;
						num = 18;
						continue;
					}
					goto IL_0339;
				case 4:
					GS_AddCharacterHpLockHandler.ClearOwnLock((GS_AddCharacterHpLock)(gS_AddCharacterHpLock));
					HpLockComponentSystem.RemoveLockBySource((Entity)(entity), (gS_AddCharacterHpLock));
					goto IL_008c;
				case 10:
				{
					gS_AddCharacterHpLock = ((Flow*)((nint)(&f)))->node as GS_AddCharacterHpLock;
					bool flag = ((ValueInput<bool>)(gS_AddCharacterHpLock.isTeam)).value;
					if (!flag)
					{
						num3 = (flag ? 1 : 0);
						num = 6;
					}
					else
					{
						num3 = (flag ? 1 : 0);
						num = 11;
					}
					continue;
				}
				case 15:
				{
					int num10 = num11;
					teamEntity3 = (TeamEntity)obj4;
					entity2 = ((num10 == 0) ? ((Entity)unit) : ((Entity)teamEntity3));
					num = 1;
					continue;
				}
				case 9:
					num9 = num6;
					obj3 = null;
					goto IL_02eb;
				case 18:
					gS_AddCharacterHpLock7 = gS_AddCharacterHpLock4;
					teamEntity2 = teamEntity;
					TraceRt.WO((teamEntity2), (346097678));
					goto IL_0339;
				case 7:
				{
					int num4 = num5;
					unit = (Unit)obj2;
					if (num4 == 0)
					{
						num6 = num4;
						num = 9;
					}
					else
					{
						num6 = num4;
						num = 14;
					}
					continue;
				}
				case 6:
					num2 = num3;
					obj = GS_AddCharacterHpLockHandler.ResolveTarget((GS_AddCharacterHpLock)(gS_AddCharacterHpLock));
					goto IL_02bf;
				case 8:
					{
						((FlowOutput)(gS_AddCharacterHpLock.output)).Call((f));
						return;
					}
					IL_0319:
					unit2 = unit3;
					gS_AddCharacterHpLock2 = gS_AddCharacterHpLock3;
					num = 16;
					continue;
					IL_0359:
					num8 = num7;
					gS_AddCharacterHpLock6 = gS_AddCharacterHpLock5;
					num = 13;
					continue;
					IL_02bf:
					obj2 = obj;
					num5 = num2;
					num = 7;
					continue;
					IL_02eb:
					obj4 = obj3;
					num11 = num9;
					num = 15;
					continue;
					IL_0339:
					teamEntity = teamEntity2;
					gS_AddCharacterHpLock4 = gS_AddCharacterHpLock7;
					num = 5;
					continue;
					IL_008c:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((461722271));
			goto IL_0288;
		}

		private static void ClearOwnLock(GS_AddCharacterHpLock self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00f5;
			IL_00f5:
			num = 10;
			goto IL_000b;
			IL_000b:
			Entity entity = default;
			Entity entity2 = default;
			int lastLockId = default;
			int num3 = default;
			GS_AddCharacterHpLock gS_AddCharacterHpLock6 = default;
			object obj = default;
			GS_AddCharacterHpLock gS_AddCharacterHpLock = default;
			GS_AddCharacterHpLock gS_AddCharacterHpLock3 = default;
			object obj3 = default;
			while (true)
			{
				object obj5;
				GS_AddCharacterHpLock gS_AddCharacterHpLock5;
				int num2;
				GS_AddCharacterHpLock gS_AddCharacterHpLock4;
				object obj4;
				GS_AddCharacterHpLock gS_AddCharacterHpLock2;
				object obj2;
				switch (num)
				{
				case 3:
					if (((Entity)(entity)).IsDisposed)
					{
						return;
					}
					num = 9;
					continue;
				case 5:
					obj5 = self.lastTarget;
					goto IL_019a;
				case 4:
					entity = entity2;
					lastLockId = self.lastLockId;
					gS_AddCharacterHpLock5 = self;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						gS_AddCharacterHpLock6 = gS_AddCharacterHpLock5;
						num = 2;
						continue;
					}
					goto IL_01b5;
				case 11:
					gS_AddCharacterHpLock6.lastLockId = num3;
					gS_AddCharacterHpLock4 = self;
					obj4 = null;
					if (TraceRt.On)
					{
						obj = obj4;
						gS_AddCharacterHpLock = gS_AddCharacterHpLock4;
						num = 6;
						continue;
					}
					goto IL_01d3;
				case 7:
					gS_AddCharacterHpLock2 = gS_AddCharacterHpLock3;
					obj2 = obj3;
					TraceRt.WO((obj2), (11720899));
					goto IL_01f1;
				case 1:
					gS_AddCharacterHpLock3.lastTeam = (TeamEntity)obj3;
					if (lastLockId <= 0 || entity == null)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					gS_AddCharacterHpLock5 = gS_AddCharacterHpLock6;
					num2 = TraceRt.WI((num3), (248132806));
					goto IL_01b5;
				case 6:
					gS_AddCharacterHpLock4 = gS_AddCharacterHpLock;
					obj4 = obj;
					TraceRt.WO((obj4), (232960928));
					goto IL_01d3;
				case 10:
					if (self.lastTeam == null)
					{
						num = 5;
						continue;
					}
					obj5 = self.lastTeam;
					goto IL_019a;
				case 0:
					gS_AddCharacterHpLock.lastTarget = (Unit)obj;
					gS_AddCharacterHpLock2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj3 = obj2;
						gS_AddCharacterHpLock3 = gS_AddCharacterHpLock2;
						num = 7;
						continue;
					}
					goto IL_01f1;
				case 9:
					{
						HpLockComponentSystem.RemoveLock((Entity)(entity), (lastLockId));
						return;
					}
					IL_01d3:
					obj = obj4;
					gS_AddCharacterHpLock = gS_AddCharacterHpLock4;
					num = 0;
					continue;
					IL_01b5:
					num3 = num2;
					gS_AddCharacterHpLock6 = gS_AddCharacterHpLock5;
					num = 11;
					continue;
					IL_01f1:
					obj3 = obj2;
					gS_AddCharacterHpLock3 = gS_AddCharacterHpLock2;
					num = 1;
					continue;
					IL_019a:
					entity2 = (Entity)obj5;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((462755675));
			goto IL_00f5;
		}

		private static Unit ResolveTarget(GS_AddCharacterHpLock self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00a7;
			IL_00a7:
			num = 1;
			goto IL_000b;
			IL_000b:
			Entity entity2 = default;
			Entity entity3 = default;
			Unit result = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				object obj;
				Entity entity;
				switch (num)
				{
				case 7:
					entity2 = entity3;
					obj = entity2 as Unit;
					if (obj == null)
					{
						result = (Unit)obj;
						num = 4;
						continue;
					}
					goto IL_00fc;
				case 1:
				{
					Entity entity4 = ((ValueInput<Entity>)(self.owner)).value;
					if (entity4 != null)
					{
						entity = entity4;
						goto IL_00c9;
					}
					num = 5;
					continue;
				}
				case 4:
				{
					TeamEntity obj2 = entity2 as TeamEntity;
					if (obj2 == null)
					{
						teamEntity = obj2;
						num = 0;
					}
					else
					{
						teamEntity = obj2;
						num = 3;
					}
					continue;
				}
				case 3:
					obj = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_00fc;
				case 0:
					return null;
				case 5:
					entity = ((Node)(self)).GraphAgent<Entity>();
					goto IL_00c9;
				case 2:
					{
						return result;
					}
					IL_00fc:
					result = (Unit)obj;
					num = 2;
					continue;
					IL_00c9:
					entity3 = entity;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((232193222));
			goto IL_00a7;
		}

		private static TeamEntity ResolveTeam(GS_AddCharacterHpLock self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0042;
			IL_0042:
			num = 4;
			goto IL_0008;
			IL_0008:
			Entity entity3 = default;
			Entity entity = default;
			while (true)
			{
				Entity entity5;
				switch (num)
				{
				case 4:
				{
					Entity entity4 = ((ValueInput<Entity>)(self.owner)).value;
					if (entity4 != null)
					{
						entity5 = entity4;
						goto IL_009d;
					}
					num = 5;
					continue;
				}
				case 5:
					entity5 = ((Node)(self)).GraphAgent<Entity>();
					goto IL_009d;
				case 3:
				{
					Entity entity2 = entity3;
					if (entity2 == null)
					{
						entity = entity2;
						num = 2;
					}
					else
					{
						entity = entity2;
						num = 0;
					}
					continue;
				}
				case 2:
					return null;
				case 0:
					{
						return ((Entity)(entity)).获取队伍();
					}
					IL_009d:
					entity3 = entity5;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((24924573), (166534738))));
			goto IL_0042;
		}
	}
}
