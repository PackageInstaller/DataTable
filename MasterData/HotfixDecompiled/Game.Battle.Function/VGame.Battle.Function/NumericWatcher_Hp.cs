namespace VGame.Battle.Function
{
	[NumericWatcher(SceneType.Current, 1)]
	public class NumericWatcher_Hp : INumericWatcher
	{
		public unsafe void Run(Entity entity, NumericChange args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0150;
			IL_0150:
			num = 1;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if ((args.Old) <= ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 8;
						continue;
					}
					goto IL_015c;
				case 5:
					((TeamEntity)(teamEntity)).TryDead((((byte)(0))) != 0);
					goto IL_015c;
				case 8:
					if ((args.New) <= ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 6;
						continue;
					}
					goto IL_015c;
				case 6:
					if (((TeamEntity)(teamEntity)).bDelayDead)
					{
						num = 5;
						continue;
					}
					goto IL_015c;
				case 1:
					if (entity is TeamEntity)
					{
						num = 7;
						continue;
					}
					return;
				case 2:
				{
					FP fP = ((NumericComponent)(((Entity)(entity)).GetComponent<NumericComponent>())).GetPart((ENumericId)(1), (ENumericPart)(7));
					int hp_Max = ((FP*)((nint)(&fP)))->AsInt();
					int oldHp = ((FP*)((nint)(&args.Old)))->AsInt();
					int hp = ((FP*)((nint)(&args.New)))->AsInt();
					((EventDispatcherComponent)(((Entity)(((Entity)(entity)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TeamHpChange
					{
						team = teamEntity,
						TeamId = ((TeamEntity)(teamEntity)).TeamId,
						OldHp = oldHp,
						Hp = hp,
						Hp_Max = hp_Max
					}));
					return;
				}
				case 0:
					if ((args.New) <= ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 3;
						continue;
					}
					goto IL_0075;
				case 7:
					teamEntity = entity as TeamEntity;
					if ((args.Old) > ((0)))
					{
						num = 0;
						continue;
					}
					goto IL_0075;
				case 3:
					{
						((TeamEntity)(teamEntity)).TryDead((((byte)(0))) != 0);
						goto IL_015c;
					}
					IL_015c:
					num = 2;
					continue;
					IL_0075:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1715512825), (-1439331556))));
			goto IL_0150;
		}
	}
}
