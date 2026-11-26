using System;
using UnityEngine;

namespace Lens.Effect.Tools;

[Serializable]
public class ParticleEmissionData
{
	public ParticleSystem.MinMaxCurve oriRateOverTime;

	public float oriRateOverTimeMulti;

	public ParticleSystem.MinMaxCurve oriRateOverDis;

	public float oriRateOverDisMulti;

	public ParticleSystem.Burst[] oriBursts;

	public ParticleSystem.Burst[] bursts;

	public ParticleEmissionData(ParticleSystem p)
	{
		if ((bool)p)
		{
			ParticleSystem.EmissionModule emission = p.emission;
			oriRateOverTime = emission.rateOverTime;
			oriRateOverTimeMulti = emission.rateOverTimeMultiplier;
			oriRateOverDis = emission.rateOverDistance;
			oriRateOverDisMulti = emission.rateOverDistanceMultiplier;
			oriBursts = new ParticleSystem.Burst[emission.burstCount];
			emission.GetBursts(oriBursts);
			bursts = new ParticleSystem.Burst[emission.burstCount];
			emission.GetBursts(bursts);
		}
	}

	public void UpdateLOD(ParticleSystem ps, EffectParticlesLOD data)
	{
		if (ps == null)
		{
			return;
		}
		ParticleSystem.EmissionModule emission = ps.emission;
		ParticleSystem.MinMaxCurve rateOverTime = emission.rateOverTime;
		emission.rateOverTimeMultiplier = oriRateOverTimeMulti * data.rateOverTimeMultiplier;
		emission.rateOverDistanceMultiplier = oriRateOverDisMulti * data.rateOverDisMultiplier;
		if (bursts == null || bursts.Length == 0)
		{
			return;
		}
		for (int i = 0; i < bursts.Length; i++)
		{
			rateOverTime = bursts[i].count;
			ParticleSystem.MinMaxCurve count = oriBursts[i].count;
			if (rateOverTime.mode == ParticleSystemCurveMode.Curve || rateOverTime.mode == ParticleSystemCurveMode.TwoCurves)
			{
				rateOverTime.curveMultiplier = count.curveMultiplier * data.burstCountMultiplier;
			}
			else
			{
				rateOverTime.constant = count.constant * data.burstCountMultiplier;
				rateOverTime.constantMin = count.constantMin * data.burstCountMultiplier;
				rateOverTime.constantMax = count.constantMax * data.burstCountMultiplier;
			}
			bursts[i].count = rateOverTime;
		}
		emission.SetBursts(bursts);
	}
}
