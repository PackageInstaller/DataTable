namespace Utage;

internal class AdvCommandEndSceneGallery : AdvCommand
{
	public AdvCommandEndSceneGallery(StringGridRow row)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (23 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public override void DoCommand(AdvEngine engine)
	{
		engine.ScenarioPlayer.EndSceneGallery(engine);
		if (engine.IsSceneGallery)
		{
			engine.ScenarioPlayer.IsReservedEndScenario = true;
		}
	}
}
