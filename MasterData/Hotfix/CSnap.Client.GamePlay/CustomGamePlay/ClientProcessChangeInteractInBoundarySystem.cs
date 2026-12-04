using CSnap.Client;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessChangeInteractInBoundarySystem : ClientProcessReliableMsgBaseSystem<BoundaryListenerChangeS2CReliable>
{
	protected override bool ProcessSingleReliableMsg(BoundaryListenerChangeS2CReliable _msg)
	{
		World world = GetWorld();
		if (world == null)
		{
			return true;
		}
		VersionList<uint> inBoundaryChangeList = _msg.InBoundaryChangeList;
		int num;
		for (num = 0; num < inBoundaryChangeList.Count; num++)
		{
			uint id = inBoundaryChangeList.get_Item(num);
			Entity entity = world.GetEntity(id);
			BoundaryListenerComponent boundaryListenerComponent = entity?.GetComponent<BoundaryListenerComponent, Game>();
			num++;
			EInBoundaryListenerTeam curInBoudaryTeamType = (EInBoundaryListenerTeam)inBoundaryChangeList.get_Item(num);
			if (boundaryListenerComponent != null)
			{
				boundaryListenerComponent.LastInBoudaryTeamType = boundaryListenerComponent.CurInBoudaryTeamType;
				boundaryListenerComponent.CurInBoudaryTeamType = curInBoudaryTeamType;
			}
			num++;
			int num2 = (int)inBoundaryChangeList.get_Item(num);
			for (int i = 0; i < num2; i++)
			{
				num++;
				if (boundaryListenerComponent != null && !boundaryListenerComponent.StayEntitySet.Contains(inBoundaryChangeList.get_Item(num)))
				{
					boundaryListenerComponent.InBoundaryList.Add(inBoundaryChangeList.get_Item(num));
				}
			}
			num++;
			int num3 = (int)inBoundaryChangeList.get_Item(num);
			for (int j = 0; j < num3; j++)
			{
				num++;
				boundaryListenerComponent?.InBoundaryList.Remove(inBoundaryChangeList.get_Item(num));
			}
			if (entity != null && boundaryListenerComponent != null)
			{
				InteractEntityActor4Client entityActor = entity.GetEntityActor<InteractEntityActor4Client>();
				if (null != entityActor)
				{
					entityActor.OnInBoundaryListChange(boundaryListenerComponent.InBoundaryList, boundaryListenerComponent.InBoundaryList);
				}
			}
		}
		return true;
	}
}
