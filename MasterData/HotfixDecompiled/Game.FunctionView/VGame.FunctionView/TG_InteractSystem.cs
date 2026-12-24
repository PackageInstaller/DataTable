namespace VGame.FunctionView
{
	public static class TG_InteractSystem
	{
		public static void OnCultivationInteract(this TG_Interact self, Evt_CultivationInteract param)
		{
			TraceRt.ViewEnter((321882330));
			TG_InteractHandler tG_InteractHandler = ((Node)(self)).GetHandler<TG_InteractHandler>();
			TraceRt.ViewExit();
			((TG_InteractHandler)(tG_InteractHandler)).OnInteract((TG_Interact)(self), (Evt_CultivationInteract)(param));
		}
	}
}
