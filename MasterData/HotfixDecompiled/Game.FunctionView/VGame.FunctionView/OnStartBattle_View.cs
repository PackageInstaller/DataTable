namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnStartBattle_View : AEvent<Evt_OnFinishCutsceneEnd>
	{
		protected override void Run(Scene scene, Evt_OnFinishCutsceneEnd argv)
		{
			int num = 1;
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
				case 0:
					((BattleScriptViewComponent)(battleScriptViewComponent)).SetFinishCutsceneEnd();
					return;
				}
				num = 0;
			}
		}
	}
}
