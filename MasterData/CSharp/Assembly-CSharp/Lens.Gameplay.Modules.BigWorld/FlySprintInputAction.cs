using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld;

public class FlySprintInputAction : PlayerInputAction
{
	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		OnMainFlySprint(isPress);
	}

	private void OnMainFlySprint(bool isPress)
	{
		if (!(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity))
		{
			return;
		}
		if (aliveEntity.data.entityType == EEntityType.Mount)
		{
			MountEntity mountEntity = aliveEntity as MountEntity;
			Gamepad current = Gamepad.current;
			if ((current != null && current.rightShoulder.ReadValue() > 0.1f) || !mountEntity.data.canOperateDodge || mountEntity.data.dodgeCoolDown.InCD() || !MountCheck())
			{
				return;
			}
		}
		switch (aliveEntity.state.GetCurrentStateType())
		{
		case EFsmStateType.Fly:
		case EFsmStateType.FlyTurn:
		case EFsmStateType.FlyIdle:
		case EFsmStateType.HookFlyIdle:
		case EFsmStateType.HookFly:
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			if (AzurWorld.mountMgr.GetRideMountId() != 0L)
			{
				AzurWorld.mountMgr.ReqMountAction(EMountSatietyType.Dash);
			}
			aliveEntity.state.SetTrigger(aliveEntity.state.globalData.FlySprint);
			break;
		default:
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			if (AzurWorld.mountMgr.GetRideMountId() != 0L)
			{
				AzurWorld.mountMgr.ReqMountAction(EMountSatietyType.Dash);
			}
			aliveEntity.state.SetTrigger(aliveEntity.state.globalData.Sprint);
			break;
		}
	}

	private bool MountCheck()
	{
		if (AzurWorld.mountMgr.GetRideMountId() == 0L)
		{
			return true;
		}
		if (CheckSatietyCanSkill())
		{
			return true;
		}
		WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_notice_mount_sprint"));
		return false;
	}

	private bool CheckSatietyCanSkill()
	{
		ulong rideMountId = AzurWorld.mountMgr.GetRideMountId();
		if (rideMountId == 0L || Macro.IgnoreMountSatiety)
		{
			return true;
		}
		float mountSatietyCostByType = AzurWorld.mountMgr.GetMountSatietyCostByType(rideMountId, EMountSatietyType.Dash);
		float num = 0f;
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(rideMountId);
		if (pet != null)
		{
			num = pet.satietyVal;
		}
		return num >= mountSatietyCostByType;
	}
}
