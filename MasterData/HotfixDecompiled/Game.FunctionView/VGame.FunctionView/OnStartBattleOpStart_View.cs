namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnStartBattleOpStart_View : AEvent<Evt_BattleOpStart>
	{
		protected override void Run(Scene scene, Evt_BattleOpStart argv)
		{
			int num = 0;
			BattleScriptViewComponent battleScriptViewComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					battleScriptViewComponent = ((Entity)(scene)).GetComponent<BattleScriptViewComponent>();
					if (battleScriptViewComponent == null)
					{
						return;
					}
					break;
				case 1:
					((BattleScriptViewComponent)(battleScriptViewComponent)).Clear();
					BattleScriptComponentViewSystem.SetBaseFaceLod((Scene)(scene), (1));
					return;
				}
				num = 1;
			}
		}
	}
}
