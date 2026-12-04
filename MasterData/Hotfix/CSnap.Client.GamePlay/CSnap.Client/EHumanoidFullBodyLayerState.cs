using System;

namespace CSnap.Client;

[Serializable]
public enum EHumanoidFullBodyLayerState
{
	BaseIdle,
	BaseIdleRotate,
	BaseLocomotion,
	BaseFalling,
	BaseCoverLocomotion,
	BaseLocomotionStartState,
	BaseLocomotionStopState,
	BaseStun,
	BaseRepel,
	Transition,
	Fly,
	Montage,
	Max
}
