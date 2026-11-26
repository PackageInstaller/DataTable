using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.FunctionModuleForbid;

public class HideShowPetForbidAction : ForbidAction
{
	private static bool? s_isPresentBeforeForbid;

	public override bool allowMultiple => true;

	public override uint objIndex { get; set; }

	public override int version { get; set; }

	internal override void OnForbid()
	{
		if (s_isPresentBeforeForbid.HasValue)
		{
			return;
		}
		s_isPresentBeforeForbid = false;
		if (EntityManager.ControllingEntity?.entity is HeroEntity { data: not null } heroEntity && heroEntity.data.aliveState == EEntityAliveState.Alive && heroEntity.data.petEntity != null && heroEntity.data.petEntity.IsValid())
		{
			PetEntity entity = heroEntity.data.petEntity.GetEntity<PetEntity>();
			if (entity != null && entity.IsValid() && entity.data.aliveState == EEntityAliveState.Alive && entity.data.IsPresent())
			{
				s_isPresentBeforeForbid = true;
				entity.Transmit(ETransmitType.PetHideShowClick, null);
			}
		}
	}

	internal override void OnForbidEnd()
	{
		if (!s_isPresentBeforeForbid.HasValue)
		{
			return;
		}
		bool value = s_isPresentBeforeForbid.Value;
		s_isPresentBeforeForbid = null;
		if (value && EntityManager.ControllingEntity?.entity is HeroEntity { data: { aliveState: EEntityAliveState.Alive } } heroEntity)
		{
			PetEntity petEntity = heroEntity.data.petEntity?.GetEntity<PetEntity>();
			if (petEntity != null && petEntity.IsValid() && petEntity.data.aliveState == EEntityAliveState.Alive && !petEntity.data.IsPresent())
			{
				petEntity.Transmit(ETransmitType.PetHideShowClick, null);
			}
		}
	}

	public override void OnReset()
	{
	}
}
