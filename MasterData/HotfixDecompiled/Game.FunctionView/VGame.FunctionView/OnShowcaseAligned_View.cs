namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnShowcaseAligned_View : AEvent<Evt_ShowcaseAligned>
	{
		protected override void Run(Scene scene, Evt_ShowcaseAligned argv)
		{
			ShowcaseFormationHelper.NoteAlignReply((argv.RequestId), ((argv.Done ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
