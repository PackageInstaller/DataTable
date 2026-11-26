using UnityEngine;

namespace Lens.Effect.Tools;

[ExecuteAlways]
[DefaultExecutionOrder(-10)]
public class EffectParticlesLODGroup : DistanceLODGroup
{
	protected float[] lodPreset = new float[12]
	{
		1f, 1f, 1f, 0.5f, 0.5f, 0.5f, 0.25f, 0.25f, 0.25f, 0f,
		0f, 0f
	};

	public EffectParticlesLOD[] m_EffectLODs;

	public ParticleSystem ps;

	public ParticleEmissionData data;

	public static bool lastUpdateData = true;

	private void AWake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		CurrentLOD = 0;
		UpdateLOD(CurrentLOD);
	}

	public override void UpdateLOD(int level)
	{
		if (DistanceLODGroup.updateData || (!DistanceLODGroup.updateData && lastUpdateData != DistanceLODGroup.updateData))
		{
			if (CurrentLOD < 0 || CurrentLOD > m_EffectLODs.Length - 1)
			{
				Debug.LogError("CurrentLOD wrong: " + CurrentLOD + " m_EffectLODs.Length: " + m_EffectLODs.Length);
				return;
			}
			data?.UpdateLOD(ps, m_EffectLODs[CurrentLOD]);
			lastUpdateData = DistanceLODGroup.updateData;
		}
	}

	public void SetEffectLODs(EffectParticlesLOD[] lods)
	{
		m_EffectLODs = lods;
		SetLODs(lods);
	}

	public EffectParticlesLOD[] GetEffectLODs()
	{
		return m_EffectLODs;
	}
}
