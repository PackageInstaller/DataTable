namespace Utage;

internal class AdvCommandBg : AdvCommandBgBase
{
	public AdvCommandBg(StringGridRow row, AdvSettingDataManager dataManager)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: ldloca 39 (out-of-bounds)*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		engine.GraphicManager.IsEventMode = false;
		DoCommandBgSub(engine, thread);
	}

	protected override void OnSkip(AdvEngine engine)
	{
		AdvGraphicObject advGraphicObject = engine.GraphicManager.BgManager.FindObject(label);
		if (advGraphicObject != null && advGraphicObject.FadeTimer != null && advGraphicObject.FadeTimer.IsPlaying)
		{
			advGraphicObject.SkipFade();
		}
	}
}
