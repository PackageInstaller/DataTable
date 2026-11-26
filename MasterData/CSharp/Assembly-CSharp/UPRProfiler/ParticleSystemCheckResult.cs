using System;
using System.Collections.Generic;

namespace UPRProfiler;

[Serializable]
public class ParticleSystemCheckResult
{
	public string ParticleSystemPath;

	public List<float> FrameTimes;

	public List<int> ParticleCounts;

	public List<int> MemoryUsages;

	public List<int> DrawCalls;

	public Summary Summary;

	public ParticleSystemCheckResult()
	{
		FrameTimes = new List<float>();
		ParticleCounts = new List<int>();
		MemoryUsages = new List<int>();
		DrawCalls = new List<int>();
	}
}
