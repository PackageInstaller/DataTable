using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class EggTakeupAction : WorldInteractActionBase
{
	private int m_eggEntityId;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_eggEntityId = (Host?.GetWorldEntity()?.data?.entityId).GetValueOrDefault();
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason != WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			return;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		m_eggEntityId = worldEntity.data.entityId;
		if (AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerInMountStatus())
		{
			WorldAdapter.ShowFlyMsg("bigworld_zuoqi_baodan", isWordsKey: true);
			return;
		}
		int num = int.Parse(WorldAdapter.GetGameTblData("PET_EGG_LIMITS", "0"));
		if (LuaShitManager.L_PetStore.DoFunc<int>("getPetEggCount") < num)
		{
			EggTakeupProcessor.Start(worldEntity.BindHandle);
		}
		else
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_tips_kiboeggbag_full"));
		}
	}

	protected override void OnDestroy()
	{
		EggTakeupProcessor.Destroy(m_eggEntityId, "EggTakeupAction.OnDestroy");
		m_eggEntityId = 0;
		base.OnDestroy();
	}
}
