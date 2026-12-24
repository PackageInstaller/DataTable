namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class TryEnterCultivationEvent : AEvent<Evt_TryEnterCultivation>
	{
		protected override void Run(Scene scene, Evt_TryEnterCultivation evt)
		{
			((ETTask)(CultivationEntryUtil.TryEnterAsync((evt.TargetScriptId)))).Coroutine();
		}
	}
}
