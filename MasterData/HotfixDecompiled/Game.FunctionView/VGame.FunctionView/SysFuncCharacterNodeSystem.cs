namespace VGame.FunctionView
{
	public static class SysFuncCharacterNodeSystem
	{
		public static void OnCultivationInteract(this SysFuncCharacterNode self, Evt_CultivationInteract param)
		{
			TraceRt.ViewEnter((455906406));
			SysFuncCharacterNodeHandler sysFuncCharacterNodeHandler = ((Node)(self)).GetHandler<SysFuncCharacterNodeHandler>();
			TraceRt.ViewExit();
			((SysFuncCharacterNodeHandler)(sysFuncCharacterNodeHandler)).OnInteract((SysFuncCharacterNode)(self), (Evt_CultivationInteract)(param));
		}
	}
}
