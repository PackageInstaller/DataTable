namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class UnitPauseStateChangeEvent : AEvent<Evt_ViewUnitPause>
	{
		protected override void Run(Scene scene, Evt_ViewUnitPause argv)
		{
			int num = 1;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				default:
					unitView = UnitViewRegistry.ViewOf((argv.LogicId));
					if (unitView == null)
					{
						return;
					}
					break;
				case 0:
					((UnitView)(unitView)).Pause = ((argv.Pause ? ((byte)1) : ((byte)0))) != 0;
					((GameObjectComponent)(((Entity)(unitView)).GetComponent<GameObjectComponent>())).ApplyPauseState(((argv.Pause ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}
	}
}
