using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessSelectedBDReliableSystem : ClientProcessReliableMsgBaseSystem<SelectBDReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(SelectBDReliableMsg requestMsg)
	{
		Entity entity = GetWorld().GetEntity(requestMsg.playerEntityId);
		if (entity == null)
		{
			return false;
		}
		PlayerOldBDDataRepComponent component = entity.GetComponent<PlayerOldBDDataRepComponent, Game>();
		PlayerBDDataComponent component2 = entity.GetComponent<PlayerBDDataComponent, Game>();
		if (component == null || component2 == null)
		{
			return false;
		}
		if (component.BDList.Count > 0 && component.BDList.get_Item(requestMsg.BdIndex) == requestMsg.SkillID)
		{
			bool isInWarehouse = false;
			DoSelectBD(component, component2, requestMsg.BdIndex, isInWarehouse);
			component.BDList.Clear();
			foreach (uint roleEntityId in entity.GetComponent<PlayerRoleComponent, Game>().RoleEntityIds)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = roleEntityId;
				passiveGroupFromParams.TargetEntityID = roleEntityId;
				passiveGroupFromParams.PassiveGroupID = requestMsg.SkillID;
				PassiveGroupFromParams passiveGroupFromParams2 = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(GetWorld(), passiveGroupFromParams2, (List<int>)null, false, EPassiveGroupSource.Default);
			}
		}
		return true;
	}

	protected void DoSelectBD(PlayerOldBDDataRepComponent pveBDComp, PlayerBDDataComponent commonBDComp, int chooseIndex, bool isInWarehouse = false)
	{
		int item = pveBDComp.BDList.get_Item(chooseIndex);
		if (commonBDComp.UnlockNum > 0 && commonBDComp.BDGrooveList.Count < GameConfigManager.GetBdConfigs(GetWorld()).TotalBDSlotNum)
		{
			commonBDComp.BDGrooveList.Add(item);
			commonBDComp.UnlockNum--;
			if (!isInWarehouse)
			{
				return;
			}
			for (int i = 0; i < pveBDComp.BDList.Count; i++)
			{
				if (chooseIndex != i)
				{
					pveBDComp.BDWarehouseList.Add(pveBDComp.BDList.get_Item(i));
				}
			}
		}
		else if (isInWarehouse)
		{
			for (int j = 0; j < pveBDComp.BDList.Count; j++)
			{
				pveBDComp.BDWarehouseList.Add(pveBDComp.BDList.get_Item(j));
			}
		}
	}
}
