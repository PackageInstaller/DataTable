using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FloatPetUltimateBackAction : EntityAction
{
	private int frameIdx;

	public override void OnEnter()
	{
		base.OnEnter();
		if (m_entity.entity is PetEntity petEntity && petEntity.data.IsFloatGun())
		{
			petEntity.data.aiProperty.SetFloatGunAfterPetUltimateFlash(isFlash: true);
			MediaPackUtility.MediaPackPlay(BattleConfigManager.Data.petUltimateFlashEffectName, m_entity, BattleConfigManager.Data.petFlashEffectDuration, EEffectBindType.World, "HitPoint", Vector3.zero);
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		frameIdx++;
		if (frameIdx > 0)
		{
			MediaPackUtility.MediaPackPlay(BattleConfigManager.Data.petSwitchEnterEffectNameInBattle, m_entity, BattleConfigManager.Data.petFlashEffectDuration, EEffectBindType.Local, "HitPoint", Vector3.zero);
		}
	}

	public override bool IsFinished()
	{
		return frameIdx > 0;
	}

	public override void OnReset()
	{
		frameIdx = 0;
	}
}
