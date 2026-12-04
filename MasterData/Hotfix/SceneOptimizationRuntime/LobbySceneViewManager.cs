public class LobbySceneViewManager
{
	private static readonly string m_BoxProjectionString = "_REFLECTION_PROBE_BOX_PROJECTION";

	private static readonly string m_PlanerReflection = "_PLANER_REFLECTION";

	public static void Init()
	{
		PerSceneRenderSettingData.DisableComPackLightMapKeyWord();
	}

	public static void End()
	{
	}
}
