namespace VGame.Battle.Function
{
	[NumericWatcher(SceneType.Current, 100)]
	public class NumericWatcher_Mana : INumericWatcher
	{
		public unsafe void Run(Entity entity, NumericChange args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FP fP = ((NumericComponent)(((Entity)(entity)).GetComponent<NumericComponent>())).GetPart((ENumericId)(100), (ENumericPart)(7));
				int num2 = ((FP*)((nint)(&fP)))->AsInt();
				((EventDispatcherComponent)(((Entity)(((Entity)(entity)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_ManaChange
				{
					entity = entity,
					OldValue = (((FP*)((nint)(&args.Old)))->AsInt()),
					value = (((FP*)((nint)(&args.New)))->AsInt()),
					value_Max = (num2),
					EntityId = ((Entity)(entity)).LogicIdOrZero(),
					EntityTeamId = ((Entity)(entity)).BelongTeamId()
				}));
				return;
			}
			}
			TraceRt.E0((524230157));
			goto IL_003a;
		}
	}
}
