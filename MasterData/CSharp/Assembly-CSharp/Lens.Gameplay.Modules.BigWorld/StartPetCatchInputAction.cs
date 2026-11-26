using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class StartPetCatchInputAction : PlayerInputAction
{
	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		OnStartPetCatch(isPress);
	}

	private void OnStartPetCatch(bool ispress)
	{
		if (m_playerEntity != null && m_playerEntity.IsValid() && m_playerEntity.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(EPlayerInputType.ignorePetCatch) && m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is HeroEntity heroEntity && heroEntity.IsValid() && heroEntity.data.fluentBehaviorType != EFluentBehaviorType.JointStrikeSkill)
		{
			if (heroEntity.data.catchProperty.heroCatchState > HeroCatchState.Catching)
			{
				AzurWorld.PetCatchManagerMgr.PrintInputInterceptLogInfo(EPetCatchInputInterceptType.Input_Catch_CurCatchStateCatching);
			}
			else if (AzurWorld.PetCatchManagerMgr.CheckStartCatchInputValid())
			{
				m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
				AzurWorld.PetCatchManagerMgr.TriggerInputPetCatch();
			}
		}
	}
}
