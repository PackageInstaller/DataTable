using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class CommonEffectAction : EntityAction
{
	public override void OnEnter()
	{
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = EffectManager.GetEffectId();
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Normal);
		effectTransmitArgs.offset = Vector3.zero;
		effectTransmitArgs.euler = Vector3.zero;
		effectTransmitArgs.bindPoint = "Spine";
		effectTransmitArgs.bindType = EEffectBindType.Local;
		effectTransmitArgs.duration = (int)(BattleConfigManager.Data.jointStrikeSkillCommonEffectTime * 1000f);
		effectTransmitArgs.path = BattleConfigManager.Data.jointStrikeSkillCommonEffectPath;
		effectTransmitArgs.resourceId = BattleConfigManager.Data.jointStrikeSkillCommonEffectPath.GetHashCode();
		effectTransmitArgs.freezeRotX = false;
		effectTransmitArgs.freezeRotY = false;
		effectTransmitArgs.freezeRotZ = false;
		effectTransmitArgs.effectType = EffectType.Normal;
		effectTransmitArgs.scale = Vector3.one;
		effectTransmitArgs.startFrame = 0;
		effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
		effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
		m_entity.entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
	}

	public override bool IsFinished()
	{
		return true;
	}
}
