namespace VGame.UniScript.Impl
{
	public class GS_ForbidCharacterOnStageHandler : AFlowNodeHandler<GS_ForbidCharacterOnStage>
	{
		public override void RegisterPorts(GS_ForbidCharacterOnStage self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_013d;
			IL_013d:
			num = 4;
			goto IL_000b;
			IL_000b:
			GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage4 = default;
			ValueInput<EBuffUIViewType> valueInput3 = default;
			FlowOutput flowOutput = default;
			GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage = default;
			GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage7 = default;
			ValueInput<bool> valueInput6 = default;
			GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage3 = default;
			ValueInput<Entity> valueInput2 = default;
			while (true)
			{
				GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage8;
				FlowOutput flowOutput2;
				GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage5;
				ValueInput<EBuffUIViewType> valueInput4;
				GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage2;
				ValueInput<Entity> valueInput;
				GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage6;
				ValueInput<bool> valueInput5;
				switch (num)
				{
				case 7:
					gS_ForbidCharacterOnStage4.uiViewType = valueInput3;
					gS_ForbidCharacterOnStage8 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ForbidCharacterOnStage = gS_ForbidCharacterOnStage8;
						num = 9;
						continue;
					}
					goto IL_01fa;
				case 2:
					gS_ForbidCharacterOnStage7.unlock = valueInput6;
					gS_ForbidCharacterOnStage5 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<EBuffUIViewType>((string)("UI表现类型"), (string)("封印时告知UI用哪套表现，解锁时也带上以便UI收尾"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						gS_ForbidCharacterOnStage4 = gS_ForbidCharacterOnStage5;
						num = 1;
						continue;
					}
					goto IL_01dc;
				case 3:
					gS_ForbidCharacterOnStage2 = gS_ForbidCharacterOnStage3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (ExprUtility.Xor((-1412369111), (-1403186113))));
					goto IL_01a4;
				case 9:
					gS_ForbidCharacterOnStage8 = gS_ForbidCharacterOnStage;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (0x677299FF ^ 1909519139));
					goto IL_01fa;
				case 6:
					gS_ForbidCharacterOnStage6 = gS_ForbidCharacterOnStage7;
					valueInput5 = valueInput6;
					TraceRt.WO((valueInput5), (385260540));
					goto IL_01bf;
				case 1:
					gS_ForbidCharacterOnStage5 = gS_ForbidCharacterOnStage4;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (274027583));
					goto IL_01dc;
				case 5:
					gS_ForbidCharacterOnStage3.forbidTarget = valueInput2;
					gS_ForbidCharacterOnStage6 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<bool>((string)("解锁禁止目标"), (string)("解锁禁止目标"));
					if (TraceRt.On)
					{
						valueInput6 = valueInput5;
						gS_ForbidCharacterOnStage7 = gS_ForbidCharacterOnStage6;
						num = 6;
						continue;
					}
					goto IL_01bf;
				case 4:
					gS_ForbidCharacterOnStage2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<Entity>((string)("禁止目标"), (string)("禁止目标"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_ForbidCharacterOnStage3 = gS_ForbidCharacterOnStage2;
						num = 3;
						continue;
					}
					goto IL_01a4;
				case 0:
					{
						gS_ForbidCharacterOnStage.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01dc:
					valueInput3 = valueInput4;
					gS_ForbidCharacterOnStage4 = gS_ForbidCharacterOnStage5;
					num = 7;
					continue;
					IL_01bf:
					valueInput6 = valueInput5;
					gS_ForbidCharacterOnStage7 = gS_ForbidCharacterOnStage6;
					num = 2;
					continue;
					IL_01a4:
					valueInput2 = valueInput;
					gS_ForbidCharacterOnStage3 = gS_ForbidCharacterOnStage2;
					num = 5;
					continue;
					IL_01fa:
					flowOutput = flowOutput2;
					gS_ForbidCharacterOnStage = gS_ForbidCharacterOnStage8;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((232623872));
			goto IL_013d;
		}

		public override void OnGraphStoped(GS_ForbidCharacterOnStage self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00a0;
			IL_00a0:
			num = 0;
			goto IL_000b;
			IL_000b:
			GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage = default;
			object obj = default;
			Unit lastForbidTarget = default;
			while (true)
			{
				GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage2;
				object obj2;
				switch (num)
				{
				case 2:
					gS_ForbidCharacterOnStage.lastForbidTarget = (Unit)obj;
					if (lastForbidTarget == null)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					lastForbidTarget = self.lastForbidTarget;
					gS_ForbidCharacterOnStage2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						gS_ForbidCharacterOnStage = gS_ForbidCharacterOnStage2;
						num = 5;
						continue;
					}
					goto IL_00ca;
				case 5:
					gS_ForbidCharacterOnStage2 = gS_ForbidCharacterOnStage;
					obj2 = obj;
					TraceRt.WO((obj2), (487741443));
					goto IL_00ca;
				case 3:
					if (((Entity)(lastForbidTarget)).IsDisposed)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					{
						GS_ForbidCharacterOnStageHandler.ApplyForbid((Unit)(lastForbidTarget), (((byte)(1))) != 0, (EBuffUIViewType)((int)((ValueInput<EBuffUIViewType>)(self.uiViewType)).value));
						return;
					}
					IL_00ca:
					obj = obj2;
					gS_ForbidCharacterOnStage = gS_ForbidCharacterOnStage2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1978614687), (-1013007157))));
			goto IL_00a0;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00d3;
			IL_00d3:
			num = 5;
			goto IL_000b;
			IL_000b:
			GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage6 = default;
			object obj3 = default;
			Unit unit2 = default;
			GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage7 = default;
			GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage = default;
			Unit unit = default;
			GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage3 = default;
			bool flag = default;
			while (true)
			{
				GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage5;
				object obj2;
				GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage2;
				object obj;
				switch (num)
				{
				case 7:
					gS_ForbidCharacterOnStage5 = gS_ForbidCharacterOnStage6;
					obj2 = obj3;
					if (TraceRt.On)
					{
						unit2 = (Unit)obj2;
						gS_ForbidCharacterOnStage7 = gS_ForbidCharacterOnStage5;
						num = 8;
						continue;
					}
					goto IL_019a;
				case 5:
					gS_ForbidCharacterOnStage = ((Flow*)((nint)(&f)))->node as GS_ForbidCharacterOnStage;
					unit = ((ValueInput<Entity>)(gS_ForbidCharacterOnStage.forbidTarget)).value as Unit;
					num = ((unit == null) ? 9 : 2);
					continue;
				case 8:
					gS_ForbidCharacterOnStage5 = gS_ForbidCharacterOnStage7;
					obj2 = unit2;
					TraceRt.WO((obj2), (497632007));
					goto IL_019a;
				case 6:
					gS_ForbidCharacterOnStage7.lastForbidTarget = unit2;
					goto IL_00ef;
				case 0:
					gS_ForbidCharacterOnStage2 = gS_ForbidCharacterOnStage3;
					obj = unit;
					goto IL_017c;
				case 9:
					((FlowOutput)(gS_ForbidCharacterOnStage.output)).Call((f));
					return;
				case 2:
					flag = ((ValueInput<bool>)(gS_ForbidCharacterOnStage.unlock)).value;
					if (GS_ForbidCharacterOnStageHandler.ApplyForbid((Unit)(unit), ((flag ? ((byte)1) : ((byte)0))) != 0, (EBuffUIViewType)((int)((ValueInput<EBuffUIViewType>)(gS_ForbidCharacterOnStage.uiViewType)).value)))
					{
						num = 3;
						continue;
					}
					goto IL_00ef;
				case 3:
				{
					GS_ForbidCharacterOnStage gS_ForbidCharacterOnStage4 = gS_ForbidCharacterOnStage;
					if (!flag)
					{
						gS_ForbidCharacterOnStage3 = gS_ForbidCharacterOnStage4;
						num = 0;
					}
					else
					{
						gS_ForbidCharacterOnStage3 = gS_ForbidCharacterOnStage4;
						num = 4;
					}
					continue;
				}
				case 4:
					gS_ForbidCharacterOnStage2 = gS_ForbidCharacterOnStage3;
					obj = null;
					goto IL_017c;
				case 10:
					{
						((FlowOutput)(gS_ForbidCharacterOnStage.output)).Call((f));
						return;
					}
					IL_019a:
					unit2 = (Unit)obj2;
					gS_ForbidCharacterOnStage7 = gS_ForbidCharacterOnStage5;
					num = 6;
					continue;
					IL_017c:
					obj3 = obj;
					gS_ForbidCharacterOnStage6 = gS_ForbidCharacterOnStage2;
					num = 7;
					continue;
					IL_00ef:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((278562640));
			goto IL_00d3;
		}

		private unsafe static bool ApplyForbid(Unit unit, bool unlock, EBuffUIViewType uiViewType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_009f;
			IL_009f:
			num = 5;
			goto IL_000c;
			IL_000c:
			FP fP = default;
			FP fP3 = default;
			FP fP2 = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 2:
					fP = fP3;
					num = ((!(fP2) == (fP)) ? 4 : 6);
					continue;
				case 1:
					return (byte)(0) != 0;
				case 0:
					fP2 = ((NumericComponent)(numericComponent)).GetPart((ENumericId)(160), (ENumericPart)(1));
					fP3 = (unlock ? FP.Zero : FP.One);
					num = 2;
					continue;
				case 5:
					numericComponent = ((Entity)(unit)).GetComponent<NumericComponent>();
					num = ((numericComponent != null) ? 0 : 1);
					continue;
				case 4:
					((NumericComponent)(numericComponent)).SetPart((ENumericId)(160), (ENumericPart)(1), (fP));
					((Unit)(unit)).SetEffectSuppressed(((((unlock ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((EventDispatcherComponent)(((Entity)(((Entity)(unit)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UnitForceBackStageChange
					{
						unit = unit,
						UnitId = ((Unit)(unit)).LogicId,
						OldValue = ((FP*)((nint)(&fP2)))->AsInt(),
						NewValue = ((FP*)((nint)(&fP)))->AsInt(),
						UIViewType = uiViewType
					}));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				break;
			}
			TraceRt.E1((311673642), (unlock ? 1 : 0));
			goto IL_009f;
		}
	}
}
