using System;

namespace CSnap.Client;

[Serializable]
public struct FIKSetting
{
	public bool IdleState_IKSetting;

	public bool CoverStandIdleState_IKSetting;

	public bool LocomotionState_IKSetting;

	public bool CoverEdgeFireState_IKSetting;

	public bool DieState_IKSetting;

	public bool FallingState_IKSetting;

	public bool CoverLocomotionState_IKSetting;
}
