namespace VGame.YIUI.Lobby
{
	[Event(SceneType.Client)]
	public class LobbyCultivateTryHarderTipScriptDataEvent : AEvent<Evt_ScenarioScriptDataUpdated>
	{
		protected override void Run(Scene scene, Evt_ScenarioScriptDataUpdated evt)
		{
			LobbyCultivateTryHarderTipRedDotHelper.Refresh();
		}
	}
}
