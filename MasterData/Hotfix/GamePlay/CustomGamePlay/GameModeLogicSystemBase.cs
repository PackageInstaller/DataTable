#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

public class GameModeLogicSystemBase
{
	public GameModeLogicSystemCfg SystemCfg;

	public EGameModeLogicSystemType LSType;

	public virtual void InitSystemCfg()
	{
		if (SystemCfg == null)
		{
			Log.Error($"[GameModeLogicSystemBase]:InitSystemCfg miss SystemCfg {LSType}");
		}
	}
}
