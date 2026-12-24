namespace VGame.Battle.Function
{
	[NumericWatcher(SceneType.Current, 202)]
	public class NumericWatcher_CharFormState : INumericWatcher
	{
		public unsafe void Run(Entity entity, NumericChange args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0074;
			IL_0074:
			num = 2;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				case 2:
					unit = entity as Unit;
					if (unit == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(unit)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					continue;
				}
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_CharFormStateChange
					{
						FormState = ((FP*)((nint)(&args.New)))->AsInt()
					}));
					return;
				}
				break;
			}
			TraceRt.E0((471444621));
			goto IL_0074;
		}
	}
}
