using System;

[Serializable]
public enum PipelineEventType
{
	None,
	MoveCameraToAttack,
	MoveCameraToDefend,
	Delay,
	AttackPlayAni,
	DefendPlayAni,
	OpenAttackUI,
	CloseAttackUI,
	SetCameraDistance,
	PlayEnterBattleScreenEffect
}
