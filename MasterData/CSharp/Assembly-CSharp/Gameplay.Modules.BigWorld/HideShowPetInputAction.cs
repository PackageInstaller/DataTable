using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.BigWorld;

public class HideShowPetInputAction : PlayerInputAction
{
	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		OnHideShowPet(isPress);
	}

	private void OnHideShowPet(bool isPress)
	{
		if (!isPress || MountUtil.IsRidingMountOfType(EMountType.Vehicle) || CameraManager.IsCurrentCamera(ECameraType.UltimateSkill) || AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Pet, isRefuseReq: true))
		{
			return;
		}
		HeroEntity heroEntity = null;
		if (m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is HeroEntity || m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is MountEntity)
		{
			heroEntity = EntityManager.ControllingHeroEntity?.entity as HeroEntity;
		}
		if (heroEntity == null || heroEntity.data == null || heroEntity.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		PetEntity petEntity = heroEntity.data.petEntity?.GetEntity<PetEntity>();
		if (petEntity != null && petEntity.IsValid() && petEntity.data.aliveState == EEntityAliveState.Alive)
		{
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			if (petEntity.data.hideShowCdTime <= 0f && !petEntity.data.hideShowIsDisable)
			{
				petEntity.Transmit(ETransmitType.PetHideShowClick, null);
			}
		}
	}
}
