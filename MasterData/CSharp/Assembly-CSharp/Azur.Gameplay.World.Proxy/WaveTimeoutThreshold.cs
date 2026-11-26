using Azur.Gameplay.Log;

namespace Azur.Gameplay.World.Proxy;

public struct WaveTimeoutThreshold(float timeout, ELogLevel logLevel)
{
	public float timeout = timeout;

	public ELogLevel logLevel = logLevel;
}
