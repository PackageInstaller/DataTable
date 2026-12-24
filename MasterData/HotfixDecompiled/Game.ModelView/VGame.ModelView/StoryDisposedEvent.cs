namespace VGame.ModelView
{
	[Event(SceneType.Client)]
	public class StoryDisposedEvent : AEvent<Evt_StoryDisposed>
	{
		protected override void Run(ET.Scene scene, Evt_StoryDisposed args)
		{
			DialogueUtil.ResetDialogueUIState();
		}
	}
}
