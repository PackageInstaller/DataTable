namespace Lens.Gameplay.Managers;

internal sealed class ChinaAceProjectProvider : IAceProjectProvider
{
	private const int GameId = 6010062;

	private const string AppKey = "a1916a1b01d93bde1c37ec71cf8af8c0";

	private static readonly AceRuntimeOptions s_options = new AceRuntimeOptions(enabled: true, 6010062, "a1916a1b01d93bde1c37ec71cf8af8c0");

	public AceRuntimeOptions Options => s_options;

	public IAceMobileSdkBridge CreateMobileSdkBridge()
	{
		return NoopAceMobileSdkBridge.Instance;
	}

	public IAcePcSdkBridge CreatePcSdkBridge()
	{
		return new AcePcSdkBridge();
	}
}
