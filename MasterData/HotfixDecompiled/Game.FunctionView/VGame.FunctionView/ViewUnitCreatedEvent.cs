namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ViewUnitCreatedEvent : AEvent<Evt_ViewUnitCreated>
	{
		protected unsafe override void Run(Scene scene, Evt_ViewUnitCreated args)
		{
			int num = 1;
			BattleViewWorldComponent battleViewWorldComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Entity)(battleViewWorldComponent)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((BattleViewWorldComponent)(battleViewWorldComponent)).CreateWithGameObject((Scene)(scene), in *(Evt_ViewUnitCreated*)((UIntPtr)(&args)));
					return;
				}
				battleViewWorldComponent = UnitViewRegistry.Current;
				if (battleViewWorldComponent == null)
				{
					return;
				}
				num = 2;
			}
		}
	}
}
