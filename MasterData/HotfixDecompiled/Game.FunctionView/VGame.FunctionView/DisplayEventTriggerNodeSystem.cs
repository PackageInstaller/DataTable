namespace VGame.FunctionView
{
	public static class DisplayEventTriggerNodeSystem
	{
		public static void OnEvent(this DisplayEventTriggerNode self, DisplayEvent displayEvent)
		{
			TraceRt.ViewEnter((399438682));
			DisplayEventTriggerNodeHandler displayEventTriggerNodeHandler = ((Node)(self)).GetHandler<DisplayEventTriggerNodeHandler>();
			TraceRt.ViewExit();
			((DisplayEventTriggerNodeHandler)(displayEventTriggerNodeHandler)).OnEvent((DisplayEventTriggerNode)(self), (displayEvent));
		}
	}
}
