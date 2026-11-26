using System;

namespace UPRProfiler;

[Serializable]
public class Summary
{
	public string PrefabName;

	public double FrameTimeAvg;

	public double FrameTimeMax;

	public double ParticleCountSum;

	public double ParticleCountAvg;

	public double ParticleCountMax;

	public double MemoryUsageAvg;

	public double MemoryUsageMax;

	public double DrawCallAvg;

	public double DrawCallMax;
}
