using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public struct CloverAnimFixedConfig
{
	public float initDelay;

	public float rotationDelay;

	public float leavesAnimDelay;

	public float parDelay;

	public float hudSuccessDuration;

	public float hudFailedDuration;

	public float feedbackSuccessDuration;

	public float feedbackFailedDuration;

	public float animEndDelaySuccess;

	public float animEndDelayFail;

	public float firstCatchDelay;
}
