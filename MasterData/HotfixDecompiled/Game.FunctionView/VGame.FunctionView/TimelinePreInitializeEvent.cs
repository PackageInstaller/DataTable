namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class TimelinePreInitializeEvent : AEvent<Evt_TimelinePreInitialize>
	{
		protected override void Run(Scene scene, Evt_TimelinePreInitialize args)
		{
			int num = 0;
			UnitView unitView = default;
			LightGOCollectorComponent lightGOCollectorComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					obj = ((Entity)(unitView)).GetComponent<LightGOCollectorComponent>();
					goto IL_007f;
				case 3:
					lightGOCollectorComponent = (LightGOCollectorComponent)obj2;
					if (lightGOCollectorComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					obj = null;
					goto IL_007f;
				case 4:
					{
						((LightGOCollectorComponent)(lightGOCollectorComponent)).HandOverRecordedLightGo();
						return;
					}
					IL_007f:
					obj2 = obj;
					num = 3;
					continue;
				}
				UnitView unitView2 = UnitViewRegistry.ViewOf((args.UnitId));
				if (unitView2 == null)
				{
					unitView = unitView2;
					num = 1;
				}
				else
				{
					unitView = unitView2;
					num = 2;
				}
			}
		}
	}
}
