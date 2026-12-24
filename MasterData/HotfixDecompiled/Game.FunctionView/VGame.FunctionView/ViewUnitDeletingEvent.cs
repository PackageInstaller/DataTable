namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ViewUnitDeletingEvent : AEvent<Evt_ViewUnitDeleting>
	{
		protected override void Run(Scene scene, Evt_ViewUnitDeleting args)
		{
			int num = 2;
			BattleViewWorldComponent battleViewWorldComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((BattleViewWorldComponent)(battleViewWorldComponent)).Remove((args.LogicId));
					return;
				}
				BattleViewWorldComponent battleViewWorldComponent2 = UnitViewRegistry.Current;
				if (battleViewWorldComponent2 == null)
				{
					battleViewWorldComponent = battleViewWorldComponent2;
					num = 1;
				}
				else
				{
					battleViewWorldComponent = battleViewWorldComponent2;
					num = 0;
				}
			}
		}
	}
}
