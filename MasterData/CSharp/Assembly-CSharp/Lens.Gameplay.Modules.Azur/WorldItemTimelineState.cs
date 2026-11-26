using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemTimelineState : WorldItemPerformanceBase
{
	public bool directlySample = true;

	public bool isForwardPlay = true;

	public bool startFromCurrentNormalizedTime;

	[Range(0f, 1f)]
	public float startPlayTimeRatio;

	public bool isLoop;

	public int loopCount;

	[Range(0f, 1f)]
	public float sampleTimeRatio;
}
