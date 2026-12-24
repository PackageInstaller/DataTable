namespace VGame.UniScript.Impl
{
	public class GS_SetChangeDefHandler : AFlowNodeHandler<GS_SetChangeDef>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static FlowHandler <>9__0_0;

			internal unsafe void <RegisterPorts>b__0_0(Flow flow)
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
					GS_SetChangeDefHandler.Reset((GS_SetChangeDef)((GS_SetChangeDef)((Flow*)((nint)(&flow)))->node));
					return;
				}
				TraceRt.E0((168581490));
				goto IL_0018;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public GS_SetChangeDef self;

			internal void <Exec>b__0(Evt_PointEvent evt)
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
					GS_SetChangeDefHandler.OnBattlePoint((GS_SetChangeDef)(self), (evt));
					return;
				}
				TraceRt.E0((ExprUtility.Xor((104377017), (469858495))));
				goto IL_0038;
			}

			internal void <Exec>b__1(Evt_ChangeDefOverrideCleared _)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0049;
				IL_0049:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					GS_SetChangeDefHandler.Reset((GS_SetChangeDef)(self));
					return;
				}
				TraceRt.E0((ExprUtility.Xor((559766405), (923298455))));
				goto IL_0049;
			}
		}

		public unsafe override void RegisterPorts(GS_SetChangeDef self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00dc;
			IL_00dc:
			num = 3;
			goto IL_0008;
			IL_0008:
			GS_SetChangeDef gS_SetChangeDef3 = default;
			FlowOutput flowOutput = default;
			FlowHandler flowHandler = default;
			object obj = default;
			GS_SetChangeDef gS_SetChangeDef = default;
			while (true)
			{
				GS_SetChangeDef gS_SetChangeDef4;
				FlowOutput flowOutput2;
				GS_SetChangeDef gS_SetChangeDef2;
				object obj2;
				FlowHandler flowHandler2;
				switch (num)
				{
				case 2:
					gS_SetChangeDef4 = gS_SetChangeDef3;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Xor((-688884880), (-630694425))));
					goto IL_0105;
				case 3:
					gS_SetChangeDef4 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("设置完成"), (string)("Out"));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SetChangeDef3 = gS_SetChangeDef4;
						num = 2;
						continue;
					}
					goto IL_0105;
				case 5:
					gS_SetChangeDef3.output = flowOutput;
					((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
					gS_SetChangeDef2 = self;
					obj2 = "Reset";
					flowHandler2 = <>c.<>9__0_0;
					if (flowHandler2 == null)
					{
						flowHandler = flowHandler2;
						obj = obj2;
						gS_SetChangeDef = gS_SetChangeDef2;
						num = 4;
						continue;
					}
					goto IL_0122;
				case 4:
					gS_SetChangeDef2 = gS_SetChangeDef;
					obj2 = obj;
					flowHandler2 = (<>c.<>9__0_0 = (Flow flow) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 1;
							goto IL_0008;
						}
						goto IL_0018;
						IL_0018:
						num2 = 0;
						goto IL_0008;
						IL_0008:
						switch (num2)
						{
						case 0:
							GS_SetChangeDefHandler.Reset((GS_SetChangeDef)((GS_SetChangeDef)((Flow*)((nint)(&flow)))->node));
							return;
						}
						TraceRt.E0((168581490));
						goto IL_0018;
					});
					goto IL_0122;
				case 0:
					{
						((FlowNode)(gS_SetChangeDef)).AddFlowInput((string)(obj), (FlowHandler)(flowHandler), (string)(""));
						return;
					}
					IL_0122:
					flowHandler = flowHandler2;
					obj = obj2;
					gS_SetChangeDef = gS_SetChangeDef2;
					num = 0;
					continue;
					IL_0105:
					flowOutput = flowOutput2;
					gS_SetChangeDef3 = gS_SetChangeDef4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((445782710));
			goto IL_00dc;
		}

		public override void OnGraphStoped(GS_SetChangeDef self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				GS_SetChangeDefHandler.Reset((GS_SetChangeDef)(self));
				return;
			}
			TraceRt.E0((368820547));
			goto IL_0040;
		}

		private unsafe static void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 33;
				goto IL_000c;
			}
			goto IL_00f9;
			IL_00f9:
			num = 24;
			goto IL_000c;
			IL_000c:
			SimpleBuff simpleBuff = default;
			object obj7 = default;
			GS_SetChangeDef gS_SetChangeDef7 = default;
			EntityRef<Unit> entityRef2 = default;
			int num5 = default;
			<>c__DisplayClass2_0 obj = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj6 = default;
			GS_SetChangeDef gS_SetChangeDef5 = default;
			Action<Evt_PointEvent> action4 = default;
			GS_SetChangeDef gS_SetChangeDef = default;
			GS_SetChangeDef gS_SetChangeDef9 = default;
			int num8 = default;
			Unit unit = default;
			object obj3 = default;
			int num3 = default;
			GS_SetChangeDef gS_SetChangeDef11 = default;
			ModifierHandle modifierHandle2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			object obj8 = default;
			int num9 = default;
			int num10 = default;
			GS_SetChangeDef gS_SetChangeDef3 = default;
			Action<Evt_ChangeDefOverrideCleared> action2 = default;
			ModifierHandle modifierHandle3 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			CChangeDef cChangeDef3 = default;
			CChangeDef cChangeDef2 = default;
			while (true)
			{
				object obj5;
				GS_SetChangeDef gS_SetChangeDef6;
				EntityRef<Unit> entityRef;
				GS_SetChangeDef gS_SetChangeDef8;
				int num7;
				GS_SetChangeDef gS_SetChangeDef4;
				Action<Evt_PointEvent> action3;
				object obj2;
				int num2;
				int num4;
				object obj4;
				GS_SetChangeDef gS_SetChangeDef2;
				Action<Evt_ChangeDefOverrideCleared> action;
				GS_SetChangeDef gS_SetChangeDef10;
				ModifierHandle modifierHandle;
				CChangeDef cChangeDef;
				switch (num)
				{
				case 27:
					simpleBuff = (SimpleBuff)obj7;
					if (simpleBuff != null)
					{
						num = 38;
						continue;
					}
					obj5 = null;
					goto IL_0698;
				case 30:
					gS_SetChangeDef6 = gS_SetChangeDef7;
					entityRef = entityRef2;
					TraceRt.WS((ExprUtility.Add((969803161), (-915353011))));
					goto IL_0704;
				case 13:
					num5 = 0;
					if (obj.self.changeId != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0177;
				case 7:
					eventDispatcherComponent = (EventDispatcherComponent)obj6;
					num = ((eventDispatcherComponent == null) ? 17 : 13);
					continue;
				case 16:
					gS_SetChangeDef5.battlePointListener = action4;
					goto IL_0525;
				case 39:
					gS_SetChangeDef = obj.self;
					if (gS_SetChangeDef.battlePointListener == null)
					{
						num = 26;
						continue;
					}
					goto IL_0525;
				case 9:
					gS_SetChangeDef8 = gS_SetChangeDef9;
					num7 = TraceRt.WI((num8), (38717445));
					goto IL_0744;
				case 3:
					((Unit)(unit)).SetChangeDefOverride((num5));
					goto IL_02cb;
				case 35:
					gS_SetChangeDef4 = gS_SetChangeDef5;
					action3 = action4;
					TraceRt.WO((action3), (129453879));
					goto IL_0764;
				case 29:
					gS_SetChangeDef = obj.self;
					if (gS_SetChangeDef.overrideClearedListener == null)
					{
						num = 15;
						continue;
					}
					goto IL_04ff;
				case 23:
					obj2 = obj3;
					num2 = num3;
					num4 = simpleBuff.buffConfigId;
					goto IL_06c6;
				case 22:
					Log.Error((string)(ZString.Format((string)("指定援护：援护ID {0} 在角色 {1} 上没有可用配置，本次只加概率不替换表现。图ID={2}，BuffID={3}，目标={4}"), (obj.self.changeId), (((Unit)(unit)).ConfigId), (((Graph)(((Node)(obj.self)).graph)).graphId), (simpleBuff.buffConfigId), (ETokenTransferRole)((int)obj.self.target))));
					goto IL_0177;
				case 32:
					gS_SetChangeDef11.modifier = modifierHandle2;
					gS_SetChangeDef8 = obj.self;
					num7 = 1;
					if (TraceRt.On)
					{
						num8 = num7;
						gS_SetChangeDef9 = gS_SetChangeDef8;
						num = 9;
						continue;
					}
					goto IL_0744;
				case 10:
				{
					VGame.Battle.Model.BuffGraph obj9 = ((Node)(obj.self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj9 == null)
					{
						buffGraph = obj9;
						num = 11;
					}
					else
					{
						buffGraph = obj9;
						num = 0;
					}
					continue;
				}
				case 8:
					Log.Error((string)(ZString.Format((string)(obj8), (num9), (num10))));
					return;
				case 0:
					obj4 = buffGraph.buff;
					goto IL_066e;
				case 12:
					gS_SetChangeDef2 = gS_SetChangeDef3;
					action = action2;
					TraceRt.WO((action), (470174224));
					goto IL_0784;
				case 21:
					gS_SetChangeDef7.armedTarget = entityRef2;
					gS_SetChangeDef10 = obj.self;
					modifierHandle = modifierHandle3;
					if (TraceRt.On)
					{
						modifierHandle2 = modifierHandle;
						gS_SetChangeDef11 = gS_SetChangeDef10;
						num = 34;
						continue;
					}
					goto IL_0724;
				case 36:
					gS_SetChangeDef3.overrideClearedListener = action2;
					goto IL_04ff;
				case 37:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 10;
						continue;
					}
					return;
				case 19:
					obj5 = ((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>();
					goto IL_0698;
				case 18:
					num5 = ((CChangeSkill)(cChangeDef3)).Id;
					goto IL_0177;
				case 6:
					gS_SetChangeDef9.armed = (byte)num8 != 0;
					if (num5 != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02cb;
				case 31:
					if (((CChangeDef)(cChangeDef3)).Type == EChangeDefType.ChangeDef)
					{
						num = 18;
						continue;
					}
					goto IL_0308;
				case 14:
					GS_SetChangeDefHandler.Reset((GS_SetChangeDef)(obj.self));
					((Unit)(unit)).ClearChangeDefOverride();
					modifierHandle3 = ((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).ModifyPart((ENumericId)(18), (ENumericPart)(ExprUtility.Add((2018297415), (-2018297411))), (FP.One), (((Node)(obj.self)).graph));
					if (!((ModifierHandle*)((nint)(&modifierHandle3)))->IsValid)
					{
						return;
					}
					num = 5;
					continue;
				case 26:
					gS_SetChangeDef4 = gS_SetChangeDef;
					action3 = obj.<Exec>b__0;
					if (TraceRt.On)
					{
						action4 = action3;
						gS_SetChangeDef5 = gS_SetChangeDef4;
						num = 35;
						continue;
					}
					goto IL_0764;
				case 34:
					gS_SetChangeDef10 = gS_SetChangeDef11;
					modifierHandle = modifierHandle2;
					TraceRt.WS((452353972));
					goto IL_0724;
				case 4:
					obj5 = null;
					goto IL_0698;
				case 17:
				{
					int num6 = ((Graph)(((Node)(obj.self)).graph)).graphId;
					if (simpleBuff == null)
					{
						num3 = num6;
						obj3 = "指定援护：必须在具有被动技能事件分发器的Buff图中使用。图ID={0}，BuffID={1}";
						num = 1;
					}
					else
					{
						num3 = num6;
						obj3 = "指定援护：必须在具有被动技能事件分发器的Buff图中使用。图ID={0}，BuffID={1}";
						num = 23;
					}
					continue;
				}
				case 5:
					gS_SetChangeDef6 = obj.self;
					entityRef = (EntityRef<Unit>)(Unit)(unit);
					if (TraceRt.On)
					{
						entityRef2 = entityRef;
						gS_SetChangeDef7 = gS_SetChangeDef6;
						num = 30;
						continue;
					}
					goto IL_0704;
				case 11:
					obj4 = null;
					goto IL_066e;
				case 38:
				{
					PassiveSkillInstance ownerSkill = simpleBuff.ownerSkill;
					if (ownerSkill == null)
					{
						passiveSkillInstance = ownerSkill;
						num = 4;
					}
					else
					{
						passiveSkillInstance = ownerSkill;
						num = 19;
					}
					continue;
				}
				case 2:
					cChangeDef3 = cChangeDef2;
					if (cChangeDef3 != null)
					{
						num = 31;
						continue;
					}
					goto IL_0308;
				case 24:
					obj = new <>c__DisplayClass2_0();
					obj.self = (GS_SetChangeDef)((Flow*)((nint)(&flow)))->node;
					unit = GS_SetChangeDefHandler.ResolveTarget((GS_SetChangeDef)(obj.self));
					if (unit != null)
					{
						num = 37;
						continue;
					}
					return;
				case 15:
					gS_SetChangeDef2 = gS_SetChangeDef;
					action = obj.<Exec>b__1;
					if (TraceRt.On)
					{
						action2 = action;
						gS_SetChangeDef3 = gS_SetChangeDef2;
						num = 12;
						continue;
					}
					goto IL_0784;
				case 20:
					cChangeDef = ((TbChangeDef)(((Tables)(CfgManager.tables)).TbChangeDef)).Get((((Unit)(unit)).ConfigId), (obj.self.changeId));
					if (cChangeDef == null)
					{
						cChangeDef2 = cChangeDef;
						num = 28;
						continue;
					}
					goto IL_06e6;
				case 28:
					cChangeDef = ((TbChangeDef)(((Tables)(CfgManager.tables)).TbChangeDef)).Get((0), (obj.self.changeId));
					goto IL_06e6;
				case 1:
					obj2 = obj3;
					num2 = num3;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06c6;
				case 25:
					{
						((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_ChangeDefOverrideCleared>)(obj.self.overrideClearedListener), (((byte)(0))) != 0);
						((EventDispatcherComponent)(eventDispatcherComponent)).RegisterLogicEvent((Action<Evt_PointEvent>)(obj.self.battlePointListener), (((byte)(0))) != 0);
						((FlowOutput)(obj.self.output)).Call((flow));
						return;
					}
					IL_06e6:
					cChangeDef2 = cChangeDef;
					num = 2;
					continue;
					IL_0177:
					num = 14;
					continue;
					IL_04ff:
					num = 25;
					continue;
					IL_0764:
					action4 = action3;
					gS_SetChangeDef5 = gS_SetChangeDef4;
					num = 16;
					continue;
					IL_02cb:
					num = 39;
					continue;
					IL_0744:
					num8 = num7;
					gS_SetChangeDef9 = gS_SetChangeDef8;
					num = 6;
					continue;
					IL_0308:
					num = 22;
					continue;
					IL_0525:
					num = 29;
					continue;
					IL_0704:
					entityRef2 = entityRef;
					gS_SetChangeDef7 = gS_SetChangeDef6;
					num = 21;
					continue;
					IL_0724:
					modifierHandle2 = modifierHandle;
					gS_SetChangeDef11 = gS_SetChangeDef10;
					num = 32;
					continue;
					IL_0784:
					action2 = action;
					gS_SetChangeDef3 = gS_SetChangeDef2;
					num = 36;
					continue;
					IL_066e:
					obj7 = obj4;
					num = 27;
					continue;
					IL_0698:
					obj6 = obj5;
					num = 7;
					continue;
					IL_06c6:
					num10 = num4;
					num9 = num2;
					obj8 = obj2;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((149338201));
			goto IL_00f9;
		}

		private static Unit ResolveTarget(GS_SetChangeDef self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_0049;
			IL_0049:
			num = 9;
			goto IL_000c;
			IL_000c:
			Entity entity = default;
			int num3 = default;
			TeamEntity teamEntity = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity != null)
					{
						num = 7;
						continue;
					}
					goto IL_01a5;
				case 7:
					if (((Entity)(entity)).IsDisposed)
					{
						goto IL_01a5;
					}
					num = 2;
					continue;
				case 3:
					num3 = 2;
					goto IL_0218;
				case 10:
				{
					ETokenTransferRole target = self.target;
					switch (target - (1))
					{
					case ETokenTransferRole.SelfSlot2:
					case ETokenTransferRole.EnemySlot2:
						num = 3;
						continue;
					case ETokenTransferRole.Self:
					case ETokenTransferRole.SelfSlot3:
						num = 1;
						continue;
					case ETokenTransferRole.SelfSlot1:
					case ETokenTransferRole.EnemySlot1:
						num = 5;
						continue;
					}
					num3 = -1;
					goto IL_0218;
				}
				case 8:
					return ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0) as Unit;
				case 0:
					return null;
				case 4:
				{
					bool flag = (((int)self.target < ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 0) == 0;
					TeamEntity obj = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0) as TeamEntity;
					if (obj == null)
					{
						teamEntity = obj;
						num = 0;
					}
					else
					{
						teamEntity = obj;
						num = 11;
					}
					continue;
				}
				case 12:
					num2 = num3;
					if (num2 < 0)
					{
						return null;
					}
					num = 4;
					continue;
				case 2:
					num = ((self.target == ETokenTransferRole.Self) ? 8 : 10);
					continue;
				case 5:
					num3 = 1;
					goto IL_0218;
				case 1:
					num3 = 0;
					goto IL_0218;
				case 11:
					{
						return ((TeamEntity)(teamEntity)).GetMemberByIdx((num2));
					}
					IL_0218:
					num = 12;
					continue;
					IL_01a5:
					return null;
				}
				break;
			}
			TraceRt.E0((206785074));
			goto IL_0049;
		}

		private static void OnBattlePoint(GS_SetChangeDef self, Evt_PointEvent evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00a1;
			IL_00a1:
			num = 3;
			goto IL_000b;
			IL_000b:
			CBattlePoint cBattlePoint = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					GS_SetChangeDefHandler.Reset((GS_SetChangeDef)(self));
					return;
				case 0:
					cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((evt.EventID));
					if (cBattlePoint != null)
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					unit = (Unit)(self.armedTarget);
					num = ((unit != null) ? 1 : 7);
					continue;
				case 6:
					if (!((CBattlePoint)(cBattlePoint)).Tags.Contains((EBPTag)ExprUtility.Xor((-239410172), (-239410129))))
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					if (evt.Unit == unit)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					if (!self.armed)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					GS_SetChangeDefHandler.Reset((GS_SetChangeDef)(self));
					return;
				}
				break;
			}
			TraceRt.E0((404556770));
			goto IL_00a1;
		}

		private unsafe static void Reset(GS_SetChangeDef self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0259;
			IL_0259:
			num = 8;
			goto IL_000b;
			IL_000b:
			NumericComponent numericComponent2 = default;
			ModifierHandle modifier = default;
			GS_SetChangeDef gS_SetChangeDef = default;
			int num2 = default;
			Unit unit = default;
			PassiveSkillInstance passiveSkillInstance = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			object obj3 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				GS_SetChangeDef gS_SetChangeDef2;
				int num3;
				object obj2;
				switch (num)
				{
				case 13:
					((NumericComponent)(numericComponent2)).RestorePart((ENumericId)(18), (ENumericPart)(ExprUtility.Add((2018297415), (-2018297411))), (modifier));
					goto case 4;
				case 14:
					gS_SetChangeDef2 = gS_SetChangeDef;
					num3 = TraceRt.WI((num2), (370158858));
					goto IL_02b7;
				case 11:
					if (unit != null)
					{
						num = 16;
						continue;
					}
					return;
				case 19:
					unit = (Unit)(self.armedTarget);
					modifier = self.modifier;
					gS_SetChangeDef2 = self;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						gS_SetChangeDef = gS_SetChangeDef2;
						num = 14;
						continue;
					}
					goto IL_02b7;
				case 12:
					obj2 = null;
					goto IL_02e0;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 11;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent3;
						num = 10;
					}
					continue;
				}
				case 8:
					if (!self.armed)
					{
						return;
					}
					num = 19;
					continue;
				case 9:
					passiveSkillInstance = (PassiveSkillInstance)obj3;
					if (self.battlePointListener != null && passiveSkillInstance != null)
					{
						num = 5;
						continue;
					}
					goto case 11;
				case 17:
				{
					NumericComponent numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					if (numericComponent == null)
					{
						numericComponent2 = numericComponent;
						num = 4;
					}
					else
					{
						numericComponent2 = numericComponent;
						num = 13;
					}
					continue;
				}
				case 4:
					num = 18;
					continue;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterLogicEvent((Action<Evt_ChangeDefOverrideCleared>)(self.overrideClearedListener));
					goto case 7;
				case 15:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_02e0;
				case 10:
					((EventDispatcherComponent)(eventDispatcherComponent4)).UnRegisterLogicEvent((Action<Evt_PointEvent>)(self.battlePointListener));
					goto case 11;
				case 3:
					if (((ModifierHandle*)((nint)(&modifier)))->IsValid)
					{
						num = 17;
						continue;
					}
					goto case 4;
				case 0:
				{
					gS_SetChangeDef.armed = (byte)num2 != 0;
					self.armedTarget = default;
					self.modifier = default;
					VGame.Battle.Model.BuffGraph obj = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj == null)
					{
						buffGraph = obj;
						num = 12;
					}
					else
					{
						buffGraph = obj;
						num = 15;
					}
					continue;
				}
				case 18:
					((Unit)(unit)).ClearChangeDefOverride();
					return;
				case 7:
					num = 3;
					continue;
				case 16:
					if (self.overrideClearedListener != null)
					{
						num = 1;
						continue;
					}
					goto case 7;
				case 1:
					{
						EventDispatcherComponent eventDispatcherComponent = ((Entity)(unit)).GetComponent<EventDispatcherComponent>();
						if (eventDispatcherComponent == null)
						{
							eventDispatcherComponent2 = eventDispatcherComponent;
							num = 7;
						}
						else
						{
							eventDispatcherComponent2 = eventDispatcherComponent;
							num = 2;
						}
						continue;
					}
					IL_02b7:
					num2 = num3;
					gS_SetChangeDef = gS_SetChangeDef2;
					num = 0;
					continue;
					IL_02e0:
					obj3 = obj2;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((128289030));
			goto IL_0259;
		}
	}
}
