namespace VGame.FunctionView
{
	public static class DisplaySpecialAnimNodeSystem
	{
		public static void OnDisplayEvent(this DisplaySpecialAnimNode self, DisplayEvent displayEvent)
		{
			TraceRt.ViewEnter((0x3468EDC ^ 261220863));
			DisplaySpecialAnimNodeHandler displaySpecialAnimNodeHandler = ((Node)(self)).GetHandler<DisplaySpecialAnimNodeHandler>();
			TraceRt.ViewExit();
			((DisplaySpecialAnimNodeHandler)(displaySpecialAnimNodeHandler)).OnEvent((DisplaySpecialAnimNode)(self), (displayEvent));
		}
	}
}
