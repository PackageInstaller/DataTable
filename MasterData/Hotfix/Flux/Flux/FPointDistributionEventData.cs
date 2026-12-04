using System;

namespace Flux;

[Serializable]
public struct FPointDistributionEventData
{
	public int pointDistributionId;

	public int dataId;

	public EContextEventBehavior ContextEventBehavior;

	public bool bDrawDebug;

	public float DrawDuration;

	public int Arg0;
}
