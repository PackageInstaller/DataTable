using System;
using System.Collections.Generic;
using UnityEngine;

namespace XGPUParticle;

[Serializable]
[CreateAssetMenu(fileName = "GPUParticleData.asset", menuName = "GPU Particle/Create GPU Particle Data")]
public class XGPUParticleData : ScriptableObject
{
	public KKHJNEPPNPC ParticleType;

	public NBCAAPFHIGL BlendMode;

	public bool UseMainTex;

	public float ColorIntensity;

	public float VelocityScale;

	public float AspectRatio;

	public int bakeFramerate;

	public float bakeTime;

	public int StartFrame;

	public int EndFrame;

	public List<XGPUParticleInfo> AllParticleInfos = new List<XGPUParticleInfo>();
}
