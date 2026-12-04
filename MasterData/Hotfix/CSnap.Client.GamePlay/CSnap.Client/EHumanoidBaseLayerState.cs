using System;

namespace CSnap.Client;

[Serializable]
public enum EHumanoidBaseLayerState
{
	BaseIdle,
	BaseIdleRotate,
	BaseLocomotion,
	BaseFalling,
	BaseLanding,
	BaseCoverLocomotion,
	BaseCoverStandIdle,
	BaseCoverStandLocomotion,
	BaseCoverEdgeFire,
	BaseLocomotionStartState,
	BaseLocomotionStopState,
	BaseStun,
	BaseRepel,
	Transition,
	Fly,
	Montage
}
