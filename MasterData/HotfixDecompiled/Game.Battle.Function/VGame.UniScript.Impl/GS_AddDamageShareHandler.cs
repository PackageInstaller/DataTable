namespace VGame.UniScript.Impl
{
	public class GS_AddDamageShareHandler : AFlowNodeHandler<GS_AddDamageShare>
	{
		public override void RegisterPorts(GS_AddDamageShare self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_02c3;
			IL_02c3:
			num = 5;
			goto IL_000b;
			IL_000b:
			GS_AddDamageShare gS_AddDamageShare8 = default;
			ValueInput<FP> valueInput6 = default;
			FlowOutput flowOutput = default;
			GS_AddDamageShare gS_AddDamageShare = default;
			ValueInput<Entity> valueInput2 = default;
			GS_AddDamageShare gS_AddDamageShare3 = default;
			ValueInput<FP> valueInput8 = default;
			GS_AddDamageShare gS_AddDamageShare10 = default;
			GS_AddDamageShare gS_AddDamageShare12 = default;
			ValueInput<FP> valueInput10 = default;
			ValueInput<FP> valueInput3 = default;
			GS_AddDamageShare gS_AddDamageShare5 = default;
			GS_AddDamageShare gS_AddDamageShare7 = default;
			ValueInput<EDamageShareMode> valueInput5 = default;
			GS_AddDamageShare gS_AddDamageShare15 = default;
			ValueInput<int> valueInput13 = default;
			while (true)
			{
				GS_AddDamageShare gS_AddDamageShare4;
				FlowOutput flowOutput2;
				GS_AddDamageShare gS_AddDamageShare2;
				ValueInput<Entity> valueInput;
				GS_AddDamageShare gS_AddDamageShare13;
				ValueInput<FP> valueInput11;
				GS_AddDamageShare gS_AddDamageShare9;
				ValueInput<FP> valueInput7;
				GS_AddDamageShare gS_AddDamageShare16;
				ValueInput<FP> valueInput14;
				GS_AddDamageShare gS_AddDamageShare11;
				ValueInput<FP> valueInput9;
				GS_AddDamageShare gS_AddDamageShare6;
				ValueInput<EDamageShareMode> valueInput4;
				GS_AddDamageShare gS_AddDamageShare14;
				ValueInput<int> valueInput12;
				switch (num)
				{
				case 7:
					gS_AddDamageShare8.selfMulti = valueInput6;
					gS_AddDamageShare4 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_AddDamageShare = gS_AddDamageShare4;
						num = 6;
						continue;
					}
					goto IL_03f6;
				case 5:
					gS_AddDamageShare2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<Entity>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_AddDamageShare3 = gS_AddDamageShare2;
						num = 14;
						continue;
					}
					goto IL_0328;
				case 13:
					gS_AddDamageShare3.owner = valueInput2;
					gS_AddDamageShare13 = self;
					valueInput11 = ((FlowNode)(self)).AddValueInput<FP>((string)("自身：权重"), (string)("自身权重"));
					if (TraceRt.On)
					{
						valueInput8 = valueInput11;
						gS_AddDamageShare10 = gS_AddDamageShare13;
						num = 8;
						continue;
					}
					goto IL_0343;
				case 11:
					gS_AddDamageShare12.slot2Weight = valueInput10;
					gS_AddDamageShare9 = self;
					valueInput7 = ((FlowNode)(self)).AddValueInput<FP>((string)("3号位：权重"), (string)("3号位权重"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput7;
						gS_AddDamageShare5 = gS_AddDamageShare9;
						num = 12;
						continue;
					}
					goto IL_037e;
				case 17:
					gS_AddDamageShare16 = gS_AddDamageShare8;
					valueInput14 = valueInput6;
					TraceRt.WO((valueInput14), (121240712));
					goto IL_03d8;
				case 15:
					gS_AddDamageShare11 = gS_AddDamageShare12;
					valueInput9 = valueInput10;
					TraceRt.WO((valueInput9), (485225018));
					goto IL_0360;
				case 16:
					gS_AddDamageShare6 = gS_AddDamageShare7;
					valueInput4 = valueInput5;
					TraceRt.WO((valueInput4), (316396803));
					goto IL_039c;
				case 0:
					gS_AddDamageShare15.priority = valueInput13;
					gS_AddDamageShare16 = self;
					valueInput14 = ((ValueInput<FP>)(((FlowNode)(self)).AddValueInput<FP>((string)("1号位伤害倍率"), (string)("一号位伤害倍率")))).SetDefaultAndSerializedValue((FP.One));
					if (TraceRt.On)
					{
						valueInput6 = valueInput14;
						gS_AddDamageShare8 = gS_AddDamageShare16;
						num = 17;
						continue;
					}
					goto IL_03d8;
				case 3:
					gS_AddDamageShare7.mode = valueInput5;
					gS_AddDamageShare14 = self;
					valueInput12 = ((ValueInput<int>)(((FlowNode)(self)).AddValueInput<int>((string)("优先级"), (string)("优先级")))).SetDefaultAndSerializedValue((1));
					if (TraceRt.On)
					{
						valueInput13 = valueInput12;
						gS_AddDamageShare15 = gS_AddDamageShare14;
						num = 4;
						continue;
					}
					goto IL_03ba;
				case 8:
					gS_AddDamageShare13 = gS_AddDamageShare10;
					valueInput11 = valueInput8;
					TraceRt.WO((valueInput11), (ExprUtility.Xor((-1751054704), (-2017498329))));
					goto IL_0343;
				case 4:
					gS_AddDamageShare14 = gS_AddDamageShare15;
					valueInput12 = valueInput13;
					TraceRt.WO((valueInput12), (68219601));
					goto IL_03ba;
				case 2:
					gS_AddDamageShare10.selfWeight = valueInput8;
					gS_AddDamageShare11 = self;
					valueInput9 = ((FlowNode)(self)).AddValueInput<FP>((string)("2号位：权重"), (string)("2号位权重"));
					if (TraceRt.On)
					{
						valueInput10 = valueInput9;
						gS_AddDamageShare12 = gS_AddDamageShare11;
						num = 15;
						continue;
					}
					goto IL_0360;
				case 12:
					gS_AddDamageShare9 = gS_AddDamageShare5;
					valueInput7 = valueInput3;
					TraceRt.WO((valueInput7), (371227942));
					goto IL_037e;
				case 10:
					gS_AddDamageShare5.slot3Weight = valueInput3;
					gS_AddDamageShare6 = self;
					valueInput4 = ((ValueInput<EDamageShareMode>)(((FlowNode)(self)).AddValueInput<EDamageShareMode>((string)("受击or攻击"), (string)("模式")))).SetDefaultAndSerializedValue((EDamageShareMode)(0));
					if (TraceRt.On)
					{
						valueInput5 = valueInput4;
						gS_AddDamageShare7 = gS_AddDamageShare6;
						num = 16;
						continue;
					}
					goto IL_039c;
				case 6:
					gS_AddDamageShare4 = gS_AddDamageShare;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Multiply((1599671279), (-675052460))));
					goto IL_03f6;
				case 14:
					gS_AddDamageShare2 = gS_AddDamageShare3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (253791749));
					goto IL_0328;
				case 9:
					{
						gS_AddDamageShare.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0343:
					valueInput8 = valueInput11;
					gS_AddDamageShare10 = gS_AddDamageShare13;
					num = 2;
					continue;
					IL_03ba:
					valueInput13 = valueInput12;
					gS_AddDamageShare15 = gS_AddDamageShare14;
					num = 0;
					continue;
					IL_03f6:
					flowOutput = flowOutput2;
					gS_AddDamageShare = gS_AddDamageShare4;
					num = 9;
					continue;
					IL_039c:
					valueInput5 = valueInput4;
					gS_AddDamageShare7 = gS_AddDamageShare6;
					num = 3;
					continue;
					IL_0360:
					valueInput10 = valueInput9;
					gS_AddDamageShare12 = gS_AddDamageShare11;
					num = 11;
					continue;
					IL_03d8:
					valueInput6 = valueInput14;
					gS_AddDamageShare8 = gS_AddDamageShare16;
					num = 7;
					continue;
					IL_0328:
					valueInput2 = valueInput;
					gS_AddDamageShare3 = gS_AddDamageShare2;
					num = 13;
					continue;
					IL_037e:
					valueInput3 = valueInput7;
					gS_AddDamageShare5 = gS_AddDamageShare9;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((191610862));
			goto IL_02c3;
		}

		public override void OnGraphStoped(GS_AddDamageShare self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				GS_AddDamageShareHandler.ClearOwnShare((GS_AddDamageShare)(self));
				return;
			}
			TraceRt.E0((71803143));
			goto IL_0018;
		}

		private unsafe static void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0104;
			IL_0104:
			num = 7;
			goto IL_000b;
			IL_000b:
			GS_AddDamageShare gS_AddDamageShare = default;
			Unit unit3 = default;
			Unit unit2 = default;
			GS_AddDamageShare gS_AddDamageShare3 = default;
			GS_AddDamageShare gS_AddDamageShare5 = default;
			int num3 = default;
			while (true)
			{
				GS_AddDamageShare gS_AddDamageShare2;
				Unit unit;
				GS_AddDamageShare gS_AddDamageShare4;
				int num2;
				switch (num)
				{
				case 11:
					GS_AddDamageShareHandler.ClearOwnShare((GS_AddDamageShare)(gS_AddDamageShare));
					gS_AddDamageShare2 = gS_AddDamageShare;
					unit = unit3;
					if (TraceRt.On)
					{
						unit2 = unit;
						gS_AddDamageShare3 = gS_AddDamageShare2;
						num = 5;
						continue;
					}
					goto IL_0218;
				case 1:
					if (!GS_AddDamageShareHandler.ClearOwnShare((GS_AddDamageShare)(gS_AddDamageShare)))
					{
						num = 10;
						continue;
					}
					goto IL_01d9;
				case 5:
					gS_AddDamageShare2 = gS_AddDamageShare3;
					unit = unit2;
					TraceRt.WO((unit), (196969945));
					goto IL_0218;
				case 7:
					gS_AddDamageShare = ((Flow*)((nint)(&f)))->node as GS_AddDamageShare;
					unit3 = GS_AddDamageShareHandler.ResolveTarget((GS_AddDamageShare)(gS_AddDamageShare));
					num = ((unit3 == null) ? 8 : 6);
					continue;
				case 10:
					DamageShareComponentSystem.RemoveAllShare((Unit)(unit3));
					goto IL_01d9;
				case 4:
					gS_AddDamageShare5.lastShareId = num3;
					goto IL_01d9;
				case 2:
					gS_AddDamageShare4 = gS_AddDamageShare5;
					num2 = TraceRt.WI((num3), (107764775));
					goto IL_0235;
				case 8:
					((FlowOutput)(gS_AddDamageShare.output)).Call((f));
					return;
				case 9:
					gS_AddDamageShare3.lastTarget = unit2;
					gS_AddDamageShare4 = gS_AddDamageShare;
					num2 = DamageShareComponentSystem.AddShare((Unit)(unit3), (EDamageShareMode)((int)((ValueInput<EDamageShareMode>)(gS_AddDamageShare.mode)).value), (((ValueInput<int>)(gS_AddDamageShare.priority)).value), (((ValueInput<FP>)(gS_AddDamageShare.selfWeight)).value), (((ValueInput<FP>)(gS_AddDamageShare.slot2Weight)).value), (((ValueInput<FP>)(gS_AddDamageShare.slot3Weight)).value), (gS_AddDamageShare), (((ValueInput<FP>)(gS_AddDamageShare.selfMulti)).value));
					if (TraceRt.On)
					{
						num3 = num2;
						gS_AddDamageShare5 = gS_AddDamageShare4;
						num = 2;
						continue;
					}
					goto IL_0235;
				case 6:
					num = ((!gS_AddDamageShare.add) ? 1 : 11);
					continue;
				case 0:
					{
						((FlowOutput)(gS_AddDamageShare.output)).Call((f));
						return;
					}
					IL_0218:
					unit2 = unit;
					gS_AddDamageShare3 = gS_AddDamageShare2;
					num = 9;
					continue;
					IL_0235:
					num3 = num2;
					gS_AddDamageShare5 = gS_AddDamageShare4;
					num = 4;
					continue;
					IL_01d9:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((404818123));
			goto IL_0104;
		}

		private static bool ClearOwnShare(GS_AddDamageShare self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_0008;
			}
			goto IL_00fe;
			IL_00fe:
			num = 11;
			goto IL_0008;
			IL_0008:
			int num4 = default;
			GS_AddDamageShare gS_AddDamageShare6 = default;
			GS_AddDamageShare gS_AddDamageShare4 = default;
			int num2 = default;
			GS_AddDamageShare gS_AddDamageShare = default;
			object obj = default;
			GS_AddDamageShare gS_AddDamageShare3 = default;
			object obj3 = default;
			while (true)
			{
				GS_AddDamageShare gS_AddDamageShare5;
				int num3;
				GS_AddDamageShare gS_AddDamageShare8;
				int num5;
				GS_AddDamageShare gS_AddDamageShare7;
				object obj4;
				GS_AddDamageShare gS_AddDamageShare2;
				object obj2;
				switch (num)
				{
				case 5:
					DamageShareComponentSystem.RemoveShare((Unit)(self.lastTarget), (self.lastShareId));
					gS_AddDamageShare5 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						gS_AddDamageShare6 = gS_AddDamageShare5;
						num = 2;
						continue;
					}
					goto IL_0230;
				case 0:
					gS_AddDamageShare8 = gS_AddDamageShare4;
					num5 = TraceRt.WI((num2), (502905421));
					goto IL_01f8;
				case 2:
					gS_AddDamageShare5 = gS_AddDamageShare6;
					num3 = TraceRt.WI((num4), (521072272));
					goto IL_0230;
				case 1:
					if (self.lastTarget != null)
					{
						num = 13;
						continue;
					}
					goto IL_00dd;
				case 11:
					if (self.lastShareId > 0)
					{
						num = 1;
						continue;
					}
					goto IL_00dd;
				case 7:
					gS_AddDamageShare8 = self;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num5;
						gS_AddDamageShare4 = gS_AddDamageShare8;
						num = 0;
						continue;
					}
					goto IL_01f8;
				case 6:
					gS_AddDamageShare7 = gS_AddDamageShare;
					obj4 = obj;
					TraceRt.WO((obj4), (ExprUtility.Add((1553218265), (-1100711347))));
					goto IL_024e;
				case 9:
					gS_AddDamageShare3.lastTarget = (Unit)obj3;
					return (byte)(0) != 0;
				case 3:
					gS_AddDamageShare6.lastShareId = num4;
					gS_AddDamageShare7 = self;
					obj4 = null;
					if (TraceRt.On)
					{
						obj = obj4;
						gS_AddDamageShare = gS_AddDamageShare7;
						num = 6;
						continue;
					}
					goto IL_024e;
				case 4:
					gS_AddDamageShare4.lastShareId = num2;
					gS_AddDamageShare2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj3 = obj2;
						gS_AddDamageShare3 = gS_AddDamageShare2;
						num = 10;
						continue;
					}
					goto IL_0213;
				case 10:
					gS_AddDamageShare2 = gS_AddDamageShare3;
					obj2 = obj3;
					TraceRt.WO((obj2), (250706284));
					goto IL_0213;
				case 13:
					if (!((Entity)(self.lastTarget)).IsDisposed)
					{
						num = 5;
						continue;
					}
					goto IL_00dd;
				case 8:
					{
						gS_AddDamageShare.lastTarget = (Unit)obj;
						return (byte)(1) != 0;
					}
					IL_00dd:
					num = 7;
					continue;
					IL_0213:
					obj3 = obj2;
					gS_AddDamageShare3 = gS_AddDamageShare2;
					num = 9;
					continue;
					IL_024e:
					obj = obj4;
					gS_AddDamageShare = gS_AddDamageShare7;
					num = 8;
					continue;
					IL_01f8:
					num2 = num5;
					gS_AddDamageShare4 = gS_AddDamageShare8;
					num = 4;
					continue;
					IL_0230:
					num4 = num3;
					gS_AddDamageShare6 = gS_AddDamageShare5;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((42611885));
			goto IL_00fe;
		}

		private static Unit ResolveTarget(GS_AddDamageShare self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00b2;
			IL_00b2:
			num = 7;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			Entity entity4 = default;
			Unit result = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				Entity entity3;
				object obj2;
				switch (num)
				{
				case 7:
				{
					Entity entity2 = ((ValueInput<Entity>)(self.owner)).value;
					if (entity2 == null)
					{
						num = 3;
						continue;
					}
					entity3 = entity2;
					goto IL_00bd;
				}
				case 0:
					return null;
				case 6:
					entity = entity4;
					obj2 = entity as Unit;
					if (obj2 == null)
					{
						result = (Unit)obj2;
						num = 5;
						continue;
					}
					goto IL_00f0;
				case 2:
					obj2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_00f0;
				case 3:
					entity3 = ((Node)(self)).GraphAgent<Entity>();
					goto IL_00bd;
				case 5:
				{
					TeamEntity obj = entity as TeamEntity;
					if (obj == null)
					{
						teamEntity = obj;
						num = 0;
					}
					else
					{
						teamEntity = obj;
						num = 2;
					}
					continue;
				}
				case 1:
					{
						return result;
					}
					IL_00bd:
					entity4 = entity3;
					num = 6;
					continue;
					IL_00f0:
					result = (Unit)obj2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((125143478));
			goto IL_00b2;
		}
	}
}
