using Lens.Framework;

namespace Azur.Gameplay.World.WorldInteract;

public class HostHandle
{
	public IClass realHost { get; internal set; }

	public bool IsValid()
	{
		return realHost != null;
	}

	public IClass GetRealHost()
	{
		if (IsValid())
		{
			return realHost;
		}
		return null;
	}

	internal void Dispose()
	{
		if (realHost != null)
		{
			realHost = null;
		}
	}
}
