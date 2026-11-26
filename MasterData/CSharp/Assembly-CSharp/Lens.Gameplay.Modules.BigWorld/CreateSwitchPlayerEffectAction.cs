using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class CreateSwitchPlayerEffectAction : EntityAction
{
	public string mediaPackName;

	public float mediaPackRemainTime;

	public override void OnEnter()
	{
		base.OnEnter();
		if (!p_blackBoard.GetBoolParameter("IgnoreMoveDirection"))
		{
			CreateSwitchPlayerEffectArgs createSwitchPlayerEffectArgs = ClassManager.Get<CreateSwitchPlayerEffectArgs>();
			createSwitchPlayerEffectArgs.effectName = mediaPackName;
			createSwitchPlayerEffectArgs.entityId = m_entity.entity.data.entityId;
			createSwitchPlayerEffectArgs.effectTime = mediaPackRemainTime;
			EntityManager.MainPlayer.entity.Transmit(ETransmitType.CreateSwitchPlayerEffect, createSwitchPlayerEffectArgs);
			ClassManager.Free(createSwitchPlayerEffectArgs);
		}
	}

	public override bool IsFinished()
	{
		return true;
	}
}
