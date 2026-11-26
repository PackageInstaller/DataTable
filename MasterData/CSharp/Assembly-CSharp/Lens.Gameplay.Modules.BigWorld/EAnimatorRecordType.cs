namespace Lens.Gameplay.Modules.BigWorld;

public enum EAnimatorRecordType
{
	ChangeParameters,
	Play,
	PlayInFixedTime,
	CrossFade,
	CrossFadeWithTransition,
	CrossFadeInFixedTime,
	CrossFadeInFixedTimeWithTransition,
	InternalTransition,
	AddRunningState,
	RemoveRunningState,
	StatePreEnter,
	StateEnter,
	StatePreExit,
	StateExit,
	StateComplete,
	InternalCrossFade,
	SwitchStateInFixedTime,
	BlendState
}
