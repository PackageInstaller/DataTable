namespace VGame.Battle.Function
{
	[NumericWatcher(SceneType.Current, 20)]
	public class NumericWatcher_Ap : INumericWatcher
	{
		public unsafe void Run(Entity entity, NumericChange args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0022;
			IL_0022:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					FP fP = ((NumericComponent)(((Entity)(entity)).GetComponent<NumericComponent>())).GetPart((ENumericId)(20), (ENumericPart)(7));
					int ap_Max = ((FP*)((nint)(&fP)))->AsInt();
					((EventDispatcherComponent)(((Entity)(((Entity)(entity)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TeamApChange
					{
						team = (entity as TeamEntity),
						TeamId = ((TeamEntity)((TeamEntity)entity)).TeamId,
						OldValue = ((FP*)((nint)(&args.Old)))->AsInt(),
						Ap = ((FP*)((nint)(&args.New)))->AsInt(),
						Ap_Max = ap_Max
					}));
					return;
				}
				case 0:
					if (entity is TeamEntity)
					{
						goto IL_00ef;
					}
					return;
				}
				break;
				IL_00ef:
				num = 2;
			}
			TraceRt.E0((386674147));
			goto IL_0022;
		}
	}
}
