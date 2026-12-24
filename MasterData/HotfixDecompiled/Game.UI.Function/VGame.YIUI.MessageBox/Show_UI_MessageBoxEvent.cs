namespace VGame.YIUI.MessageBox
{
	[Event(SceneType.Client)]
	public class Show_UI_MessageBoxEvent : AEvent<Evt_ShowMessageBox>
	{
		protected override void Run(Scene scene, Evt_ShowMessageBox evt)
		{
			MessageBox.Show((string)(evt.content), (Action<MessageBoxCallbackData>)(evt.callback), (MessageBoxStyle)((int)evt.style), (MessageBoxType)((int)evt.type), (string)(evt.okLabel), (string)(evt.cancelLabel));
		}
	}
}
