namespace VGame.FunctionView
{
	public static class CultivationDisplayEventNodeSystem
	{
		public static void OnCultivationInteract(this CultivationDisplayEventNode node, Evt_CultivationInteract evt)
		{
			TraceRt.ViewEnter((392782590));
			CultivationDisplayEventNodeHandler cultivationDisplayEventNodeHandler = ((Node)(node)).GetHandler<CultivationDisplayEventNodeHandler>();
			TraceRt.ViewExit();
			((CultivationDisplayEventNodeHandler)(cultivationDisplayEventNodeHandler)).OnCultivationInteract((CultivationDisplayEventNode)(node), (Evt_CultivationInteract)(evt));
		}

		public static void OnCultivationSchedule(this CultivationDisplayEventNode node, Evt_CultivationSchedule evt)
		{
			TraceRt.ViewEnter((389177054));
			CultivationDisplayEventNodeHandler cultivationDisplayEventNodeHandler = ((Node)(node)).GetHandler<CultivationDisplayEventNodeHandler>();
			TraceRt.ViewExit();
			((CultivationDisplayEventNodeHandler)(cultivationDisplayEventNodeHandler)).OnCultivationSchedule((CultivationDisplayEventNode)(node), (Evt_CultivationSchedule)(evt));
		}
	}
}
