namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ViewUnitRekeyEvent : AEvent<Evt_ViewUnitRekey>
	{
		protected override void Run(Scene scene, Evt_ViewUnitRekey args)
		{
			int num = 1;
			BattleViewWorldComponent battleViewWorldComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((BattleViewWorldComponent)(battleViewWorldComponent)).Rekey((args.OldLogicId), (args.NewLogicId));
					return;
				}
				BattleViewWorldComponent battleViewWorldComponent2 = UnitViewRegistry.Current;
				if (battleViewWorldComponent2 == null)
				{
					battleViewWorldComponent = battleViewWorldComponent2;
					num = 2;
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
