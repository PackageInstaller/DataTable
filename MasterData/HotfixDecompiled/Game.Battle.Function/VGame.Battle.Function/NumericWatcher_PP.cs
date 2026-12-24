namespace VGame.Battle.Function
{
	[NumericWatcher(SceneType.Current, 80)]
	public class NumericWatcher_PP : INumericWatcher
	{
		public unsafe void Run(Entity entity, NumericChange args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_00ea;
			IL_00ea:
			num = 6;
			goto IL_0009;
			IL_0009:
			object obj5 = default;
			object obj = default;
			object obj3 = default;
			FP pp_Max = default;
			int num2 = default;
			int num3 = default;
			Scene scene = default;
			while (true)
			{
				object obj2;
				object obj4;
				switch (num)
				{
				case 4:
					obj2 = null;
					goto IL_0124;
				case 8:
					obj4 = ((Entity)(entity)).RootDispatcher();
					goto IL_0140;
				case 7:
				{
					object obj6 = obj5;
					if (obj6 == null)
					{
						obj = obj6;
						num = 3;
					}
					else
					{
						obj = obj6;
						num = 5;
					}
					continue;
				}
				case 1:
					obj4 = obj3;
					if (obj4 == null)
					{
						obj5 = obj4;
						num = 8;
						continue;
					}
					goto IL_0140;
				case 6:
				{
					pp_Max = ((NumericComponent)(((Entity)(entity)).GetComponent<NumericComponent>())).GetPart((ENumericId)(80), (ENumericPart)(7));
					num2 = ((FP*)((nint)(&args.Old)))->AsInt();
					num3 = ((FP*)((nint)(&args.New)))->AsInt();
					Scene scene2 = ((Entity)(entity)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 4;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
					continue;
				}
				case 0:
					obj2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_0124;
				case 3:
					return;
				case 5:
					{
						((EventDispatcherComponent)(obj)).FireEvent((new Evt_PpChange
						{
							entity = entity,
							EntityId = ((Entity)(entity)).LogicIdOrZero(),
							EntityTeamId = ((Entity)(entity)).BelongTeamId(),
							OldValue = (num2),
							Pp = (num3),
							Pp_Max = pp_Max
						}));
						return;
					}
					IL_0124:
					obj3 = obj2;
					num = 1;
					continue;
					IL_0140:
					obj5 = obj4;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((101148060));
			goto IL_00ea;
		}
	}
}
