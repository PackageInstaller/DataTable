namespace VGame.FunctionView.NewbieGuide
{
	public static class GuideEventSwitchNodeSystem
	{
		public static void OnWaitEventNotify(this GuideEventSwitchNode self, Evt_NewbieGuideWaitEventNotify evt)
		{
			int num = 2;
			GuideEventSwitchNodeHandler guideEventSwitchNodeHandler = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((GuideEventSwitchNodeHandler)(guideEventSwitchNodeHandler)).OnWaitEvent((GuideEventSwitchNode)(self), (string)(evt.Key));
					return;
				}
				TraceRt.ViewEnter((447982914));
				GuideEventSwitchNodeHandler guideEventSwitchNodeHandler2 = ((Node)(self)).GetHandler<GuideEventSwitchNodeHandler>();
				TraceRt.ViewExit();
				if (guideEventSwitchNodeHandler2 == null)
				{
					guideEventSwitchNodeHandler = guideEventSwitchNodeHandler2;
					num = 1;
				}
				else
				{
					guideEventSwitchNodeHandler = guideEventSwitchNodeHandler2;
					num = 0;
				}
			}
		}
	}
}
