using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetDisPlayAction : EntityAction
{
	public bool isShow { get; set; }

	public override void OnEnter()
	{
		base.OnEnter();
		AliveEntity aliveEntity = null;
		if (m_entity.entity is HeroEntity heroEntity)
		{
			aliveEntity = heroEntity.data.petEntity.GetEntity<AliveEntity>();
		}
		else if (m_entity.entity is PetEntity petEntity)
		{
			aliveEntity = petEntity;
		}
		if (isShow)
		{
			if (!(aliveEntity is PetEntity petEntity2))
			{
				return;
			}
			using DissolveArgs dissolveArgs = ClassManager.Get<DissolveArgs>();
			dissolveArgs.isShow = true;
			dissolveArgs.dissolveTime = 0f;
			petEntity2.Transmit(ETransmitType.DyingDissolve, dissolveArgs);
			int sourceTypeCount = petEntity2.data.controlProperty.GetSourceTypeCount(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl, out var flag);
			if (!flag || sourceTypeCount < 0)
			{
				petEntity2.SetShow();
			}
			return;
		}
		if (aliveEntity is PetEntity petEntity3)
		{
			int sourceTypeCount2 = petEntity3.data.controlProperty.GetSourceTypeCount(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl, out var flag2);
			if (flag2 || sourceTypeCount2 <= 0)
			{
				petEntity3.SetDisappear();
			}
		}
	}

	public override bool IsFinished()
	{
		return true;
	}
}
