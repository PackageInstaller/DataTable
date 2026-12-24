namespace VGame.Battle.Function
{
	[NumericWatcher(SceneType.Current, 2)]
	public class NumericWatcher_Guard : INumericWatcher
	{
		public unsafe void Run(Entity entity, NumericChange args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000c;
			}
			goto IL_00f4;
			IL_00f4:
			num = 12;
			goto IL_000c;
			IL_000c:
			SkillComponent skillComponent = default;
			Unit unit = default;
			Unit unit3 = default;
			SkillComponent skillComponent2 = default;
			Unit unit2 = default;
			int guard_Max = default;
			Unit unit4 = default;
			int oldGuard = default;
			int guard = default;
			Evt_UnitGuardChange evt_UnitGuardChange = default;
			ref Evt_UnitGuardChange reference3 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_UnitGuardChange reference = default;
			int unitId = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent3;
				ref Evt_UnitGuardChange reference2;
				int num2;
				switch (num)
				{
				case 6:
				{
					TeamComponent teamComponent = ((Entity)(((Entity)(entity)).Domain)).GetComponent<TeamComponent>();
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if ((((NumericComponent)(((Entity)(((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit)))).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(1))) > ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 17;
						continue;
					}
					goto IL_0211;
				}
				case 7:
					if ((args.Old) <= ((0)))
					{
						num = 0;
						continue;
					}
					goto IL_0191;
				case 12:
					if ((args.Old) > ((0)))
					{
						num = 13;
						continue;
					}
					goto IL_019d;
				case 5:
					((BuffComponent)(((Entity)(unit3)).GetComponent<BuffComponent>())).bDead = (((byte)(0))) != 0;
					goto IL_0191;
				case 11:
					unit = entity as Unit;
					if (unit != null)
					{
						num = 6;
						continue;
					}
					goto IL_0191;
				case 9:
					((BuffComponent)(((Entity)(unit)).GetComponent<BuffComponent>())).bDead = (((byte)(1))) != 0;
					goto IL_0191;
				case 8:
					if ((args.New) <= ((0)))
					{
						num = 14;
						continue;
					}
					goto IL_023e;
				case 19:
					((SkillComponent)(skillComponent2)).TryBreakDefense();
					goto IL_0191;
				case 16:
					skillComponent2 = ((Entity)(unit2)).GetComponent<SkillComponent>();
					if (((SkillComponent)(skillComponent2)).HasDelayBreakDefense())
					{
						num = 19;
						continue;
					}
					goto IL_0191;
				case 17:
					((SkillComponent)(skillComponent)).TryBreakDefense();
					goto IL_0211;
				case 13:
					if ((args.New) <= ((0)))
					{
						num = 11;
						continue;
					}
					goto IL_019d;
				case 18:
				{
					FP fP = ((NumericComponent)(((Entity)(entity)).GetComponent<NumericComponent>())).GetPart((ENumericId)(2), (ENumericPart)(7));
					guard_Max = ((FP*)((nint)(&fP)))->AsInt();
					unit4 = entity as Unit;
					oldGuard = ((FP*)((nint)(&args.Old)))->AsInt();
					guard = ((FP*)((nint)(&args.New)))->AsInt();
					EventDispatcherComponent eventDispatcherComponent5 = ((Entity)(((Entity)(entity)).ClientScene())).GetComponent<EventDispatcherComponent>();
					evt_UnitGuardChange = new Evt_UnitGuardChange
					{
						unit = unit4
					};
					if (unit4 == null)
					{
						reference3 = ref evt_UnitGuardChange;
						eventDispatcherComponent4 = eventDispatcherComponent5;
						num = 4;
					}
					else
					{
						reference3 = ref evt_UnitGuardChange;
						eventDispatcherComponent4 = eventDispatcherComponent5;
						num = 3;
					}
					continue;
				}
				case 2:
					if ((args.Old) <= ((0)))
					{
						num = 8;
						continue;
					}
					goto IL_023e;
				case 3:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					num2 = ((Unit)(unit4)).LogicId;
					goto IL_046f;
				case 10:
					unit3 = entity as Unit;
					if (unit3 != null)
					{
						num = 5;
						continue;
					}
					goto IL_0191;
				case 14:
					unit2 = entity as Unit;
					if (unit2 != null)
					{
						num = 16;
						continue;
					}
					goto IL_0191;
				case 0:
					if ((args.New) > ((0)))
					{
						num = 10;
						continue;
					}
					goto IL_0191;
				case 4:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_046f;
				case 1:
					{
						EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
						reference.UnitId = unitId;
						evt_UnitGuardChange.OldGuard = oldGuard;
						evt_UnitGuardChange.Guard = guard;
						evt_UnitGuardChange.Guard_Max = guard_Max;
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_UnitGuardChange));
						return;
					}
					IL_0191:
					num = 18;
					continue;
					IL_046f:
					unitId = num2;
					reference = ref reference2;
					eventDispatcherComponent2 = eventDispatcherComponent3;
					num = 1;
					continue;
					IL_019d:
					num = 2;
					continue;
					IL_0211:
					num = 9;
					continue;
					IL_023e:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((70727331));
			goto IL_00f4;
		}
	}
}
