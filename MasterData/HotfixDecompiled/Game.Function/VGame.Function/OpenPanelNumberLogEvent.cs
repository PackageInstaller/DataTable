namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class OpenPanelNumberLogEvent : AEvent<Evt_OpenPanelNumberLog>
	{
		protected override void Run(Scene scene, Evt_OpenPanelNumberLog evt)
		{
			DataAnalysisComponent dataAnalysisComponent = ((Entity)(scene)).DataAnalysisComp();
			string panelName = evt.PanelName;
			((DataAnalysisComponent)(dataAnalysisComponent)).OpenPanelNumberLog((string)(panelName));
		}
	}
}
