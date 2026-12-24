namespace VGame.FunctionView
{
	public static class CultivationDisplayGlobalNodeSystem
	{
		public static void OnCultivationInteractStopCutscene(this CultivationDisplayGlobalNode node, Evt_CultivationInteract_StopCutscene evt)
		{
			TraceRt.ViewEnter((299400807));
			CultivationDisplayGlobalNodeHandler cultivationDisplayGlobalNodeHandler = ((Node)(node)).GetHandler<CultivationDisplayGlobalNodeHandler>();
			TraceRt.ViewExit();
			((CultivationDisplayGlobalNodeHandler)(cultivationDisplayGlobalNodeHandler)).OnCultivationInteractStopCutscene((CultivationDisplayGlobalNode)(node), (evt));
		}
	}
}
