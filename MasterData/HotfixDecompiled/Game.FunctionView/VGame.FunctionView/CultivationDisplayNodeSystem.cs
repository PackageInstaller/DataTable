namespace VGame.FunctionView
{
	public static class CultivationDisplayNodeSystem
	{
		public static void OnCultivationInteractStopCutscene(this CultivationDisplayNode node, Evt_CultivationInteract_StopCutscene evt)
		{
			TraceRt.ViewEnter((265811509));
			CultivationDisplayNodeHandler cultivationDisplayNodeHandler = ((Node)(node)).GetHandler<CultivationDisplayNodeHandler>();
			TraceRt.ViewExit();
			((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).OnCultivationInteractStopCutscene((CultivationDisplayNode)(node), (evt));
		}

		public static void OnCultivationInteractCallOutput(this CultivationDisplayNode node, Evt_CultivationInteract_CallOutput evt)
		{
			TraceRt.ViewEnter((525280739));
			CultivationDisplayNodeHandler cultivationDisplayNodeHandler = ((Node)(node)).GetHandler<CultivationDisplayNodeHandler>();
			TraceRt.ViewExit();
			((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).OnCultivationInteractCallOutput((CultivationDisplayNode)(node), (evt));
		}

		public static void OnCultivationScheduleStopCutscene(this CultivationDisplayNode node, Evt_CultivationSchedule_StopCutscene evt)
		{
			TraceRt.ViewEnter((310932732));
			CultivationDisplayNodeHandler cultivationDisplayNodeHandler = ((Node)(node)).GetHandler<CultivationDisplayNodeHandler>();
			TraceRt.ViewExit();
			((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).OnCultivationScheduleStopCutscene((CultivationDisplayNode)(node), (evt));
		}

		public static void OnCultivationScheduleCallOutput(this CultivationDisplayNode node, Evt_CultivationSchedule_CallOutput evt)
		{
			TraceRt.ViewEnter((124562404));
			CultivationDisplayNodeHandler cultivationDisplayNodeHandler = ((Node)(node)).GetHandler<CultivationDisplayNodeHandler>();
			TraceRt.ViewExit();
			((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).OnCultivationScheduleCallOutput((CultivationDisplayNode)(node), (evt));
		}

		public static void OnSetCultivationInteractIdleState(this CultivationDisplayNode node, Evt_SetCultivationInteractIdleState evt)
		{
			TraceRt.ViewEnter((334460330));
			CultivationDisplayNodeHandler cultivationDisplayNodeHandler = ((Node)(node)).GetHandler<CultivationDisplayNodeHandler>();
			TraceRt.ViewExit();
			((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).OnSetCultivationInteractIdleState((CultivationDisplayNode)(node), (evt));
		}

		public static void OnCultivationPlayBlendCutscene(this CultivationDisplayNode node, Evt_CultivationPlayBlendCutscene evt)
		{
			TraceRt.ViewEnter((129859166));
			CultivationDisplayNodeHandler cultivationDisplayNodeHandler = ((Node)(node)).GetHandler<CultivationDisplayNodeHandler>();
			TraceRt.ViewExit();
			((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).OnCultivationPlayBlendCutscene((CultivationDisplayNode)(node), (Evt_CultivationPlayBlendCutscene)(evt));
		}
	}
}
