using System;

namespace Azur.Gameplay.Core.Monitor;

[Serializable]
public class GameplayConfig
{
	public long perLogicUpdateTicks;

	public long loadAssetTicks = 10000L;

	public long UnloadAssetTicks = 10000L;
}
