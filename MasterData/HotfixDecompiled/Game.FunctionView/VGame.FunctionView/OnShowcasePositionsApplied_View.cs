namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnShowcasePositionsApplied_View : AEvent<Evt_ShowcasePositionsApplied>
	{
		protected override void Run(Scene scene, Evt_ShowcasePositionsApplied argv)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (argv.RequestId != 0)
					{
						break;
					}
					return;
				case 1:
					ShowcaseFormationHelper.NoteAlignReply((argv.RequestId), ((argv.Done ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}
	}
}
