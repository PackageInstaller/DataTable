using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class NetOwnerDetectSystem : ExecuteSystemBase<Game>
{
	private const float REFRESH_INTERVAL = 10f;

	private const float ACK_THRESHOLD = 5f;

	private const uint PING_THRESHOLD = 120u;

	private uint _lastRunFrame;

	public NetOwnerDetectSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		World world = GetWorld();
		uint commandFrame = world.CommandFrame;
		if ((float)_lastRunFrame + 10f >= (float)commandFrame)
		{
			return;
		}
		_lastRunFrame = commandFrame;
		NetOwnerIDComponent singletonComponent = world.GetSingletonComponent<NetOwnerIDComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		AllConnectedPlayerIdComponent singletonComponent2 = world.GetSingletonComponent<AllConnectedPlayerIdComponent>();
		if (singletonComponent2 == null || singletonComponent2.AllConnectedPlayerId == null || singletonComponent2.AllConnectedPlayerId.Count == 0)
		{
			return;
		}
		uint netOwnerId = singletonComponent.NetOwnerId;
		uint num = netOwnerId;
		uint num2 = uint.MaxValue;
		foreach (uint item in singletonComponent2.AllConnectedPlayerId)
		{
			Entity metaEntityByPlayerId = world.GetMetaEntityByPlayerId(item);
			if (metaEntityByPlayerId == null)
			{
				continue;
			}
			ReplicatedSessionComponent component = metaEntityByPlayerId.GetComponent<ReplicatedSessionComponent, Meta>();
			if (!((float)(int)(world.CommandFrame - component.LastACKF) * world.ConstantCommandFrameInterval > 5f))
			{
				if (netOwnerId == item && component.Ping <= 120)
				{
					num = netOwnerId;
					num2 = component.Ping;
					break;
				}
				if (num2 > component.Ping)
				{
					num = item;
					num2 = component.Ping;
				}
			}
		}
		singletonComponent.NetOwnerId = num;
		if (netOwnerId != num)
		{
			world.GetSingletonEntity().ModifyComponent<NetOwnerIDComponent>(1);
		}
	}
}
