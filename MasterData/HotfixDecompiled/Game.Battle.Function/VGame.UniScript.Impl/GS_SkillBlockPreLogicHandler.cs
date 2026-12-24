namespace VGame.UniScript.Impl
{
	public class GS_SkillBlockPreLogicHandler : AsyncNodeHandler<GS_SkillBlockPreLogic>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SkillBlockPreLogic self;

			public FlowOutput outLight;

			public FlowOutput outMedium;

			public FlowOutput outHeavy;

			public FlowOutput outUnblockable;

			public FlowOutput outRanged;

			public FlowOutput outPush;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_00e6;
				IL_00e6:
				num = 3;
				goto IL_0008;
				IL_0008:
				HurtComponent hurtComponent = default;
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						_ = ((HurtComponent)(hurtComponent)).AttackInfo.Hit;
						return;
					case 3:
						unit = ((Node)(self)).GraphAgent<Unit>();
						if (unit == null)
						{
							return;
						}
						num = 1;
						continue;
					case 1:
					{
						hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
						int num2 = ((ValueInput<int>)(self.attackType)).value;
						GS_SkillBlockPreLogicHandler.StartBlockPoint((GS_SkillBlockPreLogic)(self), (Unit)(unit), (Unit)(((HurtComponent)(hurtComponent)).AttackInfo.Attacker), (num2));
						GS_SkillBlockPreLogicHandler.CallOutputPort((f), (num2), (FlowOutput)(outLight), (FlowOutput)(outMedium), (FlowOutput)(outHeavy), (FlowOutput)(outUnblockable), (FlowOutput)(outRanged), (FlowOutput)(outPush));
						if (self.bpListening)
						{
							num = 0;
							continue;
						}
						return;
					}
					}
					break;
				}
				TraceRt.E0((67405012));
				goto IL_00e6;
			}
		}

		public override void RegisterPorts(GS_SkillBlockPreLogic self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00f0;
			IL_00f0:
			num = 2;
			goto IL_0008;
			IL_0008:
			GS_SkillBlockPreLogic gS_SkillBlockPreLogic3 = default;
			ValueInput<bool> valueInput3 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<int> valueInput = default;
			GS_SkillBlockPreLogic gS_SkillBlockPreLogic = default;
			while (true)
			{
				GS_SkillBlockPreLogic gS_SkillBlockPreLogic4;
				ValueInput<int> valueInput4;
				GS_SkillBlockPreLogic gS_SkillBlockPreLogic2;
				ValueInput<bool> valueInput2;
				switch (num)
				{
				case 1:
					gS_SkillBlockPreLogic3.isBackHit = valueInput3;
					gS_SkillBlockPreLogic4 = obj.self;
					valueInput4 = ((FlowNode)(obj.self)).AddValueInput<int>((string)("AttackType"), (string)("AttackType"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_SkillBlockPreLogic = gS_SkillBlockPreLogic4;
						num = 4;
						continue;
					}
					goto IL_0124;
				case 4:
					gS_SkillBlockPreLogic4 = gS_SkillBlockPreLogic;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (485169111));
					goto IL_0124;
				case 2:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_SkillBlockPreLogic2 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("IsBackHit"), (string)("IsBackHit"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_SkillBlockPreLogic3 = gS_SkillBlockPreLogic2;
						num = 3;
						continue;
					}
					goto IL_0108;
				case 3:
					gS_SkillBlockPreLogic2 = gS_SkillBlockPreLogic3;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (17418924));
					goto IL_0108;
				case 0:
					{
						gS_SkillBlockPreLogic.attackType = valueInput;
						obj.outLight = ((FlowNode)(obj.self)).AddFlowOutput((string)("轻击"), (string)(""));
						obj.outMedium = ((FlowNode)(obj.self)).AddFlowOutput((string)("中击"), (string)(""));
						obj.outHeavy = ((FlowNode)(obj.self)).AddFlowOutput((string)("重击"), (string)(""));
						obj.outUnblockable = ((FlowNode)(obj.self)).AddFlowOutput((string)("无法格挡"), (string)(""));
						obj.outRanged = ((FlowNode)(obj.self)).AddFlowOutput((string)("远程"), (string)(""));
						obj.outPush = ((FlowNode)(obj.self)).AddFlowOutput((string)("推击"), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0124:
					valueInput = valueInput4;
					gS_SkillBlockPreLogic = gS_SkillBlockPreLogic4;
					num = 0;
					continue;
					IL_0108:
					valueInput3 = valueInput2;
					gS_SkillBlockPreLogic3 = gS_SkillBlockPreLogic2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((407234646));
			goto IL_00f0;
		}

		public override void OnGraphStoped(GS_SkillBlockPreLogic self)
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
				GS_SkillBlockPreLogicHandler.StopBlockPoint((GS_SkillBlockPreLogic)(self));
				return;
			}
			TraceRt.E0((369103763));
			goto IL_0020;
		}

		private static void StartBlockPoint(GS_SkillBlockPreLogic self, Unit unit, Unit attacker, int attackType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 2;
			goto IL_0008;
			IL_0008:
			GS_SkillBlockPreLogic gS_SkillBlockPreLogic7 = default;
			Unit unit4 = default;
			int num5 = default;
			GS_SkillBlockPreLogic gS_SkillBlockPreLogic6 = default;
			GS_SkillBlockPreLogic gS_SkillBlockPreLogic4 = default;
			Unit unit3 = default;
			int num2 = default;
			GS_SkillBlockPreLogic gS_SkillBlockPreLogic = default;
			while (true)
			{
				GS_SkillBlockPreLogic gS_SkillBlockPreLogic5;
				int num4;
				GS_SkillBlockPreLogic gS_SkillBlockPreLogic8;
				Unit unit5;
				GS_SkillBlockPreLogic gS_SkillBlockPreLogic3;
				Unit unit2;
				GS_SkillBlockPreLogic gS_SkillBlockPreLogic2;
				int num3;
				switch (num)
				{
				case 1:
					gS_SkillBlockPreLogic7.bpAttacker = unit4;
					gS_SkillBlockPreLogic5 = self;
					num4 = attackType;
					if (TraceRt.On)
					{
						num5 = num4;
						gS_SkillBlockPreLogic6 = gS_SkillBlockPreLogic5;
						num = 5;
						continue;
					}
					goto IL_019a;
				case 8:
					gS_SkillBlockPreLogic8 = gS_SkillBlockPreLogic7;
					unit5 = unit4;
					TraceRt.WO((unit5), (515339198));
					goto IL_017d;
				case 9:
					gS_SkillBlockPreLogic4.bpListenUnit = unit3;
					gS_SkillBlockPreLogic8 = self;
					unit5 = attacker;
					if (TraceRt.On)
					{
						unit4 = unit5;
						gS_SkillBlockPreLogic7 = gS_SkillBlockPreLogic8;
						num = 8;
						continue;
					}
					goto IL_017d;
				case 2:
					GS_SkillBlockPreLogicHandler.StopBlockPoint((GS_SkillBlockPreLogic)(self));
					gS_SkillBlockPreLogic3 = self;
					unit2 = unit;
					if (TraceRt.On)
					{
						unit3 = unit2;
						gS_SkillBlockPreLogic4 = gS_SkillBlockPreLogic3;
						num = 7;
						continue;
					}
					goto IL_0162;
				case 0:
					gS_SkillBlockPreLogic6.bpAttackType = num5;
					gS_SkillBlockPreLogic2 = self;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						gS_SkillBlockPreLogic = gS_SkillBlockPreLogic2;
						num = 4;
						continue;
					}
					goto IL_01b8;
				case 5:
					gS_SkillBlockPreLogic5 = gS_SkillBlockPreLogic6;
					num4 = TraceRt.WI((num5), (75205672));
					goto IL_019a;
				case 7:
					gS_SkillBlockPreLogic3 = gS_SkillBlockPreLogic4;
					unit2 = unit3;
					TraceRt.WO((unit2), (517788566));
					goto IL_0162;
				case 4:
					gS_SkillBlockPreLogic2 = gS_SkillBlockPreLogic;
					num3 = TraceRt.WI((num2), (16737634));
					goto IL_01b8;
				case 3:
					{
						gS_SkillBlockPreLogic.bpListening = (byte)num2 != 0;
						return;
					}
					IL_017d:
					unit4 = unit5;
					gS_SkillBlockPreLogic7 = gS_SkillBlockPreLogic8;
					num = 1;
					continue;
					IL_01b8:
					num2 = num3;
					gS_SkillBlockPreLogic = gS_SkillBlockPreLogic2;
					num = 3;
					continue;
					IL_0162:
					unit3 = unit2;
					gS_SkillBlockPreLogic4 = gS_SkillBlockPreLogic3;
					num = 9;
					continue;
					IL_019a:
					num5 = num4;
					gS_SkillBlockPreLogic6 = gS_SkillBlockPreLogic5;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((-1041508820), (-697211841))), (attackType));
			goto IL_003b;
		}

		internal static void StopBlockPoint(GS_SkillBlockPreLogic self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00fa;
			IL_00fa:
			num = 3;
			goto IL_000b;
			IL_000b:
			GS_SkillBlockPreLogic gS_SkillBlockPreLogic5 = default;
			int num2 = default;
			object obj3 = default;
			GS_SkillBlockPreLogic gS_SkillBlockPreLogic3 = default;
			GS_SkillBlockPreLogic gS_SkillBlockPreLogic = default;
			object obj = default;
			while (true)
			{
				GS_SkillBlockPreLogic gS_SkillBlockPreLogic2;
				object obj2;
				GS_SkillBlockPreLogic gS_SkillBlockPreLogic6;
				int num3;
				GS_SkillBlockPreLogic gS_SkillBlockPreLogic4;
				object obj4;
				switch (num)
				{
				case 7:
					gS_SkillBlockPreLogic5.bpListening = (byte)num2 != 0;
					gS_SkillBlockPreLogic2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj3 = obj2;
						gS_SkillBlockPreLogic3 = gS_SkillBlockPreLogic2;
						num = 8;
						continue;
					}
					goto IL_0148;
				case 2:
					gS_SkillBlockPreLogic6 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						gS_SkillBlockPreLogic5 = gS_SkillBlockPreLogic6;
						num = 0;
						continue;
					}
					goto IL_012d;
				case 6:
					gS_SkillBlockPreLogic4 = gS_SkillBlockPreLogic;
					obj4 = obj;
					TraceRt.WO((obj4), (118605527));
					goto IL_0165;
				case 3:
					if (!self.bpListening)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					gS_SkillBlockPreLogic6 = gS_SkillBlockPreLogic5;
					num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-1388755089), (-1572437548))));
					goto IL_012d;
				case 5:
					gS_SkillBlockPreLogic3.bpListenUnit = (Unit)obj3;
					gS_SkillBlockPreLogic4 = self;
					obj4 = null;
					if (TraceRt.On)
					{
						obj = obj4;
						gS_SkillBlockPreLogic = gS_SkillBlockPreLogic4;
						num = 6;
						continue;
					}
					goto IL_0165;
				case 8:
					gS_SkillBlockPreLogic2 = gS_SkillBlockPreLogic3;
					obj2 = obj3;
					TraceRt.WO((obj2), (400101686));
					goto IL_0148;
				case 4:
					{
						gS_SkillBlockPreLogic.bpAttacker = (Unit)obj;
						return;
					}
					IL_012d:
					num2 = num3;
					gS_SkillBlockPreLogic5 = gS_SkillBlockPreLogic6;
					num = 7;
					continue;
					IL_0165:
					obj = obj4;
					gS_SkillBlockPreLogic = gS_SkillBlockPreLogic4;
					num = 4;
					continue;
					IL_0148:
					obj3 = obj2;
					gS_SkillBlockPreLogic3 = gS_SkillBlockPreLogic2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((75702162));
			goto IL_00fa;
		}

		private static void CallOutputPort(Flow f, int attackType, FlowOutput outLight, FlowOutput outMedium, FlowOutput outHeavy, FlowOutput outUnblockable, FlowOutput outRanged, FlowOutput outPush)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00d5;
			IL_00d5:
			num = 7;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 6:
					((FlowOutput)(outUnblockable)).Call((f));
					return;
				case 2:
					((FlowOutput)(outLight)).Call((f));
					return;
				case 7:
					num = attackType switch
					{
						0 => 2, 
						3 => 6, 
						9 => 1, 
						1 => 4, 
						10 => 3, 
						_ => 0, 
					};
					continue;
				case 1:
					((FlowOutput)(outRanged)).Call((f));
					return;
				case 4:
					((FlowOutput)(outMedium)).Call((f));
					return;
				case 3:
					((FlowOutput)(outPush)).Call((f));
					return;
				case 0:
					((FlowOutput)(outHeavy)).Call((f));
					return;
				}
				break;
			}
			TraceRt.E1((69191915), (attackType));
			goto IL_00d5;
		}

		internal static int GetBlockPointEventId(int attackType)
		{
			return HurtSystem.GetParryEventId((attackType));
		}

		internal static void FirePointEvent(GS_SkillBlockPreLogic self, int eid)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_00ab;
			IL_00ab:
			num = 2;
			goto IL_000c;
			IL_000c:
			Entity entity = default;
			TeamEntity teamEntity = default;
			Evt_PointEvent evt_PointEvent = default;
			ref Evt_PointEvent reference3 = default;
			ref Evt_PointEvent reference = default;
			int teamId = default;
			while (true)
			{
				ref Evt_PointEvent reference2;
				int num2;
				switch (num)
				{
				case 2:
					entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = (entity as Unit),
						Team = teamEntity,
						UnitId = ((Entity)(entity)).LogicIdOrZero()
					};
					if (teamEntity == null)
					{
						reference3 = ref evt_PointEvent;
						num = 0;
					}
					else
					{
						reference3 = ref evt_PointEvent;
						num = 4;
					}
					continue;
				case 4:
					reference2 = ref reference3;
					num2 = ((TeamEntity)(teamEntity)).TeamId;
					goto IL_012b;
				case 0:
					reference2 = ref reference3;
					num2 = 0;
					goto IL_012b;
				case 5:
					{
						reference.TeamId = teamId;
						evt_PointEvent.EventID = eid;
						evt_PointEvent.IsTeam = (byte)(0) != 0;
						Evt_PointEvent evt_PointEvent2 = evt_PointEvent;
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(entity)).DomainScene()), (evt_PointEvent2));
						((EventDispatcherComponent)(((Entity)(((Entity)(entity)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireLogicAndViewEvent((evt_PointEvent2));
						return;
					}
					IL_012b:
					teamId = num2;
					reference = ref reference2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((444342508), (eid));
			goto IL_00ab;
		}

		internal static void StopGraph(GS_SkillBlockPreLogic self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0023;
			IL_0023:
			num = 1;
			goto IL_0008;
			IL_0008:
			Graph graph = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
				{
					Graph graph2 = ((Node)(self)).graph;
					if (graph2 == null)
					{
						graph = graph2;
						num = 0;
					}
					else
					{
						graph = graph2;
						num = 3;
					}
					continue;
				}
				case 3:
					((Graph)(graph)).Stop((((byte)(1))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((59484901));
			goto IL_0023;
		}

		internal static bool IsTeamDead(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_008a;
			IL_008a:
			num = 1;
			goto IL_000b;
			IL_000b:
			Entity entity2 = default;
			NumericComponent numericComponent = default;
			FP fP = default;
			FP? fP3 = default;
			while (true)
			{
				FP? fP2;
				switch (num)
				{
				case 7:
				{
					NumericComponent numericComponent2 = ((Entity)(entity2)).GetComponent<NumericComponent>();
					if (numericComponent2 == null)
					{
						numericComponent = numericComponent2;
						num = 2;
					}
					else
					{
						numericComponent = numericComponent2;
						num = 3;
					}
					continue;
				}
				case 5:
					fP = fP3 ?? FP.Zero;
					num = 0;
					continue;
				case 1:
				{
					Entity entity = ((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0);
					if (entity == null)
					{
						entity2 = entity;
						num = 4;
					}
					else
					{
						entity2 = entity;
						num = 7;
					}
					continue;
				}
				case 4:
					fP2 = null;
					goto IL_013e;
				case 3:
					fP2 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(1));
					goto IL_013e;
				case 2:
					fP2 = null;
					goto IL_013e;
				case 0:
					{
						return (fP) == (FP.Zero);
					}
					IL_013e:
					fP3 = fP2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((258215952));
			goto IL_008a;
		}
	}
}
