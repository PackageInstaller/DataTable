using CSnap.Core;
using Entitas;
using GamePlay;

namespace CustomGamePlay;

public class ClientProcessDropDataReliableSystem : ClientProcessReliableMsgBaseSystem<DropItemNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(DropItemNotifyReliable _msg)
	{
		if (_msg.DataList != null)
		{
			foreach (DropItemChangeData data in _msg.DataList)
			{
				Entity entity = GetWorld().GetEntity(data.EntityId);
				if (entity != null)
				{
					entity.GetComponent<DropItemShowDataComponent>().DropItemChangeData = data;
				}
			}
		}
		return true;
	}
}
