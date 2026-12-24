namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class SetPreBattleUIHasStoryEvent : AEvent<Evt_SetPreBattleUIHasStory>
	{
		protected override void Run(Scene scene, Evt_SetPreBattleUIHasStory argv)
		{
			((PreBattleViewComponent)(((Entity)(scene)).GetComponent<PreBattleViewComponent>())).SetHasStory(((argv.bHasStory ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
