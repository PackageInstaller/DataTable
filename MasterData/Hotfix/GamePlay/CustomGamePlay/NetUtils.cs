using CSnap.Core;

namespace CustomGamePlay;

public class NetUtils
{
	public static bool IsNetCongested(World world)
	{
		if (world.IsRunningClient())
		{
			return false;
		}
		NetworkBridge singletonComponent = world.GetSingletonComponent<NetworkBridge>();
		ReplicationConfigBaseComponent singletonComponent2 = world.GetSingletonComponent<ReplicationConfigBaseComponent>();
		return world.CommandFrame <= singletonComponent.LastCongestionFrame + singletonComponent2.ReplicateInterval + 1;
	}
}
