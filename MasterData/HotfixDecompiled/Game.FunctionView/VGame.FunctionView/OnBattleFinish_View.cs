namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnBattleFinish_View : AEvent<Evt_OnBattleFinish>
	{
		protected override void Run(Scene scene, Evt_OnBattleFinish argv)
		{
			int num = 0;
			BattleScriptViewComponent battleScriptViewComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((BattleScriptViewComponent)(battleScriptViewComponent)).SetBattleFinish();
					return;
				}
				battleScriptViewComponent = ((Entity)(scene)).GetComponent<BattleScriptViewComponent>();
				if (battleScriptViewComponent != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
