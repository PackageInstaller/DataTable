using CSnap.Core;

namespace CustomGamePlay;

public class ClientProcessAirBoxNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<AirBoxNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(AirBoxNotifyReliable _msg)
	{
		World world = GetWorld();
		IAirBoxService service = world.GetService<IAirBoxService>("AirBoxService");
		if (service == null)
		{
			return true;
		}
		switch (_msg.NotifyType)
		{
		case EAirBoxNotifyType.OpenFix:
			service.OpenFixedAirBox(world);
			break;
		case EAirBoxNotifyType.CloseFix:
			service.CloseFixedAirBox(world);
			break;
		case EAirBoxNotifyType.OpenDynamic:
			if (!service.OpenDynamicAirBox(world, _msg.GroupId))
			{
				service.OpenForceDynamicAirBox(world, _msg.GroupId);
			}
			break;
		case EAirBoxNotifyType.CloseDynamic:
			service.CloseDynamicAirBox(world, _msg.GroupId);
			break;
		case EAirBoxNotifyType.OpenForce:
		{
			AirBoxComponent singletonComponent = world.GetSingletonComponent<AirBoxComponent>();
			singletonComponent.ForceAirBoxDataList.Clear();
			singletonComponent.ForceAirBoxDataList.AddRange(_msg.ForceDatalist);
			service.OpenForceDynamicAirBox(world, _msg.GroupId);
			break;
		}
		}
		return true;
	}
}
