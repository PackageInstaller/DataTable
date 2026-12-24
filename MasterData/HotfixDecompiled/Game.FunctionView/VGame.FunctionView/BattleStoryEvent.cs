namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class BattleStoryEvent : AEvent<Evt_PlayStoryFromTimeline>
	{
		protected override void Run(Scene scene, Evt_PlayStoryFromTimeline evt)
		{
			((ETTask<bool>)(((StoryComponent)(((Entity)(evt.EvtScene)).GetComponent<StoryComponent>())).LoadAndStartStoryLogic((new LogicStartArgs(evt.StoryId, (ESystemType)(0), 0, 0, null, null, null, null, null, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)), (List<CStoryLogicParam>)(null)))).Coroutine();
		}
	}
}
