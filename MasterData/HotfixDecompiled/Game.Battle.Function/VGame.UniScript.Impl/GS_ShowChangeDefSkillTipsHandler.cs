namespace VGame.UniScript.Impl
{
	public class GS_ShowChangeDefSkillTipsHandler : AFlowNodeHandler<GS_ShowChangeDefSkillTips>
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
					GS_ShowChangeDefSkillTipsHandler.Reset((GS_ShowChangeDefSkillTips)((GS_ShowChangeDefSkillTips)((Flow*)((nint)(&flow)))->node));
					return;
				}
				TraceRt.E0((252048631));
				goto IL_0018;
			}
		}

		public unsafe override void RegisterPorts(GS_ShowChangeDefSkillTips self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00de;
			IL_00de:
			num = 1;
			goto IL_0008;
			IL_0008:
			GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips2 = default;
			FlowOutput flowOutput = default;
			GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips = default;
			object obj = default;
			FlowHandler flowHandler = default;
			while (true)
			{
				GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips4;
				FlowOutput flowOutput2;
				GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips3;
				object obj2;
				FlowHandler flowHandler2;
				switch (num)
				{
				case 4:
					gS_ShowChangeDefSkillTips4 = gS_ShowChangeDefSkillTips2;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (418042749));
					goto IL_00f6;
				case 1:
					gS_ShowChangeDefSkillTips4 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("登记完成"), (string)("Out"));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ShowChangeDefSkillTips2 = gS_ShowChangeDefSkillTips4;
						num = 4;
						continue;
					}
					goto IL_00f6;
				case 3:
					gS_ShowChangeDefSkillTips3 = gS_ShowChangeDefSkillTips;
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
							GS_ShowChangeDefSkillTipsHandler.Reset((GS_ShowChangeDefSkillTips)((GS_ShowChangeDefSkillTips)((Flow*)((nint)(&flow)))->node));
							return;
						}
						TraceRt.E0((252048631));
						goto IL_0018;
					});
					goto IL_0113;
				case 2:
					gS_ShowChangeDefSkillTips2.output = flowOutput;
					((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
					gS_ShowChangeDefSkillTips3 = self;
					obj2 = "Reset";
					flowHandler2 = <>c.<>9__0_0;
					if (flowHandler2 == null)
					{
						flowHandler = flowHandler2;
						obj = obj2;
						gS_ShowChangeDefSkillTips = gS_ShowChangeDefSkillTips3;
						num = 3;
						continue;
					}
					goto IL_0113;
				case 0:
					{
						((FlowNode)(gS_ShowChangeDefSkillTips)).AddFlowInput((string)(obj), (FlowHandler)(flowHandler), (string)(""));
						return;
					}
					IL_0113:
					flowHandler = flowHandler2;
					obj = obj2;
					gS_ShowChangeDefSkillTips = gS_ShowChangeDefSkillTips3;
					num = 0;
					continue;
					IL_00f6:
					flowOutput = flowOutput2;
					gS_ShowChangeDefSkillTips2 = gS_ShowChangeDefSkillTips4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((103302998));
			goto IL_00de;
		}

		public override void OnGraphStoped(GS_ShowChangeDefSkillTips self)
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
				GS_ShowChangeDefSkillTipsHandler.Reset((GS_ShowChangeDefSkillTips)(self));
				return;
			}
			TraceRt.E0((382211775));
			goto IL_0020;
		}

		private unsafe static void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0221;
			IL_0221:
			num = 5;
			goto IL_0008;
			IL_0008:
			GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips = default;
			EntityRef<Unit> entityRef = default;
			GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips10 = default;
			ChangeDefSkillInfo changeDefSkillInfo11 = default;
			ChangeDefSkillInfo changeDefSkillInfo12 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips2 = default;
			Entity entity = default;
			Unit unit2 = default;
			ChangeDefSkillInfo changeDefSkillInfo7 = default;
			ChangeDefSkillInfo changeDefSkillInfo9 = default;
			GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips8 = default;
			GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips5 = default;
			ChangeDefSkillInfo changeDefSkillInfo4 = default;
			Unit unit = default;
			int num2 = default;
			ChangeDefSkillInfo changeDefSkillInfo3 = default;
			ChangeDefSkillInfo changeDefSkillInfo2 = default;
			GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips4 = default;
			while (true)
			{
				GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips6;
				EntityRef<Unit> entityRef2;
				GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips11;
				ChangeDefSkillInfo changeDefSkillInfo13;
				ChangeDefSkillInfo changeDefSkillInfo14;
				PassiveSkillInstance passiveSkillInstance2;
				GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips9;
				ChangeDefSkillInfo changeDefSkillInfo10;
				ChangeDefSkillInfo changeDefSkillInfo8;
				object obj;
				GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips3;
				ChangeDefSkillInfo changeDefSkillInfo;
				GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips7;
				ChangeDefSkillInfo changeDefSkillInfo5;
				ChangeDefSkillInfo changeDefSkillInfo6;
				int num3;
				switch (num)
				{
				case 4:
					gS_ShowChangeDefSkillTips6 = gS_ShowChangeDefSkillTips;
					entityRef2 = entityRef;
					TraceRt.WS((87967885));
					goto IL_02f0;
				case 3:
					gS_ShowChangeDefSkillTips11 = gS_ShowChangeDefSkillTips10;
					changeDefSkillInfo13 = changeDefSkillInfo11;
					changeDefSkillInfo14 = changeDefSkillInfo12;
					passiveSkillInstance2 = passiveSkillInstance;
					TraceRt.WO((passiveSkillInstance2), (54312177));
					goto IL_028a;
				case 6:
					GS_ShowChangeDefSkillTipsHandler.Reset((GS_ShowChangeDefSkillTips)(gS_ShowChangeDefSkillTips2));
					gS_ShowChangeDefSkillTips9 = gS_ShowChangeDefSkillTips2;
					changeDefSkillInfo10 = new ChangeDefSkillInfo();
					changeDefSkillInfo8 = changeDefSkillInfo10;
					obj = ((Entity)(entity)).GetRelativeEntity((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as Unit;
					if (TraceRt.On)
					{
						unit2 = (Unit)obj;
						changeDefSkillInfo7 = changeDefSkillInfo8;
						changeDefSkillInfo9 = changeDefSkillInfo10;
						gS_ShowChangeDefSkillTips8 = gS_ShowChangeDefSkillTips9;
						num = 2;
						continue;
					}
					goto IL_0264;
				case 7:
					gS_ShowChangeDefSkillTips5.info = changeDefSkillInfo4;
					gS_ShowChangeDefSkillTips6 = gS_ShowChangeDefSkillTips2;
					entityRef2 = (EntityRef<Unit>)(Unit)(unit);
					if (TraceRt.On)
					{
						entityRef = entityRef2;
						gS_ShowChangeDefSkillTips = gS_ShowChangeDefSkillTips6;
						num = 4;
						continue;
					}
					goto IL_02f0;
				case 12:
					gS_ShowChangeDefSkillTips11 = gS_ShowChangeDefSkillTips8;
					changeDefSkillInfo13 = changeDefSkillInfo9;
					changeDefSkillInfo7.OwnerUnit = unit2;
					changeDefSkillInfo14 = changeDefSkillInfo13;
					passiveSkillInstance2 = ((VGame.Battle.Model.BuffGraph)((Node)(gS_ShowChangeDefSkillTips2)).rootGraph).buff.ownerSkill;
					if (TraceRt.On)
					{
						passiveSkillInstance = passiveSkillInstance2;
						changeDefSkillInfo12 = changeDefSkillInfo14;
						changeDefSkillInfo11 = changeDefSkillInfo13;
						gS_ShowChangeDefSkillTips10 = gS_ShowChangeDefSkillTips11;
						num = 3;
						continue;
					}
					goto IL_028a;
				case 2:
					gS_ShowChangeDefSkillTips9 = gS_ShowChangeDefSkillTips8;
					changeDefSkillInfo10 = changeDefSkillInfo9;
					changeDefSkillInfo8 = changeDefSkillInfo7;
					obj = unit2;
					TraceRt.WO((obj), (342741539));
					goto IL_0264;
				case 0:
					gS_ShowChangeDefSkillTips3 = gS_ShowChangeDefSkillTips5;
					changeDefSkillInfo = changeDefSkillInfo4;
					TraceRt.WO((changeDefSkillInfo), (ExprUtility.Xor((1818230603), (1812050467))));
					goto IL_02d2;
				case 9:
					gS_ShowChangeDefSkillTips7 = gS_ShowChangeDefSkillTips10;
					changeDefSkillInfo5 = changeDefSkillInfo11;
					changeDefSkillInfo12.PSkill = passiveSkillInstance;
					changeDefSkillInfo6 = changeDefSkillInfo5;
					num3 = gS_ShowChangeDefSkillTips2.changeId;
					if (TraceRt.On)
					{
						num2 = num3;
						changeDefSkillInfo3 = changeDefSkillInfo6;
						changeDefSkillInfo2 = changeDefSkillInfo5;
						gS_ShowChangeDefSkillTips4 = gS_ShowChangeDefSkillTips7;
						num = 11;
						continue;
					}
					goto IL_02b0;
				case 5:
					gS_ShowChangeDefSkillTips2 = (GS_ShowChangeDefSkillTips)((Flow*)((nint)(&flow)))->node;
					entity = ((Node)(gS_ShowChangeDefSkillTips2)).GraphAgent<Entity>();
					unit = GS_ShowChangeDefSkillTipsHandler.ResolveTarget((Entity)(entity), (ETokenTransferRole)((int)gS_ShowChangeDefSkillTips2.target));
					if (unit == null)
					{
						return;
					}
					num = 6;
					continue;
				case 11:
					gS_ShowChangeDefSkillTips7 = gS_ShowChangeDefSkillTips4;
					changeDefSkillInfo5 = changeDefSkillInfo2;
					changeDefSkillInfo6 = changeDefSkillInfo3;
					num3 = TraceRt.WI((num2), (493704888));
					goto IL_02b0;
				case 10:
					gS_ShowChangeDefSkillTips3 = gS_ShowChangeDefSkillTips4;
					changeDefSkillInfo = changeDefSkillInfo2;
					changeDefSkillInfo3.ChangeDefID = num2;
					if (TraceRt.On)
					{
						changeDefSkillInfo4 = changeDefSkillInfo;
						gS_ShowChangeDefSkillTips5 = gS_ShowChangeDefSkillTips3;
						num = 0;
						continue;
					}
					goto IL_02d2;
				case 8:
					{
						gS_ShowChangeDefSkillTips.defUnit = entityRef;
						((Unit)(unit)).ChangeDefSkillInfo = (ChangeDefSkillInfo)(gS_ShowChangeDefSkillTips2.info);
						((FlowOutput)(gS_ShowChangeDefSkillTips2.output)).Call((flow));
						return;
					}
					IL_02f0:
					entityRef = entityRef2;
					gS_ShowChangeDefSkillTips = gS_ShowChangeDefSkillTips6;
					num = 8;
					continue;
					IL_0264:
					unit2 = (Unit)obj;
					changeDefSkillInfo7 = changeDefSkillInfo8;
					changeDefSkillInfo9 = changeDefSkillInfo10;
					gS_ShowChangeDefSkillTips8 = gS_ShowChangeDefSkillTips9;
					num = 12;
					continue;
					IL_02b0:
					num2 = num3;
					changeDefSkillInfo3 = changeDefSkillInfo6;
					changeDefSkillInfo2 = changeDefSkillInfo5;
					gS_ShowChangeDefSkillTips4 = gS_ShowChangeDefSkillTips7;
					num = 10;
					continue;
					IL_02d2:
					changeDefSkillInfo4 = changeDefSkillInfo;
					gS_ShowChangeDefSkillTips5 = gS_ShowChangeDefSkillTips3;
					num = 7;
					continue;
					IL_028a:
					passiveSkillInstance = passiveSkillInstance2;
					changeDefSkillInfo12 = changeDefSkillInfo14;
					changeDefSkillInfo11 = changeDefSkillInfo13;
					gS_ShowChangeDefSkillTips10 = gS_ShowChangeDefSkillTips11;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((245609365));
			goto IL_0221;
		}

		private static void Reset(GS_ShowChangeDefSkillTips self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0037;
			IL_0037:
			num = 1;
			goto IL_000b;
			IL_000b:
			ChangeDefSkillInfo info = default;
			GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips = default;
			object obj = default;
			Unit unit = default;
			while (true)
			{
				GS_ShowChangeDefSkillTips gS_ShowChangeDefSkillTips2;
				object obj2;
				switch (num)
				{
				case 1:
					info = self.info;
					if (info == null)
					{
						return;
					}
					num = 4;
					continue;
				case 6:
					gS_ShowChangeDefSkillTips2 = gS_ShowChangeDefSkillTips;
					obj2 = obj;
					TraceRt.WO((obj2), (296213896));
					goto IL_010a;
				case 2:
					if (((Unit)(unit)).ChangeDefSkillInfo == info)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					unit = (Unit)(self.defUnit);
					gS_ShowChangeDefSkillTips2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						gS_ShowChangeDefSkillTips = gS_ShowChangeDefSkillTips2;
						num = 6;
						continue;
					}
					goto IL_010a;
				case 3:
					gS_ShowChangeDefSkillTips.info = (ChangeDefSkillInfo)obj;
					self.defUnit = default;
					if (unit != null)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					{
						((Unit)(unit)).ChangeDefSkillInfo = (ChangeDefSkillInfo)(null);
						return;
					}
					IL_010a:
					obj = obj2;
					gS_ShowChangeDefSkillTips = gS_ShowChangeDefSkillTips2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((86851166));
			goto IL_0037;
		}

		private static Unit ResolveTarget(Entity owner, ETokenTransferRole role)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_006a;
			IL_006a:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num5 = default;
			bool flag = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num6;
				int num7;
				switch (num)
				{
				case 2:
					num6 = num5;
					num7 = 4;
					goto IL_0104;
				case 5:
					num6 = num5;
					num7 = 1;
					goto IL_0104;
				case 1:
					return ((Entity)(owner)).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0) as Unit;
				case 3:
					num = ((role == ETokenTransferRole.Self) ? 1 : 4);
					continue;
				case 4:
					flag = (((int)role < ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 0) == 0;
					if (!flag)
					{
						num5 = (int)role;
						num = 5;
					}
					else
					{
						num5 = (int)role;
						num = 2;
					}
					continue;
				case 6:
					{
						int num2 = ExprUtility.Subtract((num3), (num4));
						return ((TeamEntity)(((Entity)(owner)).GetRelativeEntity((((byte)(1))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0) as TeamEntity)).GetMemberByIdx((num2));
					}
					IL_0104:
					num4 = num7;
					num3 = num6;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((438552571));
			goto IL_006a;
		}
	}
}
