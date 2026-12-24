namespace VGame.FunctionView
{
	public static class DisplayNodeSystem
	{
		public static void OnReload(this DisplayNode self, DisplayEvent param)
		{
						goto __obf_state_197_default;
			__obf_state_197_1:
				{
					TraceRt.ViewEnter((ExprUtility.Add((-1418560439), (1621928173))));
					DisplayNodeHandler displayNodeHandler = ((Node)(self)).GetHandler<DisplayNodeHandler>();
					TraceRt.ViewExit();
					((DisplayNodeHandler)(displayNodeHandler)).OnReload((DisplayNode)(self), (param));
					return;
				}
			__obf_state_197_default:
				if (param.EventType == (DisplayEventType)7)
				{
					goto __obf_state_197_1;
				}
				return;


		}

		public static void OnReleaseSlotCutscene(this DisplayNode self, DisplayReleaseSlotCutsceneEvent param)
		{
			TraceRt.ViewEnter((173402617));
			DisplayNodeHandler displayNodeHandler = ((Node)(self)).GetHandler<DisplayNodeHandler>();
			TraceRt.ViewExit();
			((DisplayNodeHandler)(displayNodeHandler)).OnReleaseSlotCutscene((DisplayNode)(self), (param));
		}
	}
}
