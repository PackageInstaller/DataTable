namespace Utage;

internal class AdvCommandBgEvent : AdvCommandBgBase
{
	public AdvCommandBgEvent(StringGridRow row, AdvSettingDataManager dataManager)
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
		engine.SystemSaveData.GalleryData.AddCgLabel(label);
		engine.GraphicManager.IsEventMode = true;
		AdvGraphicOperationArg advGraphicOperationArg = DoCommandBgSub(engine, thread);
		engine.GraphicManager.CharacterManager.FadeOutAll(advGraphicOperationArg.GetSkippedFadeTime(engine), advGraphicOperationArg.Delay, null, advGraphicOperationArg.OnComplete, advGraphicOperationArg.EaseType);
	}

	protected override void OnSkip(AdvEngine engine)
	{
		AdvGraphicObject advGraphicObject = engine.GraphicManager.BgManager.FindObject(layerName);
		if (advGraphicObject != null && advGraphicObject.FadeTimer != null && advGraphicObject.FadeTimer.IsPlaying)
		{
			advGraphicObject.FadeTimer.SkipToEnd();
		}
	}
}
