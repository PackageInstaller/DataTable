using Azur.Gameplay.Log;

namespace Lens.Gameplay.Managers;

internal static class AceRuntimeFactory
{
	public static IAntiCheatAgent Create()
	{
		IAceProjectProvider provider = AceProjectEntry.Provider;
		AceRuntimeOptions options = provider.Options;
		if (!options.Enabled)
		{
			return new NullAntiCheatAgent();
		}
		if (!options.IsValid)
		{
			MJLog.LogError("AntiCheat: invalid current project options, gameId={0}, appKeyEmpty={1}", options.GameId, string.IsNullOrEmpty(options.AppKey));
			return new NullAntiCheatAgent();
		}
		IAcePcSdkBridge acePcSdkBridge = provider.CreatePcSdkBridge();
		if (acePcSdkBridge == null)
		{
			MJLog.LogError("AntiCheat: current project PC SDK bridge is null");
			return new NullAntiCheatAgent();
		}
		return new PCAntiCheatAgent(acePcSdkBridge);
	}
}
