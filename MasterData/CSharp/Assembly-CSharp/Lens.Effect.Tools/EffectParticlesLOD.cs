using System;

namespace Lens.Effect.Tools;

[Serializable]
public class EffectParticlesLOD : DistanceLOD
{
	public float rateOverTimeMultiplier = 1f;

	public float rateOverDisMultiplier = 1f;

	public float burstCountMultiplier = 1f;

	public EffectParticlesLOD(float dis, float disMax)
		: base(dis, disMax)
	{
	}

	public EffectParticlesLOD(float dis, float disMax, float t, float d, float b)
		: base(dis, disMax)
	{
		rateOverTimeMultiplier = t;
		rateOverDisMultiplier = d;
		burstCountMultiplier = b;
	}
}
