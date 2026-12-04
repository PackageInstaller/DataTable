using Animancer;
using FluxEnum;

namespace CSnap.Client;

public struct FPlayMontageInfo
{
	public MotionTransition Transition;

	public bool IsLoop;

	public float Duration;

	public EAIMontageType MontageType;

	public bool ForceRestart;
}
