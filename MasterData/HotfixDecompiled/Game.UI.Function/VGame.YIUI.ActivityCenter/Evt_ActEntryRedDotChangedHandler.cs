namespace VGame.YIUI.ActivityCenter
{
	[Event(SceneType.Client)]
	public class Evt_ActEntryRedDotChangedHandler : AEvent<Evt_ActEntryRedDotChanged>
	{
		protected override void Run(Scene scene, Evt_ActEntryRedDotChanged a)
		{
			int num = 51;
			RedDotHelper.SetCount((num), (RedDotHelper.FilterBySystemUnlock((num), (a.Count))));
		}
	}
}
