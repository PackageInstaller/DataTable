using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientProcessRoleStatisticDataSystem : ClientProcessReliableMsgBaseSystem<RoleStatisticDataS2CReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(RoleStatisticDataS2CReliableMsg requestMsg)
	{
		int num = 3;
		for (int i = 0; i < requestMsg.EntityLst.Count; i++)
		{
			uint id = requestMsg.EntityLst.get_Item(i);
			Entity entity = GetWorld().GetEntity(id);
			if (entity != null)
			{
				GameStatisticDataComponent component = entity.GetComponent<GameStatisticDataComponent, Game>();
				component.StatisList.Clear();
				int num2 = num * i;
				for (int j = num2; j < num2 + num; j++)
				{
					component.StatisList.Add(requestMsg.RoleStatisticLst.get_Item(j));
				}
			}
		}
		return true;
	}
}
