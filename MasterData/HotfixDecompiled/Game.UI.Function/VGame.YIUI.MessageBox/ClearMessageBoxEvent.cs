namespace VGame.YIUI.MessageBox
{
	[Event(SceneType.Client)]
	public class ClearMessageBoxEvent : AEvent<Evt_ClearMessageBox>
	{
		protected override void Run(Scene scene, Evt_ClearMessageBox evt)
		{
			MessageBox.Clear();
		}
	}
}
