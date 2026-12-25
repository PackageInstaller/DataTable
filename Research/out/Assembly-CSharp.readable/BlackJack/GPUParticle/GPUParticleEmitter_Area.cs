using UnityEngine;

namespace BlackJack.GPUParticle;

public abstract class GPUParticleEmitter_Area : GPUParticleEmitter
{
	public Vector3 m_axisAlignedSize;

	protected override void _InitParticlePosition(GPUParticle p1)
	{
		p1.m_position = gameObject.transform.localPosition + new Vector3(Random.Range(0f - m_axisAlignedSize.x, m_axisAlignedSize.x), Random.Range(0f - m_axisAlignedSize.y, m_axisAlignedSize.y), Random.Range(0f - m_axisAlignedSize.z, m_axisAlignedSize.z));
	}
}
